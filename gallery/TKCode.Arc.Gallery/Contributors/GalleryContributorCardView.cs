using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using TKCode.Arc.DesignTokens;
using TKCode.Arc.Gallery.Localization;
using TKCode.Arc.Gallery.Shell;
using TKCode.Arc.Primitives;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>
/// Shareable individual contributor card detail page (<c>/c/{slug}</c>):
/// 3D PBR hero card stage (360° orbit + 180° flip + deal replay), dual-format anti-forgery PNG export
/// (<c>card.png</c> and <c>og.png</c>), live offline ES256 signature verification banner, official contribution
/// highlights, and separated Author's Note.
/// </summary>
public sealed class GalleryContributorCardView : UserControl
{
    private readonly GalleryShell _shell;
    private readonly ContributorCard? _card;
    private readonly ContributorsDeckStage? _heroStage;
    private readonly TextBlock _statusText;
    private readonly Border _jwksPanel;

    public GalleryContributorCardView(GalleryShell shell, string slug)
    {
        _shell = shell;
        _card = ContributorDataStore.FindBySlug(slug);
        _statusText = GalleryUi.Text(string.Empty, ArcDesignTokenKind.TextSecondary, 13);
        _statusText.HorizontalAlignment = HorizontalAlignment.Center;
        _statusText.IsVisible = false;

        _jwksPanel = BuildJwksPanel();
        _jwksPanel.IsVisible = false;

        if (_card is null)
        {
            Content = BuildNotFound(slug);
            return;
        }

        var card = _card;
        var column = new StackPanel { Spacing = 28 };

        // 1. Top breadcrumb bar
        var backBtn = new Button
        {
            Variant = ButtonVariant.Ghost,
            Size = ControlSize.Small,
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribBackToDeck, ArcIcons.ArrowLeft),
        };
        backBtn.Click += (_, _) => _shell.Navigate(GalleryRoute.Contributors);

        var ghBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Small,
            Content = GallerySite.Labelled(GalleryShellLangResourceKind.ContribOpenGitHub, ArcIcons.ArrowUpRight),
        };
        ghBtn.Click += (_, _) =>
        {
            if (Uri.TryCreate(card.ProfileUrl, UriKind.Absolute, out var uri))
            {
                GallerySite.Open(this, uri);
            }
        };

        var crumbTitle = GalleryUi.Mono($"No. {card.FormattedCardNo}  ·  @{card.Login}", ArcDesignTokenKind.TextMuted, 13);
        crumbTitle.VerticalAlignment = VerticalAlignment.Center;
        crumbTitle.HorizontalAlignment = HorizontalAlignment.Center;

        var topRow = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(backBtn, Dock.Left);
        DockPanel.SetDock(ghBtn, Dock.Right);
        topRow.Children.Add(backBtn);
        topRow.Children.Add(ghBtn);
        topRow.Children.Add(crumbTitle);
        column.Children.Add(topRow);

        // 2. Full-width rosette-textured obsidian hero stage with transparent 3D PBR metallic card
        _heroStage = new ContributorsDeckStage(singleCardMode: true) { Height = 480 };
        _heroStage.SetCards([card], initialIndex: 0);
        var heroBackdrop = new Image
        {
            Source = ContributorCardArt.RenderHeroBackdropBitmap(
                card.PatternSeed,
                GalleryHost.IsWeb ? 960 : 1280,
                GalleryHost.IsWeb ? 400 : 520),
            Stretch = Stretch.UniformToFill,
            IsHitTestVisible = false,
        };
        var heroLayers = new Grid { Height = 480 };
        heroLayers.Children.Add(heroBackdrop);
        heroLayers.Children.Add(_heroStage);
        var stageFrame = new Border
        {
            CornerRadius = new CornerRadius(18),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Child = heroLayers,
            Background = new SolidColorBrush(Color.Parse("#0b0b0f")),
            BorderBrush = new SolidColorBrush(Color.Parse("#1effffff")),
        };
        column.Children.Add(stageFrame);

        // 3. Action bar (Flip, Replay 3D Deal, Export Dual-Sided PNG, Export Social OG PNG, Copy Link, Share on X)
        var flipBtn = new Button
        {
            Variant = ButtonVariant.Primary,
            Size = ControlSize.Medium,
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribFlipCard, ArcIcons.RefreshCw),
        };
        flipBtn.Click += (_, _) => _heroStage.ToggleFlip();

        var replayBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Medium,
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribReplayDeal, ArcIcons.Sparkles),
        };
        replayBtn.Click += (_, _) => _heroStage.DealOut();

        var saveDualBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Medium,
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribSaveDualPng, ArcIcons.Download),
        };
        saveDualBtn.Click += async (_, _) => await ExportPngAsync(dualSided: true);

        var saveOgBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Medium,
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribSaveOgPng, ArcIcons.Image),
        };
        saveOgBtn.Click += async (_, _) => await ExportPngAsync(dualSided: false);

        var copyLinkBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Medium,
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribCopyShareLink, ArcIcons.Copy),
        };
        copyLinkBtn.Click += async (_, _) =>
        {
            var shareUrl = card.ShareUrl(ContributorDataStore.SiteOrigin);
            await ArcClipboard.CopyTextAsync(this, shareUrl);
            ShowStatus(GalleryText.Get(GalleryShellLangResourceKind.Copied) + $" · {shareUrl}");
        };

        var shareXBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Medium,
            Content = GallerySite.Labelled(GalleryShellLangResourceKind.ContribShareX, ArcIcons.ArrowUpRight),
        };
        shareXBtn.Click += (_, _) =>
        {
            var text = $"My official TKCode.Arc Contributor Card No.{card.FormattedCardNo} ({card.Stats.WeightedScore} PTS) · Verified ES256";
            var url = card.ShareUrl(ContributorDataStore.SiteOrigin);
            var intent = new Uri($"https://x.com/intent/tweet?text={Uri.EscapeDataString(text)}&url={Uri.EscapeDataString(url)}");
            GallerySite.Open(this, intent);
        };

        var actionRow = new WrapPanel
        {
            Orientation = Orientation.Horizontal,
            ItemSpacing = 10,
            LineSpacing = 10,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        actionRow.Children.Add(flipBtn);
        actionRow.Children.Add(replayBtn);
        actionRow.Children.Add(saveDualBtn);
        actionRow.Children.Add(saveOgBtn);
        actionRow.Children.Add(copyLinkBtn);
        actionRow.Children.Add(shareXBtn);
        column.Children.Add(actionRow);
        column.Children.Add(_statusText);

        // 4. Live cryptographic ES256 verification banner
        column.Children.Add(BuildVerificationBanner(card));
        column.Children.Add(_jwksPanel);

        // 5. Dual-track Author's Note (visually separated from immutable official highlights)
        if (!string.IsNullOrWhiteSpace(card.AuthorNote))
        {
            column.Children.Add(BuildAuthorNotePanel(card.AuthorNote));
        }

        // 6. Official verified contributions list
        column.Children.Add(BuildOfficialContributionsSection(card));

        // 7. Identity binding & curation note
        column.Children.Add(BuildBindingExplainer(card));

        column.Children.Add(GallerySiteFooter.Create(_shell));
        Content = GallerySite.Page(column, out _);
    }

    public ContributorCard? Card => _card;

    private async Task ExportPngAsync(bool dualSided)
    {
        if (_card is null)
        {
            return;
        }

        try
        {
            var lang = GalleryText.CurrentLanguage;
            var bytes = dualSided
                ? ContributorCardArt.ExportDualSidedPosterPng(_card, ContributorDataStore.Jwks, lang)
                : ContributorCardArt.ExportSocialOgPng(_card, ContributorDataStore.Jwks, lang);
            var fileName = dualSided
                ? $"tkcode-arc-card-{_card.FormattedCardNo}-{_card.Login}.png"
                : $"tkcode-arc-og-{_card.FormattedCardNo}-{_card.Login}.png";
            var saved = await ContributorExportHelper.SavePngAsync(this, fileName, bytes);
            if (saved)
            {
                ShowStatus($"{GalleryText.Get(GalleryShellLangResourceKind.ContribExportSuccess)} ({fileName})");
            }
        }
        catch (Exception ex)
        {
            ShowStatus($"{GalleryText.Get(GalleryShellLangResourceKind.Failed)}: {ex.Message}");
        }
    }

    private void ShowStatus(string text)
    {
        _statusText.Text = text;
        _statusText.IsVisible = !string.IsNullOrWhiteSpace(text);
    }

    private Control BuildVerificationBanner(ContributorCard card)
    {
        var verification = ContributorCrypto.VerifyCard(card, ContributorDataStore.Jwks);
        var ok = verification.IsAuthentic;

        var icon = new ArcGlyph
        {
            Data = ok ? ArcIcons.ShieldCheck : ArcIcons.CircleAlert,
            Size = 18,
            Foreground = new SolidColorBrush(Color.Parse(ok ? "#34d399" : "#f87171")),
            VerticalAlignment = VerticalAlignment.Center,
        };

        var titleKind = ok
            ? GalleryShellLangResourceKind.ContribVerifiedHeadline
            : GalleryShellLangResourceKind.ContribTamperedHeadline;
        var title = GallerySite.Text(titleKind, ArcDesignTokenKind.Foreground, 14.5, FontWeight.SemiBold);
        var meta = GalleryUi.Mono($"{card.VerifyCode}  ·  KID: {card.KeyId}  ·  UID: {card.GithubUserId}", ArcDesignTokenKind.TextMuted, 12);

        var leftText = new StackPanel { Spacing = 3 };
        leftText.Children.Add(title);
        leftText.Children.Add(meta);

        var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(icon);
        left.Children.Add(leftText);

        var verifyPageBtn = new Button
        {
            Variant = ButtonVariant.Ghost,
            Size = ControlSize.Small,
            Content = GallerySite.Labelled(GalleryShellLangResourceKind.ContribOpenVerifyPage, null),
        };
        verifyPageBtn.Click += (_, _) => _shell.Navigate(GalleryRoute.ContributorsVerify);

        var jwksBtn = new Button
        {
            Variant = ButtonVariant.Ghost,
            Size = ControlSize.Small,
            Content = GallerySite.Labelled(GalleryShellLangResourceKind.ContribViewJwks, null),
        };
        jwksBtn.Click += (_, _) => _jwksPanel.IsVisible = !_jwksPanel.IsVisible;

        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
        right.Children.Add(verifyPageBtn);
        right.Children.Add(jwksBtn);

        var row = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(right, Dock.Right);
        row.Children.Add(right);
        row.Children.Add(left);

        var banner = new Border
        {
            Padding = new Thickness(18, 14),
            CornerRadius = new CornerRadius(14),
            BorderThickness = new Thickness(1),
            Background = new SolidColorBrush(Color.Parse(ok ? "#1410b981" : "#18ef4444")),
            BorderBrush = new SolidColorBrush(Color.Parse(ok ? "#4210b981" : "#55ef4444")),
            Child = row,
        };
        return banner;
    }

    private Border BuildJwksPanel()
    {
        var json = ContributorDataStore.GetJwksJson();
        var heading = GalleryUi.Mono("/.well-known/tkcode-contributor-keys.json", ArcDesignTokenKind.TextMuted, 12);
        var copy = new CopyButton { Value = json, IsIconOnly = true };
        var top = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(copy, Dock.Right);
        top.Children.Add(copy);
        top.Children.Add(heading);

        var code = GalleryUi.Mono(json, ArcDesignTokenKind.TextSecondary, 12);
        code.TextWrapping = TextWrapping.Wrap;

        var stack = new StackPanel { Spacing = 8 };
        stack.Children.Add(top);
        stack.Children.Add(code);
        return GallerySite.Panel(stack, ArcDesignTokenKind.SurfaceMuted, padding: 14);
    }

    private static Control BuildAuthorNotePanel(string note)
    {
        var eyebrow = GallerySite.Text(GalleryShellLangResourceKind.ContribAuthorNoteLabel, ArcDesignTokenKind.TextMuted, 12, FontWeight.SemiBold);
        var quote = GalleryUi.Text($"“{note}”", ArcDesignTokenKind.Foreground, 15.5, FontWeight.Medium);
        quote.TextWrapping = TextWrapping.Wrap;
        var hint = GallerySite.Text(GalleryShellLangResourceKind.ContribAuthorNoteSeparation, ArcDesignTokenKind.TextMuted, 12);

        var stack = new StackPanel { Spacing = 6 };
        stack.Children.Add(eyebrow);
        stack.Children.Add(quote);
        stack.Children.Add(hint);
        return GallerySite.Panel(stack, ArcDesignTokenKind.Surface, padding: 18);
    }

    private Control BuildOfficialContributionsSection(ContributorCard card)
    {
        var heading = GallerySite.Text(GalleryShellLangResourceKind.ContribHighlightsTitle, ArcDesignTokenKind.Foreground, 20, FontWeight.SemiBold);
        var list = new StackPanel { Spacing = 10 };

        foreach (var item in card.Highlights)
        {
            var tagText = !string.IsNullOrWhiteSpace(item.Version) ? $"{item.Version} · {item.Ref}" : item.Ref;
            var badge = GalleryUi.Mono(tagText, ArcDesignTokenKind.TextMuted, 12);
            var date = GalleryUi.Mono(item.Date, ArcDesignTokenKind.TextMuted, 12);
            var title = GalleryUi.Text(item.Title, ArcDesignTokenKind.Foreground, 14.5, FontWeight.Medium);
            title.TextWrapping = TextWrapping.Wrap;

            var top = new DockPanel { LastChildFill = true };
            DockPanel.SetDock(date, Dock.Right);
            top.Children.Add(date);
            top.Children.Add(badge);

            var body = new StackPanel { Spacing = 4 };
            body.Children.Add(top);
            body.Children.Add(title);
            if (!string.IsNullOrWhiteSpace(item.Insight))
            {
                var insight = GalleryUi.Text($"↳ {item.Insight}", ArcDesignTokenKind.TextSecondary, 13);
                insight.TextWrapping = TextWrapping.Wrap;
                body.Children.Add(insight);
            }

            var panel = GallerySite.Panel(body, ArcDesignTokenKind.Surface, padding: 14);
            if (Uri.TryCreate(item.Url, UriKind.Absolute, out var uri))
            {
                panel.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);
                panel.PointerPressed += (_, _) => GallerySite.Open(this, uri);
            }

            list.Children.Add(panel);
        }

        var section = new StackPanel { Spacing = 14 };
        section.Children.Add(heading);
        section.Children.Add(list);
        return section;
    }

    private static Control BuildBindingExplainer(ContributorCard card)
    {
        var title = GallerySite.Text(GalleryShellLangResourceKind.ContribBindingTitle, ArcDesignTokenKind.Foreground, 15, FontWeight.SemiBold);
        var desc = GallerySite.Format(GalleryShellLangResourceKind.ContribBindingText, ArcDesignTokenKind.TextSecondary, 13.5, card.GithubUserId, ContributorDataset.DefaultRepository);
        desc.TextWrapping = TextWrapping.Wrap;
        var stack = new StackPanel { Spacing = 6 };
        stack.Children.Add(title);
        stack.Children.Add(desc);
        return GallerySite.Panel(stack, ArcDesignTokenKind.SurfaceMuted, padding: 16);
    }

    private Control BuildNotFound(string slug)
    {
        var title = GallerySite.Text(GalleryShellLangResourceKind.ContribCardNotFound, ArcDesignTokenKind.Foreground, 24, FontWeight.SemiBold);
        var sub = GalleryUi.Mono($"/c/{slug}", ArcDesignTokenKind.TextMuted, 13);
        var back = GallerySite.Action(GalleryShellLangResourceKind.ContribBackToDeck, ButtonVariant.Primary, () => _shell.Navigate(GalleryRoute.Contributors), ArcIcons.ArrowLeft);
        var stack = new StackPanel { Spacing = 16, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(24, 96) };
        stack.Children.Add(title);
        stack.Children.Add(sub);
        stack.Children.Add(back);
        return stack;
    }

    private static Control LabelWithLeadingIcon(GalleryShellLangResourceKind label, Geometry glyph)
    {
        var text = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        GalleryText.Bind(text, TextBlock.TextProperty, label);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(new ArcGlyph { Data = glyph, Size = 15, VerticalAlignment = VerticalAlignment.Center });
        row.Children.Add(text);
        return row;
    }
}
