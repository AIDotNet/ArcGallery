---
title: 行動端分頁輪播
summary: 支援橡皮筋越界阻尼、速度吸附、可點擊圓點指示器及首頁左緣讓路給返回手勢的橫向觸控分頁輪播。
source-hash: 6a522f5fa75a
---

<Demo name="Basic" />

## 何時使用

`CarouselPager` 用於展示一組滿寬橫向可滑動頁面（引導頁、商品圖集或精選卡片），並在下方提供可點擊的圓點指示器。

- **巢狀捲動友善**：垂直方向拖曳自動讓給父級 `Page` 捲動；第 1 頁左側 24 px 邊緣自動讓路給 `NavigationStack` 的右滑返回手勢，不產生手勢衝突。
- **跟手吸附與觸覺**：橫向拖曳一比一跟手，首尾頁越界呈現橡皮筋阻力，放開按速度投影平滑吸附，並在切頁時觸發 `HapticKind.Selection`。

即時範例在手機外框中執行，由滑鼠模擬驅動；Android 與 iOS 實機上的甩動慣性與震動效果尚未在此驗證。

## 何時不用

- **帶文字標籤的並列檢視切換**：使用 `Segmented` 或 `Tabbar`。
- **長清單流**：使用 `ListGroup` 或 `InfiniteScroll`。

## 用法

直接在 `CarouselPager` 內放置頁面控制項（內嵌 `Items`），或繫結 `ItemsSource` 與 `ItemTemplate`。雙向繫結 `SelectedIndex`，按需啟用 `Loop="True"`、關閉指示器 `ShowIndicators="False"`，或設定 `AutoPlayInterval`（拖曳期間自動暫停）。

```xml
<arcm:CarouselPager xmlns="https://github.com/avaloniaui"
                    xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                    Height="180"
                    Loop="True">
    <Border Padding="16">
        <TextBlock Text="First slide" />
    </Border>
    <Border Padding="16">
        <TextBlock Text="Second slide" />
    </Border>
</arcm:CarouselPager>
```

### 程式控制翻頁

程式碼中可呼叫 `Next()`、`Previous()` 或 `GoTo(index)` 翻頁；`SelectionChanged` 會攜帶 `OldIndex` 與 `NewIndex`。

### Token

`CarouselPagerToken` 保存 `IndicatorSize`（7）、`ActiveIndicatorWidth`（18）、`IndicatorSpacing`（6）與 `IndicatorStripHeight`（32）。啟用與未啟用指示點顏色來自 ArcDesign Token（`Accent` 與 `BorderStrong`）。

## API 參考

<!-- api: MobileCarouselPager -->

## 無障礙

`CarouselPager` 支援鍵盤聚焦並使用左/右/Home/End 鍵切換頁面。下方指示點具備 32 px 高的可點熱區，無需滑動即可直達任意頁。

## 動效

軌道水平位移由 `MotionValue<double>` 搭配 `Springs.Smooth` 驅動：拖曳一比一跟手，首尾越界使用 `RubberBand`，放開將速度交給彈簧停靠。減弱動效時直接切換頁面。

## 響應式

- `CarouselPager` 沒有斷點：每個子頁自動匹配檢視區精確寬度，從 360 px 窄螢幕手機到橫向與平板均可隨尺寸變化即時重排。
- 建議為 `CarouselPager` 指定明確 `Height`（或放入有限高容器），以確保頁面檢視區高度穩定。

## 相關元件

- `MobileNavigationStack`：首頁左邊緣滑動時會主動讓路給其返回手勢。
- `MobileSegmented`：帶文字標籤的橫向分段切換控制項。
- `MobileInfiniteScroll`：垂直觸底分頁載入容器。
