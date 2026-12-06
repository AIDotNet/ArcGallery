---
title: Beeswarm
summary: Every individual item plotted as a collision-free dot along a numeric x axis, with spring-animated metric and grouping transitions, interactive range brushing, and category filtering.
---

<Demo name="Preview" />

## When to use

`Beeswarm` shows the true shape of a distribution without hiding individual records inside histogram bins or summary
boxes. Each item is placed at its exact horizontal value and packed symmetrically around its row's centerline so no two
dots overlap. Outliers, clusters, and multimodal gaps remain visible—and every dot can be hovered, clicked, or brushed.

- **Account or customer portfolios**: plotting 30 to 400 accounts by MRR (on a logarithmic scale), active seats, or
  health score, switching lenses on the fly while every dot flows to its new coordinate on a spring.
- **Latency, duration, or score distributions across cohorts**: splitting the swarm into horizontal rows via `GroupBy`
  (region, plan, or environment) so medians and spreads compare directly along one shared x axis.
- **Interactive cohort filtering**: dragging horizontally across the plot to brush a value band and immediately inspect
  which items fall inside it.
- **Compensation, pricing, or benchmark reviews**: showing every role or offering alongside a vertical median or target
  reference line.

## When not to use

- **Thousands of dense records**: once dot radii shrink to `MinDotRadius` and rows crowd, individual inspection loses
  clarity; use `RangeHistogramSlider`, `BarChart`, or aggregate first.
- **Trends across continuous time**: use `LineChart` or `Streamgraph`.
- **Two continuous numeric variables** (x vs y correlation): a beeswarm's y position is packing jitter, not a second
  measure.
- **Parts of one whole**: use `DonutChart`, `Sunburst`, or `Treemap`.
- **Exact multi-column inspection and sorting**: pair `Beeswarm` with `DataGrid`, or use `DataGrid` alone when exact
  tabular figures matter most.

## Usage

`Beeswarm` lives in the `TKCode.Arc.AdvancedCharts` package. Enable it in your application startup with
`UseArcAdvancedCharts()` (or selectively with `UseArcAdvancedCharts(charts => charts.UseBeeswarm())`):

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcAdvancedCharts());
```

For a single metric, declare `Categories` and `Items` inline (using `BeeswarmItem.Value`), or bind lists from a view
model:

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:Beeswarm Label="Response time by endpoint"
                  Unit=" ms"
                  PlotHeight="240">
        <arc:Beeswarm.Categories>
            <arc:BeeswarmCategory Key="api" Label="API" />
            <arc:BeeswarmCategory Key="edge" Label="Edge" />
        </arc:Beeswarm.Categories>
        <arc:Beeswarm.Items>
            <arc:BeeswarmItem Id="r1" Label="GET /users" Category="api" Value="42" />
            <arc:BeeswarmItem Id="r2" Label="POST /orders" Category="api" Value="118" />
            <arc:BeeswarmItem Id="r3" Label="GET /health" Category="edge" Value="14" />
        </arc:Beeswarm.Items>
    </arc:Beeswarm>
</UserControl>
```

`Beeswarm` derives from Avalonia's `Control` and computes a deterministic, collision-free packing per row, scaling dot
radii down automatically from `DotRadius` (`5 px`) toward `MinDotRadius` (`1.4 px`) when a row is dense so dots never
clip outside their band. Optional `BeeswarmItem.Size` encodes dot area while still guaranteeing zero overlap.

### Anatomy

1. **Live summary line** (`IsSummaryVisible`): displays the visible item count and median at rest (or brushed count,
   interval, share, and a clickable `Clear` pill while a brush is active). Override with `Summarize`.
2. **Packed dot rows**: each visible item sits at its exact x coordinate packed symmetrically around the row centerline,
   colored in category order (`Series1..4` unless `BeeswarmCategory.Color` is set).
3. **Reference line** (`ShowReferenceLine`): a dashed vertical guide across all rows—by default the visible median, or
   an explicit `ReferenceValue` with `ReferenceLabel`.
4. **Range brush overlay**: a tinted horizontal band with left and right resize handles created by dragging horizontally
   on the plot.
5. **X axis and ticks**: linear (`BeeswarmScale.Linear`) or base-10 logarithmic (`BeeswarmScale.Log`) ticks formatted via
   the active metric's `TickFormatter` or the chart's `TickFormatter` / `ValueFormatter`.
6. **Interactive category legend** (`IsLegendVisible`): toggle chips below the x axis that isolate a category on hover
   and hide or restore it on click.

### Multi-metric lenses and row grouping

Give each `BeeswarmItem` a stable `Id`, a `Values` dictionary keyed by metric key, and a `Groups` dictionary keyed by
grouping attribute. Switch `Metric` to reflow every dot to a new scale (`Linear` or `Log`), and set `GroupBy` to split
the swarm into horizontal rows (ordered by `GroupOrder`, with any unlisted groups following in order of appearance). Set
`GroupBy` back to `null` to reunite all dots into a single row.

```csharp
chart.Metrics =
[
    new BeeswarmMetric("mrr", "MRR", BeeswarmScale.Log, v => $"${v:N0}"),
    new BeeswarmMetric("seats", "Seats", BeeswarmScale.Linear, v => $"{v:N0} seats")
];
chart.Metric = "mrr";
chart.GroupBy = "region";
```

When multiple `Metrics` are defined, the floating tooltip previews up to two secondary metrics alongside the active one
so switching lenses feels immediately connected.

### Range brushing and category filtering

Drag horizontally anywhere in the plot area to brush a value range. Drag the left or right edge handle to resize the
band, drag inside the band to pan it, double-click or click outside to clear it, or click the `Clear` pill in the summary
row. Bind `Brush` (or `BrushStart` and `BrushEnd`) two-way, and read `BrushedItems` or handle `BrushChanged` for live
downstream filtering. Changing `Metric` or `Scale` automatically clears the active brush because the x-axis units
changed.

Clicking a legend chip or calling `ToggleCategory(key)` adds or removes that category from `HiddenCategories` (two-way)
and raises `HiddenCategoriesChanged`. Hidden dots shrink away in place while the remaining dots re-pack smoothly.

```xml
<arc:Beeswarm Label="Customer accounts"
              Items="{Binding Accounts}"
              Metrics="{Binding Metrics}"
              Metric="{Binding ActiveMetric}"
              GroupBy="{Binding ActiveGrouping}"
              Brush="{Binding SelectedRange, Mode=TwoWay}"
              HiddenCategories="{Binding HiddenPlans, Mode=TwoWay}"
              ReferenceValue="5000"
              ReferenceLabel="Target MRR" />
```

```csharp
chart.BrushChanged += (_, e) =>
{
    var count = e.SelectedItems.Count;
    status.Text = e.Range is { } r ? $"{count} accounts between {r.Start:N0} and {r.End:N0}" : "All accounts";
};
```

## API reference

<!-- api: Beeswarm -->

<!-- api: BeeswarmItem -->

<!-- api: BeeswarmMetric -->

<!-- api: BeeswarmCategory -->

## Accessibility

- The plot is a focusable group named by `Label` with `AutomationLiveSetting.Polite`, announcing each hovered or
  keyboard-focused dot's label, formatted value, category, row (when grouped), and whether it lies inside the brushed
  range.
- `Summary` exposes the live count and median (or brushed range summary), and the automation help text pairs the current
  reading with the full keyboard guide.
- Each category legend item is a focusable toggle button in the tab order. Hovering or focusing a legend button isolates
  that category without altering the selection; activating it hides or restores the category.
- Brushing dims unselected dots (`22%` opacity) and overlays clear band boundaries and resize handles so selection never
  relies on hue alone. When no visible items remain, the plot shows `EmptyLabel` and is skipped in tab order.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` | Focuses the plot on the lowest-value dot, then moves through category legend toggles |
| `Left` / `Right` | Moves to the previous or next dot in ascending x-value order |
| `Up` / `Down` | Moves to the nearest dot at a similar x coordinate in the adjacent row (or vertically in an ungrouped swarm) |
| `Shift` + `Left` / `Right` / `Home` / `End` | Creates or extends the horizontal range brush from the anchor dot |
| `Home` / `End` | Jumps to the lowest or highest visible dot |
| `Enter` / `Space` | Invokes the active dot (`ItemInvoked`), or toggles a focused legend category |
| `Escape` | Clears the active dot highlight and any active range brush |

## Motion

- On first viewport reveal (`25%` visible), dots unfurl from each row's centerline in a left-to-right wave (`0.28 s` wave
  over an interruptible `0.38 s` spring).
- Switching `Metric`, changing `GroupBy`, or toggling a category flows every matching `Id` to its new position on an
  interruptible spring (`0.44 s`, `0.08` bounce) in a `0.16 s` left-to-right wave; hidden or removed dots shrink to zero
  in place while remaining dots re-pack cleanly.
- Tooltips follow the active dot on `ArcMotionPresets.Snappy`, updating position smoothly even while dots are still in
  flight.
- Under `Reduced` motion, dots snap directly to their packed positions while summary updates cross-fade briefly; under
  `Off`, every layout and readout change is completely immediate.

| Change | Full | Reduced | Off |
|---|---|---|---|
| First view | Dots unfurl from row centerlines left to right on springs | Drawn immediately | Drawn immediately |
| Metric / grouping / filter change | Dots flow on interruptible springs; removed dots shrink in place | Drawn immediately; summary cross-fades | Drawn immediately |
| Brush or hover dot | Band updates live; tooltip glides on snappy spring | Immediate; summary cross-fades | Immediate |

## Responsive behavior

- Above `420 px` wide, grouped row labels sit in an auto-sized left gutter (`68 px` to `128 px`) beside each row; below
  `420 px`, row labels automatically move into compact headers above each band so the full width stays available for the
  x axis.
- Resizing the container re-packs dots cleanly without re-triggering the left-to-right wave stagger, and shrinks dot
  radii automatically if narrower horizontal space increases crowding.
- On touch screens, dragging horizontally brushes a range while vertical drags reject cleanly so page scrolling stays
  smooth; tapping a dot selects and inspects it without requiring hover, and tapping the same dot or empty space clears
  the tooltip.

## Related

- `RangeHistogramSlider` for filtering a distribution with aggregated histogram bars instead of individual dots.
- `Ridgeline` for comparing smooth density curves stacked across categories.
- `ChordDiagram` for bilateral flows between a closed set of groups.
- `DataGrid` for inspecting and sorting every item's full attribute table.

| Component | Choose it when |
|---|---|
| `RangeHistogramSlider` | Bin counts matter more than clicking or inspecting individual records |
| `Ridgeline` | Smooth overlapping density profiles compare many cohorts better than discrete dots |
| `BarChart` | You only need one summary aggregate per category |
| `DataGrid` | Readers need to sort, filter, and read every column of each item |
