using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using TKCode.Arc.Gallery.Shell;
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

    private static readonly object s_textureCacheLock = new();
    private static readonly Dictionary<string, LinkedListNode<(string Key, TextureImage Value)>> s_textureCache = new(StringComparer.Ordinal);
    private static readonly LinkedList<(string Key, TextureImage Value)> s_textureLru = new();
    private static readonly SolidColorBrush s_qrDarkBrush = new(Color.Parse("#0d0e12"));
    private static volatile int s_extractFormat; // 0 = unknown, 1 = Rgba8888, 2 = Bgra8888
    private static readonly FontFamily s_sansFont = new("Inter, Microsoft YaHei, PingFang SC, Noto Sans CJK SC, sans-serif");
    private static readonly FontFamily s_monoFont = new("Geist Mono, JetBrains Mono, Cascadia Mono, Consolas, monospace");
    private static readonly Typeface s_sansRegular = new(s_sansFont, FontStyle.Normal, FontWeight.Normal);
    private static readonly Typeface s_sansMedium = new(s_sansFont, FontStyle.Normal, FontWeight.Medium);
    private static readonly Typeface s_sansSemiBold = new(s_sansFont, FontStyle.Normal, FontWeight.SemiBold);
    private static readonly Typeface s_sansBold = new(s_sansFont, FontStyle.Normal, FontWeight.Bold);
    private static readonly Typeface s_monoRegular = new(s_monoFont, FontStyle.Normal, FontWeight.Normal);
    private static readonly Typeface s_monoMedium = new(s_monoFont, FontStyle.Normal, FontWeight.Medium);
    private static readonly Typeface s_monoSemiBold = new(s_monoFont, FontStyle.Normal, FontWeight.SemiBold);
    private static readonly Typeface s_monoBold = new(s_monoFont, FontStyle.Normal, FontWeight.Bold);
    private static readonly Vector128<byte> s_bgraToRgbaMask = Vector128.Create((byte)2, 1, 0, 3, 6, 5, 4, 7, 10, 9, 8, 11, 14, 13, 12, 15);

    // Static cached brushed-metal hairline geometries (2 draw calls instead of 158 per card texture).
    private static readonly Lazy<(StreamGeometry Light, StreamGeometry Dark)> s_brushGeometries = new(BuildBrushGeometries);

    // Static normalized (unit-radius) TKCode Arc emblem geometries — transformed per draw call instead of rebuilding 3 paths each time.
    private static readonly Lazy<(StreamGeometry OuterArch, StreamGeometry InnerArch, StreamGeometry Diamond)> s_unitEmblemGeometries = new(BuildUnitEmblemGeometries);

    // Per-tier cached Avalonia brushes, pens, and holographic seal character glyphs (eliminates ~50+ brush/pen + 31 HarfBuzz allocations per card).
    private static readonly object s_tierPaintsLock = new();
    private static readonly Dictionary<string, TierPaints> s_tierPaints = new(StringComparer.Ordinal);
    private static readonly Pen s_backdropRosetteMinorPen = new(new SolidColorBrush(Color.FromArgb(0x05, 0xFF, 0xFF, 0xFF)), 0.85);
    private static readonly Pen s_backdropRosetteMajorPen = new(new SolidColorBrush(Color.FromArgb(0x0B, 0xFF, 0xFF, 0xFF)), 0.95);

    internal readonly record struct CardPalette(
        bool IsDark,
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
        Color RingMajor,
        Color RingMinor,
        Color StripeBg,
        Color SealFill,
        Color EmbossShadow,
        Color EmbossHighlight,
        ColorF RimColor3D,
        float Metalness,
        float Roughness,
        float EnvMapIntensity);

    /// <summary>Exact 3-tier metallic finishes aligned with the Obsidian / Titanium Silver / Champagne Amber design.</summary>
    internal static CardPalette PaletteFor(string tier) => tier switch
    {
        ContributorTier.Obsidian => new CardPalette(
            IsDark: true,
            BgStart: Color.Parse("#101014"),
            BgMid: Color.Parse("#17151a"),
            BgEnd: Color.Parse("#0c0c10"),
            HighlightTint: Color.Parse("#26f2c690"),
            BorderLight: Color.Parse("#44ffd6aa"),
            BorderDark: Color.Parse("#22544434"),
            InkPrimary: Color.Parse("#f2c690"),
            InkSecondary: Color.Parse("#eedbc2"),
            InkMuted: Color.Parse("#a88e70"),
            Accent: Color.Parse("#ff9d52"),
            RingMajor: Color.Parse("#1af2c28a"),
            RingMinor: Color.Parse("#0af2c28a"),
            StripeBg: Color.Parse("#050507"),
            SealFill: Color.Parse("#1c1814"),
            EmbossShadow: Color.Parse("#d8000000"),
            EmbossHighlight: Color.Parse("#38ffe4c0"),
            RimColor3D: ColorF.FromHex(0x6e563f),
            Metalness: 0.42f,
            Roughness: 0.30f,
            EnvMapIntensity: 1.15f),
        ContributorTier.Titanium => new CardPalette(
            IsDark: false,
            BgStart: Color.Parse("#d9dbdf"),
            BgMid: Color.Parse("#d3d5d9"),
            BgEnd: Color.Parse("#c4c7cd"),
            HighlightTint: Color.Parse("#55ffffff"),
            BorderLight: Color.Parse("#b8ffffff"),
            BorderDark: Color.Parse("#3424252a"),
            InkPrimary: Color.Parse("#24252a"),
            InkSecondary: Color.Parse("#36383d"),
            InkMuted: Color.Parse("#6a6c72"),
            Accent: Color.Parse("#18181b"),
            RingMajor: Color.Parse("#1424262c"),
            RingMinor: Color.Parse("#0824262c"),
            StripeBg: Color.Parse("#1a1a1d"),
            SealFill: Color.Parse("#c9cbcf"),
            EmbossShadow: Color.Parse("#24000000"),
            EmbossHighlight: Color.Parse("#ccffffff"),
            RimColor3D: ColorF.FromHex(0xd0d4dc),
            Metalness: 0.56f,
            Roughness: 0.25f,
            EnvMapIntensity: 0.95f),
        _ => new CardPalette(
            IsDark: false,
            BgStart: Color.Parse("#d3b574"),
            BgMid: Color.Parse("#c9a967"),
            BgEnd: Color.Parse("#b5924f"),
            HighlightTint: Color.Parse("#48fff4d6"),
            BorderLight: Color.Parse("#99fff0cd"),
            BorderDark: Color.Parse("#3846300a"),
            InkPrimary: Color.Parse("#35280f"),
            InkSecondary: Color.Parse("#3b2e14"),
            InkMuted: Color.Parse("#6b5528"),
            Accent: Color.Parse("#2b1f09"),
            RingMajor: Color.Parse("#14503810"),
            RingMinor: Color.Parse("#08503810"),
            StripeBg: Color.Parse("#1c170e"),
            SealFill: Color.Parse("#c0a05d"),
            EmbossShadow: Color.Parse("#2a46300a"),
            EmbossHighlight: Color.Parse("#80fff4d6"),
            RimColor3D: ColorF.FromHex(0xd2b068),
            Metalness: 0.54f,
            Roughness: 0.26f,
            EnvMapIntensity: 0.95f),
    };

    /// <summary>Renders the metallic front face as an Avalonia <see cref="RenderTargetBitmap"/>.</summary>
    public static RenderTargetBitmap RenderFrontBitmap(
        ContributorCard card,
        string languageTag,
        int width = CardPixelWidth,
        int height = CardPixelHeight,
        bool lite = false)
    {
        var rtb = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        using (var ctx = rtb.CreateDrawingContext())
        {
            var scaleX = width / (double)CardPixelWidth;
            var scaleY = height / (double)CardPixelHeight;
            using (ctx.PushTransform(Matrix.CreateScale(scaleX, scaleY)))
            {
                DrawFrontCard(ctx, card, languageTag, roundedClip: false, lite: lite);
            }
        }

        return rtb;
    }

    /// <summary>Renders the metallic back face as an Avalonia <see cref="RenderTargetBitmap"/>.</summary>
    public static RenderTargetBitmap RenderBackBitmap(
        ContributorCard card,
        string languageTag,
        int width = CardPixelWidth,
        int height = CardPixelHeight,
        bool lite = false)
    {
        var rtb = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        using (var ctx = rtb.CreateDrawingContext())
        {
            var scaleX = width / (double)CardPixelWidth;
            var scaleY = height / (double)CardPixelHeight;
            using (ctx.PushTransform(Matrix.CreateScale(scaleX, scaleY)))
            {
                DrawBackCard(ctx, card, languageTag, roundedClip: false, lite: lite);
            }
        }

        return rtb;
    }

    /// <summary>Returns a cached RGBA8 <see cref="TextureImage"/> for <see cref="TKCode.Arc.Graphics3D"/> PBR card materials.
    /// Reads pixels directly from the rendered Skia surface without PNG compression/decompression overhead.</summary>
    /// <param name="flipY">When true, stores rows bottom-to-top so 3D <see cref="Texture"/> instances can set
    /// <see cref="Texture.FlipY"/> to <c>false</c> and skip an extra full-image CPU row-flip copy on upload.</param>
    public static TextureImage GetCardTextureImage(ContributorCard card, bool front, string languageTag, bool hiRes = true, bool flipY = false)
    {
        var key = BuildTextureCacheKey(card, front, languageTag, hiRes, flipY);
        if (TryGetCachedTexture(key, out var cached))
        {
            return cached;
        }

        // Exact 1:1 1000x631 native coordinate space on WASM avoids fractional Skia scaling blur on 1px hairlines/text
        // and cuts texture memory/upload bandwidth by 31% compared to 1200x757 while staying oversampled on screen.
        var w = hiRes ? (GalleryHost.IsWeb ? CardPixelWidth : 1400) : 512;
        var h = (int)Math.Round(w * (CardPixelHeight / (double)CardPixelWidth));
        using var rtb = front
            ? RenderFrontBitmap(card, languageTag, w, h, lite: !hiRes)
            : RenderBackBitmap(card, languageTag, w, h, lite: !hiRes);
        var image = ExtractRgba8(rtb, w, h, card.Tier, flipY);
        PutCachedTexture(key, image);
        return image;
    }

    /// <summary>Tries to fetch an already-rasterized card texture without triggering Skia drawing.</summary>
    internal static bool TryGetCachedCardTextureImage(
        ContributorCard card,
        bool front,
        string languageTag,
        bool hiRes,
        bool flipY,
        out TextureImage image) =>
        TryGetCachedTexture(BuildTextureCacheKey(card, front, languageTag, hiRes, flipY), out image);

    private static string BuildTextureCacheKey(ContributorCard card, bool front, string languageTag, bool hiRes, bool flipY) =>
        $"{card.CardNo}:{(front ? 'F' : 'B')}:{(hiRes ? 'H' : 'L')}:{(flipY ? 'Y' : 'N')}:{languageTag}:{card.VerifyCode}";

    private static bool TryGetCachedTexture(string key, out TextureImage image)
    {
        lock (s_textureCacheLock)
        {
            if (s_textureCache.TryGetValue(key, out var node))
            {
                if (!ReferenceEquals(node, s_textureLru.First))
                {
                    s_textureLru.Remove(node);
                    s_textureLru.AddFirst(node);
                }

                image = node.Value.Value;
                return true;
            }
        }

        image = null!;
        return false;
    }

    private static void PutCachedTexture(string key, TextureImage image)
    {
        var maxEntries = GalleryHost.IsWeb ? 40 : 120;
        lock (s_textureCacheLock)
        {
            if (s_textureCache.TryGetValue(key, out var existing))
            {
                existing.Value = (key, image);
                if (!ReferenceEquals(existing, s_textureLru.First))
                {
                    s_textureLru.Remove(existing);
                    s_textureLru.AddFirst(existing);
                }

                return;
            }

            var node = s_textureLru.AddFirst((key, image));
            s_textureCache[key] = node;
            while (s_textureCache.Count > maxEntries && s_textureLru.Last is { } tail)
            {
                s_textureCache.Remove(tail.Value.Key);
                s_textureLru.RemoveLast();
            }
        }
    }

    /// <summary>Renders the dark textured rosette backdrop used behind the standalone hero card (<c>/c/{slug}</c>).</summary>
    public static RenderTargetBitmap RenderHeroBackdropBitmap(string seed, int width, int height)
    {
        var rtb = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        using (var ctx = rtb.CreateDrawingContext())
        {
            DrawRosetteBackdrop(ctx, width, height, seed + "/hero", Math.Max(width * 0.42, height * 0.72), width * 0.5, height * 0.5);
        }

        return rtb;
    }

    /// <summary>Renders the 2400×1260 landscape social/OG card PNG with embedded <c>TKCode-Card-Proof</c>.</summary>
    public static byte[] ExportSocialOgPng(ContributorCard card, ContributorJwks jwks, string languageTag)
    {
        const int w = 2400;
        const int h = 1260;
        using var rtb = new RenderTargetBitmap(new PixelSize(w, h), new Vector(96, 96));
        using (var ctx = rtb.CreateDrawingContext())
        {
            DrawRosetteBackdrop(ctx, w, h, card.PatternSeed + "/og", w * 0.52, w * 0.5, h * 0.5);

            var cardW = 1600.0;
            var cardH = cardW * CardPixelHeight / CardPixelWidth;
            var ox = (w - cardW) * 0.5;
            var oy = (h - cardH) * 0.5;

            DrawCardShadow(ctx, new Rect(ox, oy, cardW, cardH), 44);
            using (ctx.PushTransform(Matrix.CreateScale(cardW / CardPixelWidth, cardH / CardPixelHeight) * Matrix.CreateTranslation(ox, oy)))
            {
                DrawFrontCard(ctx, card, languageTag, roundedClip: true, lite: false);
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
            DrawRosetteBackdrop(ctx, w, h, card.PatternSeed + "/poster", h * 0.44, w * 0.5, h * 0.48);

            var cardW = 1172.0;
            var cardH = cardW * CardPixelHeight / CardPixelWidth;
            var ox = (w - cardW) * 0.5;
            var topY = 112.0;
            var gap = 64.0;
            var bottomY = topY + cardH + gap;

            DrawCardShadow(ctx, new Rect(ox, topY, cardW, cardH), 34);
            using (ctx.PushTransform(Matrix.CreateScale(cardW / CardPixelWidth, cardH / CardPixelHeight) * Matrix.CreateTranslation(ox, topY)))
            {
                DrawFrontCard(ctx, card, languageTag, roundedClip: true, lite: false);
            }

            DrawCardShadow(ctx, new Rect(ox, bottomY, cardW, cardH), 34);
            using (ctx.PushTransform(Matrix.CreateScale(cardW / CardPixelWidth, cardH / CardPixelHeight) * Matrix.CreateTranslation(ox, bottomY)))
            {
                DrawBackCard(ctx, card, languageTag, roundedClip: true, lite: false);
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

    /// <summary>Extracts tightly packed RGBA8 bytes directly from a <see cref="RenderTargetBitmap"/> without PNG roundtripping.</summary>
    private static TextureImage ExtractRgba8(RenderTargetBitmap rtb, int width, int height, string tier, bool flipY)
    {
        var rowBytes = width * 4;
        var formatHint = s_extractFormat;

        if (formatHint != 2)
        {
            try
            {
                using var staging = new WriteableBitmap(new PixelSize(width, height), new Vector(96, 96), PixelFormats.Rgba8888, AlphaFormat.Unpremul);
                using var locked = staging.Lock();
                rtb.CopyPixels(locked);

                var rgba = CopyLockedRows(locked.Address, locked.RowBytes, rowBytes, height, flipY);
                var mid = ((height / 2) * rowBytes) + ((width / 2) * 4) + 3;
                if (rgba[mid] > 0 || rgba[3] > 0)
                {
                    s_extractFormat = 1;
                    return new TextureImage(width, height, rgba);
                }
            }
            catch (NotSupportedException)
            {
                s_extractFormat = 2;
            }
            catch (InvalidOperationException)
            {
                s_extractFormat = 2;
            }
        }

        try
        {
            using var stagingBgra = new WriteableBitmap(new PixelSize(width, height), new Vector(96, 96), PixelFormats.Bgra8888, AlphaFormat.Premul);
            using var locked = stagingBgra.Lock();
            rtb.CopyPixels(locked);

            var rgba = CopyLockedRows(locked.Address, locked.RowBytes, rowBytes, height, flipY);
            var mid = ((height / 2) * rowBytes) + ((width / 2) * 4) + 3;
            if (rgba[mid] > 0 || rgba[3] > 0)
            {
                s_extractFormat = 2;
                // SIMD-accelerated BGRA -> RGBA swizzle (4 pixels per WASM/x64/Arm64 Vector128 shuffle)
                SwizzleBgraToRgba(rgba);
                return new TextureImage(width, height, rgba);
            }
        }
        catch (NotSupportedException)
        {
        }
        catch (InvalidOperationException)
        {
        }

        // Fallback for headless unit tests without Skia
        return CreateHeadlessFallbackTexture(tier, 16, 10);
    }

    private static byte[] CopyLockedRows(IntPtr srcBase, int srcStride, int rowBytes, int height, bool flipY)
    {
        var rgba = new byte[rowBytes * height];
        if (!flipY && srcStride == rowBytes)
        {
            Marshal.Copy(srcBase, rgba, 0, rgba.Length);
            return rgba;
        }

        for (var y = 0; y < height; y++)
        {
            var destRow = flipY ? (height - 1 - y) : y;
            Marshal.Copy(IntPtr.Add(srcBase, y * srcStride), rgba, destRow * rowBytes, rowBytes);
        }

        return rgba;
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

    private static void DrawFrontCard(DrawingContext ctx, ContributorCard card, string languageTag, bool roundedClip, bool lite)
    {
        var p = PaletteFor(card.Tier);
        var paints = GetTierPaints(card.Tier, p);
        var bounds = new Rect(0, 0, CardPixelWidth, CardPixelHeight);
        using var clip = roundedClip ? ctx.PushClip(new RoundedRect(bounds, 38)) : default;

        DrawMetallicBase(ctx, bounds, card.PatternSeed, paints, front: true, lite: lite);

        // Top-left: Engraved TKCode Arc vector emblem + brand wordmark
        DrawTkCodeEmblem(ctx, new Point(82, 82), 20, paints.InkPrimary, paints.BgStartBrush);
        DrawEmbossedText(ctx, "TKCODE · ARC", s_sansFont, 22, FontWeight.Bold, new Point(116, 68), paints.InkPrimary, paints, lite);

        // Top-right: Official contributor label
        var officialText = languageTag switch
        {
            "zh-CN" => "官方贡献者",
            "zh-TW" => "官方貢獻者",
            _ => "OFFICIAL CONTRIBUTOR",
        };
        var officialFt = MakeText(officialText, s_sansFont, 17.5, FontWeight.Medium, paints.InkMuted);
        ctx.DrawText(officialFt, new Point(CardPixelWidth - 64 - officialFt.Width, 70));

        // Avatar tile (rounded square with metallic bezel)
        DrawAvatar(ctx, card, new Rect(64, 152, 86, 86), paints);

        // Right prismatic holographic circular medallion
        DrawHolographicSeal(ctx, new Point(876, 219), 64, card.FormattedCardNo, paints, lite);

        // Card serial number (No. 0 0 0 1)
        var noPrefix = MakeText("No.", s_monoFont, 32, FontWeight.Normal, paints.InkMuted);
        ctx.DrawText(noPrefix, new Point(64, 294));
        DrawEmbossedText(ctx, FormatSpacedDigits(card.FormattedCardNo), s_monoFont, 38, FontWeight.SemiBold, new Point(64 + noPrefix.Width + 14, 290), paints.InkPrimary, paints, lite);

        // Contributor display name (uppercase, trimmed to fit safely)
        var displayName = card.DisplayName.Trim().ToUpperInvariant();
        if (displayName.Length > 24)
        {
            displayName = string.Concat(displayName.AsSpan(0, 23).TrimEnd(), "…");
        }

        var nameSize = displayName.Length > 16 ? 34 : 40;
        DrawEmbossedText(ctx, displayName, s_sansFont, nameSize, FontWeight.Bold, new Point(64, 366), paints.InkPrimary, paints, lite);

        // Localized geek role title
        var roleFt = MakeText(card.RoleTitleForLanguage(languageTag), s_sansFont, 21.5, FontWeight.Medium, paints.InkSecondary);
        ctx.DrawText(roleFt, new Point(64, 422));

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

        ctx.DrawText(MakeText(sinceLabel, s_sansFont, 14.5, FontWeight.Medium, paints.InkMuted), new Point(64, labelY));
        ctx.DrawText(MakeText($"{card.FirstVersion}   {card.FirstContributionAt}", s_monoFont, 19.5, FontWeight.Medium, paints.InkSecondary), new Point(64, valueY));

        var midX = 338.0;
        ctx.DrawText(MakeText(scoreLabel, s_sansFont, 14.5, FontWeight.Medium, paints.InkMuted), new Point(midX, labelY));
        ctx.DrawText(MakeText(FormatContributionSummary(card.Stats), s_monoFont, 19.5, FontWeight.Medium, paints.InkSecondary), new Point(midX, valueY));

        var verFt = MakeText(verifiedLabel, s_sansFont, 14.5, FontWeight.SemiBold, paints.Accent);
        ctx.DrawText(verFt, new Point(CardPixelWidth - 64 - verFt.Width, labelY));

        var handleFt = MakeText($"@{card.Login}", s_monoFont, 19.5, FontWeight.Medium, paints.InkSecondary);
        ctx.DrawText(handleFt, new Point(CardPixelWidth - 64 - handleFt.Width, valueY));

        // Ultra-fine bottom security micro-printing band (skipped in lite 512px background cards)
        if (!lite)
        {
            var microUnit = $"TKCODE.ARC CONTRIBUTOR NO.{card.FormattedCardNo} · DOCS.TKCODE.SI/C/{card.Login.ToUpperInvariant()} · ";
            var microText = string.Concat(microUnit, microUnit, microUnit);
            var microFt = MakeText(microText, s_monoFont, 9.2, FontWeight.Normal, paints.MicroFrontBrush);
            using (ctx.PushClip(new Rect(62, 578, CardPixelWidth - 124, 20)))
            {
                ctx.DrawText(microFt, new Point(62, 580));
            }
        }

        DrawCardBorder(ctx, bounds, roundedClip ? 38 : 0, paints);
    }

    private static void DrawBackCard(DrawingContext ctx, ContributorCard card, string languageTag, bool roundedClip, bool lite)
    {
        var p = PaletteFor(card.Tier);
        var paints = GetTierPaints(card.Tier, p);
        var bounds = new Rect(0, 0, CardPixelWidth, CardPixelHeight);
        using var clip = roundedClip ? ctx.PushClip(new RoundedRect(bounds, 38)) : default;

        DrawMetallicBase(ctx, bounds, card.PatternSeed + "B", paints, front: false, lite: lite);

        // Top glossy magnetic security stripe
        var stripeRect = new Rect(0, 44, CardPixelWidth, 74);
        ctx.FillRectangle(paints.StripeBrush, stripeRect);
        ctx.DrawLine(paints.StripeLinePen, new Point(0, 44), new Point(CardPixelWidth, 44));
        ctx.DrawLine(paints.StripeLinePen, new Point(0, 118), new Point(CardPixelWidth, 118));

        // Micro security strip under magnetic stripe
        if (!lite)
        {
            var secUnit = $"TKCODE VERIFIED · {card.VerifyCode} · ES256 · AIDOTNET/TKCODE.ARC · ";
            var secFt = MakeText(string.Concat(secUnit, secUnit, secUnit), s_monoFont, 9.2, FontWeight.Normal, paints.MicroBackBrush);
            using (ctx.PushClip(new Rect(62, 130, CardPixelWidth - 124, 18)))
            {
                ctx.DrawText(secFt, new Point(62, 131));
            }
        }

        // Section heading
        var builtTitle = languageTag switch
        {
            "zh-CN" => "我为 TKCODE.ARC 构建的",
            "zh-TW" => "我為 TKCODE.ARC 建構的",
            _ => "BUILT FOR TKCODE.ARC",
        };
        ctx.DrawText(MakeText(builtTitle, s_sansFont, 15, FontWeight.SemiBold, paints.InkMuted), new Point(64, 160));

        // Official contributions list (max 4, or 3 when Author's Note is present)
        var hasNote = !string.IsNullOrWhiteSpace(card.AuthorNote);
        var maxItems = hasNote ? 3 : 4;
        var y = 196.0;
        var shown = Math.Min(maxItems, card.Highlights.Count);
        for (var i = 0; i < shown; i++)
        {
            var item = card.Highlights[i];
            var tag = !string.IsNullOrWhiteSpace(item.Version) ? item.Version : item.Ref;
            var tagFt = MakeText(Truncate(tag, 18), s_monoFont, 13.5, FontWeight.Normal, paints.InkMuted);
            ctx.DrawText(tagFt, new Point(64, y + 3));

            var titleStr = Truncate(item.Title, 54);
            var titleFt = MakeText(titleStr, s_sansFont, 18.5, FontWeight.Medium, paints.InkSecondary);
            ctx.DrawText(titleFt, new Point(228, y));

            if (i == 0 && !string.IsNullOrWhiteSpace(item.Insight))
            {
                var insightFt = MakeText($"↳ {Truncate(item.Insight, 64)}", s_sansFont, 13.5, FontWeight.Normal, paints.InkMuted);
                ctx.DrawText(insightFt, new Point(228, y + 26));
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
            ctx.DrawText(MakeText(moreText, s_sansFont, 14.5, FontWeight.Normal, paints.InkMuted), new Point(64, y + 2));
            y += 28;
        }

        // Dual-track separated personal Author's Note (when provided via curation)
        if (hasNote)
        {
            var noteTop = Math.Max(y + 10, 386.0);
            var noteRect = new Rect(64, noteTop, CardPixelWidth - 128, 62);
            ctx.DrawRectangle(paints.NoteFillBrush, paints.NoteBorderPen, new RoundedRect(noteRect, 10));
            ctx.FillRectangle(paints.Accent, new Rect(64, noteTop + 10, 3.5, 42));

            var noteEyebrow = languageTag switch
            {
                "zh-CN" => "贡献者寄语",
                "zh-TW" => "貢獻者寄語",
                _ => "AUTHOR'S NOTE",
            };
            ctx.DrawText(MakeText(noteEyebrow, s_sansFont, 11.5, FontWeight.SemiBold, paints.Accent), new Point(80, noteTop + 8));
            ctx.DrawText(MakeText($"“{Truncate(card.AuthorNote!, 60)}”", s_sansFont, 16, FontWeight.Medium, paints.InkSecondary), new Point(80, noteTop + 28));
        }

        // Bottom strip: Scannable QR Code + Verify Code + Serial Number
        var qrRect = new Rect(64, 488, 96, 96);
        DrawQrCode(ctx, card.ShareUrl(ContributorDataStore.SiteOrigin), qrRect);

        var urlFt = MakeText($"docs.tkcode.si/c/{card.Login}", s_monoFont, 16, FontWeight.Normal, paints.InkMuted);
        ctx.DrawText(urlFt, new Point(180, 506));

        var codeFt = MakeText($"VERIFY  {card.VerifyCode}", s_monoFont, 20, FontWeight.Bold, paints.InkPrimary);
        ctx.DrawText(codeFt, new Point(180, 536));

        var noFt = MakeText($"No. {card.FormattedCardNo}", s_monoFont, 18, FontWeight.SemiBold, paints.InkMuted);
        var noX = CardPixelWidth - 64 - noFt.Width;
        DrawTkCodeEmblem(ctx, new Point(noX - 24, 548), 13, paints.InkMuted, paints.BgStartBrush);
        ctx.DrawText(noFt, new Point(noX, 538));

        DrawCardBorder(ctx, bounds, roundedClip ? 38 : 0, paints);
    }

    private static void DrawMetallicBase(DrawingContext ctx, Rect bounds, string seed, TierPaints paints, bool front, bool lite)
    {
        // Primary anodized / brushed metal gradient + soft studio vignette (cached per tier)
        ctx.FillRectangle(paints.BaseGradient, bounds);
        ctx.FillRectangle(paints.SheenBrush, bounds);

        // Batched horizontal brushed-metal hairlines (2 cached geometries -> 2 Skia draw calls total!)
        var (lightGeo, darkGeo) = s_brushGeometries.Value;
        ctx.DrawGeometry(null, paints.BrushLightPen, lightGeo);
        ctx.DrawGeometry(null, paints.BrushDarkPen, darkGeo);

        // Banknote rosette guilloché pattern (exact right-anchored concentric wave rosette)
        var cx = front ? bounds.Width * 0.86 : bounds.Width * 0.90;
        var cy = front ? bounds.Height * 0.50 : bounds.Height * 0.88;
        var r0 = front ? bounds.Height * 0.62 : bounds.Height * 0.36;
        DrawRosette(ctx, seed, cx, cy, r0, paints.RosetteMajorPen, paints.RosetteMinorPen, lite ? 10 : 20, lite ? 48 : 72);
    }

    private static (StreamGeometry Light, StreamGeometry Dark) BuildBrushGeometries()
    {
        var light = new StreamGeometry();
        var dark = new StreamGeometry();
        using (var lc = light.Open())
        using (var dc = dark.Open())
        {
            for (var y = 2; y < CardPixelHeight; y += 4)
            {
                var gc = ((y / 4) % 2 == 0) ? lc : dc;
                gc.BeginFigure(new Point(0, y), isFilled: false);
                gc.LineTo(new Point(CardPixelWidth, y));
                gc.EndFigure(isClosed: false);
            }
        }

        return (light, dark);
    }

    /// <summary>Draws concentric multi-petal banknote rosette lines matching <c>octoterm.si</c>'s <c>drawRosette</c>.
    /// Hoists angle trig out of the ring loop (23x fewer Sin/Cos evaluations on WASM).</summary>
    private static void DrawRosette(
        DrawingContext ctx,
        string seed,
        double cx,
        double cy,
        double r0,
        Pen majorPen,
        Pen minorPen,
        int rings,
        int steps)
    {
        var h = FnvHash(seed);
        var petals = 7 + (int)(h % 7);
        var turn = ((h >> 8) & 0xFFFF) / 65535.0 * Math.PI * 2.0;
        var depth = 0.07 + (((h >> 24) & 0xFF) / 255.0 * 0.05);

        var count = steps + 1;
        Span<double> cosT = count <= 160 ? stackalloc double[count] : new double[count];
        Span<double> sinT = count <= 160 ? stackalloc double[count] : new double[count];
        Span<double> sinPT = count <= 160 ? stackalloc double[count] : new double[count];
        Span<double> cosPT = count <= 160 ? stackalloc double[count] : new double[count];

        var stepRad = (Math.PI * 2.0) / steps;
        for (var i = 0; i <= steps; i++)
        {
            var t = i * stepRad;
            (sinT[i], cosT[i]) = Math.SinCos(t);
            (sinPT[i], cosPT[i]) = Math.SinCos(petals * t);
        }

        var invRings = 1.0 / Math.Max(1, rings - 1);
        var majorGeo = new StreamGeometry();
        var minorGeo = new StreamGeometry();
        using (var mj = majorGeo.Open())
        using (var mn = minorGeo.Open())
        {
            for (var k = 0; k < rings; k++)
            {
                var r = r0 * (0.30 + (0.70 * (k * invRings)));
                var ph = turn + (k * 0.17);
                var (sinPh, cosPh) = Math.SinCos(ph);
                var gc = (k % 4 == 0) ? mj : mn;

                for (var i = 0; i <= steps; i++)
                {
                    // sin(petals * t + ph) = sin(petals*t)*cos(ph) + cos(petals*t)*sin(ph)
                    var wave = (sinPT[i] * cosPh) + (cosPT[i] * sinPh);
                    var rr = r * (1.0 + (depth * wave));
                    var pt = new Point(cx + (rr * cosT[i]), cy + (rr * sinT[i]));
                    if (i == 0)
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
        }

        ctx.DrawGeometry(null, minorPen, minorGeo);
        ctx.DrawGeometry(null, majorPen, majorGeo);
    }

    private static void DrawRosetteBackdrop(DrawingContext ctx, double width, double height, string seed, double radius, double cx, double cy)
    {
        var rect = new Rect(0, 0, width, height);
        var bg = new RadialGradientBrush
        {
            Center = new RelativePoint(cx / Math.Max(1, width), cy / Math.Max(1, height), RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(cx / Math.Max(1, width), cy / Math.Max(1, height), RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.85, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.85, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#1c1c23"), 0),
                new GradientStop(Color.Parse("#0b0b0f"), 1),
            },
        };
        ctx.FillRectangle(bg, rect);
        DrawRosette(ctx, seed, cx, cy, radius, s_backdropRosetteMajorPen, s_backdropRosetteMinorPen, rings: 22, steps: 72);
    }

    private static void DrawEmbossedText(
        DrawingContext ctx,
        string text,
        FontFamily family,
        double size,
        FontWeight weight,
        Point pos,
        IBrush colorBrush,
        TierPaints paints,
        bool lite)
    {
        if (!lite)
        {
            ctx.DrawText(MakeText(text, family, size, weight, paints.EmbossShadow), new Point(pos.X, pos.Y + 1.6));
            ctx.DrawText(MakeText(text, family, size, weight, paints.EmbossHighlight), new Point(pos.X, pos.Y - 0.8));
        }

        ctx.DrawText(MakeText(text, family, size, weight, colorBrush), pos);
    }

    private static void DrawAvatar(DrawingContext ctx, ContributorCard card, Rect rect, TierPaints paints)
    {
        var rrect = new RoundedRect(rect, 14);
        ctx.DrawRectangle(paints.AvatarBackingBrush, null, rrect);

        var bmp = ContributorDataStore.TryGetAvatarBitmap(card);
        if (bmp is not null)
        {
            using (ctx.PushClip(rrect))
            {
                ctx.DrawImage(bmp, rect);
                // Subtle metallic integration glaze so colorful avatars harmonize with brushed metal
                ctx.FillRectangle(paints.AvatarGlazeBrush, rect);
            }
        }
        else
        {
            var initial = string.IsNullOrWhiteSpace(card.DisplayName)
                ? "?"
                : card.DisplayName.Trim()[0].ToString().ToUpperInvariant();
            ctx.DrawRectangle(paints.AvatarFallbackBrush, null, rrect);
            var ft = MakeText(initial, s_sansFont, 38, FontWeight.Bold, paints.InkPrimary);
            ctx.DrawText(ft, new Point(rect.X + ((rect.Width - ft.Width) * 0.5), rect.Y + ((rect.Height - ft.Height) * 0.5)));
        }

        ctx.DrawRectangle(null, paints.AvatarBorderPen, rrect);
    }

    private static (StreamGeometry OuterArch, StreamGeometry InnerArch, StreamGeometry Diamond) BuildUnitEmblemGeometries()
    {
        var arch = new StreamGeometry();
        using (var gc = arch.Open())
        {
            const double w = 0.88;
            const double mid = 0.08;
            const double bot = 0.86;
            gc.BeginFigure(new Point(-w, bot), isFilled: false);
            gc.LineTo(new Point(-w, mid));
            gc.ArcTo(new Point(w, mid), new Size(w, w * 1.02), 0, isLargeArc: false, SweepDirection.Clockwise);
            gc.LineTo(new Point(w, bot));
            gc.EndFigure(isClosed: false);
        }

        var inner = new StreamGeometry();
        using (var gc = inner.Open())
        {
            const double w = 0.52;
            const double mid = 0.12;
            const double bot = 0.86;
            gc.BeginFigure(new Point(-w, bot), isFilled: false);
            gc.LineTo(new Point(-w, mid));
            gc.ArcTo(new Point(w, mid), new Size(w, w * 1.02), 0, isLargeArc: false, SweepDirection.Clockwise);
            gc.LineTo(new Point(w, bot));
            gc.EndFigure(isClosed: false);
        }

        var diamond = new StreamGeometry();
        using (var gc = diamond.Open())
        {
            const double d = 0.24;
            const double cy = 0.10;
            gc.BeginFigure(new Point(0, cy - d), isFilled: true);
            gc.LineTo(new Point(d, cy));
            gc.LineTo(new Point(0, cy + d));
            gc.LineTo(new Point(-d, cy));
            gc.EndFigure(isClosed: true);
        }

        return (arch, inner, diamond);
    }

    /// <summary>Draws the engraved vector TKCode Arc emblem (a geometric arch framing a precision arc diamond)
    /// by scaling static pre-built unit geometries instead of allocating 3 paths per call.</summary>
    private static void DrawTkCodeEmblem(DrawingContext ctx, Point center, double radius, IBrush inkBrush, IBrush cutoutBrush)
    {
        var (outerArch, innerArch, diamond) = s_unitEmblemGeometries.Value;
        var invRadius = 1.0 / Math.Max(radius, 1.0);
        var outerThickness = Math.Max(1.6, radius * 0.14) * invRadius;
        var innerThickness = Math.Max(1.3, radius * 0.11) * invRadius;

        var transform = Matrix.CreateScale(radius, radius) * Matrix.CreateTranslation(center.X, center.Y);
        using (ctx.PushTransform(transform))
        {
            ctx.DrawGeometry(null, new Pen(inkBrush, outerThickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), outerArch);
            ctx.DrawGeometry(null, new Pen(inkBrush, innerThickness, lineCap: PenLineCap.Round), innerArch);
            ctx.DrawGeometry(inkBrush, null, diamond);
            ctx.DrawEllipse(cutoutBrush, null, new Point(0, 0.10), 0.24 * 0.28, 0.24 * 0.28);
        }
    }

    private static void DrawHolographicSeal(DrawingContext ctx, Point center, double radius, string formattedCardNo, TierPaints paints, bool lite)
    {
        // Prismatic diffraction grating ring sweep (cached brushes/pens per tier)
        ctx.DrawEllipse(paints.SealFillBrush, null, center, radius, radius);
        ctx.DrawEllipse(paints.HoloFillBrush, paints.HoloBorderPen, center, radius, radius);

        // Concentric diffraction micro-rings
        ctx.DrawEllipse(null, paints.SealRingOuterPen, center, radius * 0.72, radius * 0.72);
        ctx.DrawEllipse(paints.SealInnerFillBrush, paints.SealRingInnerPen, center, radius * 0.48, radius * 0.48);

        if (!lite)
        {
            // Upright top & bottom perimeter arcs using cached single-character FormattedText glyphs (zero HarfBuzz shaping!)
            var ringR = radius * 0.855;

            const string topArc = "TKCODE · ARC · VERIFIED";
            const double topSpan = 2.40;
            const double topStart = (-Math.PI * 0.5) - (topSpan * 0.5);
            var topStep = topSpan / (topArc.Length - 1);
            for (var i = 0; i < topArc.Length; i++)
            {
                var angle = topStart + (i * topStep);
                var (sinA, cosA) = Math.SinCos(angle);
                var x = center.X + (cosA * ringR);
                var y = center.Y + (sinA * ringR);
                var ch = paints.GetSealGlyph(topArc[i]);
                var rot = Matrix.CreateTranslation(-ch.Width * 0.5, -ch.Height * 0.5)
                    * Matrix.CreateRotation(angle + (Math.PI * 0.5))
                    * Matrix.CreateTranslation(x, y);
                using (ctx.PushTransform(rot))
                {
                    ctx.DrawText(ch, new Point(0, 0));
                }
            }

            var bottomArc = $"NO. {formattedCardNo}";
            const double botSpan = 1.06;
            const double botStart = (Math.PI * 0.5) + (botSpan * 0.5);
            var botStep = botSpan / (bottomArc.Length - 1);
            for (var i = 0; i < bottomArc.Length; i++)
            {
                var angle = botStart - (i * botStep);
                var (sinA, cosA) = Math.SinCos(angle);
                var x = center.X + (cosA * ringR);
                var y = center.Y + (sinA * ringR);
                var ch = paints.GetSealGlyph(bottomArc[i]);
                var rot = Matrix.CreateTranslation(-ch.Width * 0.5, -ch.Height * 0.5)
                    * Matrix.CreateRotation(angle - (Math.PI * 0.5))
                    * Matrix.CreateTranslation(x, y);
                using (ctx.PushTransform(rot))
                {
                    ctx.DrawText(ch, new Point(0, 0));
                }
            }

            ctx.DrawEllipse(paints.SealTextBrush, null, new Point(center.X - ringR, center.Y), 1.7, 1.7);
            ctx.DrawEllipse(paints.SealTextBrush, null, new Point(center.X + ringR, center.Y), 1.7, 1.7);
        }

        // Center engraved TKCode Arc emblem
        DrawTkCodeEmblem(ctx, center, radius * 0.29, paints.InkPrimary, paints.SealFillBrush);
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

        // Merge contiguous horizontal dark modules into one StreamGeometry (1 Skia draw call instead of ~400 FillRectangles).
        var qrGeo = new StreamGeometry();
        using (var gc = qrGeo.Open())
        {
            for (var y = 0; y < matrix.Size; y++)
            {
                var py = rect.Y + pad + (y * cell);
                var py2 = py + cell + 0.35;
                var x = 0;
                while (x < matrix.Size)
                {
                    if (!matrix[x, y])
                    {
                        x++;
                        continue;
                    }

                    var runStart = x;
                    while (x < matrix.Size && matrix[x, y])
                    {
                        x++;
                    }

                    var px = rect.X + pad + (runStart * cell);
                    var px2 = rect.X + pad + (x * cell) + 0.35;
                    gc.BeginFigure(new Point(px, py), isFilled: true);
                    gc.LineTo(new Point(px2, py));
                    gc.LineTo(new Point(px2, py2));
                    gc.LineTo(new Point(px, py2));
                    gc.EndFigure(isClosed: true);
                }
            }
        }

        ctx.DrawGeometry(s_qrDarkBrush, null, qrGeo);
    }

    private static void DrawCardBorder(DrawingContext ctx, Rect bounds, double radius, TierPaints paints)
    {
        var inset = bounds.Deflate(1);
        if (radius > 0)
        {
            ctx.DrawRectangle(null, paints.CardBorderPen, new RoundedRect(inset, radius));
        }
        else
        {
            ctx.DrawRectangle(null, paints.CardBorderPen, inset);
        }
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

    private static void SwizzleBgraToRgba(Span<byte> buffer)
    {
        var i = 0;
        if (Vector128.IsHardwareAccelerated)
        {
            var limit = buffer.Length - 16;
            ref var start = ref MemoryMarshal.GetReference(buffer);
            for (; i <= limit; i += 16)
            {
                var vec = Vector128.LoadUnsafe(ref start, (nuint)i);
                Vector128.Shuffle(vec, s_bgraToRgbaMask).StoreUnsafe(ref start, (nuint)i);
            }
        }
        else if (BitConverter.IsLittleEndian)
        {
            // 64-bit SWAR fallback (2 pixels per op, 4x unrolled = 8 pixels/iter) — ~4x faster in WASM interpreter
            var ulongs = MemoryMarshal.Cast<byte, ulong>(buffer);
            var j = 0;
            var unrollLimit = ulongs.Length - 4;
            for (; j <= unrollLimit; j += 4)
            {
                var v0 = ulongs[j];
                var v1 = ulongs[j + 1];
                var v2 = ulongs[j + 2];
                var v3 = ulongs[j + 3];
                ulongs[j] = (v0 & 0xFF00FF00_FF00FF00UL) | ((v0 & 0x00FF0000_00FF0000UL) >> 16) | ((v0 & 0x000000FF_000000FFUL) << 16);
                ulongs[j + 1] = (v1 & 0xFF00FF00_FF00FF00UL) | ((v1 & 0x00FF0000_00FF0000UL) >> 16) | ((v1 & 0x000000FF_000000FFUL) << 16);
                ulongs[j + 2] = (v2 & 0xFF00FF00_FF00FF00UL) | ((v2 & 0x00FF0000_00FF0000UL) >> 16) | ((v2 & 0x000000FF_000000FFUL) << 16);
                ulongs[j + 3] = (v3 & 0xFF00FF00_FF00FF00UL) | ((v3 & 0x00FF0000_00FF0000UL) >> 16) | ((v3 & 0x000000FF_000000FFUL) << 16);
            }

            for (; j < ulongs.Length; j++)
            {
                var v = ulongs[j];
                ulongs[j] = (v & 0xFF00FF00_FF00FF00UL) | ((v & 0x00FF0000_00FF0000UL) >> 16) | ((v & 0x000000FF_000000FFUL) << 16);
            }

            i = ulongs.Length * 8;
        }

        for (; i <= buffer.Length - 4; i += 4)
        {
            (buffer[i], buffer[i + 2]) = (buffer[i + 2], buffer[i]);
        }
    }

    private static FormattedText MakeText(string text, FontFamily family, double size, FontWeight weight, Color color) =>
        new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, GetTypeface(family, weight), size, new SolidColorBrush(color));

    private static FormattedText MakeText(string text, FontFamily family, double size, FontWeight weight, IBrush brush) =>
        new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, GetTypeface(family, weight), size, brush);

    private static TierPaints GetTierPaints(string tier, CardPalette p)
    {
        lock (s_tierPaintsLock)
        {
            if (!s_tierPaints.TryGetValue(tier, out var paints))
            {
                paints = new TierPaints(p);
                s_tierPaints[tier] = paints;
            }

            return paints;
        }
    }

    private sealed class TierPaints
    {
        private readonly object _glyphLock = new();
        private readonly Dictionary<char, FormattedText> _sealGlyphs = [];

        public TierPaints(CardPalette p)
        {
            BgStartBrush = new SolidColorBrush(p.BgStart);
            InkPrimary = new SolidColorBrush(p.InkPrimary);
            InkSecondary = new SolidColorBrush(p.InkSecondary);
            InkMuted = new SolidColorBrush(p.InkMuted);
            Accent = new SolidColorBrush(p.Accent);
            EmbossShadow = new SolidColorBrush(p.EmbossShadow);
            EmbossHighlight = new SolidColorBrush(p.EmbossHighlight);
            MicroFrontBrush = new SolidColorBrush(Color.FromArgb(0x48, p.InkMuted.R, p.InkMuted.G, p.InkMuted.B));
            MicroBackBrush = new SolidColorBrush(Color.FromArgb(0x52, p.InkMuted.R, p.InkMuted.G, p.InkMuted.B));

            BaseGradient = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.04, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.96, 1.0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(p.BgStart, 0.0),
                    new GradientStop(p.BgMid, 0.50),
                    new GradientStop(p.BgEnd, 1.0),
                },
            };

            SheenBrush = new RadialGradientBrush
            {
                Center = new RelativePoint(0.56, 0.34, RelativeUnit.Relative),
                GradientOrigin = new RelativePoint(0.56, 0.34, RelativeUnit.Relative),
                RadiusX = new RelativeScalar(0.58, RelativeUnit.Relative),
                RadiusY = new RelativeScalar(0.72, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(p.HighlightTint, 0.0),
                    new GradientStop(Color.FromArgb(0, p.HighlightTint.R, p.HighlightTint.G, p.HighlightTint.B), 1.0),
                },
            };

            var lightAlpha = p.IsDark ? (byte)0x0A : (byte)0x18;
            var darkAlpha = p.IsDark ? (byte)0x12 : (byte)0x0C;
            BrushLightPen = new Pen(new SolidColorBrush(Color.FromArgb(lightAlpha, 0xFF, 0xFF, 0xFF)), 1.0);
            BrushDarkPen = new Pen(new SolidColorBrush(Color.FromArgb(darkAlpha, 0x00, 0x00, 0x00)), 1.0);
            RosetteMajorPen = new Pen(new SolidColorBrush(p.RingMajor), 0.95);
            RosetteMinorPen = new Pen(new SolidColorBrush(p.RingMinor), 0.85);

            var borderBrush = new LinearGradientBrush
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
            CardBorderPen = new Pen(borderBrush, 2.0);

            StripeBrush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0.2, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(p.StripeBg, 0),
                    new GradientStop(Color.Parse("#19191f"), 0.35),
                    new GradientStop(p.StripeBg, 0.7),
                    new GradientStop(Color.Parse("#040406"), 1),
                },
            };
            StripeLinePen = new Pen(new SolidColorBrush(Color.FromArgb(0x28, p.Accent.R, p.Accent.G, p.Accent.B)), 1);

            var noteFill = p.IsDark ? Color.FromArgb(0x28, 0x00, 0x00, 0x00) : Color.FromArgb(0x16, 0x00, 0x00, 0x00);
            NoteFillBrush = new SolidColorBrush(noteFill);
            NoteBorderPen = new Pen(new SolidColorBrush(Color.FromArgb(0x45, p.Accent.R, p.Accent.G, p.Accent.B)), 1);

            AvatarBackingBrush = new SolidColorBrush(p.IsDark ? Color.Parse("#161518") : Color.Parse("#c2c4c8"));
            AvatarGlazeBrush = new SolidColorBrush(p.IsDark ? Color.FromArgb(0x14, 0x10, 0x0E, 0x0C) : Color.FromArgb(0x10, 0x20, 0x20, 0x24));
            AvatarFallbackBrush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(p.BgMid, 0),
                    new GradientStop(p.BgEnd, 1),
                },
            };
            AvatarBorderPen = new Pen(new SolidColorBrush(p.BorderLight), 1.6);

            SealFillBrush = new SolidColorBrush(p.SealFill);
            SealInnerFillBrush = new SolidColorBrush(Color.FromArgb(0xCC, p.SealFill.R, p.SealFill.G, p.SealFill.B));
            var holoAlpha = p.IsDark ? (byte)0x56 : (byte)0x42;
            HoloFillBrush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.08, 0.05, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.92, 0.95, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(holoAlpha, 0xFF, 0xB8, 0x6C), 0.00),
                    new GradientStop(Color.FromArgb(holoAlpha, 0xF4, 0x72, 0xB6), 0.24),
                    new GradientStop(Color.FromArgb(holoAlpha, 0x60, 0xD5, 0xFF), 0.50),
                    new GradientStop(Color.FromArgb(holoAlpha, 0x5E, 0xEA, 0xB4), 0.74),
                    new GradientStop(Color.FromArgb(holoAlpha, 0xFF, 0xC8, 0x70), 1.00),
                },
            };
            HoloBorderPen = new Pen(new SolidColorBrush(p.BorderLight), 1.5);
            SealRingOuterPen = new Pen(new SolidColorBrush(Color.FromArgb(0x48, p.InkPrimary.R, p.InkPrimary.G, p.InkPrimary.B)), 0.9);
            SealRingInnerPen = new Pen(new SolidColorBrush(Color.FromArgb(0x38, p.InkPrimary.R, p.InkPrimary.G, p.InkPrimary.B)), 0.9);
            SealTextBrush = new SolidColorBrush(Color.FromArgb(0xD2, p.InkPrimary.R, p.InkPrimary.G, p.InkPrimary.B));
        }

        public SolidColorBrush BgStartBrush { get; }
        public SolidColorBrush InkPrimary { get; }
        public SolidColorBrush InkSecondary { get; }
        public SolidColorBrush InkMuted { get; }
        public SolidColorBrush Accent { get; }
        public SolidColorBrush EmbossShadow { get; }
        public SolidColorBrush EmbossHighlight { get; }
        public SolidColorBrush MicroFrontBrush { get; }
        public SolidColorBrush MicroBackBrush { get; }
        public LinearGradientBrush BaseGradient { get; }
        public RadialGradientBrush SheenBrush { get; }
        public Pen BrushLightPen { get; }
        public Pen BrushDarkPen { get; }
        public Pen RosetteMajorPen { get; }
        public Pen RosetteMinorPen { get; }
        public Pen CardBorderPen { get; }
        public LinearGradientBrush StripeBrush { get; }
        public Pen StripeLinePen { get; }
        public SolidColorBrush NoteFillBrush { get; }
        public Pen NoteBorderPen { get; }
        public SolidColorBrush AvatarBackingBrush { get; }
        public SolidColorBrush AvatarGlazeBrush { get; }
        public LinearGradientBrush AvatarFallbackBrush { get; }
        public Pen AvatarBorderPen { get; }
        public SolidColorBrush SealFillBrush { get; }
        public SolidColorBrush SealInnerFillBrush { get; }
        public LinearGradientBrush HoloFillBrush { get; }
        public Pen HoloBorderPen { get; }
        public Pen SealRingOuterPen { get; }
        public Pen SealRingInnerPen { get; }
        public SolidColorBrush SealTextBrush { get; }

        public FormattedText GetSealGlyph(char ch)
        {
            lock (_glyphLock)
            {
                if (!_sealGlyphs.TryGetValue(ch, out var ft))
                {
                    ft = MakeText(ch.ToString(), s_monoFont, 8.2, FontWeight.SemiBold, SealTextBrush);
                    _sealGlyphs[ch] = ft;
                }

                return ft;
            }
        }
    }

    private static Typeface GetTypeface(FontFamily family, FontWeight weight)
    {
        var isMono = ReferenceEquals(family, s_monoFont);
        return weight switch
        {
            FontWeight.Bold => isMono ? s_monoBold : s_sansBold,
            FontWeight.SemiBold => isMono ? s_monoSemiBold : s_sansSemiBold,
            FontWeight.Medium => isMono ? s_monoMedium : s_sansMedium,
            _ => isMono ? s_monoRegular : s_sansRegular,
        };
    }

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
