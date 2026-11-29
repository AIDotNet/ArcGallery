---
title: 行動端日期滾輪選擇器
summary: 點擊後從底部彈出多欄聯動滾輪面板的清單列，用於選擇日期、時間或日期時間。
source-hash: d48d8e66dce7
---

<Demo name="Basic" />

## 何時使用

`DateWheelPicker` 繼承自 `ListItem`，在列尾顯示已選中的日期或時間，點擊後彈出帶取消與確認列的底部 `Sheet`，內含聯動 `WheelPicker` 滾輪欄。

- **行動端表單與行程**：無需在狹小的日曆格中點選，單手即可快速撥選生日、提醒時間或行程開始時間。
- **自動校驗日曆天數**：切換年份或月份時，日期滾輪會自動按平年/閏年與大小月更新為 28、29、30 或 31 天並平滑鉗位。

即時範例在手機外框中執行，由滑鼠模擬驅動；Android 與 iOS 實機上的慣性手感與震動回饋尚未在此驗證。

## 何時不用

- **從任意文字標籤中選擇**：使用 `Picker`（彈出 `ActionSheet`）或直接使用 `WheelPicker`。
- **桌面端日期範圍或整月檢視**：使用桌面端 `DatePicker` 或 `Calendar`。

## 用法

直接將 `DateWheelPicker` 放進 `Page` 內的 `ListGroup`。透過 `Mode` 選擇 `Date`、`Time` 或 `DateTime`，按需設定 `MinYear`、`MaxYear` 與 `MinuteInterval`（例如 `5` 或 `15`），並雙向繫結 `SelectedDateTime`。

```xml
<arcm:ListGroup xmlns="https://github.com/avaloniaui"
                xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                Header="Schedule">
    <arcm:DateWheelPicker Content="Reminder"
                          Mode="Time"
                          MinuteInterval="5"
                          SheetTitle="Reminder time" />
</arcm:ListGroup>
```

### 面板託管與系統返回

點擊清單列時，`DateWheelPicker` 會將底部 `Sheet` 掛載到最近的祖先 `Page` 上，自動繼承安全區邊距並接入 `MobileBackNavigation`（按下 Android 系統返回鍵會關閉面板而不提交）。點擊「Done」提交 `SelectedDateTime` 並觸發 `ValueChanged`；點擊「Cancel」、遮罩或下拉關閉則放棄修改。

### Token

`DateWheelPickerToken` 保存 `ValueMaxWidth`（180）與 `HeaderHeight`（44）。清單列版面繼承 `ListItemToken`，底部面板繼承 `SheetToken`，滾輪欄繼承 `WheelPickerToken`。

## API 參考

<!-- api: MobileDateWheelPicker -->

## 無障礙

由於繼承自 `ListItem`，點擊清單列或聚焦後按 Enter / Space 均可開啟面板。面板內每個滾輪均支援點擊跳轉與上/下/Home/End 鍵操作，取消與確認按鈕均具備完整的 44 px 命中區域。

## 動效

底部面板沿用 `Sheet` 的彈簧進出動效，各欄沿用 `WheelPicker` 的慣性捲動與越界橡皮筋回彈。減弱動效時面板與滾輪均直接定位。

## 響應式

- `DateWheelPicker` 沒有斷點，可自適應手機與平板寬度的 `ListGroup`，列尾過長讀數按 `ValueMaxWidth` 省略截斷。
- `DateTime` 模式下五欄採用比例欄寬（`1.4*, *, *, *, *`），即使在 360 px 窄螢幕上四位年份與兩位月/日/時/分也能清晰顯示。
- 底部安全區邊距自動從宿主 `Page` 繼承。

## 相關元件

- `MobileWheelPicker`：`DateWheelPicker` 內部使用的單欄慣性滾輪。
- `MobilePicker`：點擊後彈出 `ActionSheet` 的通用選項列。
- `MobileSheet`：承載滾輪選擇器的底部抽屜容器。
