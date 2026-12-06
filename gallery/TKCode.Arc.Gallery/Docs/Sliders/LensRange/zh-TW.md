---
title: 透鏡範圍滑桿
summary: 精密刻度尺上的雙滑塊範圍輸入：滑塊下方如程式塢般放大，帶有磁性預設吸附點，兩個浮動數值氣泡靠近時自動融合成一枚膠囊。
source-hash: 38be832266ee
---

<Demo name="Preview" />

## 何時使用

`LensRange` 用於在帶有參考地標的連續刻度上選擇下限與上限。移動滑塊時，附近的刻度像程式塢透鏡一樣向上隆起並向兩側分開，命名預設點會對滑塊產生柔和的磁性吸附，兩個浮動數值氣泡沿彈簧尾隨滑塊——當上下限靠近時，它們平滑融合成一枚單獨的範圍膠囊。

- **薪資或薪酬區間篩選**：用預設點標出「入門」「中位數」「前四分之一」，讓招募人員一鍵吸附到基準線，或在基準之間微調。
- **預算、貸款或價格檔位**：帶有明確參考節點的數值刻度，同時需要在滑塊上方始終清晰顯示精確端點。
- **溫度、頻率或容差帶**：上下限可能靠得很近的窄區間，一般雙滑塊標籤容易重疊，而氣泡融合能自然化解衝突。
- **發布或容量閾值**：在同一條校準刻度上設定預警線與臨界線，透過著色清晰區分範圍內外的刻度。

## 何時不用

- **背後有真實資料分布的範圍篩選**：使用 `RangeHistogramSlider`，讓使用者先看到資料集中在哪裡。
- **疊在即時時間序列上的可平移視窗**：使用 `WindowRange`。
- **只需要單一數值**：使用 `Slider`、`RulerSlider` 或 `ElasticSlider`。
- **必須由鍵盤輸入的精確數字**：使用 `NumberField`。
- **工具列中垂直高度緊湊、放不下浮動氣泡的篩選器**：使用開啟 `IsRange="True"` 的 `Slider`。

## 用法

設定 `Minimum`、`Maximum`、`Step`，並雙向繫結 `RangeStart` 與 `RangeEnd`。提供 `ValueFormatter` 以格式化浮動氣泡與螢幕閱讀器朗讀內容，並透過 `Presets` 設定磁性參考停靠點。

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

`LensRange` 是一個 `TemplatedControl`，其互動表面（`PART_Surface`）使用快取的筆刷查詢表與 `TextLayout` 直接繪製放大刻度尺、預設停靠點與浮動氣泡，拖曳過程中不產生逐格堆積配置。若初始化期間未明確設定 `RangeStart` 與 `RangeEnd`，控制項預設落在刻度中間一半（`25%` 至 `75%`）。將 `Label` 設為 `null` 或空字串會啟用 `:headerless` 偽類並收合標題列。

### 結構

1. **標題**（`Label`）：刻度上方的可見名稱，同時作為無障礙群組名稱，並用於產生兩個滑塊的預設名稱。
2. **浮動數值氣泡**：帶傾斜指向尾尖的高對比膠囊，沿彈簧尾隨各自滑塊，並使用等寬數字（`tnum`）防止數值變化時橫向抖動。
3. **放大透鏡刻度尺**：均勻排布的次刻度與主刻度（每 5 格及兩端為主刻度）。所選範圍內的刻度使用 `AccentBrush`（或主題的 `ControlOn` 權杖）；靠近滑塊的刻度在高斯魚眼透鏡下向上隆起並向兩側分開。
4. **膠囊滑塊**：兩個可聚焦的直向膠囊，懸停、取得焦點或拖曳時會順滑增高。
5. **磁性預設點與標籤**（`Presets`）：刻度基線下方的參考圓點與可聚焦、可點按的標籤列，啟用後會將最近的滑塊直接移動到對應值。

### 磁性預設與滑塊間距

每個 `LensRangePreset` 會在基線下方繪製一個停靠圓點，並在下方列產生可點按按鈕（僅顯示位於 `[Minimum, Maximum]` 內的預設，依 `Value` 升冪排列）。拖曳進入 `MagnetRadius` 像素（預設 `16 px`）內時，滑塊會以非線性掙脫阻力停留在預設點，並精確取該預設的 `Value`——即便該值落在兩個 `Step` 之間。將 `MagnetRadius` 設為 `0` 可關閉磁性吸附，同時保留停靠圓點與可點按的預設標籤。

使用 `MinStepsBetweenThumbs` 以 `Step` 步數限制兩枚滑塊的最小間隔（預設 `0`，允許接觸或重合）。當兩枚滑塊疊在同一數值時，首次水平拖曳方向決定移動哪一枚滑塊。

```xml
<arc:LensRange Label="Salary band"
               Minimum="30000"
               Maximum="180000"
               Step="2500"
               MagnetRadius="0"
               MinStepsBetweenThumbs="2" />
```

### 尾隨與融合氣泡

每枚滑塊上方都有一枚沿阻尼彈簧尾隨的浮動氣泡，其底部尖角會順著移動傾斜指向滑塊。當兩枚氣泡的間距小於 `8 px` 時，中間橋接並平滑融合成一枚格式為 `"{start} – {end}"` 的範圍膠囊，同時啟用 `:fused` 偽類；拉開超過 `12 px` 時再乾淨地拆分為兩枚氣泡，遲滯閾值避免在臨界點閃爍。

<Demo name="FusedBubbles" />

### 程式碼更新與提交事件

呼叫 `SetRange(start, end)` 可在單次 `ValueChanged` 事件中原子更新上下限，自動排序、夾緊並遵守 `MinStepsBetweenThumbs`。拖曳期間用 `ValueChanged` 更新即時讀數，在放手、按鍵調整或啟用預設後用 `ValueCommitted` 發起資料查詢。

```csharp
salary.SetRange(55_000, 115_000);
salary.ValueCommitted += (_, e) => LoadRoles(e.RangeStart, e.RangeEnd);
```

## API 參考

<!-- api: LensRange -->

<!-- api: LensRangePreset -->

## 無障礙

- `LensRange` 公開為 `AutomationControlType.Group`，由 `Label` 命名。
- 兩枚滑塊均為真實可聚焦的滑桿自動化節點（`AutomationControlType.Slider`，實作 `IRangeValueProvider`），預設命名為 `"{Label}, minimum"` 與 `"{Label}, maximum"`，可透過 `MinThumbLabel` 與 `MaxThumbLabel` 覆寫。每枚滑塊回報受另一枚滑塊與 `MinStepsBetweenThumbs` 約束的動態 `[Minimum, Maximum]`，並透過 `ValueFormatter` 更新朗讀的 `ItemStatus`。
- 刻度下方的每個命名預設均為可聚焦按鈕（`AutomationControlType.Button`，實作 `IInvokeProvider`），命名為 `"{Preset.Label}, {FormattedValue}"`。
- 鍵盤導覽（`:focus-visible`）及方向鍵操作後顯示焦點環。停用控制項時整體不透明度降至 `0.5`，並將滑塊與預設按鈕移出 Tab 順序。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` | 依序經過下限滑塊、上限滑塊及各預設按鈕 |
| `Right` / `Up` | 將目前聚焦滑塊提高一個 `Step` |
| `Left` / `Down` | 將目前聚焦滑塊降低一個 `Step` |
| `Shift` + 方向鍵、`PageUp` / `PageDown` | 依 `LargeStep` 移動聚焦滑塊（預設約為總跨度的十分之一） |
| `Home` / `End` | 將聚焦滑塊移到目前可到達的最小值或最大值 |
| `Enter` / `Space`（在預設按鈕上） | 將最近的滑塊直接移動到該預設值 |
| 在邊界處按方向鍵 | 數值不變，滑塊朝按鍵方向彈性輕撞後回彈 |

## 動態效果

- 單一 240 Hz `LiveLoop` 以零逐格配置解析步進全部耦合彈簧：滑塊滑行、透鏡放大強度、氣泡尾隨位置、膠囊寬度動畫、氣泡融合進度及預設發光/脈衝。
- 靜止時滑塊周圍保持克制的透鏡隆起（`0.28`），懸停或鍵盤聚焦時升至 `0.68`，拖曳時達到 `1.0`。刻度尺兩端始終固定，內部刻度在透鏡下向兩側舒展。
- 吸附或點按預設時，圓點與標籤彈出脈衝（`360 ms`），按住期間點亮柔和的強調色光暈。
- 在 `Reduced` 或 `Off` 動態效果層級下，所有彈簧立即落位：滑塊、氣泡、刻度高度與融合狀態直接跳至目標，無尾隨、掙脫彎折、撞邊回彈或預設脈衝。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 拖曳滑塊 | 1:1 跟隨，伴隨磁性彎折、透鏡隆起與氣泡尾隨 | 直接跟隨，無隆起、彎折或尾隨 | 直接跟隨，無隆起、彎折或尾隨 |
| 點按刻度 / 預設 / 按鍵 | 滑塊與氣泡沿彈簧滑行，預設脈衝回饋 | 立即跳至目標 | 立即跳至目標 |
| 滑塊間距小於 `8 px` | 兩枚膠囊橋接並交叉淡入為一枚融合膠囊 | 立即切換為融合膠囊 | 立即切換為融合膠囊 |
| 在邊界按方向鍵 | 滑塊朝極限方向輕撞並彈回 | 無撞擊動態效果 | 無撞擊動態效果 |

## 響應式

- `LensRange` 填滿父層提供的寬度，並自動依寬度計算刻度數量（約每 `7 px` 一根刻度，最少 15 根），從窄螢幕手機欄到寬卡片都能維持均衡密度。
- 預設圓點始終停留在精確的數值位置上，下方的預設按鈕列採用兩遍防重疊配置，窄寬下相鄰標籤也不會相互遮擋。
- 浮動氣泡始終夾緊在控制項邊界內，避免端點數值溢位裁切；每枚滑塊提供觸控友善的 `44 px` 水平命中區（`±22 px`）與 `44 px` 高的刻度互動帶，不依賴懸停。

## 相關元件

- `RangeHistogramSlider`：疊在即時資料直方圖上的雙滑塊範圍選擇。
- `WindowRange`：在時間序列面積圖上平移與縮放連續視窗。
- `RulerSlider`：沿校準刻度尺精細調整單一數值。
- `Slider`：不帶浮動氣泡與預設點的輕量單值或範圍滑桿。

| 元件 | 適用情境 |
|---|---|
| `RangeHistogramSlider` | 篩選帶分布形狀的資料集，需要背後展示直方圖 |
| `WindowRange` | 在時間序列面積圖上平移或縮放連續時段 |
| `RulerSlider` | 單一數值需要精細的刻度尺手感調整 |
| `Slider` | 空間緊湊，需要輕量的單值或雙值滑桿 |
| `NumberField` | 需要直接鍵入精確的數值邊界 |
