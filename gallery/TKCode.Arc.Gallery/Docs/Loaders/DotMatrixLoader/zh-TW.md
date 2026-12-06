---
title: 點陣載入器
summary: 六種點陣圖案載入器：等待時播放動態圖案，收到進度後依圖案順序平滑填充，完成時由圓點繪出勾號或叉號。
source-hash: 33eead6de8dd
---

<Demo name="Preview" />

## 何時使用

`DotMatrixLoader` 在固定尺寸的方形點陣（預設 7 × 7）內完整呈現一次操作的整個生命週期。任務進度未知時，它播放六種標誌性圖案之一（`Wave`、`Spiral`、`Rain`、`Ripple`、`Snake` 或 `Scan`）；一旦傳入確定進度 `Progress`（`0..1`），圓點會無縫銜接到同一圖案的填充順序中——`Wave` 自左向右推進、`Spiral` 像指針一樣從 12 點順時針掃過、`Rain` 像水槽一樣自底向上蓄滿、`Ripple` 由中心向外擴散成圓盤、`Snake` 由外向內逐圈收攏、`Scan` 像印表機一樣逐列掃描。任務結束時，非圖示圓點從中心淡出，同時沿筆畫順序點亮勾號（`Success`）或帶阻尼水平抖動的叉號（`Error`）。

- **同步、索引、上傳或模型執行卡片**：初始為不確定等待，隨後流入真實進度百分比，最終落定為明確結果。
- **空狀態、啟動面板與精簡狀態徽章**：相較普通旋轉圈，幾何點陣更具辨識度與資訊層次。
- **可重複使用的請求指示器**：在同一佔位內循環切換 `Idle`、`Loading`、`Success` 和 `Error`，絕不引發版面跳動。

## 何時不用

- **14–20 px 的極小行內按鈕圖示**：低於約 28 px 時點陣細節難以分辨，請改用 `MorphLoader` 或 `Spinner`。
- **結構化卡片或清單的內容佔位**：請使用 `Skeleton` 或 `SkeletonMorph` 預留版面。
- **包含多個獨立步驟與操作的長流程**：請改用步驟條或任務清單。

## 用法

選定一種 `Variant`，再由業務狀態驅動 `Status` 與選用的 `Progress`。總量未知前維持 `Progress` 為 `null`；提供 `0..1` 數值後，點陣會直接從目前運動位置平滑過渡到對應填充順序，不會跳變。

```xml
<arc:DotMatrixLoader x:Name="SyncLoader"
                     Variant="Spiral"
                     Size="64"
                     ShowLabel="True"
                     Label="Syncing workspace"
                     SuccessLabel="Synced"
                     ErrorLabel="Sync failed" />
```

```csharp
SyncLoader.Status = DotMatrixLoaderStatus.Loading;
SyncLoader.Progress = null; // 連線期間維持不確定動畫

await foreach (var fraction in syncClient.RunAsync(cancellationToken))
{
    SyncLoader.Progress = fraction; // 平滑銜接為 Spiral 順時針填充
}

SyncLoader.Status = DotMatrixLoaderStatus.Success;
SyncLoader.Settled += (_, e) =>
{
    // 勾號或叉號繪製、抖動及色彩漸變全部穩定後觸發。
    statusText.Text = e.Status == DotMatrixLoaderStatus.Success ? "Up to date" : "Retry sync";
};
```

`DotMatrixLoader` 繼承自 Avalonia 的 `Control` 並在 `Render` 中自繪，沒有控制項範本。它位於 `TKCode.Arc.Special` 套件中：請在 `UseArcControls()` 旁邊呼叫 `UseArcSpecial()` 註冊。

### 圖案與填充順序

| 圖案 | 不確定態動態效果 | 確定態填充順序（`Progress` 0 → 1） |
|---|---|---|
| `Wave`（預設） | 斜向波浪橫穿點陣 | 自左向右逐欄填充 |
| `Spiral` | 雙旋臂繞中心旋轉 | 像時鐘指針般從 12 點順時針掃過 |
| `Rain` | 各欄以獨立速度落下光雨拖尾 | 自底向上逐列蓄滿 |
| `Ripple` | 同心波紋自中心向外擴散 | 自中心向外生長為圓盤 |
| `Snake` | 多條貪食蛇沿同心方環交替繞行 | 由最外圈向中心逐圈收攏 |
| `Scan` | 水平掃描光束帶餘暉上下往返 | 像印表機一樣自上而下逐列填滿 |

### 尺寸、網格密度與標籤

使用 `SizePreset`（`Small` = 32 px、`Medium` = 48 px、`Large` = 64 px、`ExtraLarge` = 96 px），或直接設定 `Size` 覆寫預設。`GridSize` 可將每邊點數調整在 5 到 15 之間（預設 7，即 49 個圓點）。開啟 `ShowLabel="True"` 可在點陣下方（`Bottom`）或右側（`Right`，由 `LabelPlacement` 控制）顯示目前狀態文字（`Label`、`SuccessLabel`、`ErrorLabel` 或 `IdleLabel`）。

<Demo name="Sizes" />

```xml
<arc:DotMatrixLoader Variant="Ripple"
                     SizePreset="Large"
                     Progress="0.65"
                     ShowLabel="True"
                     LabelPlacement="Right"
                     Label="Uploading assets" />
```

### 顏色

活躍圓點使用 `AccentBrush`（預設跟隨主題 `Accent` 權杖，未設定時退回至 `Foreground`）。結果態會在 240 ms 內透過 OKLab 色彩空間平滑過渡到 `SuccessBrush`（`Success` 權杖）或 `ErrorBrush`（`Danger` 權杖）。設定 `InactiveBrush` 可單獨指定背景軌道點的顏色。

### 最佳實務

- 在同一產品中維持一致的 `Variant`，讓使用者熟悉其進度填充方向。
- 當載入器位於已自行播報狀態的按鈕、提示條或面板內部時，設定 `IsDecorative="True"`。
- 重試時直接重複使用同一控制項執行個體：將 `Status` 切回 `Loading` 會將勾號或叉號圓點平滑釋放回活躍圖案。

## API 參考

<!-- api: DotMatrixLoader -->

列舉與事件參數：

| 型別 | 值 / 屬性 |
|---|---|
| `DotMatrixLoaderVariant` | `Wave`（預設）、`Spiral`、`Rain`、`Ripple`、`Snake`、`Scan` |
| `DotMatrixLoaderStatus` | `Loading`（預設）、`Success`、`Error`、`Idle` |
| `DotMatrixLoaderSize` | `Small`（32 px）、`Medium`（48 px，預設）、`Large`（64 px）、`ExtraLarge`（96 px） |
| `DotMatrixLabelPlacement` | `Bottom`（預設）、`Right` |
| `DotMatrixLoaderSettledEventArgs` | `Status`（`DotMatrixLoaderStatus`） |
| `DotMatrixLoaderStatusChangedEventArgs` | `OldStatus`（`DotMatrixLoaderStatus`）、`NewStatus`（`DotMatrixLoaderStatus`） |

## 無障礙

- 不可聚焦且不攔截指標命中（`Focusable="False"`、`IsHitTestVisible="False"`）。
- 實作 `IRangeValueProvider`（0–100）。在 `Loading` 或 `Idle` 狀態下暴露 `ProgressBar` 角色且關閉即時播報（避免多載入器頁面嘈雜），透過 `Value` 與狀態文字回饋進度百分比。
- 進入 `Success` 或 `Error` 後切換為 `Image` 角色並啟用 `Polite` 即時區域，播報一次 `SuccessLabel` 或 `ErrorLabel`。
- 結果從不只依賴顏色：成功與失敗會形成清晰的勾號與叉號圖形。
- `IsDecorative="True"` 將控制項從輔助技術樹隱藏（`AccessibilityView.Raw`）並靜默所有播報。

### 鍵盤

`DotMatrixLoader` 是被動狀態指示器，不接收鍵盤互動。

## 動態效果

- 每個圓點的過渡都從目前狀態連續銜接且每格零堆積配置：切換 `Variant`、從不確定態交接到確定態 `Progress`、推進填充順序以及進出 `Idle` 全部由臨界阻尼彈簧驅動。
- 進入 `Success` 或 `Error` 時，非圖示圓點在 130 ms 內自中心向外淡出，圖示圓點沿筆畫依序落位（勾號每點間隔 45 ms，叉號 30 ms）並帶有約 8% 的輕柔落地回彈。`Error` 在 60 ms 停頓後附加 420 ms 阻尼水平抖動，顏色則在 240 ms 內於 OKLab 空間漸變。
- 當處於 `Idle`、結果已落定、控制項隱藏或捲出視口時，`LiveLoop` 自動停止影格迴圈。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 載入圖案 | 連續 60 fps 動畫 | 停留在代表性姿態並平滑呼吸透明度 | 靜止的代表性姿態 |
| 圖案或進度變化 | 彈簧過渡與掃動 | 立即更新 | 立即更新 |
| 成功 / 失敗結果 | 中心淡出、筆畫依序繪製、輕彈、錯誤抖動與 240 ms OKLab 變色 | 立即切換圖形與顏色，無抖動 | 立即切換圖形與顏色 |

## 響應式行為

- `ShowLabel="False"`（預設）時控制項嚴格佔據 `Size × Size` 正方形，切換圖案、填充進度或顯示結果時均不引起周圍版面重排。
- 點陣基於 70 × 70 向量視口依任意像素尺寸等比縮放；預設 7 × 7 網格在 32 至 96 px 之間觀感最佳。
- 開啟 `ShowLabel="True"` 時，量測尺寸會自動包含下方（`Bottom`）或右側（`Right`）的單行標籤。

## 相關元件

- `MorphLoader`：適合按鈕與表格列內的 16–32 px 精簡線條載入器。
- `Progress`：適合帶數字讀數的線性確定進度條。
- `Skeleton` 與 `SkeletonMorph`：適合頁面內容載入前的骨架佔位。

| 元件 | 適用情境 |
|---|---|
| `DotMatrixLoader` | 單一點陣內依序呈現不確定等待、確定填充與勾號/叉號結果 |
| `MorphLoader` | 16–32 px 尺寸的行內精簡載入指示 |
| `Progress` | 需要寬條形進度展示或明確階段說明時 |
