---
title: Gradient mesh
summary: 即時互動式網格漸層編輯器與背景繪製器：拖曳色點、調節擴散與底片顆粒、無縫漂移動畫，並匯出為 CSS 或 2400px PNG。
source-hash: b61cd1ac4ed7
---

<Demo name="Preview" />

## 何時使用

`GradientMesh` 將直接操控的網格漸層編輯器與零裝飾的動態背景繪製器合二為一。各個色點按清單順序自底向上以平滑步進（smoothstep）徑向色斑在線性光空間中疊畫於 `BaseColor` 之上，並疊加可選的底片顆粒與 20 秒無縫 Lissajous 漂移循環。

- **創意工具與主題工作室**：讓使用者在畫布上直接拖曳色點雕塑多點漸層，調節擴散範圍與顆粒感，從內建色板或 HSV / 十六進位取色器選色、隨機產生協調方案，並一鍵匯出可直接使用的 CSS 或 2400 × 1600 高解析度 PNG。
- **首屏橫幅與氛圍背景**：切換為 `Mode="Background"` 即可去除控制柄、邊框與懸浮檢查器，在標題、卡片或引導頁後方繪製不攔截指標事件的即時動態漸層。
- **隨狀態呼吸的氛圍層**：在 `Background` 模式下替換 `Points` 或 `BaseColor`，所有色點都會在 OKLab 色彩空間中平滑滑移並自然變色。

## 何時不用

- **簡單的雙色漸層填滿或微弱分隔底紋**：直接使用 Avalonia 內建的 `LinearGradientBrush` 或 `RadialGradientBrush` 更輕量直覺。
- **真實攝影背景或實拍影片**：請使用 `ArcImage` 或 `VideoSurface`。
- **精確的資料視覺化**：網格漸層表達的是氛圍而非數值讀數，展示資料請使用圖表元件。

## 用法

`GradientMesh` 作為獨立套件 `TKCode.Arc.GradientMesh` 發布，不需要網格漸層繪製器的應用程式不會引入額外體積。安裝 `TKCode.Arc.GradientMesh` 後，在 `UseArc(...)` 中與 `UseArcControls()` 一同呼叫 `UseArcGradientMesh()` 註冊：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcGradientMesh());
```

直接放置不帶額外屬性的 `<arc:GradientMesh />` 即可啟動完整的 `Editor` 體驗：內建五個精選色點（`Ink`、`Iris`、`Vermillion`、`Apricot`、`Rose`）、暖奶油底色（`#F8EFE4`）、30% 底片顆粒、即時漂移、44 px 可拖曳控制柄、畫布操作提示與底部毛玻璃懸浮檢查器。

```xml
<arc:GradientMesh Label="Hero gradient mesh"
                  BaseColor="#F8EFE4"
                  Grain="0.3"
                  IsAnimated="True"
                  Speed="1"
                  MaxPoints="8" />
```

### 編輯互動

在預設的 `Mode="Editor"` 模式下：

- **拖曳**畫布上的任意色點控制柄即可移動對應色斑（按住期間該點的漂移會自動靜置，放手後平滑融入漂移軌道）。
- **雙擊**畫布空白區域可在點擊處新增色點（最多 `MaxPoints` 個，範圍 `2`–`8`）；**單擊**空白處可選取底色 `BaseColor`（`SelectedPointIndex = -1`）。
- 在色點控制柄上**捲動滑鼠滾輪**可放大或收緊該點的擴散範圍 `Spread`（`0.15`–`1.2`），畫布上會同步繪製虛線影響範圍橢圓。
- 使用**懸浮毛玻璃檢查器**可在目前色點與 `BaseColor` 之間切換編輯目標，從 `Palette`（預設為 `DefaultPalette` 的 9 個命名色票）或自訂 HSV / 十六進位取色面板選色，調節 `Spread` 與 `Grain`，開關 `Drift`（`IsAnimated`），移除色點（最少保留 2 個），點擊 `Randomize` 隨機變形，或點擊 **Copy CSS** / **Save PNG** 匯出。
- `Hint` 會在首次編輯前於畫布上方顯示提示膠囊；將其設為 `""` 可從一開始隱藏。

### 背景模式

設定 `Mode="Background"` 可讓即時漸層邊到邊鋪滿容器，去除控制柄、檢查器、提示膠囊、邊框、圓角與陰影。在 `Background` 模式下，控制項會將 `IsHitTestVisible` 設為 `False` 並從無障礙樹中隱藏，替換 `Points` 或 `BaseColor` 時會按槽位平滑過渡到新方案。

<Demo name="BackgroundMode" />

將背景網格放入帶裁切的容器（例如圓角 `Border` 內的 `Grid`），即可繼承面板圓角並自然置於一般控制項下方：

```xml
<Border Height="360"
        CornerRadius="{arc:ArcDesignTokenResource RadiusPanel}"
        ClipToBounds="True">
    <Grid>
        <arc:GradientMesh Mode="Background"
                          BaseColor="#0B1026"
                          Grain="0.28"
                          Speed="0.7" />
        <StackPanel HorizontalAlignment="Center"
                    VerticalAlignment="Center"
                    Spacing="12"
                    Margin="32">
            <TextBlock Text="Atmosphere that moves with your layout."
                       FontSize="28"
                       FontWeight="Medium"
                       HorizontalAlignment="Center" />
        </StackPanel>
    </Grid>
</Border>
```

### 程式碼控制與匯出

可以直接繫結或設定 `Points`（按自底向上順序排列）、`BaseColor`、`Grain`、`IsAnimated`、`Speed`、`IsPaused` 與 `SelectedPointIndex`，或呼叫 `AddPoint`、`RemovePoint`、`Randomize` 與 `GetSnapshot`。每次儲存設計變更後都會觸發 `Changed` 事件並附帶不可變的 `GradientMeshValue` 快照。

匯出方面，`ExportCss()` 產生完整可用的 CSS（包含多層平滑 `radial-gradient`、`@property` 與按 `20 / Speed` 秒循環的 `@keyframes gradient-mesh-drift`、`prefers-reduced-motion` 保護，以及 SVG `feTurbulence` 底片顆粒偽元素）。`ExportPngBytes(width, height)` 採用純託管的 RFC 2083 24 位元 RGB PNG 編碼器（預設 `2400 × 1600`），不依賴任何原生影像編解碼函式庫，在桌面端、行動端、瀏覽器 / WebAssembly 與無頭環境下表現完全一致。`CopyCssAsync()` 與 `SavePngAsync()` 還會引發 `Exported` 事件；在事件處理常式中設定 `e.Handled = true` 即可接管儲存邏輯而不彈出系統檔案對話框。

```csharp
Mesh.BaseColor = Color.Parse("#0B1026");
Mesh.Points =
[
    new GradientMeshPoint(Color.Parse("#1D4ED8"), 0.16, 0.22, 0.72, "Cobalt"),
    new GradientMeshPoint(Color.Parse("#14B8A6"), 0.84, 0.24, 0.68, "Teal"),
    new GradientMeshPoint(Color.Parse("#8B5CF6"), 0.78, 0.82, 0.62, "Violet"),
    new GradientMeshPoint(Color.Parse("#6EE7B7"), 0.20, 0.80, 0.56, "Mint")
];

Mesh.Changed += (_, e) => SaveDesign(e.Value);
Mesh.Exported += (_, e) =>
{
    if (e.Format == GradientMeshExportFormat.Css && e.Css is not null)
    {
        LogCss(e.Css);
    }
    else if (e.Format == GradientMeshExportFormat.Png && e.PngBytes is not null)
    {
        LogPng(e.PngBytes.Length);
    }
};

GradientMeshValue snapshot = Mesh.GetSnapshot();
GradientMeshPoint? added = Mesh.AddPoint(0.5, 0.5, Color.Parse("#FF5F3A"), spread: 0.58, name: "Vermillion");
Mesh.RemovePoint(0);
Mesh.Randomize();

string css = Mesh.ExportCss();
byte[] png = Mesh.ExportPngBytes(width: 2400, height: 1600);
await Mesh.CopyCssAsync();
await Mesh.SavePngAsync();
```

### 最佳實務

**建議**

- 將 `Points` 數量控制在 3 到 6 個並分散排布，讓色斑融合通透明快而不發灰。
- 在 `Mode="Background"` 上疊放文字時，確保整個漂移週期內文字都滿足 WCAG 對比度（隨淺色 / 深色主題切換配套色板，或將文案放在半透明表面上）。
- 在閱讀區域後方使用 `IsPaused="True"` 或將 `Speed` 調至 `0.4`–`0.7`，保持背景柔和克制。
- 為自訂的 `GradientMeshSwatch` 與 `GradientMeshPoint` 填寫可讀的 `Name`，方便讀屏軟體清晰播報。

**避免**

- 在僅作裝飾背景的場景中使用 `Editor` 模式；需要互動編輯時用 `Editor`，純背景則用 `Background`。
- 在低功耗裝置上同時執行多個全螢幕動畫網格，靜態或暫停狀態已足夠時可暫停漂移。

## API 參考

<!-- api: GradientMesh -->

## 無障礙

- 在 `Editor` 模式下，`GradientMesh` 暴露為由 `Label`（預設 `"Gradient mesh"`）命名的 `Group`；畫布暴露為 `Image`，彙總目前色點數量、各色點名稱、底色與顆粒百分比；禮貌模式即時區域會在拖曳、微調、擴散調節、增刪色點、隨機與匯出時播報結果。
- 每個色點控制柄都是 `44 × 44 px` 的可聚焦切換按鈕（`Button`），播報序號、色名、百分比座標與擴散值（例如 `"Point 1, Ink, 10% across, 92% down, spread 78%"`）。指標聚焦不顯示焦點環；鍵盤聚焦顯示與 `AccentBrush` 選取環清晰區分的焦點環。
- 檢查器中的色板列是支援漫遊焦點的單選色票群組，每個色票按其 `Name` 播報。
- 在 `Background` 模式下，控制項與畫布的 `IsControlElement` 和 `IsContentElement` 均為 `false`，向螢幕閱讀器完全隱藏裝飾性背景。
- 開啟 `ReduceTransparency` 時，懸浮毛玻璃檢查器會自動切換為不透明表面。

### 鍵盤互動

| 按鍵 | 操作 |
|---|---|
| Tab / Shift+Tab | 在色點控制柄與檢查器控制項之間移動焦點。 |
| 方向鍵（色點控制柄聚焦時） | 按畫布尺寸的 `1%` 微調色點位置（按住 `Shift` 為 `10%`，按住 `Alt` 為 `0.25%`）。 |
| `+` / `-` 或 `]` / `[`（色點控制柄聚焦時） | 將色點 `Spread` 增大或減小 `5%`。 |
| Delete / Backspace（色點控制柄聚焦時） | 在色點數量大於 2 時移除目前聚焦的色點。 |
| Escape（色點控制柄聚焦時） | 選取底色 `BaseColor`（`SelectedPointIndex = -1`）並將焦點移至檢查器目標按鈕。 |
| Enter 或 Space（色點控制柄聚焦時） | 選取目前色點。 |
| 方向鍵 / Home / End（色板列內） | 在色板色票間移動並立即套用選取的顏色。 |

## 動效

- 單個共享 `LiveLoop` 統一驅動臨界阻尼的位置 / 擴散 / 展開彈簧、OKLab 顏色平滑追隨以及 20 秒無縫 Lissajous 漂移（每週期 `20 / Speed` 秒），透過雙緩衝可複用點陣圖實現零逐影格配置，並僅用 `TranslateTransform` 更新控制柄位置，不觸發版面配置。
- 新增色點會從零半徑平滑展開；移除色點會優雅收縮消失；`Randomize()` 與 `Background` 模式下的動態換色會在位置、擴散與 OKLab 顏色上同步形變過渡。
- 拖曳某個色點控制柄時，該點的自主漂移會平滑歸零以精準跟手，放手後再柔和融入漂移軌道。
- 在減弱或關閉動效模式下，漂移停止、檢查器中的 Drift 開關變為停用，編輯、隨機與配色切換均立即到位。

| 變化 | 完整 | 減弱 | 關閉 |
|---|---|---|---|
| Lissajous 漂移 | 連續 20 s 無縫循環（`20 / Speed` s） | 靜止畫面（Drift 開關停用） | 靜止畫面（Drift 開關停用） |
| 拖曳、改色、增刪色點 | 臨界阻尼彈簧與 OKLab 色彩平滑過渡 | 立即更新 | 立即更新 |
| `Randomize` / `Background` 切換 | 位置、擴散、底色與各色點平滑形變 | 立即更新 | 立即更新 |
| 畫布提示隱藏 | 平滑淡出 | 立即隱藏 | 立即隱藏 |

## 響應式行為

- 在 `Editor` 模式下，容器寬度達到 `640 px` 及以上時畫布保持 `16:9` 比例（最小高度 `280 px`），毛玻璃檢查器懸浮於畫布底部。
- 寬度低於 `640 px` 的緊湊斷點（`:compact`）時，畫布切換為 `1:1` 正方形（緊湊密度下最小高度 `220 px`），檢查器以不透明表面停靠在畫布下方，色板列自動折行獨立佔行，確保觸控目標舒適。
- 在 `Background` 模式下，漸層邊到邊拉伸填滿父容器分配的任意尺寸，並在視窗調整大小時對繪製緩衝重建進行防抖處理。

## 相關元件

- `GlassCard` 在 `GradientMesh` 等豐富動態畫面後方繪製帶邊緣高光的毛玻璃卡片。
- `VideoSurface` 在需要真實動態影片素材時於控制項下方循環播放靜音影片。
- `InfiniteMoodboard` 提供可自由拋動探索的無限二維照片與視覺靈感畫布。

| 元件 | 何時選擇 |
|---|---|
| `GradientMesh` | 即時可編輯多點網格漸層或平滑動態色彩背景 |
| `GlassCard` | 浮於豐富背景之上的半透明毛玻璃前景卡片 |
| `VideoSurface` | 置於介面下方的循環實拍影片背景 |
| `InfiniteMoodboard` | 自由漫遊的空間照片與參考畫布 |
