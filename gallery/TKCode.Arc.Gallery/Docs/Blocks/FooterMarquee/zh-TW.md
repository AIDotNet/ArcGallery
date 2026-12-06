---
title: 跑馬燈頁尾
summary: 編輯風格網站頁尾：整合品牌導語、總部即時時鐘、響應式連結欄、暫停與回到頂部控制項，以及回應頁面捲動與拖曳甩動的大字詞標跑馬燈。
source-hash: eb9c392c42b4
---

<Demo name="Preview" />

## 何時使用

`FooterMarquee` 在清晰的多欄網站導覽下方展開一條橫貫全寬的動態大字詞標帶，為行銷頁或設計工作室網站畫下具記憶點的句點。超大詞標持續巡航，隨頁面縱向捲動加速並傾斜，指標懸停時平滑放緩，並支援橫向按住拖曳與慣性甩動；底部工具列包含版權聲明、法律連結、暫停／播放動效切換以及平滑回到頂部按鈕。

- **旗艦到達頁或設計工作室網站**：需要極具辨識度的字標排版收尾。
- **產品官網**：將四欄網站導覽、總部即時時鐘與動態品牌詞標帶融為一體。
- **位於 `ScrollViewer` 內的長頁面**：縱向捲動動量會自然帶動底部詞標加速傾斜。

## 何時不用

- **極簡文件頁尾或需要行內訂閱表單的頁尾**：請使用 `SiteFooter`，它提供附電子報訂閱的 `Columns`、`Minimal` 以及 `Logo` 三種版面。
- **應用程式內部狀態列或高密度工作台底列**：`FooterMarquee` 是面向整頁的行銷頁尾。
- **收尾行動呼籲橫幅**：請在頁尾上方使用 `CtaSection`，讓頁尾專注承擔導覽與品牌落款。

## 用法

`FooterMarquee` 位於 `TKCode.Arc.Blocks.Marketing` 套件中（透過 `UseArcBlocksMarketing()` 註冊，也已包含在整合套件 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。不設定屬性時會渲染範例 `Northwind` 品牌、蘇黎世即時時鐘、四欄導覽連結、法律連結以及帶旋轉 `✦` 星標的跑馬燈。

```xml
<arc:FooterMarquee Wordmark="Northwind"
                   Tagline="Operations software for teams that move physical things."
                   Company="Northwind Labs" />
```

### 自訂品牌、連結欄與連結

可透過 `Wordmark`、`Tagline`、`Company`、`Year`（或直接設定 `Copyright`）、`Location`（`FooterMarqueeLocation`，設為 `null` 隱藏即時時鐘）與 `SeparatorText`（預設 `"✦"` 繪製旋轉四角幾何星，自訂文字則渲染為快取排版分隔符）客製外觀。為 `Columns`（`FooterMarqueeColumn`）與 `LegalLinks`（`FooterMarqueeLink`）傳入連結資料，並監聽 `LinkInvoked`（`FooterMarqueeLinkInvokedEventArgs`）或繫結 `LinkCommand`。若 `LinkInvoked` 未標記為已處理，絕對 `http`、`https` 與 `mailto` 位址會自動透過平台啟動器開啟。

<Demo name="CustomBrand" />

```csharp
footer.Columns =
[
    new FooterMarqueeColumn(
        "Platform",
        new FooterMarqueeLink("Components", "/components"),
        new FooterMarqueeLink("Tokens", "/tokens", badge: "New")),
    new FooterMarqueeColumn(
        "Studio",
        new FooterMarqueeLink("Careers", "/careers", badge: "Hiring"),
        new FooterMarqueeLink("Status", "https://status.solstice.example", isExternal: true))
];
footer.LinkInvoked += (_, e) =>
{
    e.Handled = true;
    NavigateTo(e.Link.Href);
};
```

### 調節動效速度與捲動聯動

- `BaseSpeed`（預設 `68` px/s）設定靜止巡航速度；`HoverSpeedFactor`（預設 `0.18`）決定精細指標懸停時的減速倍率。
- `ScrollBoost`（預設 `1.8`，設為 `0` 停用）將 `ScrollContainer`（或最近的祖先 `ScrollViewer`）的縱向捲動速度耦合為跑馬燈加速度與傾斜角，最大傾角由 `MaxSkewDegrees`（預設 `12°`）限制。
- `IsDraggable`（預設 `true`）啟用橫向拖曳擦洗與慣性甩動；`IsPaused` 支援雙向繫結，也可呼叫 `TogglePause()` 切換。亦可從自訂捲動容器或程式碼呼叫 `ApplyScrollImpulse(deltaY)` 與 `Fling(velocityX)`。
- 監聽 `BackToTopRequested` 並設為 `e.Handled = true` 可覆寫內建平滑捲回頂部行為，或設為 `IsBackToTopVisible="False"` 隱藏按鈕。

## API 參考

<!-- api: FooterMarquee -->

## 無障礙

- 頁尾公開為 `ContentInfo` 地標，名稱取自 `Label`；品牌導語中的詞標為二級標題。
- 導覽欄群組以 `NavigationLabel` 命名，每欄連結以欄標題公開為 `List`；法律連結群組以 `LegalLabel` 命名。
- 帶 `Href` 的連結公開為 `Hyperlink`，無 `Href` 的連結公開為 `Button`；行內徽章會自動併入無障礙名稱。
- 超大跑馬燈帶標記為純裝飾（`AccessibilityView.Raw`），確保螢幕報讀器只讀出一次品牌標題而不會重複朗讀詞標副本。
- 暫停／播放按鈕實作 `IToggleProvider`，動態更新無障礙名稱（`PauseActionName` / `PlayActionName`），並透過禮貌即時區域播報 `PausedAnnouncement` 或 `ResumedAnnouncement`。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` / `Shift+Tab` | 依序在導覽連結、法律連結、暫停／播放切換與回到頂部按鈕間移動焦點。 |
| `Enter` / `Space` | 啟動目前聚焦連結、切換跑馬燈動效或捲回頁面頂部。 |

## 動效

| 變化 | 完整 | 減弱 | 關閉 |
|---|---|---|---|
| 詞標跑馬燈 | 在 `LiveLoop` 上持續巡航，經彈簧耦合捲動加速與傾斜，懸停減速至 0.18×，支援橫向拖曳與慣性甩動及星標隨路程旋轉 | 單次置中直立顯示並貼合檢視區寬度；停止循環、停用拖曳並隱藏暫停按鈕（`:static`） | 與減弱相同 |
| 連結與工具按鈕懸停 | 快速前景／背景過渡；外連箭頭移向 `(1, -1)` px，回到頂部箭頭上移 `2` px | 瞬時切換 | 瞬時切換 |
| 回到頂部捲動 | 在 `MotionValue<double>` 上執行 `Considered` 緩動捲回頂部（使用者手動捲動時立即取消） | 立即跳回頂部 | 立即跳回頂部 |

## 響應式

- 斷點跟隨頁尾自身寬度，而非視窗寬度。
- 寬度 ≤ 880 px（`:stacked`）時，品牌導語堆疊於連結欄上方，間隔 36 px。
- 寬度 ≤ 560 px（`:narrow`）時，上下內邊距收緊，連結網格從最多 4 欄切為 2 欄，底部法律與工具列改為縱向堆疊。
- 超大詞標字級隨檢視區寬度自適應縮放（動態模式 `56`–`210` px，靜態貼合模式 `36`–`210` px）。

## 相關元件

- `SiteFooter`：提供經典分欄（含電子報訂閱）、極簡與漸隱標誌三種網站頁尾版面。
- `CtaSection`：適合放在頁尾正上方的收尾行動呼籲區塊。
- `LogoMarquee`：適合展示客戶標誌循環列而非整站頁尾。
