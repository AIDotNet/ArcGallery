---
title: 二維碼
summary: "零外部依賴的 ISO/IEC 18004 二維碼產生與顯示控制項：支援方塊、圓角與圓點模組、定位角自訂、中心圖示安全挖空、狀態遮罩、常用 Payload 建構與 SVG 匯出。"
source-hash: 4fad71a1fc0b
---

<Demo name="Preview" />

## 何時使用

- 掃碼登入、裝置配對、Wi-Fi 配網、雙因素驗證（`otpauth://`）、收款連結或核銷憑證等需要手機直接掃描螢幕的場景。
- 桌面端或行動端應用需要離線、零第三方依賴、NativeAOT 安全的二維碼產生，以及向量 SVG 或高解析度點陣圖匯出。
- 二維碼具有過期、重新整理、載入中或已掃描等生命週期狀態，希望開箱即用帶本地化文案的遮罩互動。

## 何時不用

- 使用者就在目前裝置上複製貼上的文字或權杖：使用 `CopyButton` 或 `CodeBlock`。
- 一般品牌圖片或裝飾插圖：使用 `ArcImage` 或 `Avatar`。
- 使用者直接在目前應用內點擊跳轉的連結：使用 `Button` 或行內連結。

## 用法

安裝獨立套件 `TKCode.Arc.QrCode` 並在 `UseArc` 中註冊。該套件僅依賴 `TKCode.Arc.Core`，桌面端（`UseArcControls()`）與行動端（`UseArcMobile()`）均可直接使用：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcQrCode());
```

將 `Value` 繫結到任意文字或 URI。內建的 ISO/IEC 18004 Model 2 編碼器支援 Version 1–40，自動在數字、英數字與 UTF-8 位元組模式間做最佳分段，並在最小適用版本有剩餘容量時自動提升容錯等級：

```xml
<arc:QrCode Value="https://docs.tkcode.si"
            AccessibleLabel="TKCode.Arc documentation link" />
```

### 尺寸與變體

`Size` 提供 `Small`（128 px）、`Medium`（180 px，預設）和 `Large`（240 px）三檔預設；開啟緊湊密度後會自動收緊至 104、144 和 196 px。明確設定 `Width` 和 `Height` 會覆寫預設尺寸。`Variant="Bordered"`（預設）為二維碼包裹帶陰影與主題圓角的 Arc 卡片；`Variant="Borderless"` 僅繪製碼區與靜區。

<Demo name="SizesAndVariants" />

### 模組形狀與配色方案

`ModuleShape` 支援 `Square`（預設，依裝置像素對齊並合併行路徑，高 DPI 下無白縫）、`Rounded` 和 `Dots`。`FinderShape` 可獨立設定三個定位角的樣式（`Auto`、`Square`、`Rounded` 或 `Circle`），`FinderBrush` 可為其單獨著色（例如 `{arc:ArcDesignTokenResource Accent}`）。

預設 `ColorScheme="Scannable"` 在淺色與深色主題下都保持高對比度「深碼淺底」，確保各類手機與掃碼器穩定辨識；如需跟隨目前主題的 `Foreground` 與 `Surface` 權杖（深色下反色），可切換為 `ColorScheme="Adaptive"`。

<Demo name="ShapesAndStyling" />

### 中心圖示

設定 `IconSource` 可透過 `ArcImage` 非同步載入 Logo 圖片，或透過 `CenterContent` 與 `CenterContentTemplate` 放入任意 XAML 內容（例如 `ArcGlyph`）。當存在中心圖示且 `BoostErrorCorrection` 為 `True`（預設）時，`QrCode` 會自動將容錯下限提升至 `High`（30%），並依完整模組網格挖空圖示下方的資料區，絕不破壞定位角、時序或格式區。

<Demo name="CenterIcon" />

### 狀態遮罩

`Status` 涵蓋工作階段二維碼的完整生命週期：`Active`（預設）、`Loading`（旋轉 `ArcSpinner`）、`Expired`（過期提示與重新整理按鈕）、`Scanned`（描邊勾選動畫）以及 `Error`（當 `Value` 超出 `MaxVersion` 容量時也會自動進入此狀態）。點擊內建重新整理按鈕會觸發 `Refreshed` 事件並執行 `RefreshCommand`（攜帶 `RefreshCommandParameter`）；設定 `StatusContent` 與 `StatusContentTemplate` 可完全替換預設遮罩。

<Demo name="StatusOverlays" />

### 常用 Payload 與 SVG 匯出

純 .NET 命名空間 `TKCode.Arc.Qr` 提供零 UI 依賴的 `QrEncoder`、`QrMatrix`、`QrSvgExporter` 以及 `QrPayload` 建構輔助（`WiFi`、`Totp`、`MailTo`、`Phone`、`Sms`、`Geo`、`VCard`）。在控制項執行個體上可直接呼叫 `ToSvg()`、`RenderToBitmap(pixelSize)` 或 `CopyValueAsync()`。

<Demo name="Payloads" />

```csharp
using TKCode.Arc.Qr;

string wifi = QrPayload.WiFi("Studio-5G", "arc-2026-guest");
QrMatrix matrix = QrEncoder.Encode(wifi, QrErrorCorrectionLevel.High);
string svg = matrix.ToSvg(new QrSvgOptions { ModuleShape = QrModuleShape.Rounded });
```

## API 參考

<!-- api: QrCode -->

## 無障礙

- **保護隱私的無障礙名稱**：`QrCode` 公開為 `Image` 自動化類型，預設播報本地化的「二維碼」與目前狀態（產生中、已過期、已掃描、錯誤），**絕不**將 `Value` 原文讀給螢幕報讀軟體，避免外洩 2FA 金鑰或登入權杖；可透過 `AccessibleLabel` 提供業務語意描述。
- **鍵盤重新整理**：`Active` 狀態下不佔用 Tab 焦點；在 `Expired` 或 `Error` 態顯示重新整理按鈕時，按鈕進入 Tab 順序並帶有鍵盤焦點環，支援 Enter / Space 觸發。
- **降低透明度**：開啟 `ReduceTransparency` 時，半透明狀態遮罩會自動切換為不透明表面。

## 動態效果

- 狀態遮罩在 180 ms 內淡入，同時柔和壓暗底層二維碼；`Loading` 態執行 `ArcSpinner`，`Scanned` 態以描邊動畫繪製確認勾選。
- 減少動態效果模式下，遮罩在 100 ms 內快速淡入，不啟用畫布模糊與描邊動畫；關閉動態效果時直接切換狀態。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 狀態遮罩切換 | 180 ms 不透明度淡入並柔和壓暗碼區 | 100 ms 不透明度淡入 | 立即切換 |
| `Scanned` 確認勾選 | 描邊繪製動畫 | 靜態勾選 | 靜態勾選 |

## 響應式

- `QrCode` 預設依 `Size` 預設值保持正方形（`Small` 128 px、`Medium` 180 px、`Large` 240 px；緊湊密度下收緊為 104、144 與 196 px），也可明確設定 `Width` 與 `Height`，內部碼區始終維持 1:1 網格比例。
- 在高 DPI 螢幕上，`Square` 模組依實體裝置像素對齊，小尺寸下邊緣依然銳利清晰、無白縫，確保穩定掃碼。

## 相關元件

| 元件 | 適用情境 |
|---|---|
| `CopyButton` | 使用者在同一台裝置上複製權杖、驗證碼或連結，而非以另一台裝置掃碼 |
| `CodeBlock` | 需要顯示可讀金鑰、命令或含語法高亮與複製按鈕的多行程式碼片段 |
| `ArcImage` | 顯示一般圖片、照片或插圖，而非即時產生的二維碼 |
| `Button` | 使用者直接在目前應用程式內點擊跳轉連結 |
