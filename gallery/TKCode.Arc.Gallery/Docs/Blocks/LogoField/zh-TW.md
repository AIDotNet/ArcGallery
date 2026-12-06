---
title: 磁力標誌牆
summary: 具備阻尼彈簧磁力場互動的客戶標誌牆：指標或鍵盤焦點經過時相鄰標誌平滑避讓，點選任意品牌即可原地展開案例卡片。
source-hash: 5eab1c77bfa9
---

<Demo name="Preview" />

## 何時使用

`LogoField` 將靜態的客戶標誌網格升級為具有物理觸感的社會證明區塊。指標滑過標誌牆（或鍵盤焦點在格間移動）時，周圍標誌會沿阻尼諧振彈簧平滑讓開，焦點標誌微微放大並浮現核心成果指標；點選帶有案例資料的品牌會在柔和變暗的標誌牆上方展開置中案例卡片，並支援切換上一則／下一則故事。

- **客戶頁或到達頁**：將具辨識度的品牌標誌與量化成果指標、精簡引語結合呈現。
- **可探索的標誌牆**：讓訪客無需跳轉頁面即可快速瀏覽各家客戶成效。
- **高密度社會證明區**：在響應式網格中陳列 6 至 18 個合作團隊。

## 何時不用

- **只需單列安靜捲動的標誌條且不需要案例卡片**：請使用 `LogoMarquee`。
- **側重長段客戶見證而非標誌網格**：請使用 `StudioPerspectives`。
- **未取得展示授權的品牌標誌**：內建的 12 家公司與引語皆為虛構範例；上線前請僅替換為你有權展示的品牌。

## 用法

`LogoField` 位於 `TKCode.Arc.Blocks.Marketing` 套件中（透過 `UseArcBlocksMarketing()` 註冊，也已包含在整合套件 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。未設定 `Items` 時會展示 12 個虛構團隊，內建品牌色、幾何 SVG 標誌與完整案例卡片。

```xml
<arc:LogoField Heading="Loved by 24,000+ product teams"
               Subtitle="Move across the field or select any team to read their story." />
```

### 單色調與固定欄數

設定 `ShowBrandColors="False"` 可讓所有標誌與指標跟隨目前主題前景色而非各自 `BrandColor`；設定 `Columns` 可鎖定固定欄數，取代預設的 6 / 4 / 3 響應式欄數。

<Demo name="Monochrome" />

### 自訂品牌與案例處理

為 `Items` 指派 `LogoFieldItem` 清單。每一項支援 `Id`、`Name`、`BrandColor`、`IconPath`（SVG 路徑資料）、`MetricValue`、`MetricLabel`、`Quote`、`AuthorName`、`AuthorRole`、`Summary`、`Url`、`IsEnabled` 與 `IsVisible`。未提供 `Quote`、`MetricValue` 或 `Summary` 的項目（`HasCaseStudy == false`）仍參與磁力場互動，但不會開啟案例卡片。若想自行導覽至獨立客戶故事頁，可訂閱 `ItemInvoked` 並設為 `e.Cancel = true` 以阻止內建浮層開啟。

```csharp
field.Items =
[
    new LogoFieldItem
    {
        Id = "veloce",
        Name = "Veloce",
        BrandColor = Color.Parse("#4F6BED"),
        IconPath = "M12 2a10 10 0 1 0 0 20 10 10 0 0 0 0-20zm0 5a5 5 0 1 1 0 10 5 5 0 0 1 0-10z",
        MetricValue = "3.4×",
        MetricLabel = "faster release cadence",
        Quote = "We moved our design system onto one token pipeline and eliminated weekly UI regressions.",
        AuthorName = "Maya Lindholm",
        AuthorRole = "VP of Engineering, Veloce"
    }
];
field.ItemInvoked += (_, e) =>
{
    if (!string.IsNullOrEmpty(e.Item.Url))
    {
        e.Cancel = true;
        OpenStory(e.Item.Url);
    }
};
```

### 調節磁力場參數

- `RepelRadius`（預設 `220` px）控制指標或聚焦磁磚周圍觸發相鄰標誌避讓的作用半徑。
- `RepelStrength`（預設 `34` px）控制基準徑向推離距離；快速滑過指標時推力最高放大至 `2×` 並柔和回落。
- `SelectedItem` 支援雙向繫結；可在程式碼中呼叫 `OpenCaseStudy(item)` 與 `CloseCaseStudy()` 控制浮層，並監聽 `SelectionChanged` 與 `CaseStudyClosed`。

## API 參考

<!-- api: LogoField -->

## 無障礙

- 區塊公開為 `Region` 地標，名稱取自 `Label`（依序回退至 `Heading` 與 `"Customer logos"`）；`Heading` 為二級標題。
- 可互動標誌磁磚採用漫遊 Tab 焦點與 Arc 鍵盤焦點環。開啟案例卡片時焦點移至關閉按鈕，關閉後自動將焦點還給來源磁磚。
- 禮貌即時區域會播報開啟的品牌與核心指標，以及案例卡片關閉的狀態。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` / `Shift+Tab` | 透過漫遊 Tab 焦點進入目前活動磁磚，或在開啟的案例卡片內移動焦點。 |
| `Left` / `Right` / `Up` / `Down` | 卡片關閉時在二維網格的可互動磁磚間移動焦點；卡片開啟時按 `Left` / `Right` 切換上一則或下一則案例。 |
| `Home` / `End` | 跳到第一個或最後一個可互動磁磚。 |
| `Enter` / `Space` | 啟動聚焦的標誌磁磚並開啟其案例卡片。 |
| `Escape` | 關閉目前案例卡片並將焦點返回來源磁磚。 |

## 動效

| 變化 | 完整 | 減弱 | 關閉 |
|---|---|---|---|
| 磁力避讓 | 在 `LiveLoop` 上以 120 Hz 子步進執行欠阻尼諧振彈簧，鄰近標誌讓開、焦點標誌放大至 `1.08×`，靜止後自動休眠零開銷 | 停用（`:static`）；磁磚固定在原位 | 停用（`:static`）；磁磚固定在原位 |
| 案例卡片 | 背景遮罩淡入、標誌牆變暗並模糊 `4 px`，卡片以 `Snappy` 彈簧縮放出現，品牌徽標沿 `Morph` 彈簧飛入卡片標頭 | 瞬時透明度切換，無模糊與徽標飛入 | 立即 |
| 磁磚懸停表面 | 快速填色與陰影過渡 | 瞬時顏色過渡 | 立即 |

## 響應式

- `Columns` 為 `null` 時，欄數跟隨區塊自身寬度：≥ 760 px 為 6 欄，低於 760 px（`:compact`）為 4 欄，低於 480 px（`:narrow`）為 3 欄。
- 低於 760 px（`:compact`）時，外邊距從 `(24, 64)` 收緊為 `(16, 44)`，網格間距從 14 降至 10 px，磁磚高度從 96 降至 84 px，標誌尺寸從 28 降至 24 px。
- 低於 480 px（`:narrow`）時，標題字級進一步縮小，案例卡片內邊距從 `(28, 26)` 收緊為 `(20, 20)`。

## 相關元件

- `LogoMarquee`：單列安靜循環移動的品牌標誌條。
- `StudioPerspectives`：無標誌網格的全寬大字客戶見證舞台。
- `StatsBand`：不帶品牌標誌的獨立數據指標條。
