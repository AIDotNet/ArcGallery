---
title: Zoom into UI
summary: A scroll-driven product tour that flies a logarithmic camera from a full workspace overview into a chart, a single data point and a linked insight, with synchronized captions and clickable zoom pills.
---

<Demo name="Preview" />

## When to use

`ZoomIntoUi` lets readers explore one product screen at multiple levels of magnification without cutting between
disconnected screenshots. As the page scrolls or the user picks a zoom pill, a critically damped camera glides smoothly
with logarithmic zoom and inverse-scale focus panning so the target stays centered while directional captions, a
spotlight vignette and a floating callout chip follow along.

- **A product feature deep-dive** walking from an entire workspace down to a single metric, chart spike or annotation.
- **A launch page showcase** replacing three separate static screenshots with one continuous vector tour.
- **Interactive UI walkthroughs** flying into your own Avalonia control supplied via `CustomScreenContent`.

## When not to use

- **Several unrelated product screens**: use `ScrollStory` or `Carousel` when each step is a completely different view.
- **A dense interactive form inside the stage**: zoomed views are designed for inspection rather than data entry.
- **Features meant to be compared simultaneously**: use `FeatureBento` or `SpotlightGrid`.

## Usage

`ZoomIntoUi` lives in `TKCode.Arc.Blocks.Marketing` (`UseArcBlocksMarketing()`, also included in the umbrella
`TKCode.Arc.Blocks` package via `UseArcBlocks()`). With no stops configured, it presents a four-stop tour of a crisp
vector dashboard (`1.0×` overview, `1.85×` revenue curve, `3.8×` May 11 peak and `2.15×` linked team thread).

```xml
<arc:ZoomIntoUi Heading="From full workspace to single signal"
                Subtitle="Scroll or pick a zoom level to glide straight to the breakout metric." />
```

### Custom screen and stops

Supply any Avalonia view to `CustomScreenContent` to replace the built-in vector dashboard, and assign `Stops` to a list
of `ZoomIntoUiStop` items. Each stop configures `Id`, `Eyebrow`, `Badge`, `Title`, `Description`, `Zoom` (`0.25` to
`8.0`), normalized coordinates `FocusX` and `FocusY` (`0` to `1`), optional `CalloutLabel` / `CalloutValue` for the
floating stage chip, `IsEnabled` and `IsVisible`. When using the built-in dashboard, `Target` (`"screen"`, `"chart"`,
`"peak"` or `"insight"`) highlights the matching panel.

<Demo name="CustomScreen" />

```csharp
tour.Stops =
[
    new ZoomIntoUiStop
    {
        Id = "overview",
        Eyebrow = "01 · Pipeline",
        Badge = "1.0×",
        Title = "Full release overview",
        Description = "See cluster health, canary latency and verification together.",
        Zoom = 1.0,
        FocusX = 0.50,
        FocusY = 0.50
    },
    new ZoomIntoUiStop
    {
        Id = "canary",
        Eyebrow = "02 · Latency",
        Badge = "2.2×",
        Title = "Inspect canary performance",
        Description = "Fly into the telemetry card to highlight edge p95 impact.",
        Zoom = 2.2,
        FocusX = 0.24,
        FocusY = 0.64,
        CalloutLabel = "Edge p95",
        CalloutValue = "14 ms"
    }
];
```

### Scroll tracking and programmatic navigation

- `TracksScroll` (`true` by default) links an ancestor `ScrollViewer` (or standalone wheel input when no scrollable
  ancestor exists) to `Progress` (`0` to `1`). Set `TracksScroll="False"` to drive `Progress` or `SelectedIndex` purely
  from bindings, step pills or keyboard navigation.
- Call `GoToStop(index)`, `NextStop()` or `PreviousStop()` from code, and subscribe to `ActiveStopChanged` or
  `SelectionChanged` (`ZoomIntoUiStopChangedEventArgs`).
- Hide the step pills with `ShowStepControls="False"`, or omit both `Heading` and `Subtitle` to collapse the header.

## API reference

<!-- api: ZoomIntoUi -->

## Accessibility

- The section and its focusable stage region are named by `Label`; `Heading` is exposed as a level 2 heading.
- The decorative vector product stage is marked `AccessibilityView.Raw`, while each zoom-level step pill is a focusable
  button named after its stop's `Title`.
- A polite live region announces the stop's title and description whenever the user navigates via pills, keyboard
  shortcuts or programmatic methods.

### Keyboard

| Keys | Action |
|---|---|
| `Left` / `Up` / `PageUp` | Move to the previous enabled stop. |
| `Right` / `Down` / `PageDown` | Move to the next enabled stop. |
| `Space` (on the stage) | Advance to the next enabled stop. |
| `Home` / `End` | Jump to the first or last enabled stop. |
| `1`–`9` | Jump directly to the corresponding enabled stop. |

## Motion

| Change | Full | Reduced | Off |
|---|---|---|---|
| Camera flight | Critically damped spring (0.46 s visual duration) on a `LiveLoop` with logarithmic zoom, inverse-scale pan and 14% dwell holds | Snaps directly to each discrete stop pose without flight | Jumps immediately to target pose |
| Captions | Directional roll swap (`ArcContentSwap`) following forward or backward travel | Instant cut | Instant cut |
| Step pills | Fast brush and opacity transitions | Instant transition | Immediate |

## Responsive behavior

- Breakpoints follow the block's own width against `CompactWidth` (default `560` px).
- Below `CompactWidth` (`:compact`), outer padding tightens from `(24, 64)` to `(16, 40)`, the viewport height steps down
  from 480 px to 300 px, deck padding tightens from `(24, 20)` to `(16, 14)`, and the step pills move above the caption
  and stretch evenly across the full width.

## Related

- `ScrollStory` for pairing scroll steps with distinct scenes beside the text.
- `ExplodedView` for peeling a single screen apart into perspective layers.
- `ManifestoScroll` for scroll-linked editorial typography without a visual stage.
