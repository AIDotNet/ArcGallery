---
title: Lens range
summary: A dual-thumb range input on a fine tick scale that magnifies under each thumb, with magnetic preset detents and value bubbles that fuse into one pill when they meet.
---

<Demo name="Preview" />

## When to use

`LensRange` chooses a lower and an upper bound along a continuous scale where landmarks matter. As a thumb moves, nearby
ticks swell and part like a dock lens, named presets pull the thumb into a gentle magnetic detent, and floating value
bubbles trail each thumb on springs—fusing cleanly into a single pill whenever the two bounds draw close.

- **A salary or compensation band filter**: presets mark "Entry", "Median", and "Top quarter", letting recruiters snap
  straight to a benchmark or fine-tune between them.
- **A budget, loan, or pricing bracket**: a numeric scale with meaningful reference points where the exact endpoints
  should always remain legible above the thumbs.
- **A temperature, frequency, or tolerance band**: narrow intervals where ordinary dual-thumb labels would overlap, solved
  automatically by bubble fusion.
- **A release or capacity threshold**: setting warning and critical bounds on one calibrated scale with clear visual
  separation between in-range and out-of-range ticks.

## When not to use

- **A range backed by a real distribution of values**: use `RangeHistogramSlider` so people can see where items cluster.
- **A movable time window over a live time series**: use `WindowRange`.
- **A single numeric value**: use `Slider`, `RulerSlider`, or `ElasticSlider`.
- **An exact figure that must be typed with the keyboard**: use `NumberField`.
- **A compact toolbar filter with no vertical room for floating bubbles**: use `Slider` with `IsRange="True"`.

## Usage

Set `Minimum`, `Maximum`, `Step`, and bind two-way `RangeStart` and `RangeEnd`. Provide `ValueFormatter` to format both
the floating bubbles and screen-reader announcements, and assign `Presets` for magnetic reference stops.

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:LensRange Label="Annual salary"
                   Minimum="30000"
                   Maximum="180000"
                   Step="2500"
                   RangeStart="{Binding MinSalary}"
                   RangeEnd="{Binding MaxSalary}" />
</UserControl>
```

```csharp
salary.ValueFormatter = v => string.Create(CultureInfo.InvariantCulture, $"€{v / 1000.0:0.#}k");
salary.Presets =
[
    new LensRangePreset(45_000, "Entry"),
    new LensRangePreset(85_000, "Median"),
    new LensRangePreset(135_000, "Top quarter")
];
```

`LensRange` is a `TemplatedControl` whose interactive surface (`PART_Surface`) renders the magnifying tick scale, preset
stop dots, and floating bubbles directly with cached brush lookup tables and `TextLayout` runs so dragging allocates no
per-frame heap memory. If `RangeStart` and `RangeEnd` are left unset during initialization, the control opens on the
middle half (`25%` to `75%`) of the scale. Setting `Label` to `null` or empty activates `:headerless` and collapses the
label row.

### Anatomy

1. **Label** (`Label`): visible title above the scale; also names the accessibility group and derives default thumb names.
2. **Floating value bubbles**: high-contrast pills with leaning pointer tails that trail each thumb on springs and display
   tabular numbers so changing digits never jitter horizontally.
3. **Magnifying tick scale**: evenly spaced minor and major ticks (every fifth tick and both ends). Ticks inside the
   selected range take `AccentBrush` (or the theme's `ControlOn` token); ticks near a thumb swell upward and part sideways
   under a Gaussian fisheye lens.
4. **Capsule thumbs**: two focusable vertical capsules that grow taller when hovered, focused, or dragged.
5. **Magnetic preset stops and labels** (`Presets`): reference dots beneath the baseline paired with focusable, clickable
   labels that snap the nearest thumb directly to that value.

### Magnetic presets and step spacing

Each `LensRangePreset` places a stop dot under the tick baseline and a clickable button in the row below (only presets
within `[Minimum, Maximum]` are shown, sorted by `Value`). While dragging within `MagnetRadius` pixels (default `16 px`),
the thumb lingers inside the preset with nonlinear breakaway resistance and locks to the preset's exact `Value`—even if
that value sits between `Step` increments. Set `MagnetRadius="0"` to disable magnetic pull while keeping the stop dots and
clickable preset labels.

Use `MinStepsBetweenThumbs` to enforce a minimum separation in `Step` increments (default `0`, allowing thumbs to touch
or stack). When thumbs are stacked at the same value, the first horizontal drag direction selects which thumb moves.

```xml
<arc:LensRange Label="Salary band"
               Minimum="30000"
               Maximum="180000"
               Step="2500"
               MagnetRadius="0"
               MinStepsBetweenThumbs="2" />
```

### Trailing and fusing bubbles

Each thumb carries a floating bubble that trails behind it on a damped spring, leaning its pointer tail toward the thumb.
When the gap between the two pills drops below `8 px`, they bridge and fuse smoothly into a single range pill formatted as
`"{start} – {end}"`, setting the `:fused` pseudo-class. Pulling them past `12 px` splits them cleanly back into two pills
with hysteresis so they never flicker at the threshold.

<Demo name="FusedBubbles" />

### Programmatic updates and commit events

Call `SetRange(start, end)` to move both bounds atomically in one `ValueChanged` event while ordering, clamping, and
respecting `MinStepsBetweenThumbs`. Subscribe to `ValueChanged` for live UI readouts during a drag, and `ValueCommitted`
to trigger queries once the drag ends, a key adjusts the range, or a preset is activated.

```csharp
salary.SetRange(55_000, 115_000);
salary.ValueCommitted += (_, e) => LoadRoles(e.RangeStart, e.RangeEnd);
```

## API reference

<!-- api: LensRange -->

<!-- api: LensRangePreset -->

## Accessibility

- `LensRange` exposes `AutomationControlType.Group`, named by `Label`.
- Both thumbs are real focusable slider peers (`AutomationControlType.Slider` implementing `IRangeValueProvider`) named
  `"{Label}, minimum"` and `"{Label}, maximum"` unless overridden by `MinThumbLabel` and `MaxThumbLabel`. Each reports its
  dynamic reachable `[Minimum, Maximum]` honoring the opposite thumb and `MinStepsBetweenThumbs`, and updates its spoken
  `ItemStatus` through `ValueFormatter`.
- Each named preset below the scale is a focusable button (`AutomationControlType.Button` implementing `IInvokeProvider`)
  named `"{Preset.Label}, {FormattedValue}"`.
- Focus rings appear on keyboard navigation (`:focus-visible`) and after arrow-key input. Disabling the control drops
  opacity to `0.5` and removes both thumbs and preset buttons from the tab order.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` | Moves through the lower thumb, upper thumb, and each preset button |
| `Right` / `Up` | Raises the focused thumb by `Step` |
| `Left` / `Down` | Lowers the focused thumb by `Step` |
| `Shift` + arrow, `PageUp` / `PageDown` | Moves the focused thumb by `LargeStep` (one tenth of the span by default) |
| `Home` / `End` | Moves the focused thumb to the lowest or highest value it can currently reach |
| `Enter` / `Space` (on a preset button) | Moves the nearest thumb directly to that preset |
| Arrow key at a limit | Keeps the value and bumps the thumb visually toward the limit on a spring |

## Motion

- One 240 Hz `LiveLoop` steps every coupled spring analytically with zero per-frame allocations: thumb glides, lens
  magnification strength, trailing bubble positions, animated pill widths, bubble fusion progress, and preset glow/pulse.
- Resting ticks hold a subtle lens (`0.28`) around each thumb, rising to `0.68` on hover or keyboard focus and `1.0` while
  dragged. Both outer ends of the tick row stay pinned while interior ticks part sideways around the lens.
- Catching or clicking a preset pulses its dot and label (`360 ms`) and illuminates a soft accent halo while held.
- Under `Reduced` or `Off` motion, all springs snap immediately: thumbs, bubbles, lens heights, and fusion states jump
  directly to their targets with no trailing, breakaway bend, limit bump, or preset pulse.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Drag thumb | Direct 1:1 tracking with magnetic detent bend, lens swell, and trailing bubble | Direct tracking without lens swell, bend, or trail | Direct tracking without lens swell, bend, or trail |
| Press on scale / preset / key | Thumb and bubble glide on springs; preset pulses | Jump immediately | Jump immediately |
| Thumbs approach within `8 px` | Pills bridge and cross-fade into one fused range pill | Switch immediately to fused pill | Switch immediately to fused pill |
| Key at range limit | Thumb bumps toward the limit and springs back | No bump | No bump |

## Responsive behavior

- `LensRange` stretches to fill the width given by its parent, scaling the tick count automatically (~1 tick every `7 px`,
  minimum 15 ticks) so density stays balanced from narrow mobile columns to wide cards.
- Preset stop dots remain at their exact mathematical positions on the scale while preset buttons run a two-pass
  anti-overlap layout so adjacent labels never collide at narrow widths.
- Floating bubbles clamp within the control bounds so edge values never clip off screen, and each thumb carries a
  touch-friendly `44 px` horizontal hit target (`±22 px`) plus a `44 px` tall scale lane; hover is never required.

## Related

- `RangeHistogramSlider` for a dual-thumb range layered over a live data histogram.
- `WindowRange` for panning and resizing a window across a time series.
- `RulerSlider` for precision single-value scrubbing along a calibrated ruler.
- `Slider` for a lightweight single or range slider without floating bubbles or presets.

| Component | Choose it when |
|---|---|
| `RangeHistogramSlider` | The range filters a dataset whose distribution should be visible behind the track |
| `WindowRange` | People pan and resize a contiguous span over a time-series area chart |
| `RulerSlider` | A single value needs fine tactile ruler increments |
| `Slider` | A compact single or range slider fits best with minimal height |
| `NumberField` | People need to type exact numeric bounds directly |
