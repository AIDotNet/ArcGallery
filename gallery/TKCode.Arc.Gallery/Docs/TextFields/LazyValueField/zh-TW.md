---
title: 惰性值欄位
summary: 靜息態零編輯器的值欄位，閒置時僅繪製輕量文字、僅於編輯時按需掛載編輯器，專為高密度即時輪詢參數網格設計。
source-hash: 024112bad240
---

<Demo name="Preview" />

## 何時使用

在高密度參數網格、工業 HMI/SCADA 儀表板或即時診斷畫面中同時顯示數十至數百個參數項（其中大量唯讀點位以 1 Hz 持續輪詢更新，操作員偶爾點選單項調整並批次送出）時，使用 `LazyValueField`。

- **靜息態零編輯器**：未編輯時視覺樹中不含 `TextBox`、`ScrollViewer`、`FieldMessage` 或切換動畫容器；可選的 `Label` 與 `Unit` 僅在非空時按需建立。
- **編輯態按需掛載**：點擊、按 Enter/F2/Space 或呼叫 `BeginEdit()` 時才掛載編輯器，送出、取消或容器回收時立即移除。
- **批次送出與即時輪詢友善**：支援 `CommitMode="Deferred"`、`:dirty` / `IsDirty`、`Commit()` 與 `Revert()`；預設關閉 `AnimateExternalUpdates`，並在編輯中或存在未送出草稿時保護使用者輸入不被外部輪詢覆寫。

## 何時不用

- **一般表單輸入（需要驗證訊息與常駐輸入游標）**：使用 `Input` 或 `NumberField`。
- **單欄位即時重新命名並附帶非同步儲存狀態回饋**：使用 `InlineEdit`。

## 用法

雙向繫結 `Value`，依需求設定 `OriginalValue`、`CommitMode`、`Label`、`Unit` 或 `IsReadOnly`。若編輯態需要自訂控制項（如 `NumberField` 或 `Switch`），可透過 `EditorTemplate` 提供。

```xml
<arc:LazyValueField Label="Temperature setpoint"
                    Unit="°C"
                    Value="{Binding Setpoint}"
                    OriginalValue="{Binding SavedSetpoint}"
                    CommitMode="Deferred" />
```

## API 參考

<!-- api: LazyValueField -->

## 無障礙

- 使用 `LazyFocusRing` 提供鍵盤焦點環，靜息態不預先配置焦點邊框。
- 支援 `Enter`、`F2`、`Space` 進入編輯，`Enter` 送出，`Escape` 取消並將焦點歸還欄位。
- 依 `Label` 設定 `AutomationProperties.Name`，並嚴格遵守 `IsReadOnly`。

## 動效

- `AnimateExternalUpdates` 預設為 `False`，避免 1 Hz 遙測更新觸發模糊或位移動畫。
- 邊框底色與焦點過渡遵循 `ArcMotionLevel`。

## 響應式表現

- 適合於 `VirtualizingUniformWrapPanel` 儲存格與緊湊卡片網格中延展排列，支援 `Small`、`Medium`、`Large` 三種 `Size`。
- 容器回收切換 `DataContext` 時自動清除暫存編輯狀態。

## 相關元件

- `VirtualizingUniformWrapPanel`：用於多欄響應式虛擬化參數網格。
- `InlineEdit`：用於具非同步儲存週期回饋的單欄位即時重新命名。
- `Input`：用於一般單行表單輸入。
