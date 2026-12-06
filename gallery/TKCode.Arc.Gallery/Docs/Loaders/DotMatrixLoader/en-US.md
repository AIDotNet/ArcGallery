---
title: Dot matrix loader
summary: Six dot-grid loaders that play an animated pattern while waiting, fill in pattern order as progress arrives, and resolve into a dot-drawn check or cross.
---

<Demo name="Preview" />

## When to use

`DotMatrixLoader` renders a square grid of dots (7 × 7 by default) that covers the full lifecycle of an operation in one
fixed footprint. While work is indeterminate it plays one of six signature patterns (`Wave`, `Spiral`, `Rain`, `Ripple`,
`Snake` or `Scan`). Once determinate `Progress` (`0..1`) arrives, the dots hand off smoothly into that same pattern's fill
order—left to right for `Wave`, clockwise sweep for `Spiral`, bottom-up tank for `Rain`, growing disc for `Ripple`,
outside-in rings for `Snake` and row-by-row printer for `Scan`. When the job finishes, non-glyph dots fade outward from the
center while the grid draws a dot-matrix checkmark (`Success`) or cross (`Error`) with a damped horizontal shake.

- **Syncing, indexing, uploading or model-run cards** that start indeterminate and later stream real percentage progress
  before settling into a clear outcome.
- **Empty states, splash panes and compact status badges** where a textured geometric matrix reads more clearly than a plain
  spinner.
- **Reusable request indicators** that cycle between `Idle`, `Loading`, `Success` and `Error` in place without shifting layout.

## When not to use

- **Tiny 14–20 px inline button icons**: dots lose legibility below about 28 px; use `MorphLoader` or `Spinner`.
- **Content loading into structured cards or rows**: reserve the layout with `Skeleton` or `SkeletonMorph`.
- **Long multi-step pipelines with individual statuses and actions**: use a stepper or status list instead.

## Usage

Pick a `Variant` and drive `Status` and optional `Progress` from your operation. Leave `Progress` as `null` until you know
the total amount of work; providing a `0..1` value hands off from the live pattern into the fill order without jumping.

```xml
<arc:DotMatrixLoader x:Name="SyncLoader"
                     Variant="Spiral"
                     Size="64"
                     ShowLabel="True"
                     Label="Syncing workspace"
                     SuccessLabel="Synced"
                     ErrorLabel="Sync failed" />
```

```csharp
SyncLoader.Status = DotMatrixLoaderStatus.Loading;
SyncLoader.Progress = null; // indeterminate while connecting

await foreach (var fraction in syncClient.RunAsync(cancellationToken))
{
    SyncLoader.Progress = fraction; // smoothly transitions into Spiral clock-hand fill
}

SyncLoader.Status = DotMatrixLoaderStatus.Success;
SyncLoader.Settled += (_, e) =>
{
    // Raised once the check or cross finishes drawing, shaking and crossfading color.
    statusText.Text = e.Status == DotMatrixLoaderStatus.Success ? "Up to date" : "Retry sync";
};
```

`DotMatrixLoader` derives from Avalonia's `Control` and draws itself in `Render`; it has no template. It lives in the
`TKCode.Arc.Special` package: register it with `UseArcSpecial()` next to `UseArcControls()`.

### Patterns and fill orders

| Variant | Indeterminate motion | Determinate fill order (`Progress` 0 → 1) |
|---|---|---|
| `Wave` (default) | Diagonal swell traveling across the matrix | Column by column, left to right |
| `Spiral` | Two rotating arms turning around the center | Clock hand sweeping clockwise from 12 o'clock |
| `Rain` | Falling trails at independent per-column paces | Row by row from the bottom up like a tank |
| `Ripple` | Concentric rings radiating from the center | Expanding circular disc from the center outward |
| `Snake` | Nested snakes orbiting concentric rings in alternating directions | Concentric rings from the outside in |
| `Scan` | Horizontal beam sweeping up and down with phosphor afterglow | Row by row from the top down like a printer |

### Sizes, grid density and labels

Use `SizePreset` (`Small` = 32 px, `Medium` = 48 px, `Large` = 64 px, `ExtraLarge` = 96 px) or set `Size` explicitly to
override the preset. `GridSize` adjusts the dot count per side from 5 to 15 (7 by default for 49 dots). Set
`ShowLabel="True"` to show the current status word (`Label`, `SuccessLabel`, `ErrorLabel` or `IdleLabel`) below or to the
`Right` (`LabelPlacement`) of the matrix.

<Demo name="Sizes" />

```xml
<arc:DotMatrixLoader Variant="Ripple"
                     SizePreset="Large"
                     Progress="0.65"
                     ShowLabel="True"
                     LabelPlacement="Right"
                     Label="Uploading assets" />
```

### Colors

Active dots use `AccentBrush` (defaulting to the theme's `Accent` token, or `Foreground` if unset). Resolution crossfades in
OKLab over 240 ms to `SuccessBrush` (`Success` token) or `ErrorBrush` (`Danger` token). Set `InactiveBrush` to tint the
background track dots separately from the active color.

### Best practices

- Keep one `Variant` consistent across a product so progress fills feel familiar.
- Set `IsDecorative="True"` when placing the loader inside a button, toast or panel that already announces its own status.
- Reuse the same instance across retries: switching `Status` back to `Loading` smoothly releases the check or cross dots
  back into the active pattern.

## API reference

<!-- api: DotMatrixLoader -->

Enums and event arguments:

| Type | Values / Properties |
|---|---|
| `DotMatrixLoaderVariant` | `Wave` (default), `Spiral`, `Rain`, `Ripple`, `Snake`, `Scan` |
| `DotMatrixLoaderStatus` | `Loading` (default), `Success`, `Error`, `Idle` |
| `DotMatrixLoaderSize` | `Small` (32 px), `Medium` (48 px, default), `Large` (64 px), `ExtraLarge` (96 px) |
| `DotMatrixLabelPlacement` | `Bottom` (default), `Right` |
| `DotMatrixLoaderSettledEventArgs` | `Status` (`DotMatrixLoaderStatus`) |
| `DotMatrixLoaderStatusChangedEventArgs` | `OldStatus` (`DotMatrixLoaderStatus`), `NewStatus` (`DotMatrixLoaderStatus`) |

## Accessibility

- Non-focusable and non-hit-testable (`Focusable="False"`, `IsHitTestVisible="False"`).
- Implements `IRangeValueProvider` (0–100). While `Loading` or `Idle`, exposes a `ProgressBar` automation control type with
  `LiveSetting="Off"` (so screens with several loaders stay quiet) and reports determinate percentages via `Value` and item status.
- On `Success` or `Error`, switches to an `Image` control type with `LiveSetting="Polite"` and announces `SuccessLabel` or
  `ErrorLabel` once.
- Outcomes never rely on color alone: resolved states form a distinct checkmark or cross glyph.
- `IsDecorative="True"` hides the loader from assistive technology (`AccessibilityView.Raw`) and suppresses all announcements.

### Keyboard

`DotMatrixLoader` is a passive status indicator and accepts no keyboard input.

## Motion

- Every dot transition continues from its live state with zero per-frame allocations: changing `Variant`, handing off from
  indeterminate to determinate `Progress`, sweeping through fill ranks and entering or leaving `Idle` all run on critically
  damped springs.
- On `Success` or `Error`, non-glyph dots fade out from the center (130 ms spread) while glyph dots land along their pen
  stroke (45 ms stagger for the check, 30 ms for the cross) with a subtle ~8% landing overshoot. `Error` adds a 420 ms
  damped horizontal shake after a 60 ms beat, and color blends in OKLab over 240 ms.
- `LiveLoop` stops automatically when the loader is `Idle`, once a resolution settles, when hidden, or when scrolled off screen.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Loading pattern | Continuous 60 fps animation | Frozen signature pose with smooth opacity pulse | Static signature pose |
| Variant or progress change | Spring blend and sweep | Instant update | Instant update |
| Success / Error resolution | Center fade-out, staggered stroke draw, overshoot, error shake, 240 ms OKLab tone | Instant glyph and color, no shake | Instant glyph and color |

## Responsive behavior

- With `ShowLabel="False"` (the default), the loader measures as an exact `Size × Size` square and never shifts surrounding
  layout when switching variants, filling progress or resolving.
- The grid scales cleanly from its 70 × 70 vector viewBox to any pixel size; 32 to 96 px read best for the default 7 × 7 grid.
- With `ShowLabel="True"`, layout accommodates the single-line label below (`Bottom`) or beside (`Right`) the grid.

## Related

- `MorphLoader` for compact 16–32 px inline stroke loaders inside buttons and table rows.
- `Progress` for a linear determinate progress bar with numeric readout.
- `Skeleton` and `SkeletonMorph` for placeholder surfaces while page content loads.

| Component | Choose it when |
|---|---|
| `DotMatrixLoader` | An operation transitions from indeterminate wait to determinate fill to a check or cross in one grid |
| `MorphLoader` | You need a compact inline loader at 16–32 px |
| `Progress` | A wide linear progress bar with explicit steps or labels fits best |
