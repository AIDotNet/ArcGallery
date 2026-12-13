---
title: Virtualizing uniform wrap panel
summary: A responsive multi-column virtualizing panel that lays uniform cards into adaptive columns and recycles off-screen containers.
---

<Demo name="Preview" />

## When to use

Use `VirtualizingUniformWrapPanel` as the `ItemsPanel` of an `ItemsControl` when you need a dense multi-column card or parameter grid—such as industrial HMI/SCADA diagnostics, device settings, or media catalogs—where rendering hundreds of items at once in a standard `WrapPanel` would create too many controls.

- **Viewport virtualization and recycling**: realizes only rows intersecting the effective viewport plus `OverscanRows`, recycling off-screen item containers into a pool.
- **Responsive column count**: fits as many columns of at least `MinItemWidth` as available width allows (bounded by `MinColumns` and `MaxColumns`), or uses a fixed `Columns` count.
- **Grouped page scrolling**: tracks `EffectiveViewportChanged`, so multiple grouped `ItemsControl` instances can share one outer `ScrollViewer`.

## When not to use

- **Single-column tabular records**: use `Table` or `DataGrid`.
- **Variable-height masonry cards**: use `WaterfallPanel`.
- **Spanning tiles of mixed sizes**: use `TilePanel`.

## Usage

Place `VirtualizingUniformWrapPanel` inside `ItemsControl.ItemsPanel` and host the `ItemsControl` inside a `ScrollViewer`.

```xml
<ScrollViewer>
    <ItemsControl ItemsSource="{Binding Parameters}">
        <ItemsControl.ItemsPanel>
            <ItemsPanelTemplate>
                <arc:VirtualizingUniformWrapPanel MinItemWidth="220"
                                                  ItemHeight="72"
                                                  ColumnSpacing="12"
                                                  RowSpacing="12" />
            </ItemsPanelTemplate>
        </ItemsControl.ItemsPanel>
    </ItemsControl>
</ScrollViewer>
```

## API reference

<!-- api: VirtualizingUniformWrapPanel -->

## Accessibility

- Supports two-dimensional arrow-key navigation across realized rows and columns via `GetControl`, and keeps the currently focused container realized while scrolling.
- Supports `ScrollIntoView` for programmatic focus and selection synchronization.

## Motion

- Layout updates and container recycling run synchronously without per-item transitions so high-density grids remain responsive under continuous scrolling and live data polling.

## Responsive behavior

- With `Columns="0"` (default), column count recomputes automatically from available width, `MinItemWidth`, `ColumnSpacing`, `MinColumns`, and `MaxColumns`.
- `ColumnCount`, `RowCount`, and `RealizedCount` expose the current layout state for diagnostics and status bars.

## Related

- `LazyValueField` for zero-editor-at-rest editable cards inside dense live grids.
- `TilePanel` for non-virtualized spanning tile dashboards.
- `WaterfallPanel` for variable-height masonry columns.
