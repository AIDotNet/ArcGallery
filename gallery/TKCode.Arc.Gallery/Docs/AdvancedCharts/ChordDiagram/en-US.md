---
title: Chord diagram
summary: Bilateral flows between groups drawn as chord ribbons around a ring, with interactive isolation, a gliding in-ring tooltip, and spring morphing across datasets.
---

<Demo name="Preview" />

## When to use

`ChordDiagram` maps mutual, two-way relationships inside a single closed set of groups. Each group occupies an outer arc
proportional to its total outbound flow, and every connected pair shares one curved ribbon whose width at each end shows
what moves in that direction. Because all groups sit on one ring, asymmetries and reciprocal loops stand out immediately.

- **Cross-team handoffs or escalations**: tracking work passing between Product, Design, Engineering, and Support across
  quarters, with spring morphing showing how the balance shifts from redesign to launch.
- **Regional trade, migration, or capital flows**: bilateral exchanges between 4 to 12 regions or currencies where both
  directions matter equally.
- **Service-to-service traffic**: RPC calls or event volume between microservices to spot tight coupling and dominant
  callers.
- **Account or plan switching**: customers moving between tiers or products within one reporting period.

## When not to use

- **One-way progression through ordered stages**, such as acquisition → onboarding → conversion: use `SankeyFlow`.
- **Nested parts of one whole**: use `Sunburst` or `Treemap`.
- **More than ~12 to 15 groups**: thin arcs and overlapping ribbons become hard to scan. Group smaller entities into an
  "Other" entry or present the matrix in `DataGrid`.
- **Exact side-by-side comparison of individual counts**: curved arc lengths are harder to judge precisely than bars; use
  `BarChart`.
- **Change across many consecutive time steps**: use `LineChart` or `Streamgraph`. A chord diagram compares one snapshot
  at a time (or morphs between a few discrete periods).

## Usage

`ChordDiagram` lives in the `TKCode.Arc.AdvancedCharts` package. Enable it in your application startup with
`UseArcAdvancedCharts()` (or selectively with `UseArcAdvancedCharts(charts => charts.UseChordDiagram())`):

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcAdvancedCharts());
```

Define the ring's `Groups`, optional `Categories`, and a square `Matrix` where `Matrix[i][j]` is the directed flow from
`Groups[i]` to `Groups[j]`. Self-flows on the diagonal (`i == j`) and non-positive or non-finite entries are ignored.

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:ChordDiagram Label="Product team handoffs"
                      Matrix="{Binding Flows}">
        <arc:ChordDiagram.Categories>
            <arc:ChordCategory Id="product" Label="Product" />
            <arc:ChordCategory Id="engineering" Label="Engineering" />
        </arc:ChordDiagram.Categories>
        <arc:ChordDiagram.Groups>
            <arc:ChordGroup Id="design" Label="Design" Category="product" />
            <arc:ChordGroup Id="frontend" Label="Frontend" Category="engineering" />
            <arc:ChordGroup Id="backend" Label="Backend" Category="engineering" />
        </arc:ChordDiagram.Groups>
    </arc:ChordDiagram>
</UserControl>
```

```csharp
chart.ValueFormatter = v => $"{v:N0} handoffs";
chart.Matrix =
[
    [0, 58, 10],
    [34, 0, 38],
    [6, 44, 0]
];
```

`ChordDiagram` derives from Avalonia's `Control` and renders arcs, ribbons, tangential labels, and tooltips directly with
cached `StreamGeometry` paths. Replacing `Matrix`, `Groups`, or `Categories`—or mutating an observable collection—rebuilds
the layout and morphs matching ids smoothly.

### Anatomy

1. **Outer group arcs**: rounded segments around the ring, each spanning the group's share of total outbound flow.
2. **Bilateral chord ribbons**: one quadratic ribbon per active unordered pair `(A, B)`, inset cleanly inside the ring and
   ordered in reverse-cyclic order at each end so ribbons sharing a group never cross. Each ribbon takes the color of the
   dominant sender.
3. **Tangential arc labels**: drawn outside the outer ring whenever the arc is wide enough to fit the label without
   crowding (`sweepAngle >= 0.12` rad and sufficient arc length); shorter arcs remain readable in the legend and tooltip.
4. **Gliding in-ring tooltip**: floats inside the ring interior on a snappy spring, showing sends, receives, and flow share
   for a group, or both directed values plus combined total for a ribbon.
5. **Interactive legend** (`IsLegendVisible`): lists each group's outbound total (with an optional category hue strip for
   up to four `Categories`), supporting hover isolation and click locking.

### Categories and coloring

When `Categories` (or `ChordGroup.Category`) are set, the first four categories map to `Series1..4` hues and render a
compact category strip above the group rows; additional categories fall back to a muted neutral tint. Without categories,
groups cycle through `Series1..4` (softening slightly after the first four).

### Isolation and controlled selection

Hovering an outer arc, a ribbon, or a legend row temporarily dims unrelated chords (`7%` opacity) so connected paths pop
out. Clicking or tapping an arc or legend row locks isolation in `ActiveGroupId` (two-way); clicking again clears it.
Clicking a ribbon cycles isolation from its dominant sender to its partner and then back to all flows; clicking empty space
inside the ring also clears isolation.

```xml
<arc:ChordDiagram Label="Product team handoffs"
                  Groups="{Binding Teams}"
                  Matrix="{Binding Flows}"
                  ActiveGroupId="{Binding SelectedTeamId, Mode=TwoWay}"
                  RingSize="340" />
```

```csharp
chart.ActiveGroupChanged += (_, e) =>
{
    status.Text = e.Group is { } team ? $"Isolated {team.Label} from {e.ChangeSource}" : "All teams";
};
```

### Period morphing and empty state

Give every `ChordGroup` a stable `Id` across periods. When `Matrix` changes, each arc and bilateral ribbon (matched by the
order-independent canonical pair of group ids) morphs to its new angles on a single spring, preserving in-flight velocities
if switched rapidly. New groups or ribbons open from zero width; removed ones shrink away smoothly. When every matrix
entry is zero (or `Groups` is empty), the chart draws an empty ring centered on `EmptyLabel` and hides the legend.

## API reference

<!-- api: ChordDiagram -->

<!-- api: ChordGroup -->

<!-- api: ChordCategory -->

## Accessibility

- The ring is a single focusable landmark named by `Label` with `AutomationLiveSetting.Polite`, announcing the hovered,
  focused, or isolated group's sends, receives, and share, or both directed values of a focused ribbon.
- `Summary` provides a plain-language readout of group counts, ribbon counts, total volume, and every group's inbound and
  outbound totals; the automation help text appends a tab-separated flow matrix so screen-reader users can inspect every
  cell.
- Each legend row is a focusable button named with its group label and formatted outbound total.
- Isolation combines opacity dimming, focus arcs, and tooltip readouts so color is never the sole cue. When every flow is
  zero, the ring is skipped in the tab order.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` | Focuses the ring (highlighting the locked or first active group), then moves through legend rows |
| `Left` / `Right` | Moves focus to the previous or next group around the ring, isolating its chords |
| `Home` / `End` | Jumps to the first or last group |
| `Down` / `Up` | Walks the focused group's connected ribbons, largest total flow first |
| `Enter` / `Space` | Locks or clears isolation (`ActiveGroupId`) on the focused group (or legend row) |
| `Escape` | Steps back from a ribbon to its group, then clears isolation |

## Motion

- On first viewport reveal (`25%` visible), the outer arcs sweep clockwise into place (`0.65 s` spring) and the chord
  ribbons pour in `140 ms` later (`0.75 s` spring).
- Changing `Matrix` or `Groups` morphs every arc and ribbon on one shared spring (`0.68 s`, subtle `0.06` bounce);
  interrupting mid-morph carries velocity forward cleanly.
- Hovering, focusing, or locking isolation fades unrelated ribbons down on a fast tween while the in-ring tooltip glides on
  `ArcMotionPresets.Snappy`.
- Under `Reduced` or `Off` motion, first reveal, data updates, dimming, and tooltip placement settle immediately without
  animated sweeps or morphing.

| Change | Full | Reduced | Off |
|---|---|---|---|
| First view | Outer ring draws in, then ribbons pour in `140 ms` later | Drawn immediately | Drawn immediately |
| Data / period change | Arcs and ribbons morph on one shared spring | Drawn immediately | Drawn immediately |
| Isolate group or ribbon | Unrelated chords dim on a fast tween; tooltip glides | Immediate | Immediate |

## Responsive behavior

- `ChordDiagram` measures its own width rather than the window. When room fits `min(RingSize, 240)` plus the legend gap and
  `LegendMinWidth` (`200 px`), the legend sits to the right in a single scrollable column; otherwise the legend moves below
  the ring (`2` columns at `>= 260 px`, `1` column below).
- The ring scales down cleanly to fit narrower containers (down to `140 px`) and hides tangential arc labels that no longer
  fit their arc sweep, keeping them available in the legend and tooltip.
- The tooltip clamps inside the ring interior (and control bounds on compact widths). On touch screens, tapping an arc,
  ribbon, or legend row locks or toggles isolation directly without needing hover.

## Related

- `SankeyFlow` for directional multi-stage flows from sources through steps to outcomes.
- `Sunburst` for hierarchical proportions arranged in concentric rings.
- `RadarChart` for comparing several groups across shared numeric dimensions.
- `DataGrid` for inspecting the exact flow matrix in sortable tabular form.

| Component | Choose it when |
|---|---|
| `SankeyFlow` | Quantities flow forward across distinct stages rather than bilaterally among peers |
| `Sunburst` | Data is a parent-child hierarchy rather than peer-to-peer relationships |
| `BarChart` | Exact comparison of group totals matters more than pairwise links |
| `DataGrid` | Readers need every exact cell of a large many-to-many matrix |
