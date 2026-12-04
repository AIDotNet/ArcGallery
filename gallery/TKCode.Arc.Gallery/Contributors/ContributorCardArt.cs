using System.Collections.Concurrent;
using System.Globalization;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using TKCode.Arc.Graphics3D;
using TKCode.Arc.Qr;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>
/// Renders metallic front/back contributor card textures (for <see cref="Viewport3D"/> PBR materials and 2D previews)
/// as well as dual-format anti-forgery PNG exports (2400×1260 social OG card and 1400×1840 dual-sided collectible poster)
/// using Avalonia's own font stack and <see cref="QrEncoder"/>.
/// </summary>
public static class ContributorCardArt
{
    public const int CardPixelWidth = 1000;
    public const int CardPixelHeight = 631;

    private static readonly ConcurrentDictionary<string, TextureImage> s_textureCache = new(StringComparer.Ordinal);
    private static readonly FontFamily s_sansFont = new("Inter, Microsoft YaHei, PingFang SC, Noto Sans CJK SC, sans-serif");
    private static readonly FontFamily s_monoFont = new("Geist Mono, JetBrains Mono, Cascadia Mono, Consolas, monospace");

    internal readonly record struct CardPalette(
        Color BgStart,
        Color BgMid,
        Color BgEnd,
        Color HighlightTint,
        Color BorderLight,
        Color BorderDark,
        Color InkPrimary,
        Color InkSecondary,
        Color InkMuted,
        Color Accent,
        Color WaveColor,
        ColorF RimColor3D,
        float Metalness,
        float Roughness,
        float Iridescence);

    internal static CardPalette PaletteFor(string tier) => tier switch
    {
        ContributorTier.Obsidian => new CardPalette(
            BgStart: Color.Parse("#0d0c10"),
            BgMid: Color.Parse("#221c16"),
            BgEnd: Color.Parse("#0a090d"),
            HighlightTint: Color.Parse("#36f5c77e"),
            BorderLight: Color.Parse("#78f2c87e"),
            BorderDark: Color.Parse("#32665336"),
            InkPrimary: Color.Parse("#f5cf8e"),
            InkSecondary: Color.Parse("#f0e5d3"),
            InkMuted: Color.Parse("#a3937b"),
            Accent: Color.Parse("#e5ae5b"),
            WaveColor: Color.Parse("#2df2c87e"),
            RimColor3D: ColorF.FromHex(0xd9a857),
            Metalness: 0.78f,
            Roughness: 0.25f,
            Iridescence: 0.34f),
        ContributorTier.Titanium => new CardPalette(
            BgStart: Color.Parse("#1d222c"),
            BgMid: Color.Parse("#384354"),
            BgEnd: Color.Parse("#171c24"),
            HighlightTint: Color.Parse("#30bfd8ff"),
            BorderLight: Color.Parse("#74cbd9f2"),
            BorderDark: Color.Parse("#3247566e"),
            InkPrimary: Color.Parse("#f3f7ff"),
            InkSecondary: Color.Parse("#d2def2"),
            InkMuted: Color.Parse("#95a6c2"),
            Accent: Color.Parse("#8fb6ef"),
            WaveColor: Color.Parse("#2bc8dbff"),
            RimColor3D: ColorF.FromHex(0xb8c8e0),
            Metalness: 0.84f,
            Roughness: 0.22f,
            Iridescence: 0.26f),
        _ => new CardPalette(
            BgStart: Color.Parse("#241810"),
            BgMid: Color.Parse("#462d1b"),
            BgEnd: Color.Parse("#1a110b"),
            HighlightTint: Color.Parse("#34f7b86e"),
            BorderLight: Color.Parse("#78f2ba77"),
            BorderDark: Color.Parse("#366b4728"),
            InkPrimary: Color.Parse("#f8c882"),
            InkSecondary: Color.Parse("#f2e0c7"),
            InkMuted: Color.Parse("#b89570"),
            Accent: Color.Parse("#e89a47"),
            WaveColor: Color.Parse("#2df5be78"),
            RimColor3D: ColorF.FromHex(0xdc9348),
            Metalness: 0.74f,
            Roughness: 0.28f,
            Iridescence: 0.22f),
    };

    /// <summary>Renders the metallic front face as an Avalonia <see cref="RenderTargetBitmap"/>.</summary>
    public static RenderTargetBitmap RenderFrontBitmap(ContributorCard card, string languageTag, int width = CardPixelWidth, int height = CardPixelHeight)
    {
        var rtb = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        using (var ctx = rtb.CreateDrawingContext())
        {
            var scaleX = width / (double)CardPixelWidth;
            var scaleY = height / (double)CardPixelHeight;
            using (ctx.PushTransform(Matrix.CreateScale(scaleX, scaleY)))
            {
                DrawFrontCard(ctx, card, languageTag, roundedClip: false);
            }
        }

        return rtb;
    }

    /// <summary>Renders the metallic back face as an Avalonia <see cref="RenderTargetBitmap"/>.</summary>
    public static RenderTargetBitmap RenderBackBitmap(ContributorCard card, string languageTag, int width = CardPixelWidth, int height = CardPixelHeight)
    {
        var rtb = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        using (var ctx = rtb.CreateDrawingContext())
        {
            var scaleX = width / (double)CardPixelWidth;
            var scaleY = height / (double)CardPixelHeight;
            using (ctx.PushTransform(Matrix.CreateScale(scaleX, scaleY)))
            {
                DrawBackCard(ctx, card, languageTag, roundedClip: false);
            }
        }

        return rtb;
    }

    /// <summary>Returns a cached RGBA8 <see cref="TextureImage"/> for <see cref="TKCode.Arc.Graphics3D"/> PBR card materials.</summary>
    public static TextureImage GetCardTextureImage(ContributorCard card, bool front, string languageTag)
    {
        var key = $"{card.CardNo}:{(front ? 'F' : 'B')}:{languageTag}:{card.VerifyCode}";
        return s_textureCache.GetOrAdd(key, _ =>
        {
            using var rtb = front
                ? RenderFrontBitmap(card, languageTag, CardPixelWidth, CardPixelHeight)
                : RenderBackBitmap(card, languageTag, CardPixelWidth, CardPixelHeight);
            using var ms = new MemoryStream(CardPixelWidth * CardPixelHeight);
            rtb.Save(ms, new PngBitmapEncoderOptions());
            if (ms.Length >= 8)
            {
                return Png.Decode(ms.GetBuffer().AsSpan(0, (int)ms.Length));
            }

            // Headless unit tests without Skia have a no-op RenderTargetBitmap.Save; return a deterministic palette swatch.
            return CreateHeadlessFallbackTexture(card.Tier, 16, 10);
        });
    }

    /// <summary>Renders the 2400×1260 landscape social/OG card PNG with embedded <c>TKCode-Card-Proof</c>.</summary>
    public static byte[] ExportSocialOgPng(ContributorCard card, ContributorJwks jwks, string languageTag)
    {
        const int w = 2400;
        const int h = 1260;
        using var rtb = new RenderTargetBitmap(new PixelSize(w, h), new Vector(96, 96));
        using (var ctx = rtb.CreateDrawingContext())
        {
            var palette = PaletteFor(card.Tier);
            DrawPosterBackdrop(ctx, w, h, card.PatternSeed, palette);

            var cardW = 1600.0;
            var cardH = cardW * CardPixelHeight / CardPixelWidth;
            var ox = (w - cardW) * 0.5;
            var oy = (h - cardH) * 0.5;

            DrawCardShadow(ctx, new Rect(ox, oy, cardW, cardH), 44);
            using (ctx.PushTransform(Matrix.CreateScale(cardW / CardPixelWidth, cardH / CardPixelHeight) * Matrix.CreateTranslation(ox, oy)))
            {
                DrawFrontCard(ctx, card, languageTag, roundedClip: true);
            }
        }

        return FinalizeSignedPng(rtb, card, jwks);
    }

    /// <summary>Renders the 1400×1840 dual-sided vertical collectible PNG (front + back + provenance strip) with embedded
    /// <c>TKCode-Card-Proof</c>.</summary>
    public static byte[] ExportDualSidedPosterPng(ContributorCard card, ContributorJwks jwks, string languageTag)
    {
        const int w = 1400;
        const int h = 1840;
        using var rtb = new RenderTargetBitmap(new PixelSize(w, h), new Vector(96, 96));
        using (var ctx = rtb.CreateDrawingContext())
        {
            var palette = PaletteFor(card.Tier);
            DrawPosterBackdrop(ctx, w, h, card.PatternSeed, palette);

            var cardW = 1172.0;
            var cardH = cardW * CardPixelHeight / CardPixelWidth;
            var ox = (w - cardW) * 0.5;
            var topY = 112.0;
            var gap = 64.0;
            var bottomY = topY + cardH + gap;

            DrawCardShadow(ctx, new Rect(ox, topY, cardW, cardH), 34);
            using (ctx.PushTransform(Matrix.CreateScale(cardW / CardPixelWidth, cardH / CardPixelHeight) * Matrix.CreateTranslation(ox, topY)))
            {
                DrawFrontCard(ctx, card, languageTag, roundedClip: true);
            }

            DrawCardShadow(ctx, new Rect(ox, bottomY, cardW, cardH), 34);
            using (ctx.PushTransform(Matrix.CreateScale(cardW / CardPixelWidth, cardH / CardPixelHeight) * Matrix.CreateTranslation(ox, bottomY)))
            {
                DrawBackCard(ctx, card, languageTag, roundedClip: true);
            }

            // Bottom provenance footer
            var footerY = bottomY + cardH + 54;
            var issuedLabel = languageTag switch
            {
                "zh-CN" => $"由 docs.tkcode.si 官方签发 · ES256 数字签名 · {card.VerifyCode}",
                "zh-TW" => $"由 docs.tkcode.si 官方簽發 · ES256 數位簽章 · {card.VerifyCode}",
                _ => $"ISSUED BY DOCS.TKCODE.SI · ES256 SIGNED · {card.VerifyCode}",
            };
            var leftFt = MakeText(issuedLabel, s_monoFont, 21, FontWeight.Normal, Color.Parse("#9ea6b4"));
            ctx.DrawText(leftFt, new Point(ox, footerY));

            var dateStr = card.IssuedAt.Length >= 10 ? $"{card.IssuedAt[..10]} UTC" : card.IssuedAt;
            var rightFt = MakeText(dateStr, s_monoFont, 21, FontWeight.Normal, Color.Parse("#7e8796"));
            ctx.DrawText(rightFt, new Point(ox + cardW - rightFt.Width, footerY));
        }

        return FinalizeSignedPng(rtb, card, jwks);
    }

    private static byte[] FinalizeSignedPng(RenderTargetBitmap rtb, ContributorCard card, ContributorJwks jwks)
    {
        using var ms = new MemoryStream(1024 * 512);
        rtb.Save(ms, new PngBitmapEncoderOptions());
        var pngBytes = ms.Length >= 8
            ? ms.GetBuffer().AsSpan(0, (int)ms.Length)
            : Png.Encode(CreateHeadlessFallbackTexture(card.Tier, 64, 40)).AsSpan();
        var proof = ContributorCrypto.BuildProofEnvelope(card, jwks.Issuer, jwks.Repository);
        return ContributorCrypto.EmbedPngProof(pngBytes, proof);
    }

    private static TextureImage CreateHeadlessFallbackTexture(string tier, int width, int height)
    {
        var p = PaletteFor(tier);
        var pixels = new byte[width * height * 4];
        for (var i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = p.BgStart.R;
            pixels[i + 1] = p.BgStart.G;
            pixels[i + 2] = p.BgStart.B;
            pixels[i + 3] = 255;
        }

        return new TextureImage(width, height, pixels);
    }

    // ---- Card Surface Drawing (logical 1000 × 631 coordinate space) ----

    private static void DrawFrontCard(DrawingContext ctx, ContributorCard card, string languageTag, bool roundedClip)
    {
        var p = PaletteFor(card.Tier);
        var bounds = new Rect(0, 0, CardPixelWidth, CardPixelHeight);
        using var clip = roundedClip ? ctx.PushClip(new RoundedRect(bounds, 30)) : default;

        DrawMetallicBase(ctx, bounds, card.PatternSeed, p);

        // Top-left: Engraved TKCode Arc vector emblem + brand wordmark
        DrawTkCodeEmblem(ctx, new Point(76, 78), 21, p.InkPrimary, p.BgStart);
        var brand = MakeText("TKCODE · ARC", s_sansFont, 23, FontWeight.Bold, p.InkPrimary);
        ctx.DrawText(brand, new Point(112, 63));

        // Top-right: Official contributor label
        var officialText = languageTag switch
        {
            "zh-CN" => "官方贡献者",
            "zh-TW" => "官方貢獻者",
            _ => "OFFICIAL CONTRIBUTOR",
        };
        var officialFt = MakeText(officialText, s_sansFont, 18, FontWeight.Medium, p.InkMuted);
        ctx.DrawText(officialFt, new Point(CardPixelWidth - 60 - officialFt.Width, 66));

        // Avatar tile (rounded square with metallic bezel)
        DrawAvatar(ctx, card, new Rect(60, 152, 86, 86), p);

        // Right holographic circular seal
        DrawHolographicSeal(ctx, new Point(822, 238), 72, card.FormattedCardNo, p);

        // Card serial number (No. 0001)
        var noPrefix = MakeText("No.", s_monoFont, 34, FontWeight.Normal, p.InkMuted);
        var noDigits = MakeText(FormatSpacedDigits(card.FormattedCardNo), s_monoFont, 38, FontWeight.SemiBold, p.InkPrimary);
        ctx.DrawText(noPrefix, new Point(60, 294));
        ctx.DrawText(noDigits, new Point(60 + noPrefix.Width + 14, 291));

        // Contributor display name (uppercase, trimmed to fit safely)
        var displayName = card.DisplayName.Trim().ToUpperInvariant();
        if (displayName.Length > 24)
        {
            displayName = string.Concat(displayName.AsSpan(0, 23).TrimEnd(), "…");
        }

        var nameSize = displayName.Length > 16 ? 34 : 40;
        var nameFt = MakeText(displayName, s_sansFont, nameSize, FontWeight.Bold, p.InkPrimary);
        ctx.DrawText(nameFt, new Point(60, 368));

        // Localized geek role title
        var roleFt = MakeText(card.RoleTitleForLanguage(languageTag), s_sansFont, 22, FontWeight.Medium, p.InkSecondary);
        ctx.DrawText(roleFt, new Point(60, 424));

        // Bottom 3-column metadata strip
        var labelY = 496.0;
        var valueY = 524.0;

        var sinceLabel = languageTag switch
        {
            "zh-CN" => "始于",
            "zh-TW" => "始於",
            _ => "SINCE",
        };
        var scoreLabel = languageTag switch
        {
            "zh-CN" => "加权积分 · 贡献",
            "zh-TW" => "加權積分 · 貢獻",
            _ => "WEIGHTED SCORE",
        };
        var verifiedLabel = languageTag switch
        {
            "zh-CN" => "官方验真 ✓",
            "zh-TW" => "官方驗真 ✓",
            _ => "VERIFIED ✓",
        };

        ctx.DrawText(MakeText(sinceLabel, s_sansFont, 15, FontWeight.Medium, p.InkMuted), new Point(60, labelY));
        ctx.DrawText(MakeText($"{card.FirstVersion}   {card.FirstContributionAt}", s_monoFont, 20, FontWeight.Medium, p.InkSecondary), new Point(60, valueY));

        var midX = 328.0;
        ctx.DrawText(MakeText(scoreLabel, s_sansFont, 15, FontWeight.Medium, p.InkMuted), new Point(midX, labelY));
        var contributionSummary = FormatContributionSummary(card.Stats);
        ctx.DrawText(MakeText(contributionSummary, s_monoFont, 20, FontWeight.Medium, p.InkSecondary), new Point(midX, valueY));

        var verFt = MakeText(verifiedLabel, s_sansFont, 15, FontWeight.SemiBold, p.Accent);
        ctx.DrawText(verFt, new Point(CardPixelWidth - 60 - verFt.Width, labelY));

        var handleFt = MakeText($"@{card.Login}", s_monoFont, 20, FontWeight.Medium, p.InkSecondary);
        ctx.DrawText(handleFt, new Point(CardPixelWidth - 60 - handleFt.Width, valueY));

        // Ultra-fine bottom security micro-printing band
        var microUnit = $"TKCODE.ARC CONTRIBUTOR NO.{card.FormattedCardNo} · DOCS.TKCODE.SI/C/{card.Login.ToUpperInvariant()} · ";
        var microText = string.Concat(microUnit, microUnit, microUnit);
        var microFt = MakeText(microText, s_monoFont, 9.5, FontWeight.Normal, Color.FromArgb(0x42, p.InkMuted.R, p.InkMuted.G, p.InkMuted.B));
        using (ctx.PushClip(new Rect(58, 578, CardPixelWidth - 116, 20)))
        {
            ctx.DrawText(microFt, new Point(58, 580));
        }

        DrawCardBorder(ctx, bounds, roundedClip ? 30 : 0, p);
    }

    private static void DrawBackCard(DrawingContext ctx, ContributorCard card, string languageTag, bool roundedClip)
    {
        var p = PaletteFor(card.Tier);
        var bounds = new Rect(0, 0, CardPixelWidth, CardPixelHeight);
        using var clip = roundedClip ? ctx.PushClip(new RoundedRect(bounds, 30)) : default;

        DrawMetallicBase(ctx, bounds, card.PatternSeed + "B", p);

        // Top glossy magnetic security stripe
        var stripeRect = new Rect(0, 44, CardPixelWidth, 74);
        var stripeBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.2, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#08080b"), 0),
                new GradientStop(Color.Parse("#151419"), 0.35),
                new GradientStop(Color.Parse("#09090c"), 0.7),
                new GradientStop(Color.Parse("#050507"), 1),
            },
        };
        ctx.FillRectangle(stripeBrush, stripeRect);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(0x28, p.Accent.R, p.Accent.G, p.Accent.B)), 1), new Point(0, 44), new Point(CardPixelWidth, 44));
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(0x28, p.Accent.R, p.Accent.G, p.Accent.B)), 1), new Point(0, 118), new Point(CardPixelWidth, 118));

        // Micro security strip under magnetic stripe
        var secUnit = $"TKCODE VERIFIED · {card.VerifyCode} · ES256 · AIDOTNET/TKCODE.ARC · ";
        var secFt = MakeText(string.Concat(secUnit, secUnit, secUnit), s_monoFont, 9.5, FontWeight.Normal, Color.FromArgb(0x4a, p.InkMuted.R, p.InkMuted.G, p.InkMuted.B));
        using (ctx.PushClip(new Rect(58, 130, CardPixelWidth - 116, 18)))
        {
            ctx.DrawText(secFt, new Point(58, 131));
        }

        // Section heading
        var builtTitle = languageTag switch
        {
            "zh-CN" => "我为 TKCODE.ARC 构建的",
            "zh-TW" => "我為 TKCODE.ARC 建構的",
            _ => "BUILT FOR TKCODE.ARC",
        };
        ctx.DrawText(MakeText(builtTitle, s_sansFont, 15, FontWeight.SemiBold, p.InkMuted), new Point(60, 160));

        // Official contributions list (max 4, or 3 when Author's Note is present)
        var hasNote = !string.IsNullOrWhiteSpace(card.AuthorNote);
        var maxItems = hasNote ? 3 : 4;
        var y = 196.0;
        var shown = Math.Min(maxItems, card.Highlights.Count);
        for (var i = 0; i < shown; i++)
        {
            var item = card.Highlights[i];
            var tag = !string.IsNullOrWhiteSpace(item.Version) ? item.Version : item.Ref;
            var tagFt = MakeText(Truncate(tag, 18), s_monoFont, 13.5, FontWeight.Normal, p.InkMuted);
            ctx.DrawText(tagFt, new Point(60, y + 3));

            var titleStr = Truncate(item.Title, 54);
            var titleFt = MakeText(titleStr, s_sansFont, 18.5, FontWeight.Medium, p.InkSecondary);
            ctx.DrawText(titleFt, new Point(226, y));

            if (i == 0 && !string.IsNullOrWhiteSpace(item.Insight))
            {
                var insightFt = MakeText($"↳ {Truncate(item.Insight, 64)}", s_sansFont, 13.5, FontWeight.Normal, p.InkMuted);
                ctx.DrawText(insightFt, new Point(226, y + 26));
                y += 58;
            }
            else
            {
                y += 42;
            }
        }

        var remaining = Math.Max(0, card.TotalHighlightsCount - shown);
        if (remaining > 0)
        {
            var moreText = languageTag switch
            {
                "zh-CN" => $"还有 {remaining} 项官方认证贡献",
                "zh-TW" => $"還有 {remaining} 項官方認證貢獻",
                _ => $"+ {remaining} more verified contributions",
            };
            ctx.DrawText(MakeText(moreText, s_sansFont, 14.5, FontWeight.Normal, p.InkMuted), new Point(60, y + 2));
            y += 28;
        }

        // Dual-track separated personal Author's Note (when provided via curation)
        if (hasNote)
        {
            var noteTop = Math.Max(y + 10, 386.0);
            var noteRect = new Rect(60, noteTop, CardPixelWidth - 120, 62);
            ctx.DrawRectangle(
                new SolidColorBrush(Color.FromArgb(0x22, 0x00, 0x00, 0x00)),
                new Pen(new SolidColorBrush(Color.FromArgb(0x45, p.Accent.R, p.Accent.G, p.Accent.B)), 1),
                new RoundedRect(noteRect, 10));
            ctx.FillRectangle(new SolidColorBrush(p.Accent), new Rect(60, noteTop + 10, 3.5, 42));

            var noteHeading = languageTag switch
            {
                "zh-CN" => "贡献者寄语",
                "zh-TW" => "貢獻者寄語",
                _ => "AUTHOR'S NOTE",
            };
            ctx.DrawText(MakeText(noteHeading, s_sansFont, 11.5, FontWeight.SemiBold, p.Accent), new Point(76, noteTop + 8));
            ctx.DrawText(MakeText($"“{Truncate(card.AuthorNote!, 60)}”", s_sansFont, 16, FontWeight.Normal, p.InkSecondary), new Point(76, noteTop + 28));
        }

        // Bottom-left QR Code (real ISO/IEC 18004 via TKCode.Arc.Qr.QrEncoder)
        var qrRect = new Rect(60, 488, 94, 94);
        DrawQrCode(ctx, card.ShareUrl(ContributorDataStore.SiteOrigin), qrRect);

        // Share URL & short verification code beside QR
        var shareText = $"docs.tkcode.si/c/{card.Login}";
        ctx.DrawText(MakeText(shareText, s_monoFont, 17, FontWeight.Normal, p.InkMuted), new Point(174, 508));
        ctx.DrawText(MakeText($"VERIFY  {card.VerifyCode}", s_monoFont, 19, FontWeight.SemiBold, p.InkPrimary), new Point(174, 538));

        // Bottom-right engraved mark + serial
        var noFt = MakeText($"No. {card.FormattedCardNo}", s_monoFont, 18, FontWeight.Medium, p.InkMuted);
        var noX = CardPixelWidth - 60 - noFt.Width;
        DrawTkCodeEmblem(ctx, new Point(noX - 24, 550), 13, p.InkMuted, p.BgStart);
        ctx.DrawText(noFt, new Point(noX, 538));

        DrawCardBorder(ctx, bounds, roundedClip ? 30 : 0, p);
    }

    private static void DrawMetallicBase(DrawingContext ctx, Rect bounds, string seed, CardPalette p)
    {
        // Primary metallic base gradient
        var baseGrad = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.05, 0.0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.95, 1.0, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(p.BgStart, 0.0),
                new GradientStop(p.BgMid, 0.48),
                new GradientStop(p.BgEnd, 1.0),
            },
        };
        ctx.FillRectangle(baseGrad, bounds);

        // Diagonal warm studio sheen glow
        var sheen = new RadialGradientBrush
        {
            Center = new RelativePoint(0.58, 0.36, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.58, 0.36, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.56, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.70, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(p.HighlightTint, 0.0),
                new GradientStop(Color.FromArgb(0, p.HighlightTint.R, p.HighlightTint.G, p.HighlightTint.B), 1.0),
            },
        };
        ctx.FillRectangle(sheen, bounds);

        // Horizontal brushed metal hairlines
        var lightLine = new Pen(new SolidColorBrush(Color.FromArgb(0x0B, 0xFF, 0xFF, 0xFF)), 1);
        var darkLine = new Pen(new SolidColorBrush(Color.FromArgb(0x0C, 0x00, 0x00, 0x00)), 1);
        for (var y = 2; y < bounds.Height; y += 4)
        {
            ctx.DrawLine((y / 4) % 2 == 0 ? lightLine : darkLine, new Point(0, y), new Point(bounds.Width, y));
        }

        // Seeded deterministic guilloché contour waves
        DrawGuillocheWaves(ctx, bounds, seed, p.WaveColor, lines: 18, rightHalfBias: true);
    }

    private static void DrawGuillocheWaves(DrawingContext ctx, Rect bounds, string seed, Color color, int lines, bool rightHalfBias)
    {
        var h = FnvHash(seed);
        var freqA = 0.008 + ((h & 0xFF) / 255.0 * 0.007);
        var freqB = 0.014 + (((h >> 8) & 0xFF) / 255.0 * 0.009);
        var phaseA = ((h >> 16) & 0xFF) / 255.0 * Math.PI * 2.0;
        var phaseB = ((h >> 24) & 0xFF) / 255.0 * Math.PI * 2.0;

        var startX = rightHalfBias ? bounds.Width * 0.42 : 0.0;
        var spanX = bounds.Width - startX;

        for (var i = 0; i < lines; i++)
        {
            var t = (double)i / Math.Max(1, lines - 1);
            var alpha = (byte)(color.A * (0.45 + (0.55 * Math.Sin(t * Math.PI))));
            var pen = new Pen(new SolidColorBrush(Color.FromArgb(alpha, color.R, color.G, color.B)), 1.05);
            var geom = new StreamGeometry();
            using (var gc = geom.Open())
            {
                const int steps = 42;
                for (var s = 0; s <= steps; s++)
                {
                    var u = (double)s / steps;
                    var y = u * bounds.Height;
                    var baseX = startX + (t * spanX * 0.92);
                    var wave = (Math.Sin((y * freqA) + phaseA + (i * 0.34)) * 46.0)
                        + (Math.Cos((y * freqB) + phaseB - (i * 0.22)) * 22.0)
                        + (Math.Sin((u * Math.PI * 3.0) + (i * 0.48)) * 14.0);
                    var pt = new Point(baseX + wave, y);
                    if (s == 0)
                    {
                        gc.BeginFigure(pt, isFilled: false);
                    }
                    else
                    {
                        gc.LineTo(pt);
                    }
                }

                gc.EndFigure(isClosed: false);
            }

            ctx.DrawGeometry(null, pen, geom);
        }
    }

    private static void DrawAvatar(DrawingContext ctx, ContributorCard card, Rect rect, CardPalette p)
    {
        var rrect = new RoundedRect(rect, 14);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#14151a")), null, rrect);

        var bmp = ContributorDataStore.TryGetAvatarBitmap(card);
        if (bmp is not null)
        {
            using (ctx.PushClip(rrect))
            {
                ctx.DrawImage(bmp, rect);
            }
        }
        else
        {
            var initial = string.IsNullOrWhiteSpace(card.DisplayName)
                ? "?"
                : card.DisplayName.Trim()[0].ToString().ToUpperInvariant();
            var bg = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(p.BgMid, 0),
                    new GradientStop(p.BgEnd, 1),
                },
            };
            ctx.DrawRectangle(bg, null, rrect);
            var ft = MakeText(initial, s_sansFont, 38, FontWeight.Bold, p.InkPrimary);
            ctx.DrawText(ft, new Point(rect.X + ((rect.Width - ft.Width) * 0.5), rect.Y + ((rect.Height - ft.Height) * 0.5)));
        }

        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(p.BorderLight), 1.6), rrect);
    }

    /// <summary>Draws the engraved vector TKCode Arc emblem (a geometric arch framing a precision arc diamond).</summary>
    private static void DrawTkCodeEmblem(DrawingContext ctx, Point center, double radius, Color ink, Color cutout)
    {
        var fill = new SolidColorBrush(ink);
        var stroke = new Pen(fill, Math.Max(1.6, radius * 0.14), lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

        // Outer rounded shield-arch silhouette
        var arch = new StreamGeometry();
        using (var gc = arch.Open())
        {
            var w = radius * 0.88;
            var top = center.Y - (radius * 0.90);
            var mid = center.Y + (radius * 0.08);
            var bot = center.Y + (radius * 0.86);
            gc.BeginFigure(new Point(center.X - w, bot), isFilled: false);
            gc.LineTo(new Point(center.X - w, mid));
            gc.ArcTo(new Point(center.X + w, mid), new Size(w, w * 1.02), 0, isLargeArc: false, SweepDirection.Clockwise);
            gc.LineTo(new Point(center.X + w, bot));
            gc.EndFigure(isClosed: false);
        }

        ctx.DrawGeometry(null, stroke, arch);

        // Inner parallel precision arch
        var inner = new StreamGeometry();
        using (var gc = inner.Open())
        {
            var w = radius * 0.48;
            var mid = center.Y + (radius * 0.12);
            var bot = center.Y + (radius * 0.86);
            gc.BeginFigure(new Point(center.X - w, bot), isFilled: false);
            gc.LineTo(new Point(center.X - w, mid));
            gc.ArcTo(new Point(center.X + w, mid), new Size(w, w * 1.02), 0, isLargeArc: false, SweepDirection.Clockwise);
            gc.LineTo(new Point(center.X + w, bot));
            gc.EndFigure(isClosed: false);
        }

        ctx.DrawGeometry(null, new Pen(fill, Math.Max(1.3, radius * 0.11), lineCap: PenLineCap.Round), inner);

        // Center keystone diamond (Arc precision motif)
        var d = radius * 0.24;
        var cy = center.Y + (radius * 0.10);
        var diamond = new StreamGeometry();
        using (var gc = diamond.Open())
        {
            gc.BeginFigure(new Point(center.X, cy - d), isFilled: true);
            gc.LineTo(new Point(center.X + d, cy));
            gc.LineTo(new Point(center.X, cy + d));
            gc.LineTo(new Point(center.X - d, cy));
            gc.EndFigure(isClosed: true);
        }

        ctx.DrawGeometry(fill, null, diamond);

        // Subtle keystone dot cutout
        ctx.DrawEllipse(new SolidColorBrush(cutout), null, new Point(center.X, cy), d * 0.28, d * 0.28);
    }

    private static void DrawHolographicSeal(DrawingContext ctx, Point center, double radius, string formattedCardNo, CardPalette p)
    {
        // Soft metallic medallion fill with subtle iridescent sweep
        var fill = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.FromArgb(0x28, 0x62, 0xC8, 0xFF), 0.0),
                new GradientStop(Color.FromArgb(0x28, p.Accent.R, p.Accent.G, p.Accent.B), 0.5),
                new GradientStop(Color.FromArgb(0x24, 0xD2, 0x8A, 0xFF), 1.0),
            },
        };
        ctx.DrawEllipse(fill, new Pen(new SolidColorBrush(p.BorderLight), 1.4), center, radius, radius);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(0x40, p.InkPrimary.R, p.InkPrimary.G, p.InkPrimary.B)), 0.9), center, radius * 0.72, radius * 0.72);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(0x28, p.InkPrimary.R, p.InkPrimary.G, p.InkPrimary.B)), 0.8), center, radius * 0.50, radius * 0.50);

        // Circular perimeter text: upright top arc + upright bottom arc (like a luxury watch medallion)
        var ringR = radius * 0.855;
        var textColor = Color.FromArgb(0xC2, p.InkPrimary.R, p.InkPrimary.G, p.InkPrimary.B);

        const string topArc = "TKCODE · ARC · VERIFIED";
        var topSpan = 2.38; // ~136 degrees centered on top (-90 deg)
        var topStart = (-Math.PI * 0.5) - (topSpan * 0.5);
        var topStep = topSpan / (topArc.Length - 1);
        for (var i = 0; i < topArc.Length; i++)
        {
            var angle = topStart + (i * topStep);
            var x = center.X + (Math.Cos(angle) * ringR);
            var y = center.Y + (Math.Sin(angle) * ringR);
            var ch = MakeText(topArc[i].ToString(), s_monoFont, 8.8, FontWeight.SemiBold, textColor);
            var rot = Matrix.CreateTranslation(-ch.Width * 0.5, -ch.Height * 0.5)
                * Matrix.CreateRotation(angle + (Math.PI * 0.5))
                * Matrix.CreateTranslation(x, y);
            using (ctx.PushTransform(rot))
            {
                ctx.DrawText(ch, new Point(0, 0));
            }
        }

        var bottomArc = $"NO. {formattedCardNo}";
        var botSpan = 1.05; // ~60 degrees centered on bottom (+90 deg), upright left-to-right
        var botStart = (Math.PI * 0.5) + (botSpan * 0.5);
        var botStep = botSpan / (bottomArc.Length - 1);
        for (var i = 0; i < bottomArc.Length; i++)
        {
            var angle = botStart - (i * botStep);
            var x = center.X + (Math.Cos(angle) * ringR);
            var y = center.Y + (Math.Sin(angle) * ringR);
            var ch = MakeText(bottomArc[i].ToString(), s_monoFont, 8.8, FontWeight.SemiBold, textColor);
            var rot = Matrix.CreateTranslation(-ch.Width * 0.5, -ch.Height * 0.5)
                * Matrix.CreateRotation(angle - (Math.PI * 0.5))
                * Matrix.CreateTranslation(x, y);
            using (ctx.PushTransform(rot))
            {
                ctx.DrawText(ch, new Point(0, 0));
            }
        }

        // 3 o'clock & 9 o'clock accent dots
        var dotBrush = new SolidColorBrush(textColor);
        ctx.DrawEllipse(dotBrush, null, new Point(center.X - ringR, center.Y), 1.8, 1.8);
        ctx.DrawEllipse(dotBrush, null, new Point(center.X + ringR, center.Y), 1.8, 1.8);

        // Center engraved TKCode Arc emblem
        DrawTkCodeEmblem(ctx, center, radius * 0.30, p.InkPrimary, p.BgStart);
    }

    private static void DrawQrCode(DrawingContext ctx, string url, Rect rect)
    {
        var rrect = new RoundedRect(rect, 8);
        ctx.DrawRectangle(Brushes.White, null, rrect);
        var encoded = QrEncoder.TryEncode(url, QrErrorCorrectionLevel.Medium);
        if (!encoded.IsSuccess || encoded.Matrix is null)
        {
            return;
        }

        var matrix = encoded.Matrix;
        var pad = 7.0;
        var inner = rect.Width - (pad * 2);
        var cell = inner / matrix.Size;
        var dark = new SolidColorBrush(Color.Parse("#0d0e12"));

        for (var y = 0; y < matrix.Size; y++)
        {
            for (var x = 0; x < matrix.Size; x++)
            {
                if (matrix[x, y])
                {
                    ctx.FillRectangle(dark, new Rect(rect.X + pad + (x * cell), rect.Y + pad + (y * cell), cell + 0.35, cell + 0.35));
                }
            }
        }
    }

    private static void DrawCardBorder(DrawingContext ctx, Rect bounds, double radius, CardPalette p)
    {
        var penBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(p.BorderLight, 0),
                new GradientStop(p.BorderDark, 0.5),
                new GradientStop(p.BorderLight, 1),
            },
        };
        var inset = bounds.Deflate(1);
        if (radius > 0)
        {
            ctx.DrawRectangle(null, new Pen(penBrush, 2.0), new RoundedRect(inset, radius));
        }
        else
        {
            ctx.DrawRectangle(null, new Pen(penBrush, 2.0), inset);
        }
    }

    private static void DrawPosterBackdrop(DrawingContext ctx, int width, int height, string seed, CardPalette p)
    {
        var rect = new Rect(0, 0, width, height);
        var bg = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#0a0a0f"), 0),
                new GradientStop(Color.Parse("#111119"), 0.5),
                new GradientStop(Color.Parse("#09090d"), 1),
            },
        };
        ctx.FillRectangle(bg, rect);

        // Ambient tier glow behind card
        var glow = new RadialGradientBrush
        {
            Center = new RelativePoint(0.5, 0.45, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.5, 0.45, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.55, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.55, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.FromArgb(0x22, p.Accent.R, p.Accent.G, p.Accent.B), 0),
                new GradientStop(Colors.Transparent, 1),
            },
        };
        ctx.FillRectangle(glow, rect);

        DrawGuillocheWaves(ctx, rect, seed + ":poster", Color.FromArgb(0x16, p.InkMuted.R, p.InkMuted.G, p.InkMuted.B), lines: 22, rightHalfBias: false);
    }

    private static void DrawCardShadow(DrawingContext ctx, Rect rect, double radius)
    {
        for (var i = 5; i >= 1; i--)
        {
            var expand = i * 8.0;
            var offsetY = i * 4.5;
            var alpha = (byte)(18 - (i * 2));
            var shadowRect = new Rect(rect.X - (expand * 0.5), rect.Y + offsetY, rect.Width + expand, rect.Height + (expand * 0.5));
            ctx.DrawRectangle(new SolidColorBrush(Color.FromArgb(alpha, 0, 0, 0)), null, new RoundedRect(shadowRect, radius + (i * 2)));
        }
    }

    private static FormattedText MakeText(string text, FontFamily family, double size, FontWeight weight, Color color) =>
        new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(family, FontStyle.Normal, weight), size, new SolidColorBrush(color));

    private static string FormatSpacedDigits(string digits) => string.Join(' ', digits.ToCharArray());

    private static string FormatContributionSummary(ContributorStats stats)
    {
        if (stats.MergedPrs > 0)
        {
            return $"{stats.WeightedScore} PTS · {stats.MergedPrs} PR";
        }

        if (stats.Commits > 0)
        {
            return $"{stats.WeightedScore} PTS · {stats.Commits} COMMITS";
        }

        return $"{stats.WeightedScore} PTS · {stats.Issues} ISSUES";
    }

    private static string Truncate(string s, int max) =>
        s.Length <= max ? s : string.Concat(s.AsSpan(0, max - 1).TrimEnd(), "…");

    private static uint FnvHash(string s)
    {
        var hash = 2166136261u;
        foreach (var ch in s)
        {
            hash ^= ch;
            hash *= 16777619u;
        }

        return hash;
    }
}
