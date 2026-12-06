---
title: 蜂群圖
summary: 將每筆個體資料作為無重疊圓點繪製於數值橫軸上，支援切換指標與分組時的彈簧流動過渡、水平刷選區間以及圖例分類篩選。
source-hash: f056fa698e93
---

<Demo name="Preview" />

## 何時使用

`Beeswarm` 用來呈現資料分布的真實樣貌，而不會將個體紀錄隱藏在直方圖長條或箱型彙總背後。每筆資料都精準落在橫軸對應數值上，並圍繞所在列的中軸線對稱緊密排布、互不重疊。異常值、聚集區與多峰空隙一目了然，同時每個圓點都可直接懸停、點按或刷選。

- **客戶或帳戶組合分析**：依月經常性營收（對數刻度）、活躍席次或健康度繪製 30 至 400 個帳戶，隨時切換觀察指標，讓每個圓點沿彈簧流向新的座標。
- **跨群體對比延遲、耗時或評分分布**：透過 `GroupBy` 將蜂群拆分為多個水平列（如地區、方案或環境），在共用橫軸上直觀比較各組的中位數與離散程度。
- **互動式群體刷選**：在繪圖區水平拖曳刷選一段數值範圍，立即檢視落在該區間內的具體項目。
- **薪酬、定價或基準評審**：在一條垂直中位數或目標參考線旁呈現每個職位或方案的真實位置。

## 何時不用

- **數千筆極高密度資料**：當圓點縮至 `MinDotRadius` 且各列仍然擁擠時，單點檢視會失去意義；請使用 `RangeHistogramSlider`、`BarChart` 或先做彙總。
- **連續時間上的趨勢變化**：使用 `LineChart` 或 `Streamgraph`。
- **兩個連續數值變數的相關性**：蜂群圖的縱座標僅用於防重疊排布，並不代表第二個維度。
- **整體與部分占比**：使用 `DonutChart`、`Sunburst` 或 `Treemap`。
- **需要精確查閱並排序多欄屬性**：將 `Beeswarm` 與 `DataGrid` 搭配使用，或在以精確表格閱讀為主時直接使用 `DataGrid`。

## 用法

`Beeswarm` 位於 `TKCode.Arc.AdvancedCharts` 套件中。在應用程式啟動時透過 `UseArcAdvancedCharts()` 啟用（或按需呼叫 `UseArcAdvancedCharts(charts => charts.UseBeeswarm())`）：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcAdvancedCharts());
```

對於單一指標，可以直接內嵌宣告 `Categories` 與 `Items`（使用 `BeeswarmItem.Value`），也可以從檢視模型繫結清單：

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

`Beeswarm` 衍生自 Avalonia 的 `Control`，依列計算確定且無碰撞的排布；當某一列較為密集時，圓點半徑會自動從 `DotRadius`（`5 px`）向 `MinDotRadius`（`1.4 px`）縮放，避免越出列帶邊界。可選的 `BeeswarmItem.Size` 可以用面積編碼額外數值，同時依然保證零重疊。

### 結構

1. **即時摘要列**（`IsSummaryVisible`）：靜止時顯示可見項目數與中位數；啟用刷選時呈現選取數量、區間、占比以及可點按的 `Clear` 膠囊。可透過 `Summarize` 自訂文案。
2. **緊密排布的圓點列**：每個可見項目位於精確橫座標並圍繞列中軸線對稱排布，顏色依分類宣告順序取 `Series1..4`（除非設定了 `BeeswarmCategory.Color`）。
3. **參考線**（`ShowReferenceLine`）：貫穿各列的虛線縱線，預設標出目前可見項目的中位數，也可透過 `ReferenceValue` 與 `ReferenceLabel` 指定固定基準。
4. **範圍刷選遮罩**：在繪圖區水平拖曳形成的著色選區，左右兩側帶有可調整手柄。
5. **橫軸與刻度**：支援線性（`BeeswarmScale.Linear`）與以 10 為底的對數刻度（`BeeswarmScale.Log`），依序使用目前指標的 `TickFormatter` 或圖表的 `TickFormatter` / `ValueFormatter` 格式化。
6. **互動分類圖例**（`IsLegendVisible`）：位於橫軸下方的切換籌碼，懸停時隔離該分類，點按時隱藏或還原該分類。

### 多指標視角與依屬性分組

為每個 `BeeswarmItem` 提供穩定的 `Id`、依指標鍵索引的 `Values` 字典，以及依分組屬性索引的 `Groups` 字典。切換 `Metric` 可讓所有圓點流向新刻度（`Linear` 或 `Log`），設定 `GroupBy` 可將蜂群拆分為多個水平列（依 `GroupOrder` 排序，未列出的分組依出現順序排在後面）。將 `GroupBy` 設回 `null` 即可重新匯合為單列。

```csharp
chart.Metrics =
[
    new BeeswarmMetric("mrr", "MRR", BeeswarmScale.Log, v => $"${v:N0}"),
    new BeeswarmMetric("seats", "Seats", BeeswarmScale.Linear, v => $"{v:N0} seats")
];
chart.Metric = "mrr";
chart.GroupBy = "region";
```

設定多個 `Metrics` 時，浮動工具提示還會一併預覽最多兩個次要指標，讓切換維度時的對應關係更直觀。

### 範圍刷選與分類篩選

在繪圖區任意處水平拖曳即可刷選一段數值範圍。拖曳左右邊緣手柄調整寬度，拖曳選區主體平移區間，連點兩下或點按空白處清除刷選，也可以點按摘要列中的 `Clear` 膠囊。雙向繫結 `Brush`（或 `BrushStart` 與 `BrushEnd`），並讀取 `BrushedItems` 或監聽 `BrushChanged` 實現聯動篩選。切換 `Metric` 或 `Scale` 時，由於橫軸單位改變，目前刷選會自動清除。

點按圖例籌碼或呼叫 `ToggleCategory(key)` 會更新雙向屬性 `HiddenCategories` 並觸發 `HiddenCategoriesChanged`。被隱藏的圓點在原地收縮消失，其餘圓點平滑重新排布。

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

## API 參考

<!-- api: Beeswarm -->

<!-- api: BeeswarmItem -->

<!-- api: BeeswarmMetric -->

<!-- api: BeeswarmCategory -->

## 無障礙

- 繪圖區是一個由 `Label` 命名的可聚焦群組，啟用 `AutomationLiveSetting.Polite`，朗讀目前懸停或鍵盤聚焦圓點的名稱、格式化數值、分類、所在列（分組時）以及是否位於刷選區間內。
- `Summary` 公開即時項目數與中位數（或刷選摘要），自動化說明文字會將目前讀數與完整鍵盤操作說明結合朗讀。
- 每個分類圖例項都是 Tab 順序中的可聚焦切換按鈕。懸停或聚焦圖例按鈕會暫時隔離該分類而不改變隱藏狀態，啟用按鈕則隱藏或還原該分類。
- 刷選會將未選取圓點淡退（`22%` 不透明度）並繪製清晰的選區邊界與調整手柄，不單純依賴顏色表達選取狀態。沒有可見項目時顯示 `EmptyLabel` 並略過 Tab 順序。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` | 聚焦繪圖區並選取最小值圓點，隨後依序經過各分類圖例開關 |
| `Left` / `Right` | 依橫軸數值升冪移至上一個或下一個圓點 |
| `Up` / `Down` | 移至相鄰列中橫座標最接近的圓點（未分組時上下尋找鄰近圓點） |
| `Shift` + `Left` / `Right` / `Home` / `End` | 從錨點圓點建立或延伸水平範圍刷選 |
| `Home` / `End` | 跳到最小值或最大值可見圓點 |
| `Enter` / `Space` | 啟用目前圓點（觸發 `ItemInvoked`），或切換目前聚焦的圖例分類 |
| `Escape` | 清除目前圓點高亮以及任何啟用的範圍刷選 |

## 動態效果

- 首次進入可視範圍（可見 25%）時，圓點從各列中軸線依由左至右的波次展開（`0.28 s` 波次，可中斷的 `0.38 s` 彈簧）。
- 切換 `Metric`、變更 `GroupBy` 或切換分類可見性時，擁有相同 `Id` 的圓點會在 `0.16 s` 由左至右波次中沿可中斷彈簧（`0.44 s`，`0.08` 回彈）流向新座標；隱藏或移除的圓點原地縮小消失，其餘圓點平滑重新收攏。
- 工具提示沿 `ArcMotionPresets.Snappy` 跟隨目前圓點，即使圓點仍在飛行途中也能平滑追蹤位置。
- 在 `Reduced` 動態效果下，圓點直接落位，摘要更新僅做短暫淡入過渡；在 `Off` 動態效果下，一切版面與讀數變化皆立即完成。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 首次顯示 | 圓點由左至右從列中軸線彈性展開 | 立即繪製 | 立即繪製 |
| 指標 / 分組 / 篩選變化 | 圓點沿可中斷彈簧流動，移除點原地縮消 | 立即繪製；摘要短暫淡入 | 立即繪製 |
| 刷選或懸停圓點 | 選區即時更新，工具提示以敏捷彈簧跟隨 | 立即完成；摘要短暫淡入 | 立即完成 |

## 響應式

- 寬度大於等於 `420 px` 時，分組列標籤位於每列左側自動測寬的邊欄（`68 px` 至 `128 px`）；低於 `420 px` 時，列標籤自動移至各列上方的緊湊標題位，把全部寬度留給橫軸。
- 容器尺寸變化時重新排布圓點且不重複播放由左至右的波次延遲；水平空間變窄導致擁擠時自動縮小圓點半徑。
- 在觸控螢幕上，水平拖曳觸發範圍刷選，縱向手勢則自然讓位給頁面捲動；輕觸圓點即可檢視詳情，再次輕觸同一點或空白處關閉工具提示，不依賴懸停。

## 相關元件

- `RangeHistogramSlider`：用彙總長條直方圖而非獨立圓點篩選數值分布。
- `Ridgeline`：依分類堆疊平滑密度曲線以比較多個群體。
- `ChordDiagram`：呈現封閉分組集合之間的雙向流量。
- `DataGrid`：檢視並排序每筆資料的完整多欄屬性表。

| 元件 | 適用情境 |
|---|---|
| `RangeHistogramSlider` | 區間分箱計數比點按檢視單筆資料更重要 |
| `Ridgeline` | 多個群體的平滑密度曲線比離散圓點更易橫向比較 |
| `BarChart` | 每個分類只需要比較單一彙總指標 |
| `DataGrid` | 需要排序、篩選並閱讀每筆資料的所有欄位 |
