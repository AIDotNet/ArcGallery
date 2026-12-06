---
title: Infinite moodboard
summary: 可以帶著慣性四處拋動的無限二維照片畫布，點擊任意照片即可平滑放大至佔滿畫框。
source-hash: 3212b367fd4f
---

<Demo name="Preview" />

## 何時使用

`InfiniteMoodboard` 將一組照片與視覺參考鋪展在向四周無縫延展的二維畫布上。拖曳放手後畫布會帶著慣性繼續滑行；每個卡片帶有確定的景深層級，在快速平移時呈現出細緻的視差尾隨與輕微傾角。點擊或啟用任意卡片，它會以連續的彈簧形變放大至佔滿畫框，背景畫布隨之虛化變暗，關閉時再準確飛回畫布上的原位置。

- **創意參考與靈感板**：適合以自由漫遊的方式瀏覽攝影、材質、配色與草圖，而非自上而下逐行閱讀。
- **作品集與編輯式展陳**：讓訪客在空間中發現作品，並在不離開畫布的情況下全畫幅端詳細節。
- **設計方向評審**：支援展示精選視覺研究卡片（即使暫未提供外部圖片或仍在載入，也會依據 `AccentColor` 繪製成套的幾何漸層構圖）。

## 何時不用

- **有明確順序或需要檢索的目錄**：無限循環畫布沒有固定的起點和終點；如果順序很重要，請改用 `PhotoGrid` 或可篩選網格。
- **需要全窗燈箱與高倍細節縮放**：如果使用者需要在單張高畫質照片內雙指縮放與拖曳檢視細節，請使用 `LightboxGallery`。
- **單件商品的少量多角度展示**：固定縮圖列搭配主圖更適合用 `ProductGallery`。

## 用法

`InfiniteMoodboard` 位於 `TKCode.Arc.Special` 套件中。在 `UseArc(...)` 裡與 `UseArcControls()` 一同呼叫 `UseArcSpecial()` 註冊：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcSpecial());
```

可以直接在 `<arc:InfiniteMoodboard>` 內撰寫 `MoodboardItem`（`Items` 為預設內容屬性），也可以在程式碼或繫結中傳入 `IList<MoodboardItem>`（包含 `ObservableCollection<MoodboardItem>`）。請為畫板指定明確的高度，或將其放在拉伸的 `Grid` 儲存格中。

```xml
<arc:InfiniteMoodboard Height="420"
                       Label="Studio references"
                       CellWidth="200"
                       CellHeight="220"
                       Gap="18">
    <arc:MoodboardItem Id="kiln"
                       Title="Kiln glaze No. 4"
                       Caption="Stoneware test tile fired in reduction."
                       ImageSource="https://example.com/studio/kiln.jpg"
                       AccentColor="#C96A4B"
                       AspectRatio="0.78" />
    <arc:MoodboardItem Id="harbour"
                       Title="Harbour dusk"
                       Caption="Sodium streetlamps across slack tide."
                       ImageSource="https://example.com/studio/harbour.jpg"
                       AccentColor="#2E4A7D"
                       AspectRatio="1.48" />
    <arc:MoodboardItem Id="arcade"
                       Title="Limestone arcade"
                       Caption="Afternoon shadows along the cloister."
                       AccentColor="#C9A97E"
                       AspectRatio="0.72" />
</arc:InfiniteMoodboard>
```

每個 `MoodboardItem` 會在 `ImageSource` 解碼完成後淡入顯示，此前（或未提供圖片時）則繪製由 `AccentColor` 派生的編輯式漸層構圖，確保初始畫面立刻飽滿協調。設定 `AspectRatio`（寬除以高）可在圖片載入前鎖定卡片比例；保持預設的 `0` 時，卡片會採用圖片實際比例或確定的預設比例。將 `IsEnabled` 設為 `False` 會降低卡片不透明度並將其移出點擊與鍵盤焦點；將 `IsVisible` 設為 `False` 則將其完全移出平鋪。

### 網格間距與慣性摩擦

- `CellWidth`（預設 `200`，範圍 `48`–`800`）與 `CellHeight`（預設 `220`，範圍 `48`–`800`）決定環形網格中每個槽位的邊界尺寸，`Gap`（預設 `18`，範圍 `0`–`160`）保證相鄰卡片的最小間距，使任意位置都不會重疊。
- `Friction`（預設 `0.94`，範圍 `0.5`–`0.995`）控制甩動滑行時每 60Hz 影格的速度保留係數。數值越高滑行越遠，數值越低則停得越俐落。
- 畫板採用確定的行步長進行環形平鋪以拉開相同卡片的距離，並只掛載目前視埠加少量緩衝區內的複用卡片池，無論平移多遠都不會配置新的視覺控制項。

### 放大檢視與程式碼控制

`SelectedItem` 表示目前放大的 `MoodboardItem`（未展開時為 `null`），支援雙向繫結。點擊卡片會引發 `ItemInvoked`（攜帶 `Item` 與 `Index`），且在 `IsZoomEnabled` 為 `true`（預設）時展開卡片並引發 `SelectionChanged`（攜帶 `OldItem` 與 `NewItem`）。`ShowCaptions`（預設 `true`）控制展開後底部的標題與說明膠囊是否顯示。

也可以透過 `Open(item)`、`Close()`、`PanBy(delta)` 與 `ResetView()` 在程式碼中控制展開狀態與視角：

```csharp
Board.SelectionChanged += (_, e) =>
{
    StatusText.Text = e.NewItem is { } item ? $"Viewing {item.Title}" : "Board";
};
Board.ItemInvoked += (_, e) =>
{
    LogInvoke(e.Index, e.Item.Id);
};

Board.Open(featuredItem);
Board.Close();
Board.PanBy(new Vector(240, -120));
Board.ResetView();
```

### 最佳實務

**建議**

- 至少提供 8 到 12 張不同的 `MoodboardItem`，在常見視埠尺寸下讓重複出現隔得足夠遠。
- 混搭直式、方形與橫式的 `AspectRatio`，賦予錯落網格自然的編輯節奏。
- 為每項填寫 `Title`（可選填 `Caption`），既方便展開時展示說明，也能讓讀屏軟體準確播報。
- 為自由漫遊的畫板配一個 `ResetView()` 按鈕，方便使用者隨時回到原點。

**避免**

- 在大視埠裡只放兩三張卡片，否則環形重複會很明顯。
- 在沒有高度約束的 `StackPanel` 裡省略 `Height`；請設定明確高度或放入拉伸的 `Grid`。
- 在較小的畫框裡把 `Friction` 調到接近 `0.995`，過長的滑行會不易停住。

## API 參考

<!-- api: InfiniteMoodboard -->

## 無障礙

- 畫板暴露為由 `Label`（預設 `"Moodboard"`）命名的 `Group`，附帶說明文字 `"Pannable board"`；內建禮貌模式狀態區域會在展開或切換照片時播報目前卡片名稱。
- 每個可見且啟用的卡片都是可聚焦的 `Button`，名稱取自 `Title`（依序回退到 `Caption`、`Id` 或 `"Photo N"`）。停用項目會被鍵盤導覽跳過，隱藏項目不會進入無障礙樹。
- 指標點擊聚焦不繪製焦點環；鍵盤聚焦時在目前卡片或展開照片周圍顯示統一的焦點環。
- 展開照片後焦點會移至展開卡片（同時提供無障礙的關閉、上一張與下一張按鈕）；關閉時焦點自動回到畫板上的原卡片。

### 鍵盤互動

| 按鍵 | 操作 |
|---|---|
| 方向鍵（畫板狀態） | 沿對應方向平移一格並將焦點移至相鄰的啟用卡片。 |
| Home（畫板狀態） | 將視角重設到 `(0, 0)` 並聚焦最接近中心的卡片。 |
| End（畫板狀態） | 平滑移至並聚焦 `Items` 中最後一項啟用卡片。 |
| Enter 或 Space | 在畫板卡片上觸發並展開；在展開的大圖上關閉返回。 |
| Left / Right（展開狀態） | 切換到上一張或下一張啟用照片。 |
| Home / End（展開狀態） | 跳轉到第一張或最後一張啟用照片。 |
| Escape（展開狀態） | 關閉展開照片並將焦點還給原卡片。 |

## 動效

- 拖曳直接跟隨指標；放手後以與影格率無關的指數衰減按 `Friction` 延續甩動速度（上限 4200 px/s）。
- 每個網格槽位帶有確定的視差深度（`0.72`–`1.28`），高速平移時產生細緻的深度尾隨與微幅速度傾角（最高 ±2.4°），指標懸停時卡片輕抬 `1.022×`——全程僅寫入每個影格的 `MatrixTransform`，不觸發版面重排。
- 展開時照片以 `0.44 s` 視覺彈簧（彈性 `0.04`）從目前即時槽位形變至全畫幅，同時底層畫布微縮（`0.965×`）、虛化（最高 `6 px`）並由遮罩壓暗；關閉時以 `0.38 s` 臨界阻尼彈簧乾淨飛回原槽位。
- 展開狀態下向下拖曳照片會輕微縮小並漸隱遮罩；下拉超過 `88 px` 或甩動速度超過 `480 px/s` 即關閉，否則以 `0.28 s` 彈簧回彈。

| 變化 | 完整 | 減弱 | 關閉 |
|---|---|---|---|
| 拖曳與甩動 | 慣性滑行、景深視差尾隨與輕微速度傾角 | 直接平移，無滑行、視差與傾角 | 直接平移，無滑行、視差與傾角 |
| 展開與關閉 | 與即時槽位之間的共享元素彈簧形變 | 原地快速淡入淡出 | 立即開啟與關閉 |
| 下拉取消 / `ResetView` | 彈簧回彈或平滑滑回原點 | 立即到位 | 立即到位 |

## 響應式行為

- `InfiniteMoodboard` 佔滿版面配置的寬高，最小高度為 `240 px`。請放入拉伸的 `Grid` 儲存格或顯式指定 `Height`。
- 只有與視埠相交的卡片及外圍一圈緩衝區會被掛載；視窗尺寸變化時複用池會自動增減。
- 寬度小於 `520 px` 時，展開照片自動切換為更緊湊的邊距，在手機或窄欄中保留充足畫面空間。
- 同時支援滑鼠拖曳、觸控拖曳以及雙軸滾輪與觸控板平移；展開後支援垂直下拉關閉。

## 相關元件

- `LightboxGallery` 從等大縮圖網格全螢幕打開支援縮放的燈箱。
- `PhotoGrid` 將不同比例的照片排成等高行或瀑布流，不作無限循環平鋪。
- `CoverFlow` 以三維透視書架的方式呈現方形或直式封面。
- `GradientMesh` 提供即時互動式網格漸層編輯器與動態背景繪製器。

| 元件 | 何時選擇 |
|---|---|
| `InfiniteMoodboard` | 在無邊界畫布上自由漫遊與空間瀏覽 |
| `LightboxGallery` | 有限照片網格，支援全窗放大與拖曳檢視細節 |
| `PhotoGrid` | 需要清晰順序、按各自比例自適應重排的照片集 |
| `CoverFlow` | 帶有透視感的逐張封面翻閱 |
