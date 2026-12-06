---
title: 弦圖
summary: 圍繞圓環以雙向弦帶呈現各分組之間的流量，支援互動隔離、環內平滑跟隨工具提示，以及跨資料集的彈簧變形。
source-hash: d82a5b3d625f
---

<Demo name="Preview" />

## 何時使用

`ChordDiagram` 用來描繪同一封閉集合內各分組之間的雙向流動關係。每個分組佔據一段與總流出量成比例的外環圓弧，每對相連分組之間共享一條彎曲弦帶，弦帶兩端的寬度分別代表各自方向的流量。所有分組排在同一圓環上，不對稱關係與雙向循環一目了然。

- **跨團隊交接或升級流轉**：追蹤產品、設計、研發與支援團隊在不同季度的工作交接，透過彈簧變形看清從改版期到發布期的重心遷移。
- **區域貿易、遷移或資金流向**：4 至 12 個地區或幣別之間的雙邊往來，雙向流量同等重要。
- **服務間呼叫流量**：微服務之間的 RPC 請求或事件量，快速辨識緊耦合路徑與主要呼叫方。
- **方案或產品切換**：同一統計週期內客戶在不同方案或產品線之間的流動。

## 何時不用

- **沿有序階段單向推進的流程**，例如獲客 → 引導 → 轉換：使用 `SankeyFlow`。
- **層層巢狀的整體與部分**：使用 `Sunburst` 或 `Treemap`。
- **超過約 12 至 15 個分組**：細碎圓弧與交錯弦帶會降低可讀性。請先將小分組歸併至「其他」，或用 `DataGrid` 呈現矩陣。
- **需要精確對比單一數值大小**：弧長不如長條高度容易精確判斷，請使用 `BarChart`。
- **跨大量連續時間點的趨勢變化**：使用 `LineChart` 或 `Streamgraph`。弦圖一次呈現一個截面（或在少量離散時期之間平滑變形）。

## 用法

`ChordDiagram` 位於 `TKCode.Arc.AdvancedCharts` 套件中。在應用程式啟動時透過 `UseArcAdvancedCharts()` 啟用（或按需呼叫 `UseArcAdvancedCharts(charts => charts.UseChordDiagram())`）：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcAdvancedCharts());
```

提供環上的 `Groups`、可選的 `Categories`，以及方陣 `Matrix`，其中 `Matrix[i][j]` 表示從 `Groups[i]` 流向 `Groups[j]` 的數值。對角線自我迴圈（`i == j`）以及非正或非有限數值會被忽略。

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

`ChordDiagram` 衍生自 Avalonia 的 `Control`，使用快取的 `StreamGeometry` 直接繪製圓弧、弦帶、切向標籤與工具提示。替換 `Matrix`、`Groups` 或 `Categories`，或修改可觀察集合時，圖表都會重新配置並讓相同 id 平滑變形。

### 結構

1. **外環分組弧**：圓環外周的圓角弧段，每段弧度與該分組佔全部流出量的比例一致。
2. **雙向弦帶**：每對活躍無序分組 `(A, B)` 共享一條二次貝茲弦帶，與外環內緣留出清晰間隙，並在兩端依逆循環順序排布，避免共享同一分組的弦帶交叉。弦帶取主導發送方的顏色。
3. **切向弧標籤**：當弧段足夠寬敞、能舒適容納文字（`sweepAngle >= 0.12` 弧度且弧長充足）時繪於外環外側；較窄的弧仍可在圖例與工具提示中讀取。
4. **環內滑行工具提示**：在圓環內部沿敏捷彈簧平滑跟隨，懸停分組時顯示流出、流入與總占比，懸停弦帶時同時呈現雙向數值及合併總量。
5. **互動圖例**（`IsLegendVisible`）：列出每個分組的流出總量（設定 `Categories` 時頂部附帶最多四種分類色條），支援懸停預覽隔離與點按鎖定。

### 分類與配色

設定 `Categories`（或 `ChordGroup.Category`）後，前四個分類依序對應至 `Series1..4` 色相，並在分組清單上方顯示緊湊分類條；超出四個的分類退回柔和中性色。未設定分類時，各分組依序循環使用 `Series1..4`（超過四個後略微柔和化）。

### 隔離與受控選取

懸停在外環圓弧、弦帶或圖例列上時，無關弦帶暫時淡退（`7%` 不透明度），讓相關連結立刻凸顯。點按或輕觸圓弧或圖例列可將隔離鎖定寫入雙向屬性 `ActiveGroupId`，再次點按即解除。點按弦帶會在主導發送方、對方分組與全部顯示之間循環切換；點按圓環內部空白區域也會清除隔離。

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

### 跨時期變形與空狀態

請為每個 `ChordGroup` 在不同時期維持穩定的 `Id`。更換 `Matrix` 時，所有圓弧與雙向弦帶（依與順序無關的規範分組 id 對配對）會在同一根彈簧上平滑變形到新角度，快速切換時還會自然延續目前速度。新增分組或弦帶從零寬展開，移除項平滑收縮消失。當矩陣全為零或 `Groups` 為空時，圖表繪製空環並置中顯示 `EmptyLabel`，同時隱藏圖例。

## API 參考

<!-- api: ChordDiagram -->

<!-- api: ChordGroup -->

<!-- api: ChordCategory -->

## 無障礙

- 圓環是一個由 `Label` 命名的可聚焦區域，啟用 `AutomationLiveSetting.Polite`，禮貌朗讀目前懸停、聚焦或隔離分組的流出、流入與占比，或目前弦帶的雙向數值。
- `Summary` 提供包含分組數、弦帶數、總量與各分組進出總計的純文字摘要；無障礙說明文字還附帶定位字元分隔的完整流量矩陣，方便螢幕閱讀器逐格查閱。
- 每條圖例列皆為可聚焦按鈕，以分組名稱和格式化後的流出總量命名。
- 隔離同時結合不透明度淡退、焦點弧環與工具提示讀數，絕不只依賴顏色傳遞資訊。流量全為零時，圓環自動略過 Tab 順序。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` | 聚焦圓環（高亮已鎖定或首個活躍分組），隨後依序經過各圖例列 |
| `Left` / `Right` | 沿圓環切換到上一個或下一個分組，並隔離其弦帶 |
| `Home` / `End` | 跳到第一個或最後一個分組 |
| `Down` / `Up` | 依總流量由大到小走訪目前聚焦分組所連的弦帶 |
| `Enter` / `Space` | 鎖定或解除目前分組（或圖例列）的隔離（`ActiveGroupId`） |
| `Escape` | 從弦帶退回到所屬分組，再按一次清除隔離 |

## 動態效果

- 首次進入可視範圍（可見 25%）時，外環圓弧順時針展開（`0.65 s` 彈簧），`140 ms` 後弦帶傾瀉顯現（`0.75 s` 彈簧）。
- 修改 `Matrix` 或 `Groups` 時，所有圓弧與弦帶在共用彈簧上同步變形（`0.68 s`，柔和的 `0.06` 回彈），中途打斷仍保留速度連續過渡。
- 懸停、聚焦或鎖定隔離時，無關弦帶經快速緩動淡出，環內工具提示沿 `ArcMotionPresets.Snappy` 平滑跟隨。
- 在 `Reduced` 或 `Off` 動態效果層級下，首次顯現、資料切換、淡退與工具提示定位均立即落位，不播放展開或變形動畫。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 首次顯示 | 外環先展開，`140 ms` 後弦帶傾瀉進入 | 立即繪製 | 立即繪製 |
| 資料 / 時期切換 | 圓弧與弦帶在共用彈簧上變形 | 立即繪製 | 立即繪製 |
| 隔離分組或弦帶 | 無關弦帶快速淡退，工具提示平滑跟隨 | 立即完成 | 立即完成 |

## 響應式

- `ChordDiagram` 依據自身寬度而非視窗寬度調整版面。當寬度足以容納 `min(RingSize, 240)` 加圖例間距與 `LegendMinWidth`（`200 px`）時，圖例以單欄可捲動形式位於右側；否則移至圓環下方（`>= 260 px` 時兩欄，更窄時單欄）。
- 圓環可隨窄容器平滑縮小（最小至 `140 px`），並自動隱藏放不下的外側切向標籤，保留在圖例與工具提示中檢視。
- 工具提示自動約束在圓環內部（極小尺寸下約束在控制項邊界內）。在觸控螢幕上，輕觸圓弧、弦帶或圖例列即可直接鎖定或切換隔離，無需懸停。

## 相關元件

- `SankeyFlow`：從源頭經多個有序階段流向結果的單向流向圖。
- `Sunburst`：用同心圓環呈現的階層占比結構。
- `RadarChart`：在多個共用數值維度上對比少量分組。
- `DataGrid`：以可排序表格精確查閱完整流量矩陣。

| 元件 | 適用情境 |
|---|---|
| `SankeyFlow` | 數量沿明確階段向前流轉，而非同級分組間的雙向互動 |
| `Sunburst` | 資料屬於父子階層關係，而非對等節點間的兩兩往來 |
| `BarChart` | 精確比較各分組總量比兩兩關係更重要 |
| `DataGrid` | 需要逐格查閱大型多對多矩陣的每個精確數值 |
