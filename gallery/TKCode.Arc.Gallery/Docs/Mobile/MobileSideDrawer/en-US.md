---
title: Mobile side drawer
summary: A left- or right-edge slide-out drawer that inherits safe-area insets and closes by swiping, tapping the scrim or pressing system back.
---

<Demo name="Basic" />

## When to use

`SideDrawer` presents secondary navigation, account switchers or filter panels that slide over the current `Page` from the left or right edge.

- **Secondary destinations**: keep primary 3–5 destinations in `Tabbar` and move workspace switching, folders or filters into `SideDrawer`.
- **Platform-aware overlay**: placed in `Page.Overlay`, `SideDrawer` inherits safe-area insets (top status bar, bottom gesture indicator and edge cutout in landscape) and integrates with Android's system back navigation.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse; edge swipe physics and system back gestures on Android and iOS devices have not been verified here.

## When not to use

- **Primary top-level tabs**: use `Tabbar` so destinations stay visible at the bottom.
- **Short contextual choices or bottom forms**: use `Sheet`, `ActionSheet` or `ModalPage`.

## Usage

Place `SideDrawer` inside `Page.Overlay`, choose `Side="Left"` (default) or `Side="Right"`, set optional `Header` / `Footer`, and bind two-way `IsOpen`.

```xml
<arcm:SideDrawer xmlns="https://github.com/avaloniaui"
                 xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                 Side="Left"
                 DrawerWidth="280">
    <arcm:SideDrawer.Header>
        <arcm:Navbar Title="Navigation" />
    </arcm:SideDrawer.Header>
    <arcm:ListGroup Header="Views">
        <arcm:ListItem Content="Inbox" ShowChevron="True" />
        <arcm:ListItem Content="Archive" ShowChevron="True" />
    </arcm:ListGroup>
</arcm:SideDrawer>
```

### Dismissal and back navigation

When `IsDismissible` is true (default), tapping the scrim, swiping the drawer horizontally toward its edge (`EnableSwipeToClose`), pressing Escape or pressing Android's system back button closes the drawer. When `IsDismissible` is false, system back is absorbed while open so underlying pages in a `NavigationStack` are never popped underneath.

### Tokens

`SideDrawerToken` holds `ScrimColor`, `DefaultWidth` (280), `MaxWidthRatio` (0.85) and `ContentInset` (0). Surface colors, borders and floating shadows come from the ArcDesign tokens.

## API reference

<!-- api: MobileSideDrawer -->

## Accessibility

`SideDrawer` is focusable, closes on Escape when dismissible and disables hit-testing when closed so underlying controls remain fully reachable.

## Motion

Horizontal translation is driven by a `MotionValue<double>` on `Springs.Smooth`, tracking finger drags 1:1 with `RubberBand` resistance when pulled past open and velocity projection on release. Scrim opacity fades with drawer progress. Under reduced motion the drawer jumps open and closed.

## Responsive behavior

- `SideDrawer` has no breakpoint: `DrawerWidth` (default 280 px) automatically clamps to `MaxWidthRatio` (85%) of the viewport width so the scrim remains tappable even on 360 px phones.
- Safe-area padding applies to top, bottom and whichever screen edge the drawer touches (`Left` or `Right`), keeping content clear of landscape notches.

## Related

- `MobileSheet`: bottom slide-up drawer with multi-detent heights.
- `MobileModalPage`: full-screen or card-style modal page flow.
- `MobileTabbar`: primary bottom destination bar.
