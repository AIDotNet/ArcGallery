---
title: 極光首屏
summary: 電影感全螢幕首屏區塊：緩緩升騰的極光光帶、逐詞顯現的標題、帶快捷鍵提示的行動按鈕，以及內建即時自動分診收件匣的霧面玻璃產品視窗。
source-hash: 94ca653862d8
---

<Demo name="Preview" />

## 何時使用

`AuroraHero` 為開發者工具、SaaS 或 AI 工作流到達頁在一屏之內同時呈現氛圍光影與可運作的產品介面。七道極光光幕在置中標題後方升起，並將流動的鏡面高光灑在霧面玻璃產品視窗的頂緣；視窗內的收件匣會即時接收新回報、在分析時呈現微光骨架，隨後自動分派至負責團隊。深色模式下呈現靜謐午夜極光，淺色模式則切換為通透晨曦色調。

- **旗艦 SaaS 或開發者工具發表頁**：以「自動化流程正在運作」作為第一屏核心訴求。
- **深色優先或雙主題到達頁**：需要層次分明的背景光感，同時在淺色模式下保持清晰克制。
- **互動式首屏體驗**：讓訪客透過按鈕或快捷鍵提交測試回報並立即檢視分派依據。

## 何時不用

- **需要放入自訂媒體或安裝指令的首屏**：請使用 `HeroSection`，它提供 `Centered`、`Split`、`Minimal` 版面以及自訂 `Media` 插槽。
- **核心目標是收集電子郵件**：請使用 `HeroSignup`。
- **同一頁面放置多個首屏**：`AuroraHero` 會佔滿一屏並驅動連續動畫背景。

## 用法

`AuroraHero` 位於 `TKCode.Arc.Blocks.Marketing` 套件中（透過 `UseArcBlocksMarketing()` 註冊，也已包含在整合套件 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。不設定屬性時會呈現完整的範例工作區（`Halyard` / `Tidewater`），內含五筆已分派工單與六筆即時進入佇列。

```xml
<arc:AuroraHero Title="Every issue finds its owner"
                Description="Incoming reports trace code ownership and route to the right team automatically."
                PrimaryActionLabel="Start free"
                SecondaryActionLabel="File a test issue"
                ShortcutKey="C" />
```

### 自訂分診佇列與程式碼控制

為 `TriageItems` 指派 `AuroraHeroTriageItem` 清單：`IsRouted = true` 的項目會立即顯示在收件匣中，`IsRouted = false` 的項目組成待進入佇列，在完整動效下依 `TriageInterval`（預設 `3.8` 秒）自動抵達，經過 `RouteDelay`（預設 `1.8` 秒）的微光分析後完成分派。設定 `IsTriageLive="False"` 可改為僅由次要按鈕、`ShortcutKey` 或 `RouteNextItem()` 按需推進，呼叫 `ResetTriage()` 則恢復初始佇列與計數。

<Demo name="CustomQueue" />

```csharp
hero.TriageItems =
[
    new AuroraHeroTriageItem
    {
        Id = "rel-edge-104",
        Key = "EDG-104",
        Title = "Regional DNS health probe flickered during certificate rotation",
        Team = "Infra",
        Priority = "High",
        Status = "Routed",
        AssigneeInitials = "AL",
        AssigneeName = "Amara Lin",
        IsRouted = true
    },
    new AuroraHeroTriageItem
    {
        Id = "inc-auth-1",
        Title = "SAML assertion clock skew rejects enterprise login",
        Team = "API",
        Priority = "Urgent",
        AssigneeInitials = "NR",
        AssigneeName = "Nadia Rao",
        IsRouted = false
    }
];
hero.TriageItemRouted += (_, e) => TrackRouting(e.Item.Key, e.RoutedCount);
```

### 行動按鈕、命令與光影氛圍

- 點擊主按鈕會觸發 `PrimaryActionInvoked` 並執行 `PrimaryActionCommand`；除非處理常式設為 `e.Handled = true`，按鈕會轉為帶勾選圖示的 `PrimaryDoneLabel`，並原地替換 `Footnote`。
- 點擊次要按鈕（或在首屏可見且焦點不在文字輸入框時按下 `ShortcutKey`，預設 `"C"`）會觸發 `SecondaryActionInvoked`、執行 `SecondaryActionCommand`，並在未標記處理時提交下一筆佇列回報。將 `ShortcutKey` 設為 `null` 或空字串即可停用快捷鍵並隱藏鍵帽提示。
- 調整 `AuroraIntensity`（`0` 到 `1`，預設 `0.85`）可微調極光與玻璃頂緣高光強度；設定 `IsAuroraAnimated="False"` 則維持靜止畫面。

## API 參考

<!-- api: AuroraHero -->

## 無障礙

- 首屏地標以 `Title` 命名（缺省時回退至 `Label`）。產品視窗以 `WindowTitle` 公開為群組，右側詳情窗格命名為 `"Selected issue"`。
- 極光畫布、玻璃高光覆層與行內鍵帽皆標記為純裝飾（`AccessibilityView.Raw`）；次要按鈕透過說明文字向輔助技術傳達 `ShortcutKey`。
- 禮貌即時區域會播報新抵達的回報、完成分派的工單編號／團隊／負責人，以及主按鈕確認訊息。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` / `Shift+Tab` | 在主按鈕、次要按鈕及互動分診列（寬度 ≥ 860 px）之間移動焦點。 |
| `Up` / `Down` / `Home` / `End` | 在產品視窗的分診列間導覽。 |
| `Enter` / `Space` | 啟動聚焦按鈕，或選取分診列檢視其分派依據。 |
| `ShortcutKey`（預設 `C`） | 首屏可見且焦點不在輸入框時提交一筆測試回報。 |

## 動效

| 變化 | 完整 | 減弱 | 關閉 |
|---|---|---|---|
| 進場 | 逐詞顯現標題、文案上浮 12 px、極光自地平線升起，霧面玻璃視窗在 1.55 秒內由 16° 透視傾角平滑歸正 | 柔和淡入，無傾斜或位移 | 立即呈現 |
| 極光光幕與玻璃邊光 | 七道光束以 16.5–24.5 秒錯峰週期在 30 fps 的 `LiveLoop` 上搖曳（離屏自動暫停），與玻璃高光邊同步 | 靜止單幀 | 靜止單幀 |
| 即時自動分診 | 依 `TriageInterval` 落入新回報，微光分析 `RouteDelay` 後完成分派，選取亮帶平滑跟隨並滾動 `AnimatedCounter`；懸停視窗時暫停 | 暫停自動抵達；手動提交最多 600 ms 完成分派 | 暫停自動抵達；手動提交立即完成分派 |

## 響應式

- 斷點跟隨首屏自身寬度：標題字級隨寬度在 30 px 到 56 px 之間平滑縮放。
- 寬度低於 760 px（`:compact`）與 560 px（`:narrow`）時外邊距與垂直間距逐步收緊；低於 360 px（`:stack-actions`）時兩個行動按鈕改為垂直全寬堆疊。
- 霧面玻璃產品視窗內部在低於 860 px 時隱藏右側詳情窗格，在低於 620 px 時隱藏左側工作區欄、頂部狀態群組與列尾中繼標籤，確保小螢幕上工單標題依然易讀。

## 相關元件

- `HeroSection`：提供置中、分欄（工作流）與極簡三種首屏版面及自訂 `Media` 插槽。
- `HeroSignup`：以行內電子郵件註冊表單為核心的首屏區塊。
- `ZoomIntoUi`：在到達頁下方進一步推近展示產品介面細節。
