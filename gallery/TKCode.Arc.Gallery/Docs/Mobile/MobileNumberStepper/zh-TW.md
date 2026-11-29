---
title: 行動端數值步進器
summary: 觸控優先的加減數值步進器，帶 44 px 命中熱區、長按連發加速與觸覺回饋。
source-hash: 18c4271af177
---

<Demo name="Basic" />

## 何時使用

`NumberStepper` 用拇指按離散步長調整有上下界的數值。

- **數量與人數**：入住人數、商品數量、重複次數。
- **緊湊設定列**：可直接放進 `ListItem.Trailing`，無需彈出軟鍵盤。

即時範例在手機外框中執行，屬於桌面模擬；實機觸覺回饋尚未在此驗證。

## 何時不用

- **超大範圍（如 0 到 10,000）**：直接用 `TextField` 輸入更快。
- **連續無離散步長的調節**：不需要精確步進時滑桿更合適。

## 用法

設定 `Minimum`、`Maximum`、`Step` 與雙向繫結的 `Value`。用 `FormatString`（預設 `"0.##"`）格式化顯示文字，需要首尾循環時開啟 `IsWrapping="True"`。

```xml
<arcm:ListItem xmlns="https://github.com/avaloniaui"
               xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               Content="Adults">
    <arcm:ListItem.Trailing>
        <arcm:NumberStepper Minimum="1" Maximum="10" Step="1" Value="2" />
    </arcm:ListItem.Trailing>
</arcm:ListItem>
```

### 長按連發與觸覺回饋

按住 `-` 或 `+` 超過 400 ms 後自動連續步進，並在連續若干步後加速，放開或到達極值時立即停止。每次步進透過 `Haptics` 觸發 `HapticKind.Selection`，觸頂/觸底觸發 `HapticKind.Light`。

### Token

`NumberStepperToken` 保存 `TouchTarget`（44）、`ValueMinWidth`（44）、`ValuePadding`（左右 8）、`IconExtent`（16）與 `DisabledOpacity`（0.4）。顏色、圓角與字體均來自 ArcDesign Token。

## API 參考

<!-- api: MobileNumberStepper -->

## 無障礙

加減按鈕均為 44 × 44 觸控目標，到達 `Minimum` / `Maximum` 時自動停用（未開啟 `IsWrapping` 時）。取得焦點時支援上/右遞增、下/左遞減，Home / End 跳至極值。

## 動效

按壓按鈕時背景按快速曲線變暗，無懸停態。減弱動效時即時切換。

## 響應式

- `NumberStepper` 沒有斷點，整體保持由兩個 44 px 按鈕與數值區構成的緊湊寬度。
- 在 360 px 窄螢幕上可直接嵌入 `ListItem.Trailing`，與標題和副標題自然並排。
- 合理設定 `FormatString` 控制數值長度，為左側標籤留出足夠空間。
- 若需在手機上輸入大跨度數字，改用帶數字軟鍵盤的 `TextField`。

## 相關元件

- `MobileListGroup`：常在 `ListItem.Trailing` 中嵌入步進器。
- `MobileWheelPicker`：適合從較長的有序清單中捲動選擇。
- `MobileSwitch`：適合二元開/關設定。
