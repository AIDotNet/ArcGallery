---
title: 行動端觸控滑桿
summary: 觸控優先的行動端滑桿，具備 44 px 命中熱區、拖曳時懸浮數值氣泡以及步進與邊界觸覺回饋。
source-hash: 5617ddb52cb2
---

<Demo name="Basic" />

## 何時使用

`TouchSlider` 讓使用者在水平區間內連續拖動或按固定步長調整數值，適合音量、螢幕亮度、播放進度或字體縮放。

- **防手指遮擋讀數**：拖曳期間，圓鈕上方會浮現數值氣泡，避免手指擋住目前數值。
- **步進與邊界手感**：在離散 `Step` 模式下跨過每一檔都會觸發選擇回饋，到達 `Minimum` 或 `Maximum` 端點時透過 `Haptics` 觸發輕微撞擊回饋。

即時範例在手機外框中執行，由滑鼠模擬驅動；Android 與 iOS 實機上的觸控手感與震動回饋尚未在此驗證。

## 何時不用

- **精確小範圍整數（1–99）**：需要逐一微調時優先使用 `NumberStepper`。
- **具名列舉選項**：使用 `Segmented`、`Picker` 或 `WheelPicker`。
- **二態開關**：使用 `Switch`。

## 用法

設定 `Minimum`、`Maximum` 並雙向繫結 `Value`。`Step` 保持 `0` 表示連續調整，設為正數則按步長吸附。可透過 `FormatString`（預設 `"0.##"`）自訂氣泡格式，或設定 `ShowValueBubble="False"` 關閉氣泡。

```xml
<arcm:TouchSlider xmlns="https://github.com/avaloniaui"
                  xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                  Minimum="0"
                  Maximum="100"
                  Step="5"
                  Value="60"
                  FormatString="0'%'" />
```

### 懸浮氣泡與觸覺回饋

點擊 44 px 命中區域內任意位置都會立即定位滑桿並進入拖曳。`IsDragging` 為 true 時，`:dragging` 偽類會用強調色描邊醒目顯示滑桿圓鈕，並在其上方顯示數值氣泡；氣泡會自動限制在控制項左右邊界內，貼近 0% 或 100% 時也不會裁切。

### Token

`TouchSliderToken` 保存 `TouchTarget`（44）、`TrackHeight`（6）、`ThumbSize`（28）與 `DisabledOpacity`（0.4）。軌道填充、圓鈕表面與陰影、氣泡配色和字級均來自 ArcDesign Token。

## API 參考

<!-- api: MobileTouchSlider -->

## 無障礙

`TouchSlider` 支援鍵盤聚焦，未明確設定 `AutomationProperties.Name` 時自動以 `FormattedValue` 作為無障礙名稱。取得焦點時支援左/下減小、右/上增大（步長為 `Step`，連續模式下為總區間 5%），Home / End 跳至最小值與最大值。

## 動效

拖曳過程中圓鈕、進度填充與懸浮氣泡一比一緊跟指標，零延遲回應。控制項不附帶懸停態動效。

## 響應式

- `TouchSlider` 沒有斷點：水平方向自動鋪滿容器，在 360 px 窄螢幕手機與平板上均保持 44 px 最小觸控高度。
- 懸浮數值氣泡會自動約束在控制項寬度內，起點與終點處也不會溢出螢幕邊緣。
- 建議在滑桿上方保留至少 12–16 px 的垂直間距，讓懸浮氣泡有充裕的展示空間。

## 相關元件

- `MobileNumberStepper`：帶長按加速的減/加步進器。
- `MobileWheelPicker`：適合有序清單的垂直慣性滾輪。
- `MobileSwitch`：二態開關元件。
