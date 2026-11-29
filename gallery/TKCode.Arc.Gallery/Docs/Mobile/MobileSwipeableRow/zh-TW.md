---
title: 行動端側滑列
summary: 橫向滑動即可露出左側或右側操作按鈕（如釘選、封存、刪除）的清單列，支援全滑觸發。
source-hash: 9acde034acab
---

<Demo name="Basic" />

## 何時使用

`SwipeableRow` 包住 `ListItem`、`ListCell` 或自訂列，讓使用者不必點進詳情，也無需在列尾堆疊按鈕，就能對單列快速操作。

- **收件匣與動態串**：一次橫向滑動即可釘選、封存、標為已讀或刪除訊息。
- **可編輯清單**：在 `ListGroup` 中提供快捷移除或次要操作。

即時範例在手機外框中執行，由滑鼠模擬驅動；Android 與 iOS 實機上的觸感與震動回饋尚未在此驗證。

## 何時不用

- **必須始終顯眼的核心操作**：側滑按鈕預設隱藏，關鍵操作仍應保持可見或在詳情頁內提供入口。
- **單側超過兩到三個操作**：選項較多時應使用 `ActionSheet`。
- **列內包含橫向捲動內容**：橫向側滑會與列內橫滑爭搶手勢。

## 用法

用 `SwipeableRow` 包住 `ListItem`（或 `ListCell`），設定 `LeadingActions`（右滑露出）與 `TrailingActions`（左滑露出）。`ListGroup` 會將 `SwipeableRow` 視為原生列容器，不會二次包裹；在同一群組內滑開一列會自動收起其他已展開的列。

```xml
<arcm:ListGroup xmlns="https://github.com/avaloniaui"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                xmlns:arc="https://github.com/AIDotNet/TKCode.Arc"
                xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                Header="Today">
    <arcm:SwipeableRow>
        <arcm:SwipeableRow.LeadingActions>
            <arcm:SwipeRowAction Label="Pin"
                                 Icon="{x:Static arc:ArcIcons.Pin}"
                                 Role="Primary"
                                 Command="{Binding PinCommand}" />
        </arcm:SwipeableRow.LeadingActions>
        <arcm:SwipeableRow.TrailingActions>
            <arcm:SwipeRowAction Label="Archive"
                                 Icon="{x:Static arc:ArcIcons.Archive}"
                                 Command="{Binding ArchiveCommand}" />
            <arcm:SwipeRowAction Label="Delete"
                                 Icon="{x:Static arc:ArcIcons.Trash2}"
                                 Role="Destructive"
                                 Command="{Binding DeleteCommand}" />
        </arcm:SwipeableRow.TrailingActions>
        <arcm:ListItem Content="Design review"
                       Subtitle="Updated the mobile safe-area tokens"
                       ShowChevron="True" />
    </arcm:SwipeableRow>
</arcm:ListGroup>
```

每個 `SwipeRowAction` 支援 `Label`、`Icon`、`Role`（`Normal`、`Primary` 或 `Destructive`）、`Command`、`CommandParameter`、`ClosesOnInvoke`、`IsEnabled` 與 `IsVisible`。點擊滑開的內容區會收起操作列，不會誤觸內部 `ListItem`。

### 全滑觸發與邊緣相容

開啟 `AllowFullSwipe`（預設開啟）時，拖過操作列並越過全滑門檻後，會透過 `Haptics` 觸發中等震動提示，並在放開時自動執行該側首個可見且可用的操作。位於可返回的 `NavigationStack` 中時，從左邊緣（`NavigationStack.EdgeWidth`）開始的右滑會自動讓路給頁面堆疊的邊緣返回手勢，不與 `LeadingActions` 衝突。

### Token

`SwipeableRowToken` 保存幾何尺寸：`ActionWidth`（76）、`IconExtent`（20）、`IconGap`（4）與 `DisabledOpacity`（0.5）。顏色（`Surface`、`SurfaceMuted`、`Accent`、`Danger`）全部來自 ArcDesign Token。

## API 參考

<!-- api: MobileSwipeableRow -->

<!-- api: MobileSwipeRowAction -->

## 無障礙

側滑手勢並非對所有使用者都顯而易見，關鍵操作應同時在詳情頁或 `ActionSheet` 中提供替代入口。每個露出的操作按鈕都以 `Label` 作為無障礙名稱，支援鍵盤焦點且高度至少 44 px。

## 動效

在操作列寬度內列內容一比一跟手滑動，超出後帶橡皮筋阻尼，放開時將手指速度交給平滑彈簧吸附展開或收起。減弱動效時列直接跳到展開或收起位置，不拉伸，但全滑與點擊操作仍正常運作。

## 響應式

- `SwipeableRow` 沒有斷點。它填滿所在 `ListGroup` 或容器寬度，並將拖曳鎖定在水平軸，不干擾清單的縱向捲動。
- 每個可見操作按鈕寬 76 px（`ActionWidth`）、高至少 44 px；建議單側控制在 1 到 3 個按鈕，確保在 360 px 窄螢幕上列內容仍保留可見區域。
- 放在可返回的 `NavigationStack` 中時，左邊緣起手的右滑會讓路給系統/頁面堆疊返回手勢。
- 重要操作應搭配可見的替代入口。

## 相關元件

- `MobileListGroup`：將側滑列與標準 `ListItem`、`ListCell` 組合在同一分組卡片中。
- `MobileActionSheet`：單列操作超過三個時更合適。
- `MobileNavigationStack`：與左邊緣返回手勢協同工作。
