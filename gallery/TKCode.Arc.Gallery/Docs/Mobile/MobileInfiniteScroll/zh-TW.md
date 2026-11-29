---
title: 行動端無限捲動
summary: 接近清單底部時自動觸發載入更多的垂直捲動容器，內建載入指示器、已無更多與點擊重試狀態。
source-hash: 1b0e21a43ba8
---

<Demo name="Basic" />

## 何時使用

`InfiniteScroll` 將動態消息、時間軸或搜尋結果包裹在垂直 `ScrollViewer` 中，在使用者捲到底部前自動載入下一頁。

- **無縫預先載入**：透過 `Threshold`（預設 `80` px）控制距離底部多少像素時觸發載入。
- **友善的非同步生命週期**：可在 `LoadMoreRequested` 中呼叫 `GetDeferral()`（與 `PullToRefresh` 一致），或直接雙向繫結 `IsLoading` 與 `Command`。
- **完善的失敗與結束態**：設定 `HasError="True"` 會呈現 52 px 的點擊重試底列，設定 `HasMore="False"` 則顯示 `FinishedText`。

即時範例在手機外框中執行，由滑鼠模擬驅動；Android 與 iOS 實機上的觸控慣性捲動尚未在此驗證。

## 何時不用

- **短固定設定頁**：直接將 `ListGroup` 放進可捲動 `Page`。
- **頂部下拉重新整理**：可將 `InfiniteScroll` 放進 `PullToRefresh` 中組合使用。

## 用法

將 `InfiniteScroll` 放進 `IsScrollable="False"` 的 `Page` 中，使其內部 `ScrollViewer` 接管檢視區高度，並監聽 `LoadMoreRequested` 或繫結 `Command`。

```xml
<arcm:InfiniteScroll xmlns="https://github.com/avaloniaui"
                     xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                     Threshold="80"
                     LoadingText="Loading more…"
                     FinishedText="You're all caught up">
    <arcm:ListGroup Header="Feed">
        <arcm:ListItem Content="Item 1" />
        <arcm:ListItem Content="Item 2" />
    </arcm:ListGroup>
</arcm:InfiniteScroll>
```

### 與 `PullToRefresh` 組合

`PullToRefresh` 會自動尋找子樹中的 `ScrollViewer` 且僅在 `Offset.Y <= 0` 時接管下拉，因此直接將 `<arcm:InfiniteScroll>` 作為 `<arcm:PullToRefresh>` 的內容即可同時擁有頂部下拉重新整理與底部無限載入，且無手勢衝突。

### Token

`InfiniteScrollToken` 保存 `FooterMinHeight`（52）、`SpinnerSize`（18）、`SpinnerThickness`（2）與 `ContentGap`（8）。載入旋轉器強調色、狀態文字顏色與字體均來自 ArcDesign Token。

## API 參考

<!-- api: MobileInfiniteScroll -->

## 無障礙

錯誤重試底列保持 52 px 最小觸控高度（`FooterMinHeight`），便於在觸控螢幕上輕鬆點按重試；載入、完成與錯誤狀態均以可讀文字呈現。

## 動效

`IsLoading` 為 true 時底列顯示 `ArcSpinner`；載入、已無更多與錯誤態之間即時切換，避免額外抖動。

## 響應式

- `InfiniteScroll` 沒有斷點，在直向手機、橫向手機與平板上均自動鋪滿 `Page` 內容區域。
- 預設停用水平捲動，確保內部 `ListGroup` 與 `SwipeableRow` 保持滿寬排布。

## 相關元件

- `MobilePullToRefresh`：可包裹在 `InfiniteScroll` 外層的下拉重新整理容器。
- `MobileListGroup`：常放於 `InfiniteScroll` 內的分組清單容器。
- `MobileSwipeableRow`：動態消息中支援左右側滑操作的清單列。
