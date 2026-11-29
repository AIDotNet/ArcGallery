---
title: 行動端驗證碼輸入
summary: 由單一底層輸入框驅動的觸控宮格驗證碼與 PIN 輸入控制項，支援整串貼上過濾與觸覺回饋。
source-hash: d9f9aa90a3a3
---

<Demo name="Basic" />

## 何時使用

`PinInput` 用於採集短定長的簡訊驗證碼（OTP）或數字 PIN 密碼。

- **簡訊自動填入與整串貼上**：所有宮格共用同一個隱藏 `TextField`，讓 iOS / Android 軟鍵盤、簡訊驗證碼自動填入與貼上 `"482-916"` 都能順暢填入，避免在多個輸入框之間反覆切換焦點。
- **密碼遮罩**：設定 `MaskChar="•"` 可隱藏已輸入字元，用於解鎖 PIN 或支付口令。

即時範例在手機外框中執行，由滑鼠與桌面鍵盤模擬驅動；Android 與 iOS 實機上的數字軟鍵盤切換與簡訊自動填入尚未在此驗證。

## 何時不用

- **一般帳號或密碼**：使用 `TextField` 並搭配 `PasswordChar`。
- **大段多行文字**：使用 `TextArea`。

## 用法

設定 `Length`（1 到 12，預設 `6`）並雙向繫結 `Code`。預設 `NumericOnly="True"` 會請求數字軟鍵盤並在貼上時自動濾除非數字字元；需要英數混合碼時將其設為 `False`。

```xml
<arcm:PinInput xmlns="https://github.com/avaloniaui"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               Length="6"
               Placeholder="·" />
```

### 完成態、錯誤態與觸覺回饋

每輸入一位會觸發 `HapticKind.Selection`；達到 `Length` 位時設定 `IsComplete`、觸發 `Completed` 與 `HapticKind.Success`。將 `HasError` 設為 `True` 會切換到危險色邊框（`:error` 偽類）並觸發 `HapticKind.Error`。呼叫 `Clear()` 可清空並重新聚焦輸入。

### Token

`PinInputToken` 保存 `CellHeight`（48）、`CellMaxWidth`（52）、`CellSpacing`（8）、`BorderWidth`（1）、`ActiveBorderWidth`（2）與 `DisabledOpacity`（0.4）。背景填充、聚焦強調邊框、錯誤邊框與字體均來自 ArcDesign Token。

## API 參考

<!-- api: MobilePinInput -->

## 無障礙

點擊控制項任意區域都會聚焦底層輸入（`NumericOnly` 為 true 時設定 `TextInputContentType.Digits` 與 Done 換行鍵）。退格鍵逐位刪除，貼上自動填入，並透過輔助說明播報已輸入位數。

## 動效

焦點邊框與游標在每次按鍵時即時切換，確保快速輸入與簡訊貼上俐落無拖影，不附帶懸停態動效。

## 響應式

- `PinInput` 沒有斷點：字元格排布在受 `CellMaxWidth` 約束的等寬 `Grid` 中，4 位、6 位與 8 位驗證碼從 360 px 窄螢幕手機到平板都能自適應且不溢出。
- 每個格子保持至少 `CellHeight`（48 px）的垂直觸控高度，滿足 44 px 以上觸控標準。

## 相關元件

- `MobileTextField`：單行填充文字輸入框。
- `MobileTextArea`：帶字元計數的多行文字框。
- `MobileNumberStepper`：離散加減數值步進器。
