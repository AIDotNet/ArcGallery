---
title: 更新日誌
source-hash: 4bc01938c05b
---

# 更新日誌

TKCode.Arc 的所有重要變更，最新的在前。版本遵循[語意化版本](https://semver.org/)。從 1.0.0 起，破壞性 API 變更只在新的主版本中出現；更早的 `-preview` 版本在各發行版本之間可能變更 API。同一份清單也保存在儲存庫的 `CHANGELOG.md` 中。

每次發行附帶的 NuGet 套件：`TKCode.Arc`、`TKCode.Arc.Core`、`TKCode.Arc.Foundation`（0.3.2 起）、`TKCode.Arc.Fonts`、`TKCode.Arc.Icons.Lucide`、`TKCode.Arc.Blocks`、`TKCode.Arc.AdvancedCharts`、`TKCode.Arc.Special`、`TKCode.Arc.Workflow`、`TKCode.Arc.Dock`（0.4.0-preview.2 起）、`TKCode.Arc.Themes.Pixel`、`TKCode.Arc.Themes.Corners`、`TKCode.Arc.Mobile`、`TKCode.Arc.Terminal`、`TKCode.Arc.Audio`、`TKCode.Arc.Audio.Native`、`TKCode.Arc.Audio.Browser`、`TKCode.Arc.Templates`（0.4.0-preview.6 起）、`TKCode.Arc.Pdf`、`TKCode.Arc.Pdf.Native` 和 `TKCode.Arc.Pdf.Browser`（1.0.0 起）、`TKCode.Arc.Video`、`TKCode.Arc.Video.Native` 和 `TKCode.Arc.Video.Browser`（1.1.0-preview.1 起）、`TKCode.Arc.Markdown` 和 `TKCode.Arc.Highlighting`（1.1.1 起）、`TKCode.Arc.Ribbon`（1.2.0 起）、`TKCode.Arc.StreamMark`、`TKCode.Arc.StreamMark.TextMate`、`TKCode.Arc.StreamMark.RaTeX` 和 `TKCode.Arc.StreamMark.Mermaid`（1.3.0-preview.3 起）、`TKCode.Arc.Editor`、`TKCode.Arc.Editor.Controls` 和 `TKCode.Arc.Editor.Lsp`（1.3.2-preview.1 起）、`TKCode.Arc.QrCode`（1.3.2-preview.8 起）、`TKCode.Arc.Monarch`、`TKCode.Arc.DataGrid`、`TKCode.Arc.RichTextEditor`、`TKCode.Arc.Special.Ai`、`TKCode.Arc.Blocks.Core`、`TKCode.Arc.Blocks.App`、`TKCode.Arc.Blocks.Ai`、`TKCode.Arc.Blocks.Analytics`、`TKCode.Arc.Blocks.Screens` 和 `TKCode.Arc.Blocks.Marketing`（1.3.3-preview.11 起）、`TKCode.Arc.GradientMesh`（1.3.3-preview.12 起）。此外還有跟隨主版本發行的預覽套件：`TKCode.Arc.Graphics3D`、`TKCode.Arc.Graphics3D.WebGpu`、`TKCode.Arc.Graphics3D.Controls` 和 `TKCode.Arc.Graphics3D.Browser`（1.2.0-preview.3 起）。

## 1.3.4-preview.6（2026-12-13）

修補預覽版：新增面向高密度即時參數畫面的 `VirtualizingUniformWrapPanel` 與 `LazyValueField`，修正 `Dialog` 背景模糊重影偽影與主題切換後背景未更新的問題，強化 `StreamMark` 窄表格串流邊界，並完成 `Input` 與 `Field` 家族的深層按需實例化效能最佳化。無破壞性 API 變更。安裝時使用 `--version 1.3.4-preview.6`（或 `--prerelease`）。

### 新增

- `VirtualizingUniformWrapPanel`（`TKCode.Arc`）：基於 `EffectiveViewportChanged` 的多欄響應式虛擬化面板（`UseVirtualizingUniformWrapPanel()`、`VirtualizingUniformWrapPanelTokens`），支援容器回收、自適應（`MinItemWidth`、`MinColumns`、`MaxColumns`）或固定（`Columns`）欄數、統一 `ItemHeight`、`OverscanRows`、二維方向鍵導覽，以及多分組共用外層 `ScrollViewer`（[#264](https://github.com/AIDotNet/TKCode.Arc/issues/264)，PR [#270](https://github.com/AIDotNet/TKCode.Arc/pull/270)）。
- `LazyValueField`（`TKCode.Arc`）：靜息態零編輯器值欄位（`UseLazyValueField()`、`LazyValueFieldTokens`、`LazyValueCommitMode`、`LazyValueChangedEventArgs`、`LazyValueCommittedEventArgs`、`LazyValueFieldEditContext`），閒置時僅繪製輕量文字、編輯態才按需掛載預設編輯器或自訂 `EditorTemplate`，支援 `Immediate`/`Deferred` 批次送出（`IsDirty` / `:dirty`、`Commit()`、`Revert()`），預設關閉 `AnimateExternalUpdates` 適配 1 Hz 輪詢並保護編輯態與未送出草稿，提供 `IsReadOnly` 快速路徑（[#264](https://github.com/AIDotNet/TKCode.Arc/issues/264)，PR [#270](https://github.com/AIDotNet/TKCode.Arc/pull/270)）。

### 修正

- `ModalBackdrop` / `Dialog`（`TKCode.Arc.Core`）：將背景擷取從 48 DPI `RenderTargetBitmap.Render` 改為 96 DPI `VisualBrush` 縮放擷取，並在繪製前補齊祖先視窗不透明背景底色，消除 Avalonia.Skia 非 96 DPI `_postTransform` 重影／雙邊與模糊邊緣透出底層銳利文字的問題（[#265](https://github.com/AIDotNet/TKCode.Arc/issues/265)，PR [#267](https://github.com/AIDotNet/TKCode.Arc/pull/267)）。
- `ModalStack` / `ModalPresence` / `ThemeSwitcher`（`TKCode.Arc.Core`、`TKCode.Arc`）：`ModalStack` 訂閱 `ArcThemeManager.StateChanged`、`ActualThemeVariantChanged` 與 `ResourcesChanged` 於切換主題時重建 `ModalBackdrop`（含 `ArcBrushTransition` 結束後的穩定重抓），失效快取的 `ReduceTransparency`，提升 `ThemeSwitcherSnapshot` 的 `ZIndex` 至模態宿主上方並在揭幕動畫前同步更新背景（[#266](https://github.com/AIDotNet/TKCode.Arc/issues/266)，PR [#267](https://github.com/AIDotNet/TKCode.Arc/pull/267)）。
- `StreamMark`（`TKCode.Arc.StreamMark`）：以邊界安全的 `Rune.DecodeFromUtf16` 取代 `Rune.GetRuneAt`（並修正 `FirstDifference` 避開尾端高代理字元）防止串流分塊截斷代理對時拋出 `ArgumentException`，同時修正 `\r\n` 邊界截斷／回退時的 `TextRunCache.InvalidateFrom` 失效位置（[#263](https://github.com/AIDotNet/TKCode.Arc/issues/263)，PR [#268](https://github.com/AIDotNet/TKCode.Arc/pull/268)）。

### 效能

- `Input` / `Field` / `FieldFrame` / `FieldTextBox`（`TKCode.Arc`）：於 `FieldLayout` 引入按需管理模式，使 `Field`、`Input`、`PasswordField`、`Textarea`、`SearchField`、`SearchBox` 與 `PasswordStrength` 僅在首次非空時建立 `PART_Label`、`PART_Description` 與 `PART_Error`；`FieldFrame` 延遲建立 `PART_Prefix` / `PART_Suffix` 與 `AffixSpacing` 繫結；`FieldTextBox` 按需建立 `PART_Placeholder`（移除每實例 `MultiBinding` 與轉換器）並精簡冗餘 `DynamicResource` 訂閱——單一空白 `Input` 視覺樹後代由 15 降至 9（−40%），靜態 `DynamicResource` 訂閱由 28–29 降至 11（−61%）（[#256](https://github.com/AIDotNet/TKCode.Arc/issues/256)，PR [#269](https://github.com/AIDotNet/TKCode.Arc/pull/269)）。

## 1.3.4-preview.5（2026-12-11）

修補預覽版：新增 `DateTimePicker` 與 `Calendar` 年／月快速選擇，限制並捲動過長的 `ToastStack` 通知內文，將 `Tabs` 切換為 `Grid` 版面以開箱支援可捲動分頁，並減少 `FieldMessage` 與 `Input`/`Field` 單實例範本開銷。無破壞性 API 變更。安裝時使用 `--version 1.3.4-preview.5`（或 `--prerelease`）。

### 新增

- `DateTimePicker`（`TKCode.Arc`）：獨立日期時間選擇器（`UseDateTimePicker()`、`DateTimePickerTokens`、`DateTimePickerSelectedDateTimeChangedEventArgs`），整合 `Calendar` 與 12/24 小時捲動時間欄，支援分／秒精度、上下界裁切、停用日期、日期裝飾、立即／清空／確認工作流程、響應式並排與堆疊版面及三語在地化（[#254](https://github.com/AIDotNet/TKCode.Arc/issues/254)，PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)）。
- `Calendar`（`TKCode.Arc`）：年／月快速選擇檢視（`CalendarViewMode` `Day`/`Month`/`Year`、`Calendar.ViewMode`、3×4 快選網格、完整鍵盤導覽與 `Escape` 返回、`MotionValue<double>` 檢視過渡）（[#254](https://github.com/AIDotNet/TKCode.Arc/issues/254)，PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)）。

### 變更

- `DatePicker`（`TKCode.Arc`）：開啟彈層時重設 `Calendar.ViewMode` 為 `Day`，按 `Escape` 優先從月／年快選檢視返回（[#254](https://github.com/AIDotNet/TKCode.Arc/issues/254)，PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)）。
- `ToastStack`（`TKCode.Arc`）：新增 `ToastStackTokenKind.MaxContentHeight`（預設 `240` px）並將內文包在縱向可捲動的 `ScrollViewer` 中（PR [#260](https://github.com/AIDotNet/TKCode.Arc/pull/260)）。
- `Tabs`（`TKCode.Arc`）：`TabsTheme` 根容器從縱向 `StackPanel` 改為 `Grid`（`RowDefinitions="Auto,*"`），使有界父容器內的可捲動分頁開箱可用（[#256](https://github.com/AIDotNet/TKCode.Arc/issues/256)）。

### 效能

- `Input` / `Field` / `FieldMessage`（`TKCode.Arc`）：`FieldMessage` 延遲配置內部集合並短路空測量，以 `HasVisibleLabel` 取代 `PART_Label` 的 `MultiBinding`，移除冗餘的繼承型 `DynamicResource` 設定（[#256](https://github.com/AIDotNet/TKCode.Arc/issues/256)）。

## 1.3.4-preview.4（2026-12-10）

修補預覽版：為 `FluidTabControl` 新增 `SelectedItemBackground` 與 `SelectedItemForeground`，修正按需註冊與 `UseArcAuto()` 下的共用在地化目錄發現，並升級 StreamMark 與專案範本相依。無破壞性 API 變更。安裝時使用 `--version 1.3.4-preview.4`（或 `--prerelease`）。

### 新增

- `FluidTabControl`（`TKCode.Arc`）：新增與 `Tabs` 對齊的 `SelectedItemBackground` 與可繼承 `SelectedItemForeground`（[#257](https://github.com/AIDotNet/TKCode.Arc/issues/257)，PR [#258](https://github.com/AIDotNet/TKCode.Arc/pull/258)）。

### 修正

- 按需註冊與 `UseArcAuto()`（`TKCode.Arc.Foundation.Generators`）：修正巢狀與帶前綴 XAML 標記擴充的共用在地化目錄掃描，使選取器按需註冊與 `UseArcAuto()` 正確註冊 `PickerLangResources.Catalog`（[#255](https://github.com/AIDotNet/TKCode.Arc/issues/255)，PR [#259](https://github.com/AIDotNet/TKCode.Arc/pull/259)）。

### 變更

- 相依升級（`TKCode.Arc.StreamMark.TextMate`、`TKCode.Arc.StreamMark.Mermaid`、`TKCode.Arc.Templates`）：升級 `TextMateSharp` / `TextMateSharp.Grammars` 至 `3.0.1`、`Svg.*` 受控套件至 `5.2.5` 並更新範本 DI 預設版本。

## 1.3.4-preview.3（2026-12-09）

修補預覽版：覆蓋 `Foundation`、`Core`、`TKCode.Arc`、`AdvancedCharts`、`Editor.Controls`、`Markdown`、`Highlighting`、`DataGrid`、`GradientMesh`、`Special`、`Special.Ai`、`Blocks.*` 與 `Mobile` 共 137 個原始碼檔案的全庫繪製、虛擬化、主題切換與記憶體洩漏最佳化。現有公開 API 無變更。安裝時使用 `--version 1.3.4-preview.3`（或 `--prerelease`）。

### 修正

- `MrrWaterfall`（`TKCode.Arc.Blocks.Analytics`）與計時器生命週期（`CopyButton`、`PixelMascotLoop`、`CoverFlowStage`）：修正靜態標籤訂閱洩漏並確保離開視覺樹時停止計時器。

### 效能

- **主題與動效引擎（`TKCode.Arc.Foundation`、`TKCode.Arc.Core`）**：略過無效全樹動效走訪與主題作用域通知；將 113 處 fire-and-forget `AnimateTo` 取代為零配置 `MotionValue<T>.Start`。
- **表格、選擇器、搜尋、圖表、編輯器、Markdown、GradientMesh、Special、Blocks 與 Mobile**：`TreeTable` 視埠虛擬化與列集區、`CommentThread` 惰性子樹、`CodeEditor`/`DiffEditor` 分幀背景詞法化、`ChatThread` `Markdown` 集區重用、分塊 `MonarchCodeHighlighter` 以及跨 `GradientMesh`/`ServerRack`/`Special`/`Blocks` 的靜態點陣圖快取層。

## 1.3.4-preview.2（2026-12-09）

修補預覽版：修正 Markdown 文字重排當機與 `SplashScreen` 重新開啟不透明度問題，進一步最佳化 `ServerRack` 穩態繪製並更新專案範本。現有公開 API 無變更。安裝時使用 `--version 1.3.4-preview.2`（或 `--prerelease`）。

### 修正

- `StreamMark`（`TKCode.Arc.StreamMark`）：寬度重排不再誤釋放 Avalonia `TextRunCache` 持有的已整形文字 run。
- `SplashScreen`（`TKCode.Arc`）：修正初始關閉態套用範本後再開啟時控制項不透明度未恢復的問題。

### 效能

- `ServerRack`（`TKCode.Arc.Special`）：預烘焙程序化材質與繪製快取，穩態模擬熱路徑配置接近於零。

## 1.3.4-preview.1（2026-12-09）

修補預覽版：在 `TKCode.Arc.Special` 中新增互動式 `ServerRack` 伺服器機架元件，並帶來 `FolderStack` 彈簧預先計算、點陣圖快取與增量屬性更新效能最佳化。現有公開 API 無破壞性變更。安裝時使用 `--version 1.3.4-preview.1`（或 `--prerelease`）。

### 新增

- **特色動效元件（`TKCode.Arc.Special`）**：
  - `ServerRack`（`Data`）：擬物髮絲紋金屬 1U/2U 伺服器機架狀態檢視（`ServerRackUnit`、`ServerRackUnitKind.Server`/`Switch`/`Storage`、`ServerRackUnitStatus`），包含程序化髮絲紋鋁與粉末噴塗材質、指標跟隨／閒置漂移高光、隨負載泊松閃爍的活動指示燈、2U 六邊形沖孔網罩後旋轉風扇、24 埠交換器連接埠燈、12 槽位儲存燈、嵌入式發光 LCD 讀數、240 Hz 硬止擋彈簧抽屜與橡皮筋拖曳物理、三層伸縮滾珠導軌及卡榫閃光、隨展開退出的滾花手轉螺絲、整座機架撞擊微晃與緩衝、深色玻璃頂蓋螢幕與 3 路 Catmull-Rom 即時捲動折線圖（CPU、記憶體、網路）、完整電源重啟週期與恢復光環／掃光／綠色波浪慶祝動效，以及完整鍵盤導覽與無障礙即時播報（`UseServerRack()`）。

### 效能

- `FolderStack`（`TKCode.Arc.Special`）：靜態預先計算物理彈簧常數、零配置幾何投影與影格迴圈熱路徑、使用點陣圖快取最佳化卡片陰影與翻蓋表面並移除多餘邊框包裝、支援清單項目屬性增量更新而不喚醒動效，以及預覽過渡期間精細控制遮罩的動態合成生命週期。

## 1.3.3（2026-12-07）

1.3.3 穩定版，彙總 `1.3.3-preview.1` 至 `1.3.3-preview.13`，並包含全新的 `FolderStack` 元件以及覆蓋所有套件的分派、記憶體與視覺樹生命週期最佳化。自 `1.3.3-preview.13` 起無現有公共 API 變更。

### 亮點

- **模組化拆包**：10 個新的獨立套件——`TKCode.Arc.Monarch`、`TKCode.Arc.DataGrid`、`TKCode.Arc.RichTextEditor`、`TKCode.Arc.Special.Ai`、`TKCode.Arc.Blocks.Core`、`TKCode.Arc.Blocks.App`、`TKCode.Arc.Blocks.Ai`、`TKCode.Arc.Blocks.Analytics`、`TKCode.Arc.Blocks.Screens` 與 `TKCode.Arc.Blocks.Marketing`——外加獨立的 `TKCode.Arc.GradientMesh` 套件，應用程式只需參考（並散佈）用到的部分。
- **裁剪安全的按需與自動註冊**：來源產生器產出逐元件（`Use<Component>()`）與逐分類（`Use<Category>()`）註冊方法並自動解析跨套件相依，配合應用程式側 `<ArcAutoRegister>true</ArcAutoRegister>` / `UseArcAuto()` 掃描——實測裁剪後 Arc DLL 減少 90.6%，NativeAOT 執行檔縮小 76.6%。
- **新元件**：17 個 uiarc.dev 元件（`WaveText`、`LensRange`、`ChordDiagram`、`Beeswarm`、`PadlockToggle`、`DotMatrixLoader`、`GooeyMenu`、`SpoilerDust`、`GestureOnboarding`、`InfiniteMoodboard`、`OfficesMap`、`ManifestoScroll`、`ZoomIntoUi`、`AuroraHero`、`LogoField`、`FooterMarquee`、`GradientMesh`）、`FolderStack`、`SearchBox`、`SplashScreen`、`FullScreenPanel` 與視窗全螢幕、`ArcSmoothScroll`，以及內建中國農曆與二十四節氣的日曆日期裝飾。
- **全面採用 Monarch 高亮**：程式碼高亮切換到 Arc 自有的 Monarch 分詞器（不再使用 TextMate）：串流高亮平均快 7.7 倍，分派約為十分之一，首個區塊快 6 倍，且無原生程式庫相依。
- **程式碼編輯器**：游標、選取範圍、復原/重做與尋找 API，以及開箱即用的 LSP 語意高亮。
- **Graphics3D**：斜角 PBR 卡片幾何、程序化攝影棚柔光箱環境、HiDPI 渲染縮放，以及 WebAssembly 上的零拷貝 GPU 回讀呈現。
- **C# 15 / .NET 11**：緊湊的語彙基元描述符產生、`net11.0` 原生 Zstandard，以及可選啟用的 Runtime Async（`<ArcRuntimeAsync>true</ArcRuntimeAsync>`；預設關閉，使 `net11.0` 程式庫可在以 Mono 為基礎的 WebAssembly 上執行）。
- **記憶體與分派**：覆蓋全庫的最佳化——fire-and-forget 動畫不再分派完成 Task、主題資源字典共用、平滑捲動停用時零開銷、延遲載入的 Spinner 動畫迴圈、Lucide 幾何快取、串流影像載入，以及渲染密集控制項中的不可變畫筆與集區化視覺元素。

## 1.3.3-preview.13（2026-12-07）

緊急修正預覽版：將 `net11.0` 建置上的 .NET 11 Runtime Async（`runtime-async=on`）改為預設關閉、按需開啟（`<ArcRuntimeAsync>true</ArcRuntimeAsync>`），修正 `net11.0` 函式庫組件在 WebAssembly（`net11.0-browser`）等 Mono 執行階段目標上呼叫非同步方法時發生例外的問題。安裝時使用 `--version 1.3.3-preview.13`（或 `--prerelease`）。

### 修正

- **建置（`net11.0` / WebAssembly）**：在 `build/ProjectDefaults.props` 中將 `runtime-async=on` 改為預設關閉（透過 `<ArcRuntimeAsync>true</ArcRuntimeAsync>` 明確開啟）。WebAssembly（`net11.0-browser`）使用的 Mono 執行階段不支援 .NET 11 Runtime Async，會導致 `net11.0` 套件中的 `async` 方法在進入時直接拋出例外，進而中斷 Avalonia Browser 的首次尺寸回呼，使高解析度螢幕畫布停留在 `1.0` 繪製縮放（僅繪製左上角四分之一區域）。

## 1.3.3-preview.12（2026-12-07）

引入 17 個全新 uiarc.dev 元件與獨立套件 `TKCode.Arc.GradientMesh`（`UseArcGradientMesh()`）的修補預覽版，同時新增 `SearchBox`、`SplashScreen`、`FullScreenPanel`、`ArcSmoothScroll`、行事曆日期裝飾（內建農曆與二十四節氣）、`TreeView` / `Tabs` 選取色彩屬性（[#249](https://github.com/AIDotNet/TKCode.Arc/issues/249)），修正 `ReorderableList` 拖曳預覽陰影與圓角裁切（[#250](https://github.com/AIDotNet/TKCode.Arc/issues/250)），並帶來熱點繪製與匯出效能最佳化。現有公開 API 無破壞性變更。安裝時使用 `--version 1.3.3-preview.12`（或 `--prerelease`）。

### 新增

- **全新獨立套件 `TKCode.Arc.GradientMesh`**（`UseArcGradientMesh()`）：
  - `GradientMesh`：即時互動式網格漸層編輯器與滿版動態背景繪製器，支援線性光平滑步進（smoothstep）色點混合、8 條整數頻率 Lissajous 漂移軌道（20 秒無縫循環）、確定性底片顆粒、可拖曳與鍵盤操控的色點控制點（滾輪／鍵盤調整擴散半徑、按兩下新增）、浮動毛玻璃檢視器（9 組精選色票 + HSV/Hex 選色、顆粒、漂移開關與隨機平滑變形）、CSS 匯出（`radial-gradient` + `@property`/`@keyframes` + SVG 雜訊）以及純受控 RFC 2083 2400×1600 PNG 匯出（`ExportPngBytes`、`SavePngAsync`）。
- **核心元件（`TKCode.Arc` 與 `TKCode.Arc.Core`）**：
  - `WaveText`（`TextEffects`）：依字素彈簧傳遞的波浪文字動效，支援 `Wave`、`Bounce`、`Scatter` 變體、`Both`/`Hover`/`InView`/`Manual` 觸發器、`Play()` 以及 OKLab 抬升著色。
  - `LensRange`（`Sliders`）：雙滑塊魚眼放大刻度範圍滑桿，具備高斯 Dock 隆起、磁吸預設檔位、靠近時自動融合為單一膠囊的彈簧數值氣泡以及完整鍵盤與無障礙支援。
  - `SearchBox`（`TextFields`）：附帶錨定自訂彈出面板且不搶奪輸入框焦點的搜尋框（`PopupContent`、`PopupContentTemplate`、`IsPopupOpen`、`OpenOnFocus`、`OpenOnInput`、`MatchAnchorWidth`、`CloseOnEscape`、`CloseOnOutsidePress`）。
  - `SplashScreen`（`Overlays`）：應用程式啟動畫面遮罩，支援品牌內容、標題、副標題、即時狀態文字、確定／不確定進度、`MinimumDuration`、`AutoCloseAfter`、`DismissWhenAsync` 以及遵循動效等級的 `SplashTransition`（`None`、`Fade`、`ScaleFade`、`SlideUp`）。
  - `FullScreenPanel`（`Layout`）與視窗全螢幕（`ArcWindow`、`TitleBar`、`WindowCaptionButtons`）：無需重建視覺子樹即可將任意面板、圖表或編輯器展開至 `Content`、`Window` 或 `System` 全螢幕模式，並新增 `ArcWindow.ToggleFullScreen()`、`TitleBar.ShowFullScreenButton` / `ToggleFullScreen()` 及多語系全螢幕標題列按鈕。
  - `ArcSmoothScroll`（`TKCode.Arc.Core`）：面向 `ScrollViewer` 的統一平滑滾輪捲動（`UseArcSmoothScrolling()`、`ArcSmoothScroll.DefaultEnabled` 以及附加屬性 `IsEnabled`、`Duration`、`StepSize`），保留原生觸控板慣性並遵循 `ArcMotionLevel`。
  - `Calendar` 與 `DatePicker`：新增 `DayDecorationProvider`、`RefreshDays()`、`CalendarDayDecoration`、`CalendarDayTone` 以及內建 `CalendarDayProviders`（含二十四節氣的 `ChineseLunar`、`WorkdaysAndHolidays` 與 `Compose`）。
  - `Tabs` 與 `TreeView`：新增 `SelectedItemBackground` 與 `SelectedItemForeground` 筆刷屬性，方便自訂選中分頁與樹狀列配色（[#249](https://github.com/AIDotNet/TKCode.Arc/issues/249)）。
  - `Popover`：新增 `FocusPolicy`（`MoveIntoSurface` / `KeepAnchor`）與 `MatchAnchorWidth`。
  - `Select`、`Combobox`、`MultiSelect`、`MorphSelect`、`Cascader` 與 `ChipGroup`：新增 `RefreshItems()` 並支援 `INotifyPropertyChanged` 與 `ArcLanguage` 變更時自動重新整理選項。
- **進階圖表（`TKCode.Arc.AdvancedCharts`）**：
  - `ChordDiagram`：圓形流量和弦圖，支援平面雙邊三次貝茲絲帶、首屏圓環繪製與絲帶傾瀉、彈簧資料集／週期變形、分組隔離、環內滑行雙向提示、響應式圖例與鍵盤導覽。
  - `Beeswarm`：無重疊圓填充散點圖，支援彈簧指標／分組切換、線性／對數座標、尺寸編碼、帶拖曳控制柄與即時摘要的水平範圍刷選、參考／中位線以及分類圖例篩選。
- **特色動效元件（`TKCode.Arc.Special`）**：
  - `PadlockToggle`（`Loaders`）：擬物髮絲紋不鏽鋼掛鎖隱私開關，內建 240 Hz 鎖環按壓／彈扣／旋轉物理、鎖體回彈、鑰匙孔強調光暈與衝擊波閃光、捲動 Public/Private 標籤、拖曳／鍵盤控制及唯讀晃動回饋。
  - `DotMatrixLoader`（`Loaders`）：6 種點陣動畫圖樣（`Wave`、`Spiral`、`Rain`、`Ripple`、`Snake`、`Scan`）、依圖樣順序推進的確定進度填充及像素點勾／叉完成態。
  - `GooeyMenu`（`DocksTabs`）：基於解析相切連續元球橋接的液態浮動選單按鈕，在 `Up`/`Down`/`Left`/`Right` 方向流暢拉伸、收縮並融合，附帶浮動標籤膠囊與快速鍵提示。
  - `SpoilerDust`（`Playful`）：面向文字與媒體的閃爍漂浮粒子防雷遮罩，支援點擊位置徑向衝擊波揭開、指標撥開及可切換的重新遮蔽。
  - `GestureOnboarding`（`Cursor`）：4 頁互動式手勢引導輪播（`Swipe`、`PressAndHold`、`DoubleTap`、`PullToRefresh`），內建真實迷你介面、同步半透明手勢教練層、完成摘要及完整鍵盤替代操作。
  - `InfiniteMoodboard`（`Galleries`）：無邊界環面 2D 照片畫布，支援零重疊平鋪視覺物件池、`DragTracker`/`VelocityTracker` 慣性拋擲、速度視差／傾角與彈簧全螢幕展開變形。
- **行銷區塊（`TKCode.Arc.Blocks.Marketing` 與 `BlockCatalog`）**：
  - `OfficesMap`（`Content`）：基於 Natural Earth 羅賓遜投影的點陣世界地圖，即時計算太陽晝夜晨昏線，附帶脈衝辦公點信標、即時當地時間、連接弧線與滑行城市詳情卡。
  - `ManifestoScroll`（`Content`）：大號展示字體捲動宣言，支援逐詞閱讀頭點亮、`*emphasis*`/`Highlight`/`EmphasisWords` 強調、錯峰句鎖、黏性捲動追蹤與依弧長漸進繪製的手寫簽名。
  - `ZoomIntoUi`（`Features`）：捲動驅動的對數縮放鏡頭，以逆縮放無漂移焦點從向量產品儀表板（或自訂內容）平滑推近至單一資料點，並同步字幕與標註。
  - `AuroraHero`（`Heroes`）：全螢幕極光首屏區塊，含多層上升極光幕布、與極光相位鎖定的毛玻璃視窗邊緣高光、逐詞標題浮現及即時兩階段自動工單分流示範。
  - `LogoField`（`SocialProof`）：品牌配色客戶 Logo 牆，指標經過時以阻尼彈簧磁力避讓並在離開後回彈，支援展開內嵌／覆蓋案例卡片與格線鍵盤漫遊導覽。
  - `FooterMarquee`（`HeadersFooters`）：編輯風格頁尾，超大連續品牌字標跑馬燈與頁面捲動速度耦合，隨彈簧傾斜變形，支援拖曳慣性搓動與懸停緩速。

### 效能

- `GradientMesh`（`TKCode.Arc.GradientMesh`）：依列提升色斑裁切、SIMD `Vector<float>` 平滑步進像素光柵化（256×170 提速 4.1×）、基於 `ArrayPool<byte>` 的平行分帶 PNG 編碼（2400×1600 提速 2.1×、記憶體配置降低 43%）以及背景執行緒 `SavePngAsync`，避免匯出阻塞 UI 執行緒。
- `OfficesMap` 與 `InfiniteMoodboard`：將約 1,600 個陸地圓點與畫布格線點合批為快取的 `StreamGeometry` 路徑，避免逐點繪製呼叫。
- `DotMatrixLoader`、`ManifestoScroll`、`ChordDiagram`、`Beeswarm`、`GestureOnboarding` 與 `AuroraHero`：消除逐項目及整影格 `PushOpacity` 離屏儲存層，快取靜態軌道幾何與平鋪雜訊筆刷，預排序 `BeeswarmLayout` 列順序，並將可變 `Pen` 替換為 `ImmutablePen`。
- `PadlockToggle`：跨執行個體共用確定性髮絲紋金屬雜訊紋理，脫離視覺樹時釋放 `WriteableBitmap`，閒置影格跳過 240 Hz 子步進，並快取權杖度量。
- `SpoilerDust`、`GooeyMenu`、`LogoField` 與 `LensRange`：重複使用可變 `RadialGradientBrush` 遮罩、採用正弦查詢表與泰勒旋度近似、快取權杖與品牌筆刷，並對超 5σ 遠端刻度提前短路。

### 修正

- `ReorderableList`（`TKCode.Arc`）：拖曳預覽的 `VisualBrush` 不再擷取列抬升陰影，並將預覽四角精確裁切至項目圓角（[#250](https://github.com/AIDotNet/TKCode.Arc/issues/250)）。

## 1.3.3-preview.11（2026-12-06）

功能預覽版：引入模組化分包（新增 10 個聚焦獨立套件）、原始碼產生的修剪安全依需註冊與自動註冊（`<ArcAutoRegister>true</ArcAutoRegister>` / `UseArcAuto()`）、C# 15 / .NET 11 體積與效能最佳化，以及 Graphics3D 的零回讀瀏覽器 Skia GL 呈現。安裝時使用 `--version 1.3.3-preview.11`（或 `--prerelease`）。

### 新增

- **原始碼產生的依需註冊（`TKCode.Arc.Foundation` 與 `TKCode.Arc.Foundation.Generators`）**：
  - `[ArcComponentRegistry]` 產生無反射、修剪安全的單元件（`Use<Component>()`）與分類（`Use<Category>()`）註冊方法，並支援同組件與跨套件語意層級 XAML/C# 相依性解析，無需參照 `ArcGeneratedAssets`，讓 ILLink 與 NativeAOT 可剝離未使用的控制項、設計權杖、在地化目錄與編譯 XAML 佈景主題。
  - `ArcBuilder.ConfigurePackage` 以疊加方式合併重複與跨套件的選擇性註冊（依套件去重權杖、佈景主題與語言目錄）。
  - 已於 `TKCode.Arc`、`TKCode.Arc.AdvancedCharts`、`TKCode.Arc.DataGrid`、`TKCode.Arc.RichTextEditor`、`TKCode.Arc.Mobile`、`TKCode.Arc.Special`、`TKCode.Arc.Special.Ai` 及全部五個 `TKCode.Arc.Blocks.*` 領域套件啟用。
  - 應用程式端自動註冊：設定 `<ArcAutoRegister>true</ArcAutoRegister>`（可選 `<ArcComponent Include="..." />`）掃描應用程式的 `.axaml` 與 `.cs` 原始碼並產生 `arc.UseArcAuto()`，實測修剪後 Arc DLL 體積減少 90%–94%，NativeAOT 執行檔減少 61%–77%。
- **全新拆分套件**（維持既有 `TKCode.Arc` 命名空間與權杖識別）：
  - `TKCode.Arc.Monarch`：從 `TKCode.Arc.Editor` 拆出的純 .NET Monarch 詞法器與 90 種內建語言定義；`TKCode.Arc.Highlighting` 現相依於 `TKCode.Arc.Monarch` 而非 `TKCode.Arc.Editor`。
  - `TKCode.Arc.DataGrid`：從 `TKCode.Arc.AdvancedCharts` 拆出的獨立試算表 `DataGrid` 套件（`UseArcDataGrid()`）。
  - `TKCode.Arc.RichTextEditor`：從 `TKCode.Arc` 拆出的獨立區塊式富文字編輯器 `RichTextEditor` 套件（`UseArcRichTextEditor()`）。
  - `TKCode.Arc.Special.Ai`：從 `TKCode.Arc.Special` 拆出的 52 個 AI 特色元件獨立套件（`UseArcSpecialAi()`）。
  - `TKCode.Arc.Blocks.Core`、`TKCode.Arc.Blocks.App`、`TKCode.Arc.Blocks.Ai`、`TKCode.Arc.Blocks.Analytics`、`TKCode.Arc.Blocks.Screens`、`TKCode.Arc.Blocks.Marketing`：依領域拆分的區塊套件，`TKCode.Arc.Blocks` 保留為彙總參照全部五個套件的傘狀套件。

### 效能與體積（C# 15 / .NET 11）

- 於所有函式庫套件的 `net11.0` 目標啟用 `runtime-async=on`（可透過 `<ArcRuntimeAsync>false</ArcRuntimeAsync>` 停用），`net11.0` Release 組件體積最高減少 5.1%。
- `TKCode.Arc.Foundation.Generators` 改用精簡的 `ArcTokenDescriptor.Create(...)` 產生方式，消除約 450 個產生的權杖描述子子類別，節省約 195 KB。
- `TKCode.Arc.Graphics3D` 於 `net11.0` 採用原生 `System.IO.Compression.ZstandardDecoder` 解碼 KTX2；採用 C# 15 `closed class` AST 階層與集合容量運算式；`TKCode.Arc.Graphics3D.Browser` 新增零回讀 `BrowserSkiaGlPresenter`。

### 變更與遷移

- 使用 `DataGrid`、`RichTextEditor` 或 AI 特色元件的應用程式需分別參照 `TKCode.Arc.DataGrid`（`UseArcDataGrid()`）、`TKCode.Arc.RichTextEditor`（`UseArcRichTextEditor()`）或 `TKCode.Arc.Special.Ai`（`UseArcSpecialAi()`）；`TKCode.Arc.Blocks` 使用者可繼續使用彙總套件，或依需求切換為單一 `TKCode.Arc.Blocks.*` 套件。

## 1.3.3-preview.10（2026-12-04）

修補預覽版：最佳化 WebAssembly 與點陣圖呈現模式下 `Viewport3D` 的效能（零複製 GPU 垂直翻轉回讀、精簡立方體貼圖 IBL 預濾波與查詢表加速 `StudioEnvironment`）。安裝時使用 `--version 1.3.3-preview.10`（或 `--prerelease`）。

### 變更

- `TKCode.Arc.Graphics3D.Controls`：單執行緒／瀏覽器 `BitmapPresenter` 透過 `OffscreenFramebuffer.ReadInto` 直接將 OpenGL/WebGL 影格緩衝讀入鎖定的 `WriteableBitmap`，並於 `Draw()` 中由 GPU 執行垂直翻轉。
- `TKCode.Arc.Graphics3D`：`Renderer` 不再於 IBL 預濾波前將精簡程序化 `CubeTexture` 放大至 `512×512`，瀏覽器 WebAssembly 使用 `64×64` / 32 取樣 GGX 預濾波，`StudioEnvironment.Create` 採用預先計算的 sRGB 查詢表加速。

## 1.3.3-preview.9（2026-12-04）

修補預覽版：為 `TKCode.Arc.Graphics3D` / `Viewport3D` 新增倒角 PBR 卡片幾何體、程序化攝影棚柔光箱環境立方體貼圖及 HiDPI 繪製縮放上限控制。安裝時使用 `--version 1.3.3-preview.9`（或 `--prerelease`）。

### 新增

- `TKCode.Arc.Graphics3D`：新增 `RoundedCardGeometry`（帶正面、水平鏡像背面、平滑金屬邊緣與切線框架的倒角圓角卡片幾何體）以及 `StudioEnvironment.CreateSoftbox(...)`。
- `Viewport3D`（`TKCode.Arc.Graphics3D.Controls`）：新增 `MaxRenderScale`（`double`，預設 `0` 表示不限制），用於在高 DPI 螢幕上限制內部繪製縮放倍率。

### 變更

- `TKCode.Arc.Graphics3D.Controls`：`BitmapPresenter` 改用固定記憶體的 `Buffer.MemoryCopy` 翻轉繪製列，消除逐列 `Marshal.Copy` 配置。

## 1.3.3-preview.8（2026-12-03）

修補預覽版：改進 `CodeEditor` 的 LSP 語意醒目提示，讓已連線的語言伺服器開箱即為類別、介面、方法、唯讀變數與已棄用符號正確著色。安裝時使用 `--version 1.3.3-preview.8`（或 `--prerelease`）。

### 新增

- `CodeEditor`（`TKCode.Arc.Editor.Controls`）：新增 `SemanticHighlighting`（`bool`，預設 `true`），對應 Monaco 的 `semanticHighlighting.enabled` 選項。

### 修正

- `TKCode.Arc.Editor` 與 `TKCode.Arc.Editor.Controls`：`StandaloneSemanticTokensTheme` 僅比對明確規則、無關圖例順序解析修飾詞並沿標準 LSP 上層類型回退；內建 `arc` 明暗主題補齊完整的 VS Code Light+/Dark+ 語意權杖規則，並將延遲閒置計時器安全封送至 UI 執行緒。

## 1.3.3-preview.7（2026-12-03）

相依性更新預覽版：升級至 Avalonia 12.2.1、Mermaider 0.19.0 與 Svg 5.2.4 受控套件，無 Arc API 變更。安裝時使用 `--version 1.3.3-preview.7`（或 `--prerelease`）。

### 變更

- Avalonia 12.2.0 → 12.2.1（所有套件相依範圍更新為 `[12.2.1, 13.0.0)`）；`TKCode.Arc.StreamMark.Mermaid` 將 Mermaider 由 0.18.0 升級至 0.19.0，並將 `Svg.Model`、`Svg.Custom`、`ShimSkiaSharp` 與 `Svg.SceneGraph` 由 5.2.3 升級至 5.2.4。

## 1.3.3-preview.6（2026-12-03）

預覽版：將程式碼醒目提示全面遷移至 Arc 自研 Monarch 詞法器（移除 TextMate：串流醒目提示平均提速 7.7×、記憶體配置降至約十分之一、首個程式碼區塊提速 6× 且零原生函式庫相依），補齊 TextMate 涵蓋的全部語言文法，並最佳化 `CodeEditor` 大文件編輯效能。安裝時使用 `--version 1.3.3-preview.6`（或 `--prerelease`）。

### 變更

- `TKCode.Arc.Highlighting`：`UseArcHighlighting()` 改用純 .NET Monarch 詞法器取代 TextMate，涵蓋 TextMate 原有全部語言（新增 JSON、JSX/TSX、Makefile、TOML、LaTeX、BibTeX、AsciiDoc、Typst、Groovy、HLSL、ShaderLab、x86 組合語言、記錄檔與忽略檔文法，並修補 C#、Python、Shell、YAML 與 TypeScript 文法）。
- `CodeEditor` 與 `TKCode.Arc.Editor`：超過 16K 字元合併 `Text` 重建、延後自動換行、共用斷行計算器、依列括號配對著色、閒置分片背景詞法化與預先編譯正規表示式搜尋。

### 移除

- **破壞性變更（維護者決定）**：自 `TKCode.Arc.Highlighting` 移除相依於 TextMateSharp 的 `ArcHighlighting.SharedHighlighter` 以及 `ArcHighlightLanguages` 建置屬性。需直接使用 TextMate 的應用程式可參照 `TKCode.Arc.StreamMark.TextMate`。

## 1.3.3-preview.5（2026-12-02）

修補預覽版：為 `Countdown` 新增單位標籤顯示與格式化選項，並移除收合 `Sidebar` 首區段頂部的空白佔位。安裝時使用 `--version 1.3.3-preview.5`（或 `--prerelease`）。

### 新增

- `Countdown`（`TKCode.Arc`）：新增 `AreUnitLabelsVisible`（`bool`，預設 `true`）與 `UnitLabelFormatter`（`Func<CountdownUnits, string?>?`）（[#242](https://github.com/AIDotNet/TKCode.Arc/issues/242)）。

### 修正

- `Sidebar`（`TKCode.Arc.Blocks`）：收合為圖示軌時隱藏首個可見區段頂部的空白標題佔位，並略過空標題區段（[#243](https://github.com/AIDotNet/TKCode.Arc/issues/243)）。

## 1.3.3-preview.4（2026-12-02）

修補預覽版：修正五項回報問題（`ThemeSwitcher` HiDPI 過場重影、`NumberField` 緊湊高度、`SignaturePad` 裁切與邊界、`Dock` 自動隱藏切換按鈕以及跨套件圓角／像素預設容錯），無公開 API 變更。安裝時使用 `--version 1.3.3-preview.4`（或 `--prerelease`）。

### 變更

- `DockGroupView`（`TKCode.Arc.Dock`）：停靠工具群組在允許自動隱藏時於溢位／選單按鈕旁直接顯示自動隱藏切換按鈕（`PART_AutoHide`）（[#240](https://github.com/AIDotNet/TKCode.Arc/issues/240)）。

### 修正

- `ThemeSwitcher`（`TKCode.Arc`）：於 HiDPI 螢幕透過 `VisualBrush` 依實體像素尺寸擷取 96 DPI 快照，避免 Skia 二次縮放重影（[#232](https://github.com/AIDotNet/TKCode.Arc/issues/232)）。
- `NumberField`（`TKCode.Arc`）：實作 `NumberFieldToken.ApplyCompact` 以對齊緊湊密度 `ControlSize` 高度（[#238](https://github.com/AIDotNet/TKCode.Arc/issues/238)）。
- `SignaturePad`（`TKCode.Arc`）：將筆跡與清除擦除裁切至內圓角邊界內，並約束超出畫板邊界的拖曳軌跡（[#239](https://github.com/AIDotNet/TKCode.Arc/issues/239)）。
- `TKCode.Arc.Foundation` / `TKCode.Arc.Themes.Corners` / `TKCode.Arc.Themes.Pixel`：內建跨套件預設在搭配較新主題套件與較舊控制項套件時自動略過未知權杖名稱（[#241](https://github.com/AIDotNet/TKCode.Arc/issues/241)）。

## 1.3.3-preview.3（2026-12-01）

預覽版：為 `CodeEditor` 加入游標、選取、復原／重做與尋找 API，為選擇控制項新增 `Ghost` 變體，新增直角標題列按鈕、公開 `SegmentedItem`、`ToggleGroup` / `SegmentedControl` 選取色與縮圖尺寸的 Markdown 圖片（`MarkdownServices.ImageMaxSize`），並修正選擇觸發器狀態與程式碼編輯器懸停卡片陰影。安裝時使用 `--version 1.3.3-preview.3`（或 `--prerelease`）。

### 新增

- `CodeEditor`（`TKCode.Arc.Editor.Controls`）：游標與選取 API（`GetPosition`、`SetPosition`、`GetSelection`、`SetSelection`、`RevealLine`/`RevealPosition`/`RevealRange`、`CursorPositionChanged`、`CursorSelectionChanged`，#228）、程式碼驅動的復原／重做（`CanUndo`、`CanRedo`、`Undo`、`Redo`、`PushUndoStop`、`UndoRedoStateChanged`，#233）以及 `ShowFind()` / `ShowFindReplace()` / `CloseFind()`（#233）。
- `ToggleGroup` 與 `SegmentedControl`（`TKCode.Arc`）：新增 `SelectedItemBackground` 與 `SelectedItemForeground`（#227）；公開 `SegmentedItem` 並配套 `SegmentedItemToken`（#231）。
- `ArcWindow` / `TitleBar` / `WindowCaptionButtons`：新增 `CaptionButtonVariant`（`Round` | `Rectangle`，#230）。
- `Select`、`Combobox`、`MultiSelect` 與 `DropdownMenu`：新增 `FieldVariant`（`Outline` | `Ghost`）與 `DropdownMenu.Size`（[#229](https://github.com/AIDotNet/TKCode.Arc/issues/229)）。
- `MarkdownServices.ImageMaxSize` 與本機檔案標頭尺寸探測（`TKCode.Arc.StreamMark`）：依縮圖上限解碼與繪製 Markdown 圖片，點擊後仍於檢視器中開啟原圖。

### 修正

- `Select`、`Combobox` 與 `MultiSelect`：將觸發器靜止態筆刷與內邊距移至樣式 Setter，使懸停、按下、開啟、焦點與 `:has-selection` 狀態正確覆蓋生效。
- `CodeEditor`（`TKCode.Arc.Editor.Controls`）：懸停提示、參數提示與問題卡片不再於圓角處裁切陰影。

## 1.3.3-preview.2（2026-12-01）

修正 `HoverCard` 誤觸發開啟的修補預覽版，無公開 API 變更。安裝時使用 `--version 1.3.3-preview.2`（或 `--prerelease`）。

### 修正

- `HoverCard`（`TKCode.Arc`）：觸發器於靜止指標下出現或位移時不再自動彈出；開啟延遲僅在觸發器內發生真實指標移動後開始計時，等待期間移動超過 24 px 會重新計時。

## 1.3.3-preview.1（2026-11-30）

聚焦 `TKCode.Arc.Editor`、`TKCode.Arc.Editor.Controls` 與 `TKCode.Arc.Editor.Lsp` 的效能、記憶體、視覺樹生命週期清理與 C# 13 / 14 / 15 語法現代化的修補預覽版，無公開 API 變更。安裝時使用 `--version 1.3.3-preview.1`（或 `--prerelease`）。

### 變更

- `TKCode.Arc.Editor`：PieceTree 內嵌 `Piece` 結構與 `string.Create` 切片擷取（4 萬列按鍵延遲降低 67.2%）、Monarch `FrozenSet` / `ReadOnlySpan<char>` / 物件池收集器（配置降低 98.2%）、基於競技場陣列的 `MyersDiffAlgorithm`（提速 5.4×–7.0×）、SIMD 括號配對與換行快路徑以及 C# 15 `closed` 類別階層。
- `TKCode.Arc.Editor.Controls` 與 `TKCode.Arc.Editor.Lsp`：消除每影格冗餘檢視區查詢（熱捲動配置降低 39.7%），LSP 影格編解碼改用 `ValueTask` 與 `Utf8Parser`/`Utf8Formatter`（耗時降低 43.4%、配置降低 58.0%）。

### 修正

- `CodeEditorMinimap` 與 `CodeEditorView`：脫離視覺樹時立即釋放縮圖 `WriteableBitmap` 與暫態繪製快取。

## 1.3.2（2026-11-30）

1.3.2 穩定版，彙整 `1.3.2-preview.1` 至 `1.3.2-preview.8`，並包含 `TKCode.Arc`、`TKCode.Arc.Core`、`TKCode.Arc.StreamMark`、`TKCode.Arc.Blocks`、`TKCode.Arc.Mobile`、`TKCode.Arc.Workflow`、`TKCode.Arc.Pdf`、`TKCode.Arc.Video` 與 `TKCode.Arc.Audio.Native` 的穩定性、效能與記憶體管理修正。

### 亮點

- **新套件**：`TKCode.Arc.Editor`、`TKCode.Arc.Editor.Controls`、`TKCode.Arc.Editor.Lsp` 與 `TKCode.Arc.QrCode`。
- **行動端**：12 個新觸控控制項、`TabbarItem` 徽章、Android 返回鍵協調、軟鍵盤避讓與跨平台 `Haptics`。
- **控制項與基礎層**：文字輸入與 `SelectableTextBlock` 的 `TextContextMenu` 預設右鍵選單、選擇選單 `FontWeight` 透傳與 `ArcViewport` 寬度上限、JSON 語言檔案支援以及 `WorkflowNode.PortLayout`。
- **穩定性與效能**：視覺樹脫離清理、StreamMark 快取與生命週期修正、`MotionValue` 配置最佳化以及 `WorkflowCardShadow` 效能提升。

## 1.3.2-preview.8（2026-11-29）

引入獨立 `TKCode.Arc.QrCode` 套件的修補預覽版：零相依性、NativeAOT 安全的 ISO/IEC 18004 QR Code Model 2 編碼引擎（`TKCode.Arc.Qr`），以及僅相依於 `TKCode.Arc.Core`、同時適用於桌面與行動應用程式的 Arc 風格 `QrCode` 控制項（`UseArcQrCode()`）。現有公開 API 無破壞性變更。安裝時使用 `--version 1.3.2-preview.8`（或 `--prerelease`）。

### 新增

- `TKCode.Arc.QrCode`（新套件，僅相依於 `TKCode.Arc.Core`；透過 `UseArcQrCode()` 註冊）：
  - 純 .NET 編碼引擎（`TKCode.Arc.Qr`）：`QrEncoder`（ISO/IEC 18004 Model 2，版本 1–40，L/M/Q/H 錯誤更正等級，GF(256) 對數／指數表 Reed-Solomon 編碼，Numeric/Alphanumeric/UTF-8 Byte 最佳動態規劃分段，自動提升錯誤更正等級，8 種遮罩懲罰評分）、不可變 `QrMatrix`、`QrEncodeOptions`、`QrEncodeResult`、結構化 `QrPayload` 建構器（`WiFi`、`Totp`、`MailTo`、`Phone`、`Sms`、`Geo`、`VCard`）以及串流式 `QrSvgExporter`。
  - `QrCode` 控制項與 `QrCodeToken`（`TKCode.Arc`）：支援 `Small` / `Medium` / `Large` 尺寸（相容 `Compact` 密度）、`Bordered` / `Borderless` 變體、依裝置像素對齊並快取的 `StreamGeometry` 繪製（支援 `Square` / `Rounded` / `Dots` 模組形狀及獨立的 `FinderShape` / `FinderBrush`）、`Scannable`（跨佈景主題預設深色模組配淺色靜區）與 `Adaptive` 配色方案、中心圖示安全挖空模組（`IconSource` / `CenterContent`，自動提升至 `High` 錯誤更正下限）、依需載入的在地化 `Status` 遮罩（`Active`、`Loading`、`Expired`、`Scanned`、`Error`）及鍵盤可存取的重新整理動作（`Refreshed`、`RefreshCommand`）、保護隱私的 `AccessibleLabel`（絕不直接播報 `Value` 原文）、`QrCodeLangResourceKind`（`en-US`、`zh-CN`、`zh-TW`），以及 `ToSvg()` / `RenderToBitmap()` / `CopyValueAsync()` 匯出輔助方法。

## 1.3.2-preview.7（2026-11-29）

針對 [#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)、[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214) 與 [#218](https://github.com/AIDotNet/TKCode.Arc/issues/218) 的修補預覽版：在 `Select`、`Combobox`、`MultiSelect`、`Cascader` 與 `TreeSelect` 中將 `FontWeight` 傳遞到下拉選單選項及選單寬度測量，為 `SelectableTextBlock` 加入在地化的預設「複製／全選」右鍵選單，並依 `ArcViewport` 限制選擇選單寬度上限。現有公開 API 無破壞性變更。安裝時使用 `--version 1.3.2-preview.7`（或 `--prerelease`）。

### 新增

- `SelectableTextBlock`（`TKCode.Arc`，含 `DecoratedTextBlock` 與 `CodeBlock`）：顯示在地化的 Arc 預設右鍵／快顯功能表鍵選單（`TextContextMenu`），提供「複製」與「全選」，並在選單開啟時保留選取內容。應用程式設定的 `ContextMenu`、`ContextFlyout` 或 `arc:ContextMenu.Menu` 會取代它，繼承屬性 `TextContextMenu.IsEnabled` 可關閉它（[#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)）。

### 修正

- `Select`、`Combobox`、`MultiSelect`、`Cascader` 與 `TreeSelect`（`TKCode.Arc`）：在控制項上設定或從祖先元素繼承的 `FontWeight` 現在會套用到下拉選單選項（且在執行階段動態更新），並在測量選單與欄寬時計入；`MorphSelect` 維持預設的 `Medium` 選項字重（[#218](https://github.com/AIDotNet/TKCode.Arc/issues/218)）。
- `Select`、`Combobox`、`MultiSelect` 與 `TreeSelect`（`TKCode.Arc`）：選單寬度上限現在取自檢視區（`ArcViewport`：如手機預覽等 `ArcViewportHost`，否則為視窗）減去兩側各 16 px，而非始終取視窗寬度，因此窄宿主內的選單不會再超出邊界。新增的選單寬度屬性在 API 文件中也已顯示真實說明（[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)）。

## 1.3.2-preview.6（2026-11-27）

針對 [#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)、[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#213](https://github.com/AIDotNet/TKCode.Arc/issues/213)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214) 與 [#215](https://github.com/AIDotNet/TKCode.Arc/issues/215) 的修補預覽版，同時帶來行動端、在地化與繪製更新：為 `TKCode.Arc.Mobile` 新增 12 個觸控控制項、`TabbarItem` 徽章、Android 返回鍵協調、軟鍵盤避讓與跨平台 `Haptics`；為 `TKCode.Arc.Foundation` 在地化增加 JSON 語言檔案支援；為文字輸入控制項加入預設右鍵選單、為選擇控制項加入自適應寬度的選單與截斷選項提示、實作 `RichTextEditor` 介面在地化以及依節點設定的 `WorkflowNode.PortLayout`；並大幅降低 `TKCode.Arc.Special` 中 AI 吉祥物的每影格工作量與記憶體佔用。現有公開 API 無破壞性變更。安裝時使用 `--version 1.3.2-preview.6`（或 `--prerelease`）。

### 新增

- 行動端元件庫擴展與平台相容性（`TKCode.Arc.Mobile`、`TKCode.Arc.Mobile.iOS`）：
  - 平台相容性：內建 Android 系統返回鍵協調（`TopLevel.BackRequested`，互動覆蓋層依後進先出優先於 `NavigationStack`，不可關閉的互動視窗吸收返回事件）、`Sheet`/`ActionSheet`/`ModalPage`/`Toast` 的軟鍵盤避讓，以及跨平台 `Haptics` / `IHapticsPlatform` / `HapticKind` 抽象（`ArcAppDelegate<TApp>` 自動接上 `IosHapticsPlatform`）。
  - 新增行動端控制項：`SwipeableRow`（及 `SwipeRowAction`）、`ModalPage`（`Sheet` / `FullScreen`）、`TextArea`、`NumberStepper`、`WheelPicker`、`DateWheelPicker`（`Date` / `Time` / `DateTime`）、`TouchSlider`、`PinInput`、`InfiniteScroll`、`SideDrawer`（`Left` / `Right`）、`BannerNotification`（`Neutral` / `Info` / `Success` / `Warning` / `Danger`）與 `CarouselPager`。
  - `TabbarItem.Badge` 與 `TabbarItem.ShowBadgeDot`：為底部標籤提供數字徽章與未讀圓點。
- JSON 在地化檔案（`TKCode.Arc.Foundation`、`TKCode.Arc.Foundation.Generators`）：`[LanguageCatalog]` 列舉現在支援於 `Localization/<language>.xlf` 旁使用 `Localization/<language>.json`，支援單目錄扁平對應（依目錄自動解析或透過 `"$catalog"` 指定）與依列舉全名索引的多目錄對應，可選 `"$schema"` / `"$language"` / `"$sourceLanguage"` 中繼資料，以及 `[LanguageCatalog(SourceLanguage = "...")]`（預設 `en-US`），具備完整的 `ARCF020`–`ARCF027` 建置期驗證並產生完全相同的 AOT 安全程式碼。
- `Select`、`Combobox`、`MultiSelect` 與 `TreeSelect`（`TKCode.Arc`）：新增 `MenuMinWidth`（`Select` 上原為內部屬性，現已公開）、`MenuMaxWidth` 與 `ShowTrimmedOptionToolTip`（預設 true；選項文字仍被截斷時滑鼠停留會在工具提示中顯示完整文字）（[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)）。
- 文字輸入控制項（`TKCode.Arc`：`Input`、`Textarea`、`PasswordField`、`SearchField`、`NumberField`、`MoneyInput`、`PhoneInput`、`DatePicker`）顯示包含「復原、重做、剪下、複製、貼上、全選」的預設右鍵／快顯功能表鍵選單，內建 en-US、zh-CN 與 zh-TW 在地化；不適用的選單項目自動停用，`PasswordField` 永不複製。應用程式設定的 `ContextMenu`、`ContextFlyout` 或 `arc:ContextMenu.Menu` 會取代它；可透過 `IsDefaultContextMenuEnabled` 或視窗／表單上的可繼承屬性 `TextContextMenu.IsEnabled` 關閉（[#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)）。
- `WorkflowNode.PortLayout`（`TKCode.Arc.Workflow`；`WorkflowLayoutDirection?`，預設 null 即跟隨畫布的 `LayoutDirection`）：將節點的連接埠放在上下兩側或左右兩側；連線（混合貝茲曲線依兩端各自方向取控制柄，混合折線採用單段圓角彎折）、連線預覽、連接埠命中測試與剪貼簿 JSON 均依節點各自遵循。自動排版仍跟隨畫布方向（[#213](https://github.com/AIDotNet/TKCode.Arc/issues/213)）。

### 變更

- `Select`、`Combobox`、`MultiSelect` 與 `TreeSelect` 的選單不再嚴格等於欄位寬度：會加寬以容納最寬的選項（測量前 200 項，包含列內距、圖示與勾選佔位），至少與欄位和 `MenuMinWidth` 一樣寬，至多不超過 `MenuMaxWidth` 與視窗寬度減去兩側各 16 px。欄位本身尺寸不變（[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)）。
- `RichTextEditor`（`TKCode.Arc`）：選單（斜線指令、轉換為、表格、程式碼語言）、工具列與尋找列文字、預設預留位置與區塊提示、無障礙名稱和螢幕閱讀器播報全部轉為跟隨 `ArcLanguage`（en-US、zh-CN、zh-TW）的在地化資源；斜線搜尋同時比對在地化標籤、關鍵字與英文原詞。應用程式明確設定的 `Placeholder` 或 `BlockHint` 維持原樣顯示。新增產生目錄 `RichTextEditorLangResourceKind`（[#215](https://github.com/AIDotNet/TKCode.Arc/issues/215)）。
- AI 吉祥物（`TKCode.Arc.Special`）大幅降低每影格繪製開銷與記憶體佔用；除邊緣反鋸齒像素外外觀維持不變。`AiMascot` 將形體陰影改為固定新月路徑而非每影格裁剪橢圓（各狀態下 2x CPU 光柵化每影格耗時下降 24–40%，100 個動畫吉祥物由 5.4 ms 降至 3.5 ms／影格）。`PixelMascot` 將 24 × 24 精靈改用最近鄰縮放的單張點陣圖繪製而非約百個矩形（每個吉祥物受控記憶體由 43 KB 降至 13 KB，1x 視窗每影格更輕量；精靈切換在 2x CPU 路徑多花約 10–15 μs 光柵化）。`CubeMascot` 用變換後的單位正方形繪製各面而非每影格重建路徑（每影格減少約 2 KB 配置，每個吉祥物 21 KB 降至 16 KB）。`GhostMascot` 將思考漩渦改為單條路徑描邊而非二十段線段。`AiSpark` 的 Mark 與 Avatar 變體不再建構 Pill 的標籤部件（每個 spark 由 47 KB 降至 32 KB）；執行階段在 Pill 與其他變體間切換 `Variant` 會套用 Pill 自身範本，標記動態效果從目前狀態重新開始。無公開 API 變更。

## 1.3.2-preview.5（2026-11-26）

降低記憶體佔用的修補預覽版：`TKCode.Arc.Core` 中的互動視窗背景模糊改為一次性模糊快照，不再每影格對整個視窗執行模糊 `Effect`（在 Retina Metal 視窗的長時間工作階段中減少約 100 MB GPU 記憶體佔用，帶模糊的互動視窗開啟期間僅約 1.5 MB）；`TKCode.Arc.StreamMark.TextMate` 不再向嵌入 Markdown 的其他語言文法中編譯 Markdown 及其約 48 種圍欄程式碼語言（Shell 程式碼片段的受控記憶體從約 66 MB 降至 14 MB）。無公開 API 變更。安裝時使用 `--version 1.3.2-preview.5`（或 `--prerelease`）。

### 變更

- 互動視窗背景模糊（`TKCode.Arc.Core`；`Dialog`、`Drawer`、`Card`、`CommandPaletteDialog` 與所有帶 `BackdropBlur` 的 `ModalPresence`）：不再在視窗內容上設定每影格重繪整個視窗的模糊 `Effect`，而是在第一個帶模糊的互動視窗開啟時對內容擷取一次半尺寸快照、模糊一次（並延伸邊緣以覆蓋視窗邊緣），隨後在覆蓋層底部放大顯示並隨遮罩淡入淡出。在 Retina Metal 視窗上，舊方案每影格會配置多張視窗尺寸的暫存材質（3072×2048，每張約 24 MB）且在互動視窗關閉後仍由 Metal 驅動程式保留，長時間工作階段約佔 100 MB GPU 記憶體；快照方案僅佔約 1.5 MB，並在最後一個帶模糊的互動視窗關閉時釋放。堆疊的互動視窗共用同一份快照（依最大半徑模糊）；內容尺寸變化時會重新擷取。模糊背景後方的內容在互動視窗開啟期間不再更新。無公開 API 變更。

### 修正

- `TKCode.Arc.StreamMark.TextMate`：除 Markdown 外的其他文法不再嵌入 `text.html.markdown`。TextMate 會編譯文法可達的所有子文法，而 Markdown 嵌入了約 48 種圍欄程式碼語言，導致醒目提示一段 Shell 程式碼（其 heredoc 嵌入了 Markdown、Ruby、Python 與 HTML）時得編譯 49 套文法與約 20,600 條規則、佔用約 66 MB 受控記憶體；現在僅編譯約 4,800 條規則、佔用約 14 MB（F# 從 20,700 條規則降至 335 條）。僅不再上色嵌入於其他語言中的 Markdown（如 Shell heredoc、F# 文件註解），Markdown 本身的圍欄程式碼醒目提示不受影響。

## 1.3.2-preview.4（2026-11-26）

針對 [#202](https://github.com/AIDotNet/TKCode.Arc/issues/202)、[#204](https://github.com/AIDotNet/TKCode.Arc/issues/204)、[#205](https://github.com/AIDotNet/TKCode.Arc/issues/205)、[#207](https://github.com/AIDotNet/TKCode.Arc/issues/207)、[#208](https://github.com/AIDotNet/TKCode.Arc/issues/208)、[#209](https://github.com/AIDotNet/TKCode.Arc/issues/209) 與 [#210](https://github.com/AIDotNet/TKCode.Arc/issues/210) 的修補預覽版：修正 `TKCode.Arc.Dock`、`MenuSurface`、`TKCode.Arc.StreamMark` 與 `TKCode.Arc.StreamMark.TextMate` 的記憶體和釋放殘留問題，在 `TKCode.Arc.Highlighting` 中公開共用的 TextMate 醒目提示器，為 `TKCode.Arc.Blocks` 與 `TKCode.Arc.Special` 加入支援 NativeAOT 與裁剪的選擇性註冊，並推出緊湊密度（`ArcDensity`）、`ProgressRing` 以及橫向／無邊框 `RadioGroup` 模式。現有公開 API 無破壞性變更。安裝時使用 `--version 1.3.2-preview.4`（或 `--prerelease`）。

### 新增

- 支援裁剪與 NativeAOT 的選擇性註冊（`TKCode.Arc.Foundation.Generators`、`TKCode.Arc.Blocks`、`TKCode.Arc.Special`）：基礎產生器現在會產出無 `.cctor` 的 `ArcGeneratedThemeAssets` 類別與依佈景主題拆分的工廠方法，`UseArcBlocks(Action<ArcBlocksBuilder>)` / `UseArcSpecial(Action<ArcSpecialBuilder>)` 只註冊選取的控制項、權杖與已編譯 XAML 佈景主題，不再保留整個組件的資產表參考（[#210](https://github.com/AIDotNet/TKCode.Arc/issues/210)）。
- `ArcHighlighting.SharedHighlighter`（`TKCode.Arc.Highlighting`）：公開 `UseArcHighlighting()` 使用的共用 `TextMateSyntaxHighlighter` 執行個體，宿主應用程式可重複使用同一套 Light+ 文法登錄表與 Oniguruma 原生堆積，不必再建立第二個醒目提示器（[#209](https://github.com/AIDotNet/TKCode.Arc/issues/209)）。
- 緊湊密度佈景主題軸（`ArcDensity`、`ArcThemeBuilder.Compact()`、`ArcThemeScope.Density`）（[#205](https://github.com/AIDotNet/TKCode.Arc/issues/205)）。
- `ProgressRing` 控制項與橫向／無邊框 `RadioGroup` 模式（[#202](https://github.com/AIDotNet/TKCode.Arc/issues/202)、[#204](https://github.com/AIDotNet/TKCode.Arc/issues/204)）。

### 修正

- `TKCode.Arc.Dock` 與 `MenuSurface`（`TKCode.Arc`）：`DockWorkspace._known` 改用 `WeakReference<DockPane>` 搭配記錄已關閉窗格 ID 的 `HashSet<string>` 來追蹤關閉後的窗格，使已關閉的動態窗格與其 `Content` 視覺樹能被 GC 回收，同時 `SaveLayout()` 仍保留已關閉 ID 且存活的強參考窗格仍可還原；`DockWorkspace.Flush()`、`DockLayout.FinishClose()` 與 `MenuSurface.OnPopupClosed()` 也會清除殘留的 `_recentDocumentGroup`、`_paneBeforeFlyout`、`PlacementTarget` 與 `OverlayInputPassThroughElement` 參考（[#207](https://github.com/AIDotNet/TKCode.Arc/issues/207)）。
- `TKCode.Arc.StreamMark`：`TextSegmentView`、`CodeBlockView`/`CodeTextView`、`DiffBlockView`/`DiffBodyView`、`DiagramBlockView` 與 `MathBlockView` 在脫離視覺樹時會釋放快取的 `TextLayout` / `SegmentLayout` 原生資源、計時器與 `CancellationTokenSource`，重新掛載時再延遲重建；`TranscriptPanel` 在脫離時取消訂閱集合與文件的 `SnapshotReady` 處理常式（[#208](https://github.com/AIDotNet/TKCode.Arc/issues/208)）。
- `TKCode.Arc.StreamMark.TextMate`：`TextMateHighlightSession.TokenizeLine` 現在向 `OnigRegExp` 傳入單行子字串切片，而非整份多行文件字串的切片，避免 `OnigRegExp._lastSearchString` 長期釘住大型多行程式碼緩衝區，同時維持行內規則運算式快取生效（[#209](https://github.com/AIDotNet/TKCode.Arc/issues/209)）。

## 1.3.2-preview.3（2026-11-25）

聚焦效能、記憶體與組件大小的修補預覽版，在整個程式庫導入 C# 13、14 與 15 特性，無公開 API 變更：`TKCode.Arc.Editor.Lsp` 將 16 個無標籤 LSP 3.17 聯集型別由 `JsonElement` 移轉至 C# 15 `union` 型別並搭配統一的零配置 `System.Text.Json` 11 分類器，DLL 大小縮減約 106 KB，批次解碼最高提速 2.89 倍（`Completion`、`DocumentSymbols`、`Diagnostics`、`InlayHints`）；`TKCode.Arc.Editor`、`TKCode.Arc`、`TKCode.Arc.StreamMark`、`TKCode.Arc.StreamMark.RaTeX`、`TKCode.Arc.Graphics3D`、`TKCode.Arc.Workflow`、`TKCode.Arc.AdvancedCharts`、`TKCode.Arc.Blocks` 與 `TKCode.Arc.Special` 採用內部 C# 15 `union` 型別、`System.Threading.Lock`、`params ReadOnlySpan<T>`、`JsonSourceGenerationMode.Metadata`、明確狀態列舉、`field` 與空值條件指派（`net11.0` Release 合併 DLL 減少 `181.5 KB`，產生的 `.g.cs` 減少 `160.3 KB`，程式碼減少 `12,441` 行）。安裝時使用 `--version 1.3.2-preview.3`（或 `--prerelease`）。

### 變更

- `TKCode.Arc.Editor.Lsp`：將 16 個無標籤 `JsonElement` LSP 3.17 聯集屬性替換為 C# 15 `union` 型別，在 `net11.0` 上由零配置的 `JsonTypeClassifierFactory` 支援（`net8.0` 與 `net10.0` 上使用 AOT 安全的後備轉換器）；為 `LspJsonContext` 啟用 `JsonSourceGenerationMode.Metadata`；將 86 個通訊協定 DTO 由 `record` 改為 `sealed class` 並移除未使用的通訊協定型別（`net11.0` DLL 縮小 `16.7%`，批次解碼最高提速 `2.89×`，`Completion` GC 配置減少 `51.6%`）。
- `TKCode.Arc.Editor`、`TKCode.Arc` 與 `TKCode.Arc.StreamMark.RaTeX`：將內部可辨識聯集（`StringOrMarkdown`、`SemanticTokensOrEdits`、`SemanticTokensDto`、`PendingChange`、`MentionInputSuggestion`、`DrawOp`）改為 C# 15 `union` 型別（`SemanticTokensOrEdits` 包裝堆積配置減少 `100%`，`MentionInput` 建議配置減少 `64.8%`），並將約 44 個 `TKCode.Arc.Editor` 內部 `record` 精簡為 `sealed class`（DLL 縮減 `61 KB`）。
- 並行、熱路徑與狀態機：於 `net10.0+` 跨 `TKCode.Arc.Editor`、`TKCode.Arc.StreamMark` 與 `TKCode.Arc.StreamMark.RaTeX` 採用 C# 13 `System.Threading.Lock`（共 19 處鎖定）；將 `ContextKeyExpr.And`/`Or`、`HierarchicalKind.Append`、`LspCapabilities` 與 `TKCode.Arc.Graphics3D` 材質輔助方法改為 `params ReadOnlySpan<T>`（`HierarchicalKind.Append` 配置減少 `47.8%`）；為 `RaTeX`、`WorkflowClipboard` 與 `DataGridLayoutState` JSON 內容啟用 `JsonSourceGenerationMode.Metadata`；在 `Jpeg`（`AcRefineState`）與 `StreamingDocument`（`WorkerState`）中以明確 `byte` 列舉取代原始整數／布林狀態欄位；並於 14 個套件中使用 C# 14 `?.=` / `field` / `extension(...)` 精簡樣板程式碼。

## 1.3.2-preview.2（2026-11-25）

針對 [#197](https://github.com/AIDotNet/TKCode.Arc/issues/197)、[#198](https://github.com/AIDotNet/TKCode.Arc/issues/198)、[#199](https://github.com/AIDotNet/TKCode.Arc/issues/199) 與 [#201](https://github.com/AIDotNet/TKCode.Arc/issues/201) 的修補預覽版：`ArcWindow` 在應用程式內互動視窗開啟時維持標題列可互動並移除 Linux X11 重複的系統標題列，`SettingsPage` / `SettingsSection` 支援檢視區高度延展與垂直置中，`UsageMeter` 新增 `ArcLanguage` 在地化與 `UsageMeterLabels` 覆寫。現有公開 API 無破壞性變更。安裝時使用 `--version 1.3.2-preview.2`（或 `--prerelease`）。

### 新增

- `ArcWindow.OverlayCoversTitleBar`（`TKCode.Arc`，預設 `false`）：`ArcWindow` 範本現在將內容包在 `ArcOverlayHost`（`PART_ContentOverlayHost`）中，應用程式內互動覆蓋層（`Dialog`、`Drawer`、`BottomSheet`）預設只覆蓋內容區域——保留內容背景模糊同時讓 `TitleBar` 保持清晰、可拖曳，最小化／最大化／關閉按鈕也可點擊（包括錨定於視窗或標題列的互動視窗）。設為 `OverlayCoversTitleBar="True"` 可改為覆蓋整個視窗；`TitleBar` 的工具提示、功能表與吐司繼續共用視窗覆蓋層（[#197](https://github.com/AIDotNet/TKCode.Arc/issues/197)）。
- `UsageMeter` 在地化（`TKCode.Arc`）：新增 `UsageMeterLangResourceKind`（`ArcLanguage` 內建 `en-US`、`zh-CN` 與 `zh-TW` 資源，執行階段切換語言時自動更新）以及 `UsageMeter.Labels`（`UsageMeterLabels`），供自訂摘要說明、狀態徽章、預設圖例標籤與無障礙文字。原有的英文預設值與明確的 `FreeLabel` / `OverLabel` 維持向下相容（[#199](https://github.com/AIDotNet/TKCode.Arc/issues/199)）。

### 修正

- Linux X11 上的 `ArcWindow`（`TKCode.Arc`）：當 `ExtendClientAreaToDecorationsHint` 為 `true` 時，佈景主題在 Linux 上改以佈景主題優先權設定 `WindowDecorations="BorderOnly"`（明確本機值仍優先，關閉延伸用戶端區域時還原為 `Full`），並加上 `:frame-edge`（`ArcWindow.FrameEdgePseudoClass`）在一般狀態繪製 1 px 邊框，移除 `ukwm` 等 X11 視窗管理員上重複的伺服器端標題列，同時保留 Avalonia 邊緣調整大小控制點（[#201](https://github.com/AIDotNet/TKCode.Arc/issues/201)）。
- `SettingsPage` 與 `SettingsSection`（`TKCode.Arc.Blocks`）：將 `SettingsPageTheme.axaml` 中巢狀的垂直 `StackPanel` 容器（`PART_ContentStack` 與 `SettingsSection` 範本）替換為 `Grid` 版面，並將 `SettingsSection` 的 `PART_ContentPresenter` 繫結至 `VerticalContentAlignment`（預設 `Stretch`），讓短於檢視區高度的區段內容可以垂直置中、延展或以 `*` 列固定頁尾，而較高的內容仍維持正常捲動並在有未儲存變更時保留 `PART_SaveBarRoom` 間距（[#198](https://github.com/AIDotNet/TKCode.Arc/issues/198)）。

## 1.3.2-preview.1（2026-11-24）

全新程式碼編輯器預覽版，帶來三個新套件：`TKCode.Arc.Editor`（移植自 Visual Studio Code 所用 Monaco 編輯器的 .NET 引擎）、`TKCode.Arc.Editor.Controls`（`CodeEditor` 與 `DiffEditor`，透過 `UseArcCodeEditor()` 啟用）以及 `TKCode.Arc.Editor.Lsp`（Language Server Protocol 用戶端）。`CodeEditor` 支援 Monaco 編輯器的 89 種語言醒目提示及尋找取代、程式碼摺疊、多重游標、程式碼片段、小地圖、黏性捲動等編輯功能，接上語言伺服器後並提供自動完成、懸停提示、診斷、導覽、重新命名與程式碼動作；`DiffEditor` 支援並排或行內比較兩段文字。本預覽版同時包含 [#186](https://github.com/AIDotNet/TKCode.Arc/issues/186) 至 [#195](https://github.com/AIDotNet/TKCode.Arc/issues/195) 的新增功能與修正（`Tabs` 卡片樣式與可關閉索引標籤、`TimePicker` 秒級精度、選擇器前綴圖示、`Sidebar` 區段標頭尾端內容、原生毛玻璃背景與多項修正）。現有公開 API 無破壞性變更。安裝時使用 `--version 1.3.2-preview.1`。

### 新增

- `TKCode.Arc.Editor`（新套件）：移植自 Monaco 編輯器（vscode commit b57d5c9e，MIT）的無 UI 相依性 .NET 程式碼編輯器引擎與單元測試，內含支援復原／尋找／裝飾的 Piece Tree 文字模型、游標與檢視模型（自動換行、隱藏區域、注入文字）、支援 monaco-editor 內建 89 種語言與佈景主題的 Monarch 分詞器、括號配對、縮排參考線、語言功能提供者、診斷標記與差異演算法。型別在設計穩定前維持內部可見，`TKCode.Arc.Editor.Controls` 作為公開介面。
- `TKCode.Arc.Editor.Controls`（新套件）：封裝編輯器引擎的 Avalonia 控制項 `CodeEditor`，透過 `UseArcCodeEditor()` 啟用。提供 `Text`（雙向）、`LanguageId`、`IsReadOnly`、`TabSize`、`InsertSpaces`、`WordWrap`、`ShowLineNumbers`、`ShowIndentGuides`、`SmoothScrolling` 與 `TextChanged`；Monaco 快速鍵、自動閉合括號與自動縮排；欄選取、滑鼠選取、輸入法行內組字、分層繪製、Arc 風格覆蓋捲軸、89 種 Monaco 語言的增量 Monarch 醒目提示、括號配對著色、縮排參考線以及 `CodeEditorToken`。
- `CodeEditor` 編輯功能（與 Monaco 一致，macOS 上 Ctrl 對應 Cmd）：
  - 尋找與取代（Ctrl+F / Ctrl+H，區分大小寫、全字拼寫須相符、規則運算式、選取範圍內尋找、保留大小寫、全部取代）。
  - 依縮排、`#region` 標記與摺疊範圍提供者進行程式碼摺疊（`Folding`，預設開啟）。
  - 行操作、行註解與區塊註解切換（Ctrl+/、Shift+Alt+A）、括號跳轉、縮排指令、擴大／縮小選取範圍、游標復原（Ctrl+U）。
  - 多重游標編輯、相同字詞與符號醒目提示、文字拖放、可點擊連結（`LinkOpening`）以及不可見字元或相似字元框選提示。
  - VS Code 語法程式碼片段（`InsertSnippet(string)`）、右側小地圖（`ShowMinimap`，預設開啟）與概覽尺規、黏性捲動（`StickyScroll`、`StickyScrollMaxLineCount`）、CSS 色塊與選色器（`ColorDecorators`）、文件／選取範圍格式化（`FormatOnType`、`FormatOnPaste`）及 HTML 標籤連動編輯（`LinkedEditing`）。
  - 來自提供者的語言功能（自動完成、懸停提示、F8 / Shift+F8 診斷切換、參數提示、程式碼動作、重新命名、移至定義／參考／實作與 Peek 檢視、Code Lens、行內提示、幽靈文字行內補全、語意著色），螢幕閱讀器無障礙支援、`TabFocusMode`（Ctrl+M）以及觸控選詞與慣性捲動。
- `DiffEditor`（新增，`TKCode.Arc.Editor.Controls`）：比照 Monaco 差異編輯器呈現兩段文字的差異，支援行對齊的並排檢視或行內檢視（`RenderSideBySide`），醒目提示變更行與字元、搬移區塊、變更概覽尺規、還原箭頭、F7 / Shift+F7 切換及摺疊長段未變更區域（`HideUnchangedRegions`）。提供 `OriginalText`、`ModifiedText`（雙向）、`LanguageId`、`IgnoreTrimWhitespace`、`IsReadOnly`、`DiffComputed` 與 `DiffEditorToken`。
- `TKCode.Arc.Editor.Lsp`（新套件）：程式碼編輯器的 Language Server Protocol 用戶端。`LanguageClient` 透過一對資料流與任意語言伺服器通訊（JSON-RPC 2.0、原始碼產生序列化、支援 AOT 與裁剪）；`CodeEditor.AttachLanguageClient(client, documentUri)` 負責文件增量同步，並串接診斷、自動完成、懸停、簽章說明、導覽、醒目提示、重新命名、程式碼動作、Code Lens、格式化、符號、摺疊、選取範圍、語意權杖、行內提示、色彩與連動編輯。
- `Sidebar.SectionHeaderTrailingTemplate` 與 `Sidebar.TrailingPlacement`（配 `SidebarTrailingPlacement` 列舉，`TKCode.Arc.Blocks`）：支援於區段標題右側放置自訂內容，並可透過 `TrailingPlacement="End"` 將列的尾端圖示／範本對齊至列尾（[#186](https://github.com/AIDotNet/TKCode.Arc/issues/186)）。
- `TimePicker` 秒級精度與分欄下拉版面：新增 `Precision`（`Minute` / `Second`）、`SecondStep` 與 `DropDownLayout`（`Auto` / `List` / `Columns`），並支援跨欄鍵盤導覽（[#194](https://github.com/AIDotNet/TKCode.Arc/issues/194)）。
- `DatePicker` 與 `TimePicker` 前綴圖示：`TimePicker.Prefix`（新增）與 `DatePicker.Prefix` 現承載行事曆／時鐘圖示，可替換為其他內容或透過 `Prefix="{x:Null}"` 隱藏（[#195](https://github.com/AIDotNet/TKCode.Arc/issues/195)）。
- `GlassBackdrop.Mode`（`Brush` 或 `Native`）與 `GlassBackdrop.Cache`（`TKCode.Arc.Special`）：`Native` 模式使用 Avalonia 12.2 的 `Visual.BackdropEffect` 為 `GlassCard`、`GlassMenu`、`GlassSegmented` 與 `GlassTabBar` 模糊後方內容，不需再設定 `GlassBackdrop.Source`（[#188](https://github.com/AIDotNet/TKCode.Arc/issues/188)）。
- `Tabs` 瀏覽器風格索引標籤（`TKCode.Arc`）：新增 `Tabs.Variant`（`Pill` 或 `Card`）、可關閉索引標籤（`TabItem.IsClosable`、`Tabs.AreTabsClosable`、`TabCloseRequested`、`CloseTabCommand`）及新增索引標籤按鈕（`Tabs.IsAddButtonVisible`、`TabAddRequested`、`AddTabCommand`）（[#187](https://github.com/AIDotNet/TKCode.Arc/issues/187)）。

### 修正

- `Tooltip`（`TKCode.Arc`）：作為 `arc:Tooltip.Tip` 傳入的控制項現在會繼承觸發項目的 `DataContext`（`ArcContentSwap` 僅對非控制項資料套用 `ContentTemplate`），且提示文字在宿主自訂 `TextBlock` 樣式下也能維持氣泡前景色（[#190](https://github.com/AIDotNet/TKCode.Arc/issues/190)）。
- `WindowCaptionButtons`：在 Windows 上懸停最小化、最大化／還原或關閉按鈕時，不再同時顯示系統提示與 Arc 提示（[#191](https://github.com/AIDotNet/TKCode.Arc/issues/191)）。
- `ArcGlyph`（及 `LucideIcon`）：未明確設定或繼承 `Foreground` 的圖示現在依佈景主題 `Foreground` 權杖繪製，不再不可見或固定為黑色（[#192](https://github.com/AIDotNet/TKCode.Arc/issues/192)）。
- 限高 `ScrollViewer` 中的 `ReorderableList`：拖曳時抬起的列與其陰影改於覆蓋層中繪製，不再被捲動檢視區裁切（[#193](https://github.com/AIDotNet/TKCode.Arc/issues/193)）。
- `ShareSheet`：彈開與收合動畫期間按鈕與面板內容不再出現 1 像素抖動（[#189](https://github.com/AIDotNet/TKCode.Arc/issues/189)）。

## 1.3.1（2026-11-23）

整合 `1.3.1-preview.1`（`Card` 懸停修正 [#174](https://github.com/AIDotNet/TKCode.Arc/issues/174)、`ArcThemeBuilder` `FontFamily` 多載 [#173](https://github.com/AIDotNet/TKCode.Arc/issues/173)）與 `1.3.1-preview.2`（`PdfViewer.Source` 繫結轉換 [#175](https://github.com/AIDotNet/TKCode.Arc/issues/175)）的穩定修補版，並首次發布以下更新：`Slider` / `ElasticSlider` 氣泡顯示控制（[#176](https://github.com/AIDotNet/TKCode.Arc/issues/176)）、`Sidebar` 區段與展開狀態資料繫結（[#177](https://github.com/AIDotNet/TKCode.Arc/issues/177)）、StreamMark 程式碼區塊排版資源（[#178](https://github.com/AIDotNet/TKCode.Arc/issues/178)）、巢狀區塊狀態隔離（[#179](https://github.com/AIDotNet/TKCode.Arc/issues/179)）、`MarkdownStream.ShowCaret`（[#180](https://github.com/AIDotNet/TKCode.Arc/issues/180)），以及以 Avalonia `12.2.0` 為首的相依套件與原生資產升級。沒有移除或重新命名任何公開 API。安裝時不需要 `--prerelease`。各預覽版說明見下方。

### 從 1.3.0 升級

- 把所有 `TKCode.Arc*` 套件設為 `1.3.1`。
- Avalonia 從 `12.1.6` 升級至 `12.2.0`（套件版本範圍 `[12.2.0, 13.0.0)`）。請將應用程式中的 Avalonia 套件同步升級至 `12.2.0` 或更新的 12.x 版本。
- 現有公開 API 無變化，無需修改程式碼。

### 新增

- `Slider.IsBubbleVisible` 與 `ElasticSlider.IsBubbleVisible`（`TKCode.Arc`，預設 `true`）：設為 `false` 可在指標互動與拖曳時隱藏浮動數值氣泡／拖曳標籤（[#176](https://github.com/AIDotNet/TKCode.Arc/issues/176)）。
- `Sidebar.SectionsSource`、`SectionHeaderMember` / `SectionHeaderMemberBinding`、`SectionItemsMember` / `SectionItemsMemberBinding`、`SectionIsCollapsibleMember` / `SectionIsCollapsibleMemberBinding`、`SectionIsExpandedMember` / `SectionIsExpandedMemberBinding`、`SectionIsVisibleMember` / `SectionIsVisibleMemberBinding` 與 `IsExpandedMember` / `IsExpandedMemberBinding`（`TKCode.Arc.Blocks`）：支援直接從檢視模型集合繫結分組導覽及分組／項目的展開狀態，支援透傳 `SidebarSection`、集合更新時保留執行個體，並與 `ItemsSource` 及明確 `Sections` 共存（[#177](https://github.com/AIDotNet/TKCode.Arc/issues/177)）。
- `MarkdownResourceKeys.CodeFontSize`（`"Md.CodeFontSize"`）與 `MarkdownResourceKeys.CodeLineHeight`（`"Md.CodeLineHeight"`），以及 `MarkdownStyle.CodeFontSize` 與 `MarkdownStyle.CodeLineHeight` 的 `init` 設定子（`TKCode.Arc.StreamMark`）：可透過 Avalonia 資源或 `MarkdownResourceAlias` 獨立於內文排版覆寫圍欄程式碼區塊的字級與行高（[#178](https://github.com/AIDotNet/TKCode.Arc/issues/178)）。
- `MarkdownStream.ShowCaret`（`TKCode.Arc.StreamMark`，預設 `true`）：支援於建構時或串流輸出中途從任意執行緒隱藏或切換串流游標，並於變更時立即重繪（[#180](https://github.com/AIDotNet/TKCode.Arc/issues/180)）。

### 變更

- 相依套件與資產升級：
  - Avalonia `12.1.6` → `12.2.0`（套件版本範圍 `[12.2.0, 13.0.0)`）。
  - Mermaider `0.17.0` → `0.18.0`（`TKCode.Arc.StreamMark.Mermaid`）。
  - 範本套件參考（`TKCode.Arc.Templates`）：`Microsoft.Extensions.DependencyInjection` `10.0.14` → `10.0.15`，`Microsoft.NET.Test.Sdk` `18.11.0` → `18.12.0`。
  - .NET SDK 固定版本（`global.json`）：`11.0.100-rc.2.26504.105` → `11.0.100`（正式版）。
  - 原生與瀏覽器資產：PDFium `chromium/8111` → `chromium/8165`（`TKCode.Arc.Pdf.Native`）、pdf.js `6.4.299` → `6.5.438`（`TKCode.Arc.Pdf.Browser`）、miniaudio `0.11.25` → `0.11.26`（`TKCode.Arc.Audio.Native`），以及 RaTeX `ae391d72` → `d49c6fad`（`v0.1.16+`，`TKCode.Arc.StreamMark.RaTeX`）。

### 修正

- `TKCode.Arc.StreamMark`：容器（如引言區塊、提示框、清單與摺疊區）內巢狀的程式碼區塊、圖表區塊、差異區塊與摺疊區塊現在依各自區塊隔離 `BlockStateStore` 鍵值，不再與外層片段索引衝突，避免同層巢狀區塊共用醒目提示、摺疊或圖表轉譯狀態（[#179](https://github.com/AIDotNet/TKCode.Arc/issues/179)）。

## 1.3.1-preview.2（2026-11-23）

修復 [#175](https://github.com/AIDotNet/TKCode.Arc/issues/175) 的修補預覽版。`PdfViewer.Source`（以及 `Pdf.Source`）現在可以繫結路徑或位址（`string`）、`Uri` 或文件的位元組（`byte[]`），繫結到檢視模型的檢視器會開啟文件，並隨檢視模型的變化切換；以前只有 `PdfSource` 能傳給它，檢視器會一直是空的。轉換由新增的 `PdfSourceConverter` 完成；你自己開啟的 `PdfDocument` 仍然交給 `Document`。現有公開 API 沒有變化。安裝時使用 `--version 1.3.1-preview.2`。

## 1.3.1-preview.1（2026-11-21）

修復兩個 issue 的修補預覽版。`Card` 內的輸入框或下拉選單取得指標時，卡片不再重播 hover 上浮動畫（[#174](https://github.com/AIDotNet/TKCode.Arc/issues/174)）；`ArcThemeBuilder` 新增接受 `FontFamily` 的 `BodyFontFamily`、`DisplayFontFamily`、`MonoFontFamily` 與 `FontFamily` 方法，主題指南新增「字型」一節（[#173](https://github.com/AIDotNet/TKCode.Arc/issues/173)）。現有公開 API 沒有變化。安裝時使用 `--version 1.3.1-preview.1`。

## 1.3.0（2026-11-20）

`1.3.0-preview.3` 和 `1.3.0-preview.4` 所有內容的正式版，另加首次發布的變更：重做的 `ModelTraining` 講解元件、新的 `ArmingSwitch`（Special › Loaders），以及內容可以填滿面板的 `Drawer`（[#168](https://github.com/AIDotNet/TKCode.Arc/issues/168)）。各預覽版把 `Markdown` 和 `ChatThread` 背後的串流 Markdown 引擎 StreamMark 移入 TKCode.Arc 存放庫，作為四個套件發布（`TKCode.Arc.StreamMark`、`.StreamMark.TextMate`、`.StreamMark.RaTeX`、`.StreamMark.Mermaid`），以 StreamMark 自己的增量剖析器取代 Markdig，並全面提升串流輸出效能。1.2.0 已發布的套件沒有移除或重新命名任何公開 API。安裝時不需要 `--prerelease`。下面是各預覽版的說明。

### 從 1.2.0 升級

- 把所有 `TKCode.Arc*` 套件設為 `1.3.0`。Avalonia 仍為 12.1.6 或更新的 12.x 版本。
- 使用 `Markdown`、`ChatThread` 或 `TKCode.Arc.Highlighting` 的應用程式不需要修改程式碼。請移除對 `TKCode.StreamMark.*` 的直接參考，或改為對應的 `TKCode.Arc.StreamMark*` 套件（見下方 `1.3.0-preview.3`）；新舊套件包含相同的型別，不能同時使用。
- Arc 不再引入 Markdig。自己使用 Markdig 的應用程式需要自行加入套件參考；註冊了 Markdig 擴充的 StreamMark 外掛改用 `MarkdownProfileBuilder.AddBlockRule` / `AddInlineRule`。
- `ModelTraining` 的外觀和執行方式已改變（見「變更」）。舊的標籤文字和權杖種類仍能編譯，但已標記為 `[Obsolete]`，不再顯示。

### 新增

- `ArmingSwitch`（`TKCode.Arc.Special`，Special › Loaders）：為絕不能誤觸的操作準備的帶保護蓋開關。掀開半透明保護蓋，把鍍鉻撥桿推到指示燈亮起，再按住指示燈 `HoldDuration` 時長即可執行 `ConfirmAction`。提供 `Status` 與 `StatusChanged`、`CoverOpenChanged`、`ArmedChanged` 和 `Confirmed`；`IsAutoSafeEnabled`、`IsLocked`、各狀態的文字，以及 `OpenCover()`、`CloseCover()`、`Arm()` 和 `MakeSafe()`。關上保護蓋或按 Escape 會回到安全狀態；支援減少動態效果。
- `Drawer.IsScrollable`（預設 true）可關閉內文的內建捲動區，讓帶 `*` 列的 `Grid` 等內容取得抽屜剩餘的高度；`Drawer.BodyPadding` 設定內文周圍的間距（#168）。
- `ModelTraining`：用於類別、網路層、資料量、輪數、損失、準確率和目標的屬性，`DefaultStep`、`CurrentStep` 和 `GoToStep(int)`，以及新版面的標籤文字。

### 變更

- `ModelTraining` 已重做：訓練資料和驗證資料兩疊卡片、一個畫在分層底板上的 3-4-4-2 網路（有用的連線會逐漸加強）、類別機率、損失和輪數讀數及損失曲線、驗證評估，以及帶說明文字的五步進度列（批次、前向傳播、反向傳播、輪次、評估）。執行無縫循環；點選某一步會跳到那一步；指標停在資料卡或網路層上會顯示說明並放慢執行。減少動態效果時顯示訓練完成的狀態。內建範例的損失現在從 0.69 降到 0.08。

### 棄用

- `ModelTrainingLabels.PhaseNames`（改用 `Steps`，它會轉送過去），以及新 `ModelTraining` 版面不再顯示的標籤文字和權杖種類。

### 修正

- `Drawer` 的內容會延展到面板高度，帶 `*` 列的 `Grid` 能填滿抽屜，內文較短時操作按鈕位於底部（#168）。
- `TKCode.Arc.StreamMark`：中英文混排的段落在串流輸出時與輸出完成後的斷行位置一致，即使一種字型同時涵蓋兩種文字（例如沒有中文字型的 Linux）。

## 1.3.0-preview.4（2026-11-20）

StreamMark 改用自己的增量 Markdown 剖析器，移除了 Markdig 相依性。它逐行處理完整內容，重複使用已完成的區塊、清單項目和表格列，並能解析稍後抵達的連結與註腳定義，無需從頭讀取整則回覆。`Markdown` 和 `ChatThread` 的串流 API 用法不變。這次更新也合併了介面更新，減少高速串流時語法醒目提示、版面配置與對話框調整大小所需的處理量。

如果外掛在 `1.3.0-preview.3` 使用了 Markdig 擴充介面，可改用 `MarkdownProfileBuilder.AddBlockRule` 和 `AddInlineRule`，分別註冊 `IBlockSyntaxRule` 和 `IInlineSyntaxRule`。一次剖析完整文件時可用 `MarkdownParser.Parse`。

## 1.3.0-preview.3（2026-11-19）

StreamMark 併入 TKCode.Arc 儲存庫，四個套件和 Arc 共用版本號。C# 命名空間仍為 `StreamMark.*`。TextMateSharp 與其語法套件升級至 2.0.5，Mermaider 升級至 0.17.0。

### 移轉現有 StreamMark 參考

只使用 `TKCode.Arc.Markdown` 或 `TKCode.Arc.Highlighting` 的應用程式在升級時會自動取得新相依套件。如果直接參考了舊套件，請依下表替換。新舊套件包含同名型別，加入新套件前請先移除舊參考。

| 舊套件 | 新套件 |
|---|---|
| `TKCode.StreamMark.Core` 和 `TKCode.StreamMark.Avalonia` | `TKCode.Arc.StreamMark` |
| `TKCode.StreamMark.Highlighting.TextMate` | `TKCode.Arc.StreamMark.TextMate` |
| `TKCode.StreamMark.RaTeX` | `TKCode.Arc.StreamMark.RaTeX` |
| `TKCode.StreamMark.Mermaid` | `TKCode.Arc.StreamMark.Mermaid` |

如果 XAML 指定了組件，請把 `assembly=StreamMark.Avalonia` 改成 `assembly=TKCode.Arc.StreamMark`。`TKCode.StreamMark.Theme.AtomUI` 沒有替代套件；可用 `MarkdownResourceAlias` 將 `Md.*` 資源對應至自己的佈景主題。

## 1.2.0（2026-11-19）

`1.2.0-preview.1` 到 `1.2.0-preview.6` 所有內容的正式版，另加兩項首次發行的變更：新套件 `TKCode.Arc.Ribbon`，為命令眾多的桌面應用程式提供 Office 風格的功能區（[#166](https://github.com/AIDotNet/TKCode.Arc/issues/166)），以及 Avalonia 12.1.6。各預覽版帶來了更完善的 `TerminalView` 和架構審查的修正（[#157](https://github.com/AIDotNet/TKCode.Arc/issues/157)）、所有套件的公開 API 追蹤、欄位標籤自訂、`CodeMagicMove`、`CelebrateButton`、`FeedbackMorph` 和 `CodeReview` 區塊，以及以預覽套件形式提供的 3D 引擎和 `Viewport3D`、`ModelViewer`（`TKCode.Arc.Graphics3D*`，其 API 仍為預覽等級）。沒有刪除或重新命名任何公開 API。安裝時不需要 `--prerelease`。下面是各預覽版的說明，包含全部細節和 issue 連結。

### 從 1.1.1 升級

- 把所有 `TKCode.Arc*` 套件設為 `1.2.0`。這些套件需要 Avalonia 12.1.6 或更新的 12.x 版本。
- `TKCode.Arc.Special` 不再引入 StreamMark、Markdig 和 TextMate，`TKCode.Arc.Blocks` 不再引入 TextMate（自 `1.2.0-preview.1` 起）。在區塊或特殊元件中顯示彩色程式碼的應用程式需加入 `TKCode.Arc.Highlighting`，並在 `UseArc(...)` 中呼叫 `UseArcHighlighting()`。

### 變更

- Avalonia 12.1.6（原為 12.1.5）：儲存庫以它建置和測試，各套件要求 `[12.1.6, 13.0.0)`。它帶來了瀏覽器剪貼簿和安全區域的修正，以及原生資源洩漏的修正。

### 新增

- **Ribbon**（新套件 `TKCode.Arc.Ribbon`，`UseArcRibbon()`；issue #166）：`Ribbon` 內含 `RibbonTab`，每個索引標籤內含 `RibbonGroup`，每個群組內含指令。`RibbonButton` 可以 `Large`（圖示在標籤上方，佔滿群組的完整高度）、`Medium`（圖示在標籤旁，每欄三個）或 `Small`（只有圖示）排列圖示與標籤；`RibbonToggleButton` 可保持開啟或關閉（`IsChecked`、`IsCheckedChanged`）；`RibbonDropDownButton` 會開啟一個 Arc `MenuEntry` 列的功能表（可直接放入，或使用 `ItemsSource` / `ItemTemplate`）；`RibbonSplitButton` 以圖示執行其預設動作，並從箭頭部分開啟功能表；`RibbonSeparator` 會開始新的一欄；其他任何控制項都會像中型指令一樣堆疊。提示會以 `Shortcut` 與 `Description` 顯示標籤。
  - 自適應群組：功能區比群組窄時，群組會一次縮小一步（由大變中，接著全部變小，最後整個群組收合成一個按鈕，並以下拉式功能表顯示）。每個指令會停在其 `MinSize`；不會節省空間的步驟會被略過；`ReductionPriority` 較高者先縮小，數值相同的群組會從右側輪流縮小；`CanCollapse="False"` 可讓群組保持展開。版面只取決於寬度。群組可以顯示啟動器按鈕（`IsLauncherVisible`、`LauncherClick`、`LauncherCommand`）。
  - 功能區本身：`SelectedIndex` / `SelectedTab` 搭配 `SelectionChanged`；在索引標籤之間滑動的強調色底線；情境索引標籤（`IsContextual`，以 `IsVisible` 隱藏與顯示）；`LeftContent` / `RightContent` 可放「檔案」功能表或搜尋方塊；`IsMinimized`（結尾的按鈕、Ctrl+F1，或在索引標籤上按兩下）可將功能區收合成只剩索引標籤列，此時點選索引標籤會在彈出視窗中開啟其群組，直到執行某個指令為止。`ItemInvoked` 會回報使用者執行的每一個指令，若來自功能表，則會附上該功能表列。
  - `QuickAccessToolBar`：它自己的小型指令（`Items`），以及依 `QuickAccessKey` 釘選的功能區指令（`Keys`，一個可觀察的清單，用來儲存與還原）。使用者可以從指令的內容功能表（也可按 Shift+F10）或工具列的自訂功能表釘選與取消釘選指令；釘選的副本會執行功能區指令，並同步其圖示與狀態。可將它放在 `ArcWindow` 的標題列中，或放在功能區上方或下方，並與 `Ribbon` 連結。
  - 鍵盤：索引標籤列是一個 Tab 停駐點（方向鍵、Home、End），ArrowDown 進入群組，方向鍵在指令之間移動，Escape 回到索引標籤。內建文字提供 en-US、zh-CN 與 zh-TW。可用於 AOT 與裁剪，且不使用反射。
  - 圖庫：新增「Ribbon」群組，內含七個範例。

## 1.2.0-preview.6（2026-11-19）

本修補預覽版修正一個問題：當模型在前一個仍在載入時被取代，`ModelViewer` 會當機。

### 修復

- 當新的 `Source` 或 `Model` 取代仍在執行中的載入時，`ModelViewer` 不再拋出 `ObjectDisposedException`。先前完成的載入會讀取已被取代動作釋放的來源權杖（`TKCode.Arc.Graphics3D.Controls`，預覽版）。

## 1.2.0-preview.5（2026-11-19）

本預覽版新增四個依 Arc 設計重新打造的元件：`CodeMagicMove`（Special › Type），一個會在程式碼片段的不同版本之間產生動畫的程式碼區塊；`CelebrateButton` 與 `FeedbackMorph`（Special › Loaders），一個彩紙慶祝的成功按鈕，以及一個會變形成表單的回饋按鈕；另有 `CodeReview` 區塊（Blocks › Developer），將拉取要求的審查集中在一張卡片中。

### 新增

- `CelebrateButton`（`TKCode.Arc.Special`，Special › Loaders）：用於里程碑的強調色膠囊按鈕。按下會執行 `Action`；工作執行期間會顯示載入指示器與 `PendingLabel`；成功時，彩紙會從按鈕外框四散飛出，按鈕會被推動一下，文字以 `SuccessLabel` 變成勾號，寬度則以彈簧調整以符合內容；失敗時會顯示 `ErrorLabel`，且不會有彩紙飛出。雙向的 `Status`（`CelebrateButtonStatus`）供外部驅動使用，另有 `StatusChanged`（`CelebrateButtonStatusChangedEventArgs`）、`ResetAfter`（2.4 s）、`Cooldown`（1.2 s）、`ParticleCount`（44，空中同時最多 180 個）、`ConfettiColors`、`Celebrate()` 與 `Reset()`。減少動態效果時只保留文字的交叉淡化；彩紙的循環會在最後一片淡出時停止。
- `FeedbackMorph`（`TKCode.Arc.Special`，Special › Loaders）：一個回饋按鈕，會彈開成一個小型表單（一個問題、五個心情表情、一則備註與一個送出按鈕），送出後收合成感謝膠囊，全部保持在同一個造型中（[ADR 0053](design/decisions/0053-code-and-feedback-design-reference.md)、[規格](design/components/special/loaders/feedback-morph.md)）。`SubmitHandler` 會接收 `FeedbackMorphSubmission`（心情與備註）；送出失敗時，面板會保持開啟，並顯示錯誤與草稿。`Side` 與 `Align` 決定面板往哪個方向展開，`Moods` 取代預設的量表（`FeedbackMood`、`FeedbackMoodCollection`、`FeedbackFace`）；`SelectedMood`、`Message` 與 `IsOpen` 可雙向繫結，另有 `Submitted`、`StateChanged` 與 `SelectionChanged`。
- `CodeMagicMove`（`TKCode.Arc.Special`，Special › Type）：一個在程式碼片段的不同版本之間移動的程式碼區塊。保留不變的文字會滑到新的行與欄，被移除的文字會淡出並向上飄離，新的程式碼則在強調色插入游標後方打字出現，而區塊會隨新的行數調整。有變更的行會帶有一條強調色規則線的色帶，標頭會統計新增與移除的行數，並有步驟圓點；方向鍵與左右拖曳（拖過三分之一即提交，或輕撥即提交，否則倒轉）可以逐步瀏覽 `Steps`（`CodeMagicMoveStep`：`Code`、`Title`、`Description`、`FileName`）。另有 `Value` / `ValueChanged`、`AutoPlay`、`Interval`、`Speed`、`IsPaused`、`Label` 與 `AccentBrush`；顏色來自語法上色套件（`UseArcHighlighting()`、`Language`）。減少動態效果時會立即切換步驟，並讓自動播放保持關閉（ADR 0053）。
- `CodeReview`（`TKCode.Arc.Blocks`，Blocks › Developer）：一張卡片內的拉取要求審查。檔案索引標籤會追蹤未結束的對話與已檢視的內容；語法上色的統一 diff 可以在任一行留下評論（可附上建議的修改）；對話解決後會收合成一行；建議可直接套用到 diff 中；Approve 會連同待送出的評論一起送出審查，然後變成 Approved（Undo 可撤回）。資料型別包括 `CodeReviewPullRequest`、`CodeReviewFile`、`CodeReviewDiffLine`、`CodeReviewThread`、`CodeReviewComment`、`CodeReviewSuggestion`、`CodeReviewPerson`、`CodeReviewSubmission` 與 `CodeReviewLabels`；事件會回報每一個動作。diff 的顏色來自程式庫的上色契約（請安裝 `UseArcHighlighting()`）。設計參考：Arc Code review（[ADR 0053](design/decisions/0053-code-and-feedback-design-reference.md)）。

## 1.2.0-preview.4（2026-11-19）

本預覽版新增欄位標籤的自訂功能，並修正選擇器的在地化、Combobox 的指標互動，以及 Drawer 的間距。ArcGallery 也會將選定的動態效果設定套用到自行設定動態等級的示範（#161）。

### 新增

- `Field.LabelFontWeight` 可設定欄位，或為其欄位所在容器，設定可見標籤的字型粗細。個別欄位的值會覆寫繼承的設定；未設定標籤時則使用主題的粗細（#163）。

### 修復

- 按一下 Combobox 的箭頭會切換清單，並在開啟時讓搜尋輸入框取得焦點（#163）。
- DatePicker、Calendar、DateRangePicker 與 TimePicker 的內建文字改用 Arc 的語言資源。變更語言時會更新既有的控制項，並保留應用程式提供的文字（#165）。
- Drawer 的標題與內容間距會遵循窄版配置，範本的邊界可以用樣式覆寫（#164）。

## 1.2.0-preview.3（2026-11-17）

1.2 的第三個預覽版（1.2.0-preview.2 從未發布）新增一個 3D 引擎及其控制項，作為四個新的預覽套件，與發行版本共用同一個版本號。其他套件的 API 沒有變更：它們以 1.2.0-preview.3 重新發布，並包含 [#162](https://github.com/AIDotNet/TKCode.Arc/issues/162) 的 Terminal 建置修正。

### Graphics3D（預覽套件）

`TKCode.Arc.Graphics3D`、`TKCode.Arc.Graphics3D.WebGpu`、`TKCode.Arc.Graphics3D.Controls` 與 `TKCode.Arc.Graphics3D.Browser` 與其他套件一同發布為預覽版；它們的 API 可能在預覽版之間變更，不設棄用期。

- **`TKCode.Arc.Graphics3D`（新增，預覽版）**：一個不依賴 UI 的 .NET 3D 引擎，命名空間為 `TKCode.Arc.Graphics3D`（[ADR 0051](design/decisions/0051-graphics3d-package.md)、[架構](design/architecture/graphics3d.md)）。場景圖（`Scene`、`Object3D`、`Mesh`、`InstancedMesh`、`SkinnedMesh`、`Line`、`Points`、`Sprite`）、幾何與曲線、節點式材質（`BasicMaterial`、`LambertMaterial`、`PhongMaterial`、`ToonMaterial`、`StandardMaterial`、`PhysicalMaterial`、`NodeMaterial`；圖形以 `Shading.Sl` 建立）、附陰影貼圖的光源、來自 HDR 全景圖的影像式照明，以及 glTF 材質層（清漆層、布料光澤、高光、透射與體積、虹彩、非等向性）。後製處理包括環境光遮蔽、景深、輪廓、泛光、暈影、調色、FXAA，以及由著色器節點建立的全螢幕通道（`PostPass`）；另有色調對映、霧、動畫（`AnimationMixer`）、glTF 2.0 載入（`GltfLoader`），內建 PNG、JPEG、Radiance HDR 與 KTX2 解碼器（Basis Universal ETC1S 與 UASTC，解碼為 RGBA），以受管理程式碼解壓縮 Draco 與 meshopt（`DracoDecoder`、`MeshoptDecoder`、`Ktx2Decoder`），以及材質、光源與相機屬性的動畫（`KHR_animation_pointer`）。此外還有以 BVH 進行的光線投射（`Raycaster`）、`OrbitControls`、輔助物件，以及選用的繪製執行緒（`ThreadedGraphicsDevice`：呼叫端執行緒記錄每個影格，由擁有內容的執行緒播放）。轉譯器建立在類 WebGPU 的硬體介面上，並提供 OpenGL ES 3.0 / OpenGL 3.3 後端。它不受棄用規則涵蓋，其 API 可能在預覽版之間變更。
- **`TKCode.Arc.Graphics3D.WebGpu`（新增，預覽版）**：`WgpuDevice`，一個建立在 [wgpu-native](https://github.com/gfx-rs/wgpu-native)（Metal、Vulkan、Direct3D 12）之上的 `GraphicsDevice`，支援計算著色器（[架構，第 12 節](design/architecture/graphics3d.md)）。原生程式庫不在套件中：請將 `libwgpu_native`（v29）的路徑傳給 `WgpuDevice.Create`。它使用相同的著色器文字，繪出與 OpenGL 裝置相同的畫面。已在 macOS（Metal）上離屏驗證，並在 Linux 容器中（Mesa 軟體點陣化器上的 Vulkan）驗證；在視窗中則透過 `Viewport3D.DeviceFactory` 顯示（讀回為點陣圖），已在 macOS（Metal）與 Windows（Vulkan，NVIDIA 顯示卡）上試過。在 wgpu 的 OpenGL ES 後端上，多重取樣目標與通道內的視埠變更會顯示錯誤，而 Direct3D 12 尚未執行過。
- **`TKCode.Arc.Graphics3D` 硬體介面，為此新增**：`ShaderLanguage.Glsl450`、`BufferUsage.Storage`、`DeviceCapabilities.ComputeShaders` / `MaxComputeWorkGroupSize` / `MaxComputeWorkGroups` / `MaxStorageBuffers`、`GraphicsDevice.CreateComputeProgram` / `SetStorageBuffer` / `DispatchCompute` / `ReadBuffer`（在 OpenGL 裝置上會拋出 `NotSupportedException`，因為它沒有計算階段）、`GraphicsDevice.SupportsVertexFormat`，以及 `GpuCompute`，它會在 GPU 上對陣列執行 GLSL 核心（緩衝區輸入、緩衝區輸出）。
- **`TKCode.Arc.Graphics3D.Controls`（新增，預覽版）**：`Viewport3D` 會在 Avalonia 的組合樹中繪製場景，並依需求重新轉譯；`ModelViewer` 則以工作室燈光、地面陰影、軌道控制、自動旋轉與重設按鈕顯示 glTF 檔案或任何物件。以 `UseArcGraphics3D()` 註冊它們。在 macOS 上，它可在 Avalonia 預設的 Metal 轉譯器下運作（使用它自己的 OpenGL 內容，畫面以 IOSurface 交給系統）；其他平台則使用 `OpenGlControlBase`。當兩者都不可用時（軟體轉譯），它會退回到自己的離屏內容與點陣圖；`Viewport3D.Presentation` 會顯示目前使用哪一種方式。`UseRenderThread` 會在視埠擁有其內容的情況下，把繪製移到繪製執行緒；`DeviceFactory` 則讓它以應用程式選擇的裝置（例如 WebGPU 後端）繪製，並讀回為點陣圖。`ModelViewer` 的內建文字提供 en-US、zh-CN 與 zh-TW；其 `Source` 可接受檔案路徑、`avares://` 資源或 `http(s)://` 位址。
  已在 macOS、Windows（一台搭載 NVIDIA 顯示卡的機器：ANGLE / Direct3D 11、軟體模式、驅動程式透過 WGL 提供的 OpenGL，以及 Vulkan 上的 WebGPU）與 Linux（X11 搭配 Mesa 的軟體 OpenGL，在容器中）上驗證；真正的 Linux 顯示卡驅動程式、Wayland 與其他 Windows 顯示硬體尚未測試。
- **`TKCode.Arc.Graphics3D.Browser`（新增，預覽版）**：瀏覽器（WebAssembly）中的 `Viewport3D` 與 `ModelViewer`。Avalonia.Browser 既不共用其 WebGL 內容，也不共用紋理，而且 `OpenGlControlBase` 在那裡永遠無法啟動，因此視埠會在它自己的 WebGL 2 內容中、於一個從不顯示的畫布上繪製，並將畫面以點陣圖呈現（`Viewport3D.Presentation` 讀取 `Bitmap`）：每個繪製的影格都要讀回一次。瀏覽器應用程式需要參考此套件，並在 `UseArc(...)` 中加入 `UseArcGraphics3DBrowser()`；其專案檔不需要其他設定。若沒有此套件，`RendererError` 會說明缺少什麼。僅在無頭 Chromium 中以軟體 WebGL 驗證；真實的顯示硬體、Firefox 與 Safari 尚未測試。
- `TKCode.Arc.Graphics3D`：OpenGL 後端為它所呼叫的每一種原生簽章形狀宣告了委派（`GlSignatures`）。WebAssembly 建置需要它們來製作直譯器到原生的跳板；沒有它們，第一次 `glClearColor` 就會使程式在瀏覽器中終止。`GlDevice` 在 WebGL 2 下會從 WebGL 自己的擴充功能名稱回報 ETC2、S3TC 與 ASTC 支援（WebGL 2 不強制要求 ETC2）。

## 1.2.0-preview.1（2026-11-17）

1.2 的第一個預覽版：架構審查（[#157](https://github.com/AIDotNet/TKCode.Arc/issues/157)）的修正，以及功能更豐富的 `TerminalView`。

- **Terminal。** `TerminalView` 會繪製終端機核心已擷取的其餘內容：粗體與斜體字型、每一種底線樣式、字形叢集與表情符號、框線繪製與 Powerline 字符，以及閃爍的游標（[#139](https://github.com/AIDotNet/TKCode.Arc/issues/139)–[#143](https://github.com/AIDotNet/TKCode.Arc/issues/143)）。主機可以加入自己的繪製與字符。
- **相依性。** `TKCode.Arc.Special` 不再引入 StreamMark、Markdig 或 TextMate，`TKCode.Arc.Blocks` 也不再引入 TextMate。若要保留彩色程式碼，請自行呼叫 `UseArcHighlighting()`。
- **後端。** 音訊、影片與 PDF 後端可以從 `UseArc(...)` 啟用，而控制項會跟隨晚到的後端，例如瀏覽器的 `UseAsync()`。
- **新的輔助工具。** 字型可以從 `UseArc(...)` 註冊；Core 新增 `ArcColor` 與 `ArcFormatting.Bytes`。
- **公開 API 有追蹤。** 每個套件的公開 API 現在都列在 `PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt` 中，並在建置時檢查。

沒有任何東西被移除，也沒有簽章變更。有些預設值確實改變了：
- `UseArcSpecial()` / `UseArcBlocks()` 不再啟用語法上色；
- `TerminalView` 的外觀不同，其預設字型以 Geist Mono 開頭。

兩者請見「變更」。使用 `--version 1.2.0-preview.1`（或 `--prerelease`）安裝。

### 新增

- `ArcColor`（Core：`Lerp`、`LerpOklab`、`WithOpacity`）與 `ArcFormatting.Bytes`（「512 B」、「19 KB」、「2.4 MB」、「1.5 GB」）。這些是控制項過去各自撰寫的共用輔助工具（[#148](https://github.com/AIDotNet/TKCode.Arc/issues/148)）。活動元件的位元組大小現在來自 `ArcFormatting.Bytes`，它也會顯示 GB；先前超過 1 GB 的大小會以 MB 顯示。
- `UseArcFonts()` 與 `UseArcPixelFonts()`（TKCode.Arc.Fonts）可從 `UseArc(...)` 註冊 Geist、Geist Mono 與像素字型，效果等同 `WithArcFonts()` / `WithArcPixelFonts()`；同時呼叫兩者也無妨。TKCode.Arc.Fonts 現在參考 TKCode.Arc.Foundation（[#151](https://github.com/AIDotNet/TKCode.Arc/issues/151)）。
- **後端會跟隨晚到的項目**（[#149](https://github.com/AIDotNet/TKCode.Arc/issues/149)）：
  - `ArcAudio.BackendChanged` 與 `ArcPdf.BackendChanged` 加入 `ArcVideo.BackendChanged` 的行列。三者每次變更只會引發一次，再次設定同一個後端則不會引發任何事件。
  - `VideoPlayer` 與 `MediaPlayer` 在程序後端變更時會替換其播放器，例如瀏覽器的 `UseAsync()` 在它們建立之後才完成。`MediaPlayer` 只在未設定 `AudioBackend` 時才會這樣做。
  - `PdfViewer` 與附加的 `Pdf.Source`，在來源因 `BackendUnavailable` 失敗時會重新開啟該來源。
- **平台後端的 `UseArc(...)` 項目**（[#149](https://github.com/AIDotNet/TKCode.Arc/issues/149)、[#151](https://github.com/AIDotNet/TKCode.Arc/issues/151)）：
  - `UseArcAudioNative()`、`UseArcAudioBrowser()`、`UseArcVideoNative()`、`UseArcVideoBrowser()`、`UseArcPdfNative()` 與 `UseArcPdfBrowser(assetsUrl)` 會在應用程式啟動時啟用後端，並出現在 `ArcRuntime.Packages` 中。
  - Video 與 Pdf 的項目也會啟用 `UseArcVideo()` / `UseArcPdf()`。
  - 瀏覽器的項目會直接開始載入，不需等待；後端到達時，控制項會自行切換過去。
  - 靜態的 `Use()` / `UseAsync()` 方法維持不變。
  - `TKCode.Arc.Audio.Native` 與 `TKCode.Arc.Audio.Browser` 現在為此參考 `TKCode.Arc.Foundation`。
- **`TKCode.Arc.Terminal`，文字**（[#139](https://github.com/AIDotNet/TKCode.Arc/issues/139)）：SGR 1 與 3 會使用字族的粗體、斜體與粗斜體字型繪製；若字族沒有，則使用合成的字型；後備字型也會以相同的樣式要求。`TerminalView` 新增的屬性有：`FontWeight`、`BoldFontWeight`（預設 `Bold`；低於 `SemiBold` 時不加粗）、`LineHeight`（預設 1）、`BoldIsBright`（預設 `false`），以及 `TextBlink`（預設 `true`：SGR 5 與 6 的文字在畫面上時會閃爍）。
- **`TKCode.Arc.Terminal`，裝飾**（[#140](https://github.com/AIDotNet/TKCode.Arc/issues/140)）：單線、雙線、波浪、點狀與虛線底線，顏色為 SGR 58 色或前景色；另有刪除線與上劃線。`CellMetrics` 新增 `UnderlinePosition`、`StrikethroughPosition`、`StrikethroughThickness` 與 `BoxThickness`，皆為僅初始化屬性，因此其建構函式不變。`TerminalView.HoveredLink` 與 `LinkForeground` 會為指標下的連結加上底線；若文字本來就有底線，則改用雙線。
- **`TKCode.Arc.Terminal`，字形叢集**（[#141](https://github.com/AIDotNet/TKCode.Arc/issues/141)）：組合標記、ZWJ 序列、國旗、膚色與鍵帽會以 HarfBuzz 塑形，並保持在格線上。VS15 與 VS16 會選擇文字或表情符號的呈現方式。表情符號會從平台的彩色表情符號字型繪製，或從 `EmojiFontFamily` 取得，並縮放以符合其儲存格。ASCII 文字不做塑形。
- **`TKCode.Arc.Terminal`，自訂字形**（[#142](https://github.com/AIDotNet/TKCode.Arc/issues/142)）：框線繪製、區塊元素、陰影、點字與 Powerline 分隔符號，由視圖以整數的裝置像素繪製，因此無論使用哪種字型，線條都能在儲存格之間銜接。`CustomGlyphs`（預設 `true`）可關閉此功能。`TerminalBuiltInGlyphs` 為公開。
- **`TKCode.Arc.Terminal`，游標與對比**（[#143](https://github.com/AIDotNet/TKCode.Arc/issues/143)）：
  - `CursorBlink`（預設 `Program`：程式要求時游標才會閃爍）與 `CursorBlinkInterval`（600 ms）。游標只在視圖具有焦點時閃爍，輸入或新輸出會再次顯示它。
  - `UnfocusedCursorStyle`（`Hollow`、`None` 或 `Same`）與 `CursorBarWidth`（以 DIP 為單位）。
  - `CursorTextColor`；若游標會在儲存格的背景上消失，則改用儲存格的前景色。
  - 位於寬字元上的游標會涵蓋其兩個儲存格。
  - `MinimumContrastRatio`（預設 1，即關閉；VS Code 使用 4.5）會調整低於此比率的文字。框線繪製、區塊、點字、Powerline、表情符號與不可見的儲存格不做調整。
- **`TKCode.Arc.Terminal`，擴充點**：
  - `TerminalView.Layers` 接受 `ITerminalRenderLayer`，可繪製在文字下方、文字上方，或游標上方（`TerminalLayerPlacement`）。可用於選取範圍、搜尋反白或命令標記。它們會取得 `TerminalRenderContext`，其中提供儲存格邊界，以及視圖用於每個儲存格的顏色。
  - `TerminalView.GlyphProviders` 接受 `ITerminalGlyphProvider`，可將您選擇的碼位（圖示集、更多符號範圍）繪製為 `TerminalGlyph` 形狀，並優先於內建字形。
  - `TerminalView.CellBounds` 與 `CellAt` 可在儲存格與 DIP 座標之間轉換。
  - `TerminalColorMath` 提供 WCAG 亮度與對比的計算、混色以及對比調整。

### 變更

- `TerminalView` 的淡色文字（SGR 2）現在會朝儲存格背景混合一半。先前是加深，導致它在淺色主題上比一般文字更暗。
- 會改變終端機外觀的 `TerminalView` 預設值。若要還原先前的外觀：
  - 設定 `UnfocusedCursorStyle="Same"`，讓視圖沒有焦點時不再繪製空心游標；
  - 設定 `CursorBlink="Never"` 與 `TextBlink="False"`，停止閃爍；
  - 設定 `CustomGlyphs="False"`，讓框線繪製與區塊字元改回使用字型提供的字形。
- 當應用程式以 `WithArcFonts()` 或 `UseArcFonts()` 註冊 Arc 的程式碼字型時，`TerminalView` 的預設 `FontFamily` 會以 Geist Mono（`fonts:GeistMono#Geist Mono`）開頭；否則與先前的清單相同（[#150](https://github.com/AIDotNet/TKCode.Arc/issues/150)）。若要保留舊的外觀，請設定 `FontFamily`。
- `ArcPdfNative.Use()` 在持有其鎖時不再等待 PDFium 啟動。第二個呼叫者會等待同一次啟動；三個原生套件現在共用同一種在 `runtimes/<rid>/native` 下尋找程式庫的方式（[#149](https://github.com/AIDotNet/TKCode.Arc/issues/149)）。
- **相依性**（[#147](https://github.com/AIDotNet/TKCode.Arc/issues/147)）：`TKCode.Arc.Special` 不再相依於 `TKCode.Arc.Markdown` 或 `TKCode.Arc.Highlighting`，`TKCode.Arc.Blocks` 也不再相依於 `TKCode.Arc.Highlighting`。使用 Special 的應用程式不再帶入 StreamMark、Markdig 或 TextMate；使用 Blocks 的應用程式也不再帶入 TextMate。顯示程式碼的 Special 元件（AskYourData、CodeSuggestion、DesignToCode、InstallSnippet），以及 AI 與支援區塊，會透過與 `CodeBlock` 相同的上色器來上色，該上色器由 `UseArcHighlighting()` 安裝。**若要保留彩色程式碼**，請加入 `TKCode.Arc.Highlighting`，並在 `UseArc(...)` 中呼叫 `UseArcHighlighting()`：`UseArcSpecial()` 與 `UseArcBlocks()` 不再啟用它，沒有它時該程式碼會顯示為純文字。`UseArcBlocks()` 仍會啟用 `UseArcMarkdown()`。

## 1.1.1（2026-11-17）

這是 `1.1.1-preview.1` 到 `1.1.1-preview.5` 所出貨內容的穩定版，另外加上一項首次隨此版本出貨的變更：Markdown 與程式碼上色離開主套件（[#132](https://github.com/AIDotNet/TKCode.Arc/issues/132)，ADR 0050）。`TKCode.Arc` 不再相依於 StreamMark、Markdig、TextMateSharp、它們的文法檔，或原生 Oniguruma 程式庫；在一個完全不使用它們的裁剪應用程式中，這些約佔 8.5 MiB。**這是 1.x 之內的破壞性變更**，是刻意為之（見「從 1.1.0 升級」）；除此之外沒有移除任何東西，不再適用的成員仍保留為 `[Obsolete]`（見「棄用」）。預覽版也帶來 `MonthCalendar`、`SlideToConfirm`、`WindowRange` 與 `CursorTrailDraw`、左側的欄位標籤、Arc 行動版文字欄位的長按編輯功能表、iOS 與 Android 上的 `TerminalView`，以及重新打造的 `KeycapKeyboard`、`PrizeWheel`、`BranchGraph`、`SandText`、`SplitBar` 與 `TocProgress`。請不加 `--prerelease` 安裝。各預覽版的說明（含所有細節與議題連結）列在下方。

### 從 1.1.0 升級

- **Markdown 與上色（破壞性）**：`Markdown`、`MarkdownHighlightPlugin`、`ChatThread` 與 `ChatComposer`（以及它們的權杖）已移到新的 `TKCode.Arc.Markdown` 組件中。它們的名稱、`TKCode.Arc` 命名空間、`arc:` XAML 命名空間、屬性、事件與權杖名稱都沒有變，但以先前 `TKCode.Arc` 建置的程式碼必須重新建置。若沒有 `UseArcHighlighting()`，`CodeBlock`、`RichTextEditor` 的程式碼區塊以及 Markdown 的圍欄程式碼都會顯示為純文字。
  - 使用 `Markdown`、`ChatThread` 或 `ChatComposer` 的應用程式：加入 `TKCode.Arc.Markdown`，並呼叫 `UseArcMarkdown()`。
  - 想要在 `CodeBlock`、富文字編輯器或 Markdown 中看到彩色程式碼的應用程式：加入 `TKCode.Arc.Highlighting`，並呼叫 `UseArcHighlighting()`。
  - 使用 `TKCode.Arc.Blocks`、`TKCode.Arc.Special` 或 `TKCode.Arc.A2UI` 的應用程式不需要修改：這些套件相依於兩個新套件，而 `UseArcBlocks()`、`UseArcSpecial()` 與 `UseArcA2UI()` 會啟用它們。

  ```csharp
  AppBuilder.Configure<App>()
      .UsePlatformDetect()
      .UseArc(arc => arc.UseArcControls()
                        .UseArcMarkdown()        // Markdown, ChatThread, ChatComposer
                        .UseArcHighlighting());  // colored code
  ```

- **套件**：`TKCode.Arc.Markdown` 與 `TKCode.Arc.Highlighting` 是 NuGet 上的新套件。所有套件仍以同一個版本發布，請保持版本一致。
- **區塊目錄**：群組依循 uiarc.dev 的群組。新增 Agents 群組，整頁區塊移到 Screens 群組（`BlockCatalog.ScreenGroups`），因此依群組代碼篩選 `BlockCatalog.Blocks` 的程式碼可能需要新的代碼。類別名稱、命名空間與套件皆未變更。
- **外觀與行為變更**：`KeycapKeyboard` 現在是一個帶有文字區域的打字鍵盤（`ShowsText="False"` 可將其隱藏）；`PrizeWheel` 會顯示獎勵面板（若只要轉盤，請設定 `IsPanelVisible="False"`），並以輕撥或按住來轉動，不再點擊盤面即轉動；`BranchGraph` 是合併策略預覽；`SandText` 是一個落沙標題，會填滿其寬度；`SplitBar` 與 `TocProgress` 依其 Arc 設計呈現（`TocProgress` 顯示剩餘分鐘數；`ShowsTimeLeft="False"` 可改回百分比）。
- **Arc 行動版語言**：`TKCode.Arc.Mobile` 現在有語言目錄（`TextEditMenuLangResourceKind`，en-US、zh-CN、zh-TW）。啟用 `UseArcMobile()` 並在 `UseLanguages` 中列出其他語言的應用程式，會在啟動時收到列出缺少文字的錯誤；在該套件出貨該語言之前，請只使用這三種語言。
- **已棄用的成員**仍可使用；方便時請改用新名稱（見「棄用」）。

### 新增

- **`TKCode.Arc.Markdown`**（新套件）：`Markdown`、`MarkdownHighlightPlugin`、`ChatThread` 與 `ChatComposer`，連同其權杖與主題，從 `TKCode.Arc` 移至此處。以 `UseArcMarkdown()` 註冊。它相依於 StreamMark，而非 TextMate。
- **`TKCode.Arc.Highlighting`**（新套件）：`CodeBlock`、`RichTextEditor` 程式碼區塊以及 Markdown 圍欄程式碼的 TextMate 上色，使用 Arc 的角色色盤，與先前相同。以 `UseArcHighlighting()` 註冊。MSBuild 屬性 `ArcHighlightLanguages` 只保留修剪發佈所列的文法，例如 `<ArcHighlightLanguages>csharp;json;xml</ArcHighlightLanguages>`；未知名稱會發出警告（ARCH001）。使用 `csharp;json` 時，文法組件從 6.7 MB 縮小到 0.7 MB。它適用於 ILLink 會裁剪的地方（PublishTrimmed、WebAssembly），不適用於 Native AOT。
- **`TKCode.Arc`**：獨立欄位上的 `LabelPlacement` 與 `LabelWidth`，以及繼承的附加屬性 `Field.LabelPlacement` / `Field.LabelWidth`，可把標籤放在輸入框外框左側的一欄中（[#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)）；`ArcWindow`、`TitleBar` 與 `WindowCaptionButtons` 上的 `UnavailableCaptionButtons="Hide"` 會隱藏視窗無法使用的標題列按鈕（[#130](https://github.com/AIDotNet/TKCode.Arc/issues/130)）；`TitleBar` 新增 `ShowMinimizeButton`、`ShowMaximizeButton` 與 `ShowCloseButton`；另有 `UserMenu.StatusLabel`、`ThemeLabel`、`SignOutLabel` 與 `SigningOutLabel`，以及 `ColorPicker.TriggerChipPart`、`TriggerNamePart` 與 `TriggerHexPart`。
- **`TKCode.Arc.Blocks`**：`MonthCalendar`（Screens › Calendars），一個以月為中心的行事曆應用程式畫面；`BlockCatalog.ScreenGroups` 與 `Agents` 群組。
- **`TKCode.Arc.Special`**：`SlideToConfirm`（Loaders），一個拖到盡頭即可確認動作的滑桿；`WindowRange`（Sliders），一個疊在即時區域圖上、可移動的視窗；`CursorTrailDraw`（Cursor），一塊素描白板；以及重新打造的 `KeycapKeyboard`、`PrizeWheel`、`BranchGraph`、`SandText`、`SplitBar` 與 `TocProgress` 的新成員。
- **`TKCode.Arc.Mobile`**：`TextEditMenu`，即 `TextField`、`Searchbar` 與任何 `TextBox` 的長按編輯功能表（剪下、複製、貼上、全選）（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。
- **`TKCode.Arc.Terminal`**：為 Android（arm64、x64、arm；API 29 及更新版本）與 iOS 提供 libghostty-vt，使 `TerminalView` 能在手機上執行，無論是否使用 NativeAOT（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。
- **圖庫**（[AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)）：每個新元件都有英文、簡體中文與繁體中文的文件與示範。

### 變更

- **破壞性：** `Markdown`、`MarkdownToken`、`MarkdownHighlightPlugin`、`ChatThread`、`ChatThreadToken`、`ChatComposer` 與 `ChatComposerToken` 位於 `TKCode.Arc.Markdown` 組件中，而上色需要 `TKCode.Arc.Highlighting`（見「從 1.1.0 升級」）。在建立 `CodeBlock` 之後才啟用的上色器，會在它下一次變更時為其上色。
- `TKCode.Arc.Blocks`、`TKCode.Arc.Special` 與 `TKCode.Arc.A2UI` 相依於兩個新套件，因此外觀與行為和先前相同。
- `KeycapKeyboard`、`PrizeWheel`、`BranchGraph`、`SandText`、`SplitBar` 與 `TocProgress` 依其 Arc 設計重新打造；Blocks 目錄的群組與原始碼資料夾則依 uiarc.dev 的側欄（詳見 `1.1.1-preview.1`）。

### 修復

- `TextField` 與 `Searchbar`（`TKCode.Arc.Mobile`）沒有長按功能表，因此在手機上無法貼上（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。
- `TerminalView` 在 Android 上：預設字型清單會落到 monospace，且儲存格度量會跟隨螢幕縮放（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。
- `DataGrid`：篩選列的邊欄會在執行階段切換淺色與深色時跟著變化（[#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)）。
- `ExpandableCard` 的陰影不再在卡片邊緣被截斷（[#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)）。
- `UserMenu` 會跟隨應用程式的語言（[#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)）。
- `ColorPicker`：空白標籤不再保留空白行，且變形的標題會收合回實際的觸發器。
- Android 上的影片（`TKCode.Arc.Video.Native`）：平台拋出的 Java 例外會讓播放器進入 `Failed`，而不是關閉應用程式。
- 圖表：比工具提示更窄的 `LineChart` 不再拋出例外；`Card` 中的 `DonutChart` 與 `BarChart` 不再裁切其大數字。

### 棄用

沒有任何東西被移除。以下每一項都會繼續運作、標示為 `[Obsolete]`，並至少保留兩個穩定版本；只能在新的主版本中刪除。

- **`SandText.Trigger`**：請改用 `IsDigEnabled`。
- **`SandText.Drift`、`Duration`、`Distance` 與 `MaxGrains`**：不再改變任何東西；請改用 `DigRadius` 與 `GrainSize`。
- **`BranchGraph.IsNewestFirst`**：不再有作用，最新的提交一律在頂端。請將其移除。
- **`BranchGraphLabels.Ready`、`Drawing`、`Paused`、`Done`、`Speed`、`ReadyCaption`、`FirstCaption`、`CommitCaption`、`BranchCaption`、`MergeCaption`、`TagCaption` 與 `DoneCaption`**：不再顯示；請改用 `BeforeSummary`、`MergeSummary`、`RebaseSummary` 與 `SquashSummary`。

### 已知限制

- `TKCode.Arc.Mobile.iOS`（Avalonia 文字方塊的 iOS 編輯動作）尚未上架 NuGet，因為 CI 不會封裝 iOS 專案；目前請直接參考該專案。

## 1.1.1-preview.5（2026-11-16）

行動版文字欄位現在有長按編輯功能表：`TKCode.Arc.Mobile` 的 `TextField` 與 `Searchbar` 提供剪下、複製、貼上與全選，因此在手機上可以貼上文字（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。`TKCode.Arc.Terminal` 現在可在 iOS 與 Android 上執行（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。沒有任何東西被移除，既有成員的 API 也沒有變更。請使用 `--version 1.1.1-preview.5`（或 `--prerelease`）安裝。

### 新增

- `TextEditMenu`（`TKCode.Arc.Mobile`）：文字欄位的長按編輯功能表，在文字上方顯示一列剪下、複製、貼上與全選（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。它衍生自 Avalonia 的 `PopupFlyoutBase`，因此將它設為任何 `TextBox` 的 `ContextFlyout`，即可為該欄位提供此功能表。它只顯示適用的動作（沒有選取內容或在密碼方塊中時不顯示剪下或複製；唯讀時不顯示剪下或貼上；全部選取後不顯示全選）。開啟時不取得焦點，以便軟體鍵盤保持顯示；點選外部、開始輸入或欄位失去焦點時會關閉。其文字來自新的 `TextEditMenuLangResourceKind` 目錄（en-US、zh-CN、zh-TW），其幾何由 `TextEditMenuToken` 決定。`TextEditMenu.Platform`（一個 `ITextEditMenuPlatform`）可讓平台套件以系統自己的編輯功能表取代它。
- `TKCode.Arc.Terminal` 內含 Android（arm64、x64、arm；API 29 及更新版本）與 iOS（裝置與模擬器使用的動態 `ghostty-vt.xcframework`）的 libghostty-vt，因此 `TerminalView` 可在手機上執行，無論是否使用 NativeAOT（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。不需要建置目標：NuGet 會為 Android RID 選取 `runtimes/android-*`，而 iOS SDK 會從套件嵌入 xcframework。
- `TKCode.Arc.Mobile.iOS`（新專案，`net10.0-ios` 與 `net11.0-ios`；在此預覽版中未上架 NuGet，因為 CI 尚不封裝 iOS 專案，目前請直接參考該專案）：為 Avalonia 文字方塊提供 iOS 編輯動作（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。Avalonia.iOS 12.1.5 未實作 `cut:`、`copy:`、`paste:` 與 `selectAll:`，因此鍵盤的「從…貼上」建議沒有任何作用。請將應用程式委派改為衍生自 `ArcAppDelegate<App>`（取代 `AvaloniaAppDelegate<App>`），這些動作即可送達取得焦點的 `TextBox`，建議也會正常貼上；在 iOS 16 及更新版本上，對 `TextField` 長按會在文字上方開啟系統編輯功能表。貼上會在系統的貼上動作中讀取剪貼簿，因此 iOS 不會詢問「允許貼上？」。若應用程式保留自己的委派基底類別，請將這些動作轉送給 `ArcIosTextEditing`。Android 不需要此套件：Avalonia.Android 已處理鍵盤的貼上，而 Arc 功能表會在該平台顯示。

### 修復

- `TextField` 與 `Searchbar`（`TKCode.Arc.Mobile`）沒有長按功能表，因此在手機上無法貼上（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。Avalonia 的 `TextBox` 會在長按與選取把手時顯示其 `ContextFlyout`，但主題沒有設定任何內容。現在它會設定一個 `TextEditMenu`；長按會在手指位置於欄位上方開啟它，即使使用者尚未在該欄位輸入過文字也是如此。您在欄位上設定的 `ContextFlyout` 或 `ContextMenu` 仍會取代它。
- `TerminalView` 在 Android 上：未知的字族會解析為 Roboto 而非未命中，因此預設字族清單停在「Menlo」；被替換的字型現在視為未命中，清單會落到 monospace。儲存格度量會在附加時與縮放改變時重新計算（手機在第一次量測後才回報縮放，這使得格線停在 1x）（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。

### 遷移

- `TKCode.Arc.Mobile` 現在有語言目錄 `TextEditMenuLangResourceKind`，內含 en-US、zh-CN 與 zh-TW 文字。啟用 `UseArcMobile()` 並在 `UseLanguages` 中列出其他語言的應用程式，會在啟動時收到列出缺少文字的錯誤，其他 Arc 套件的目錄也是如此；在該套件出貨該語言之前，請只使用這三種語言。

## 1.1.1-preview.4（2026-11-16）

獨立的 Arc 欄位現在可將標籤放在左側：欄位上的 `LabelPlacement="Left"` 與 `LabelWidth`，或容器上的 `arc:Field.LabelPlacement` / `arc:Field.LabelWidth`（[#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)）。沒有任何東西被移除，預設值（標籤在上方）維持不變。請使用 `--version 1.1.1-preview.4`（或 `--prerelease`）安裝。

### 新增

- `Field.LabelPlacement` 與 `Field.LabelWidth`（`TKCode.Arc`）：繼承的附加屬性，也以 `LabelPlacement` / `LabelWidth` 的形式公開於 `Field`、`Input`、`Textarea`、`PasswordField`、`PasswordStrength`、`SearchField`、`NumberField`、`MoneyInput`、`PhoneInput`、各種選擇器（`DatePicker`、`DateRangePicker`、`TimePicker`）、`TagInput`、`Select`、`Combobox`、`MultiSelect`、`TreeSelect`、`Cascader` 與 `MorphSelect` 上（[#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)）。設為 `Left` 時，標籤會位於外框左側的一欄中，垂直置中於欄位 `Size`（36、44 或 50 px）的外框高度；說明與錯誤列仍在外框下方。`LabelWidth` 固定該欄的寬度；`NaN`（預設）會讓設定位置（或寬度，或 `Grid.IsSharedSizeScope`）的元素下方每個欄位都使用同一欄寬，寬度為其中最寬標籤的寬度，上限為 240 px（`Form` 的 `AutoLabelMaxWidth`），超過後標籤會換行。位於 `FormItem` 中的欄位仍會把標籤交給該項目處理，而 `FormItem` 現在也會跟隨繼承而來的 `Field.LabelPlacement="Left"`。位於其他控制項範本中的欄位會忽略繼承的值，而 `ColorPicker` 會把標籤保留在上方。

## 1.1.1-preview.3（2026-11-16）

`DataGrid`（`TKCode.Arc.AdvancedCharts`）的修正：篩選列的邊欄現在會在執行階段切換淺色與深色時跟著變化（[#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)）。沒有新增或移除任何東西，API 也沒有變更。請使用 `--version 1.1.1-preview.3`（或 `--prerelease`）安裝。

### 修復

- `DataGrid`：篩選列的邊欄儲存格（位於全選方塊下方，清除篩選按鈕所在處）在執行階段切換淺色與深色後，於沒有任何篩選生效時仍保留先前主題的表面顏色（[#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)）。邊欄會自行繪製背景，而清除按鈕隱藏時，沒有任何東西要求它重新繪製。現在色盤變更時會重新繪製它，標題、篩選與總計列也會各自重新繪製自己的表面。

## 1.1.1-preview.2（2026-11-15）

新元件：`SlideToConfirm`（`TKCode.Arc.Special`，Special › Loaders），一個拖到盡頭即可確認動作的滑桿。`ArcWindow`、`TitleBar` 與 `WindowCaptionButtons` 可用 `UnavailableCaptionButtons="Hide"` 隱藏視窗無法使用的標題列按鈕（[#130](https://github.com/AIDotNet/TKCode.Arc/issues/130)），而 `ExpandableCard` 的陰影不再在卡片邊緣被截斷（[#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)）。沒有任何東西被移除，既有控制項的預設行為也沒有變更。請使用 `--version 1.1.1-preview.2`（或 `--prerelease`）安裝。

### 新增

- `SlideToConfirm`（TKCode.Arc.Special，圖庫：Special › Loaders）：一個拖到盡頭即可確認動作的滑桿。拖曳拇指時，液體填滿會跟在後面，並在拇指領先時縮頸；軌道會在按下的拇指周圍鼓起；提早放開時會彈回；確認時，軌道會被拉進拇指，在 `ConfirmAction` 執行期間顯示載入指示器，並把箭頭換成勾號。提供 `Label`、`PendingLabel`、`ConfirmedLabel`、`ErrorLabel`、`ConfirmAction`、`Threshold`（0.9）、`ResetAfter`、`IsHintEnabled`、`AccentBrush`、唯讀的 `State`（`SlideToConfirmState`）與 `Progress`；事件 `Confirmed` 與 `StateChanged`（`SlideToConfirmStateChangedEventArgs`）；以及 `Confirm()` 與 `Reset()`。方向鍵、Page、Home 與 End 會移動拇指，按住 Space 或 Enter 會讓它滑到盡頭。寬度低於 360 px 時軌道高 56 px，之後為 64 px。
- `UnavailableCaptionButtons`（`UnavailableCaptionButtonMode`：`Disable`、`Hide`），位於 `ArcWindow`、`TitleBar` 與 `WindowCaptionButtons` 上（議題 #130）：當 `CanMinimize` 為 false 時，`Hide` 會隱藏最小化按鈕；當 `CanResize` 或 `CanMaximize` 為 false 時，會隱藏最大化按鈕，而不是將其停用。`Disable`（預設）保留現行行為。此屬性是繼承的，因此視窗上的 `UnavailableCaptionButtons="Hide"` 會影響其標題列；macOS 的交通燈按鈕仍由系統控制。`TitleBar` 也新增了 `ShowMinimizeButton`、`ShowMaximizeButton` 與 `ShowCloseButton`。

### 修復

- `ExpandableCard` 的陰影不再在卡片邊緣被截斷（[#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)）：讓標題與細節保持在圓角內的裁剪，位於繪製陰影的框線上，因此在圓角旁留下了筆直的垂直邊緣。現在裁剪改放在內部框線上。

## 1.1.1-preview.1（2026-11-14）

新增元件：`MonthCalendar`（`TKCode.Arc.Blocks`，Screens › Calendars），一個以月份為中心的日曆應用程式畫面；以及 `WindowRange` 和 `CursorTrailDraw`（`TKCode.Arc.Special`）。`KeycapKeyboard` 成為打字鍵盤，`PrizeWheel`、`BranchGraph`、`SandText`、`SplitBar` 和 `TocProgress` 依照各自的 Arc 設計重新打造（外觀與行為上的差異見「變更」）。區塊目錄遵循 uiarc.dev 的群組：新增 Agents 群組，整頁區塊移入新的 Screens 群組（`BlockCatalog.ScreenGroups`），因此依群組代碼篩選 `BlockCatalog.Blocks` 的程式碼可能需要改用新的代碼。`UserMenu` 會跟隨應用程式的語言（[#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)），`ColorPicker` 的標題區會重新收合回其觸發器上。沒有任何內容被移除：不再適用的成員保留為 `[Obsolete]`（見「棄用」）。使用 `--version 1.1.1-preview.1`（或 `--prerelease`）安裝。

### 新增

- `ColorPicker`：`TriggerChipPart`、`TriggerNamePart` 和 `TriggerHexPart` 為觸發器的色塊、標籤和十六進位值命名（以 `[TemplatePart]` 宣告）；自訂範本需保留這些名稱，彈出視窗的標題區才能收合到它們上面。
- `UserMenu.StatusLabel`、`ThemeLabel`、`SignOutLabel` 和 `SigningOutLabel`：以應用程式自己的文字取代 Status、Theme 和 Sign out 列的文字（以及登出期間顯示的文字）。`null`（預設值）使用在地化文字。
- `KeycapKeyboard` 現在是一個打字鍵盤：依同一個按鍵單位縮放的造型鍵帽（底座、鍵帽與凹面）、強調色的 Return 鍵或空白鍵、按下的按鍵下方的光暈，以及鍵盤上方已輸入的文字。新成員：`Value`（雙向）和 `ValueChanged`、`Layout`（`KeycapLayout.Compact` 或 `Letters`）、`Rows` 以及新的 `KeycapRow` 項目類別（自訂按鍵列，例如巨集鍵盤）、`MaxLength`（280）、`Placeholder`、`ShowsText` 和 `Clear()`。每個按鍵都是一個 Tab 停駐點和一個無障礙按鈕；文字區域是一個唯讀文字方塊。
- `PrizeWheel`（Special）：促銷轉盤的獎勵面板與手勢。新屬性 `IsPanelVisible`、`IsOddsVisible`、`IsSingleSpin`、`DriftSpeed`、`IsDriftPaused`、`AccentBrush`、`WinnerPicker`、`Title`、`Description`、`HintText`、`WeakHintText`、`SpinAgainText`、`ClaimedText`、`CopyText`、`CopiedText`、`CopyFailedText`、`OddsTitle`、`SpinningText`、`WonAnnouncement` 和 `CodeAnnouncement`；事件 `SelectionChanged`（`PrizeWheelSelectionChangedEventArgs`，在 `Result` 變更時引發）和 `CodeCopied`；虛擬類別 `:charging`、`:won` 和 `:claimed`。`PrizeWheelSegment` 新增 `Detail`、`Code` 和 `IsFeatured`。
- `BranchGraph`：`SelectedStrategy`（`BranchGraphStrategy`：`Before`、`Merge`、`Rebase`、`Squash`）和 `SelectionChanged`（`BranchGraphSelectionChangedEventArgs`，帶有 `OldValue`、`NewValue`、`IsUserChange`）；`PullRequestTitle`、`PullRequestNumber`、`SourceBranch` 和 `TargetBranch`。`BranchGraphCommit`：`Hash`、`Body`、`AuthorAvatar`、`AuthorColor`、`Date`、`Additions`、`Deletions` 和 `Files`。`BranchGraphLabels`：各策略名稱、摘要、合併與壓縮合併的提交訊息，以及無障礙名稱。
- `BlockCatalog.ScreenGroups`：Screens 群組（Dashboards、Projects、Calendars、People and customers、Inbox and support、Commerce），與 uiarc.dev 一樣列在 Blocks 群組之後。歸入這些群組的區塊，其 `Group` 設為某個畫面群組代碼（`Dashboards`、`ScreenProjects`、`Calendars`、`PeopleCustomers`、`InboxSupport`、`ScreenCommerce`）。
- `BlockCatalog.Groups` 新增 `Agents` 群組。
- `WindowRange`（TKCode.Arc.Special，圖庫：Components › Sliders）：疊在即時區域圖上的可移動視窗。拖曳其邊緣可調整大小，拖曳或輕撥可帶慣性平移，在圖表其他位置按下則讓它滑行到該處；起點、長度與終點讀數會捲動到新值，新的 `Data` 會讓圖表變形過渡，`IsLive` 會讓最新資料點上的圓點脈動。提供 `Start` / `End`、`SetRange`、`ValueChanged`、`ValueCommitted`、`MinSpan` / `MaxSpan`、`ValueFormatter`、`SpanFormatter`、`Ticks`（`WindowRangeTick`），以及三個鍵盤滑桿（起始邊緣、視窗、結束邊緣）。
- **`SandText.DigRadius`、`IsDigEnabled`、`Palette`、`HeadingLevel` 和 `FontSizeRatio`**（`TKCode.Arc.Special`）：指標挖掘的範圍（14 px）、是否挖掘、沙粒顏色（預設：文字顏色，現在為強調色）、向輔助技術回報的標題層級（2），以及隨控制項寬度變化的字型大小。
- `CursorTrailDraw`（Special › Cursor，`TKCode.Arc.Special`）：素描白板。筆跡會平滑地跟隨指標，寬度取自筆壓或速度，兩端漸細；雷射筆留下會自行淡出的軌跡；粗略畫出的圓形、橢圓、矩形、正方形、三角形、四邊形和直線會在提筆時以彈性動畫貼齊為工整的圖形，並附上一個小標籤，可保留手繪原樣。項目以白板單位（寬 1000）透過 `ItemsChanged` 回報，並可透過 `SetItems` 重新載入。新型別：`CursorTrailDrawInk`、`CursorTrailDrawItem`、`CursorTrailDrawTool`、`CursorTrailDrawShape`、`CursorTrailDrawChange`、`CursorTrailDrawItemsChangedEventArgs`。
- `MonthCalendar`（TKCode.Arc.Blocks，Screens › Calendars）：以月份為中心的日曆應用程式畫面。月份格線將全天與跨日事件條以及定時事件標籤排入多條軌道，放不下時顯示「N more」；停駐的單日面板（寬度可在 300–460 之間調整，視窗寬度低於 1080 時改為 sheet）顯示忙碌時段、行程、可保留為專注時間的空檔、包含回覆、受邀者、備註、可複製連結與日曆選擇器的事件詳細資料，以及新增事件表單；事件標籤可拖曳到另一天，跨日拖曳可安排一段期間，移動與刪除可從提示訊息（toast）復原；側欄（寬度低於 900 時改為 sheet）包含 Calendar、Upcoming、Invitations、帶有 Only 與 All 的日曆切換、同事的月曆以及帳號選單（每週起始日、週末）；寬度小於 560 時，月份檢視會顯示負載指示條與當天的清單。資料型別 `MonthCalendarEvent`、`MonthCalendarSource`、`MonthCalendarPerson`、`MonthCalendarAttendee`、`MonthCalendarLabels`，列舉 `MonthCalendarRsvp`、`MonthCalendarTone`、`MonthCalendarView`，以及事件 `EventCreating`、`EventCreated`、`EventChanged`、`EventDeleted`、`RsvpChanged`、`EventInvoked`、`MonthChanged` 和 `SelectedDateChanged`。
- `SplitBar`：`Description`、`Unit`、`TotalLabel`（「Total」）、`SplitBarSegment.IsHidden`（雙向）和 `HiddenChanged` 事件（`SplitBarHiddenChangedEventArgs`，帶有 `Segment` 和 `IsHidden`）；範本部件 `PART_Status`（`SplitBar.StatusPart`），一個禮貌型（polite）即時區域。
- `TocProgress`：`ReadingOffset`（閱讀線位於檢視區頂端下方的像素數；選取的標題會捲動到這條線）、`ShowsTimeLeft`（true）和 `ReadingTime`（分鐘；未設定時依每分鐘 230 個字由文章字數估算），用於標題旁顯示的剩餘分鐘數，它會捲動到每個新值，讀完時以 Finished 和一個勾號結束。`TocProgressLabels` 新增 `TimeLeft` 和 `Finished`。

### 變更

- `KeycapKeyboard`：一般鍵盤現在會在鍵盤上方顯示文字區域，並輸入到 `Value` 中；`ShowsText="False"` 可將其隱藏。精簡鍵盤遵循 Arc 的 60% 配置（沒有方向鍵；除非設定了 `Platform`，否則最下排為 ctrl、opt 和 cmd，Windows 鍵盤則為 ctrl、win 和 alt）。除非設定了 `KeySize`，按鍵最大可放大到 54 px，鍵盤最寬為 760 px，鍵盤本身也不再是 Tab 停駐點（其按鍵與文字區域才是）。點選的 Ctrl、Alt 或 Command 鍵只有在有 `Bindings` 時才會維持按下；點選的 Shift 會鎖定到下一個字元。亮起的 `Shortcut` 以強調色繪製其按鍵；點選的按鍵在指標按下時輸入，`KeyInvoked` 仍在放開時引發。`KeycapKeyboard` 的佈景主題權杖 `KeySize`、`KeyGap`、`KeyDepth` 和 `PlatePadding` 仍然保留，但不再被讀取。
- `PrizeWheel` 的外觀與動態效果與促銷轉盤一致（Arc Prize wheel，設計參考）：金屬輪緣與輪轂、放射狀標籤、抵著釘柱彎曲的膠囊形指針，以及轉盤旁的獎勵面板（標題、描述與提示，接著是包含獎品、獎品詳細資料與可複製兌換碼的獎勵卡片，以及中獎機率清單），寬度低於 736 px 時面板位於轉盤下方。面板預設顯示；將 `IsPanelVisible` 設為 `False` 可保留舊的僅轉盤外觀。使用者可以輕撥轉盤，或按住輪轂（或 Enter / 空白鍵）蓄力後放開來轉動它；點選盤面不再轉動轉盤，點選輪轂才會。手勢轉動由其速度驅動；`Duration` 和 `Turns` 現在只套用於從程式碼啟動的轉動（`Spin()`、`SpinTo()`）。轉盤在第一次轉動前會緩慢漂移（`DriftSpeed`、`IsDriftPaused`）。即時區域現在會播報「You won {prize}.」（`WonAnnouncement`），而不只是獎品名稱。未設定尺寸時，轉盤最大為 480 px，而非 360。`SizesByWeight` 維持其預設值（`True`）；將其設為 `False` 可得到等分的扇區。`PrizeWheel` 權杖值 `RimWidth` 和 `PointerLength` 現在以轉盤 400 單位的繪製框為準（16 和 29）。
- `BranchGraph` 重新打造為合併策略預覽，與 Arc 的 Branch graph 一致（ADR 0047）：最新的提交位於頂端，44 px 的列帶有作者、雜湊與日期欄，以策略控制項（Before、Merge、Rebase、Squash）取代播放按鈕、說明文字與速度控制項，一行摘要，滑鼠懸停或鍵盤焦點時顯示的詳細資料卡片，以及首次載入時的掃描動畫。`Explainer` 成員對應到自動播放循環（Before → Rebase → Merge → Squash）：`AutoPlay` 啟動循環，`Pause()` 暫停循環，`StepForward()` 選取下一個策略，`Restart()` 重新繪製圖形，`Speed` 調整動畫速度，`AreControlsVisible` 顯示策略控制項；`IsLooping` 沒有作用（循環一律重複）。`StartsFinished` 略過掃描動畫與循環；`CommitDrawn` 和 `RevealedCount` 跟隨掃描動畫；`SelectedCommit` 是卡片被釘選的提交（它不再突顯祖先提交）。`Tag` 會以分支顏色的膠囊標籤顯示。`BranchGraphSamples.CreateCommits()` 會傳回一段新的虛構歷程（`feat/filters` 上的一個提取要求）。
- 目錄群組遵循 uiarc.dev 的側欄（2026-11-14）。`BlockCatalog`：代理（Agent）區塊（`AgentRun`、`AgentTasks`、`AgentApprovals`、`AgentRoutines`、`AgentOrchestrator`、`McpServers`、`KnowledgeBase`、`EvalSuite`、`AgentBuilder`、`AgentGallery`）從 `Ai` 移到 `Agents`；`CallInsights` 和 `LeadScoring` 移到 `Ai`；`TwoFactorSetup` 移到 `Auth`；`OnboardingSurvey` 和 `SpendAlert` 移到 `Settings`；`WalletCard` 移到 `Commerce`；`ActivityFeed` 移到 `Support`；`FeedbackBoard` 和 `SmartScheduler` 移到 `Projects`；`ComparisonTable` 移到 `Features`；`TeamShowcase` 移到 `Content`；整頁區塊（`MetricsDashboard`、`MarketTerminal`、`KanbanBoard`、`ProjectBoard`、`GanttTimeline`、`WeekCalendar`、`TeamDirectory`、`InboxTriage`、`SupportConversation`、`HelpCenter`、`ProductListing`、`ProductDetail`、`InvoiceStudio`）移到 Screens 群組；同一群組內的區塊依 Arc 的順序排列。依群組代碼篩選 `BlockCatalog.Blocks` 的程式碼可能需要改用新的代碼。類別名稱、命名空間與套件皆維持不變。
- 原始碼資料夾遵循群組：`TKCode.Arc.Blocks` 的畫面類區塊位於 `Screens/<Group>/` 下；在 `TKCode.Arc.Special` 中，`SandText`、`TypewriterTerminal` 和 `KeycapKeyboard` 位於 `Type/` 下，`Photos/` 改為 `Galleries/`，Dock 與分頁位於 `DocksTabs/` 下（包含 `MagnifyDock`），`EmojiPicker` 位於 `Pickers/` 下，`ConfirmPopover` 和 `ShareAccess` 位於 `Overlays/` 下，`UndoToast` 位於 `Messages/` 下，`MegaMenuMorph` 和 `TocProgress` 位於 `Navigation/` 下。沒有任何型別移到其他套件。
- **`SandText` 現在是落沙標題**（`TKCode.Arc.Special`，ADR 0047）：沙粒從上方傾瀉進字母中，指標（滑鼠、手寫筆或拖曳的手指）會在其中挖掘，沙粒則堆積在文字下方；最後一次挖掘約 0.7 s 後字母會復原，灑落的沙子隨之消失；新的 `Text` 會讓舊字母塌成沙丘，同時新字詞傾瀉而入。控制項會填滿其寬度，高 1.55 em（先前依文字量測尺寸），使用強調色與 Medium 字重，不取得鍵盤焦點（它先前是 `Trigger="Click"` 的按鈕），並以標題的身分被朗讀。在減少動態效果下，字母始終保持成形，新文字會立即替換。`IsDissolved`、`Dissolve()`、`Gather()` 和 `Toggle()` 仍可正常運作：字母落下並消失，然後重新傾瀉回來。每當一次傾瀉讓字母恢復完整時（首次顯示、新文字、`Gather()` 或復原）都會引發 `Gathered`；最後一粒沙消失時引發 `Dissolved`。
- `TocProgress` 遵循 Arc 的目錄進度：軌道現在是一條線，依標題層級分入各自的通道，層級之間以 S 形彎曲過渡，軌跡寬 1.5px，已讀部分為強調色，7px 的標記周圍留有小間隙；每個章節從其標題到下一個標題填滿這條線，閱讀位置透過臨界阻尼彈簧跟隨捲動。各列使用 13px 一般字重的文字（目前的列不再使用中等字重），會換行而不是以省略號結尾，滑鼠懸停時會讓後續的列變亮，並在鍵盤焦點框下顯示淡色填滿。現在每一列都是一個 Tab 停駐點。接近文章結尾時，閱讀線會緩緩下移到檢視區底部。標題區預設顯示剩餘分鐘數，而非百分比；`ShowsTimeLeft="False"` 可恢復百分比（`ShowsPercent`）。選取的標題在整個滑行過程中不再保持突顯：標記會依序經過中間的各個章節（每個章節都會引發 `ActiveChanged`），而文章無法捲動到閱讀線的標題會一直保持為目前項目，直到讀者捲動為止。在第一個標題之前，`ActiveIndex` 仍為 -1，但第一列會顯示為目前項目。
- `SplitBar` 的外觀與動態效果與 Arc 的 Split bar 一致（設計參考，ADR 0047）：44 px 的長條，各部分帶有淡色調，每個部分末端有一條實色細條；容得下標籤的部分在內部顯示標籤，其他部分的標籤則放在帶有引導線的通道中；讀數會在總計與突顯的部分之間切換；另有一個由切換開關組成的圖例。突顯會加寬該部分（至少為長條的 4.5%，或足以容納其標籤），而不是將其抬起，並將其他部分調暗到一半。占比顯示一位小數；圖例項目顯示占比，或在 `ShowsPercent="False"` 時顯示數值（先前兩者都顯示），`IsSumVisible` 現在會顯示或隱藏該讀數。鍵盤：讓長條取得焦點不再突顯第一個部分，方向鍵會循環切換，Enter 或空白鍵會在 `SegmentInvoked` 之後關閉突顯的部分，除非處理常式將該事件標記為已處理。預設顏色為系列 1 到 4，接著是兩種中性色（先前是這四個系列顏色的較淺輪次）。`SplitBar` 權杖保留原有名稱並使用新值（`BarHeight` 44、`SegmentGap` 2、`DimOpacity` 0.5、`HighlightLift` 0、`DotSize` 12、`LegendItemGap` 4、`LegendLineGap` 2），並為新部分新增幾何、文字與填滿值。

### 棄用

沒有任何內容被移除。以下每一項都仍可使用，標記為 `[Obsolete]`，並至少保留兩個穩定版本。

- **`SandText.Trigger`**：請改用 `IsDigEnabled`。`Trigger="None"` 會將 `IsDigEnabled` 設為 false，`Click` 和 `Hover` 會將其設為 true；兩種情況下指標都會挖掘。
- **`SandText.Drift`、`Duration`、`Distance` 和 `MaxGrains`**：它們保留各自的值，但不再產生任何作用，因為沙子遵循固定的物理規則，每個 `GrainSize` 儲存格一粒沙。請以 `DigRadius` 設定指標的挖掘範圍，以 `GrainSize` 設定沙粒大小。列舉 `SandTextTrigger` 和 `SandTextDrift` 為這些成員而保留。
- `BranchGraph.IsNewestFirst`（以及 `IsNewestFirstProperty`）：不再有作用，最新的提交一律位於頂端。請將其移除。
- `BranchGraphLabels.Ready`、`Drawing`、`Paused`、`Done`、`Speed`、`ReadyCaption`、`FirstCaption`、`CommitCaption`、`BranchCaption`、`MergeCaption`、`TagCaption` 和 `DoneCaption`：圖形不再有狀態列、說明文字或速度控制項；它們保留各自的值，但不會顯示。圖形下方的文字請改用 `BeforeSummary`、`MergeSummary`、`RebaseSummary` 和 `SquashSummary`。

### 修復

- `ColorPicker`：空白標籤不再於觸發器或彈出視窗標題區中佔用一個空行，讓十六進位值在其色塊旁保持垂直置中。面板開啟期間變更的標籤也會更新其可見性。點選 Done 後收合時，變形的標題區現在會與實際觸發器的色塊尺寸及文字位置對齊，包括 Small 的 24px 色塊與只顯示十六進位值的那一行，而且不會改變完全展開時的面板配置。標籤行會在收合時隨十六進位值一起移動，因此十六進位值不再從標籤行中滑過。
- `UserMenu` 會跟隨應用程式的語言（[#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)）：Status、Theme 和 Sign out 列、「Signing out」、狀態與佈景主題選項的名稱，以及無障礙名稱先前一律是英文。現在它們來自新的 `UserMenuLangResourceKind` 目錄（en-US、zh-CN、zh-TW），並會在語言變更時隨之改變，即使選單正在開啟中也一樣。
- Android 上的影片（`TKCode.Arc.Video.Native`）：平台拋出例外時，播放不再導致應用程式關閉。來自 `MediaPlayer` 或 `ImageReader` 的 Java 例外（列出音軌、建立畫面讀取器、`Start`、不支援的播放速率、解碼器產生了讀取器拒絕的格式的影像）先前會逸出 `MediaPlayer` 回呼或影格回呼並結束處理程序。現在載入、啟動以及畫面讀取器建立失敗會讓播放器進入 `VideoPlaybackState.Failed` 並引發 `Failed`；音量、循環播放、速率、跳轉、文字軌清單以及單一無法讀取的影格發生錯誤時會被略過（並留下追蹤記錄）。平面小於其步幅所宣告大小的影格會被捨棄，而不是拋出 `IndexOutOfRangeException`。
- 圖表：寬度小於工具提示最小寬度的 `LineChart`（以及共用其工具提示的其他圖表）在版面配置時不再從 `Math.Clamp` 拋出 `ArgumentException`；工具提示會縮小以符合繪圖區。
- 放在 `Card` 中的 `DonutChart` 和 `BarChart`：大型總計（`PART_CenterValue`）與數值（`PART_ValueText`）不再繼承卡片內文 1.4 × 14px 的行高（該行高會將它們裁切）；它們會保持字型本身的行高。

## 1.1.0（2026-11-13）

這是 1.0.0 之後的第一個功能版本。內容整合了 `1.1.0-preview.1` 到 `1.1.0-preview.7` 出貨的所有項目
（`1.1.0-preview.5` 已準備但未發布，其變更首次隨 preview.6 出貨）：各套件的新控制項（`TreeSelect`、`Form`、`RadialMenu`、`OnScreenKeyboard`、`WindRoseChart`、Special 的玻璃效果、Dock、相片與資料群組、59 個區塊）、
影片套件上架 NuGet、應用程式對 `PageHeader`、`Dialog`、`Drawer`、`Slider`、
`Popover` 與設定區塊的回饋、項目類別與選取事件的統一慣例，以及大量修復。**相較 1.0.0 沒有破壞性變更**（已對 1.0.0 出貨且具 `net10.0` 版本的九個套件做 API 比對，包括 `TKCode.Arc`、`.Core`、`.Foundation`、`.Blocks`、`.AdvancedCharts`、`.Special`、`.Workflow`、`.Dock` 與 `.Mobile`，未發現任何破壞性變更），而且沒有移除任何成員（少數改名的成員保留為 `[Obsolete]` 別名，見「棄用」）。安裝時不需加上 `--prerelease`。各預覽版的完整說明，包含所有細節與議題連結，列在下方。

### 從 1.0.0 升級

- **套件**：它們相依 Avalonia 12.1.5 或之後任何 12.x 版本（`[12.1.5, 13.0.0)`），因此應用程式可以在 12 系列內更新 Avalonia，不必等待 Arc 新版本。所有套件仍以同一個版本發布，請保持版本一致。`TKCode.Arc.Video`、`.Video.Native` 與 `.Video.Browser` 是 NuGet 上的新套件（共 23 個套件）。
- **外觀與行為變更**：頭像的狀態點會依頭像尺寸縮放（先前一律是 10 px 的中型圓點）；`InlineEdit` 多行欄位的按鈕保留 38 px，而非 66 px；繫結值的驗證錯誤現在會讓 `Checkbox`、`TimePicker` 與 `TagInput` 顯示為無效；`Gauge` 的數字會隨小圓環縮放；`ArcWindow` 在 Windows 上會繪製頂部框線；`TilePanel.IsAutoFill` 也會從側邊與下方填補空隙；`ChatThread` 的氣泡會跟隨主題的圓角樣式；在減少動態效果下，載入動畫會保持靜止並以不透明度呼吸，而不再凍結。在 Arc Mobile 中，頁面內的 `Sheet` 或 `ActionSheet` 會保留頁面的底部內距，除非設定 `SafeAreaBottom`（設為 `0` 即可恢復舊的版面）。
- **`Sidebar`** 在變窄或變寬時會再次收合：請改設定 `ExpandedWidth`，而非 `Width`。在 NativeAOT 或裁剪環境下，請改用新的 `*MemberBinding` 屬性來對應其 `ItemsSource`。
- **搬移**：`AvatarUpload` 從 `TKCode.Arc.Special` 搬到 `TKCode.Arc`（命名空間與 API 相同；`UseArcControls()` 現在會註冊它，`UseArcSpecial()` 則不再註冊）。
- **已棄用的成員**仍可正常使用；建議在方便時改用新名稱（見「棄用」）。

### 新增

- **`TKCode.Arc`，輸入與選取**：`TreeSelect`（單選或多選節點、三態勾選、搜尋、數千個節點）；`Rating`；`ToggleGroup` 與 `SlotText`；`RangeHistogramSlider`、`RulerSlider`，以及每個滑桿上的 `ThumbDiameter` / `TrackThickness`；`Combobox`、`MultiSelect`、`TreeSelect` 與 `Cascader` 上的 `Size`；`Form` 與 `FormItem`，為 Arc 欄位的值屬性提供資料驗證（`Checkbox`、`Switch`、`NumberField`、`DatePicker`、`Select`、`Slider` 等多個欄位）；`OnScreenKeyboard`（QWERTY、數字與 PIN 鍵盤，也可使用自訂版面）；公開的項目容器 `RadioGroupItem`、`RadioCard` 與 `ToggleGroupItem`。
- **`TKCode.Arc`，版面與回饋**：`Sticky`（類似 CSS 的 `position: sticky`）；`BackToTop`；`RadialMenu`；`OnboardingChecklist`；`SplitBar`、`MetricTicker` 與 `PresenceStack`；`Popover` 的滑鼠懸停觸發（`TriggerMode`、`OpenDelay`、`CloseDelay`、`HasShadow`）；`ButtonVariant.Text`；`Drawer` 的全螢幕、自訂標題列、拖曳把手與尺寸；`Dialog.ShowHeader`；`Tooltip.ShowOnDisabled`；`WindowCaptionButtons`；`WaterfallPanel.ItemSizing` 與 `TilePanel.IsAutoSpan`（同一範本的項目會自行排版）；`InlineEdit.ReserveActionSpace` 與 `Labels`；`EmptyState.Size`；更多 `AvatarStatus` 值（`Busy`、`Away`、`Connecting`）與 `AvatarSize.LargePlus`；`CodeBlock`、Markdown 程式碼區塊與富文本編輯器中的差異上色；`AvatarUpload` 會依檔案開頭的位元組檢查檔案，並儲存為 PNG 或 JPEG。
- **`TKCode.Arc.Core`**：`ArcMotion.MaxFrameRate` 可限制即時迴圈重繪的頻率；內容寬度權杖（`ContentMaxWidthSM` 到 `XL`）與媒體權杖（`MediaSizeSM` 到 `XL`）；`ArcBusyPulse` 減少動態效果脈動。
- **`TKCode.Arc.Blocks`**：59 個新區塊，涵蓋 AI（`AgentRun`、`ResearchRun`、`AgentTasks`、`McpServers`、`KnowledgeBase`、`EvalSuite` 等）、支援與內容、商務與財務、分析與專案、行銷區段（`HeroSection`、`FaqSection`、`ContactSection`、`StatsBand`、`BlogGrid`、`ComparisonTable`、`ChangelogFeed`、`LogoMarquee`），以及應用程式外殼、驗證與設定（`DocsSidebar`、`InboxSidebar`、`SelectionToolbar`、`TwoFactorSetup`、`ImportWizard`）。`Sidebar` 新增 `ExpandedWidth`、`SelectionChanged` 與項目可見性；`PageHeader` 新增 `IsHeaderOnly`、`Size` 與 `IsTitleBar`；`CommandPalette` 可列出應用程式提供的結果（`IsFilteringEnabled`）；`SettingsPage.SelectedValue`、`SettingsSection.BadgeTone`、`SettingsRow.Details` 與 `Leading`。
- **`TKCode.Arc.Special`**：新的群組，設計上獨立於控制項名稱：玻璃（`GlassCard`、`GlassMenu`、`GlassSegmented`、`GlassTabBar`）、Dock 與分頁（`MorphNav`、`LiquidTabBar`、`OrbitMenu`、`ActionMorph`、`ShareSheet`、`ToolDock`）、相片（`ProductGallery`、`LightboxGallery`、`PhotoGrid`、`CoverFlow`）、資料與小工具（`BookingPill`、`ActivityRings`、`TimeDial`、`DateReel`、`KeycapKeyboard`）、輸入與發布（`EmojiPicker`、`ConfirmPopover`、`UndoToast`、`MegaMenuMorph`、`TocProgress`、`ShareAccess`）、說明型元件 `DnsResolution`、`ModelTraining` 與 `BranchGraph`，以及趣味與游標類（`SandText`、`TypewriterTerminal`、`PrizeWheel`、`MagnifyDock`、`ImageTrail`）。
- **`TKCode.Arc.AdvancedCharts`**：`WindRoseChart`。
- **`TKCode.Arc.Mobile`**：`ListCell`、`ListItem.Leading`、`Picker`、`RadioCards`、`ActionSheetItem.IsChecked`、`Page.InheritedSafeArea`。
- **NuGet 上的影片套件**：`TKCode.Arc.Video`、`.Video.Native` 與 `.Video.Browser`（`VideoPlayer` 與 `VideoSurface` 分別建立在 Media Foundation、AVFoundation 或 GStreamer 上，WebAssembly 則使用瀏覽器的影片元素）。
- **圖庫**（現在是獨立的儲存庫，[AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)）：每個新元件都有英文、簡體中文與繁體中文的文件與示範。

### 變更

- **項目類別與選取事件遵循同一慣例**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)、[#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)）：`Sidebar`、`DocsSidebar`、`InboxSidebar`、`SiteHeader`、`Stepper`、`SegmentedControl`、`ToggleGroup`、`RadioGroup`、`RadioCards`、`BillingToggle`、`CommandPalette` 與 `SelectionToolbar` 的項目類別都有 `IsEnabled` 與 `IsVisible`；每個具選取狀態的控制項都有 `SelectionChanged`，而「使用者選擇了它」則使用 `ItemInvoked`。已發布的成員從現在起不會在一步之內移除或改名；它們會保留為 `[Obsolete]`，並且只會在新的主版本中、且經過兩個穩定版後才刪除。
- **效能**：`GhostMascot`、`CubeMascot`、`AiMascot`、`LiquidTabBar`、`AiSpark` 與 `RadarChart` 每個影格的配置量大幅減少，外觀不變。
- **圖庫已搬到獨立的儲存庫**；套件本身沒有變動。

### 修復

- **在 NativeAOT 下**，`Sidebar` 不再產生裁剪警告（新增 `LabelMemberBinding`、`KeyMemberBinding`、`IconMemberBinding`、`BadgeMemberBinding`、`IsEnabledMemberBinding`、`ChildrenMemberBinding`）。
- **版面**：`Combobox` 的高度再次與其觸發器一致；沒有標籤與讀數的 `Slider` 與 `ElasticSlider` 不再保留空白的標題列；`TextFilterBox` 與 `NumberFilterBox` 不再重疊；頭像狀態點與 `InlineEdit` 多行保留區使用文件中記載的尺寸；`Gauge` 的數字留在小圓環內；`Table` 在窄的手機版面或未經版面計算就更換來源後不再拋出例外；來自 `ItemsSource` 的 `SettingsGroup` 列不再有多餘的細線；使用 `ListItem` 範本的 `ListGroup` 不再把列包裝兩次。
- **彈出視窗與覆蓋層**：`Dialog`、`Drawer`、`BottomSheet` 與 `Tooltip` 在圓角下方不再出現深色方角；`MegaMenuMorph` 在指標停留於觸發器上時不再反覆開關；模態視窗的內容在邏輯樹中只出現一次；`OrbitMenu` 只開啟一次。
- **動效**：載入動畫與旋轉指示器在減少動態效果下不再凍結。
- **繫結**：使用自訂 `SelectedValueBinding` 的 `ToggleGroup` 會回報繫結的值。
- **Windows**：`ArcWindow` 會繪製頂部邊緣；圖庫應用程式在 21H2 之前的 Windows 10 版本上可再次啟動。

### 棄用

沒有任何東西被移除。以下每一項都會繼續運作、標示為 `[Obsolete]`，並至少保留兩個穩定版；只能在新的主版本中刪除。

- **`SegmentedOption`、`ToggleGroupOption`、`RadioOption` 與 `RadioCardOption` 上的 `IsDisabled` 與 `IsDisabledProperty`**：請改用 `IsEnabled`，兩者互為相反（`IsDisabled="True"` 改為 `IsEnabled="False"`）。兩者的值會保持同步。
- **`CommandPalette`、`CommandPaletteDialog`、`ExpandingSearch` 與 `AiCommandPalette` 上的 `ItemSelected` 與 `ItemSelectedEvent`**：請改用 `ItemInvoked`；兩者都會引發，因此舊名稱的處理常式仍會被呼叫。
- **`ToolDock.ItemChosen` 與 `ItemChosenEvent`**（於 preview.5 新增，從未出現在穩定版中）：請改用 `ItemInvoked`。

### 已知限制

- `TKCode.Arc.Mobile` 目前以桌面的手機外框預覽，尚未在 Android 或 iOS 實機上驗證。
- `PdfViewer`：沒有內嵌中文、日文或韓文字型的文件會依賴電腦上的字型；不支援觸控拖曳選取；純文字網址只有在使用 PDFium 時才會成為連結；Liberation 字型不包含在瀏覽器套件中。

## 1.1.0-preview.7（2026-11-13）

新增控制項：`Form` 和 `FormItem`，並為 Arc 欄位的值屬性提供資料驗證（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）、`RadialMenu`（[#82](https://github.com/AIDotNet/TKCode.Arc/issues/82)）、`OnScreenKeyboard`（[#73](https://github.com/AIDotNet/TKCode.Arc/issues/73)）和 `WindRoseChart`（[#65](https://github.com/AIDotNet/TKCode.Arc/issues/65)）。Arc 行動版新增 `ListCell`、`ListItem.Leading`、`Picker`、`RadioCards`，以及讓頁面底部安全區域保持空出的 sheet（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)）。項類別獲得 `IsEnabled` 和 `IsVisible`，帶選取狀態的控制項獲得 `SelectionChanged`，而 `Size="Small"` 的 `Combobox` 高度重新回到 36（[#121](https://github.com/AIDotNet/TKCode.Arc/issues/121)）。沒有任何內容被移除：改名的成員保留為 `[Obsolete]` 別名（見「棄用」）。Arc 行動版有一項行為變更：頁面中的 sheet 現在會保留頁面的底部內距，除非設定了 `SafeAreaBottom`（見「變更」）。使用 `--version 1.1.0-preview.7`（或 `--prerelease`）安裝。

項類別與選取事件採用同一慣例（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)），從 `Sidebar`（[#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)）開始。從今而後，已發布的成員不會在一步之內被移除或改名：舊成員保留為 `[Obsolete]`，轉送到新成員，並在此列出其遷移方式；只有在新的主版本中、且至少經過兩個穩定版本之後才會刪除。

### 新增

- **`Sidebar.SelectionChanged`**（[#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)，`TKCode.Arc.Blocks`）：路由事件，每當 `SelectedItem` 變更時引發，無論是選取了某個頁面、在程式碼中或透過繫結設定了 `SelectedItem` 或 `SelectedKey`，還是清除了選取。`SidebarSelectionChangedEventArgs` 攜帶 `OldItem`、`NewItem`、`OldKey` 和 `NewKey`。選取已經選取的頁面時，與先前一樣只引發 `ItemInvoked`。
- **`SidebarItem.IsVisible` 與 `SidebarSection.IsVisible`**（[#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)，`TKCode.Arc.Blocks`）：隱藏的頁面（或區段）不佔用空間，不再參與方向鍵、鍵入搜尋、篩選和側欄選單；隱藏的父層會隱藏其頁面。頁面仍保留在集合中，若它是目前選取的頁面，則仍保持選取；只是不繪製選取區塊。對於資料繫結的頁面，`IsVisibleMember` 和 `IsVisibleMemberBinding` 與 `IsEnabledMember` 一樣讀取資料成員。預設值（`true`）不產生任何變更。
- **導覽與選項控制項的項類別上的 `IsEnabled` 和 `IsVisible`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：`DocsSidebarPage`、`InboxSidebarFolder`、`InboxSidebarLabel`、`SiteHeaderItem`、`StepperStep`、`SegmentedOption`、`ToggleGroupOption`、`RadioOption`、`RadioCardOption` 和 `BillingToggleOption` 兩者都獲得；`DocsSidebarSection`、`CommandPaletteItem` 和 `SelectionToolbarAction` 獲得 `IsVisible`（後兩者原本已有 `IsEnabled`）。隱藏的項不佔用空間，並會被方向鍵、鍵入搜尋、搜尋和篩選跳過；停用的項會變暗，並被方向鍵跳過。兩者都會跟隨之後的變更。當隱藏的選項恰好是被選取的選項時，控制項保持選取，只是不繪製指示器。`DocsSidebar.GetAdjacentPage` 會跳過隱藏和停用的頁面。在 `Stepper` 中，隱藏的步驟等同於不在清單中（`CurrentIndex` 只計算可見的步驟），停用的已完成步驟不能被選取。兩者的預設值（`true`）均不產生任何變更。
- **`SelectionChanged` 事件**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：`InboxSidebar`（`InboxSidebarSelectionChangedEventArgs`：`OldKey`、`NewKey`、`NewFolder`、`NewLabel`）、`DocsSidebar`（`DocsSidebarSelectionChangedEventArgs`：`OldKey`、`NewKey`、`NewPage`；在 `CurrentKey` 變更時引發）、`ToolDock`（`ToolDockSelectionChangedEventArgs`：`OldValue`、`NewValue`），以及 `CoverFlow`、`PhotoGrid` 和 `ProductGallery`（`PhotosSelectionChangedEventArgs`：`OldIndex`、`NewIndex`）。每個事件都會在選取變更時引發，無論變更是如何發生的；再次選取同一項時不會引發。`ItemInvoked` 仍然是「使用者選擇了它」的事件。
- **`ToolDock.ItemInvoked`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：`ItemChosen` 的新名稱（見「棄用」）。
- **`WindRoseChart`**（[#65](https://github.com/AIDotNet/TKCode.Arc/issues/65)，`TKCode.Arc.AdvancedCharts`）：風玫瑰圖。每個方向扇區是一片花瓣，依風速分級由靜風圓圈向外堆疊，座標軸為百分比（包含靜風）或計數，最大值與間距可自動或固定。靜風占比位於中心。8、16 或 32 個扇區會以目前語言顯示羅盤標籤（4 到 72 之間的任意數量皆可），並支援起始角度、順時針或逆時針扇區以及自訂標籤。各分級有各自的上限、標籤和顏色，也可以使用隨主題第一個圖表顏色變化、適應淺色與深色的色階；圖例項目會突顯對應的分級。資料可以是 `WindRoseRow`（方向加各分級的值）、`WindRoseRecord`（方向、分級、值），或透過成員繫結取得的任意物件；`WindRoseBinning.Bin` 可將原始觀測值（角度和風速）轉換為列資料與靜風計數。新資料會讓每個條帶彈性過渡到新長度；滑鼠懸停和方向鍵會以工具提示及螢幕閱讀器朗讀的方式讀取扇區，`ItemInvoked` 回報被選取的扇區，啟用 `IsSelectionEnabled` 後，`SelectedIndex` 和 `SelectionChanged` 會隨之變動。
- **行動版 `ListCell`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：`ListGroup` 中的一列，可容納任意內容（文字、QR Code、它自己的按鈕），且不回應按下。它擁有 `ListItem` 的高度、內距和分隔線，因此儲存格與項目可在同一群組中混用；無論是內嵌撰寫，或作為 `ItemTemplate` 的根，群組都會將其作為列使用。
- **行動版 `ListItem.Leading`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：標題之前的任意內容，例如頭像。它與 `Icon` 共用第一欄（兩者同時設定時會取代它），因此 `Subtitle` 會留在它旁邊，而不是移到它下方。新的 `ListItemToken` 權杖：`LeadingMargin`，以及頭像尺寸 `AvatarSizeSM` / `MD` / `LG` / `XL` / `2XL`（32 / 40 / 48 / 64 / 88），可用作 `{arcm:ListItemTokenResource AvatarSizeXL}`。
- **行動版 `Picker`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：一個清單列，在尾端顯示目前的值（或 `PlaceholderText`），點選後開啟一個包含各選項的動作表，並勾選目前的選項。支援 `ItemsSource` 或內嵌 `Items`、雙向的 `SelectedItem` 和 `SelectedIndex`、用於文字的 `DisplayMemberBinding` 或 `ItemTemplate`，以及 `SheetTitle`、`SheetMessage`、`CancelText` 和 `IsOpen`；每次變更都會引發 `SelectionChanged`（`PickerSelectionChangedEventArgs`），選取某一列時引發 `ItemInvoked`。它會在所在的頁面上方開啟，無需在頁面中加入任何內容；按下 Enter 或空白鍵即可開啟。
- **行動版 `ActionSheetItem.IsChecked`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：在代表目前選項的列尾端顯示勾選標記（`:checked`），文字仍保持置中。新增 `ActionSheetItemToken` 權杖 `CheckExtent` 和 `CheckedContentMargin`。
- **行動版 `RadioCards`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：由可選取卡片組成的格狀排列（`RadioCard`，由帶有 `Value`、`Label`、`Description`、`Icon`、`IsEnabled` 和 `IsVisible` 的 `RadioCardOption` 產生，或由 `ItemsSource` 產生），依 `Columns` 等寬排列。一個圓環會平滑滑動到選取的卡片，其單選圓點以彈性動畫彈入；按下時卡片會變暗（在完整動效下還會縮放），沒有懸停狀態。`ShowIndicator="False"` 可在緊湊的色塊中不顯示圓環。整個格狀排列只有一個 Tab 停駐點，方向鍵在格狀排列中移動。權杖識別為 `MobileRadioCards` 和 `MobileRadioCard`。
- **`Page.InheritedSafeArea`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：頁面將其 `SafeArea` 以可繼承的附加屬性向下傳遞（以 `Page.GetInheritedSafeArea` 讀取）；在 `Overlay` 中它就是頁面的安全區域，在頁首、內容和頁尾中為零，因為這些部分頁面已經做了內縮。`Sheet.EffectiveSafeAreaBottom` 是 sheet 在其內容下方保留的空間。
- **`Form` 和 `FormItem`**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)，`TKCode.Arc`，新的 `Forms/` 資料夾）：輕量的表單範圍。驗證規則仍保留在檢視模型中（`INotifyDataErrorInfo`，例如 CommunityToolkit.Mvvm 的 `ObservableValidator`）；表單透過 Avalonia 的 `DataValidationErrors` 收集繫結回報的錯誤（不使用反射，支援 AOT 與裁剪），並決定錯誤何時及在哪裡顯示。`FormItem`（即 `Field`）在進入邏輯樹時加入最近的表單，因此 `ItemsControl` 範本中的項目無需註冊；它會繪製帶有必填星號或「選填」標記的標籤（`IsRequired`、`RequiredIndicator`）、說明文字、驗證進行中時的「檢查中…」列（`IsValidating`），以及第一個錯誤（`Errors` 保存全部錯誤；明確設定的 `ErrorMessage`，例如伺服器錯誤，會優先並立即顯示）。在表單、區段或項目上設定的可繼承附加屬性有：`LabelPlacement`（Top，或在透過 `Grid.IsSharedSizeScope` 對齊的欄中使用 Left）、`LabelWidth`、`ErrorTrigger`（Change、Blur（預設）或 Submit）、`ErrorPlacement`（Inline、Tooltip 或 None）、`RequiredIndicator` 和 `IsReadOnly`。`SubmitAsync()` 會顯示所有錯誤、執行 `ValidateCommand`、等待進行中的非同步檢查，然後引發 `SubmitFailed`（`FormSubmitFailedEventArgs`：`InvalidItems`、`FirstInvalidItem`、`FormErrors`、`SuppressFocus`），並依文件順序捲動到第一個無效項目並使其取得焦點；或者引發 `Submitted` 並執行 `SubmitCommand`。另有 `Validate()`、`ValidateAsync()`、`ResetFields()`（`ResetCommand`、`FieldsReset`）、`ClearValidation()`（即議題中的 `ClearValidate()`）、`FocusFirstError()`、`GetInvalidItems()`，以及唯讀的 `HasErrors`、`ErrorCount`、`IsValidating` 和 `IsSubmitAttempted`；選用的 `ErrorSource`（檢視模型的 `HasErrors` 涵蓋未掛載的欄位，其實體層級錯誤位於 `FormErrors` 中）；表單和項目上的 `IsValidationEnabled`（停用、隱藏和唯讀的項目同樣會被略過）；以及用於按鈕的 `arc:Form.Action="Submit"` / `"Reset"`（搭配 `IsDefault="True"` 時按下 Enter 即送出）。項目內的 Arc 欄位會將標籤列和錯誤列交給表單處理，僅在表單顯示錯誤時才變紅。送出失敗時會朗讀一則摘要（「2 個欄位需要處理」），而不是逐一朗讀每個錯誤；這些文字已在地化（en-US、zh-CN、zh-TW）。權杖為 `FormToken` 和 `FormItemToken`。
- **Arc 欄位值屬性上的資料驗證**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）：檢視模型中繫結值的錯誤現在會傳遞到控制項，與 `Text` 和 `SelectedItem` 原本的行為一致，因此這些控制項可以在 `Form` 中使用。涵蓋：`Checkbox` 和 `Switch`（`IsChecked`）；`NumberField`、`MoneyInput` 和 `PhoneInput`（`Value`）以及 `DatePicker`（`SelectedDate`），它們像 `Text` 的錯誤一樣在各自的錯誤列中顯示錯誤；`TimePicker`（`SelectedTime`）、`DateRangePicker`（`SelectedRange`）、`ColorPicker`（`Color`）和 `TagInput`（`Value`），它們在錯誤列中顯示錯誤，並提供唯讀的 `EffectiveErrorMessage`（明確設定的 `ErrorMessage`，否則為驗證訊息）；`Select`、`Combobox`、`MorphSelect`、`MultiSelect`、`RadioGroup`、`RadioCards`、`SegmentedControl`、`ChipGroup` 和 `ToggleGroup`（`SelectedValue`、`SelectedIndex`，以及 `MultiSelect` 和 `ChipGroup` 上的 `SelectedItems`）；`Cascader`（`SelectedItem`、`SelectedValue`）、`TreeSelect`（`SelectedItem`、`SelectedValue`、`SelectedValues`）、`Slider`（`Value`、`LowerValue`、`UpperValue`）、`Rating`、`ScrubInput` 和 `ShortcutRecorder`（`Value`），以及 `EnumSelector`（`SelectedEnum`）。與 Avalonia 一樣，一個控制項只保留一組錯誤：當繫結了兩個經過驗證的屬性時，最後回報的錯誤生效。
- **衍生欄位的 `Field` 鉤子**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）：受保護的 `GetLabelTarget()`（標籤所指向並取得焦點的控制項）、`GetAutomationErrorText()`、`UpdateContentAutomation()` 和 `LabelElement`，供 `FormItem` 使用。
- **`RadialMenu`**（[#82](https://github.com/AIDotNet/TKCode.Arc/issues/82)，`TKCode.Arc`）：由 `RadialMenuItem` 命令組成的餅狀選單（`Header`、`Icon`、`Command`、`CommandParameter`、`IsEnabled`、`IsVisible`），可呈完整圓形或扇形（`StartAngle`、`SweepAngle`、`InnerRadius`、`OuterRadius`、`SectorGap`）。以 `arc:RadialMenu.Menu` 可將其附加到任何控制項上：預設情況下，右鍵按下或按住不放會在指標處開啟它（`Trigger`：`RightPress`、`Hold`、`Click`），而 ContextMenu 鍵或 Shift+F10 會在控制項上開啟它。可以點選某一項，也可以保持按住並朝某一項移動後放開（方向決定選擇，即使超出圓環也有效；在中心放開則取消），或者使用方向鍵、Tab、字母鍵和 Enter。`ItemInvoked`、每個項目的命令以及 `ItemInvokedCommand` 都會回報所做的選擇；`SelectedItem`（雙向，並搭配 `SelectionChanged`）是被突顯的項目，中心會顯示其名稱。`ItemsSource`、`ItemTemplate` 和 `TextSelector` 支援 MVVM；`IsOpen`、`PlacementTarget`、`Placement`、`Open`、`OpenAt` 和 `Close` 可在程式碼中開啟它。視窗邊緣附近時，圓環會移動以保持完整。圖庫的 Extras 分組中有對應的文件頁。
- **`OnScreenKeyboard`**（[#73](https://github.com/AIDotNet/TKCode.Arc/issues/73)，`TKCode.Arc`，Extras › Content）：適用於自助機台、觸控面板和沒有實體鍵盤的 HMI 的觸控鍵盤。`Preset` 可選擇 QWERTY（字母、數字與符號頁，以及第二個符號頁，連按兩下可開啟大寫鎖定的 Shift）、帶有當地小數點符號的數字鍵盤（`Numeric`、`SignedNumeric`），或 PIN 鍵盤（`Digits`）；`Layout` 接受你自己的 `OnScreenKeyboardLayout`，由頁、列和 `OnScreenKeyboardKey` 組成，因此其他語言和特殊鍵盤都以資料形式提供。按鍵會輸入到視窗中具有焦點的文字輸入控制項（Arc 的 `Input`、`Textarea`、`NumberField`，Avalonia 的 `TextBox` 等）或 `Target` 中，透過 Avalonia 的文字輸入事件進行（插入點和選取範圍均會被遵循）；對於 Backspace、Enter、Tab 和方向鍵，則以按鍵事件發送。按鍵從不取得焦點。按住 Backspace 和方向鍵時會重複（`RepeatDelay`、`RepeatInterval`、`TimeProvider`）。每個按鍵都會引發 `ItemInvoked`，可在處理常式中接管按鍵（例如 PIN 顯示或清除鍵）。附加屬性 `OnScreenKeyboard.Popup` / `PopupLayout` 會在欄位取得焦點時在其下方開啟鍵盤。

### 變更

- **行動版 `Sheet` 和 `ActionSheet` 自行保持頁面底部安全區域空出**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：位於 `Page.Overlay` 中且未設定 `SafeAreaBottom` 的 sheet，現在會在其內容下方保留頁面 `SafeArea` 的底部空間，因此不再需要將 `SafeAreaBottom` 繫結到頁面上。已設定的 `SafeAreaBottom`（數值、樣式或繫結）仍然優先；若要保留舊版配置，請將其設為 `0`。安全區域為零時（桌面端、測試），不產生任何變更。
- **驗證錯誤現在會將 `Checkbox` 和 `TimePicker` 標記為無效**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）：當 `IsChecked` 繫結回報錯誤時，`Checkbox.IsInvalid` 也為 true（方框顯示危險色邊框）；當 `SelectedTime` 繫結回報錯誤時，`TimePicker.IsInvalid` 為 true。`TagInput.IsInvalid` 同樣跟隨其 `Value` 繫結。沒有繫結錯誤時不產生任何變更。在 `FormItem` 內，只有當項目顯示其錯誤時，欄位才會變為無效。
- **`Form.IsReadOnly` 會傳遞給唯讀編輯器**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）：當祖先元素設定 `arc:Form.IsReadOnly="True"` 時，Arc 文字欄位、`Cascader`、`TreeSelect`、`Rating`、`TokenTextEditor` 和 `RichTextEditor` 的 `IsReadOnly` 為 true。它們自身的預設值（`false`）保持不變。

### 修復

- **`Combobox` 的高度重新與其觸發器一致**（[#121](https://github.com/AIDotNet/TKCode.Arc/issues/121)）：其彈出層位於範本的 StackPanel 中，而 StackPanel 的間距在框線下方增加了 8px，因此 `Size="Small"` 的 Combobox 高 44 而非 36，並且比旁邊的 `Size="Small"` 按鈕高 4px。現在可以移除 `Height="36"` 這個變通寫法。
- **沒有標籤也沒有讀數的 `ElasticSlider` 不再保留其標題列**（是 [#101](https://github.com/AIDotNet/TKCode.Arc/issues/101) 的後續修復）：空標題及其下方 8px 的間距會把控制項列向下推。當 `IsValueVisible="False"` 且沒有 `Label` 時，兩者都會退出配置（`:headerless`）。

### 棄用

沒有任何內容被移除。以下每一項都仍可使用，標記為 `[Obsolete]`，並至少保留兩個穩定版本；只有在新的主版本中才能刪除。

- **`SegmentedOption`、`ToggleGroupOption`、`RadioOption` 和 `RadioCardOption` 上的 `IsDisabled` 與 `IsDisabledProperty`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：請改用 `IsEnabled`，它與之相反（`IsDisabled="True"` 對應 `IsEnabled="False"`）。兩者在兩個方向上保持同步，因此無論 XAML、繫結還是程式碼使用哪個名稱，行為都相同。控制項和圖庫現在使用 `IsEnabled`。
- **`ToolDock.ItemChosen` 和 `ItemChosenEvent`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：請改用 `ItemInvoked`。兩者在每次選擇時都會引發，因此舊名稱的處理常式仍會被呼叫。
- **`CommandPalette`、`CommandPaletteDialog`、`ExpandingSearch` 和 `AiCommandPalette` 上的 `ItemSelected` 與 `ItemSelectedEvent`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：請改用 `ItemInvoked`，它在相同的選擇時引發（事件引數型別名稱保持不變）。兩者都會引發，因此舊名稱的處理常式仍會被呼叫；在 XAML 中，`ItemSelected="OnPicked"` 改為 `ItemInvoked="OnPicked"`。專案範本（`ArcAdminApp`、`ArcDevtoolApp`）和圖庫現在使用 `ItemInvoked`。

## 1.1.0-preview.6（2026-11-13）

這是自 1.1.0-preview.4 以來第一個發布的版本。1.1.0-preview.5 已準備好但從未推送到 NuGet，因此本版本也包含下方 1.1.0-preview.5 列出的所有內容。本版新增：`ImportWizard` 區塊（四步驟的 CSV 匯入，包含欄位比對、列內修正與分批匯入）、`Combobox`、`MultiSelect`、`TreeSelect` 與 `Cascader` 的 `Size`、懸停彈出視窗與 `ButtonVariant.Text`、可調整大小的滑桿把手與軌道，以及不含標題列的滑桿。圖庫與文件網站現在位於其專屬儲存庫 [AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)。相對於 1.1.0-preview.5 沒有破壞性變更。安裝時使用 `--version 1.1.0-preview.6`（或 `--prerelease`）。

### 新增

- **`ImportWizard`**（`TKCode.Arc.Blocks`，Blocks › Developer）：單一卡片中的四步驟 CSV 匯入。拖曳或選擇檔案並預覽，將其欄位比對到你的欄位（每個猜測都附信心度），修正或清理有問題的儲存格（計數會同步遞減），接著分批匯入正常的列並閱讀摘要。欄位以 `ImportTarget` 描述（標題名稱、同義詞、驗證器、安全修正、值辨識器），以 `ImportBatchAction` 傳送批次並讀取 `Completed`；沒有動作時匯入為模擬執行。本元件以 Arc 的 Pro 匯入精靈作為設計參考建構（ADR 0045），程式碼、文案與範例資料皆為自行撰寫。
- **`Popover.TriggerMode`、`OpenDelay`、`CloseDelay` 與 `HasShadow`**（[#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)）：`TriggerMode="Hover"` 會在指標停留於觸發器 `OpenDelay`（100 ms）後開啟面板，並在指標離開觸發器與面板達 `CloseDelay`（140 ms）後關閉。懸停不會取得焦點；在觸發器上按下 `Enter` / `Space` 會為鍵盤開啟並將焦點移入，觸控點按則切換開關。`Manual` 會忽略觸發器（`IsOpen` / `ShowAt`）。`HasShadow="False"` 會移除彈出視窗的浮動陰影，此陰影先前會在樣式將 `PopoverSurface` 設為透明後仍然可見。預設值（`Click`、開啟陰影）不變。新增列舉 `PopoverTriggerMode`。
- **`ButtonVariant.Text`**（[#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)）：僅由內容組成的按鈕，沒有填色、邊框、內距或最小高度（`Size` 不適用）。靜止時為次要文字，懸停時為前景色，按下時變暗，停用時轉為淡色。適用於僅有圖示或僅有文字的操作，此時 `Ghost` 仍會加上懸停填色與內距。
- **`Slider`、`ElasticSlider` 與 `RangeHistogramSlider` 上的 `ThumbDiameter` 與 `TrackThickness`**（[#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)）：可從控制項或樣式設定單一滑桿的把手與軌道尺寸。主題仍以控制項的權杖填入預設值；先前此值以區域值設在範本的軌道上，樣式無法覆寫。
- **`Combobox`、`MultiSelect`、`TreeSelect` 與 `Cascader` 的 `Size`**（[#115](https://github.com/AIDotNet/TKCode.Arc/issues/115)）：與 `Select`、`Input` 和 `DatePicker` 相同的 `ControlSize`（Small 36、預設 Medium 44、Large 50）。它們的觸發器高度先前固定為 44，因此一列設為 `Height="36"` 的欄位會溢出其配置空間，且文字比相鄰的 `TextBlock` 低約 4 px。需要 36 px 的列時請改用 `Size="Small"`，不要用 `Height`。既有版面不變（預設仍為 Medium）。

### 變更

- **圖庫已移至 [AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)**：文件網站、示範、截圖、桌面與瀏覽器主機、`tools/docshots`，以及透過示範執行的測試都已離開本儲存庫。套件不變。圖庫會建置於旁邊的本儲存庫檢出之上（`ArcRoot`），且其發行版本帶有相同的版本標籤。

### 修復

- **不含標籤與讀數的 `Slider` 不再保留其標題列**（[#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)）：當 `IsValueVisible="False"` 且沒有 `Label` 時，空的標題仍會佔用其上方控制列的行高，使滑桿偏離工具列或表格儲存格的垂直中心。現在該列會離開版面（`:headerless`），滑桿高度與其控制列相同。

## 1.1.0-preview.5（2026-11-12）

`TKCode.Arc.Special` 的 Docks and tabs 群組重新建構（`OrbitMenu`、`LiquidTabBar`、`ShareSheet`、`ActionMorph` 與 `MorphNav` 的 API 會變更，遷移方式見下文；`ToolDock` 為新增），`AvatarUpload` 移至 Editors 群組，來自應用程式的回饋（#107–#112）新增 `WindowCaptionButtons`、設定頁選項、內容與媒體權杖，並為 `WaterfallPanel` 與 `TilePanel` 加入自動尺寸。從 1.1.0-preview.4 起的破壞性變更僅限於這五個 Special 控制項。此版本沒有發布到 NuGet，其中的變更首次隨 1.1.0-preview.6 發布。

### 新增

- **`Drawer` 全螢幕、自訂標題、拖曳把手與尺寸**（[#116](https://github.com/AIDotNet/TKCode.Arc/issues/116)）：`IsFullScreen` 會沿面板的軸向填滿視窗，並移除圓角、細線與間距；`ShowHeader` 會隱藏整個標題列，`HeaderContent` 則以你自己的內容取代標題列；`ShowGrabber` 顯示或隱藏拖曳把手（預設 `null`：僅底部抽屜）；`PanelCornerRadius` 覆寫主題圓角（`0` 為直角）；`PanelSize`、`PanelMaxHeight` 與 `PanelHeight` 直接在抽屜本身設定尺寸。預設值不變。標題列隱藏或被取代時，預設的關閉按鈕也會一併消失，因此請提供其他關閉方式。
- **`WaterfallPanel` 與 `TilePanel` 自行排列同一範本的項目**（[#112](https://github.com/AIDotNet/TKCode.Arc/issues/112)，源自 [#86](https://github.com/AIDotNet/TKCode.Arc/issues/86)）：`WaterfallPanel.ItemSizing="Varied"` 會為每個子項目指定高度（以列數計的寬度），介於 `MinItemSize` 與 `MaxItemSize` 之間，而不是量測其內容，因此由同一範本建立的卡片仍能組成瀑布流牆；未設定的上下限跟隨欄寬。`TilePanel.IsAutoSpan` 會讓沒有設定跨度的子項目取得 1×1、1×2、2×1 或 2×2，放在第一個空格並讓較大的磚塊彼此分開；同時設定 `IsAutoFill` 與 `Rows` 時，自動磚塊會調整大小以覆蓋整個 `Columns` × `Rows` 格線。兩個面板都依子項目的索引與新的 `Seed` 屬性決定尺寸，配置版面時絕不使用隨機值：相同的項目、種子值與格線永遠得到相同結果，調整大小也不會重新洗牌。預設值（`Content` 尺寸與關閉的自動跨度）保留現有版面。
- **`InlineEdit.ReserveActionSpace`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`False` 會取消單行在文字後保留的 66 px，供儲存與取消按鈕使用，因此方塊貼合文字，標籤或徽章可以接在名稱後面。靜止時框外不繪製任何東西（沒有鉛筆提示、儲存中的旋轉指示或結果標記）；編輯時按鈕覆蓋其後的內容，且控制項會繪製在同一面板中較後面的兄弟之上。編輯時保留區不會回來，因此按鈕出現時文字與標籤都不會跳動。多行欄位仍保留其 38 px。預設值（`True`）不變。
- **內容寬度與媒體權杖**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`ContentMaxWidthSM` / `MD` / `LG` / `XL`（640 / 760 / 880 / 1120）限制頁面的內容欄寬（閱讀欄或單一表單、設定頁、文件頁、全寬區段），`MediaSizeSM` / `MD` / `LG` / `XL`（64 / 128 / 192 / 256）設定正方形媒體的大小（列中的縮圖、卡片預覽、QR code 或封面圖、大型圖片預覽）。以 `{arc:ArcDesignTokenResource ContentMaxWidthMD}` 使用，並可像任何 ArcDesign 權杖 一樣覆寫。兩者都附加在 `ArcDesignTokenKind` 之後，因此既有成員的數值不變。
- **`AvatarSize.LargePlus`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：介於 `Large`（48）與 `XLarge`（88）之間的 64 px 頭像，使用 `TypeLG` 首字母，以及距角落內縮 2 px 的 13 px 狀態點。它附加在列舉之後，因此既有成員的值不變；`AvatarGroup` 會將它繪製為 `Large`。
- **`SettingsSection.BadgeTone`**（[#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)，`TKCode.Arc.Blocks`）：以 `BadgeTone` 為區段的導覽徽章上色（「Needs attention」用 `Warning`，失敗的檢查用 `Danger`）。預設值 `Neutral` 保留現有外觀。
- **`SettingsRow.Details` 與 `SettingsRow.Leading`**（[#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)，`TKCode.Arc.Blocks`）：`Details` 可放置描述下方的任何內容，例如狀態行、錯誤或一排標籤（文字為小字且淡色）。`Leading` 可放置任何內容取代圖示方塊，例如 `Avatar`；它保留自己的尺寸，`LabelWidth` 會將它計算在內。`Icon` 不變。
- **`SettingsPage.SelectedValue`**（[#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)，`TKCode.Arc.Blocks`）：新的 `SettingsSection.Value` 可識別區段（列舉成員或路由鍵），頁面的雙向 `SelectedValue` 即為被選取區段的 `Value`，因此顯示的區段可以繫結到檢視模型屬性。設定 `SelectedValue` 會選取相符的區段。沒有 `Value` 的區段仍像以前一樣回報自己；`SelectedValueBinding` 則以其他方式讀取值。
- **`RadioGroup`、`RadioCards` 與 `ToggleGroup` 的公開項目容器**（[#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)）：`RadioGroupItem`、`RadioCard` 與 `ToggleGroupItem`（以及其基底 `TogglesItem`，只有程式庫本身會衍生它）皆為公開。資料繫結的項目運作方式與 Avalonia 的 `ListBoxItem` 相同：`arc|RadioGroupItem` 上的樣式或群組的 `ItemContainerTheme` 可以繫結項目的 `Description`、`Icon`、`Meta`、`IsEnabled` 與 `AutomationProperties.Name`，因此項目不必是 `RadioOption` 或 `ToggleGroupOption` 也能取得這些功能。每個容器都有自己的權杖（`RadioGroupItem.MinRowHeight`、`RadioCard.GlyphSize`，以及 `ToggleGroupItem.PressScale`、`PressDownDuration` 與 `PressUpDuration`，用於先前固定不變的按壓效果）；預設值保留現有外觀，既有的 `RadioGroup`、`RadioCards` 與 `ToggleGroup` 權杖 不變。
- **`WindowCaptionButtons`**（[#107](https://github.com/AIDotNet/TKCode.Arc/issues/107)）：最小化、最大化/還原與關閉，成為獨立的控制項，適用於內容延伸至頂端的視窗（`IsTitleBarVisible="False"` 的 `ArcWindow`）。可放在你自己的標題區任何位置：它們驅動所在的視窗，最大化時顯示還原，遵循 `CanResize`、`CanMaximize` 與 `CanMinimize`，驅動視窗時帶有系統角色（Windows 11 的 Snap Layouts），並保留已在地化的工具提示。`ShowMinimizeButton`、`ShowMaximizeButton` 與 `ShowCloseButton` 可隱藏按鈕，`IsPreview` 則只繪製按鈕而不驅動視窗。`TitleBar` 現在改用此控制項繪製其標題列按鈕；當 `CaptionButtons` 為 `System` 或 `None` 時，它會放棄這些按鈕的角色，讓視窗只保有一組按鈕。
- **`PageHeader.IsTitleBar`**（[#107](https://github.com/AIDotNet/TKCode.Arc/issues/107)，`TKCode.Arc.Blocks`）：`True` 讓頁首（而非內容）成為視窗的標題列：拖曳其空白部分、標題或說明會移動視窗，連按兩下則會最大化；麵包屑、精簡標題、操作、中繼資料列與標籤頁仍保留其點擊。在 Windows 上，頁首即為系統標題列，這些部分仍是使用者內容。`False`（預設值）不改變任何東西。
- **`ArcOverlayHost` 用於應用程式**（[#107](https://github.com/AIDotNet/TKCode.Arc/issues/107)，`TKCode.Arc.Core`）：文件不再說應用程式不需要它。將應用程式的內容放入覆蓋層主機，標題列放在旁邊，從內容開啟的對話方塊、抽屜或面板只會覆蓋主機，絕不會覆蓋標題列及其標題按鈕（見 Window caption buttons 頁面）。
- **`AvatarUpload` 以檔案開頭的位元組檢查檔案，並儲存編碼後的圖片**：挑選、拖放或載入的檔案，其類型先以開頭位元組判斷，再看檔名（更名為 `.png` 的 PDF 會被拒絕，檔名古怪的照片則不會），且在大小檢查之後進行；即使串流無法說明長度，讀取也會在 `MaxFileSize` 停止。新的 `Accept` 可縮小類型範圍（MIME 類型、`image/*` 或副檔名），選取器也會跟著調整；`LoadAsync(byte[], name)` 接受貼上的圖片或相機拍攝。`AvatarUploadRequest` 新增 `Bytes`、`ContentType`、`SuggestedFileName` 與 `OpenStream()`：儲存的正方形圖片依新的 `OutputFormat` 編碼（`Auto` 保留 PNG 格式，未知類型的圖片以 PNG 儲存，其他圖片以 JPEG 儲存；可選 `Png`、`Jpeg`），以及 `JpegQuality`（92），JPEG 以白色為底。沒有圖片時 `DisplayName` 會顯示首字母，`AllowRemove` 會隱藏移除按鈕，結果與以四分之一為單位的進度會透過即時區域播報，拖曳超出取景區邊緣時會產生阻力並彈回（儲存的裁切永遠不包含拉伸的部分）。預設值不變。文件新增了範例照片與失敗情況的範例。

- **`ToolDock`**（`TKCode.Arc.Special`，Docks and tabs）：用於畫布式編輯器的浮動工具或模式列。被選取的工具會位於色調上，色調以彈簧效果從上一個工具滑過來；名稱與快捷鍵提示標籤會滑過滑鼠或鍵盤焦點所在的工具（觸控時永不出現）；群組（`ToolDockItem.Items`）會從列中展開出其成員的托盤，並包在一條細線框內；徽章會滾動其計數，數字為 0 時消失；`CanReorder` 讓人們可用拖曳或 Alt+左/右鍵重新排列工具（`Reordered`）。`SelectedValue` 為雙向，`ItemChosen` 回報每次的選取；此列為單一 Tab 停駐點，並採用工具列的鍵盤模式。

### 變更

- **`TilePanel.IsAutoFill` 也從側邊與下方填補空隙**（[#112](https://github.com/AIDotNet/TKCode.Arc/issues/112)）：磚塊向右與向下成長後，每個仍為空的空隙都會提供給周圍的磚塊，因此右側或下方的鄰居也能覆蓋過去。磚塊仍不會移動、重疊或縮小，跨度上限依然有效。
- **`AvatarUpload` 從 `TKCode.Arc.Special` 移至 `TKCode.Arc`**（圖庫中的 Editors 群組，位於 `SignaturePad` 與 `FileDropzone` 之間）：命名空間、類別與其 API 不變，因此程式碼的編譯方式與以前相同，而 `UseArcControls()` 現在會註冊它（`UseArcSpecial()` 不再註冊）。其文件頁面從 Special › Inputs 移至 Components › Editors。
- **圖庫中的 Special › Navigation 現在稱為「Docks and tabs」**，列出 Share sheet、Action morph、Morph nav、Tool dock、Liquid tab bar 與 Orbit menu，`MagnifyDock` 也從 Playful 移入此處。原始碼資料夾、命名空間與 slug 不變。
- **破壞性變更：`OrbitMenu` 變成按下—拖曳—放開的選單。** 按下觸發鈕會展開圓弧；拖曳向某個動作並放開即觸發它（指標離開按鈕一小段距離後，朝向動作即已足夠），點按則讓圓弧保持展開，以供懸停與點擊。一個透鏡會滑到目標下方，靠近指標的動作會被吸向它，按鈕的標記會由三個點變成叉號，動作執行後變成勾號；一個膠囊會標示目標，指標不在任何動作上時顯示 `CancelText`，然後顯示該動作的 `DoneText` 1.4 s，若 `Announces` 開啟則會播報。新增：`Direction`、`Spread`、`CancelText`、`Announces`、`OrbitMenuAction.DoneText` 與 `Tone`（`OrbitMenuActionTone.Danger`）、`OrbitMenuActionEventArgs.Item`。遷移：`StartAngle` / `SweepAngle` 改為 `Direction`（圓弧的中央）與 `Spread`（其寬度；舊的預設值為 `Direction="-90" Spread="180"`）；`Glyph`、`ClosesOnInvoke` 與 `OrbitMenuAction.FocusRingBrush` 已移除（圓弧一律收合並確認，請處理 `ActionInvoked`；鍵盤焦點以透鏡顯示）；`Radius` 預設為 104；觸發鈕為 56 px，動作為 46 px；動作不再有工具提示。
- **破壞性變更：`LiquidTabBar` 以透鏡選取。** 選取項目是一個會滑向所選標籤的膠囊，途中採用其寬度而不拉伸，並以反色繪製它所覆蓋的內容，因此線條圖示會變成實心（`ActiveGlyph` 可繪製另一個）；舊標籤的文字立即消失，新標籤的文字則在透鏡到達時出現；透鏡會朝向被懸停的標籤傾斜，且可以被拖曳或輕彈。新增：`Labels`（`Active`、`Always`、`None`）、`LensBackground`、`LensForeground`，以及 `LiquidTabBarItem` 上的 `Value`、`Label`、`Glyph`、`ActiveGlyph`、`Badge`（變更時其數字會滾動）與 `BadgeLabel`。遷移：`Viscosity` 已移除；為每個項目設定 `Glyph` 與 `Label`（沒有圖示的項目為文字標籤）；`SelectedValue` 回報項目的 `Value`；滑鼠在放開時選取；上與下方向鍵不再移動選取；若要保留強調色透鏡，請將 `LensBackground` / `LensForeground` 設為 `Accent` / `AccentForeground`；`ItemsPanel`、`Padding` 與 `CornerRadius` 不再使用。
- **破壞性變更：`ShareSheet` 從自己的按鈕擴展為分享面板。** 單一形狀會從按鈕彈出為一個面板，包含項目的標題、連結與複製，一份存取層級清單，帶有等待中、完成與失敗狀態的頻道按鈕（`ChannelHandler`），以及近期聯絡人，其頭像會飛入「Send to」列；傳送會執行 `SendHandler`，失敗時顯示錯誤並保留面板原樣，成功時收縮為附有復原的確認卡片。寬度最多 520 px 時，面板會從底部升起，覆蓋在變暗的頁面上，並可向下拖曳關閉（`SheetOnPhones`），而 `Align` 決定哪一側保持不動。遷移：觸發鈕不再以 `Content` 設定（請設定 `Label` 與 `Glyph`）；`ShowAt`、`Presentation`、`Subtitle`、`Actions`、`ActionInvoked`、`Shared`、`ClosesOnShare` 以及標題與複製標籤屬性已移除（請改用 `Title`、`Labels`、搭配 `ChannelHandler` 的 `Channels`，以及 `SendHandler` 或 `Sent`）；`People` 持有 `ShareSheetPerson`；`LinkCopied` 傳遞 `ShareSheetLinkCopiedEventArgs`。
- **破壞性變更：`ActionMorph` 從按鈕變為選單、表單與勾號。** 56 px 的按鈕會先展開為一個簡短的建立項目選單（每列有說明與字母快捷鍵，並帶有滑動的反白），再展開為所選動作的表單（單行或多行欄位、可選的選項，可按 Enter 或 Ctrl/⌘+Enter 送出），最後摺回按鈕並以繪製的勾號收尾；加號會在 `ResetAfter`（1.6 s）後回來。`SubmitHandler`（或 `Submitted`）負責儲存，空白送出會抖動，失敗的送出會保留草稿並顯示錯誤，每個動作都會記住其未送出的文字，`Corner` 決定表面展開的方式。遷移：請在 `Actions` 中將每個面板描述為 `ActionMorphAction`（`Title`、`Placeholder`、`IsMultiline`、`Choices`、`SubmitLabel`、`SuccessLabel`、`EmptyHint`），而非以內容描述；`Glyph`、`Variant`、`CollapsesOnOutsidePress`、`ShowsCloseButton` 與 `ActionMorph.Closes` 已移除；此控制項在佈局中佔用 56 × 56，並將其表面繪製於鄰近項目之上，因此請將它放在 `Panel` 中位於角落的最後一個。
- **破壞性變更：`MorphNav` 是網站導覽列。** 單一表面容納品牌、可帶有滑動反白的項目、搜尋與一個主要動作；帶有連結的項目會讓導覽列展開為其面板（連結分為一欄或兩欄，可選的功能區如 `MorphNavStory` 與頁尾），相鄰項目的面板會從其側邊滑入，懸停 60 ms 後開啟、180 ms 後關閉，搜尋從導覽列本身開啟（空白查詢時顯示建議，最多六個排序後的結果），`IsCompact` 讓導覽列更緊湊，而當導覽列窄於 `CollapseBelow`（720 px）時，項目會收合為單一的選單項目。遷移：`MorphNavSection` 是 `MorphNavItem`（`Header` → `Label`，另加 `Value`）；`MorphNavLink.Text` / `Glyph` / `Tag` 是 `Label` / `Icon` / `Href`；`Title` / `Mark` 是 `BrandName` / `BrandMark`；`CurrentLink` 是 `Current`（項目的 `Value`）；`LinkInvoked` 是 `Navigate`（`MorphNavNavigateEventArgs`）；`IsOpen`、`Open()`、`Close()` 與 `Toggle()` 是 `Open(value)`、`ClosePanel()` 與 `OpenValue`；導覽列的 `Footer` 移至 `MorphNavItem.Footer`；`PanelWidth` 與 `CloseLabel` 已移除。

### 修復

- **Avatar 狀態點大小**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：圓點現在依文件所述跟隨頭像的尺寸（`Small` 為 8 px 加 1.5 px 的圓環，`Medium` 為 10 px，`Large` 為 12 px，`XLarge` 為 14 px），忙碌橫槓在所有尺寸下都橫跨圓點。先前每個頭像都繪製 10 px 的中型圓點：舊範本中的區域值隱藏了尺寸樣式。
- **`InlineEdit` 多行保留空間**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：多行欄位現在如文件所述為其堆疊的儲存與取消按鈕保留 38 px，而非 66 px，因此文字換行的位置會再往後 28 px。範本本身的內距曾隱藏多行樣式。
- **`OrbitMenu` 首次開啟**：菜單第一次開啟時，動作會先短暫顯示在圓弧上的位置，然後落回觸發鈕再重新展開；現在它們只會從觸發鈕離開一次。

## 1.1.0-preview.4（2026-11-11）

來自遷移到 Arc 的應用程式的回饋（#102–#110）：`PageHeader`、`Dialog`、`CommandPalette`、`Avatar`、`EmptyState`、`InlineEdit`、`CodeBlock` 與 `Tooltip` 新增了選項，並修正了 `Table`、`ToggleGroup`、`SettingsGroup`、Mobile `ListGroup`、強制回應覆蓋層、`Gauge` 與 `ArcWindow` 的問題。與 1.1.0-preview.3 相比沒有破壞性變更。安裝時使用 `--version 1.1.0-preview.4`（或 `--prerelease`）。

### 新增

- **適合設定頁與側欄的 `PageHeader`**（[#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)，`TKCode.Arc.Blocks`）：`IsHeaderOnly="True"` 只顯示頁首，沒有標籤頁、分隔線與捲動區，用作頁面頂端的標題與操作列；`Size="Small"` 是精簡頁首（`TypeXL` 標題，周圍留白較小）；`PageHeaderAction.IsVisible="False"` 隱藏操作的按鈕與選單列，而不是讓它們變淡。
- **`Dialog.ShowHeader`**（[#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)）：設為 `False` 時隱藏標題列（標題、說明、關閉按鈕與分隔線），適合自帶標題的對話方塊。`Title` 仍是無障礙名稱。
- **由應用程式提供結果的 `CommandPalette`**（[#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)，`TKCode.Arc.Blocks`）：在面板或對話方塊上設定 `IsFilteringEnabled="False"`，會依原樣列出 `ItemsSource`，適合自行篩選與排序結果的應用程式。`CommandPaletteDialog` 新增 `Query`（雙向）與 `ActiveItem`，在對話方塊第一次開啟前就能讀取。從程式碼設定的查詢會把游標放在結尾。
- **更多頭像上線狀態**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`AvatarStatus` 新增 `Busy`（危險色，圓點上帶一條橫槓）、`Away`（警告色）與 `Connecting`（以不透明度呼吸的空心圓環，關閉動態效果時靜止）。每種狀態都是頭像無障礙名稱的一部分。
- **`EmptyState.Size`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`Small` 是用於清單欄與卡片的精簡空狀態（32 px 圖示區塊，上下各 16 px，間距較緊湊），在任何視窗寬度下都生效。
- **`InlineEdit.Labels`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`InlineEditLabels` 物件可在地化螢幕閱讀器聽到的所有文字：「Saving …」與「… saved」播報、儲存與取消按鈕的名稱以及說明文字。英文預設值不變。
- **程式碼中的 diff 著色**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：語言為 `diff` 或 `patch` 時，`CodeBlock`、Markdown 程式碼圍欄與 RTF 編輯器的程式碼區塊會把新增行顯示為成功色、刪除行顯示為危險色，檔案標頭與區塊標頭顯示為次要文字顏色。之前這些行借用了數字色與字串色。文件中說明了 `text` 與 `plaintext` 顯示為純文字。
- **`Tooltip.ShowOnDisabled`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：在停用的控制項上顯示工具提示，例如說明按鈕為何不能使用。停用的控制項收不到指標輸入，因此工具提示改為追蹤指標是否位於控制項範圍內。之前 Tooltip 文件說這已經可以使用，實際上並不能。

### 修正

- **小尺寸的 `Gauge`**：數字現在隨圓環縮放（最大尺寸時為 `Type3XL`），因此在小錶盤上也不會超出圓環；位於圓環中心的是數字的墨跡而不是行框，因此數字不再偏上。
- **Windows 上 `ArcWindow` 的上邊框**（[#102](https://github.com/AIDotNet/TKCode.Arc/issues/102)）：用戶端區域延伸到標題列時，DWM 不繪製視窗頂端的邊框線，因此視窗在 Windows 上處於一般狀態時會自行以 `Border` 顏色畫出這條線（`:top-edge` 虛擬類別）。四條邊一致；用 `ArcWindow:top-edge /template/ Border#PART_Root` 上的樣式可以移除它。
- **未配置版面時更換資料來源的 Table**（[#103](https://github.com/AIDotNet/TKCode.Arc/issues/103)）：`Table` 在隱藏或不在視覺化樹狀結構上時更換了 `ItemsSource`，之後切換主題（例如頁面重新顯示時）不再擲回 `ArgumentOutOfRangeException`。列會等到下一次配置版面再讀取新的資料來源。
- **使用 `ListItem` 範本的 `ListGroup`**（[#104](https://github.com/AIDotNet/TKCode.Arc/issues/104)，`TKCode.Arc.Mobile`）：當 `ItemTemplate` 的根是 `arcm:ListItem` 時，這一列直接作為容器，不再套第二層，因此可以在範本中繫結 `Title`、`Subtitle`、`Command` 等列屬性。
- **使用自訂 `SelectedValueBinding` 的 `ToggleGroup`**（[#105](https://github.com/AIDotNet/TKCode.Arc/issues/105)）：`SelectedValues`、`SelectedValue` 與 `ValueChanged` 事件回報的是繫結取出的值而不是項目本身，雙向繫結的 `SelectedValue` 在控制項顯示時也不再被覆寫。
- **由 `ItemsSource` 產生列的 `SettingsGroup`**（[#106](https://github.com/AIDotNet/TKCode.Arc/issues/106)，`TKCode.Arc.Blocks`）：第一列上方不再多一條細線，範本產生的列上設定的 `ColumnSpan` 在第一次配置版面時就生效。
- **邏輯樹狀結構中的強制回應內容**（[#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)）：`Dialog`、`Drawer` 或 `BottomSheet` 的內容在 `GetLogicalDescendants()` 中只出現一次（位於覆蓋層之下），不再出現兩次。

## 1.1.0-preview.3（2026-11-10）

效能更新：應用程式可以限制持續循環重繪的頻率。與 1.1.0-preview.2 相比沒有破壞性變更。安裝時使用 `--version 1.1.0-preview.3`（或 `--prerelease`）。

### 新增

- **`ArcMotion.MaxFrameRate`**（`TKCode.Arc.Core`）：可繼承的附加屬性，限制元素之下每個 `LiveLoop`（吉祥物、骨架畫面脈動、閃光、即時指示點）每秒最多推進的次數。每次推進傳入自上次以來經過的時間，因此動作速度不變，略過的影格不繪製任何內容。預設值 0 與之前一樣每影格推進。在始終顯示的小視窗上設定它，例如 `arc:ArcMotion.MaxFrameRate="24"`，緩慢的裝飾動態效果就不會再以顯示器的完整影格率重繪視窗。

## 1.1.0-preview.2（2026-11-10）

NativeAOT 修正：使用 `Sidebar` 的應用程式發布時不再出現修剪警告。與 1.1.0-preview.1 相比沒有破壞性變更。安裝時使用 `--version 1.1.0-preview.2`（或 `--prerelease`）。

### 修復

- **NativeAOT 下的 `Sidebar`**（[#100](https://github.com/AIDotNet/TKCode.Arc/issues/100)）：應用程式使用 `Sidebar` 時，`TKCode.Arc.Blocks` 不再產生修剪警告（IL2026 / IL3053）。新增的 `LabelMemberBinding`、`KeyMemberBinding`、`IconMemberBinding`、`BadgeMemberBinding`、`IsEnabledMemberBinding` 與 `ChildrenMemberBinding` 以編譯繫結對應 `ItemsSource` 的資料，例如 `LabelMemberBinding="{Binding Title, DataType={x:Type local:MenuNode}}"`。字串形式的 `*Member` 路徑仍可使用，但透過反射；修剪與 NativeAOT 應用程式請改用 `*MemberBinding` 屬性。

## 1.1.0-preview.1（2026-11-10）

1.1.0 的首個預覽版：`TKCode.Arc` 新增控制項，`TKCode.Arc.Special` 新增分組，新增 58 個區塊，影片套件發布到 NuGet，並且無需等待 Arc 新版即可在 Avalonia 12 內升級。與 1.0.0 相比沒有破壞性變更。安裝時使用 `--version 1.1.0-preview.1`（或 `--prerelease`）；本版本新增的 API 在 1.1.0 之前仍可能變化。

### 新增

- **影片發布到 NuGet**：發布 `TKCode.Arc.Video`、`TKCode.Arc.Video.Native` 和 `TKCode.Arc.Video.Browser`。`VideoPlayer` 和 `VideoSurface` 在桌面上透過 Media Foundation、AVFoundation 或 GStreamer 播放，在 WebAssembly 中使用瀏覽器的 video 元素（`UseArcVideo()`、`ArcVideoNative.Use()`、`ArcVideoBrowser.UseAsync()`）。
- **`TreeSelect`**（[#80](https://github.com/AIDotNet/TKCode.Arc/issues/80)）：基於樹的選擇框，可單選一個節點或勾選多個，支援三態核取方塊、決定回傳哪些節點的 `CheckStrategy`、保留每個符合項路徑的搜尋、標籤，以及可容納數千節點的虛擬化列。
- **`Sticky`**（[#84](https://github.com/AIDotNet/TKCode.Arc/issues/84)）：附加屬性，讓捲動頁面中的任意元素捲到頂端後固定在那裡，類似 CSS `position: sticky`，支援位移、`IsStuck` 狀態和 `StuckChanged` 事件。
- **`BackToTop`**（[#67](https://github.com/AIDotNet/TKCode.Arc/issues/67)）：清單或動態消息捲動超過門檻後出現的圓形按鈕，點擊後平滑捲回頂端；可自行放置，也可用 `arc:BackToTop.IsAttached` 附加到角落。
- **更多控制項**：`Rating`（半星、清除、唯讀、自訂形狀）、`ToggleGroup` 與 `SlotText`、`RangeHistogramSlider` 與 `RulerSlider`、`OnboardingChecklist`，以及 `SplitBar`（圖表）、`MetricTicker`（卡片）和 `PresenceStack`（頭像）。
- **特殊元件**（`TKCode.Arc.Special`，僅根據名稱獨立設計）新增分組：玻璃（`GlassCard`、`GlassMenu`、`GlassSegmented`、`GlassTabBar`）、導覽（`MorphNav`、`LiquidTabBar`、`OrbitMenu`、`ActionMorph`、`ShareSheet`）、相片（`ProductGallery`、`LightboxGallery`、`PhotoGrid`、`CoverFlow`）、資料（`BookingPill`、`ActivityRings`、`TimeDial`、`DateReel`）、小工具（`KeycapKeyboard`）、輸入（`EmojiPicker`、`AvatarUpload`、`ConfirmPopover`、`UndoToast`）、出版（`MegaMenuMorph`、`TocProgress`、`ShareAccess`），講解動畫 `DnsResolution`、`ModelTraining` 和 `BranchGraph`，以及 `SandText`、`TypewriterTerminal`、`PrizeWheel`、`MagnifyDock` 和 `ImageTrail`。
- **區塊**（`TKCode.Arc.Blocks`）：行銷區塊（`HeroSection`、`FaqSection`、`ContactSection`、`StatsBand`、`BlogGrid`、`ComparisonTable`、`ChangelogFeed`、`LogoMarquee`、`HeroSignup`、`TeamShowcase`、`StudioPerspectives`、`ScrollStory`、`SpotlightGrid`、`FeatureBento`）；AI（`AgentRun`、`ResearchRun`、`AiInlineEdit`、`AgentTasks`、`AgentApprovals`、`AgentRoutines`、`AgentOrchestrator`、`AgentBuilder`、`AgentGallery`、`McpServers`、`KnowledgeBase`、`EvalSuite`、`AiInsightCard`、`AiFeatureLaunch`、`AiSearchBar`、`AiSetupWizard`、`CatchUp`、`SmartScheduler`）；支援（`SupportConversation`、`SupportWidget`、`InboxTriage`、`FeedbackBoard`、`HelpCenter`、`FeatureVoting`、`ActivityFeed`）；商務與金融（`WalletCard`、`SpendAlert`、`InvoiceStudio`、`DeliveryTracker`、`ProductListing`、`ProductDetail`、`SeatMap`）；分析與專案（`CallInsights`、`LeadScoring`、`AccountHealth`、`GoalTracker`、`PivotBuilder`、`TaskBreakdown`）；應用程式外殼與驗證（`DocsSidebar`、`InboxSidebar`、`SelectionToolbar`、`TwoFactorSetup`、`OnboardingSurvey`、`MagicLinkSignIn`）。
- **`Sidebar.ExpandedWidth`**（區塊，[#92](https://github.com/AIDotNet/TKCode.Arc/issues/92)）：側邊欄展開時的寬度，收合動畫從這裡彈出並彈回。

### 變更

- `GhostMascot`、`CubeMascot`、`AiMascot`、`LiquidTabBar`、`AiSpark` 和 `RadarChart` 每幀的記憶體配置大幅減少，外觀不變。

### 修復

- 各個套件不再把 Avalonia 鎖定為一個確切版本（[#97](https://github.com/AIDotNet/TKCode.Arc/issues/97)）：現在接受 Avalonia 12.1.5 及任何更高的 12.x 版本，應用程式可以在 12 版本內升級 Avalonia，無需等待 Arc 發布新版。
- 減少動態效果時載入指示器不再凍結（[#93](https://github.com/AIDotNet/TKCode.Arc/issues/93)）：旋轉圖示和流動線條保持靜止，改為透明度呼吸。
- `Dialog`、`Drawer`、`BottomSheet` 和 `Tooltip` 的圓角下方不再露出深色直角（[#75](https://github.com/AIDotNet/TKCode.Arc/issues/75)）。
- `Sidebar`（區塊）調整大小後可以再次收合，標題中置中的內容保持置中，內建文字跟隨 Arc 語言（[#92](https://github.com/AIDotNet/TKCode.Arc/issues/92)）。請設定 `ExpandedWidth` 而不是 `Width`。
- 指標停留在觸發項上時，`MegaMenuMorph` 不再反覆開啟和關閉。
- `TextFilterBox` 與 `NumberFilterBox` 的輸入框不再重疊或被裁切：過長的標籤會換行，空間較窄時標籤移到輸入框上方。
- `Table` 的緊湊手機版面比列內距更窄時不再擲回 "Invalid Arrange rectangle"，`ChatThread` 氣泡跟隨主題的圓角風格。
- Windows 圖庫應用程式在 21H2 之前的 Windows 10 上可以再次啟動（#76）。

## 1.0.0（2026-11-08）

TKCode.Arc 的首個正式版：以原生 Avalonia 12 控制項呈現 Arc 的視覺語言和彈簧動效，並提供頁面級區塊、資料表格、工作流程畫布、停靠版面、終端機、PDF 檢視器和音訊播放。目標框架為 `net8.0`、`net10.0` 和 `net11.0`，基於 Avalonia 12.1.4（`TKCode.Arc.Terminal` 為 `net10.0` 和 `net11.0`）。

### 穩定性

從這個版本起，Arc 按語意化版本發行，不再帶 `-preview` 後綴：破壞性 API 變更只在新的主版本中出現，並在更新日誌中列出。所有套件以同一版本一起發行，請讓它們保持同一版本。安裝時不再需要 `--prerelease`。

### 套件

以下 21 個套件發行到 NuGet：`TKCode.Arc`、`TKCode.Arc.Core`、`TKCode.Arc.Foundation`、`TKCode.Arc.Fonts`、`TKCode.Arc.Icons.Lucide`、`TKCode.Arc.Blocks`、`TKCode.Arc.AdvancedCharts`、`TKCode.Arc.Special`、`TKCode.Arc.Workflow`、`TKCode.Arc.Dock`、`TKCode.Arc.Terminal`、`TKCode.Arc.Audio`、`TKCode.Arc.Audio.Native`、`TKCode.Arc.Audio.Browser`、`TKCode.Arc.Pdf`、`TKCode.Arc.Pdf.Native`、`TKCode.Arc.Pdf.Browser`、`TKCode.Arc.Themes.Pixel`、`TKCode.Arc.Themes.Corners`、`TKCode.Arc.Mobile`、`TKCode.Arc.Templates`。

### 從 0.4.0-preview.6 升級

對同樣發行過 0.4.0-preview.6 且有 `net10.0` 建構的 11 個套件（`TKCode.Arc`、`.Core`、`.Foundation`、`.Blocks`、`.AdvancedCharts`、`.Special`、`.Workflow`、`.Dock`、`.Mobile`、`.Terminal`、`.Audio`）做了 API 比對，沒有發現破壞性變更。但有一點可能影響你：許多並非一直顯示的部件不再放在控制項範本中，而是在首次使用時由程式碼建立。自訂 `ControlTheme` 或查詢這些 `PART_` 名稱的程式碼需要處理部件不存在的情況。請從安裝命令中去掉 `--prerelease`。

### 新增

- **Gallery 改為產品官網**：首頁不再展示元件和專案，改為介紹 TKCode：做什麼、規模數字、可以做什麼、做事方式、三條命令上手、執行環境和 AI 支援，背景是即時點陣。其餘內容放到兩個新頁面：`/components`（元件、區塊、特效、行動端按標籤切換，可篩選）和 `/projects`（StreamMark、Jaunt、Spyglass）；StreamMark 另有 `/streammark`。頂列改為元件、開源專案、文件，右側改用圖示按鈕。頂部贊助橫條不變。
- **Gallery 的 Web 版與桌面版**：網站說明自身執行在 WebAssembly 中、效能不代表桌面版，並按訪客系統優先列出最新版本的安裝套件。桌面版新增設定選單，包含外觀、語言和關於（版本號、更新檢測、開源授權、原始碼和第三方聲明），首頁改為顯示更新狀態。
- **Gallery 適配手機**：寬度小於 760 像素時側邊欄改為抽屜，文件頁和首頁使用手機邊距，各區塊改為縱向排列。
- **特殊元件 › 趣味**（`TKCode.Arc.Special`，參考 Arc Pro 行為與動效的原創設計）：`TicketTear`，一張活動門票，票根隨手沿齒孔一孔一孔撕開，然後掉落。Enter、Space 或 `IsTorn` 會自動撕完。
- **PDF**（新套件 `TKCode.Arc.Pdf`、`TKCode.Arc.Pdf.Native` 和 `TKCode.Arc.Pdf.Browser`；issue #51）：`PdfViewer` 從檔案、位元組、資料流或位址開啟 PDF，側邊欄帶縮圖和目錄，支援帶計數和醒目提示的搜尋、文字選取和複製、連結（外部連結只接受 `http`、`https` 和 `mailto`）、密碼表單或 `PasswordRequested` 事件，以及載入和失敗狀態。`arc:Pdf.Source` 在一般 `PageViewer` 中只顯示頁面。桌面上由 PDFium 繪製（`ArcPdfNative.Use()`，在處理程序內，Windows、Linux 和 macOS 的 x64 與 arm64），瀏覽器中由 pdf.js 繪製（`await ArcPdfBrowser.UseAsync()`）。沒有後端時文件會失敗並給出提示，絕不偽造頁面。需要了解的限制：沒有內嵌中日韓字型的文件依賴本機字型，不支援觸控拖曳選取，純文字網址只有在 PDFium 下才是連結，瀏覽器套件不含 Liberation 字型。文件和範例提供英文、簡體中文和繁體中文。
- **`PageViewer`**（`TKCode.Arc`，媒體；issue #51）：縮放、平移並翻閱圖片（`ItemsSource`）或按需繪製的頁面（`IPageSource`），可連續或單頁顯示，帶適應模式、工具列，以及讓你在頁面上自行繪製和接收指標輸入的 `PageLayer`。一個自繪表面只繪製可見頁面。文件和範例提供英文、簡體中文和繁體中文。
- **範本**（新套件 `TKCode.Arc.Templates`）：`dotnet new install TKCode.Arc.Templates` 後，以 `dotnet new tkcode-arc` 建立桌面應用程式，或以 `dotnet new tkcode-arc-xplat` 建立同時面向桌面與瀏覽器（WebAssembly）的應用程式。提供四種版面配置（`--layout blank|sidebar|header|dock`），以及這些選項：使用 CommunityToolkit.Mvvm 的 MVVM（`--mvvm toolkit`）、相依性插入（`--di`）、儲存偏好設定（`--settings`，預設開啟：外觀、強調色、視窗位置與版面配置狀態會在下次啟動時還原）、本地化（`--i18n`：English、简体中文與繁體中文的 `.xlf` 檔案加上語言切換；`--ui-language` 選擇介面文字的語言）、Headless 測試專案（`--tests`）、Arc 標題列（`--custom-titlebar`）、`--framework` 與 `--accent`。項目範本可加入頁面（`tkcode-arc-page`）、視窗（`tkcode-arc-window`）、可等待結果的對話方塊（`tkcode-arc-dialog`），以及附 Token 類別與佈景主題檔的 Arc 風格控制項（`tkcode-arc-control`）。另有三個範本從完整的應用程式開始，由 Arc 的 Block 組成，範例資料放在服務介面後面，附 MVVM 與相依性插入：`tkcode-arc-admin`（登入、儀表板、附搜尋、篩選、分頁與詳細資料抽屜的客戶表格、團隊與角色、帳單、設定、命令面板）、`tkcode-arc-ai-chat`（對話清單加上 `AiChat`，回覆由範例 responder 串流產生，可換成你的模型用戶端；對話在兩次執行之間保存）與 `tkcode-arc-devtool`（停靠版面配置：檔案總管、編輯器索引標籤、屬性表格、建置輸出與問題清單，開啟的檔案隨版面配置還原）。此外還有 `tkcode-arc-workflow`（步驟面板、可復原的流程畫布、小地圖與屬性檢查器、模擬執行、JSON 匯入匯出）、`tkcode-arc-projects`（看板、甘特時間軸、週行事曆、發行檢查清單）與 `tkcode-arc-analytics`（KPI 下鑽、營收、留存分群、用量預測、服務狀態）。`tkcode-arc-lib` 用於開始撰寫自己的控制項程式庫：範例控制項及其設計 Token 與佈景主題、`Use<Name>()` 註冊、Headless 測試與範例應用程式，可直接 `dotnet pack`。新增的 **範本** 指南列出了全部內容；安裝指南新增「從範本開始」一節。
- **`EnumSelector`**（`TKCode.Arc`；issue #56）：將列舉成員列為 `RadioGroup`，`[Flags]` 列舉則列為 `Checkbox`，`SelectedEnum` 支援雙向繫結。成員資料來自 Foundation 為標記 `[EnumMetadata]` 的列舉新增的產生器，不使用反映。
- **`FluidTabControl`、`FluidTabItem`**（`TKCode.Arc`；issue #60）：與捲動連動的索引標籤。選擇索引標籤會平滑捲動到對應區段，捲動時會選取錨線所在區段的索引標籤。
- **進階圖表**（`TKCode.Arc.AdvancedCharts`）：`Sunburst`、`SankeyFlow`、`FunnelChart`、`RadarChart`（issue #66：多邊形格線、可調填色透明度）、`RealtimeStream` 和 `RaceBarChart`。文件和範例提供英文、简体中文和繁體中文。
- **版面面板**（`TKCode.Arc`，新增 Layout 群組）：`WaterfallPanel`（不同高度的卡片排入等寬的欄）、`TilePanel`（開始畫面式動態磚，可跨列跨欄並佔據第一個空位）和 `CyclicPanel`（首尾無縫循環的清單）。
- **`TransferBox`**：在兩個清單之間移動項目，可逐一、依選取或全部移動，支援全選、搜尋，並直接修改繫結的集合。
- **`NumberFilterBox`、`TextFilterBox`**：各表示一個篩選條件。數字框有核取方塊、運算子和值，可設容差；文字框支援包含、開頭是、結尾是、等於、規則運算式和區分大小寫。
- **Gallery 社群區域**：首頁和 README 顯示 QQ 群 QR 碼和群號，群號可以複製。

### 變更

- **全庫效能最佳化**：控制項中尚未顯示的部分（焦點環、Info 徽章層、選取選單等）改為首次使用時建立，控制項很多的表單建構量大幅減少。佈景主題改用虛擬類別而不是屬性選取器，每畫格繪製的標籤重複使用已排版的 `TextLayout`，表格保留已排版的儲存格文字，`TerminalView` 快取已算繪的列，動效引擎、內容切換、強制回應呈現、滾動數字、調色盤和權杖查詢的記憶體配置也減少了。這些變更的目標是保持動效和外觀不變。
- **圖片**：`ArcImageHeader` 從檔案標頭讀取圖片尺寸，遠大於顯示區域的圖片可以直接解碼到該尺寸。
- **`GanttTimeline`**：縮放 60 個工作時，每畫格配置從約 1.8 MB 降到約 100 KB，檢視外的列、橫條和箭頭不再繪製。
- **Gallery 瀏覽器版啟動**：音訊和視訊模組只在有播放器的頁面載入，中文訪客在首個畫格前就取得字型，API 說明在首次顯示時依語言載入，側邊欄在頁面首次需要時才建構。
- **Gallery**：更換桌面圖示；關於頁只在預覽建構上顯示預覽徽章。
- `tkcode-arc-lib` 範本的初始版本從 `0.1.0-preview.1` 改為 `0.1.0`。

### 變更

- 相依套件升級為 Avalonia 12.1.5 與 StreamMark 0.1.2。

### 修正

- **`ThemeSwitcher`**（issue #74）：過渡開始前不再閃現新佈景主題。現在從佈景主題開始套用的那一刻起，視窗快照就覆蓋整個視窗，四種過渡都已修正。
- **`Tooltip`**：作為提示內容傳入的控制項會顯示控制項本身，不再顯示型別名稱。
- **`GanttTimeline`**（#72）：在 560 高的區塊中，圖表不再遮住工具列和頁尾。兩個方向的捲軸與圖表同步，今日線位於橫條下方，箭頭在一天間隔和摺疊階段上走線正確，懸停時醒目提示列、橫條和箭頭。
- **`SankeyFlow`**：粒子避讓的標籤清單不再因疊加層單獨重繪而不斷增長。
- **進階圖表標籤**：`RaceBarChart` 的標籤在超越時淡出而不是重疊，`SankeyFlow` 的粒子避開文字，`RadarChart` 的內環在淺色背景上保持可見，`Sunburst` 圖例占比一律顯示一位小數。
- **`InstallSnippet`**：修正接續未在發送器上執行時醒目提示會永久懸置的問題。
- **`InkFluid`**：控制模擬節奏，讓 UI 執行緒可以閒置。
- **範本**（#70）：修正產生的 `admin`、`devtool`、`workflow`、`ai-chat`、`projects`、`sidebar` 和 `header` 應用程式中的版面問題，如文字被裁切、表格欄未對齊、頂端列按鈕被拉伸。
- **Gallery 瀏覽器版**：macOS 瀏覽器上的中文輸入法可以正常組字，先前字母會落入文字框並中斷組字。這項修正以模擬組字驗證過，尚未在真實的 macOS 輸入法上驗證。
- **視訊**（在儲存庫中，尚未發行到 NuGet）：Windows 上沒有取得畫格時（如視窗最小化）播放不再停止，`VideoSurface` 正確讀取 Media Foundation 材質的方向。新增 `Stop`、內嵌文字軌以及 iOS 和 Android 後端。
- **`TKCode.Arc.Templates` 0.4.0-preview.6 無法安裝**：該套件發行時範本檔案已移動，但指向它們的 `template.json` 沒有更新，`dotnet new install` 回報錯誤（`MV012: Source ... does not exist`）。請使用此版本或更新版本。
- **Lucide 圖示**：路徑以移動命令緊接直線開頭的 32 個圖示（`UserCog`、`FileCog`、`ServerCog`、`Coins`、`Watch`、`ZapOff` 等）首次顯示時擲回 “Invalid double value”：產生器把 `16.53.923` 讀成了一個數。現在有測試剖析每個圖示的路徑。

### 已知限制

- `TKCode.Arc.Mobile` 在桌面的手機框架中預覽，尚未在 Android 或 iOS 實機上驗證。
- `TKCode.Arc.Video`、`.Video.Native` 和 `.Video.Browser` 保留在儲存庫中，在 Windows 和實機驗證完成前不發行到 NuGet。
- `PdfViewer`：未嵌入中日韓字型的文件依賴本機字型，不支援觸控拖曳選取，純文字網址只有在 PDFium 下才是連結，瀏覽器套件不含 Liberation 字型。

## 0.4.0-preview.6（2026-11-08）

新增 8 個定價區塊、`dotnet new` 範本套件、SettingsGroup 多欄配置，以及瀏覽器原生影片呈現。

### 新增

- **區塊 › 定價**（`TKCode.Arc.Blocks`）：`PlanComparison`（移植自 Arc：帶月付/年付切換的方案卡片，價格滾動切換，突顯推薦方案並附功能比較表），以及參考 Arc Pro 行為的 7 個原創設計：`PricingCalculator`（依席位滑桿與計費切換定價的方案卡片，推薦徽章滑向合適的方案）、`UsagePricing`（拖曳席位與流量，方案名稱變形、預估金額計數到新總額）、`CartDrawer`（商品飛入購物車、數量滾動，側邊抽屜含步進器、免運費進度列與結帳）、`CheckoutSummary`（優惠碼變為可移除的標籤，折扣與稅額列滑入，總額滾動，付款按鈕經處理中到已付款）、`LiveCheckout`（訂閱結帳，摘要隨每次修改即時重算並展開為收據）、`SeatManager`（頭像列、席位用量條、帶按比例計費的步進器、確認步驟，以及可重寄或撤銷並能復原的邀請）和 `CreditTopUp`（餘額與用量圖、預設儲值包、自訂金額滑桿、自動儲值，新餘額像里程表一樣滾入）。文件與範例提供 English、简体中文與繁體中文。
- **範本**（新套件 `TKCode.Arc.Templates`）：`dotnet new install TKCode.Arc.Templates` 後執行 `dotnet new tkcode-arc`，支援 `--layout blank|sidebar`、`--mvvm none|toolkit`（使用 CommunityToolkit.Mvvm 的 ViewModel 與編譯繫結）、`--settings`（預設開啟：外觀、強調色、視窗位置與側邊欄的收合狀態會在下次啟動時還原）、`--framework` 與 `--accent`。項目範本可加入頁面（`tkcode-arc-page`，可附 ViewModel）、視窗（`tkcode-arc-window`）、可等待結果的對話方塊（`tkcode-arc-dialog`），以及附 Token 類別與佈景主題檔的 Arc 風格控制項（`tkcode-arc-control`）。安裝指南新增「從範本開始」一節。
- `SettingsGroup` 可依固定或自適應欄數排列列（`Columns`、`MinColumnWidth`、`ColumnSpacing`、`RowSpacing`、附加屬性 `ColumnSpan`），並向列共用 `LabelWidth`、`ContentAlignment` 與 `ContentSpacing`，列可個別覆寫。預設仍為單欄配置。
- `VideoPlayer.BrowserPresentation="Native"` 在瀏覽器中改用瀏覽器內建的 video 元素：不必複製影格，瀏覽器能播放的格式都可用（例如 Safari 中的 HLS）。此時控制列位於畫面下方，字幕由瀏覽器顯示。
- `VideoPlayer` 的系統全螢幕在瀏覽器中也可用（Fullscreen API）；透過視窗管理員或 Esc 離開全螢幕時，播放器也會一併離開全螢幕。

### 修正

- Linux 影片（GStreamer）：事件依發生順序送達 .NET；事件批次已滿時捨棄進度事件，而不是狀態、錯誤或結束事件。
- 影片（原生後端）：在其他執行緒讀取影格時載入或釋放，不再釋放正在讀取的影格；上一個媒體的錯誤保留其錯誤訊息。

## 0.4.0-preview.5（2026-11-08）

新增 14 個 Special 元件：介面（Surfaces）、音訊與影片、載入器；Gallery 頁面開啟更快。

### 新增

- **Special 元件 › 介面**（`TKCode.Arc.Special`）：`SheetStack`（逐層升起、帶景深的下鑽面板，下拉關閉，寬螢幕上變為疊放對話框）、`WalletStack`（拉絲金屬、扭索紋黑、霧面玻璃與彩色的支付卡，可展開、輕掃切換並抽出檢視餘額與近期交易）、`ControlCenter`（快速設定磚變形為詳細資訊，專注計時轉盤與橡皮筋式音量和字級滑桿）、`HoloCard`（隨指標透視傾斜、帶全像箔片、亮粉與眩光並可翻面的卡片）、`CardToArticle`（故事卡片變形為完整文章，下拉縮回）和 `LinkUnfurl`（把貼上的網址變成連結、顯示載入並展開為預覽卡片的輸入框）。
- **Special 元件 › 音訊與影片**（`TKCode.Arc.Special`）：`VoiceOrb`（會呼吸、泛起漣漪、旋轉與脈動的語音模式球體，附 `VoiceTranscript` 即時字幕與 `VoiceControls` 通話控制項）、`NowPlaying`（迷你播放列變形為帶波形拖曳列的完整播放器，附 `NowPlayingLevels`）和 `VoiceRecorder`（錄入即時波形、回放拖曳，再以語音氣泡傳送）。音訊為模擬資料，經屬性與事件接入，套件不依賴任何音訊程式庫。
- **Special 元件 › 載入器**（`TKCode.Arc.Special`）：`StretchRefresh`（以滑鼠、觸控或滾輪下拉重新整理）、`MorphLoader`（四筆在圓點、長條、圓環與方塊間變形，並收成勾號或叉號）、`SkeletonMorph` 與 `MorphBlock`（骨架畫面逐塊伸展為載入完成的內容）、`BlackHole`（把項目捲入奇點的刪除轉場，復原時旋出還原）和 `ChargeSession`（即時充電卡片，可拖曳充電上限並顯示漸緩的充電曲線）。
- `TokenTextEditor.TryGetTokenBounds` 傳回標記塊在另一個視覺元素座標系中的邊界。

### 修正

- Gallery：文件頁在首次進入視野時才建立範例，截圖在看到時才解碼，範例多的頁面開啟時間約減半；導覽時側欄與頂欄的工作量更少。
- 瀏覽器中的 Gallery：同時請求兩次的標誌不再顯示為首字母，文件文字與截圖每個工作階段只取得一次。

## 0.4.0-preview.4（2026-11-07）

Lucide 圖示改為按需編譯進應用程式：應用程式只攜帶自己用到的圖示。

### 變更

- **Lucide 圖示依應用程式編譯**（`TKCode.Arc.Icons.Lucide`）：套件不再攜帶全部 2155 個圖示的路徑資料，組件從 655 KB 降到 67 KB（gzip：130 KB 降到 31 KB），應用程式每用到一個圖示約增加 100 到 300 位元組。套件中附帶的原始碼產生器會在 C#（`LucideIconKind.Bell`）和 XAML（`Kind="Bell"`、`{lucide:LucideGeometry Bell}`、`{x:Static lucide:LucideIconKind.Bell}`、樣式 Setter）中找到用到的圖示，只把它們編譯進專案。這樣寫的圖示無需任何改動。
- **執行時才決定的圖示需要宣告**（破壞性變更）：來自繫結、資料或執行時載入的 XAML 的圖示，需要在專案檔中用 `<LucideIcon Include="Bell;arrow-right" />` 宣告（PascalCase 或 Lucide 原名皆可），或用 `<LucideIconsIncludeAll>true</LucideIconsIncludeAll>` 編譯全部圖示。未編譯進來的圖示不繪製任何內容，並記錄一條警告，指出需要加入的那一行；`LucideIconData.Get` 對它回傳空字串。新增 `LucideIconData.IsRegistered` 與 `TryGet`。

### 新增

- **影片**（新套件 `TKCode.Arc.Video`、`TKCode.Arc.Video.Native`、`TKCode.Arc.Video.Browser`，儲存庫內，尚未發布到 NuGet；`UseArcVideo()`）：`VideoPlayer` 在畫面上疊加 Arc 風格的控制列播放影片（帶緩衝範圍、章節與懸停時間的進度列，音量、播放速度、字幕選單、全螢幕、自動隱藏的控制列、鍵盤快速鍵、螢幕閱讀器數值文字），並自行繪製 WebVTT / SRT 字幕；`VideoSurface` 只顯示畫面。影格在合成樹內繪製，所以控制列、圓角與變換都能疊在影片上；macOS 與 Windows 上影格以 GPU 影像傳遞，不經複製。解碼使用系統播放器（Media Foundation、AVFoundation、GStreamer；`ArcVideoNative.Use()`），瀏覽器中使用 HTML video 元素（`ArcVideoBrowser.UseAsync()`）；應用程式不附帶任何解碼器。沒有後端時播放器顯示測試畫面。內建文案有 en-US、zh-CN、zh-TW。Gallery 新增「影片」分組。
- **Lucide 圖示的建置警告**：專案未宣告任何圖示時，XAML 中每處繫結 `LucideIcon.Kind`（屬性、屬性元素或樣式 Setter）的位置都會報 `ARCL002`，因為產生器無法得知繫結會顯示哪些圖示；`ARCL001` 回報 `<LucideIcon Include>` 中不是 Lucide 圖示的名稱。宣告圖示或設定 `LucideIconsIncludeAll` 後 `ARCL002` 不再出現；`<NoWarn>ARCL002</NoWarn>` 也可關閉它。

## 0.4.0-preview.3（2026-11-06）

新增用於規劃專案的 GanttTimeline、由自有資料產生列的 `Sidebar` `ItemsSource`，並修正標記延伸與 ArcWindow 範例的問題。

### 新增

- **GanttTimeline**（Blocks › Projects）：在日曆上排列階段與任務的專案時間線。拖曳長條可移動，拖曳兩端可調整日期（依整天吸附，支援復原與重設）；任務早於其相依任務結束時，相依箭頭變紅；階段可摺疊為一條彙總條；`Zoom` 在日、週、月之間切換；今日線標出計畫進度。編輯透過 `TasksChanged` 回報。鍵盤：方向鍵在長條間移動，Alt+方向鍵移動任務，Alt+Shift+方向鍵調整結束日期。長條以彈簧動畫落到吸附的日期；減少動態時直接跳轉。
- **Sidebar `ItemsSource`**：用自有資料產生列（權限清單、伺服器回傳的選單），資料變動時隨之更新。`LabelMember`、`KeyMember`、`IconMember`、`BadgeMember`、`IsEnabledMember` 與 `ChildrenMember` 對應欄位，`TrailingTemplate` 在列尾繪製額外內容（`DataContext` 為你的物件），你的物件保存在 `SidebarItem.Tag` 中。`ItemsSource` 中的 `SidebarItem` 子類別原樣使用。

### 修正

- **標記延伸**：產生的權杖與文字延伸（`ArcDesignTokenResource` 及在地化文字延伸）的 `ProvideValue` 回傳 `object`，可用於任何屬性型別。
- **Gallery**：ArcWindow 範例把標題列預覽裁切在圓角邊框內部，而不是邊框本身。

## 0.4.0-preview.2（2026-11-06）

新包 `TKCode.Arc.Dock` 提供停靠版面；新增帶 Arc 標題列的 `ArcWindow`；`ResizablePanels` 支援垂直方向；控制項更輕；修正彈出層內再開彈出層的問題和基礎主題的問題（issue #35、#38、#39、#40）。

### 新增

- **停靠版面**（新包 `TKCode.Arc.Dock`，`UseArcDock()`；issue #35）：IDE 式的面板版面。面板（`DockPane`）組成標籤組，巢狀在水平或垂直分割裡，圍繞中央的文件區；分割的分隔條就是 `ResizablePanels`。版面樹可以寫在 XAML 裡（`DockSplit`、`DockGroup`、`DockDocumentArea`），也可以在程式碼裡建構 `DockWorkspace`；模型會自動整理：空組移除，只剩一個子項的分割折疊，同方向的分割合併。面板用 `Move(pane, DockTarget)` 或標籤選單移動（關閉、關閉其他、全部關閉、移動到 › 左/右/上/下新組、停靠到 › 左/右/上/下），移動時保留內容執行個體；可以從標籤、選單或鍵盤關閉（`PaneClosing` 可取消）。標籤放不下時可捲動，並列在溢出選單裡；文件標籤顯示關閉按鈕和已修改圓點。鍵盤：方向鍵、Home、End 在標籤間移動，Ctrl/⌘+Shift+方向鍵調整順序，Delete 和 Ctrl+F4/⌘+W 關閉，Shift+F10 開啟選單。`SaveLayout` 與 `LoadLayout` 以 JSON 讀寫版面（`tkcode-arc-dock` 第 1 版，手寫讀寫器，不用反射）。內建文案有 en-US、zh-CN、zh-TW。Gallery 新增“停靠版面”分組。
- **停靠版面：拖放與浮動**：沿標籤列拖曳標籤可調整順序（其他標籤以彈簧讓位），拖離標籤列則開始停靠：幽靈標籤跟隨指標；指標下方組上的羅盤可合併或分割該組，文件區上的指示環停靠在所有文件旁邊，邊緣按鈕沿整個版面停靠，標籤列裡的豎線指出標籤的落點，預覽框在目標之間滑動。拖曳標籤列的空白處可移動整個組，Esc 取消。`ShowDockIndicators="False"` 時不顯示羅盤，按指標在組內的位置停靠。面板可以用 `Float`、標籤選單（浮動）或拖到版面外浮動，用 `Dock`（回到原處）、選單、雙擊標題列或把視窗拖到羅盤上停回。`FloatingMode`：`Auto`（經典桌面應用程式用附屬視窗，瀏覽器等其他宿主用版面內的浮動卡片）、`Window`、`Overlay`、`Disabled`。浮動視窗與 `Workspace.Floats` 雙向同步，隨儲存的版面一起恢復，並會被拉回可見螢幕；關閉浮動視窗會關閉其中可關閉的面板，其餘面板停回。Wayland 上視窗由系統決定位置，透過選單停回。新增 `FloatActiveCommand`。
- **停靠版面：自動隱藏、資料來源、面板切換、最大化**：`AutoHide`（標籤選單，Shift+Esc）把工具面板收到離其所在組最近的版面邊緣的側邊欄；點按側邊欄按鈕，面板以卡片形式滑出覆蓋在內容上（寬度與停靠時相同，最多為版面的 70%，內側邊緣可調整大小），點按外部、按 Esc 或焦點離開時滑回；`Pin`（卡片上的圖釘、選單、`Dock`）把它放回原組。自動隱藏的面板隨版面儲存，也可以在 XAML 裡透過 `DockWorkspace.LeftHidden` / `RightHidden` / `TopHidden` / `BottomHidden` 宣告。`DocumentsSource` / `ToolsSource` 配合 `DocumentTemplate` / `ToolTemplate` 為每個資料項生成一個面板（`DataContext` 為資料項；可選 `IDockItem` 提供 id 和標題；`DockPane.IdOf`）：新增資料項即開啟面板，移除即關閉，關閉標籤時會從可寫清單中移除該項，儲存的版面按 id 恢復這些面板。Ctrl+Tab 按最近使用順序開啟面板切換器（鬆開 Ctrl 即切換）。雙擊標籤列空白處（或選單中的最大化）讓一個組鋪滿版面，直到還原。新增 `AutoHideActiveCommand`、`ShowPaneSwitcherCommand`、`ToggleMaximizeCommand`。
- **ArcWindow**（Extras）：帶 Arc 標題列的桌面視窗，類似 WPF 的 `WindowChrome`（issue #38）。用戶端區域延伸到視窗裝飾裡，頂部用主題顏色繪製 `TitleBar`，可透過 `LeftContent`、`CenterContent`（放得下時在整個標題列上居中）和 `RightContent` 放入自己的控制項。拖曳標題列移動視窗，雙擊最大化或還原，拖曳邊緣調整大小。在 Windows 上標題列就是系統標題區（系統選單、Aero Snap），最大化按鈕會開啟 Windows 11 的貼靠版面；macOS 上保留紅綠燈按鈕。`CaptionButtons`（`Auto`、`Drawn`、`System`、`None`）決定由誰繪製最小化、最大化和關閉按鈕，標題列的 `Height` 設定向系統申請的標題列高度。標題列按鈕的提示已本地化（en-US、zh-CN、zh-TW）。

### 變更

- **ResizablePanels**：新增 `Orientation`（預設 `Horizontal`，或 `Vertical`）、`Gap`（窗格之間的間距，預設 1），並支援執行時增刪窗格，留下的窗格保持原有尺寸（其他窗格按比例讓出空間）。新增“垂直”範例。停靠版面的分割就是用它實現的。
- **控制項**：很少用到的範本部件改為首次需要時才建立：鍵盤焦點環（Button、Checkbox、Switch、TabItem、Select 等）、Tabs 的捲動按鈕和 Slider 的數值氣泡。Button 的狀態改用偽類。500 個按鈕的清單分配記憶體從 61.7 MB 降到 52.7 MB，常駐從 41.7 MB 降到 35.5 MB。文字框、選擇器、滑桿和開關的動效與 Token 有小幅調整。
- **Gallery（桌面）**：Gallery 視窗改為 `ArcWindow`，原先自帶的標題列類已移除。

### 修正

- **彈出層**：在 `ArcPopup` 對話框（原生彈出視窗）裡開啟 `Select`、提示或其他彈出層，不再擲出 "Unable to create IPopupImpl and no overlay layer is found"，而是以原生彈出視窗開啟（issue #40）。
- **基礎主題**：應用程式為某個內建類型（例如 `PopupRoot`）提供的 `ControlTheme` 不再關掉整個基礎主題，只跳過應用程式自己設定了樣式的類型（issue #39）。
- **Gallery（WebAssembly）**：切換頁面不再讓網站凍結；WebAssembly 宿主預設不使用 AOT 編譯發佈（用 `-p:ArcAot=true` 開啟）。

## 0.4.0-preview.1（2026-11-03）

新增編輯物件屬性的 PropertyGrid、Table 多行儲存格、Select 和 ColorPicker 的尺寸、在執行中的應用程式裡載入套件，並修正瀏覽器中 DataGrid 匯出失敗的問題（issue #30、#34、#36、#37）。

### 新增

- **PropertyGrid**（Extras）：以「標籤 + 編輯器」的列編輯一個或多個物件的屬性，類似 CAD 或建模軟體的屬性面板（issue #30）。為類別標註 `[PropertyGridModel]`，Foundation 原始碼產生器會在編譯期以具型別的委派註冊其屬性（不使用反射，相容 AOT 與裁剪），並讀取 `[Category]`、`[DisplayName]`、`[Description]`、`[ReadOnly]`、`[Browsable]` 和新的 `[PropertyGridOptions]`。其他型別以 `PropertyGridTypes.Register<T>` 在程式碼中註冊，Avalonia 物件則依其已註冊的屬性描述。內建編輯器是 Arc 的小尺寸欄位（`Input`、`NumberField`、`Switch`、`Select`、`ColorPicker`、`DatePicker`）；`Editors` 可依鍵、屬性名稱或型別加入自訂編輯器。列依類別分組、可搜尋篩選、顯示選取列的說明，可展開巢狀值（結構會寫回其擁有者）和清單（附新增與刪除按鈕），跟隨 `INotifyPropertyChanged`，並支援同時編輯多個物件（`SelectedObjects`，附混合值）。列是 `PropertyGridItem` 控制項，附供樣式使用的虛擬類別。新增產生器診斷 ARCF030–ARCF032。
- **Table**：多行儲存格（issue #37）。`DataTableColumn.TextWrapping`（預設 `NoWrap`，單行加省略號）和 `MaxLines` 讓欄位顯示換行字元並折行長文字；每列的高度取列內最高的換行儲存格，以 52 px（精簡版面 64 px）為下限。設定了 `TextWrapping="Wrap"` 的 `CellTemplate` 欄會把列撐到範本的高度。沒有換行欄的表格維持統一列高，沒有額外開銷；有換行欄時，只在資料、字型或欄寬變化時測量換行文字。新增「多行儲存格」範例。
- **Select** 和 **ColorPicker**：`Size`（Select 為 `Small`、`Medium`、`Large`；ColorPicker 為 `Small` 和 `Medium`），可與小尺寸文字方塊對齊。預設仍為 Medium。
- **Foundation**：`ArcRuntime.UsePackages(arc => ...)` 在執行中的應用程式裡啟用套件，例如瀏覽器應用程式在某個頁面首次需要時才下載的組件中的套件（issue #34）。新套件的設定與啟動時相同：註冊其權杖識別、控制項主題、語言目錄、預設集和提交回呼，並連同它們的權杖（包括主題範圍）重新發佈目前主題。已啟用的套件會被略過；衝突或缺少翻譯會在任何變更之前擲回例外。

### 變更

- **Gallery（WebAssembly）**：Special 元件（`TKCode.Arc.Special`）改為在第一個 Special 頁面開啟時下載，而不是啟動時下載：首頁少下載 1.2 MB（brotli），之前為 22.2 MB（issue #34）。Gallery 也不再在啟動時執行每個已文件化控制項的靜態建構函式：API 表只在頁面顯示時才查找其型別和屬性。

### 修正

- **DataGrid**：在瀏覽器中匯出 xlsx 或 CSV 不再得到空檔案並顯示「匯出失敗」（issue #36）。瀏覽器的儲存檔案串流只接受非同步寫入，因此匯出內容先在記憶體中產生，再以 `WriteAsync` 寫入。

## 0.3.2-preview.2（2026-10-30）

選單支援多層子選單，TreeView 支援列內容範本，內嵌選項支援繫結，並修正了 Windows 下的建置問題（issue #28、#29、#31、#32）。

### 新增

- **TreeView**：`ItemTemplate` 以你自己的內容排版每列的標籤區，例如名稱加型別、狀態點或工具提示；列本身、填色、縮排、箭頭和圖示仍由樹繪製，樹仍然是虛擬化的（issue #28）。`DisabledSelector` 和 `TreeViewItem.IsDisabled` 顯示不能被選取的節點；鍵盤焦點仍可到達它們，所以停用的資料夾仍然可以展開。`RowHeight` 設定每一列的高度，例如用於兩行內容。
- **選單**：`DropdownMenu`、`ContextMenu` 和任意 `MenuSurface` 支援多層子選單（issue #29）。在一列內巢狀放入 `MenuEntry` 元素（`MenuEntry.Items`，或 `MenuEntry.ItemsSource`），或為 `ItemsSource` 資料設定 `ChildrenSelector`。帶子選單的列會顯示箭頭，點按、按 ArrowRight、Enter 或 Space，或指標在其上停留 100 ms 後，子選單會在選單旁開啟；指標移向子選單途中經過其他列時不會關閉它。ArrowLeft 或 Escape 關閉一層，Tab 關閉全部，在任一層選擇一列都會關閉整個選單並只引發一次 `ItemClicked`。右側放不下時子選單在左側開啟，更深的層級也沿用這個方向。新增成員：`MenuEntry.Items`、`MenuEntry.ItemsSource`、`MenuEntry.HasSubmenu`、`:submenu-open` 虛擬類別，以及 `MenuSurface`、`DropdownMenu` 和 `ContextMenu` 上的 `ChildrenSelector`。
- **Core**：`SubmenuSafeZone`（`TKCode.Arc.Primitives`），指標移向已開啟子選單時的路徑區域，由選單和 `ModelMenu` 共用。

### 變更

- **破壞性變更：內嵌選項類型支援繫結。** `SegmentedOption`、`RadioOption`、`RadioCardOption`、`BillingToggleOption`、`FilterField`、`FilterOption`、`ReactionOption`、`SliderMark`、`GaugeThreshold`、`ActionSwapState`、`Announcement`、`ChatParticipant` 與 `HoverCardStat` 現在衍生自 `AvaloniaObject`，屬性改為樣式屬性。在 XAML 中內嵌撰寫的選項可以使用 `{Binding ...}` 與 `{DynamicResource ...}`（例如在地化的標籤），顯示它們的控制項也會跟隨之後的變化（issue #32）。建構函式、物件初始設定式與屬性名稱不變，但以舊類型編譯的程式碼需要重新編譯，而且這些物件必須在 UI 執行緒上建立與修改。`FilterChip` 仍是不可變的值類型。
- `BillingToggle.DefaultOptions` 每次讀取都會傳回新的選項，各個切換不再共用同一組選項。
- **選單**：各層子選單中的列都會在最外層選單面板上引發 `MenuSurface.ItemClicked`，因此 `DropdownMenu.ItemClicked` 和 `ContextMenu.ItemClicked` 也會回報巢狀的列。

### 修正

- **Windows 建置**：Windows 下 `src/` 裡的專案重新被識別為程式庫，`dotnet pack` 能正常產生套件，XML 文件（Gallery 的 API 表）也會產生；磁碟上殘留的產生程式碼（`GeneratedFiles/`）不會再被重複編譯，每個目標框架寫入各自的 `GeneratedFiles/<tfm>` 資料夾（issue #31）。CI 也加入了 Windows 建置。
- **圓角預設**：Analytics 分段切換、KPI 下鑽、指標儀表板、小倍數圖、團隊成員、來源引用和引力井的圓角改為取自圓角權杖，`t.Corners(...)` 能像其他控制項一樣把它們改成直角或按比例縮放。
- **用量預測**：關閉動效時，圖表在變化後不再持續執行影格迴圈。

## 0.3.2-preview.1（2026-10-28）

Arc 不再依賴 AtomUI。每個套件現在只依賴 Avalonia 與新的 MIT 套件 `TKCode.Arc.Foundation`，整條相依鏈都採用寬鬆授權，閉源應用程式可以把 Arc 以單一檔案或 NativeAOT 方式發佈（issue #25）。應用程式的進入點與主題 API 有變化；控制項、控制項屬性與 XAML（`{arc:ArcDesignTokenResource ...}`、`{arc:XxxTokenResource ...}`）不變。請參閱下文的*從 0.3.1 遷移到 0.3.2*。

### 新增

- **Foundation**（新套件 `TKCode.Arc.Foundation`）：主題管理員（`ArcThemeManager`、`ArcTheme`、`ArcThemeState`、`ArcThemeBuilder`）、主題預設集（`ArcThemePreset`）、局部主題（`ArcThemeScope`）、套件註冊（`AppBuilder.UseArc(...)`、`ArcBuilder`）、語言（`ArcLanguage`、`ArcLanguageManager`），以及產生權杖、主題檔與語言目錄的原始碼產生器。不使用反射，相容於裁剪與 NativeAOT。控制項的主題在該型別的控制項第一次使用時才載入。
- **ArcImage** 與 `ImageSource`（Core）：在背景載入圖片（http、`avares://`、檔案、`data:`、點陣圖），帶共用快取，桌面與瀏覽器皆可使用。
- **ArcOverlayHost**（Core）：自帶覆疊層的面板，在其中開啟的對話方塊、抽屜與底部面板都限制在它的範圍內。
- **基礎主題**（Core）：Arc 為其範本用到的 Avalonia 控制項提供自己的主題（`ScrollViewer`、`ScrollBar`、`ItemsControl`、`PathIcon`、`TextSelectionHandle` 與快顯視窗宿主）。應用程式使用 `FluentTheme` 或 `SimpleTheme` 時，它會讓位。
- **捲軸**與 `ScrollArea` 一致：細長，指標停留在檢視上或捲動時顯示，靜止時隱藏。`ScrollViewer.AllowAutoHide="False"` 可讓它們一直顯示。
- **圓角主題**：`UseArcCorners()` 與 `t.Corners(style)`；現成的 `ArcCornerPresets.Square` 與 `ArcCornerPresets.Half`。
- **選單**：較長的選單在 `MaxDropDownHeight` 內捲動。
- **Gallery**：桌面視窗自行繪製標題列（標誌、標題、釘選按鈕；Windows 與 Linux 上還有視窗按鈕）。

### 變更

- **不相容：進入點。** `AppBuilder.UseAtomUI(b => b.UseDesktopControls().UseArc())` 改為 `AppBuilder.UseArc(arc => arc.UseArcControls())`。`Application` 類別不再需要 `partial`。
- **不相容：主題 API。** `ThemeConfigBuilder`、`ThemeAlgorithm`、`IThemeManager.ApplyThemeAsync` 與 `WithArc(...)` 由 `ArcTheme.Apply(t => ...)`、`ArcThemeManager.Apply` / `ApplyAsync` 以及 `UseArc` 中的 `WithTheme(...)` 取代。
- **不相容：Pixel 與 Corners** 改為主題預設集：`t.Pixel()` 與 `t.Corners(style)`。`ArcPixelTheme`、`ArcPixelScope`、`WithArcCorners` 與 `ArcCornerScope` 已移除；預設集會略過應用程式沒有註冊的套件。
- **不相容：語言**移到 `TKCode.Arc.Localization`（`ArcLanguage`、`ArcLanguageManager`）；`UseLanguages` 在 `ArcBuilder` 上。
- **不相容：圖片與快顯視窗。** `AsyncImage` 由 `ArcImage` 取代（`IsLoaded` 改為 `IsImageLoaded`）。`ArcPopup` 衍生自 Avalonia 的 `Popup`；`OpenMotion` 與 `CloseMotion` 的型別是 `ArcPopupMotion`，`AdjustPlacementAnchor` 移除了 `ref flipX, ref flipY` 參數，`IsOpen` 會維持為 true 直到退場動態效果結束。`ArcPopupFrame` 取代 `BaseMotionActor`，`ArcOverlayHost` 取代 `ScopeAwareOverlayLayerPanel`。
- **不相容：行動端權杖識別**改為 `MobileButton`、`MobileCheckbox`、`MobileDialog`、`MobileSwitch` 與 `MobileToast`，不再與桌面控制項同名。
- Arc 不再與 AtomUI 控制項共用主題；混用兩者的應用程式請留在 0.3.1-preview.6。
- **效能**：`Button` 在第一次進入載入狀態時才建立載入圈；`Select` 的值與欄位訊息只在需要時才排版文字。

### 修正

- **ToastStack**：在堆疊恢復計時器的過程中關閉某個 Toast，不再中斷恢復。
- **DataGrid**：篩選清單的搜尋框重新顯示（之前它沒有範本）。
- **PasswordField**：較長的強度標籤不再與強度條重疊（#23）。
- **Gallery**：環境變數事件記錄中的文字方塊重新顯示（之前它沒有範本）。
- **浮層**：選單、選擇器與氣泡卡片重新完整顯示陰影；先前浮層宿主把陰影裁掉了，圓角看起來是直角。
- **Gallery**：滑動操作的收件匣範例加上了標題、即時計數與頭像，與 Arc 一致。

### 從 0.3.1 遷移到 0.3.2

1. 刪除所有 `AtomUI.*` 套件參照與 `using AtomUI...;`；Arc 會引入它需要的一切。
2. 把 `UseAtomUI(...)` 換成 `UseArc(...)`，並把 `UseArc()`（控制項套件）改名為 `UseArcControls()`。其他套件的註冊方法名稱不變，移到 `UseArc` 的回呼中。
3. 把主題請求換成 `ArcTheme.Apply`。一次變更只寫要改的部分，狀態的其餘部分維持不變。
4. `App` 類別可以拿掉 `partial` 關鍵字；不再有程式碼產生到它裡面。
5. 使用 .NET 11 SDK 且 `PublishAot` 時，在應用程式專案中設定 `<UseOptimizedPublish>false</UseOptimizedPublish>`。

```csharp
// 0.3.1
AppBuilder.Configure<App>()
          .UsePlatformDetect()
          .UseAtomUI(builder =>
          {
              builder.UseDesktopControls();
              builder.UseArc();
              builder.UseArcBlocks();
              builder.UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.ZhCN]);
          });

// 0.3.2
AppBuilder.Configure<App>()
          .UsePlatformDetect()
          .UseArc(arc => arc
              .UseArcControls()
              .UseArcBlocks()
              .UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.ZhCN])
              .WithTheme(t => t.Appearance(ArcAppearance.System)));
```

```csharp
// 0.3.1
var builder = new ThemeConfigBuilder()
    .WithAlgorithms(ThemeAlgorithm.Default, ThemeAlgorithm.Dark)
    .WithArc(arc => arc.Accent(ArcAccentPreset.Blue).MotionMode(ArcMotionLevel.Reduced));
await manager.ApplyThemeAsync(new ThemeRequest(IThemeManager.DEFAULT_THEME_ID, builder.Build(),
                                               ThemeTransitionReason.UserRequest));

// 0.3.2
ArcTheme.Apply(t => t
    .Appearance(ArcAppearance.Dark)
    .Accent(ArcAccentPreset.Blue)
    .MotionLevel(ArcMotionLevel.Reduced));
```

| 0.3.1（AtomUI） | 0.3.2 |
|---|---|
| `AppBuilder.UseAtomUI(b => ...)`、`UseDesktopControls()` | `AppBuilder.UseArc(arc => ...)` |
| `UseArc()`（控制項套件） | `UseArcControls()` |
| `IAtomUIBuilder` 上的 `UseArcCore`、`UseArcBlocks`、`UseArcAdvancedCharts`、`UseArcSpecial`、`UseArcWorkflow`、`UseArcMobile`、`UseArcPixelTheme`、`UseArcGallery` | `ArcBuilder` 上的同名方法；新增 `UseArcCorners()` |
| `builder.UseLanguages(...)` | `arc.UseLanguages(...)`，參數相同 |
| `partial class App`、`ApplicationStartup.Attach` | 不再需要 |
| `ThemeConfigBuilder`、`WithAlgorithms(ThemeAlgorithm.Dark)` | `t.Appearance(ArcAppearance.Dark)`（或 `Light`、`System`） |
| `IThemeManager.ApplyThemeAsync(new ThemeRequest(...))` | `ArcTheme.Apply(t => ...)`、`ArcThemeManager.Current.Apply` / `ApplyAsync`（請 await，切勿在 UI 執行緒上封鎖等待） |
| `WithArc(a => a.Accent(preset or color))` | `t.Accent(preset or color)` |
| `WithArc(a => a.Token(name, value))` | `t.Token(name, value)` |
| `WithArc(a => a.ControlToken(catalog, control, name, value))` | `t.Token(identity, name, value)` |
| `WithArc(a => a.MotionMode(level))` | `t.MotionLevel(level)` |
| `WithArcCorners(style, scope)`、`arc.Corners(style, scope)`、`ArcCornerScope` | `t.Corners(style)`、`ArcCornerPresets` |
| `ArcPixelTheme.CreateRequest(...)`、`WithArcPixel(...)`、`ArcPixelScope` | `t.Pixel()`、`ArcPixelPresets`；用 `t.RemovePreset(ArcPixelPresets.Slot)` 回到 Arc |
| `using AtomUI.Localization;` | `using TKCode.Arc.Localization;` |
| `Application.Current.GetLanguageManager()`、`ILanguageManager` | `ArcLanguageManager.Current` |
| `GetLocalizer().Get(kind)`、`Format(kind, args)` | `XxxLangResources.Get(kind)`、`XxxLangResources.Format(kind, args)` |
| `LanguageChanged`、`ChangeLanguage(tag)` | `Changed`、`Set(tag)`（或 `ArcLanguage.Changed`、`ArcLanguage.Set`） |
| `FormattingCulture`、`CurrentLanguage` | `ArcLanguage.Culture`、`ArcLanguage.Current` |
| 依目錄覆寫行動端權杖 | 識別 `MobileButton`、`MobileCheckbox`、`MobileDialog`、`MobileSwitch`、`MobileToast` |
| `AtomUI.Controls.ImageSource`、`AsyncImage`、`IsLoaded` | `TKCode.Arc.ImageSource`、`ArcImage`、`IsImageLoaded` |
| 以 AtomUI `Popup` 為基礎的 `ArcPopup`、`BaseMotionActor` | 以 Avalonia `Popup` 為基礎的 `ArcPopup`、`ArcPopupFrame`；`OpenMotion` / `CloseMotion` 的型別是 `ArcPopupMotion` |
| `AdjustPlacementAnchor(placement, ref flipX, ref flipY)` | `AdjustPlacementAnchor(placement)` |
| `ScopeAwareOverlayLayerPanel` | `ArcOverlayHost` |
| AtomUI 為 `ScrollViewer`、`ScrollBar`、`ItemsControl` 與快顯視窗宿主提供的主題 | Arc 的基礎主題；捲軸靜止時隱藏（`ScrollViewer.AllowAutoHide="False"` 讓它們一直顯示） |

- **視窗與覆疊層。** 少了 AtomUI 的視窗主題，一般的 Avalonia `Window` 只有在範本中含有 `EnableOverlayLayer="True"` 的 `VisualLayerManager` 時才有覆疊層。`ThemeSwitcher` 的轉場效果需要它；沒有時會直接切換。
- **AtomUI 控制項。** 同時使用 AtomUI 控制項的應用程式，無法再讓兩者共用同一個主題。在這些畫面遷移到 Arc 之前，請留在 0.3.1-preview.6。

## 0.3.1-preview.6 (2026-10-28)

### 新增

- **Cascader**(Extras):依層級逐級選擇一個節點,如省、市、區。欄位、選單、滑動醒目提示和清除按鈕與 `Select` 一致;父節點的子級在右側一欄中展開,選單寬度用彈簧過渡到新的寬度。資料透過委派讀取(`ChildrenSelector`、`TextSelector`、`ValueSelector`),不使用反射。`SelectedItem`、`SelectedValue` 與 `SelectedPath` 始終保持一致,資料抵達之前寫入的值會被保留,資料抵達後再解析。選項:`LeafOnly`、`ExpandTrigger`、`ShowFullPath`、`PathSeparator`、`IsClearable`、`IsReadOnly`;完整的鍵盤支援。

## 0.3.1-preview.5 (2026-10-28)

### 新增

- **Audio**(新套件 `TKCode.Arc.Audio`、`TKCode.Arc.Audio.Native` 與 `TKCode.Arc.Audio.Browser`):媒體類 Block 使用的 `IAudioPlayer` 抽象,預設靜音模擬;桌面經 miniaudio 播放(`ArcAudioNative.Use()`),WebAssembly 經 HTML audio 元素播放(`ArcAudioBrowser.UseAsync()`)。
- **Blocks**:`MediaPlayer`(封面、播放清單、進度列、上一首與下一首、音量與靜音)和 `FileUpload`(拖放區、檔案清單、進度、驗證)。
- **Special**:新增 Cursor 分組,包含 `DotGrid`、`GravityWell` 和 `InkFluid` 三個指標效果。
- **Gallery**:`/demo` 下的 Northstar 儀表板展示,複刻 uiarc.dev/demo 的十一個頁面和登入頁;從首頁的「查看演示」或頂欄選單的「演示」進入。

### 修正

- **ArcContentSwap**:控制項被切換出去後再次顯示不再擲出例外(在 Webhooks 檢查面板裡切換 Payload 與 Headers 會導致程式當掉)。
- **Charts**:平均線旁邊的座標刻度保持隱藏,平均值標籤不再與它重疊。
- **Webhooks**:Payload 與 Headers 切換後都從第一行開始顯示。

## 0.3.1-preview.4 (2026-10-27)

### 新增

- **Terminal**(新套件 `TKCode.Arc.Terminal`,net10.0 與 net11.0):`TerminalView` 控制項和 libghostty-vt 的託管封裝(VT 解析、畫面狀態、選取、輸入編碼)。原生函式庫隨套件放在 `runtimes/<rid>/native`,涵蓋 Windows、macOS 與 Linux。

## 0.3.1-preview.3 (2026-10-27)

### 新增

- **Blocks**：Analytics、Developer、People、Finance 與 LineCharts 新增約 25 個區塊（API 金鑰、Webhook、整合、環境變數、團隊與角色、指標探索、MRR 瀑布圖、同期群留存、分級統計地圖、行情終端等），附 Gallery 頁面、範例與測試。
- 新增 **RichTextEditor** 與 **ActionSwap** 控制項。
- **行動端**：`Dialog`、`Toast`、`ActionSheet`、`Toolbar`、`PullToRefresh`、`Radio` 與 `IconButton`，鍵盤避讓與 Arc 動態。
- **Gallery**：桌面端支援檢查更新並設定 macOS Dock 圖示；瀏覽器端透過 HTTP 載入地圖資料。

### 變更

- 重做 **Table**、**Editors**、**Selects** 與 **Toggles**。

### 修復

- **`TextReveal`、`InViewTitle`**：中文、日文和韓文可以在字元之間換行。之前沒有空格的標題在窄欄中會被裁切。
- **TimePicker**、**FilterMenu**：列的空白區域不再回應指標輸入 (#20)；**Combobox**：清除後不再開啟清單。
- **Password**：顯隱選擇與輸入狀態保持一致 (#21)。
- **Gallery**：修復 Windows 上側邊欄搜尋框重複提交輸入法內容的問題。

## 0.3.1-preview.2 (2026-10-26)

### 新增

- **圓角主題**：新套件 `TKCode.Arc.Themes.Corners`（`WithArcCorners(style, scope)`），僅透過令牌覆寫為所有 Arc 控制項切換直角或縮放圓角；顏色、邊框、陰影與動態維持不變。
- **行動端**：`ListGroup` / `ListItem`、`Sheet`、`TextField` 與 `Searchbar`，大標題 `Navbar` 以及更多 `Button` 變體；Gallery 新增列表分組、導覽堆疊與底部面板的頁面與範例。
- **Core**：新增更多設計令牌與 `ArcTokens` 輔助方法，用於繫結圓角半徑。

### 變更

- **像素主題**：圓角與主題資源改由共用的圓角表重新產生。
- **Blocks**：`WeekCalendar` 使用新的邊線令牌繪製邊緣。

### 修復

- **Stepper**：目前步驟的光暈不再被裁切 (#19)。

## 0.3.1-preview.1 (2026-10-26)

### 新增

- **行動端**：新套件 `TKCode.Arc.Mobile`（`UseArcMobile()`），首批觸控優先控制項：`Button`（按壓狀態、44 × 44 觸控目標）、`Switch`、`Page`（頁首、內容與頁尾位於安全區內）、`Navbar` 與 `Tabbar`。只依賴 `TKCode.Arc.Core`，有自己的命名空間。尚未在 Android 或 iOS 真機上驗證，並且仍會經由 `TKCode.Arc.Core` 間接引入 `Avalonia.Desktop` 與 `AtomUI.Desktop.Controls`。
- **Gallery › Mobile**：新增 Mobile 區，以手機框預覽（iPhone 15、Pixel、小螢幕手機、平板，直式與橫式，狀態列、模擬安全區、軟鍵盤佔位）。這是桌面上的模擬，不是真機。
- **像素風主題**：新套件 `TKCode.Arc.Themes.Pixel`（`UseArcPixelTheme()`）：直角、硬邊陰影、受限調色盤，明暗兩套；像素字型 Silkscreen 與 VT323（SIL OFL）隨 `TKCode.Arc.Fonts` 提供（`WithArcPixelFonts()`）。Gallery 的外觀面板新增「風格」切換：Arc 或 Pixel。
- **表格 › TreeTable**：具巢狀列、三態選取、保留階層的排序、延遲載入子節點與 treegrid 鍵盤導覽的表格。Gallery 以「New」標記新元件，持續 60 天。
- **Core**：邊框寬度與圓角的設計 Token（`EdgeThickness`、`FocusEdgeThickness`、`RadiusStep*`、`EdgeThickness*`），主題可以改寫它們；所有預設值與原先的取值一致。

### 變更

- **Gallery**（網頁）：WebAssembly 主機重新改為不做提前編譯，因為編譯版在啟動時當機。圖示網址加上版本號，瀏覽器會丟棄舊圖示。

### 修正

- **Carousel**：計時已耗盡的投影片不再不讓出執行緒就再次推進輪播，而是重新開始一個間隔。

## 0.3.0-preview.5 (2026-10-24)

### 新增

- **工作流程畫布**：新套件 `TKCode.Arc.Workflow`（`UseArcWorkflow()`）：`WorkflowCanvas` 顯示步驟與連線組成的圖並播放執行過程，支援平移縮放、編輯、連線、復原重做、複製貼上、節點範本、縮圖，500 個步驟的版面約 2 毫秒。另有 `WorkflowNodeCard` 與 `WorkflowZoomControls`。
- **Blocks › 驗證**：`SignIn`、`SignupForm`、`LoginSplit`、`LoginCentered`、`LoginImmersive`、`OtpInput`、`OnboardingIllustration` 和 `MultiStepForm`。
- **Core**：`PanZoomTransform`、`WheelRouter` 和 `LayeredGraphLayout`。

### 變更

- **Gallery**（網頁）：網站改為 WebAssembly 預先編譯，慢速 CPU 上動畫更流暢；首次造訪下載量較大。

### 修復

- **記憶體**：許多控制項（`TreeView`、`ChatThread`、`Markdown`、圖表、`DataGrid`、AI、Projects 和 Special 區塊等）在整個生命週期內都監聽其顯示的資料，使頁面一直留在記憶體中；現在只在位於視覺樹時監聽。`SiteFooter`、`SemanticZoom`、`AgentStatus` 和 Gallery 頁面也不再洩漏。
- **選單**：關閉的面板不再把遮罩留在視窗上。
- **ChatThread**：表情選擇器不再向主控台寫入除錯訊息。
- **Accordion** 與 **ExpandableCard**：展開時分隔線開銷更低，外觀不變。
- **Markdown** 與 AI 回答改用 StreamMark `0.1.0`。

## 0.3.0-preview.4 (2026-10-24)

### 新增

- **特別元件 › AI**：`TKCode.Arc.Special` 中的五個智慧代理介面元件：`AgentStatus`（即時狀態膠囊，可展開查看最近的步驟）、`ToolCall` 與 `ToolCallGroup`（顯示輸入與輸出的工具呼叫列，可核准與重試）、`AgentPlan`（可編輯的計畫草稿，核准後成為即時清單）、`AgentTimeline`（在同一時間軸上重播多代理執行）與 `ContextWindow`（具壓縮門檻的 200 格權杖預算網格）。
- **Blocks › 頁首與頁尾**：`SiteHeader`、`SiteFooter`、`CtaSection` 與 `NewsletterSignup`，移植自 Arc 的免費區塊。
- **Blocks › AI**：模型競技場（`ModelArena`，兩個模型的盲測：串流回答、投票與排行）與文件擷取（`DocumentExtraction`，文件旁的表單隨模型閱讀逐項填寫，每個值都連結到其來源文字）。九個 AI 區塊現已全部可用。
- **AnnouncementBar**：`DismissalDuration` 讓記住的關閉狀態在一段時間後失效。

### 變更

- **Gallery**：語言在頂欄有了獨立的選單，首次啟動跟隨系統語言並會被記住。首頁新增友站連結，文件頁載入時顯示佔位內容。

### 修復

- **Combobox**（#9）：聚焦時不再顯示深色的環，只把邊框變為 `BorderStrong`，與 Arc 一致。
- **Gallery**（#8、#10）：範例不再切掉行內編輯框與焦點環的左側。
- **Gallery**（#11）：以 NativeAOT 發佈的桌面 Gallery 能重新載入文件頁與截圖。

## 0.3.0-preview.3 (2026-10-23)

### 修復

- **Select**：選項高亮是直角；現在使用主題的選項圓角（14）。
- **Select**：Full 動態等級下，選取後選單會在欄位下方的文字上淡出。現在依文件約定立即關閉；為此 `ArcPopup` 新增了 `IsExitInstant`。Reduced 等級仍然淡出。
- **Combobox、MorphSelect**：在 macOS 上點擊輸入框可能因 `NSInvalidArgumentException` 導致應用程式結束。無障礙即時區域不再接收空文字。

## 0.3.0-preview.2 (2026-10-23)

### 新增

- **特別元件**：新套件 `TKCode.Arc.Special`（`UseArcSpecial()`）中的五個 AI 動畫講解：`AgentLoop`、`MixtureOfExperts`、`SpeculativeDecoding`、`PromptCache` 與 `ReasoningTree`，以共用的 `Explainer` 基底類別建置。所有數字都由資料計算而得。
- **Blocks**：五個專案區塊（`WeekCalendar`、`AvailabilityPicker`、`ProjectBoard`、`ReleaseReadiness`、`KanbanBoard`），六個展示區塊（`ActivityTerrain`、`RevenueGlobe`、`CustomerGalaxy`、`SemanticZoom`、`LayoutMorph`、`ExplodedView`），以及首批 AI 區塊（模型選擇器、智慧代理記憶、AI 輸入框、AI 聊天、AI 回答，以及側邊面板與提示詞工作台）。
- **Core**：`ArcSurface.Elevation`（對話方塊、抽屜、氣泡卡片與選單的內容知道自己位於抬升的表面上）、`RollingDigitsFalloff.None`、新的彈簧、`ArcContentSwap` 模式、`ArcRing`、`WordDiff`、`WordPacer`、`DecoratedTextBlock`，以及另外 23 個 Lucide 圖示。
- **Button**：抬升表面上的幽靈按鈕現在有清楚可見的懸停與按下填色。
- **特殊輸入**：`TokenTextEditor`，權杖視為單一單位的多行編輯器；`MentionInput` 以它建置。
- **Gallery**：文件網站提供 `llms.txt`、`llms-full.txt`、每個頁面的 Markdown 版本，以及供 AI 助理使用的代理技能。

### 變更

- **破壞性變更，儲存庫搬移**：儲存庫現在位於 `AIDotNet/TKCode.Arc`，XAML 命名空間隨之改變。請將 `xmlns:arc="https://github.com/AtomUICommunity/TKCode.Arc"` 改為 `xmlns:arc="https://github.com/AIDotNet/TKCode.Arc"`（Lucide 命名空間同樣處理）。
- **Sidebar**：`ResizeMode` 現在預設為 `Overlay`；設為 `ResizeMode="Push"` 可恢復先前的行為。
- **效能**：動態排程器每個畫面只推進每個驅動一次，隱藏的迴圈不再產生負擔，快取模糊效果與文字排版，ActivityTerrain 與 LayoutMorph 大幅加速。
- **Gallery**：WebAssembly 網站在第一個畫面之前少下載約 1.5 MB。

### 修正

- **Tabs**、**PageHeader**、**Breadcrumb**、**ArcContentSwap**、**DataGrid**：範本不再以 `null` 資料內容建置。
- **Core**：中途離開視窗的內容切換不再恢復為半透明；錨定彈出層的陰影重新使用圓角。
- **Sidebar**：從側欄軌道展開後，內容不再保留第一個畫面的寬度。
- **Motion**：從 `Transparent` 淡入或淡出填色時不再閃出灰色（`ArcBrushTransition` 使用預乘 alpha 混合）。
- **TagInput**、**Textarea**、**TimePicker**：移除粗重的焦點環；移除 `FieldFrameToken` 的 `FocusRing*` 值。

完整清單請見儲存庫中的 `CHANGELOG.md`。

## 0.3.0-preview.1 (2026-10-22)

### 新增

- **Core**：`ArcZoom.Scale`，一個可繼承的附加屬性，供縮放視窗內容的應用程式使用。錨定彈層（選單、選取器、工具提示、懸停卡片、氣泡卡片）繪製在視窗的覆蓋層裡，位於被縮放的容器之外，因此原先無法跟隨縮放；現在它們會依繼承到的比例排版。`ArcPopup.Surface` 傳回指派給 `Child` 的那個介面元素（彈層現在把它放進一個縮放元素中，因此 `Child` 本身是那個元素）。
- **ExpandableContent**：把 ExpandableText 的截斷、切換按鈕和動態效果用在任意內容上，例如可選取的文字、唯讀編輯器或轉譯後的 Markdown。截斷停在內容中第一段可見文字的某一行上（`TextBlock`、`SelectableTextBlock`，或實作了新增 `IExpandableLineSource` 的控制項）；其他內容依 `Lines × LineHeight` 截斷。`ExpandableText` 與 `ExpandableContent` 共用新增的 `ExpandableClamp` 基底類別。
- **ExpandableText**、**ExpandableContent**：`IsFadeEnabled` 可以關閉最後一行上的漸隱。

### 變更

- AtomUI 固定為 6.2.8；0.2.0-preview.1 以 6.2.7 建置。
- **ExpandableText**：摺疊時，文字只排版到截斷線之後的一行，展開時才完整排版。600 行的文字摺疊時測得約 1ms，而不是約 135ms。帶有內嵌控制項的文字仍會完整排版，以便截斷線以下的連結可以取得焦點。截斷現在停在文字自身的行邊界上，而不是 `Lines × LineHeight`。
- **ExpandableText**：`Lines`、`IsExpanded`、`MoreLabel`、`LessLabel`、`LineHeight`、`IsOverflowing` 和 `ExpandedChanged` 現在宣告在新增的 `ExpandableClamp` 基底類別上。透過 `ExpandableText` 使用它們的程式碼不受影響。

### 修正

- **ExpandableText**：隨新的資料內容到來的 `IsExpanded` 變化（例如在回收的項目範本中）不再產生動畫，也不再捲動頁面。
- **Switch**、**Checkbox**：隨新的資料內容到來的值（例如詳情檢視被重複使用於下一項時）會立即顯示；滑塊不再滑動和拉伸，勾號也不再像使用者點選過那樣畫出。
- **Progress**：`Value` 變化但整數百分比不變時，不再重啟彈簧，也不再更新讀數和無障礙狀態。每秒回報數百次的下載現在每個百分點只更新一次。
- **SegmentedControl** 以及其他帶滑動指示條的切換控制項：隱藏的控制項不再在視窗的每次版面配置時放置指示條；控制項再次顯示時才會放置。
- **GlidingIndicator**：描邊畫筆在影格之間保留，不再每次轉譯都新建。
- TreeView 和 JsonViewer：在下次版面配置之前對列再次做出更改，而第一次更改的列還在關閉過程中，會在 `RowTop` 中擲出 `IndexOutOfRangeException`。面板現在在列變化後立即重新整理列的幾何資訊。

## 0.2.0-preview.1 (2026-10-21)

### 新增

- **目標框架**：函式庫同時面向 `net8.0`，與 `net10.0`、`net11.0` 並列。net8.0 建置需要 StreamMark `0.1.0-alpha.25`，該版本為其套件加入了 net8.0。
- **Markdown**（`TKCode.Arc`）：大綱與搜尋。提供 `GetOutline`、`ScrollToPoint`、`ScrollToAnchor`、`Find` 和 `GetSelectedText`，並有 `IsDocumentReady`、`MatchCount`、`CurrentMatchIndex`、`HasSelection` 屬性，以及 `DocumentReady` 和 `SearchChanged` 事件。宿主可以圍繞文件搭建大綱側欄、搜尋列和複製操作。
- **RichTextEditor**（`TKCode.Arc`）：`TrySetMarkdown` 匯入 Markdown，並回傳 `RichTextImportReport`，列出編輯器無法保留的內容（`RichTextImportIssueKind`：標題層級、程式碼圍欄的資訊字串、波浪線圍欄、表格等）。
- **DataGrid**（`TKCode.Arc.AdvancedCharts`，儲存庫內，尚未發布到 NuGet）：儲存格渲染器（徽章、進度、連結、圖示文字、核取方塊、操作）、驗證規則（必填、範圍、最大長度、模式）、條件格式規則、`CellInvoked` 事件、右鍵選單事件、CSV 匯出選項，以及篩選與版面狀態。
- **Blocks**（`TKCode.Arc.Blocks`，儲存庫內，尚未發布到 NuGet）：命令面板對話框；帶數值與日期篩選、詳情和操作的搜尋結果；側欄的摺疊與調整大小模式；重做的通知中心。

### 變更

- AtomUI 鎖定為 6.2.7；0.1.1-preview.1 基於 6.2.6 建置。AtomUI 相依套件隨 Arc 版本一同變更。
- DataGrid 的 CSV 匯出預設會處理試算表公式（`NeutralizeCsvFormulas`），超過 `MaxPasteCells`（預設 1,000,000 個儲存格）的貼上會被拒絕。
- 在 .NET 8 和 9 上，DataGrid 的自然文字排序使用內建比較器；在 .NET 10 及更高版本上仍使用 `CompareOptions.NumericOrdering`。

### 修正

- `LiveLoop.Start` 在已經在輸出影格時提前返回，因此每次指標移動都啟動迴圈的呼叫端不再每次重新讀取門控條件。

## 0.1.1-preview.1 (2026-10-21)

### 新增

- **元件**：Activity、Content、Editors、Illustrations、Media 與 SpecialInputs 分類，以及 ButtonGroup、SplitButton、Card、Reactions、SwipeActions，還有 Color、Date、DateRange 與 Time 挑選器。
- **Core**：`MotionTimeline` 與 `LiveLoop` 動態效果驅動程式、`SharedElement` 基礎元件、`ArcBlur` 與 `ArcViewport`。
- **Blocks**（`TKCode.Arc.Blocks`）：AppShell 區塊（Sidebar、PageHeader、CommandPalette、SearchResults）以及設定區塊（SettingsPage、SecuritySettings、BillingOverview、UsageBilling、CancelFlow、SettingsCommand）。
- **AdvancedCharts**（`TKCode.Arc.AdvancedCharts`）：一個新專案，首先提供 DataGrid 控制項。
- **圖庫**
  - 元件頁面即其附即時範例的文件頁面；每個範例都是一個 `.axaml` 檔案，其「程式碼」索引標籤會顯示該原始碼。
  - 側邊欄新增文件區，按 `Cmd+K` 或 `Ctrl+K` 可在視窗的任何位置聚焦搜尋。
  - 從 XML 文件產生的 API 表格，附 zh-CN 與 zh-TW 翻譯；外殼文字與文件頁面提供 en-US、zh-CN 與 zh-TW 版本。
  - 透過 StreamMark `0.1.0-alpha.23` 實現 Markdown 渲染與程式碼醒目提示，這是第一個能在瀏覽器中執行的版本。
  - WebAssembly 主機（`TKCode.Arc.Gallery.Browser`），以及桌面與瀏覽器主機的應用程式圖示。
- **發佈**
  - 圖庫的 WebAssembly 映像在 GitHub 上建置，以 `ghcr.io/atomuicommunity/tkcode-arc-gallery` 發佈，並以 brotli、預先壓縮的檔案與瀏覽器快取提供服務。
  - 圖庫桌面應用程式的發行建置：Windows 與 Linux（未簽章），macOS（已簽章並完成公證）。
  - 透過 nuget.org 信任發佈，從 CI 打包並發佈 NuGet 套件。
- **工具**：API 文件翻譯流程的指令碼，以及圖示建置器。
- 簡體中文版 README 與贊助者區段。

### 變更

- 各分類的共用輔助程式由 Core 共用基礎元件取代。
- 圖庫頁面從依分類撰寫的 C# 頁面，改為 Markdown 文件頁面與 `.axaml` 範例。
- 許多控制項的公開屬性與事件新增了 XML `<summary>` 文字；它們會填入圖庫的 API 表格。

### 修正

- 動態效果：等待暫停的迴圈可能讓渲染器閒置，且影格要求懸而未決；現在影格會持續產生。
- HoldToConfirm、ConfirmMorph（長按模式）、Tabs 面板與 Carousel 可視範圍在重複使用剪裁區域時，沒有讓被剪裁的視覺元素失效，因此長按填滿不會移動，成長中的面板或調整大小後的輪播會保留過期的剪裁區域。
- Countdown：靜止的滾輪會繪製為一般字形，使滴答作響的錶面影格時間減半。
- 當 XAML 將 `Minimum` 設為高於目前的 `Maximum` 時（例如 `Minimum="360" Maximum="900"`），Slider 與 ElasticSlider 會因 `Math.Clamp` 擲出例外。
- 切換選取的索引標籤時，Tabs 不再捲動它所在的頁面；索引標籤清單會自行顯示選取的索引標籤。
- 圖庫瀏覽器主機：為 WebAssembly 建置原生 Skia，發佈時略過裁剪。

### 從 0.1.0-preview.1 升級

- 請將所有 TKCode.Arc 套件同時更新到相同版本。
- 新增的分類與控制項除 `UseArc()` 外不需額外設定。區塊與 DataGrid 需要各自的註冊（`UseArcBlocks()`、`UseArcAdvancedCharts()`）以及專案參照，詳見**安裝**。

## 0.1.0-preview.1 (2026-10-20)

首個預覽版本。
