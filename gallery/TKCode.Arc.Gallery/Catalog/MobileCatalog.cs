namespace TKCode.Arc.Gallery.Catalog;

/// <summary>A subgroup in the gallery's Mobile section.</summary>
/// <param name="Code">Unique category code (also looked up in <c>GalleryText.TryGetCategory</c>).</param>
/// <param name="Title">English title.</param>
/// <param name="ChineseTitle">Simplified Chinese title.</param>
public sealed record MobileGroup(string Code, string Title, string ChineseTitle);

/// <summary>
/// A component of the TKCode.Arc.Mobile package, as the gallery lists it.
/// </summary>
/// <param name="ClassName">The catalog key and the name of the page's folder: the type's name with a <c>Mobile</c> prefix,
/// so it never clashes with a desktop control of the same name (<c>Button</c>, <c>Switch</c>).</param>
/// <param name="Group">Code of the <see cref="MobileGroup"/> this component belongs to.</param>
/// <param name="Title">The title of the page.</param>
/// <param name="Slug">The address of the page (<c>/components/mobile-button</c>).</param>
/// <param name="Description">One sentence; it is also the summary of the page's en-US front matter.</param>
public sealed record MobileComponent(string ClassName, string Group, string Title, string Slug, string Description);

/// <summary>
/// The components of <c>TKCode.Arc.Mobile</c> the gallery shows in its Mobile section, grouped by role and in sidebar
/// order. Their pages are <c>Docs/Mobile/&lt;ClassName&gt;/&lt;lang&gt;.md</c> and their demos
/// <c>Demos/Mobile/&lt;ClassName&gt;/&lt;Name&gt;.axaml</c>; the demos render inside a <see cref="Shell.PhoneFrame"/>.
/// They are not Arc components and are not counted as such.
/// </summary>
public static class MobileCatalog
{
    /// <summary>The folder name below <c>Docs/</c> and <c>Demos/</c>, and the code of the sidebar section.</summary>
    public const string Folder = "Mobile";

    /// <summary>The subgroups of the Mobile section, matching <c>src/TKCode.Arc.Mobile/</c>.</summary>
    public static readonly MobileGroup[] Groups =
    [
        new("MobileShell", "Shell", "骨架与导航"),
        new("MobileOverlays", "Overlays", "弹层与反馈"),
        new("MobileLists", "Lists", "列表与滚动"),
        new("MobileActions", "Actions", "操作"),
        new("MobileSelection", "Selection", "选择与开关"),
        new("MobileTextFields", "Text fields", "文本输入"),
    ];

    /// <summary>The components, grouped in sidebar order.</summary>
    public static readonly MobileComponent[] Components =
    [
        new("MobilePage", "MobileShell", "Mobile page", "mobile-page",
            "A phone screen: a header, the content and a footer laid out inside the device's safe area."),
        new("MobileNavbar", "MobileShell", "Mobile navbar", "mobile-navbar",
            "The 44 px top bar of a page: a leading slot, a centered title and a trailing slot for actions."),
        new("MobileToolbar", "MobileShell", "Mobile toolbar", "mobile-toolbar",
            "The 44 px bottom action bar of a page: plain actions that share the width, or leading, center and trailing slots."),
        new("MobileTabbar", "MobileShell", "Mobile tabbar", "mobile-tabbar",
            "The bottom tab bar of a page: icon-over-label tabs that share the width, with the selected one highlighted."),
        new("MobileNavigationStack", "MobileShell", "Mobile navigation stack", "mobile-navigation-stack",
            "A stack of pages: a pushed page slides in over the one below, and a swipe from the left edge or a back button slides it away."),
        new("MobileSideDrawer", "MobileShell", "Mobile side drawer", "mobile-side-drawer",
            "A left- or right-edge slide-out drawer that inherits safe-area insets and closes by swiping, tapping the scrim or pressing system back."),

        new("MobileSheet", "MobileOverlays", "Mobile sheet", "mobile-sheet",
            "A bottom sheet that rises over a page with a scrim and can rest at several heights, closed by tapping the scrim, pulling the handle down or flicking it."),
        new("MobileActionSheet", "MobileOverlays", "Mobile action sheet", "mobile-action-sheet",
            "A bottom list of actions with an optional destructive row and a separate Cancel row, closed by choosing a row, tapping the scrim or pulling it down."),
        new("MobileModalPage", "MobileOverlays", "Mobile modal page", "mobile-modal-page",
            "A full-screen or card-style modal page that rises over a screen with safe-area, keyboard avoidance, pull-down dismiss and system back support."),
        new("MobileDialog", "MobileOverlays", "Mobile dialog", "mobile-dialog",
            "A centered alert or confirmation dialog with a title, a message and up to three actions, over a scrim."),
        new("MobileToast", "MobileOverlays", "Mobile toast", "mobile-toast",
            "A transient message that slides up near the bottom, leaves by itself and can be swiped away."),
        new("MobileBannerNotification", "MobileOverlays", "Mobile banner notification", "mobile-banner-notification",
            "An in-app top notification banner that floats below the top safe area, supports an inline action and dismisses automatically or by swiping up."),

        new("MobileListGroup", "MobileLists", "Mobile list", "mobile-list",
            "Grouped rows for settings and menus: icon, title, subtitle, a value or control at the end and a chevron."),
        new("MobileSwipeableRow", "MobileLists", "Mobile swipeable row", "mobile-swipeable-row",
            "A list row that slides sideways to reveal leading and trailing actions such as Pin, Archive or Delete, with full-swipe support."),
        new("MobilePullToRefresh", "MobileLists", "Mobile pull to refresh", "mobile-pull-to-refresh",
            "Pull scrollable content down at its top to refresh it, with rubber-band resistance, a spinner and a spring back."),
        new("MobileInfiniteScroll", "MobileLists", "Mobile infinite scroll", "mobile-infinite-scroll",
            "A vertical scroll container that triggers loading more items near the bottom, with spinner, finished and tap-to-retry states."),
        new("MobileCarouselPager", "MobileLists", "Mobile carousel pager", "mobile-carousel-pager",
            "A horizontal touch paging carousel with rubber-band bounds, velocity snapping, tappable indicator dots and left-edge yield for swipe-back."),

        new("MobileButton", "MobileActions", "Mobile button", "mobile-button",
            "A touch-first button with a press state instead of a hover state and a 44 px minimum touch target."),
        new("MobileIconButton", "MobileActions", "Mobile icon button", "mobile-icon-button",
            "A 44 by 44 icon-only button with plain, tinted, filled and floating variants and a spring press state."),

        new("MobileSwitch", "MobileSelection", "Mobile switch", "mobile-switch",
            "A 51 by 31 toggle for settings that take effect at once, with a spring thumb and a 44 px hit area."),
        new("MobileCheckbox", "MobileSelection", "Mobile checkbox", "mobile-checkbox",
            "A 22 px rounded checkbox in a 44 px row, with a check, an indeterminate dash and no hover state."),
        new("MobileRadio", "MobileSelection", "Mobile radio", "mobile-radio",
            "A 22 px radio in a 44 px row whose accent dot springs in, one choice per group, with arrow-key navigation and no hover state."),
        new("MobileRadioCards", "MobileSelection", "Mobile radio cards", "mobile-radio-cards",
            "A grid of selectable cards for a choice that reads better as pictures or short descriptions, with a press state and no hover state."),
        new("MobileSegmented", "MobileSelection", "Mobile segmented control", "mobile-segmented",
            "A short row of segments that share the width, one selected, for switching between views of the same content."),
        new("MobilePicker", "MobileSelection", "Mobile picker", "mobile-picker",
            "A list row that shows the current value at its end and opens an action sheet of choices with the current one checked."),
        new("MobileWheelPicker", "MobileSelection", "Mobile wheel picker", "mobile-wheel-picker",
            "An iOS-style vertical inertia wheel with rubber-band bounds, velocity snapping and a selection haptic tick per item."),
        new("MobileDateWheelPicker", "MobileSelection", "Mobile date wheel picker", "mobile-date-wheel-picker",
            "A list row that opens a bottom sheet of synchronized wheel pickers for selecting a date, time or date and time."),
        new("MobileNumberStepper", "MobileSelection", "Mobile number stepper", "mobile-number-stepper",
            "A touch-first minus and plus stepper with 44 px hit targets, hold-to-repeat acceleration and haptic feedback."),
        new("MobileTouchSlider", "MobileSelection", "Mobile touch slider", "mobile-touch-slider",
            "A touch-first slider with a 44 px hit area, a floating value bubble while dragging and haptic cues on steps and bounds."),

        new("MobileTextField", "MobileTextFields", "Mobile text field", "mobile-text-field",
            "A 44 px filled text field with an optional icon and a clear button, whose border takes the accent color while focused."),
        new("MobileTextArea", "MobileTextFields", "Mobile text area", "mobile-text-area",
            "A multiline touch-first text box with wrapping text, optional clear button, character counter and the long-press edit menu."),
        new("MobileSearchbar", "MobileTextFields", "Mobile search bar", "mobile-searchbar",
            "A pill-shaped text field with a search glyph, a clear button and a Search key that raises Submitted."),
        new("MobilePinInput", "MobileTextFields", "Mobile PIN input", "mobile-pin-input",
            "A row of touch-sized code cells backed by a single input for SMS verification codes and PINs, with paste filtering and haptics."),
    ];
}
