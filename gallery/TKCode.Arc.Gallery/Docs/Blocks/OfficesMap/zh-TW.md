---
title: 全球辦公室地圖
summary: 依真實天文日光著色的點陣世界地圖，具備營業中辦公室脈衝信標、即時當地時間、城市連線弧線與平滑滑行的詳情卡片。
source-hash: aea65101400b
---

<Demo name="Preview" />

## 何時使用

`OfficesMap` 在一張世界地圖上呈現分散式團隊的全球辦公室或區域工作室。陸地點陣隨即時太陽晨昏線明暗變化，每個地點顯示當地時間與平日營業狀態，彎曲的弧線在城市之間傳遞動態，點選任意信標都會讓詳情卡片平滑滑行到對應城市旁，展示地址、職責說明、團隊規模與成員頭像。

- **關於我們或徵才頁面**：展示團隊分布與目前正在辦公的城市。
- **聯絡頁面**：在訪客聯絡之前呈現各地辦公室的當地時間與工作時段。
- **跨時區支援說明**：直觀呈現全天候的全球區域覆蓋。

## 何時不用

- **街道級導航或縮放地圖**：這是點陣編輯風格的世界地圖，而非可縮放的圖磚地圖。
- **只有單一辦公地點並需要聯絡表單**：請使用 `ContactSection`。
- **同一座城市內密集分布的數十個據點**：信標間距面向區域與全球級辦公室分布。

## 用法

`OfficesMap` 位於 `TKCode.Arc.Blocks.Marketing` 套件中（透過 `UseArcBlocksMarketing()` 註冊，也已包含在整合套件 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。不設定屬性時會使用即時 UTC 時間展示六個虛構的全球辦公室，並預設選取總部。

```xml
<arc:OfficesMap Heading="Six offices, one working day"
                Subtitle="Pick any city to see local hours, open status and team size." />
```

### 自訂辦公室與固定時間

為 `Offices` 傳入 `OfficeLocation` 清單（元件會自動依經度 `Longitude` 由西向東排序）。每一項支援 `Id`、`City`、`Country`、`Address`、`Latitude`、`Longitude`、`TimeZoneId`（可附帶 `UtcOffset` 備援偏移）、`Headcount`、`Members`（`OfficeTeamMember`）、`Note`、`ActionLabel`、`IsHeadquarters`、`LabelSide`、`IsEnabled` 與 `IsVisible`。設定 `ReferenceTimeUtc` 可鎖定特定 UTC 時刻而不追蹤即時時鐘。

<Demo name="CustomOffices" />

```csharp
map.ReferenceTimeUtc = new DateTimeOffset(2026, 6, 17, 14, 30, 0, TimeSpan.Zero);
map.Offices =
[
    new OfficeLocation
    {
        Id = "montreal",
        City = "Montreal",
        Country = "Canada",
        Address = "400 Rue Saint-Paul Ouest",
        Latitude = 45.5017,
        Longitude = -73.5673,
        TimeZoneId = "America/Toronto",
        Headcount = 26,
        IsHeadquarters = true,
        ActionLabel = "View Montreal studio",
        Members = [new OfficeTeamMember("Camille Bouchard", "Principal Designer")]
    }
];
map.OfficeInvoked += (_, e) => OpenCareers(e.Office.Id);
```

### 控制顯示與選取狀態

- `ShowDaylight`、`ShowArcs` 與 `ShowLocalTime` 分別控制日光晨昏線著色、城市連線弧線以及當地時間顯示。
- `OpenHourStart`（預設 `9`）與 `OpenHourEnd`（預設 `18`）定義各辦公室當地時區的平日營業時段。
- `SelectedOfficeId` 支援雙向繫結；也可透過 `SelectOffice(id)`、`NextOffice()`、`PreviousOffice()` 與 `ClearSelection()` 在程式碼中切換。`SelectionChanged` 回報選取變化；點擊卡片操作連結、在信標上按 `Enter` / `Space` 或再次點擊已選取的信標會觸發 `OfficeInvoked`。
- 啟用 `AutoCycle` 後，完整動效下閒置時每 5 秒自動輪換一個辦公室，指標懸停或鍵盤聚焦於區塊內時自動暫停。

## API 參考

<!-- api: OfficesMap -->

## 無障礙

- 區塊以 `Heading` 命名（公開為二級標題）。
- 點陣地圖畫布與日光圖例標記為純裝飾（`AccessibilityView.Raw`）；每個可見辦公室信標都是可聚焦按鈕，其無障礙名稱包含城市、國家、當地時間、營業／非營業狀態與人數。
- 禮貌即時區域會播報新選取的城市，以及跨過營業時間邊界時的營業辦公室數量變化。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` / `Shift+Tab` | 透過漫遊 Tab 焦點進入目前選取的信標，並移入詳情卡片中的控制項。 |
| `Left` / `Right` | 依由西向東順序選取並聚焦上一個或下一個可用辦公室。 |
| `Home` / `End` | 跳到最西端或最東端的可用辦公室。 |
| `Enter` / `Space` | 為目前聚焦的辦公室觸發 `OfficeInvoked`。 |
| `Escape` | 關閉詳情卡片並將焦點返回對應信標。 |

## 動效

| 變化 | 完整 | 減弱 | 關閉 |
|---|---|---|---|
| 營業中辦公室信標與弧線 | 在 `LiveLoop` 上執行同心脈衝環與最多三條帶抵達波紋的環境弧線（離開檢視區自動暫停） | 靜止信標與靜態弧線 | 靜止信標與靜態弧線 |
| 詳情卡片切換 | 沿保留速度的 `Smooth` 彈簧滑行至新城市，內容快速模糊上升切換 | 直接定位，無滑行 | 立即 |
| `AutoCycle` | 閒置時每 5 秒輪換一次（懸停或聚焦時暫停） | 停用 | 停用 |

## 響應式

- 斷點跟隨區塊自身寬度。寬度小於 620 px（`:compact`）時隱藏桌面端地圖標籤與浮動圖例，點陣切換為緊湊密度，信標從 32 px 縮小至 28 px，即時營業統計膠囊換行至標題下方。
- 小於 620 px 時，浮動詳情卡片切換為地圖下方的可橫向捲動城市分頁列（`GlidingPillBar`）加停靠卡片，確保窄螢幕上不會遮擋任何信標。

## 相關元件

- `ContactSection`：適合單一地址搭配聯絡表單或支援管道。
- `TeamShowcase`：適合展示團隊成員而非工作室地理分布。
- `StatsBand`：適合在地圖旁呈現公司核心規模指標。
