---
title: 行動端滾輪選擇器
summary: iOS 風格的垂直慣性滾輪選擇器，帶越界橡皮筋阻尼、速度吸附與逐項觸覺回饋。
source-hash: 9b419f5577fe
---

<Demo name="Basic" />

## 何時使用

`WheelPicker` 讓使用者快速撥動有序清單（小時、分鐘、年份、尺寸等），並乾淨地吸附到單個選項。

- **多欄組合選擇**：在 `Grid` 中並排擺放兩到三個滾輪（如時/分或年/月/日），常放進 `Sheet` 或 `ModalPage`。
- **中等長度有序清單**：在 10 到 60 個選項間跳轉時，比反覆點擊 `-` / `+` 高效得多。

即時範例在手機外框中執行，由滑鼠模擬驅動；Android 與 iOS 實機上的慣性手感與逐項震動尚未在此驗證。

## 何時不用

- **兩到四個選項**：使用 `Segmented` 或 `RadioCards`。
- **緊湊設定列**：使用 `Picker`（點擊彈出 `ActionSheet`）。
- **需搜尋的超長清單**：使用 `Searchbar` 搭配可捲動 `ListGroup`。

## 用法

內嵌填寫 `Items` 或繫結 `ItemsSource`（可選 `DisplayMemberBinding`），雙向繫結 `SelectedIndex` 或 `SelectedItem`。透過 `VisibleItemCount`（自動取奇數，預設 5）控制同時可見的列數。

```xml
<arcm:WheelPicker xmlns="https://github.com/avaloniaui"
                  xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                  xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                  VisibleItemCount="5">
    <arcm:WheelPicker.Items>
        <x:String>09:00</x:String>
        <x:String>10:00</x:String>
        <x:String>11:00</x:String>
        <x:String>12:00</x:String>
    </arcm:WheelPicker.Items>
</arcm:WheelPicker>
```

### 慣性與觸覺回饋

垂直拖曳一比一跟手，越過首尾項後呈現橡皮筋阻力；放開時按速度向前投影並以平滑彈簧吸附到最近的項。每次滾過選項邊界、點選列或按鍵切換都會透過 `Haptics` 觸發 `HapticKind.Selection`。

### Token

`WheelPickerToken` 保存 `ItemHeight`（40）、`BandInset`（8）與 `DisabledOpacity`（0.5）。中間醒目顯示帶、配色與字體均來自 ArcDesign Token。

## API 參考

<!-- api: MobileWheelPicker -->

## 無障礙

點擊中心上方或下方的任意可見列會直接滾至該項。取得焦點時支援上/下方向鍵逐項移動以及 Home / End 跳至首尾。

## 動效

滾輪位置由 `MotionValue<double>` 驅動：拖曳一比一跟手，越界使用 `RubberBand`，放開將速度交給平滑彈簧停靠。選項隨偏離中心的距離漸隱。減弱動效時直接跳至選中項。

## 響應式

- `WheelPicker` 沒有斷點，高度固定為 `VisibleItemCount * ItemHeight`（預設 200 px），寬度填滿所在欄。
- 多欄滾輪放進等寬 `Grid`（`ColumnDefinitions="*,*"`）在 360 px 窄螢幕上也能良好排布，過長文字自動省略號截斷。
- 臨時選擇場景建議放進 `Sheet` 或 `ModalPage`，避免常駐佔用螢幕高度。
- 在桌面與平板裝置上同時支援滑鼠滾輪與鍵盤方向鍵。

## 相關元件

- `MobilePicker`：點擊後彈出 `ActionSheet` 的清單列選擇器。
- `MobileSheet`：承載臨時滾輪選擇器的常用底部面板。
- `MobileNumberStepper`：適合列內緊湊數值微調。
