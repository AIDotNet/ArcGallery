---
title: Mobile infinite scroll
summary: A vertical scroll container that triggers loading more items near the bottom, with spinner, finished and tap-to-retry states.
---

<Demo name="Basic" />

## When to use

`InfiniteScroll` wraps long feeds, timelines or search results inside a vertical `ScrollViewer` and automatically fetches the next page before the person hits the bottom.

- **Seamless pagination**: adjust `Threshold` (default `80` px) to start fetching slightly ahead of the bottom edge.
- **Async-friendly lifecycle**: take a deferral from `LoadMoreRequestedEventArgs.GetDeferral()` (just like `PullToRefresh`) or bind `IsLoading` and `Command` to your view model.
- **Graceful failure and completion**: set `HasError="True"` to show a 52 px tap-to-retry footer, or `HasMore="False"` to show `FinishedText`.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse; touch momentum scrolling on Android and iOS devices has not been verified here.

## When not to use

- **Short fixed settings screens**: place `ListGroup` directly inside a scrollable `Page`.
- **Pulling down at the top to refresh**: wrap `InfiniteScroll` inside `PullToRefresh` so both top refresh and bottom pagination work together.

## Usage

Place `InfiniteScroll` inside a non-scrolling `Page` (`IsScrollable="False"`) so its own `ScrollViewer` owns the viewport height. Handle `LoadMoreRequested` (optionally taking a deferral) or bind `Command`.

```xml
<arcm:InfiniteScroll xmlns="https://github.com/avaloniaui"
                     xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                     Threshold="80"
                     LoadingText="Loading more…"
                     FinishedText="You're all caught up">
    <arcm:ListGroup Header="Feed">
        <arcm:ListItem Content="Item 1" />
        <arcm:ListItem Content="Item 2" />
    </arcm:ListGroup>
</arcm:InfiniteScroll>
```

### Composing with `PullToRefresh`

Because `PullToRefresh` inspects its visual descendants for the inner `ScrollViewer` and only engages when `Offset.Y <= 0`, placing `<arcm:InfiniteScroll>` as the content of `<arcm:PullToRefresh>` gives you both pull-to-refresh at the top and infinite pagination at the bottom without gesture conflicts.

### Tokens

`InfiniteScrollToken` holds `FooterMinHeight` (52), `SpinnerSize` (18), `SpinnerThickness` (2) and `ContentGap` (8). Spinner accent color, status text colors and typography come from the ArcDesign tokens.

## API reference

<!-- api: MobileInfiniteScroll -->

## Accessibility

The retry footer maintains a 52 px minimum touch height (`FooterMinHeight`) so failed requests are easy to tap on touch screens. Status messages (`LoadingText`, `FinishedText`, `ErrorText`) are rendered as readable text alongside the spinner.

## Motion

While `IsLoading` is true, the bottom footer shows `ArcSpinner`. State transitions between loading, finished and error switch immediately without jarring layout jumps.

## Responsive behavior

- `InfiniteScroll` has no breakpoint: it stretches to fill the available `Page` content area across portrait phones, landscape phones and tablets.
- Horizontal scrolling is disabled by default so nested `ListGroup` and `SwipeableRow` items stay full-width.

## Related

- `MobilePullToRefresh`: pull-down refresh container that composes cleanly around `InfiniteScroll`.
- `MobileListGroup`: grouped list container commonly placed inside `InfiniteScroll`.
- `MobileSwipeableRow`: swipe-action list rows inside scrollable feeds.
