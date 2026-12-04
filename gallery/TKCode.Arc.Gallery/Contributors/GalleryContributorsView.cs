using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using TKCode.Arc.DesignTokens;
using TKCode.Arc.Gallery.Localization;
using TKCode.Arc.Gallery.Shell;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>
/// Standalone Contributors Leaderboard &amp; 3D Metallic Card Deck page (<c>/contributors</c>).
/// Opens into the full-viewport <see cref="ContributorsDeckStage"/> in default <see cref="DeckLayoutMode.Wheel"/>
/// (卡夹) mode, with top toggle into the filterable Leaderboard Wall and instant jump to Verification or Card Detail.
/// </summary>
public sealed class GalleryContributorsView : Grid
{
    private readonly GalleryShell _shell;
    private readonly IReadOnlyList<ContributorCard> _allCards;
    private readonly ContributorsDeckStage _deckStage;
    private readonly Grid _deckContainer;
    private readonly ScrollViewer _wallScroll;
    private readonly GalleryGrid _wallGrid;
    private readonly Input _searchInput;

    // Mode pill buttons
    private readonly Button _btnStack;
    private readonly Button _btnWheel;
    private readonly Button _btnFan;
    private readonly Button _btnConstellation;
    private readonly Button _btnWall;

    // Bottom deck HUD controls
    private readonly TextBlock _hudNo;
    private readonly TextBlock _hudName;
    private readonly TextBlock _hudMeta;
    private readonly Button _hudDealBtn;
    private readonly Button _hudFlipBtn;
    private readonly Button _hudDetailBtn;
    private readonly Button _hudReturnBtn;

    // Wall tier filters
    private readonly Button _tierAll;
    private readonly Button _tierObsidian;
    private readonly Button _tierTitanium;
    private readonly Button _tierAmber;

    private bool _showingWall;
    private bool _wallBuilt;
    private string _tierFilter = "all";

    public GalleryContributorsView(GalleryShell shell)
    {
        _shell = shell;
        _allCards = ContributorDataStore.Dataset.Contributors;

        // 1. 3D Deck Stage container
        _deckStage = new ContributorsDeckStage(singleCardMode: false);
        _deckStage.ActiveCardChanged += SyncHudCard;
        _deckStage.HoldStateChanged += _ => SyncHudActions();
        _deckStage.DealStateChanged += _ => SyncHudActions();
        _deckStage.FlipStateChanged += _ => SyncHudActions();
        _deckStage.LayoutModeChanged += _ => SyncModeButtons();

        (_hudNo, _hudName, _hudMeta, _hudDealBtn, _hudFlipBtn, _hudDetailBtn, _hudReturnBtn, var bottomHud) = BuildBottomHud();
        _deckContainer = new Grid();
        _deckContainer.Children.Add(_deckStage);
        _deckContainer.Children.Add(bottomHud);

        // 2. Leaderboard Wall container
        (_wallScroll, _wallGrid, _tierAll, _tierObsidian, _tierTitanium, _tierAmber) = BuildWallView();
        _wallScroll.IsVisible = false;

        // 3. Top floating toolbar shared between 3D Deck and Leaderboard Wall
        (_btnStack, _btnWheel, _btnFan, _btnConstellation, _btnWall, _searchInput, var topBar) = BuildTopToolbar();

        Children.Add(_deckContainer);
        Children.Add(_wallScroll);
        Children.Add(topBar);

        _deckStage.SetCards(_allCards, initialIndex: 0);
        if (_allCards.Count > 0)
        {
            SyncHudCard(_allCards[0]);
        }

        SyncModeButtons();
        SyncHudActions();

        GalleryText.Track(this, () =>
        {
            if (_deckStage.ActiveCard is { } card)
            {
                SyncHudCard(card);
            }

            if (_showingWall)
            {
                RebuildWallCards();
            }
            else
            {
                _wallBuilt = false;
            }
        });
    }

    public ContributorsDeckStage DeckStage => _deckStage;

    public bool IsShowingWall => _showingWall;

    public void ShowWall(bool wall)
    {
        if (_showingWall == wall)
        {
            return;
        }

        _showingWall = wall;
        _deckContainer.IsVisible = !wall;
        _wallScroll.IsVisible = wall;
        SyncModeButtons();
        if (wall)
        {
            if (!_wallBuilt)
            {
                RebuildWallCards();
                _wallBuilt = true;
            }
        }
        else
        {
            _deckStage.Viewport.RequestRender();
        }
    }

    private (Button Stack, Button Wheel, Button Fan, Button Constellation, Button Wall, Input Search, Control Bar) BuildTopToolbar()
    {
        Button ModeBtn(GalleryShellLangResourceKind label, Action click, Geometry? icon = null)
        {
            var btn = new Button
            {
                Variant = ButtonVariant.Ghost,
                Size = ControlSize.Small,
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(12, 0),
                MinHeight = 32,
                Content = icon is null ? GallerySite.Labelled(label, null) : LabelWithLeadingIcon(label, icon),
            };
            btn.Click += (_, _) => click();
            return btn;
        }

        var btnStack = ModeBtn(GalleryShellLangResourceKind.ContribModeStack, () => { ShowWall(false); _deckStage.LayoutMode = DeckLayoutMode.Stack; });
        var btnWheel = ModeBtn(GalleryShellLangResourceKind.ContribModeWheel, () => { ShowWall(false); _deckStage.LayoutMode = DeckLayoutMode.Wheel; });
        var btnFan = ModeBtn(GalleryShellLangResourceKind.ContribModeFan, () => { ShowWall(false); _deckStage.LayoutMode = DeckLayoutMode.Fan; });
        var btnConstellation = ModeBtn(GalleryShellLangResourceKind.ContribModeConstellation, () => { ShowWall(false); _deckStage.LayoutMode = DeckLayoutMode.Constellation; });
        var btnWall = ModeBtn(GalleryShellLangResourceKind.ContribModeWall, () => ShowWall(true), ArcIcons.LayoutGrid);

        var sep = new Border
        {
            Width = 1,
            Height = 18,
            Margin = new Thickness(4, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Background = new SolidColorBrush(Color.Parse("#36ffffff")),
        };

        var pills = new WrapPanel
        {
            Orientation = Orientation.Horizontal,
            ItemSpacing = 4,
            LineSpacing = 4,
            VerticalAlignment = VerticalAlignment.Center,
        };
        pills.Children.Add(btnStack);
        pills.Children.Add(btnWheel);
        pills.Children.Add(btnFan);
        pills.Children.Add(btnConstellation);
        pills.Children.Add(sep);
        pills.Children.Add(btnWall);

        var pillFrame = new Border
        {
            Padding = new Thickness(5),
            CornerRadius = new CornerRadius(999),
            BorderThickness = new Thickness(1),
            Background = new SolidColorBrush(Color.Parse("#CC11131a")),
            BorderBrush = new SolidColorBrush(Color.Parse("#2Bffffff")),
            Child = pills,
            HorizontalAlignment = HorizontalAlignment.Center,
        };

        var search = new Input
        {
            Width = 210,
            Size = ControlSize.Small,
            VerticalAlignment = VerticalAlignment.Center,
        };
        GalleryText.Bind(search, Input.PlaceholderProperty, GalleryShellLangResourceKind.ContribSearchPlaceholder);
        search.TextChanged += (_, _) => OnSearchChanged(search.Text);

        var verifyBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Small,
            CornerRadius = new CornerRadius(999),
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribVerifyNav, ArcIcons.ShieldCheck),
            VerticalAlignment = VerticalAlignment.Center,
        };
        verifyBtn.Click += (_, _) => _shell.Navigate(GalleryRoute.ContributorsVerify);

        var right = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        right.Children.Add(search);
        right.Children.Add(verifyBtn);

        var row = new DockPanel
        {
            LastChildFill = true,
            Margin = new Thickness(20, 14, 20, 0),
            VerticalAlignment = VerticalAlignment.Top,
        };
        DockPanel.SetDock(right, Dock.Right);
        row.Children.Add(right);
        row.Children.Add(pillFrame);

        // On narrow viewports stack neatly
        row.SizeChanged += (_, e) =>
        {
            search.IsVisible = e.NewSize.Width >= 780;
        };

        return (btnStack, btnWheel, btnFan, btnConstellation, btnWall, search, row);
    }

    private (TextBlock No, TextBlock Name, TextBlock Meta, Button Deal, Button Flip, Button Detail, Button Return, Control Hud) BuildBottomHud()
    {
        var prevBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Small,
            CornerRadius = new CornerRadius(999),
            MinWidth = 34,
            Padding = new Thickness(0),
            Content = new ArcGlyph { Data = ArcIcons.ChevronLeft, Size = 15 },
        };
        prevBtn.Click += (_, _) => _deckStage.Step(-1);

        var nextBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Small,
            CornerRadius = new CornerRadius(999),
            MinWidth = 34,
            Padding = new Thickness(0),
            Content = new ArcGlyph { Data = ArcIcons.ChevronRight, Size = 15 },
        };
        nextBtn.Click += (_, _) => _deckStage.Step(1);

        var noText = new TextBlock
        {
            FontFamily = new FontFamily("Geist Mono, JetBrains Mono, Consolas, monospace"),
            FontSize = 13.5,
            FontWeight = FontWeight.SemiBold,
            Foreground = new SolidColorBrush(Color.Parse("#f2c882")),
            VerticalAlignment = VerticalAlignment.Center,
        };
        var nameText = new TextBlock
        {
            FontSize = 14,
            FontWeight = FontWeight.SemiBold,
            Foreground = new SolidColorBrush(Color.Parse("#f5f7fb")),
            VerticalAlignment = VerticalAlignment.Center,
        };
        var metaText = new TextBlock
        {
            FontFamily = new FontFamily("Geist Mono, JetBrains Mono, Consolas, monospace"),
            FontSize = 12.5,
            Foreground = new SolidColorBrush(Color.Parse("#9ca5b5")),
            VerticalAlignment = VerticalAlignment.Center,
        };

        var dealBtn = new Button
        {
            Variant = ButtonVariant.Primary,
            Size = ControlSize.Small,
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(16, 0),
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribDealCard, ArcIcons.Sparkles),
        };
        dealBtn.Click += (_, _) => _deckStage.DealOut();

        var flipBtn = new Button
        {
            Variant = ButtonVariant.Primary,
            Size = ControlSize.Small,
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(14, 0),
            Content = LabelWithLeadingIcon(GalleryShellLangResourceKind.ContribFlipCard, ArcIcons.RefreshCw),
            IsVisible = false,
        };
        flipBtn.Click += (_, _) => _deckStage.ToggleFlip();

        var detailBtn = new Button
        {
            Variant = ButtonVariant.Secondary,
            Size = ControlSize.Small,
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(14, 0),
            Content = GallerySite.Labelled(GalleryShellLangResourceKind.ContribOpenCard, ArcIcons.ArrowUpRight),
        };
        detailBtn.Click += (_, _) =>
        {
            if (_deckStage.ActiveCard is { } c)
            {
                _shell.Navigate(GalleryRoute.ContributorCard(c.Login));
            }
        };

        var returnBtn = new Button
        {
            Variant = ButtonVariant.Ghost,
            Size = ControlSize.Small,
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(12, 0),
            Content = GallerySite.Labelled(GalleryShellLangResourceKind.ContribReturnDeck, null),
            IsVisible = false,
        };
        returnBtn.Click += (_, _) => _deckStage.ReturnToDeck();

        var strip = new WrapPanel
        {
            Orientation = Orientation.Horizontal,
            ItemSpacing = 10,
            LineSpacing = 8,
            VerticalAlignment = VerticalAlignment.Center,
        };
        strip.Children.Add(prevBtn);
        strip.Children.Add(noText);
        strip.Children.Add(nameText);
        strip.Children.Add(metaText);
        strip.Children.Add(dealBtn);
        strip.Children.Add(flipBtn);
        strip.Children.Add(detailBtn);
        strip.Children.Add(returnBtn);
        strip.Children.Add(nextBtn);

        var pill = new Border
        {
            Padding = new Thickness(14, 8),
            CornerRadius = new CornerRadius(999),
            BorderThickness = new Thickness(1),
            Background = new SolidColorBrush(Color.Parse("#CC0e0e13")),
            BorderBrush = new SolidColorBrush(Color.Parse("#22ffffff")),
            Child = strip,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(16, 0, 16, 22),
        };

        return (noText, nameText, metaText, dealBtn, flipBtn, detailBtn, returnBtn, pill);
    }

    private (ScrollViewer Scroll, GalleryGrid Grid, Button All, Button Obsidian, Button Titanium, Button Amber) BuildWallView()
    {
        var dataset = ContributorDataStore.Dataset;
        var column = new StackPanel { Spacing = 28 };

        // Header banner
        var eyebrow = GalleryUi.Mono(dataset.Repository, ArcDesignTokenKind.TextMuted, 12.5);
        var title = GallerySite.Text(GalleryShellLangResourceKind.ContribTitle, ArcDesignTokenKind.Foreground, 34, FontWeight.SemiBold);
        var subtitle = GallerySite.Text(GalleryShellLangResourceKind.ContribSubtitle, ArcDesignTokenKind.TextSecondary, 15);
        subtitle.MaxWidth = 680;

        var obsCount = _allCards.Count(c => c.Tier == ContributorTier.Obsidian);
        var titCount = _allCards.Count(c => c.Tier == ContributorTier.Titanium);
        var ambCount = _allCards.Count(c => c.Tier == ContributorTier.Amber);

        var statsRow = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 12, LineSpacing = 10 };
        statsRow.Children.Add(StatChip(_allCards.Count.ToString(CultureInfo.InvariantCulture), GalleryShellLangResourceKind.ContribStatTotal));
        statsRow.Children.Add(StatChip(dataset.TotalWeightedScore.ToString(CultureInfo.InvariantCulture), GalleryShellLangResourceKind.ContribStatScore));
        statsRow.Children.Add(StatChip(obsCount.ToString(CultureInfo.InvariantCulture), GalleryShellLangResourceKind.ContribTierObsidian));
        statsRow.Children.Add(StatChip(titCount.ToString(CultureInfo.InvariantCulture), GalleryShellLangResourceKind.ContribTierTitanium));
        statsRow.Children.Add(StatChip(ambCount.ToString(CultureInfo.InvariantCulture), GalleryShellLangResourceKind.ContribTierAmber));

        var headerStack = new StackPanel { Spacing = 10, Margin = new Thickness(0, 56, 0, 0) };
        headerStack.Children.Add(eyebrow);
        headerStack.Children.Add(title);
        headerStack.Children.Add(subtitle);
        headerStack.Children.Add(statsRow);
        column.Children.Add(headerStack);

        // Tier filter strip
        Button TierButton(GalleryShellLangResourceKind label, string key)
        {
            var b = new Button
            {
                Variant = ButtonVariant.Secondary,
                Size = ControlSize.Small,
                CornerRadius = new CornerRadius(999),
                Content = GallerySite.Labelled(label, null),
            };
            b.Click += (_, _) =>
            {
                _tierFilter = key;
                SyncTierButtons();
                RebuildWallCards();
            };
            return b;
        }

        var tierAll = TierButton(GalleryShellLangResourceKind.FilterAll, "all");
        var tierObs = TierButton(GalleryShellLangResourceKind.ContribTierObsidian, ContributorTier.Obsidian);
        var tierTit = TierButton(GalleryShellLangResourceKind.ContribTierTitanium, ContributorTier.Titanium);
        var tierAmb = TierButton(GalleryShellLangResourceKind.ContribTierAmber, ContributorTier.Amber);

        var filterBar = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 8, LineSpacing = 8 };
        filterBar.Children.Add(tierAll);
        filterBar.Children.Add(tierObs);
        filterBar.Children.Add(tierTit);
        filterBar.Children.Add(tierAmb);
        column.Children.Add(filterBar);

        var wallGrid = new GalleryGrid { MinItemWidth = 300, MaxColumns = 3, Spacing = 16 };
        column.Children.Add(wallGrid);
        column.Children.Add(GallerySiteFooter.Create(_shell));

        var scroll = GallerySite.Page(column, out _);
        return (scroll, wallGrid, tierAll, tierObs, tierTit, tierAmb);
    }

    private void RebuildWallCards()
    {
        _wallGrid.Children.Clear();
        SyncTierButtons();
        var query = (_searchInput.Text ?? string.Empty).Trim();
        var lang = GalleryText.CurrentLanguage;

        foreach (var card in _allCards)
        {
            if (_tierFilter != "all" && !string.Equals(card.Tier, _tierFilter, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (query.Length > 0 && !MatchesQuery(card, query))
            {
                continue;
            }

            _wallGrid.Children.Add(BuildWallCardTile(card, lang));
        }

        if (_wallGrid.Children.Count == 0)
        {
            var empty = GallerySite.Text(GalleryShellLangResourceKind.ContribNoMatch, ArcDesignTokenKind.TextMuted, 14);
            empty.Margin = new Thickness(4, 16);
            _wallGrid.Children.Add(empty);
        }
    }

    private Control BuildWallCardTile(ContributorCard card, string lang)
    {
        var palette = ContributorCardArt.PaletteFor(card.Tier);
        var avatarBox = new Border
        {
            Width = 44,
            Height = 44,
            CornerRadius = new CornerRadius(10),
            ClipToBounds = true,
            BorderThickness = new Thickness(1),
            BorderBrush = new SolidColorBrush(palette.BorderLight),
            Background = new SolidColorBrush(palette.BgMid),
        };
        if (ContributorDataStore.TryGetAvatarBitmap(card) is { } bmp)
        {
            avatarBox.Child = new Image { Source = bmp, Stretch = Stretch.UniformToFill };
        }
        else
        {
            var initial = string.IsNullOrWhiteSpace(card.DisplayName) ? "?" : card.DisplayName[0].ToString().ToUpperInvariant();
            avatarBox.Child = new TextBlock
            {
                Text = initial,
                FontSize = 18,
                FontWeight = FontWeight.Bold,
                Foreground = new SolidColorBrush(palette.InkPrimary),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
        }

        var badgeColor = card.Tier switch
        {
            ContributorTier.Obsidian => Color.Parse("#f2c690"),
            ContributorTier.Titanium => Color.Parse("#94a3b8"),
            _ => Color.Parse("#c99d4b"),
        };
        var topRow = new DockPanel { LastChildFill = true };
        var noBadge = new Border
        {
            Padding = new Thickness(8, 3),
            CornerRadius = new CornerRadius(999),
            Background = new SolidColorBrush(Color.FromArgb(0x22, badgeColor.R, badgeColor.G, badgeColor.B)),
            BorderThickness = new Thickness(1),
            BorderBrush = new SolidColorBrush(Color.FromArgb(0x66, badgeColor.R, badgeColor.G, badgeColor.B)),
            VerticalAlignment = VerticalAlignment.Top,
            Child = new TextBlock
            {
                Text = $"No. {card.FormattedCardNo}",
                FontFamily = new FontFamily("Geist Mono, JetBrains Mono, Consolas, monospace"),
                FontSize = 11.5,
                FontWeight = FontWeight.SemiBold,
                Foreground = new SolidColorBrush(badgeColor),
            },
        };
        DockPanel.SetDock(noBadge, Dock.Right);
        DockPanel.SetDock(avatarBox, Dock.Left);

        var nameStack = new StackPanel { Spacing = 2, Margin = new Thickness(12, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
        var nameBlock = GalleryUi.Text(card.DisplayName, ArcDesignTokenKind.Foreground, 15.5, FontWeight.SemiBold);
        nameBlock.TextTrimming = TextTrimming.CharacterEllipsis;
        var handleBlock = GalleryUi.Mono($"@{card.Login}", ArcDesignTokenKind.TextMuted, 12);
        nameStack.Children.Add(nameBlock);
        nameStack.Children.Add(handleBlock);

        topRow.Children.Add(noBadge);
        topRow.Children.Add(avatarBox);
        topRow.Children.Add(nameStack);

        var roleBlock = GalleryUi.Text(card.RoleTitleForLanguage(lang), ArcDesignTokenKind.TextSecondary, 13);

        var scoreLine = GalleryUi.Mono(FormatCompactMetrics(card.Stats), ArcDesignTokenKind.TextMuted, 12);
        var topHighlight = card.Highlights.Count > 0
            ? GalleryUi.Text(card.Highlights[0].Title, ArcDesignTokenKind.TextSecondary, 12.5)
            : null;
        if (topHighlight is not null)
        {
            topHighlight.TextTrimming = TextTrimming.CharacterEllipsis;
            topHighlight.MaxLines = 1;
        }

        var inner = new StackPanel { Spacing = 10 };
        inner.Children.Add(topRow);
        inner.Children.Add(roleBlock);
        if (topHighlight is not null)
        {
            inner.Children.Add(topHighlight);
        }

        inner.Children.Add(scoreLine);

        var tile = GallerySite.Panel(inner, ArcDesignTokenKind.Surface, padding: 16);
        tile.Cursor = new Cursor(StandardCursorType.Hand);
        tile.PointerPressed += (_, _) => _shell.Navigate(GalleryRoute.ContributorCard(card.Login));
        return tile;
    }

    private void OnSearchChanged(string? text)
    {
        var query = (text ?? string.Empty).Trim();
        if (_showingWall)
        {
            RebuildWallCards();
            return;
        }

        if (query.Length == 0)
        {
            return;
        }

        for (var i = 0; i < _allCards.Count; i++)
        {
            if (MatchesQuery(_allCards[i], query))
            {
                _deckStage.SelectIndex(i);
                return;
            }
        }
    }

    private void SyncHudCard(ContributorCard card)
    {
        _hudNo.Text = $"No. {card.FormattedCardNo}";
        _hudName.Text = card.DisplayName;
        _hudMeta.Text = FormatCompactMetrics(card.Stats);
    }

    private void SyncHudActions()
    {
        var dealt = _deckStage.IsDealt;
        var held = _deckStage.IsHeld;
        _hudDealBtn.IsVisible = !dealt;
        _hudFlipBtn.IsVisible = held && !dealt;
        _hudDetailBtn.IsVisible = !dealt;
        _hudReturnBtn.IsVisible = held || dealt;
    }

    private void SyncModeButtons()
    {
        void Style(Button b, bool active)
        {
            b.Variant = active ? ButtonVariant.Secondary : ButtonVariant.Ghost;
        }

        Style(_btnStack, !_showingWall && _deckStage.LayoutMode == DeckLayoutMode.Stack);
        Style(_btnWheel, !_showingWall && _deckStage.LayoutMode == DeckLayoutMode.Wheel);
        Style(_btnFan, !_showingWall && _deckStage.LayoutMode == DeckLayoutMode.Fan);
        Style(_btnConstellation, !_showingWall && _deckStage.LayoutMode == DeckLayoutMode.Constellation);
        Style(_btnWall, _showingWall);
    }

    private void SyncTierButtons()
    {
        _tierAll.Variant = _tierFilter == "all" ? ButtonVariant.Primary : ButtonVariant.Secondary;
        _tierObsidian.Variant = _tierFilter == ContributorTier.Obsidian ? ButtonVariant.Primary : ButtonVariant.Secondary;
        _tierTitanium.Variant = _tierFilter == ContributorTier.Titanium ? ButtonVariant.Primary : ButtonVariant.Secondary;
        _tierAmber.Variant = _tierFilter == ContributorTier.Amber ? ButtonVariant.Primary : ButtonVariant.Secondary;
    }

    private static Control StatChip(string value, GalleryShellLangResourceKind label)
    {
        var val = GalleryUi.Mono(value, ArcDesignTokenKind.Foreground, 15);
        val.FontWeight = FontWeight.SemiBold;
        var cap = GallerySite.Text(label, ArcDesignTokenKind.TextMuted, 12.5);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(val);
        row.Children.Add(cap);
        return GallerySite.Panel(row, ArcDesignTokenKind.SurfaceMuted, padding: 10);
    }

    private static Control LabelWithLeadingIcon(GalleryShellLangResourceKind label, Geometry glyph)
    {
        var text = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        GalleryText.Bind(text, TextBlock.TextProperty, label);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(new ArcGlyph { Data = glyph, Size = 14, VerticalAlignment = VerticalAlignment.Center });
        row.Children.Add(text);
        return row;
    }

    private static bool MatchesQuery(ContributorCard card, string query)
    {
        var clean = query.TrimStart('#', '@');
        return card.DisplayName.Contains(clean, StringComparison.OrdinalIgnoreCase)
            || card.Login.Contains(clean, StringComparison.OrdinalIgnoreCase)
            || card.FormattedCardNo.Contains(clean, StringComparison.OrdinalIgnoreCase)
            || card.VerifyCode.Contains(clean, StringComparison.OrdinalIgnoreCase);
    }

    private static string FormatCompactMetrics(ContributorStats s)
    {
        if (s.MergedPrs > 0)
        {
            return $"{s.WeightedScore} PTS · {s.MergedPrs} PR";
        }

        if (s.Commits > 0)
        {
            return $"{s.WeightedScore} PTS · {s.Commits} COMMITS";
        }

        return $"{s.WeightedScore} PTS · {s.Issues} ISSUES";
    }
}
