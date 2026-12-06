---
title: 介面縮放導覽
summary: 隨捲動驅動的產品導覽區塊：以平滑對數鏡頭從完整工作區推近至圖表、單一數據峰值與關聯討論，並同步切換字幕與可點擊縮放膠囊。
source-hash: d0b5fd24d195
---

<Demo name="Preview" />

## 何時使用

`ZoomIntoUi` 讓讀者無需在多張割裂的截圖之間來回切換，即可在不同倍率下瀏覽同一個產品介面。隨頁面捲動或點擊縮放膠囊時，臨界阻尼鏡頭以對數倍率縮放並搭配反比例焦點平移，讓目標區域筆直移至畫面中央，同時聚光暗角、浮動標註晶片與方向感字幕同步切換。

- **產品功能深入導覽**：從完整工作台一路推近到單一核心指標、曲線峰值或批註。
- **發表頁產品展示**：用一次連貫的向量縮放體驗取代三張分散的靜態截圖。
- **自訂介面講解**：透過 `CustomScreenContent` 將鏡頭推近到你自己的 Avalonia 檢視中。

## 何時不用

- **展示多個互不相關的產品畫面**：每一步對應完全不同畫面時，請使用 `ScrollStory` 或 `Carousel`。
- **需要在舞台內填寫複雜表單**：縮放舞台適合觀察與講解，不適合承載資料輸入互動。
- **需要同時並排比較多項特性**：請使用 `FeatureBento` 或 `SpotlightGrid`。

## 用法

`ZoomIntoUi` 位於 `TKCode.Arc.Blocks.Marketing` 套件中（透過 `UseArcBlocksMarketing()` 註冊，也已包含在整合套件 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。未設定站點時，它會展示內建向量儀表板的四步導覽（`1.0×` 全覽、`1.85×` 營收趨勢、`3.8×` 5 月 11 日峰值以及 `2.15×` 關聯團隊討論）。

```xml
<arc:ZoomIntoUi Heading="From full workspace to single signal"
                Subtitle="Scroll or pick a zoom level to glide straight to the breakout metric." />
```

### 自訂畫面與縮放站點

為 `CustomScreenContent` 傳入任意 Avalonia 檢視即可取代內建向量儀表板，並為 `Stops` 指定 `ZoomIntoUiStop` 清單。每個站點可設定 `Id`、`Eyebrow`、`Badge`、`Title`、`Description`、`Zoom`（`0.25` 到 `8.0`）、正規化焦點座標 `FocusX` / `FocusY`（`0` 到 `1`）、浮動標註晶片的 `CalloutLabel` / `CalloutValue`，以及 `IsEnabled` 與 `IsVisible`。使用內建儀表板時，`Target`（`"screen"`、`"chart"`、`"peak"` 或 `"insight"`）還會醒目提示對應面板。

<Demo name="CustomScreen" />

```csharp
tour.Stops =
[
    new ZoomIntoUiStop
    {
        Id = "overview",
        Eyebrow = "01 · Pipeline",
        Badge = "1.0×",
        Title = "Full release overview",
        Description = "See cluster health, canary latency and verification together.",
        Zoom = 1.0,
        FocusX = 0.50,
        FocusY = 0.50
    },
    new ZoomIntoUiStop
    {
        Id = "canary",
        Eyebrow = "02 · Latency",
        Badge = "2.2×",
        Title = "Inspect canary performance",
        Description = "Fly into the telemetry card to highlight edge p95 impact.",
        Zoom = 2.2,
        FocusX = 0.24,
        FocusY = 0.64,
        CalloutLabel = "Edge p95",
        CalloutValue = "14 ms"
    }
];
```

### 捲動聯動與程式碼導覽

- `TracksScroll`（預設 `true`）會將祖先 `ScrollViewer` 的捲動位置（無捲動祖先時則回應滑鼠滾輪）映射到 `Progress`（`0` 到 `1`）。設為 `False` 可僅透過屬性繫結、步驟膠囊或鍵盤驅動 `Progress` 與 `SelectedIndex`。
- 可在程式碼中呼叫 `GoToStop(index)`、`NextStop()` 或 `PreviousStop()`，並訂閱 `ActiveStopChanged` 或 `SelectionChanged`（`ZoomIntoUiStopChangedEventArgs`）。
- 設定 `ShowStepControls="False"` 可隱藏步驟膠囊；同時省略 `Heading` 與 `Subtitle` 會自動收合標題區。

## API 參考

<!-- api: ZoomIntoUi -->

## 無障礙

- 整個區塊及其可聚焦舞台區域皆以 `Label` 命名；`Heading` 公開為二級標題。
- 裝飾性向量產品舞台標記為 `AccessibilityView.Raw`，而每個縮放步驟膠囊皆為可聚焦按鈕，以對應站點的 `Title` 命名。
- 透過膠囊、鍵盤快捷鍵或程式碼切換站點時，禮貌即時區域會播報該站點的標題與說明。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Left` / `Up` / `PageUp` | 切換到上一個可用站點。 |
| `Right` / `Down` / `PageDown` | 切換到下一個可用站點。 |
| `Space`（舞台聚焦時） | 前進到下一個可用站點。 |
| `Home` / `End` | 跳到第一個或最後一個可用站點。 |
| `1`–`9` | 直接跳到對應序號的可用站點。 |

## 動效

| 變化 | 完整 | 減弱 | 關閉 |
|---|---|---|---|
| 鏡頭推拉 | 在 `LiveLoop` 上由臨界阻尼彈簧（0.46 秒視覺時長）驅動對數縮放、反比例焦點平移以及 14% 站點停留 | 在離散站點姿勢間直接切換，不做連續推拉 | 立即跳轉至目標姿勢 |
| 字幕切換 | 隨前進或後退方向捲動切換（`ArcContentSwap`） | 立即切換 | 立即切換 |
| 步驟膠囊 | 快速背景與透明度過渡 | 瞬時過渡 | 立即 |

## 響應式

- 斷點跟隨區塊自身寬度並與 `CompactWidth`（預設 `560` px）比較。
- 寬度小於 `CompactWidth`（`:compact`）時，外邊距從 `(24, 64)` 收緊為 `(16, 40)`，舞台檢視區高度從 480 px 調整為 300 px，底部字幕列內邊距從 `(24, 20)` 調整為 `(16, 14)`，步驟膠囊移至字幕上方並等寬拉伸填滿。

## 相關元件

- `ScrollStory`：將捲動敘事步驟與不同的視覺場景並排展示。
- `ExplodedView`：將單一介面拆解為透視疊層。
- `ManifestoScroll`：純大字排版驅動的捲動敘事區塊。
