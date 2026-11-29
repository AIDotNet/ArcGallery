---
title: 行動端多行文字方塊
summary: 觸控優先的多行文字輸入框，支援自動換行、可選清除按鈕、字元計數器與長按編輯選單。
source-hash: 753d7fe328ff
---

<Demo name="Basic" />

## 何時使用

`TextArea` 用於行動端表單中的多行輸入：個人簡介、評論、筆記與意見回饋。

- **多句輸入**：自動換行並向平台宣告多行軟鍵盤提示。
- **有字數上限的欄位**：搭配 `MaxLength` 開啟 `ShowCounter="True"` 即時顯示字數進度。
- **受控增高**：使用繼承的 `MinLines`（預設 3）與 `MaxLines` 控制自然增高並在超行後內部捲動。

即時範例在手機外框中執行，屬於桌面模擬；實機軟鍵盤表現尚未在此驗證。

## 何時不用

- **單行欄位**（姓名、電子郵件、密碼）：請使用 `TextField`。
- **搜尋輸入**：請使用 `Searchbar`。

## 用法

`TextArea` 衍生自 Avalonia `TextBox`，預設開啟 `AcceptsReturn="True"`、`TextWrapping="Wrap"`、`MinLines="3"` 與多行 `TextInputOptions`。

```xml
<arcm:TextArea xmlns="https://github.com/avaloniaui"
               xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               PlaceholderText="Tell people a little about yourself"
               MinLines="3"
               MaxLines="6"
               ShowCounter="True"
               MaxLength="140" />
```

### 長按編輯選單與 iOS 整合

與 `TextField` 一樣，`TextArea` 預設將 `TextEditMenu` 設為 `ContextFlyout`，長按提供剪下、拷貝、貼上與全選。在引入 `TKCode.Arc.Mobile.iOS` 且繼承 `ArcAppDelegate<App>` 的 iOS 應用中，長按會自動切換為 iOS 16+ 系統編輯選單並避免「允許貼上」彈窗。

### Token

`TextAreaToken`（識別 `MobileTextArea`）保存 `ContentPadding`（12 × 10）、`BorderWidth`（1）、`GlyphExtent`（18）與 `DisabledOpacity`（0.5）。顏色、圓角與字體均來自 ArcDesign Token。

## API 參考

<!-- api: MobileTextArea -->

## 無障礙

始終在 `TextArea` 上方提供可見標籤，不要只依賴 `PlaceholderText`。達到 `MaxLength` 上限時計數器會轉為危險色提示。

## 動效

取得或失去焦點時邊框按快速曲線變色。開啟 `ShowClearButton` 時清除按鈕從 0.6 縮放彈出（`PresenceHost`），消失更快。減弱動效時全部即時切換。

## 響應式

- `TextArea` 沒有斷點，填滿容器寬度並自動換行，無橫向捲動。
- `MinLines` 與 `MaxLines` 隨目前 `FontSize` 自動換算高度，自然適配大號字體。
- 放在開啟 `AvoidKeyboard="True"` 的可捲動 `Page` 或 `ModalPage` 中，確保游標留在軟鍵盤上方。
- 長表單建議設定 `MaxLines`，避免單個欄位把送出按鈕頂出螢幕。

## 相關元件

- `MobileTextField`：單行行動端文字輸入框。
- `MobileModalPage`：適合撰寫流程的全螢幕或卡片模態頁。
- `MobilePage`：為表單提供軟鍵盤避讓。
