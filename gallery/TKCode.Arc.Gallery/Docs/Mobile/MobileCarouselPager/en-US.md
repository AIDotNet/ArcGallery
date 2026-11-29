---
title: Mobile carousel pager
summary: A horizontal touch paging carousel with rubber-band bounds, velocity snapping, tappable indicator dots and left-edge yield for swipe-back.
---

<Demo name="Basic" />

## When to use

`CarouselPager` displays a sequence of full-width swipeable pages—onboarding walkthroughs, media galleries or featured cards—with tappable page indicator dots below.

- **Gesture-safe inside scrollable pages**: rejects vertical drags so scrolling a parent `Page` stays uninterrupted, and yields the leading 24 px edge on page 0 so `NavigationStack` swipe-back still works.
- **Tactile snapping**: dragging follows the finger 1:1 with rubber-band resistance at the first and last slides, snaps with release velocity and triggers `HapticKind.Selection` when settling onto a new page.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse; touch flick inertia and haptics on Android and iOS devices have not been verified here.

## When not to use

- **Switching between equal top-level views with text labels**: use `Segmented` or `Tabbar`.
- **Long vertical feeds**: use `ListGroup` or `InfiniteScroll`.

## Usage

Place page controls directly inside `CarouselPager` (inline `Items`) or bind `ItemsSource` with an `ItemTemplate`. Bind two-way `SelectedIndex`, optionally enable `Loop="True"`, hide dots with `ShowIndicators="False"`, or set `AutoPlayInterval` (paused automatically while dragging).

```xml
<arcm:CarouselPager xmlns="https://github.com/avaloniaui"
                    xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                    Height="180"
                    Loop="True">
    <Border Padding="16">
        <TextBlock Text="First slide" />
    </Border>
    <Border Padding="16">
        <TextBlock Text="Second slide" />
    </Border>
</arcm:CarouselPager>
```

### Programmatic navigation

Call `Next()`, `Previous()` or `GoTo(index)` to step through pages in code; `SelectionChanged` reports both `OldIndex` and `NewIndex`.

### Tokens

`CarouselPagerToken` holds `IndicatorSize` (7), `ActiveIndicatorWidth` (18), `IndicatorSpacing` (6) and `IndicatorStripHeight` (32). Active and inactive dot colors come from the ArcDesign tokens (`Accent` and `BorderStrong`).

## API reference

<!-- api: MobileCarouselPager -->

## Accessibility

`CarouselPager` is focusable and supports Left / Right / Home / End keys to navigate between slides. Indicator dots sit inside tappable 32 px high hit targets so users can jump straight to any slide without swiping.

## Motion

Horizontal track translation is driven by a `MotionValue<double>` on `Springs.Smooth`, tracking finger drags 1:1 with `RubberBand` resistance past the ends and release-velocity snapping. Under reduced motion pages jump directly without spring travel.

## Responsive behavior

- `CarouselPager` has no breakpoint: every page automatically measures to the viewport's exact width across 360 px phones, landscape layouts and tablets, resizing cleanly on orientation change.
- Give `CarouselPager` an explicit `Height` (or let it fill a bounded parent) so pages have a stable vertical viewport.

## Related

- `MobileNavigationStack`: page stack whose left-edge swipe-back `CarouselPager` yields to on slide 0.
- `MobileSegmented`: labeled horizontal view switcher.
- `MobileInfiniteScroll`: vertical paginated list container.
