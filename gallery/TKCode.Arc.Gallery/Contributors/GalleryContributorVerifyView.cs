using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using TKCode.Arc.DesignTokens;
using TKCode.Arc.Gallery.Localization;
using TKCode.Arc.Gallery.Shell;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>
/// Standalone anti-forgery verification center (<c>/contributors/verify</c>).
/// Supports offline pure-C# ECDSA P-256 (ES256) verification by short verification code (<c>ARC-XXXX-XXXXXX</c>),
/// GitHub handle, or uploaded exported PNG file (reading its embedded <c>iTXt</c> <c>TKCode-Card-Proof</c> chunk).
/// </summary>
public sealed class GalleryContributorVerifyView : UserControl
{
    private readonly GalleryShell _shell;
    private readonly Input _codeInput;
    private readonly Border _resultHost;

    public GalleryContributorVerifyView(GalleryShell shell)
    {
        _shell = shell;
        var column = new StackPanel { Spacing = 28 };

        var backBtn = new Button
        {
            Variant = ButtonVariant.Ghost,
            Size = ControlSize.Small,
            HorizontalAlignment = HorizontalAlignment.Left,
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribBackToDeck, ArcIcons.ArrowLeft),
        };
        backBtn.Click += (_, _) => _shell.Navigate(GalleryRoute.Contributors);

        var title = GallerySite.Text(GalleryShellLangResourceKind.ContribVerifyTitle, ArcDesignTokenKind.Foreground, 32, FontWeight.SemiBold);
        var subtitle = GallerySite.Text(GalleryShellLangResourceKind.ContribVerifySubtitle, ArcDesignTokenKind.TextSecondary, 15);
        subtitle.MaxWidth = 680;
        subtitle.HorizontalAlignment = HorizontalAlignment.Left;

        var header = new StackPanel { Spacing = 10 };
        header.Children.Add(backBtn);
        header.Children.Add(title);
        header.Children.Add(subtitle);
        column.Children.Add(header);

        // Two-pane verification tools: Short code / Handle vs Exported PNG Upload
        _codeInput = new Input
        {
            Size = ControlSize.Medium,
        };
        GalleryText.Bind(_codeInput, Input.PlaceholderProperty, GalleryShellLangResourceKind.ContribVerifyCodePlaceholder);

        var verifyCodeBtn = GallerySite.Action(
            GalleryShellLangResourceKind.ContribVerifyButton,
            ButtonVariant.Primary,
            () => RenderResult(ContributorDataStore.VerifyByCodeOrQuery(_codeInput.Text)),
            ArcIcons.ShieldCheck);

        var codePaneContent = new StackPanel { Spacing = 12 };
        codePaneContent.Children.Add(GallerySite.Text(GalleryShellLangResourceKind.ContribVerifyByCodeTitle, ArcDesignTokenKind.Foreground, 16, FontWeight.SemiBold));
        codePaneContent.Children.Add(GallerySite.Text(GalleryShellLangResourceKind.ContribVerifyByCodeHint, ArcDesignTokenKind.TextSecondary, 13.5));
        codePaneContent.Children.Add(_codeInput);
        codePaneContent.Children.Add(verifyCodeBtn);
        var codePane = GallerySite.Panel(codePaneContent, ArcDesignTokenKind.Surface, padding: 20);

        var pickPngBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Medium,
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribVerifyPickPng, ArcIcons.Upload),
        };
        pickPngBtn.Click += async (_, _) =>
        {
            var picked = await ContributorExportHelper.PickPngAsync(this);
            if (picked is { } file)
            {
                RenderResult(ContributorDataStore.VerifyPng(file.Bytes), file.FileName);
            }
        };

        var pngPaneContent = new StackPanel { Spacing = 12 };
        pngPaneContent.Children.Add(GallerySite.Text(GalleryShellLangResourceKind.ContribVerifyByPngTitle, ArcDesignTokenKind.Foreground, 16, FontWeight.SemiBold));
        pngPaneContent.Children.Add(GallerySite.Text(GalleryShellLangResourceKind.ContribVerifyByPngHint, ArcDesignTokenKind.TextSecondary, 13.5));
        pngPaneContent.Children.Add(pickPngBtn);
        var pngPane = GallerySite.Panel(pngPaneContent, ArcDesignTokenKind.Surface, padding: 20);

        var panes = new GalleryTwoPane { Spacing = 18 };
        panes.Children.Add(codePane);
        panes.Children.Add(pngPane);
        column.Children.Add(panes);

        _resultHost = new Border { IsVisible = false };
        column.Children.Add(_resultHost);

        // Public JWKS disclosure
        var jwksJson = ContributorDataStore.GetJwksJson();
        var jwksHeader = new DockPanel { LastChildFill = true };
        var copyJwks = new CopyButton { Value = jwksJson, IsIconOnly = true };
        DockPanel.SetDock(copyJwks, Dock.Right);
        jwksHeader.Children.Add(copyJwks);
        jwksHeader.Children.Add(GallerySite.Text(GalleryShellLangResourceKind.ContribPublicKeyTitle, ArcDesignTokenKind.Foreground, 15, FontWeight.SemiBold));

        var jwksText = GalleryUi.Mono(jwksJson, ArcDesignTokenKind.TextSecondary, 12);
        jwksText.TextWrapping = TextWrapping.Wrap;

        var jwksStack = new StackPanel { Spacing = 10 };
        jwksStack.Children.Add(jwksHeader);
        jwksStack.Children.Add(GalleryUi.Mono("/.well-known/tkcode-contributor-keys.json · ES256 (NIST P-256)", ArcDesignTokenKind.TextMuted, 12));
        jwksStack.Children.Add(jwksText);
        column.Children.Add(GallerySite.Panel(jwksStack, ArcDesignTokenKind.SurfaceMuted, padding: 18));

        column.Children.Add(GallerySiteFooter.Create(_shell));
        Content = GallerySite.Page(column, out _);
    }

    public Input CodeInput => _codeInput;

    public void RunCodeVerification(string query)
    {
        _codeInput.Text = query;
        RenderResult(ContributorDataStore.VerifyByCodeOrQuery(query));
    }

    private void RenderResult(CardVerificationResult result, string? fileName = null)
    {
        var ok = result.IsAuthentic;
        var accentHex = ok ? "#34d399" : "#f87171";

        var icon = new ArcGlyph
        {
            Data = ok ? ArcIcons.ShieldCheck : ArcIcons.CircleAlert,
            Size = 20,
            Foreground = new SolidColorBrush(Color.Parse(accentHex)),
            VerticalAlignment = VerticalAlignment.Center,
        };
        var heading = GallerySite.Text(
            ok ? GalleryShellLangResourceKind.ContribVerifiedHeadline : GalleryShellLangResourceKind.ContribTamperedHeadline,
            ArcDesignTokenKind.Foreground,
            16,
            FontWeight.SemiBold);

        var titleRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        titleRow.Children.Add(icon);
        titleRow.Children.Add(heading);

        var stack = new StackPanel { Spacing = 10 };
        stack.Children.Add(titleRow);

        if (!string.IsNullOrWhiteSpace(fileName))
        {
            stack.Children.Add(GalleryUi.Mono($"FILE: {fileName}", ArcDesignTokenKind.TextMuted, 12));
        }

        if (ok && result.Proof is { } proof)
        {
            var summary = GalleryUi.Mono(
                $"No. {proof.CardNo:D4}  ·  @{proof.Login} (UID {proof.GithubUserId})  ·  {proof.Tier.ToUpperInvariant()}  ·  {proof.Score} PTS",
                ArcDesignTokenKind.Foreground,
                13.5);
            summary.FontWeight = FontWeight.Medium;
            var sigInfo = GalleryUi.Mono($"CODE: {proof.VerifyCode}  ·  KID: {proof.KeyId}  ·  ISSUED: {proof.IssuedAt}", ArcDesignTokenKind.TextMuted, 12);
            stack.Children.Add(summary);
            stack.Children.Add(sigInfo);

            var openBtn = GallerySite.Action(
                GalleryShellLangResourceKind.ContribOpenCard,
                ButtonVariant.Secondary,
                () => _shell.Navigate(GalleryRoute.ContributorCard(proof.Login)),
                ArcIcons.ArrowUpRight,
                ControlSize.Small);
            openBtn.HorizontalAlignment = HorizontalAlignment.Left;
            stack.Children.Add(openBtn);
        }
        else if (!string.IsNullOrWhiteSpace(result.Detail))
        {
            var detail = GalleryUi.Text(result.Detail, ArcDesignTokenKind.TextSecondary, 13.5);
            detail.TextWrapping = TextWrapping.Wrap;
            stack.Children.Add(detail);
        }

        _resultHost.Padding = new Thickness(18, 16);
        _resultHost.CornerRadius = new CornerRadius(14);
        _resultHost.BorderThickness = new Thickness(1);
        _resultHost.Background = new SolidColorBrush(Color.Parse(ok ? "#1410b981" : "#18ef4444"));
        _resultHost.BorderBrush = new SolidColorBrush(Color.Parse(ok ? "#4410b981" : "#55ef4444"));
        _resultHost.Child = stack;
        _resultHost.IsVisible = true;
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
