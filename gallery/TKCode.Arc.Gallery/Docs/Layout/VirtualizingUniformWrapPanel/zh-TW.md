---
title: 虛擬化等寬流式面板
summary: 面向高密度卡片與參數網格的多欄響應式虛擬化面板，依視埠按需實例化並回收離屏容器。
source-hash: b9189ea0947a
---

<Demo name="Preview" />

## 何時使用

當需要以多欄卡片或參數網格展示上百項資料（例如工業 HMI/SCADA 診斷畫面、裝置設定面板或媒體目錄），而一般 `WrapPanel` 一次實例化全部子項開銷過大時，將 `VirtualizingUniformWrapPanel` 作為 `ItemsControl.ItemsPanel` 使用。

- **視埠虛擬化與容器回收**：僅實例化與有效視埠相交的列及上下 `OverscanRows` 緩衝列，離屏容器回收至物件池重複使用。
- **自適應欄數**：依可用寬度與 `MinItemWidth` 自動計算欄數（受 `MinColumns`、`MaxColumns` 限制），亦可透過 `Columns` 固定欄數。
- **支援分組共用捲動**：以 `EffectiveViewportChanged` 驅動，多個分組 `ItemsControl` 可共用同一個外層 `ScrollViewer`。

## 何時不用

- **單欄結構化表格記錄**：使用 `Table` 或 `DataGrid`。
- **高度不一的瀑布流卡片**：使用 `WaterfallPanel`。
- **跨列跨欄的磁磚儀表板**：使用 `TilePanel`。

## 用法

在 `ItemsControl.ItemsPanel` 中宣告 `VirtualizingUniformWrapPanel`，並將 `ItemsControl` 放入 `ScrollViewer` 中。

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

## API 參考

<!-- api: VirtualizingUniformWrapPanel -->

## 無障礙

- 透過 `GetControl` 支援已實例化列與欄之間的二維方向鍵導覽，並在捲動期間保留目前聚焦容器不被提前回收。
- 支援 `ScrollIntoView` 進行程式化捲動與焦點同步。

## 動效

- 版面更新與容器回收皆同步完成、不附帶逐項過渡動畫，確保高頻捲動與即時資料輪詢下依然流暢。

## 響應式表現

- 當 `Columns="0"`（預設）時，欄數隨可用寬度、`MinItemWidth`、`ColumnSpacing`、`MinColumns` 與 `MaxColumns` 自動重排。
- `ColumnCount`、`RowCount` 與 `RealizedCount` 提供目前版面狀態，便於診斷或狀態列顯示。

## 相關元件

- `LazyValueField`：用於高密度即時網格中靜息零編輯器的可編輯參數卡片。
- `TilePanel`：用於非虛擬化的跨列欄磁磚版面。
- `WaterfallPanel`：用於不等高瀑布流版面。
