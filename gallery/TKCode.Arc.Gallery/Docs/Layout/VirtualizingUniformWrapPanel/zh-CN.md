---
title: 虚拟化等宽流式面板
summary: 面向高密度卡片与参数网格的多列响应式虚拟化面板，按视口按需实例化并回收离屏容器。
source-hash: b9189ea0947a
---

<Demo name="Preview" />

## 何时使用

当需要以多列卡片或参数网格展示上百项数据（例如工业 HMI/SCADA 诊断屏、设备配置面板或媒体目录），而普通 `WrapPanel` 一次性实例化全部子项开销过大时，将 `VirtualizingUniformWrapPanel` 作为 `ItemsControl.ItemsPanel` 使用。

- **视口虚拟化与容器回收**：仅实例化与有效视口相交的行及上下 `OverscanRows` 缓冲行，离屏容器回收到对象池复用。
- **自适应列数**：根据可用宽度与 `MinItemWidth` 自动计算列数（受 `MinColumns`、`MaxColumns` 约束），也可通过 `Columns` 固定列数。
- **支持分组共享滚动**：基于 `EffectiveViewportChanged` 驱动，多个分组 `ItemsControl` 可共用同一个外层 `ScrollViewer`。

## 何时不用

- **单列结构化表格记录**：使用 `Table` 或 `DataGrid`。
- **高度各异的瀑布流卡片**：使用 `WaterfallPanel`。
- **跨行跨列的磁贴仪表盘**：使用 `TilePanel`。

## 用法

在 `ItemsControl.ItemsPanel` 中声明 `VirtualizingUniformWrapPanel`，并将 `ItemsControl` 放入 `ScrollViewer` 中。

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

## API 参考

<!-- api: VirtualizingUniformWrapPanel -->

## 无障碍

- 通过 `GetControl` 支持已实例化行与列之间的二维方向键导航，并在滚动期间保留当前获焦容器不被提前回收。
- 支持 `ScrollIntoView` 进行程序化滚动与焦点同步。

## 动效

- 布局更新与容器回收均同步完成、无逐项过渡动画，确保高频滚动与实时数据轮询下保持流畅。

## 响应式表现

- 当 `Columns="0"`（默认）时，列数随可用宽度、`MinItemWidth`、`ColumnSpacing`、`MinColumns` 与 `MaxColumns` 自动重排。
- `ColumnCount`、`RowCount` 与 `RealizedCount` 暴露当前布局状态，便于诊断或状态栏展示。

## 相关组件

- `LazyValueField`：用于高密度实时网格中静息零编辑器的可编辑参数卡片。
- `TilePanel`：用于非虚拟化的跨行列磁贴布局。
- `WaterfallPanel`：用于不等高瀑布流布局。
