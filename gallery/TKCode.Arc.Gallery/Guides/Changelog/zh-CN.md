---
title: 更新日志
source-hash: 4bc01938c05b
---

# 更新日志

TKCode.Arc 的所有重要变更，最新的在前。版本遵循[语义化版本](https://semver.org/)。从 1.0.0 起，破坏性 API 变更只在新的主版本中出现；更早的 `-preview` 版本在各发布版本之间可能变更 API。同样的列表也保存在仓库的 `CHANGELOG.md` 中。

每次发布附带的 NuGet 包：`TKCode.Arc`、`TKCode.Arc.Core`、`TKCode.Arc.Foundation`（0.3.2 起）、`TKCode.Arc.Fonts`、`TKCode.Arc.Icons.Lucide`、`TKCode.Arc.Blocks`、`TKCode.Arc.AdvancedCharts`、`TKCode.Arc.Special`、`TKCode.Arc.Workflow`、`TKCode.Arc.Dock`（0.4.0-preview.2 起）、`TKCode.Arc.Themes.Pixel`、`TKCode.Arc.Themes.Corners`、`TKCode.Arc.Mobile`、`TKCode.Arc.Terminal`、`TKCode.Arc.Audio`、`TKCode.Arc.Audio.Native`、`TKCode.Arc.Audio.Browser`、`TKCode.Arc.Templates`（0.4.0-preview.6 起）、`TKCode.Arc.Pdf`、`TKCode.Arc.Pdf.Native` 和 `TKCode.Arc.Pdf.Browser`（1.0.0 起）、`TKCode.Arc.Video`、`TKCode.Arc.Video.Native` 和 `TKCode.Arc.Video.Browser`（1.1.0-preview.1 起）、`TKCode.Arc.Markdown` 和 `TKCode.Arc.Highlighting`（1.1.1 起）、`TKCode.Arc.Ribbon`（1.2.0 起）、`TKCode.Arc.StreamMark`、`TKCode.Arc.StreamMark.TextMate`、`TKCode.Arc.StreamMark.RaTeX` 和 `TKCode.Arc.StreamMark.Mermaid`（1.3.0-preview.3 起）、`TKCode.Arc.Editor`、`TKCode.Arc.Editor.Controls` 和 `TKCode.Arc.Editor.Lsp`（1.3.2-preview.1 起）、`TKCode.Arc.QrCode`（1.3.2-preview.8 起）、`TKCode.Arc.Monarch`、`TKCode.Arc.DataGrid`、`TKCode.Arc.RichTextEditor`、`TKCode.Arc.Special.Ai`、`TKCode.Arc.Blocks.Core`、`TKCode.Arc.Blocks.App`、`TKCode.Arc.Blocks.Ai`、`TKCode.Arc.Blocks.Analytics`、`TKCode.Arc.Blocks.Screens` 和 `TKCode.Arc.Blocks.Marketing`（1.3.3-preview.11 起）、`TKCode.Arc.GradientMesh`（1.3.3-preview.12 起）。此外还有跟随主版本发布的预览包：`TKCode.Arc.Graphics3D`、`TKCode.Arc.Graphics3D.WebGpu`、`TKCode.Arc.Graphics3D.Controls` 和 `TKCode.Arc.Graphics3D.Browser`（1.2.0-preview.3 起）。

## 1.3.4-preview.6（2026-12-13）

补丁预览版：新增面向高密度实时参数屏的 `VirtualizingUniformWrapPanel` 与 `LazyValueField`，修复 `Dialog` 背景模糊重影伪影与主题切换后背景未刷新的问题，加固 `StreamMark` 窄表格流式边界，并完成 `Input` 与 `Field` 家族的深层按需实例化性能优化。无破坏性 API 变更。安装时使用 `--version 1.3.4-preview.6`（或 `--prerelease`）。

### 新增

- `VirtualizingUniformWrapPanel`（`TKCode.Arc`）：基于 `EffectiveViewportChanged` 的多列响应式虚拟化面板（`UseVirtualizingUniformWrapPanel()`、`VirtualizingUniformWrapPanelTokens`），支持容器回收、自适应（`MinItemWidth`、`MinColumns`、`MaxColumns`）或固定（`Columns`）列数、统一 `ItemHeight`、`OverscanRows`、二维方向键导航，以及多分组共享外层 `ScrollViewer`（[#264](https://github.com/AIDotNet/TKCode.Arc/issues/264)，PR [#270](https://github.com/AIDotNet/TKCode.Arc/pull/270)）。
- `LazyValueField`（`TKCode.Arc`）：静息态零编辑器值字段（`UseLazyValueField()`、`LazyValueFieldTokens`、`LazyValueCommitMode`、`LazyValueChangedEventArgs`、`LazyValueCommittedEventArgs`、`LazyValueFieldEditContext`），闲置时仅渲染轻量文本、编辑态才按需挂载默认编辑器或自定义 `EditorTemplate`，支持 `Immediate`/`Deferred` 批量提交（`IsDirty` / `:dirty`、`Commit()`、`Revert()`），默认关闭 `AnimateExternalUpdates` 适配 1 Hz 轮询并保护编辑态与未提交草稿，提供 `IsReadOnly` 快速路径（[#264](https://github.com/AIDotNet/TKCode.Arc/issues/264)，PR [#270](https://github.com/AIDotNet/TKCode.Arc/pull/270)）。

### 修复

- `ModalBackdrop` / `Dialog`（`TKCode.Arc.Core`）：将背景捕获从 48 DPI `RenderTargetBitmap.Render` 改为 96 DPI `VisualBrush` 缩放捕获，并在绘制前补足祖先窗口不透明背景底色，消除 Avalonia.Skia 非 96 DPI `_postTransform` 重影/双边与模糊边缘透出底层锐利文字的问题（[#265](https://github.com/AIDotNet/TKCode.Arc/issues/265)，PR [#267](https://github.com/AIDotNet/TKCode.Arc/pull/267)）。
- `ModalStack` / `ModalPresence` / `ThemeSwitcher`（`TKCode.Arc.Core`、`TKCode.Arc`）：`ModalStack` 订阅 `ArcThemeManager.StateChanged`、`ActualThemeVariantChanged` 与 `ResourcesChanged` 在切换主题时重建 `ModalBackdrop`（含 `ArcBrushTransition` 结束后的稳定重抓），失效缓存的 `ReduceTransparency`，提升 `ThemeSwitcherSnapshot` 的 `ZIndex` 至模态宿主上方并在揭幕动画前同步刷新背景（[#266](https://github.com/AIDotNet/TKCode.Arc/issues/266)，PR [#267](https://github.com/AIDotNet/TKCode.Arc/pull/267)）。
- `StreamMark`（`TKCode.Arc.StreamMark`）：以边界安全的 `Rune.DecodeFromUtf16` 替换 `Rune.GetRuneAt`（并修正 `FirstDifference` 避开尾部高代理字符）防止流式分块截断代理对时抛出 `ArgumentException`，同时修正 `\r\n` 边界截断/回退时的 `TextRunCache.InvalidateFrom` 失效位置（[#263](https://github.com/AIDotNet/TKCode.Arc/issues/263)，PR [#268](https://github.com/AIDotNet/TKCode.Arc/pull/268)）。

### 性能

- `Input` / `Field` / `FieldFrame` / `FieldTextBox`（`TKCode.Arc`）：在 `FieldLayout` 中引入按需管理模式，使 `Field`、`Input`、`PasswordField`、`Textarea`、`SearchField`、`SearchBox` 与 `PasswordStrength` 仅在首次非空时创建 `PART_Label`、`PART_Description` 与 `PART_Error`；`FieldFrame` 延迟创建 `PART_Prefix` / `PART_Suffix` 与 `AffixSpacing` 绑定；`FieldTextBox` 按需创建 `PART_Placeholder`（移除每实例 `MultiBinding` 与转换器）并精简冗余 `DynamicResource` 订阅——单个空白 `Input` 视觉树后代由 15 降至 9（−40%），静态 `DynamicResource` 订阅由 28–29 降至 11（−61%）（[#256](https://github.com/AIDotNet/TKCode.Arc/issues/256)，PR [#269](https://github.com/AIDotNet/TKCode.Arc/pull/269)）。

## 1.3.4-preview.5（2026-12-11）

补丁预览版：新增 `DateTimePicker` 与 `Calendar` 年/月快速选择，限制并滚动过长的 `ToastStack` 通知正文，将 `Tabs` 切换为 `Grid` 布局以开箱支持可滚动页签，并减少 `FieldMessage` 与 `Input`/`Field` 单实例模板开销。无破坏性 API 变更。安装时使用 `--version 1.3.4-preview.5`（或 `--prerelease`）。

### 新增

- `DateTimePicker`（`TKCode.Arc`）：独立日期时间选择器（`UseDateTimePicker()`、`DateTimePickerTokens`、`DateTimePickerSelectedDateTimeChangedEventArgs`），整合 `Calendar` 与 12/24 小时滚动时间列，支持分/秒精度、上下界裁剪、禁用日期、日期装饰、立即/清空/确认工作流、响应式并排与堆叠布局以及三语本地化（[#254](https://github.com/AIDotNet/TKCode.Arc/issues/254)，PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)）。
- `Calendar`（`TKCode.Arc`）：年/月快速选择视图（`CalendarViewMode` `Day`/`Month`/`Year`、`Calendar.ViewMode`、3×4 快选网格、完整键盘导航与 `Escape` 返回、`MotionValue<double>` 视图过渡）（[#254](https://github.com/AIDotNet/TKCode.Arc/issues/254)，PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)）。

### 变更

- `DatePicker`（`TKCode.Arc`）：打开弹层时重置 `Calendar.ViewMode` 为 `Day`，按 `Escape` 优先从月/年快选视图回退（[#254](https://github.com/AIDotNet/TKCode.Arc/issues/254)，PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)）。
- `ToastStack`（`TKCode.Arc`）：新增 `ToastStackTokenKind.MaxContentHeight`（默认 `240` px）并将正文包裹在纵向可滚动的 `ScrollViewer` 中（PR [#260](https://github.com/AIDotNet/TKCode.Arc/pull/260)）。
- `Tabs`（`TKCode.Arc`）：`TabsTheme` 根容器从纵向 `StackPanel` 改为 `Grid`（`RowDefinitions="Auto,*"`），使有界父容器内的可滚动页签开箱可用（[#256](https://github.com/AIDotNet/TKCode.Arc/issues/256)）。

### 性能

- `Input` / `Field` / `FieldMessage`（`TKCode.Arc`）：`FieldMessage` 延迟分配内部集合并短路空测量，以 `HasVisibleLabel` 替代 `PART_Label` 的 `MultiBinding`，移除冗余的继承型 `DynamicResource` 设置（[#256](https://github.com/AIDotNet/TKCode.Arc/issues/256)）。

## 1.3.4-preview.4（2026-12-10）

补丁预览版：为 `FluidTabControl` 新增 `SelectedItemBackground` 与 `SelectedItemForeground`，修复按需注册与 `UseArcAuto()` 下的共享本地化目录发现，并升级 StreamMark 与项目模板依赖。无破坏性 API 变更。安装时使用 `--version 1.3.4-preview.4`（或 `--prerelease`）。

### 新增

- `FluidTabControl`（`TKCode.Arc`）：新增与 `Tabs` 对齐的 `SelectedItemBackground` 与可继承 `SelectedItemForeground`（[#257](https://github.com/AIDotNet/TKCode.Arc/issues/257)，PR [#258](https://github.com/AIDotNet/TKCode.Arc/pull/258)）。

### 修复

- 按需注册与 `UseArcAuto()`（`TKCode.Arc.Foundation.Generators`）：修复嵌套与带前缀 XAML 标记扩展的共享本地化目录扫描，使选取器按需注册与 `UseArcAuto()` 正确注册 `PickerLangResources.Catalog`（[#255](https://github.com/AIDotNet/TKCode.Arc/issues/255)，PR [#259](https://github.com/AIDotNet/TKCode.Arc/pull/259)）。

### 变更

- 依赖升级（`TKCode.Arc.StreamMark.TextMate`、`TKCode.Arc.StreamMark.Mermaid`、`TKCode.Arc.Templates`）：升级 `TextMateSharp` / `TextMateSharp.Grammars` 至 `3.0.1`、`Svg.*` 托管包至 `5.2.5` 并更新模板 DI 默认版本。

## 1.3.4-preview.3（2026-12-09）

补丁预览版：覆盖 `Foundation`、`Core`、`TKCode.Arc`、`AdvancedCharts`、`Editor.Controls`、`Markdown`、`Highlighting`、`DataGrid`、`GradientMesh`、`Special`、`Special.Ai`、`Blocks.*` 与 `Mobile` 共 137 个源文件的全库渲染、虚拟化、主题切换与内存泄漏优化。现有公开 API 无变更。安装时使用 `--version 1.3.4-preview.3`（或 `--prerelease`）。

### 修复

- `MrrWaterfall`（`TKCode.Arc.Blocks.Analytics`）与计时器生命周期（`CopyButton`、`PixelMascotLoop`、`CoverFlowStage`）：修复静态标签订阅泄漏并确保离开视觉树时停止计时器。

### 性能

- **主题与动效引擎（`TKCode.Arc.Foundation`、`TKCode.Arc.Core`）**：跳过无效全树动效遍历与主题作用域通知；将 113 处 fire-and-forget `AnimateTo` 替换为零分配 `MotionValue<T>.Start`。
- **表格、选择器、搜索、图表、编辑器、Markdown、GradientMesh、Special、Blocks 与 Mobile**：`TreeTable` 视口虚拟化与行池化、`CommentThread` 惰性子树、`CodeEditor`/`DiffEditor` 分帧后台词法化、`ChatThread` `Markdown` 池化复用、分块 `MonarchCodeHighlighter` 以及跨 `GradientMesh`/`ServerRack`/`Special`/`Blocks` 的静态位图缓存层。

## 1.3.4-preview.2（2026-12-09）

补丁预览版：修复 Markdown 文本重排崩溃与 `SplashScreen` 重新打开不透明度问题，进一步优化 `ServerRack` 稳态渲染并更新项目模板。现有公开 API 无变更。安装时使用 `--version 1.3.4-preview.2`（或 `--prerelease`）。

### 修复

- `StreamMark`（`TKCode.Arc.StreamMark`）：宽度重排不再错误释放 Avalonia `TextRunCache` 持有的已整形文本 run。
- `SplashScreen`（`TKCode.Arc`）：修复初始关闭态应用模板后再打开时控件不透明度未恢复的问题。

### 性能

- `ServerRack`（`TKCode.Arc.Special`）：预烘焙程序化材质与渲染缓存，稳态仿真热路径分配接近于零。

## 1.3.4-preview.1（2026-12-09）

补丁预览版：在 `TKCode.Arc.Special` 中新增交互式 `ServerRack` 服务器机架组件，并带来 `FolderStack` 弹簧预计算、位图缓存与增量属性更新性能优化。现有公开 API 无破坏性变更。安装时使用 `--version 1.3.4-preview.1`（或 `--prerelease`）。

### 新增

- **特色动效组件（`TKCode.Arc.Special`）**：
  - `ServerRack`（`Data`）：拟物拉丝金属 1U/2U 服务器机架状态视图（`ServerRackUnit`、`ServerRackUnitKind.Server`/`Switch`/`Storage`、`ServerRackUnitStatus`），包含程序化拉丝铝与粉末喷涂材质、指针跟随/空闲漂移高光、随负载泊松闪烁的活动指示灯、2U 六边形冲孔网罩后旋转风扇、24 口交换机端口灯、12 盘位存储灯、嵌入式发光 LCD 读数、240 Hz 硬止挡弹簧抽屉与橡皮筋拖拽物理、三层伸缩滚珠导轨及卡扣闪光、随展开退出的滚花手拧螺丝、整座机架撞击微晃与缓冲、深色玻璃顶盖屏与 3 路 Catmull-Rom 实时滚动折线图（CPU、内存、网络）、完整电源重启周期与恢复光环/扫光/绿色波浪庆祝动效，以及完整键盘导航与无障碍实时播报（`UseServerRack()`）。

### 性能

- `FolderStack`（`TKCode.Arc.Special`）：静态预计算物理弹簧常数、零分配几何投影与帧循环热路径、使用位图缓存优化卡片阴影与翻盖表面并去除多余边框包装、支持列表项属性增量更新而不唤醒动效，以及预览过渡期间精细控制遮罩的动态合成生命周期。

## 1.3.3（2026-12-07）

1.3.3 稳定版，汇总 `1.3.3-preview.1` 至 `1.3.3-preview.13`，并包含全新的 `FolderStack` 组件以及覆盖所有包的分配、内存与视觉树生命周期优化。自 `1.3.3-preview.13` 起无现有公共 API 变更。

### 亮点

- **模块化拆包**：10 个新的独立包——`TKCode.Arc.Monarch`、`TKCode.Arc.DataGrid`、`TKCode.Arc.RichTextEditor`、`TKCode.Arc.Special.Ai`、`TKCode.Arc.Blocks.Core`、`TKCode.Arc.Blocks.App`、`TKCode.Arc.Blocks.Ai`、`TKCode.Arc.Blocks.Analytics`、`TKCode.Arc.Blocks.Screens` 与 `TKCode.Arc.Blocks.Marketing`——外加独立的 `TKCode.Arc.GradientMesh` 包，应用只需引用（并分发）用到的部分。
- **裁剪安全的按需与自动注册**：源生成器产出逐组件（`Use<Component>()`）与逐分类（`Use<Category>()`）注册方法并自动解析跨包依赖，配合应用侧 `<ArcAutoRegister>true</ArcAutoRegister>` / `UseArcAuto()` 扫描——实测裁剪后 Arc DLL 减少 90.6%，NativeAOT 可执行文件缩小 76.6%。
- **新组件**：17 个 uiarc.dev 组件（`WaveText`、`LensRange`、`ChordDiagram`、`Beeswarm`、`PadlockToggle`、`DotMatrixLoader`、`GooeyMenu`、`SpoilerDust`、`GestureOnboarding`、`InfiniteMoodboard`、`OfficesMap`、`ManifestoScroll`、`ZoomIntoUi`、`AuroraHero`、`LogoField`、`FooterMarquee`、`GradientMesh`）、`FolderStack`、`SearchBox`、`SplashScreen`、`FullScreenPanel` 与窗口全屏、`ArcSmoothScroll`，以及内置中国农历与二十四节气的日历日期装饰。
- **全面采用 Monarch 高亮**：代码高亮切换到 Arc 自有的 Monarch 分词器（不再使用 TextMate）：流式高亮平均快 7.7 倍，分配约为十分之一，首个块快 6 倍，且无原生库依赖。
- **代码编辑器**：光标、选区、撤销/重做与查找 API，以及开箱即用的 LSP 语义高亮。
- **Graphics3D**：斜角 PBR 卡片几何、程序化影棚柔光箱环境、HiDPI 渲染缩放，以及 WebAssembly 上的零拷贝 GPU 回读呈现。
- **C# 15 / .NET 11**：紧凑的令牌描述符生成、`net11.0` 原生 Zstandard，以及可选启用的 Runtime Async（`<ArcRuntimeAsync>true</ArcRuntimeAsync>`；默认关闭，使 `net11.0` 库可在基于 Mono 的 WebAssembly 上运行）。
- **内存与分配**：覆盖全库的优化——fire-and-forget 动画不再分配完成 Task、主题资源字典共享、平滑滚动禁用时零开销、懒加载的 Spinner 动画循环、Lucide 几何缓存、流式图像加载，以及渲染密集控件中的不可变画笔与池化可视元素。

## 1.3.3-preview.13（2026-12-07）

紧急修复预览版：将 `net11.0` 构建上的 .NET 11 Runtime Async（`runtime-async=on`）改为默认关闭、按需开启（`<ArcRuntimeAsync>true</ArcRuntimeAsync>`），修复 `net11.0` 库程序集在 WebAssembly（`net11.0-browser`）等 Mono 运行时目标上调用异步方法崩溃的问题。安装时使用 `--version 1.3.3-preview.13`（或 `--prerelease`）。

### 修复

- **构建（`net11.0` / WebAssembly）**：在 `build/ProjectDefaults.props` 中将 `runtime-async=on` 改为默认关闭（通过 `<ArcRuntimeAsync>true</ArcRuntimeAsync>` 显式开启）。WebAssembly（`net11.0-browser`）所用的 Mono 运行时不支持 .NET 11 Runtime Async，会导致 `net11.0` 包中的 `async` 方法在入口即抛出异常，进而打断 Avalonia Browser 的首次尺寸回调，使高分屏画布停留在 `1.0` 渲染缩放（仅渲染左上角四分之一区域）。

## 1.3.3-preview.12（2026-12-07）

引入 17 个全新 uiarc.dev 组件与独立包 `TKCode.Arc.GradientMesh`（`UseArcGradientMesh()`）的补丁预览版，同时新增 `SearchBox`、`SplashScreen`、`FullScreenPanel`、`ArcSmoothScroll`、日历日期装饰（内置农历与二十四节气）、`TreeView` / `Tabs` 选中色属性（[#249](https://github.com/AIDotNet/TKCode.Arc/issues/249)），修复 `ReorderableList` 拖拽预览阴影与圆角裁剪（[#250](https://github.com/AIDotNet/TKCode.Arc/issues/250)），并带来热点渲染与导出性能优化。现有公开 API 无破坏性变更。安装时使用 `--version 1.3.3-preview.12`（或 `--prerelease`）。

### 新增

- **全新独立包 `TKCode.Arc.GradientMesh`**（`UseArcGradientMesh()`）：
  - `GradientMesh`：实时交互式网格渐变编辑器与全幅动态背景渲染器，支持线性光平滑步进（smoothstep）色点混合、8 条整数频率 Lissajous 漂移轨道（20 秒无缝循环）、确定性胶片颗粒、可拖拽与键盘操控的色点手柄（滚轮/键盘调节扩散半径、双击新增）、浮动毛玻璃检视器（9 组精选色板 + HSV/Hex 取色、颗粒、漂移开关与随机平滑变形）、CSS 导出（`radial-gradient` + `@property`/`@keyframes` + SVG 噪点）以及纯托管 RFC 2083 2400×1600 PNG 导出（`ExportPngBytes`、`SavePngAsync`）。
- **核心组件（`TKCode.Arc` 与 `TKCode.Arc.Core`）**：
  - `WaveText`（`TextEffects`）：按字素弹簧传播的波浪文本动效，支持 `Wave`、`Bounce`、`Scatter` 变体、`Both`/`Hover`/`InView`/`Manual` 触发器、`Play()` 以及 OKLab 抬升着色。
  - `LensRange`（`Sliders`）：双滑块鱼眼放大刻度范围滑块，带高斯 Dock 隆起、磁吸预设档位、靠近时自动融合为单胶囊的弹簧数值气泡以及完整键盘与无障碍支持。
  - `SearchBox`（`TextFields`）：带锚定自定义弹出面板且不抢占输入框焦点的搜索框（`PopupContent`、`PopupContentTemplate`、`IsPopupOpen`、`OpenOnFocus`、`OpenOnInput`、`MatchAnchorWidth`、`CloseOnEscape`、`CloseOnOutsidePress`）。
  - `SplashScreen`（`Overlays`）：应用启动遮罩，支持品牌内容、标题、副标题、实时状态文本、确定/不确定进度、`MinimumDuration`、`AutoCloseAfter`、`DismissWhenAsync` 以及遵循动效级别的 `SplashTransition`（`None`、`Fade`、`ScaleFade`、`SlideUp`）。
  - `FullScreenPanel`（`Layout`）与窗口全屏（`ArcWindow`、`TitleBar`、`WindowCaptionButtons`）：无需重建视觉子树即可将任意面板、图表或编辑器展开至 `Content`、`Window` 或 `System` 全屏模式，并新增 `ArcWindow.ToggleFullScreen()`、`TitleBar.ShowFullScreenButton` / `ToggleFullScreen()` 及多语言全屏标题栏按钮。
  - `ArcSmoothScroll`（`TKCode.Arc.Core`）：面向 `ScrollViewer` 的统一平滑滚轮滚动（`UseArcSmoothScrolling()`、`ArcSmoothScroll.DefaultEnabled` 以及附加属性 `IsEnabled`、`Duration`、`StepSize`），保留原生触控板惯性并遵循 `ArcMotionLevel`。
  - `Calendar` 与 `DatePicker`：新增 `DayDecorationProvider`、`RefreshDays()`、`CalendarDayDecoration`、`CalendarDayTone` 以及内置 `CalendarDayProviders`（含二十四节气的 `ChineseLunar`、`WorkdaysAndHolidays` 与 `Compose`）。
  - `Tabs` 与 `TreeView`：新增 `SelectedItemBackground` 与 `SelectedItemForeground` 画刷属性，便于自定义选中页签和树行配色（[#249](https://github.com/AIDotNet/TKCode.Arc/issues/249)）。
  - `Popover`：新增 `FocusPolicy`（`MoveIntoSurface` / `KeepAnchor`）与 `MatchAnchorWidth`。
  - `Select`、`Combobox`、`MultiSelect`、`MorphSelect`、`Cascader` 与 `ChipGroup`：新增 `RefreshItems()` 并支持 `INotifyPropertyChanged` 与 `ArcLanguage` 变化时自动刷新选项。
- **高级图表（`TKCode.Arc.AdvancedCharts`）**：
  - `ChordDiagram`：圆形流量和弦图，支持平面双边三次贝塞尔丝带、首屏圆环绘制与丝带倾泻、弹簧数据集/周期变形、分组隔离、环内滑行双向提示、响应式图例与键盘导航。
  - `Beeswarm`：无重叠圆填充散点图，支持弹簧指标/分组切换、线性/对数坐标、尺寸编码、带拖拽手柄与实时摘要的水平范围刷选、参考/中位线以及分类图例过滤。
- **特色动效组件（`TKCode.Arc.Special`）**：
  - `PadlockToggle`（`Loaders`）：拟物拉丝不锈钢挂锁隐私开关，内置 240 Hz 锁梁按压/弹扣/旋转物理、锁体回弹、钥匙孔强调光晕与冲击波闪光、滚动 Public/Private 标签、拖拽/键盘控制及只读晃动反馈。
  - `DotMatrixLoader`（`Loaders`）：6 种点阵动画图案（`Wave`、`Spiral`、`Rain`、`Ripple`、`Snake`、`Scan`）、按图案顺序推进的确定进度填充及像素点勾/叉完成态。
  - `GooeyMenu`（`DocksTabs`）：基于解析相切连续元球桥接的液态浮动菜单按钮，在 `Up`/`Down`/`Left`/`Right` 方向流畅拉伸、收缩并融合，附带浮动标签胶囊与快捷键提示。
  - `SpoilerDust`（`Playful`）：面向文本与媒体的闪烁漂浮粒子剧透遮罩，支持点击位置径向冲击波揭开、指针拨开及可切换的重新遮挡。
  - `GestureOnboarding`（`Cursor`）：4 页交互式手势引导轮播（`Swipe`、`PressAndHold`、`DoubleTap`、`PullToRefresh`），内置真实迷你界面、同步半透明手势教练层、完成摘要及完整键盘替代操作。
  - `InfiniteMoodboard`（`Galleries`）：无边界环面 2D 照片画布，支持零重叠平铺视觉对象池、`DragTracker`/`VelocityTracker` 惯性抛掷、速度视差/倾角与弹簧全屏展开变形。
- **营销区块（`TKCode.Arc.Blocks.Marketing` 与 `BlockCatalog`）**：
  - `OfficesMap`（`Content`）：基于 Natural Earth 罗宾逊投影的点阵世界地图，实时计算太阳昼夜晨昏线，带脉冲办公点信标、实时当地时间、连接弧线与滑行城市详情卡。
  - `ManifestoScroll`（`Content`）：大号展示字体滚动宣言，支持逐词阅读头点亮、`*emphasis*`/`Highlight`/`EmphasisWords` 强调、错峰句锁、粘性滚动跟踪与按弧长渐进绘制的手写签名。
  - `ZoomIntoUi`（`Features`）：滚动驱动的对数缩放镜头，以逆缩放无漂移焦点从矢量产品仪表盘（或自定义内容）平滑推近至单个数据点，并同步字幕与标注。
  - `AuroraHero`（`Heroes`）：全屏极光首屏区块，含多层上升极光幕布、与极光相位锁定的毛玻璃窗口边缘高光、逐词标题浮现及实时两阶段自动工单分流演示。
  - `LogoField`（`SocialProof`）：品牌配色客户 Logo 墙，指针经过时以阻尼弹簧磁力避让并在离开后回弹，支持展开内联/覆盖案例卡片与网格键盘漫游导航。
  - `FooterMarquee`（`HeadersFooters`）：编辑风格页脚，超大连续品牌字标跑马灯与页面滚动速度耦合，随弹簧倾斜变形，支持拖拽惯性搓动与悬停缓速。

### 性能

- `GradientMesh`（`TKCode.Arc.GradientMesh`）：按行提升色斑裁剪、SIMD `Vector<float>` 平滑步进像素光栅化（256×170 提速 4.1×）、基于 `ArrayPool<byte>` 的并行分带 PNG 编码（2400×1600 提速 2.1×、内存分配降低 43%）以及后台线程 `SavePngAsync`，避免导出阻塞 UI 线程。
- `OfficesMap` 与 `InfiniteMoodboard`：将约 1,600 个陆地圆点与画布网格点合批为缓存的 `StreamGeometry` 路径，避免逐点绘制调用。
- `DotMatrixLoader`、`ManifestoScroll`、`ChordDiagram`、`Beeswarm`、`GestureOnboarding` 与 `AuroraHero`：消除逐元素及整帧 `PushOpacity` 离屏保存层，缓存静态轨道几何与平铺噪点画刷，预排序 `BeeswarmLayout` 行顺序，并将可变 `Pen` 替换为 `ImmutablePen`。
- `PadlockToggle`：跨实例共享确定性拉丝金属噪点纹理，脱离视觉树时释放 `WriteableBitmap`，空闲帧跳过 240 Hz 子步进，并缓存令牌度量。
- `SpoilerDust`、`GooeyMenu`、`LogoField` 与 `LensRange`：复用可变 `RadialGradientBrush` 遮罩、使用正弦查找表与泰勒旋度近似、缓存令牌与品牌画刷，并对超 5σ 远端刻度提前短路。

### 修复

- `ReorderableList`（`TKCode.Arc`）：拖拽预览的 `VisualBrush` 不再捕获行抬升阴影，并将预览四角精确裁剪至条目圆角（[#250](https://github.com/AIDotNet/TKCode.Arc/issues/250)）。

## 1.3.3-preview.11（2026-12-06）

功能预览版：引入模块化分包（新增 10 个聚焦独立包）、源码生成的裁剪安全按需注册与自动注册（`<ArcAutoRegister>true</ArcAutoRegister>` / `UseArcAuto()`）、C# 15 / .NET 11 体积与性能优化，以及 Graphics3D 的零回读浏览器 Skia GL 呈现。安装时使用 `--version 1.3.3-preview.11`（或 `--prerelease`）。

### 新增

- **源码生成的按需注册（`TKCode.Arc.Foundation` 与 `TKCode.Arc.Foundation.Generators`）**：
  - `[ArcComponentRegistry]` 生成无反射、裁剪安全的单组件（`Use<Component>()`）与分类（`Use<Category>()`）注册方法，并支持同程序集与跨包语义级 XAML/C# 依赖解析，无需引用 `ArcGeneratedAssets`，使 ILLink 与 NativeAOT 可剥离未使用的控件、设计令牌、本地化目录与编译 XAML 主题。
  - `ArcBuilder.ConfigurePackage` 以叠加方式合并重复与跨包的选择性注册（按包去重令牌、主题与语言目录）。
  - 已在 `TKCode.Arc`、`TKCode.Arc.AdvancedCharts`、`TKCode.Arc.DataGrid`、`TKCode.Arc.RichTextEditor`、`TKCode.Arc.Mobile`、`TKCode.Arc.Special`、`TKCode.Arc.Special.Ai` 及全部五个 `TKCode.Arc.Blocks.*` 领域包上启用。
  - 应用端自动注册：设置 `<ArcAutoRegister>true</ArcAutoRegister>`（可选 `<ArcComponent Include="..." />`）扫描应用的 `.axaml` 与 `.cs` 源码并生成 `arc.UseArcAuto()`，实测裁剪后 Arc DLL 体积减少 90%–94%，NativeAOT 可执行文件减少 61%–77%。
- **全新拆分包**（保持既有 `TKCode.Arc` 命名空间与令牌标识）：
  - `TKCode.Arc.Monarch`：从 `TKCode.Arc.Editor` 拆出的纯 .NET Monarch 词法器与 90 种内置语言定义；`TKCode.Arc.Highlighting` 现依赖 `TKCode.Arc.Monarch` 而非 `TKCode.Arc.Editor`。
  - `TKCode.Arc.DataGrid`：从 `TKCode.Arc.AdvancedCharts` 拆出的独立电子表格 `DataGrid` 包（`UseArcDataGrid()`）。
  - `TKCode.Arc.RichTextEditor`：从 `TKCode.Arc` 拆出的独立块式富文本编辑器 `RichTextEditor` 包（`UseArcRichTextEditor()`）。
  - `TKCode.Arc.Special.Ai`：从 `TKCode.Arc.Special` 拆出的 52 个 AI 特色组件独立包（`UseArcSpecialAi()`）。
  - `TKCode.Arc.Blocks.Core`、`TKCode.Arc.Blocks.App`、`TKCode.Arc.Blocks.Ai`、`TKCode.Arc.Blocks.Analytics`、`TKCode.Arc.Blocks.Screens`、`TKCode.Arc.Blocks.Marketing`：按领域拆分的区块包，`TKCode.Arc.Blocks` 保留为聚合引用全部五个包的伞包。

### 性能与体积（C# 15 / .NET 11）

- 在所有库包的 `net11.0` 目标上启用 `runtime-async=on`（可通过 `<ArcRuntimeAsync>false</ArcRuntimeAsync>` 关闭），`net11.0` Release 程序集体积最高减少 5.1%。
- `TKCode.Arc.Foundation.Generators` 改用紧凑的 `ArcTokenDescriptor.Create(...)` 发射方式，消除约 450 个生成的令牌描述符子类，节省约 195 KB。
- `TKCode.Arc.Graphics3D` 在 `net11.0` 上使用原生 `System.IO.Compression.ZstandardDecoder` 解码 KTX2；采用 C# 15 `closed class` AST 层次与集合容量表达式；`TKCode.Arc.Graphics3D.Browser` 新增零回读 `BrowserSkiaGlPresenter`。

### 变更与迁移

- 使用 `DataGrid`、`RichTextEditor` 或 AI 特色组件的应用需分别引用 `TKCode.Arc.DataGrid`（`UseArcDataGrid()`）、`TKCode.Arc.RichTextEditor`（`UseArcRichTextEditor()`）或 `TKCode.Arc.Special.Ai`（`UseArcSpecialAi()`）；`TKCode.Arc.Blocks` 用户可继续使用聚合包，或按需切换为单个 `TKCode.Arc.Blocks.*` 包。

## 1.3.3-preview.10（2026-12-04）

补丁预览版：优化 WebAssembly 与位图呈现模式下 `Viewport3D` 的性能（零拷贝 GPU 垂直翻转回读、紧凑立方体贴图 IBL 预滤波与查找表加速 `StudioEnvironment`）。安装时使用 `--version 1.3.3-preview.10`（或 `--prerelease`）。

### 变更

- `TKCode.Arc.Graphics3D.Controls`：单线程 / 浏览器 `BitmapPresenter` 通过 `OffscreenFramebuffer.ReadInto` 直接将 OpenGL/WebGL 帧缓冲读入锁定的 `WriteableBitmap`，并在 `Draw()` 中由 GPU 执行垂直翻转。
- `TKCode.Arc.Graphics3D`：`Renderer` 不再在 IBL 预滤波前将紧凑程序化 `CubeTexture` 放大到 `512×512`，浏览器 WebAssembly 使用 `64×64` / 32 采样 GGX 预滤波，`StudioEnvironment.Create` 采用预计算 sRGB 查找表加速。

## 1.3.3-preview.9（2026-12-04）

补丁预览版：为 `TKCode.Arc.Graphics3D` / `Viewport3D` 新增倒角 PBR 卡片几何体、程序化摄影棚柔光箱环境立方体贴图及 HiDPI 渲染缩放上限控制。安装时使用 `--version 1.3.3-preview.9`（或 `--prerelease`）。

### 新增

- `TKCode.Arc.Graphics3D`：新增 `RoundedCardGeometry`（带正面、水平镜像背面、平滑金属边缘与切线帧的倒角圆角卡片几何体）以及 `StudioEnvironment.CreateSoftbox(...)`。
- `Viewport3D`（`TKCode.Arc.Graphics3D.Controls`）：新增 `MaxRenderScale`（`double`，默认 `0` 表示不限制），用于在高 DPI 屏幕上限制内部渲染缩放倍率。

### 变更

- `TKCode.Arc.Graphics3D.Controls`：`BitmapPresenter` 改用固定内存的 `Buffer.MemoryCopy` 翻转渲染行，消除逐行 `Marshal.Copy` 分配。

## 1.3.3-preview.8（2026-12-03）

补丁预览版：改进 `CodeEditor` 的 LSP 语义高亮，使已连接的语言服务器开箱即为类、接口、方法、只读变量和已弃用符号正确着色。安装时使用 `--version 1.3.3-preview.8`（或 `--prerelease`）。

### 新增

- `CodeEditor`（`TKCode.Arc.Editor.Controls`）：新增 `SemanticHighlighting`（`bool`，默认 `true`），对应 Monaco 的 `semanticHighlighting.enabled` 选项。

### 修复

- `TKCode.Arc.Editor` 与 `TKCode.Arc.Editor.Controls`：`StandaloneSemanticTokensTheme` 仅匹配显式规则，按图例顺序无关解析修饰符并沿标准 LSP 上级类型回退；内置 `arc` 明暗主题补齐完整的 VS Code Light+/Dark+ 语义令牌规则，并将延迟空闲计时器安全封送至 UI 线程。

## 1.3.3-preview.7（2026-12-03）

依赖更新预览版：升级至 Avalonia 12.2.1、Mermaider 0.19.0 及 Svg 5.2.4 托管包，无 Arc API 变更。安装时使用 `--version 1.3.3-preview.7`（或 `--prerelease`）。

### 变更

- Avalonia 12.2.0 → 12.2.1（所有包依赖范围更新为 `[12.2.1, 13.0.0)`）；`TKCode.Arc.StreamMark.Mermaid` 将 Mermaider 由 0.18.0 升级至 0.19.0，并将 `Svg.Model`、`Svg.Custom`、`ShimSkiaSharp` 与 `Svg.SceneGraph` 由 5.2.3 升级至 5.2.4。

## 1.3.3-preview.6（2026-12-03）

预览版：将代码高亮全面迁移至 Arc 自研 Monarch 词法器（移除 TextMate：流式高亮平均提速 7.7×、内存分配降至约十分之一、首个代码块提速 6× 且零原生库依赖），补齐 TextMate 覆盖的全部语言文法，并优化 `CodeEditor` 大文档编辑性能。安装时使用 `--version 1.3.3-preview.6`（或 `--prerelease`）。

### 变更

- `TKCode.Arc.Highlighting`：`UseArcHighlighting()` 改为使用纯 .NET Monarch 词法器替代 TextMate，覆盖 TextMate 原有全部语言（新增 JSON、JSX/TSX、Makefile、TOML、LaTeX、BibTeX、AsciiDoc、Typst、Groovy、HLSL、ShaderLab、x86 汇编、日志与忽略文件文法，并修补 C#、Python、Shell、YAML 与 TypeScript 文法）。
- `CodeEditor` 与 `TKCode.Arc.Editor`：超过 16K 字符合并 `Text` 重建、延后自动换行、共享断行计算器、按行括号配对着色、空闲分片后台词法化与预编译正则搜索。

### 移除

- **破坏性变更（维护者决定）**：从 `TKCode.Arc.Highlighting` 移除依赖 TextMateSharp 的 `ArcHighlighting.SharedHighlighter` 以及 `ArcHighlightLanguages` 构建属性。需直接使用 TextMate 的应用可引用 `TKCode.Arc.StreamMark.TextMate`。

## 1.3.3-preview.5（2026-12-02）

补丁预览版：为 `Countdown` 新增单位标签显隐与格式化选项，并移除折叠 `Sidebar` 首节顶部的空白占位。安装时使用 `--version 1.3.3-preview.5`（或 `--prerelease`）。

### 新增

- `Countdown`（`TKCode.Arc`）：新增 `AreUnitLabelsVisible`（`bool`，默认 `true`）与 `UnitLabelFormatter`（`Func<CountdownUnits, string?>?`）（[#242](https://github.com/AIDotNet/TKCode.Arc/issues/242)）。

### 修复

- `Sidebar`（`TKCode.Arc.Blocks`）：折叠为图标轨时隐藏首个可见分组顶部的空白标题占位，并忽略空标题分组（[#243](https://github.com/AIDotNet/TKCode.Arc/issues/243)）。

## 1.3.3-preview.4（2026-12-02）

补丁预览版：修复五项反馈问题（`ThemeSwitcher` HiDPI 过渡重影、`NumberField` 紧凑高度、`SignaturePad` 裁剪与边界、`Dock` 自动隐藏切换按钮以及跨包圆角/像素预设容错），无公开 API 变更。安装时使用 `--version 1.3.3-preview.4`（或 `--prerelease`）。

### 变更

- `DockGroupView`（`TKCode.Arc.Dock`）：停靠工具分组在允许自动隐藏时于溢出/菜单按钮旁直接显示自动隐藏切换按钮（`PART_AutoHide`）（[#240](https://github.com/AIDotNet/TKCode.Arc/issues/240)）。

### 修复

- `ThemeSwitcher`（`TKCode.Arc`）：在 HiDPI 屏幕上通过 `VisualBrush` 按物理像素尺寸采集 96 DPI 快照，避免 Skia 二次缩放重影（[#232](https://github.com/AIDotNet/TKCode.Arc/issues/232)）。
- `NumberField`（`TKCode.Arc`）：实现 `NumberFieldToken.ApplyCompact` 以对齐紧凑密度 `ControlSize` 高度（[#238](https://github.com/AIDotNet/TKCode.Arc/issues/238)）。
- `SignaturePad`（`TKCode.Arc`）：将笔迹与清屏擦除裁剪到内圆角边界内，并约束超出画板边界的拖拽轨迹（[#239](https://github.com/AIDotNet/TKCode.Arc/issues/239)）。
- `TKCode.Arc.Foundation` / `TKCode.Arc.Themes.Corners` / `TKCode.Arc.Themes.Pixel`：内置跨包预设在搭配较新主题包与较旧控件包时自动跳过未知令牌名（[#241](https://github.com/AIDotNet/TKCode.Arc/issues/241)）。

## 1.3.3-preview.3（2026-12-01）

预览版：为 `CodeEditor` 增加光标、选区、撤销/重做与查找 API，为选择控件新增 `Ghost` 变体，新增直角标题栏按钮、公开 `SegmentedItem`、`ToggleGroup` / `SegmentedControl` 选中色与缩略图尺寸的 Markdown 图片（`MarkdownServices.ImageMaxSize`），并修复选择触发器状态与代码编辑器悬浮卡片阴影。安装时使用 `--version 1.3.3-preview.3`（或 `--prerelease`）。

### 新增

- `CodeEditor`（`TKCode.Arc.Editor.Controls`）：光标与选区 API（`GetPosition`、`SetPosition`、`GetSelection`、`SetSelection`、`RevealLine`/`RevealPosition`/`RevealRange`、`CursorPositionChanged`、`CursorSelectionChanged`，#228）、代码驱动的撤销/重做（`CanUndo`、`CanRedo`、`Undo`、`Redo`、`PushUndoStop`、`UndoRedoStateChanged`，#233）以及 `ShowFind()` / `ShowFindReplace()` / `CloseFind()`（#233）。
- `ToggleGroup` 与 `SegmentedControl`（`TKCode.Arc`）：新增 `SelectedItemBackground` 与 `SelectedItemForeground`（#227）；公开 `SegmentedItem` 并配套 `SegmentedItemToken`（#231）。
- `ArcWindow` / `TitleBar` / `WindowCaptionButtons`：新增 `CaptionButtonVariant`（`Round` | `Rectangle`，#230）。
- `Select`、`Combobox`、`MultiSelect` 与 `DropdownMenu`：新增 `FieldVariant`（`Outline` | `Ghost`）与 `DropdownMenu.Size`（[#229](https://github.com/AIDotNet/TKCode.Arc/issues/229)）。
- `MarkdownServices.ImageMaxSize` 与本地文件头尺寸探测（`TKCode.Arc.StreamMark`）：按缩略图上限解码与渲染 Markdown 图片，点击后仍在查看器中打开原图。

### 修复

- `Select`、`Combobox` 与 `MultiSelect`：将触发器静止态画刷与内边距移至样式 Setter，使悬停、按下、打开、聚焦与 `:has-selection` 状态正确覆盖生效。
- `CodeEditor`（`TKCode.Arc.Editor.Controls`）：悬浮提示、参数提示与问题卡片不再在圆角处裁切阴影。

## 1.3.3-preview.2（2026-12-01）

修复 `HoverCard` 误触发打开的补丁预览版，无公开 API 变更。安装时使用 `--version 1.3.3-preview.2`（或 `--prerelease`）。

### 修复

- `HoverCard`（`TKCode.Arc`）：触发器在静止指针下出现或位移时不再自动弹出；打开延时仅在触发器内产生真实指针移动后开始计时，等待期间移动超过 24 px 会重新计时。

## 1.3.3-preview.1（2026-11-30）

聚焦 `TKCode.Arc.Editor`、`TKCode.Arc.Editor.Controls` 与 `TKCode.Arc.Editor.Lsp` 的性能、内存、视觉树生命周期清理与 C# 13 / 14 / 15 语法现代化的补丁预览版，无公开 API 变更。安装时使用 `--version 1.3.3-preview.1`（或 `--prerelease`）。

### 变更

- `TKCode.Arc.Editor`：PieceTree 内联 `Piece` 结构体与 `string.Create` 切片提取（4 万行按键延迟降低 67.2%）、Monarch `FrozenSet` / `ReadOnlySpan<char>` / 对象池收集器（分配降低 98.2%）、基于竞技场数组的 `MyersDiffAlgorithm`（提速 5.4×–7.0×）、SIMD 括号配对与换行快路径以及 C# 15 `closed` 类层次。
- `TKCode.Arc.Editor.Controls` 与 `TKCode.Arc.Editor.Lsp`：消除每帧冗余视口查询（热滚动分配降低 39.7%），LSP 帧编解码改用 `ValueTask` 与 `Utf8Parser`/`Utf8Formatter`（耗时降低 43.4%、分配降低 58.0%）。

### 修复

- `CodeEditorMinimap` 与 `CodeEditorView`：脱离视觉树时立即释放缩略图 `WriteableBitmap` 与瞬态渲染缓存。

## 1.3.2（2026-11-30）

1.3.2 稳定版，汇总 `1.3.2-preview.1` 至 `1.3.2-preview.8`，并包含 `TKCode.Arc`、`TKCode.Arc.Core`、`TKCode.Arc.StreamMark`、`TKCode.Arc.Blocks`、`TKCode.Arc.Mobile`、`TKCode.Arc.Workflow`、`TKCode.Arc.Pdf`、`TKCode.Arc.Video` 与 `TKCode.Arc.Audio.Native` 的稳定性、性能与内存管理修复。

### 亮点

- **新包**：`TKCode.Arc.Editor`、`TKCode.Arc.Editor.Controls`、`TKCode.Arc.Editor.Lsp` 与 `TKCode.Arc.QrCode`。
- **移动端**：12 个新触控控件、`TabbarItem` 徽标、Android 返回键协调、软键盘避让与跨平台 `Haptics`。
- **控件与基础层**：文本输入与 `SelectableTextBlock` 的 `TextContextMenu` 默认右键菜单、选择菜单 `FontWeight` 透传与 `ArcViewport` 宽度上限、JSON 语言文件支持以及 `WorkflowNode.PortLayout`。
- **稳定性与性能**：视觉树脱离清理、StreamMark 缓存与生命周期修复、`MotionValue` 分配优化以及 `WorkflowCardShadow` 性能提升。

## 1.3.2-preview.8（2026-11-29）

引入独立 `TKCode.Arc.QrCode` 包的补丁预览版：零依赖、NativeAOT 安全的 ISO/IEC 18004 QR Code Model 2 编码引擎（`TKCode.Arc.Qr`），以及仅依赖 `TKCode.Arc.Core`、同时适用于桌面与移动应用的 Arc 风格 `QrCode` 控件（`UseArcQrCode()`）。现有公开 API 无破坏性变更。安装时使用 `--version 1.3.2-preview.8`（或 `--prerelease`）。

### 新增

- `TKCode.Arc.QrCode`（新包，仅依赖 `TKCode.Arc.Core`；通过 `UseArcQrCode()` 注册）：
  - 纯 .NET 编码引擎（`TKCode.Arc.Qr`）：`QrEncoder`（ISO/IEC 18004 Model 2，版本 1–40，L/M/Q/H 纠错等级，GF(256) 对数/指数表 Reed-Solomon 编码，Numeric/Alphanumeric/UTF-8 Byte 最优动态规划分段，自动提升纠错等级，8 种掩模惩罚评分）、不可变 `QrMatrix`、`QrEncodeOptions`、`QrEncodeResult`、结构化 `QrPayload` 构造器（`WiFi`、`Totp`、`MailTo`、`Phone`、`Sms`、`Geo`、`VCard`）以及流式 `QrSvgExporter`。
  - `QrCode` 控件与 `QrCodeToken`（`TKCode.Arc`）：支持 `Small` / `Medium` / `Large` 尺寸（兼容 `Compact` 密度）、`Bordered` / `Borderless` 变体、按设备像素对齐并缓存的 `StreamGeometry` 渲染（支持 `Square` / `Rounded` / `Dots` 模块形状及独立的 `FinderShape` / `FinderBrush`）、`Scannable`（跨主题默认深色模块配浅色静区）与 `Adaptive` 配色方案、中心图标安全挖空模块（`IconSource` / `CenterContent`，自动提升至 `High` 纠错下限）、按需加载的本地化 `Status` 遮罩（`Active`、`Loading`、`Expired`、`Scanned`、`Error`）及键盘可访问的刷新操作（`Refreshed`、`RefreshCommand`）、保护隐私的 `AccessibleLabel`（绝不直接播报 `Value` 原文）、`QrCodeLangResourceKind`（`en-US`、`zh-CN`、`zh-TW`），以及 `ToSvg()` / `RenderToBitmap()` / `CopyValueAsync()` 导出辅助方法。

## 1.3.2-preview.7（2026-11-29）

针对 [#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)、[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214) 和 [#218](https://github.com/AIDotNet/TKCode.Arc/issues/218) 的补丁预览版：在 `Select`、`Combobox`、`MultiSelect`、`Cascader` 和 `TreeSelect` 中将 `FontWeight` 传递到下拉菜单选项及菜单宽度测量，为 `SelectableTextBlock` 添加本地化的默认“复制 / 全选”右键菜单，并按 `ArcViewport` 限制选择菜单宽度上限。现有公开 API 无破坏性变更。安装时使用 `--version 1.3.2-preview.7`（或 `--prerelease`）。

### 新增

- `SelectableTextBlock`（`TKCode.Arc`，含 `DecoratedTextBlock` 与 `CodeBlock`）：显示本地化的 Arc 默认右键 / 上下文菜单键菜单（`TextContextMenu`），提供“复制”与“全选”，并在菜单打开时保留选中内容。应用设置的 `ContextMenu`、`ContextFlyout` 或 `arc:ContextMenu.Menu` 会替换它，继承属性 `TextContextMenu.IsEnabled` 可关闭它（[#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)）。

### 修复

- `Select`、`Combobox`、`MultiSelect`、`Cascader` 与 `TreeSelect`（`TKCode.Arc`）：在控件上设置或从祖先元素继承的 `FontWeight` 现在会应用到下拉菜单选项（且在运行时动态更新），并在测量菜单与列宽时计入；`MorphSelect` 保持默认的 `Medium` 选项字重（[#218](https://github.com/AIDotNet/TKCode.Arc/issues/218)）。
- `Select`、`Combobox`、`MultiSelect` 与 `TreeSelect`（`TKCode.Arc`）：菜单宽度上限现在取自视口（`ArcViewport`：如手机预览等 `ArcViewportHost`，否则为窗口）减去两侧各 16 px，而非始终取窗口宽度，因此窄宿主内的菜单不会再超出边界。新增的菜单宽度属性在 API 文档中也已显示真实说明（[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)）。

## 1.3.2-preview.6（2026-11-27）

针对 [#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)、[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#213](https://github.com/AIDotNet/TKCode.Arc/issues/213)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214) 和 [#215](https://github.com/AIDotNet/TKCode.Arc/issues/215) 的补丁预览版，同时带来移动端、本地化与渲染更新：为 `TKCode.Arc.Mobile` 新增 12 个触控控件、`TabbarItem` 徽标、Android 返回键协调、软键盘避让与跨平台 `Haptics`；为 `TKCode.Arc.Foundation` 本地化增加 JSON 语言文件支持；为文本输入控件增加默认右键菜单、为选择控件增加自适应宽度的菜单与截断选项提示、实现 `RichTextEditor` 界面本地化以及按节点配置的 `WorkflowNode.PortLayout`；并大幅降低 `TKCode.Arc.Special` 中 AI 吉祥物的每帧工作量与内存占用。现有公开 API 无破坏性变更。安装时使用 `--version 1.3.2-preview.6`（或 `--prerelease`）。

### 新增

- 移动端组件库扩展与平台兼容性（`TKCode.Arc.Mobile`、`TKCode.Arc.Mobile.iOS`）：
  - 平台兼容性：内置 Android 系统返回键协调（`TopLevel.BackRequested`，模态覆盖层按后进先出优先于 `NavigationStack`，不可关闭的模态吸收返回事件）、`Sheet`/`ActionSheet`/`ModalPage`/`Toast` 的软键盘避让，以及跨平台 `Haptics` / `IHapticsPlatform` / `HapticKind` 抽象（`ArcAppDelegate<TApp>` 自动接入 `IosHapticsPlatform`）。
  - 新增移动端控件：`SwipeableRow`（及 `SwipeRowAction`）、`ModalPage`（`Sheet` / `FullScreen`）、`TextArea`、`NumberStepper`、`WheelPicker`、`DateWheelPicker`（`Date` / `Time` / `DateTime`）、`TouchSlider`、`PinInput`、`InfiniteScroll`、`SideDrawer`（`Left` / `Right`）、`BannerNotification`（`Neutral` / `Info` / `Success` / `Warning` / `Danger`）与 `CarouselPager`。
  - `TabbarItem.Badge` 与 `TabbarItem.ShowBadgeDot`：为底部标签提供数字徽标与未读圆点。
- JSON 本地化文件（`TKCode.Arc.Foundation`、`TKCode.Arc.Foundation.Generators`）：`[LanguageCatalog]` 枚举现在支持在 `Localization/<language>.xlf` 旁使用 `Localization/<language>.json`，支持单目录扁平映射（按目录自动解析或通过 `"$catalog"` 指定）与按枚举全名键入的多目录映射，可选 `"$schema"` / `"$language"` / `"$sourceLanguage"` 元数据，以及 `[LanguageCatalog(SourceLanguage = "...")]`（默认 `en-US`），具备完整的 `ARCF020`–`ARCF027` 构建期校验并生成完全相同的 AOT 安全代码。
- `Select`、`Combobox`、`MultiSelect` 与 `TreeSelect`（`TKCode.Arc`）：新增 `MenuMinWidth`（`Select` 上原为内部属性，现已公开）、`MenuMaxWidth` 和 `ShowTrimmedOptionToolTip`（默认 true；选项文字仍被截断时悬停在工具提示中显示完整文本）（[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)）。
- 文本输入控件（`TKCode.Arc`：`Input`、`Textarea`、`PasswordField`、`SearchField`、`NumberField`、`MoneyInput`、`PhoneInput`、`DatePicker`）显示包含“撤销、重做、剪切、复制、粘贴、全选”的默认右键 / 上下文菜单键菜单，内置 en-US、zh-CN 和 zh-TW 本地化；不适用的菜单项自动禁用，`PasswordField` 永不复制。应用设置的 `ContextMenu`、`ContextFlyout` 或 `arc:ContextMenu.Menu` 会替换它；可通过 `IsDefaultContextMenuEnabled` 或窗口/表单上的可继承属性 `TextContextMenu.IsEnabled` 关闭（[#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)）。
- `WorkflowNode.PortLayout`（`TKCode.Arc.Workflow`；`WorkflowLayoutDirection?`，默认 null 即跟随画布的 `LayoutDirection`）：将节点的端口放在上下两侧或左右两侧；连线（混合贝塞尔曲线按两端各自方向取控制柄，混合折线采用单段圆角弯折）、连线预览、端口命中测试与剪贴板 JSON 均按节点各自遵循。自动布局仍遵循画布方向（[#213](https://github.com/AIDotNet/TKCode.Arc/issues/213)）。

### 变更

- `Select`、`Combobox`、`MultiSelect` 与 `TreeSelect` 的菜单不再严格等于字段宽度：会加宽以容纳最宽的选项（测量前 200 项，包含行内边距、图标与勾选占位），至少与字段和 `MenuMinWidth` 一样宽，至多不超过 `MenuMaxWidth` 与窗口宽度减去两侧各 16 px。字段本身尺寸不变（[#212](https://github.com/AIDotNet/TKCode.Arc/issues/212)、[#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)）。
- `RichTextEditor`（`TKCode.Arc`）：菜单（斜杠命令、转换为、表格、代码语言）、工具栏与查找栏文案、默认占位符与块提示、无障碍名称和屏幕阅读器播报全部转为跟随 `ArcLanguage`（en-US、zh-CN、zh-TW）的本地化资源；斜杠搜索同时匹配本地化标签、关键词与英文原词。应用显式设置的 `Placeholder` 或 `BlockHint` 保持原样显示。新增生成目录 `RichTextEditorLangResourceKind`（[#215](https://github.com/AIDotNet/TKCode.Arc/issues/215)）。
- AI 吉祥物（`TKCode.Arc.Special`）大幅降低每帧绘制开销与内存占用；除边缘抗锯齿像素外外观保持不变。`AiMascot` 将形体阴影改为固定月牙路径而非每帧裁剪椭圆（各状态下 2x CPU 光栅化每帧耗时下降 24–40%，100 个动画吉祥物由 5.4 ms 降至 3.5 ms/帧）。`PixelMascot` 将 24 × 24 精灵改用最近邻缩放的单张位图绘制而非约百个矩形（每个吉祥物托管内存由 43 KB 降至 13 KB，1x 窗口每帧更轻量；精灵切换在 2x CPU 路径多花约 10–15 μs 光栅化）。`CubeMascot` 用变换后的单位正方形绘制各面而非每帧重建路径（每帧减少约 2 KB 分配，每个吉祥物 21 KB 降至 16 KB）。`GhostMascot` 将思考漩涡改为单条路径描边而非二十段线段。`AiSpark` 的 Mark 与 Avatar 变体不再构建 Pill 的标签部件（每个 spark 由 47 KB 降至 32 KB）；运行时在 Pill 与其他变体间切换 `Variant` 会应用 Pill 自身模板，标记动效从当前状态重新开始。无公开 API 变更。

## 1.3.2-preview.5（2026-11-26）

降低内存占用的补丁预览版：`TKCode.Arc.Core` 中的模态背景模糊改为一次性模糊快照，不再每帧对整个窗口执行模糊 `Effect`（在 Retina Metal 窗口的长时间会话中减少约 100 MB GPU 显存占用，带模糊的模态打开期间仅约 1.5 MB）；`TKCode.Arc.StreamMark.TextMate` 不再向嵌入 Markdown 的其他语言语法中编译 Markdown 及其约 48 种围栏代码语言（Shell 代码片段的托管内存从约 66 MB 降至 14 MB）。无公开 API 变更。安装时使用 `--version 1.3.2-preview.5`（或 `--prerelease`）。

### 变更

- 模态背景模糊（`TKCode.Arc.Core`；`Dialog`、`Drawer`、`Card`、`CommandPaletteDialog` 以及所有带 `BackdropBlur` 的 `ModalPresence`）：不再在窗口内容上设置每帧重绘整个窗口的模糊 `Effect`，而是在第一个带模糊的模态打开时对内容截取一次半尺寸快照、模糊一次（并扩展边缘以覆盖窗口边缘），随后在覆盖层底部放大显示并随遮罩淡入淡出。在 Retina Metal 窗口上，旧方案每帧会申请多张窗口尺寸的临时纹理（3072×2048，每张约 24 MB）且在模态关闭后仍被 Metal 驱动保留，长时间会话约占 100 MB GPU 显存；快照方案仅占约 1.5 MB，并在最后一个带模糊的模态关闭时释放。堆叠模态共享同一份快照（按最大半径模糊）；内容尺寸变化时会重新截取。模糊背景后面的内容在模态打开期间不再刷新。无公开 API 变更。

### 修复

- `TKCode.Arc.StreamMark.TextMate`：除 Markdown 外的其他语法不再嵌入 `text.html.markdown`。TextMate 会编译语法可达的所有子语法，而 Markdown 嵌入了约 48 种围栏代码语言，导致高亮一段 Shell 代码（其 heredoc 嵌入了 Markdown、Ruby、Python 和 HTML）时要编译 49 套语法和约 20,600 条规则、占用约 66 MB 托管内存；现在仅编译约 4,800 条规则、占用约 14 MB（F# 从 20,700 条规则降至 335 条）。仅不再着色嵌入在其他语言中的 Markdown（如 Shell heredoc、F# 文档注释），Markdown 本身的围栏代码高亮不受影响。

## 1.3.2-preview.4（2026-11-26）

针对 [#202](https://github.com/AIDotNet/TKCode.Arc/issues/202)、[#204](https://github.com/AIDotNet/TKCode.Arc/issues/204)、[#205](https://github.com/AIDotNet/TKCode.Arc/issues/205)、[#207](https://github.com/AIDotNet/TKCode.Arc/issues/207)、[#208](https://github.com/AIDotNet/TKCode.Arc/issues/208)、[#209](https://github.com/AIDotNet/TKCode.Arc/issues/209) 和 [#210](https://github.com/AIDotNet/TKCode.Arc/issues/210) 的补丁预览版：修复 `TKCode.Arc.Dock`、`MenuSurface`、`TKCode.Arc.StreamMark` 与 `TKCode.Arc.StreamMark.TextMate` 的内存和释放驻留问题，在 `TKCode.Arc.Highlighting` 中公开共享 TextMate 高亮器，为 `TKCode.Arc.Blocks` 和 `TKCode.Arc.Special` 增加支持 NativeAOT 与裁剪的按需选择性注册，并发布紧凑密度（`ArcDensity`）、`ProgressRing` 以及横向/无边框 `RadioGroup` 模式。现有公开 API 无破坏性变更。安装时使用 `--version 1.3.2-preview.4`（或 `--prerelease`）。

### 新增

- 支持裁剪与 NativeAOT 的按需选择性注册（`TKCode.Arc.Foundation.Generators`、`TKCode.Arc.Blocks`、`TKCode.Arc.Special`）：基础生成器现在会生成无 `.cctor` 的 `ArcGeneratedThemeAssets` 类及按主题拆分的工厂方法，`UseArcBlocks(Action<ArcBlocksBuilder>)` / `UseArcSpecial(Action<ArcSpecialBuilder>)` 只注册选中的控件、令牌与已编译 XAML 主题，不再保留整个程序集的资源表引用（[#210](https://github.com/AIDotNet/TKCode.Arc/issues/210)）。
- `ArcHighlighting.SharedHighlighter`（`TKCode.Arc.Highlighting`）：公开 `UseArcHighlighting()` 使用的共享 `TextMateSyntaxHighlighter` 实例，宿主应用可复用同一套 Light+ 语法注册表与 Oniguruma 原生堆，无需再实例化第二个高亮器（[#209](https://github.com/AIDotNet/TKCode.Arc/issues/209)）。
- 紧凑密度主题轴（`ArcDensity`、`ArcThemeBuilder.Compact()`、`ArcThemeScope.Density`）（[#205](https://github.com/AIDotNet/TKCode.Arc/issues/205)）。
- `ProgressRing` 控件与横向 / 无边框 `RadioGroup` 模式（[#202](https://github.com/AIDotNet/TKCode.Arc/issues/202)、[#204](https://github.com/AIDotNet/TKCode.Arc/issues/204)）。

### 修复

- `TKCode.Arc.Dock` 与 `MenuSurface`（`TKCode.Arc`）：`DockWorkspace._known` 改用 `WeakReference<DockPane>` 搭配记录已关闭面板 ID 的 `HashSet<string>` 来跟踪关闭后的面板，使已关闭的动态面板及其 `Content` 可视化树能被 GC 回收，同时 `SaveLayout()` 仍保留已关闭 ID 且存活的强引用面板仍可恢复；`DockWorkspace.Flush()`、`DockLayout.FinishClose()` 与 `MenuSurface.OnPopupClosed()` 也会清理残留的 `_recentDocumentGroup`、`_paneBeforeFlyout`、`PlacementTarget` 与 `OverlayInputPassThroughElement` 引用（[#207](https://github.com/AIDotNet/TKCode.Arc/issues/207)）。
- `TKCode.Arc.StreamMark`：`TextSegmentView`、`CodeBlockView`/`CodeTextView`、`DiffBlockView`/`DiffBodyView`、`DiagramBlockView` 和 `MathBlockView` 在脱离可视化树时会释放缓存的 `TextLayout` / `SegmentLayout` 原生资源、定时器与 `CancellationTokenSource`，重新挂载时再按需懒重建；`TranscriptPanel` 在脱离时取消订阅集合与文档的 `SnapshotReady` 事件（[#208](https://github.com/AIDotNet/TKCode.Arc/issues/208)）。
- `TKCode.Arc.StreamMark.TextMate`：`TextMateHighlightSession.TokenizeLine` 现在向 `OnigRegExp` 传入单行子串切片，而非整篇多行文档字符串的切片，防止 `OnigRegExp._lastSearchString` 长期钉住大型多行代码缓冲区，同时保持行内正则缓存生效（[#209](https://github.com/AIDotNet/TKCode.Arc/issues/209)）。

## 1.3.2-preview.3（2026-11-25）

聚焦性能、内存与程序集体积的补丁预览版，在全库范围内采用 C# 13、14 与 15 特性，无公开 API 变更：`TKCode.Arc.Editor.Lsp` 将 16 个无标签 LSP 3.17 联合类型从 `JsonElement` 迁移为 C# 15 `union` 类型并配合统一的零分配 `System.Text.Json` 11 分类器，DLL 体积减少约 106 KB，批量解码提速最高达 2.89 倍（`Completion`、`DocumentSymbols`、`Diagnostics`、`InlayHints`）；`TKCode.Arc.Editor`、`TKCode.Arc`、`TKCode.Arc.StreamMark`、`TKCode.Arc.StreamMark.RaTeX`、`TKCode.Arc.Graphics3D`、`TKCode.Arc.Workflow`、`TKCode.Arc.AdvancedCharts`、`TKCode.Arc.Blocks` 与 `TKCode.Arc.Special` 采用内部 C# 15 `union` 类型、`System.Threading.Lock`、`params ReadOnlySpan<T>`、`JsonSourceGenerationMode.Metadata`、显式状态枚举、`field` 与空条件赋值（`net11.0` Release 合并 DLL 减少 `181.5 KB`，生成的 `.g.cs` 减少 `160.3 KB`，代码减少 `12,441` 行）。安装时使用 `--version 1.3.2-preview.3`（或 `--prerelease`）。

### 变更

- `TKCode.Arc.Editor.Lsp`：将 16 个无标签 `JsonElement` LSP 3.17 联合属性替换为 C# 15 `union` 类型，在 `net11.0` 上由零分配的 `JsonTypeClassifierFactory` 驱动（`net8.0` 和 `net10.0` 上使用 AOT 安全的回退转换器）；为 `LspJsonContext` 启用 `JsonSourceGenerationMode.Metadata`；将 86 个协议 DTO 从 `record` 改为 `sealed class` 并移除未使用的协议类型（`net11.0` DLL 缩小 `16.7%`，批量解码最高提速 `2.89×`，`Completion` GC 分配减少 `51.6%`）。
- `TKCode.Arc.Editor`、`TKCode.Arc` 与 `TKCode.Arc.StreamMark.RaTeX`：将内部判别联合（`StringOrMarkdown`、`SemanticTokensOrEdits`、`SemanticTokensDto`、`PendingChange`、`MentionInputSuggestion`、`DrawOp`）转换为 C# 15 `union` 类型（`SemanticTokensOrEdits` 包装堆分配减少 `100%`，`MentionInput` 建议分配减少 `64.8%`），并将约 44 个 `TKCode.Arc.Editor` 内部 `record` 精简为 `sealed class`（DLL 减少 `61 KB`）。
- 并发、热路径与状态机：在 `net10.0+` 上跨 `TKCode.Arc.Editor`、`TKCode.Arc.StreamMark` 和 `TKCode.Arc.StreamMark.RaTeX` 采用 C# 13 `System.Threading.Lock`（共 19 处锁）；将 `ContextKeyExpr.And`/`Or`、`HierarchicalKind.Append`、`LspCapabilities` 和 `TKCode.Arc.Graphics3D` 材质辅助方法切换为 `params ReadOnlySpan<T>`（`HierarchicalKind.Append` 分配减少 `47.8%`）；为 `RaTeX`、`WorkflowClipboard` 和 `DataGridLayoutState` JSON 上下文启用 `JsonSourceGenerationMode.Metadata`；在 `Jpeg`（`AcRefineState`）和 `StreamingDocument`（`WorkerState`）中以显式 `byte` 枚举替代原始整型/布尔状态字段；并在 14 个包中使用 C# 14 `?.=` / `field` / `extension(...)` 精简样板代码。

## 1.3.2-preview.2（2026-11-25）

针对 [#197](https://github.com/AIDotNet/TKCode.Arc/issues/197)、[#198](https://github.com/AIDotNet/TKCode.Arc/issues/198)、[#199](https://github.com/AIDotNet/TKCode.Arc/issues/199) 和 [#201](https://github.com/AIDotNet/TKCode.Arc/issues/201) 的补丁预览版：`ArcWindow` 在应用内模态打开时保持标题栏可交互并移除 Linux X11 下重复的系统标题栏，`SettingsPage` / `SettingsSection` 支持视口高度拉伸与垂直居中，`UsageMeter` 新增 `ArcLanguage` 本地化及 `UsageMeterLabels` 覆盖。现有公开 API 无破坏性变更。安装时使用 `--version 1.3.2-preview.2`（或 `--prerelease`）。

### 新增

- `ArcWindow.OverlayCoversTitleBar`（`TKCode.Arc`，默认 `false`）：`ArcWindow` 模板现在将内容包裹在 `ArcOverlayHost`（`PART_ContentOverlayHost`）中，应用内模态覆盖层（`Dialog`、`Drawer`、`BottomSheet`）默认仅覆盖内容区域——保留内容背景模糊的同时让 `TitleBar` 保持清晰、可拖动，最小化/最大化/关闭按钮也可点击（包括锚定到窗口或标题栏的模态）。设为 `OverlayCoversTitleBar="True"` 可改为覆盖整个窗口；`TitleBar` 的工具提示、菜单和吐司继续共享窗口覆盖层（[#197](https://github.com/AIDotNet/TKCode.Arc/issues/197)）。
- `UsageMeter` 本地化（`TKCode.Arc`）：新增 `UsageMeterLangResourceKind`（`ArcLanguage` 内置 `en-US`、`zh-CN` 和 `zh-TW` 资源，支持运行时切换语言自动刷新）及 `UsageMeter.Labels`（`UsageMeterLabels`），用于自定义汇总标题、状态徽标、默认图例标签与无障碍文本。原有的英文默认值和显式 `FreeLabel` / `OverLabel` 保持向后兼容（[#199](https://github.com/AIDotNet/TKCode.Arc/issues/199)）。

### 修复

- Linux X11 上的 `ArcWindow`（`TKCode.Arc`）：当 `ExtendClientAreaToDecorationsHint` 为 `true` 时，主题在 Linux 上自动以主题优先级设置 `WindowDecorations="BorderOnly"`（显式本地值依然优先，关闭扩展客户区时恢复为 `Full`），并添加 `:frame-edge`（`ArcWindow.FrameEdgePseudoClass`）在普通状态下绘制 1 px 边框，消除 `ukwm` 等 X11 窗口管理器上重复的服务端标题栏，同时保留 Avalonia 边缘调整大小手柄（[#201](https://github.com/AIDotNet/TKCode.Arc/issues/201)）。
- `SettingsPage` 与 `SettingsSection`（`TKCode.Arc.Blocks`）：将 `SettingsPageTheme.axaml` 中嵌套的纵向 `StackPanel` 容器（`PART_ContentStack` 和 `SettingsSection` 模板）替换为 `Grid` 布局，并将 `SettingsSection` 的 `PART_ContentPresenter` 绑定到 `VerticalContentAlignment`（默认 `Stretch`），使短于视口高度的区块内容可以垂直居中、拉伸或用 `*` 行固定页脚，同时超出视口的内容仍可正常滚动并在有未保存更改时保留 `PART_SaveBarRoom` 间距（[#198](https://github.com/AIDotNet/TKCode.Arc/issues/198)）。

## 1.3.2-preview.1（2026-11-24）

全新代码编辑器预览版，带来三个新包：`TKCode.Arc.Editor`（移植自 Visual Studio Code 所用 Monaco 编辑器的 .NET 引擎）、`TKCode.Arc.Editor.Controls`（`CodeEditor` 和 `DiffEditor`，通过 `UseArcCodeEditor()` 启用）以及 `TKCode.Arc.Editor.Lsp`（Language Server Protocol 客户端）。`CodeEditor` 支持 Monaco 编辑器的 89 种语言高亮及查找替换、代码折叠、多光标、代码片段、小地图、粘性滚动等编辑功能，接入语言服务器后还可提供补全、悬停提示、诊断、跳转导航、重命名和代码操作；`DiffEditor` 支持并排或内联对比两段文本。本预览版同时包含 [#186](https://github.com/AIDotNet/TKCode.Arc/issues/186) 至 [#195](https://github.com/AIDotNet/TKCode.Arc/issues/195) 的新增功能与修复（`Tabs` 卡片样式与可关闭标签、`TimePicker` 秒级精度、选择器前缀图标、`Sidebar` 分组标题尾部内容、原生毛玻璃背景及多项修复）。现有公开 API 无破坏性变更。安装时使用 `--version 1.3.2-preview.1`。

### 新增

- `TKCode.Arc.Editor`（新包）：移植自 Monaco 编辑器（vscode commit b57d5c9e，MIT）的无 UI 依赖 .NET 代码编辑器引擎及单元测试，包含支持撤销/查找/装饰的 Piece Tree 文本模型、光标与视图模型（自动换行、隐藏区域、注入文本）、支持 monaco-editor 内置 89 种语言与主题的 Monarch 分词器、括号配对、缩进参考线、语言特性提供者、诊断标记以及差异比对算法。类型在形态稳定前保持内部可见，`TKCode.Arc.Editor.Controls` 作为公开入口。
- `TKCode.Arc.Editor.Controls`（新包）：封装编辑器引擎的 Avalonia 控件 `CodeEditor`，通过 `UseArcCodeEditor()` 启用。提供 `Text`（双向）、`LanguageId`、`IsReadOnly`、`TabSize`、`InsertSpaces`、`WordWrap`、`ShowLineNumbers`、`ShowIndentGuides`、`SmoothScrolling` 和 `TextChanged`；Monaco 快捷键、自动闭合括号与自动缩进；列选择、鼠标选择、输入法行内组合、分层绘制、Arc 风格覆盖滚动条、89 种 Monaco 语言的增量 Monarch 高亮、括号配对着色、缩进参考线以及 `CodeEditorToken`。
- `CodeEditor` 编辑特性（与 Monaco 一致，macOS 上 Ctrl 对应 Cmd）：
  - 查找与替换（Ctrl+F / Ctrl+H，区分大小写、全词匹配、正则表达式、选区内查找、保留大小写、全部替换）。
  - 基于缩进、`#region` 标记和折叠范围提供者的代码折叠（`Folding`，默认开启）。
  - 行操作、行注释与块注释切换（Ctrl+/、Shift+Alt+A）、括号跳转、缩进命令、扩大/缩小选区、光标撤销（Ctrl+U）。
  - 多光标编辑、相同词与符号高亮、文本拖放、可点击链接（`LinkOpening`）以及不可见字符或形近字符框选提示。
  - VS Code 语法代码片段（`InsertSnippet(string)`）、右侧小地图（`ShowMinimap`，默认开启）与概览标尺、粘性滚动（`StickyScroll`、`StickyScrollMaxLineCount`）、CSS 颜色色块与取色器（`ColorDecorators`）、文档/选区格式化（`FormatOnType`、`FormatOnPaste`）及 HTML 标签联动编辑（`LinkedEditing`）。
  - 来自提供者的语言特性（补全、悬停提示、F8 / Shift+F8 诊断跳转、参数提示、代码操作、重命名、转到定义/引用/实现及 Peek 视图、Code Lens、内联提示、幽灵文本内联补全、语义着色），屏幕阅读器无障碍支持、`TabFocusMode`（Ctrl+M）以及触屏选词和惯性滚动。
- `DiffEditor`（新增，`TKCode.Arc.Editor.Controls`）：仿 Monaco 差异编辑器展示两段文本的差异，支持行对齐的并排视图或内联视图（`RenderSideBySide`），高亮变更行与字符、移动块、变更概览标尺、还原箭头、F7 / Shift+F7 跳转以及折叠长段未变更区域（`HideUnchangedRegions`）。提供 `OriginalText`、`ModifiedText`（双向）、`LanguageId`、`IgnoreTrimWhitespace`、`IsReadOnly`、`DiffComputed` 和 `DiffEditorToken`。
- `TKCode.Arc.Editor.Lsp`（新包）：代码编辑器的 Language Server Protocol 客户端。`LanguageClient` 通过一对流与任意语言服务器通信（JSON-RPC 2.0、源生成序列化、支持 AOT 与裁剪）；`CodeEditor.AttachLanguageClient(client, documentUri)` 负责文档增量同步，并接入诊断、补全、悬停、签名帮助、导航、高亮、重命名、代码操作、Code Lens、格式化、符号、折叠、选区范围、语义令牌、内联提示、颜色和联动编辑。
- `Sidebar.SectionHeaderTrailingTemplate` 与 `Sidebar.TrailingPlacement`（配 `SidebarTrailingPlacement` 枚举，`TKCode.Arc.Blocks`）：支持在分组标题右侧放置自定义操作内容，以及通过 `TrailingPlacement="End"` 将行的尾部图标/模板对齐至行末（[#186](https://github.com/AIDotNet/TKCode.Arc/issues/186)）。
- `TimePicker` 秒级精度与分列下拉布局：新增 `Precision`（`Minute` / `Second`）、`SecondStep` 与 `DropDownLayout`（`Auto` / `List` / `Columns`），并支持跨列键盘导航（[#194](https://github.com/AIDotNet/TKCode.Arc/issues/194)）。
- `DatePicker` 与 `TimePicker` 前缀图标：`TimePicker.Prefix`（新增）和 `DatePicker.Prefix` 现在承载日历/时钟图标，可替换为其他内容或通过 `Prefix="{x:Null}"` 隐藏（[#195](https://github.com/AIDotNet/TKCode.Arc/issues/195)）。
- `GlassBackdrop.Mode`（`Brush` 或 `Native`）与 `GlassBackdrop.Cache`（`TKCode.Arc.Special`）：`Native` 模式使用 Avalonia 12.2 的 `Visual.BackdropEffect` 为 `GlassCard`、`GlassMenu`、`GlassSegmented` 和 `GlassTabBar` 模糊背后内容，无需再设置 `GlassBackdrop.Source`（[#188](https://github.com/AIDotNet/TKCode.Arc/issues/188)）。
- `Tabs` 浏览器风格标签页（`TKCode.Arc`）：新增 `Tabs.Variant`（`Pill` 或 `Card`）、可关闭标签（`TabItem.IsClosable`、`Tabs.AreTabsClosable`、`TabCloseRequested`、`CloseTabCommand`）以及新建标签按钮（`Tabs.IsAddButtonVisible`、`TabAddRequested`、`AddTabCommand`）（[#187](https://github.com/AIDotNet/TKCode.Arc/issues/187)）。

### 修复

- `Tooltip`（`TKCode.Arc`）：作为 `arc:Tooltip.Tip` 传入的控件现在会继承触发元素的 `DataContext`（`ArcContentSwap` 仅对非控件数据应用 `ContentTemplate`），且提示文本在宿主自定义 `TextBlock` 样式下也能保持气泡前景色（[#190](https://github.com/AIDotNet/TKCode.Arc/issues/190)）。
- `WindowCaptionButtons`：在 Windows 上悬停最小化、最大化/还原或关闭按钮时，不再同时显示系统提示与 Arc 提示（[#191](https://github.com/AIDotNet/TKCode.Arc/issues/191)）。
- `ArcGlyph`（及 `LucideIcon`）：未显式设置或继承 `Foreground` 的图标现在按主题 `Foreground` 令牌绘制，不再不可见或固定为黑色（[#192](https://github.com/AIDotNet/TKCode.Arc/issues/192)）。
- 限高 `ScrollViewer` 中的 `ReorderableList`：拖动时抬起的行及其阴影改在覆盖层中绘制，不再被滚动视口裁切（[#193](https://github.com/AIDotNet/TKCode.Arc/issues/193)）。
- `ShareSheet`：弹开与收起动画期间按钮与面板内容不再出现 1 像素抖动（[#189](https://github.com/AIDotNet/TKCode.Arc/issues/189)）。

## 1.3.1（2026-11-23）

整合 `1.3.1-preview.1`（`Card` 悬停修复 [#174](https://github.com/AIDotNet/TKCode.Arc/issues/174)、`ArcThemeBuilder` `FontFamily` 重载 [#173](https://github.com/AIDotNet/TKCode.Arc/issues/173)）与 `1.3.1-preview.2`（`PdfViewer.Source` 绑定转换 [#175](https://github.com/AIDotNet/TKCode.Arc/issues/175)）的稳定补丁版，并首次发布以下更新：`Slider` / `ElasticSlider` 气泡显隐控制（[#176](https://github.com/AIDotNet/TKCode.Arc/issues/176)）、`Sidebar` 分组与展开状态数据绑定（[#177](https://github.com/AIDotNet/TKCode.Arc/issues/177)）、StreamMark 代码块排版资源（[#178](https://github.com/AIDotNet/TKCode.Arc/issues/178)）、嵌套区块状态隔离（[#179](https://github.com/AIDotNet/TKCode.Arc/issues/179)）、`MarkdownStream.ShowCaret`（[#180](https://github.com/AIDotNet/TKCode.Arc/issues/180)），以及以 Avalonia `12.2.0` 为首的依赖和原生资源升级。没有删除或重命名任何公开 API。安装时无需 `--prerelease`。各预览版说明见下方。

### 从 1.3.0 升级

- 把所有 `TKCode.Arc*` 包设为 `1.3.1`。
- Avalonia 从 `12.1.6` 升级至 `12.2.0`（包版本范围 `[12.2.0, 13.0.0)`）。请将应用中的 Avalonia 包同步升级到 `12.2.0` 或更高的 12.x 版本。
- 现有公开 API 无变化，无需修改业务代码。

### 新增

- `Slider.IsBubbleVisible` 与 `ElasticSlider.IsBubbleVisible`（`TKCode.Arc`，默认 `true`）：设为 `false` 可在指针交互和拖动时隐藏浮动数值气泡 / 拖动标签（[#176](https://github.com/AIDotNet/TKCode.Arc/issues/176)）。
- `Sidebar.SectionsSource`、`SectionHeaderMember` / `SectionHeaderMemberBinding`、`SectionItemsMember` / `SectionItemsMemberBinding`、`SectionIsCollapsibleMember` / `SectionIsCollapsibleMemberBinding`、`SectionIsExpandedMember` / `SectionIsExpandedMemberBinding`、`SectionIsVisibleMember` / `SectionIsVisibleMemberBinding` 以及 `IsExpandedMember` / `IsExpandedMemberBinding`（`TKCode.Arc.Blocks`）：支持直接从视图模型集合绑定分组导航及分组/子项的展开状态，支持透传 `SidebarSection`、集合更新时保持实例，并与 `ItemsSource` 及显式 `Sections` 共存（[#177](https://github.com/AIDotNet/TKCode.Arc/issues/177)）。
- `MarkdownResourceKeys.CodeFontSize`（`"Md.CodeFontSize"`）与 `MarkdownResourceKeys.CodeLineHeight`（`"Md.CodeLineHeight"`），以及 `MarkdownStyle.CodeFontSize` 与 `MarkdownStyle.CodeLineHeight` 的 `init` 设置器（`TKCode.Arc.StreamMark`）：可通过 Avalonia 资源或 `MarkdownResourceAlias` 独立于正文排版覆盖围栏代码块的字号和行高（[#178](https://github.com/AIDotNet/TKCode.Arc/issues/178)）。
- `MarkdownStream.ShowCaret`（`TKCode.Arc.StreamMark`，默认 `true`）：支持在构造时或流式输出中途从任意线程隐藏或切换流式光标，并在变更时立即重绘（[#180](https://github.com/AIDotNet/TKCode.Arc/issues/180)）。

### 变更

- 依赖与资源升级：
  - Avalonia `12.1.6` → `12.2.0`（包版本范围 `[12.2.0, 13.0.0)`）。
  - Mermaider `0.17.0` → `0.18.0`（`TKCode.Arc.StreamMark.Mermaid`）。
  - 模板包引用（`TKCode.Arc.Templates`）：`Microsoft.Extensions.DependencyInjection` `10.0.14` → `10.0.15`，`Microsoft.NET.Test.Sdk` `18.11.0` → `18.12.0`。
  - .NET SDK 固定版本（`global.json`）：`11.0.100-rc.2.26504.105` → `11.0.100`（正式版）。
  - 原生与浏览器资源：PDFium `chromium/8111` → `chromium/8165`（`TKCode.Arc.Pdf.Native`）、pdf.js `6.4.299` → `6.5.438`（`TKCode.Arc.Pdf.Browser`）、miniaudio `0.11.25` → `0.11.26`（`TKCode.Arc.Audio.Native`），以及 RaTeX `ae391d72` → `d49c6fad`（`v0.1.16+`，`TKCode.Arc.StreamMark.RaTeX`）。

### 修复

- `TKCode.Arc.StreamMark`：容器（如引用块、提示框、列表与折叠区）内嵌套的代码块、图表块、差异块与折叠块现在按各自区块隔离 `BlockStateStore` 键，不再与外层片段索引冲突，避免同级嵌套区块共享高亮、折叠或图表渲染状态（[#179](https://github.com/AIDotNet/TKCode.Arc/issues/179)）。

## 1.3.1-preview.2（2026-11-23）

修复 [#175](https://github.com/AIDotNet/TKCode.Arc/issues/175) 的补丁预览版。`PdfViewer.Source`（以及 `Pdf.Source`）现在可以绑定路径或地址（`string`）、`Uri` 或文档的字节（`byte[]`），绑定到视图模型的查看器会打开文档，并随视图模型的变化切换；以前只有 `PdfSource` 能传给它，查看器会一直为空。转换由新增的 `PdfSourceConverter` 完成；你自己打开的 `PdfDocument` 仍然交给 `Document`。现有公开 API 没有变化。安装时使用 `--version 1.3.1-preview.2`。

## 1.3.1-preview.1（2026-11-21）

修复两个 issue 的补丁预览版。`Card` 内的输入框或下拉框获得指针时，卡片不再重播 hover 上浮动画（[#174](https://github.com/AIDotNet/TKCode.Arc/issues/174)）；`ArcThemeBuilder` 新增接受 `FontFamily` 的 `BodyFontFamily`、`DisplayFontFamily`、`MonoFontFamily` 和 `FontFamily` 方法，主题指南新增“字体”一节（[#173](https://github.com/AIDotNet/TKCode.Arc/issues/173)）。现有公开 API 没有变化。安装时使用 `--version 1.3.1-preview.1`。

## 1.3.0（2026-11-20）

`1.3.0-preview.3` 和 `1.3.0-preview.4` 所有内容的正式版，另加首次发布的变更：重做的 `ModelTraining` 讲解组件、新的 `ArmingSwitch`（Special › Loaders），以及内容可以填满面板的 `Drawer`（[#168](https://github.com/AIDotNet/TKCode.Arc/issues/168)）。各预览版把 `Markdown` 和 `ChatThread` 背后的流式 Markdown 引擎 StreamMark 移入 TKCode.Arc 仓库，作为四个包发布（`TKCode.Arc.StreamMark`、`.StreamMark.TextMate`、`.StreamMark.RaTeX`、`.StreamMark.Mermaid`），用 StreamMark 自己的增量解析器取代 Markdig，并全面提升流式输出性能。1.2.0 已发布的包没有删除或重命名任何公开 API。安装时无需 `--prerelease`。下面是各预览版的说明。

### 从 1.2.0 升级

- 把所有 `TKCode.Arc*` 包设为 `1.3.0`。Avalonia 仍为 12.1.6 或更高的 12.x 版本。
- 使用 `Markdown`、`ChatThread` 或 `TKCode.Arc.Highlighting` 的应用无需修改代码。请移除对 `TKCode.StreamMark.*` 的直接引用，或改为对应的 `TKCode.Arc.StreamMark*` 包（见下方 `1.3.0-preview.3`）；新旧包包含相同的类型，不能同时使用。
- Arc 不再引入 Markdig。自己使用 Markdig 的应用需要自行添加包引用；注册了 Markdig 扩展的 StreamMark 插件改用 `MarkdownProfileBuilder.AddBlockRule` / `AddInlineRule`。
- `ModelTraining` 的外观和运行方式已改变（见“变更”）。旧的标签文字和令牌种类仍能编译，但已标记为 `[Obsolete]`，不再显示。

### 新增

- `ArmingSwitch`（`TKCode.Arc.Special`，Special › Loaders）：为绝不能误触的操作准备的带保护盖开关。掀开半透明保护盖，把镀铬拨杆推到指示灯亮起，再按住指示灯 `HoldDuration` 时长即可运行 `ConfirmAction`。提供 `Status` 与 `StatusChanged`、`CoverOpenChanged`、`ArmedChanged` 和 `Confirmed`；`IsAutoSafeEnabled`、`IsLocked`、各状态的文字，以及 `OpenCover()`、`CloseCover()`、`Arm()` 和 `MakeSafe()`。关上保护盖或按 Escape 会回到安全状态；支持减少动态效果。
- `Drawer.IsScrollable`（默认 true）可关闭正文的内置滚动区，让带 `*` 行的 `Grid` 等内容获得抽屉剩余的高度；`Drawer.BodyPadding` 设置正文周围的间距（#168）。
- `ModelTraining`：用于类别、网络层、数据量、轮数、损失、准确率和目标的属性，`DefaultStep`、`CurrentStep` 和 `GoToStep(int)`，以及新布局的标签文字。

### 变更

- `ModelTraining` 已重做：训练数据和验证数据两叠卡片、一个画在分层底板上的 3-4-4-2 网络（有用的连接会逐渐加强）、类别概率、损失和轮数读数及损失曲线、验证评估，以及带说明文字的五步进度条（批次、前向传播、反向传播、轮次、评估）。运行无缝循环；点选某一步会跳到那一步；指针停在数据卡或网络层上会显示说明并放慢运行。减少动态效果时显示训练完成的状态。内置示例的损失现在从 0.69 降到 0.08。

### 弃用

- `ModelTrainingLabels.PhaseNames`（改用 `Steps`，它会转发过去），以及新 `ModelTraining` 布局不再显示的标签文字和令牌种类。

### 修复

- `Drawer` 的内容会拉伸到面板高度，带 `*` 行的 `Grid` 能填满抽屉，正文较短时操作按钮位于底部（#168）。
- `TKCode.Arc.StreamMark`：中英文混排的段落在流式输出时与输出完成后的断行位置一致，即使一种字体同时覆盖两种文字（例如没有中文字体的 Linux）。

## 1.3.0-preview.4（2026-11-20）

StreamMark 改用自己的增量 Markdown 解析器，移除了 Markdig 依赖。它逐行处理完整内容，复用已完成的区块、列表项和表格行，并能解析后续到达的链接与脚注定义，无需从头重读整条回复。`Markdown` 和 `ChatThread` 的流式 API 不变。此次更新还合并了界面刷新，减少高速流式输出时高亮、布局和气泡尺寸调整的开销。

如果插件在 `1.3.0-preview.3` 中使用了 Markdig 扩展接口，可以改用 `MarkdownProfileBuilder.AddBlockRule` 和 `AddInlineRule`，分别注册 `IBlockSyntaxRule` 和 `IInlineSyntaxRule`。一次性解析完整文档可用 `MarkdownParser.Parse`。

## 1.3.0-preview.3（2026-11-19）

StreamMark 并入 TKCode.Arc 仓库，四个包与 Arc 使用同一版本号。C# 命名空间仍为 `StreamMark.*`。TextMateSharp 及其语法包升级至 2.0.5，Mermaider 升级至 0.17.0。

### 迁移现有 StreamMark 引用

只使用 `TKCode.Arc.Markdown` 或 `TKCode.Arc.Highlighting` 的应用会在升级时自动获得新依赖。如果直接引用了旧包，请按下表替换。新旧包包含同名类型，加入新包前请先删除旧引用。

| 旧包 | 新包 |
|---|---|
| `TKCode.StreamMark.Core` 和 `TKCode.StreamMark.Avalonia` | `TKCode.Arc.StreamMark` |
| `TKCode.StreamMark.Highlighting.TextMate` | `TKCode.Arc.StreamMark.TextMate` |
| `TKCode.StreamMark.RaTeX` | `TKCode.Arc.StreamMark.RaTeX` |
| `TKCode.StreamMark.Mermaid` | `TKCode.Arc.StreamMark.Mermaid` |

如果 XAML 显式指定了程序集，请把 `assembly=StreamMark.Avalonia` 改为 `assembly=TKCode.Arc.StreamMark`。`TKCode.StreamMark.Theme.AtomUI` 没有替代包；可用 `MarkdownResourceAlias` 把 `Md.*` 资源映射到自己的主题。

## 1.2.0（2026-11-19）

`1.2.0-preview.1` 到 `1.2.0-preview.6` 所有内容的正式版，另加两项首次发布的变更：新包 `TKCode.Arc.Ribbon`，为命令众多的桌面应用提供 Office 风格的功能区（[#166](https://github.com/AIDotNet/TKCode.Arc/issues/166)），以及 Avalonia 12.1.6。各预览版带来了更完善的 `TerminalView` 和架构评审的修复（[#157](https://github.com/AIDotNet/TKCode.Arc/issues/157)）、所有包的公开 API 跟踪、字段标签自定义、`CodeMagicMove`、`CelebrateButton`、`FeedbackMorph` 和 `CodeReview` 区块，以及以预览包形式提供的 3D 引擎和 `Viewport3D`、`ModelViewer`（`TKCode.Arc.Graphics3D*`，其 API 仍为预览级别）。没有删除或重命名任何公开 API。安装时无需 `--prerelease`。下面是各预览版的说明，包含全部细节和 issue 链接。

### 从 1.1.1 升级

- 把所有 `TKCode.Arc*` 包设为 `1.2.0`。这些包需要 Avalonia 12.1.6 或更高的 12.x 版本。
- `TKCode.Arc.Special` 不再引入 StreamMark、Markdig 和 TextMate，`TKCode.Arc.Blocks` 不再引入 TextMate（自 `1.2.0-preview.1` 起）。在区块或特殊组件中显示彩色代码的应用需添加 `TKCode.Arc.Highlighting`，并在 `UseArc(...)` 中调用 `UseArcHighlighting()`。

### 变更

- Avalonia 12.1.6（原为 12.1.5）：仓库基于它构建和测试，各包要求 `[12.1.6, 13.0.0)`。它带来了浏览器剪贴板和安全区域的修复，以及原生资源泄漏的修复。

### 新增

- **Ribbon**（新包 `TKCode.Arc.Ribbon`，`UseArcRibbon()`；issue #166）：`Ribbon` 容纳 `RibbonTab`，每个标签页容纳 `RibbonGroup`，每个分组容纳命令。`RibbonButton` 以 `Large`（图标在文字上方，占满分组的整个高度）、`Medium`（图标在文字旁，每列三个）或 `Small`（仅图标）的方式排版图标和文字；`RibbonToggleButton` 保持开或关状态（`IsChecked`、`IsCheckedChanged`）；`RibbonDropDownButton` 打开由 Arc `MenuEntry` 行组成的菜单（可直接写在其中，或使用 `ItemsSource` / `ItemTemplate`）；`RibbonSplitButton` 点击图标部分时运行其默认操作，点击箭头部分时打开菜单；`RibbonSeparator` 开始新的一列；其他任何控件都按中等尺寸命令的方式堆叠。工具提示显示标签，以及 `Shortcut` 和 `Description`。
  - 自适应分组：当功能区比其分组窄时，分组会每次缩小一级（大号变中号，然后全部变小号，最后整个分组折叠为一个按钮，点击后在下拉菜单中显示其内容）。每个命令缩小到其 `MinSize` 为止；不能节省空间的步骤会被跳过；`ReductionPriority` 越高的分组越先缩小，同等优先级的分组从右侧开始轮流缩小；`CanCollapse="False"` 使分组保持展开。布局只取决于宽度。分组可以显示一个启动按钮（`IsLauncherVisible`、`LauncherClick`、`LauncherCommand`）。
  - 功能区本身：`SelectedIndex` / `SelectedTab` 配合 `SelectionChanged`；标签之间有一条平滑滑动的强调色下划线；上下文标签（`IsContextual`，通过 `IsVisible` 隐藏和显示）；`LeftContent` / `RightContent` 用于放置“文件”菜单或搜索框；`IsMinimized`（末端按钮、Ctrl+F1 或双击标签）将其收起为标签行，此时点击标签会在弹出层中打开其分组，直到运行某个命令为止。`ItemInvoked` 报告用户运行的每一个命令；如果命令来自菜单，还会附带该菜单行。
  - `QuickAccessToolBar`：它自己的少量命令（`Items`），以及通过 `QuickAccessKey` 固定的功能区命令（`Keys`，一个可观察列表，用于保存和恢复）。用户可以在命令的右键菜单（也可用 Shift+F10）或工具栏的自定义菜单中固定和取消固定命令；固定的副本会运行功能区命令，并跟随其图标和状态。可将其放在 `ArcWindow` 的标题栏中，或放在功能区的上方或下方，并与 `Ribbon` 关联。
  - 键盘：标签行是一个 Tab 停靠点（方向键、Home、End），ArrowDown 进入分组，方向键在命令之间移动，Escape 返回标签。内置文字提供 en-US、zh-CN 和 zh-TW。支持 AOT 与裁剪，不使用反射。
  - 图库：新增“Ribbon”分组，包含七个示例。

## 1.2.0-preview.6（2026-11-19）

本补丁预览版修复了一个问题：当模型在前一次加载尚未完成时被替换，`ModelViewer` 会崩溃。

### 修复

- 当新的 `Source` 或 `Model` 替换一个仍在运行的加载时，`ModelViewer` 不再抛出 `ObjectDisposedException`。原先已完成的加载会读取替换操作已释放的那个源的令牌（`TKCode.Arc.Graphics3D.Controls`，预览版）。

## 1.2.0-preview.5（2026-11-19）

本预览版新增四个依据 Arc 设计重新构建的组件：`CodeMagicMove`（Special › Type），一个能在代码片段的不同版本之间产生动画的代码块；`CelebrateButton` 和 `FeedbackMorph`（Special › Loaders），分别是带彩纸效果的成功按钮，以及可展开为表单的反馈按钮；还有 `CodeReview` 区块（Blocks › Developer），即一张卡片中的拉取请求审查界面。

### 新增

- `CelebrateButton`（`TKCode.Arc.Special`，Special › Loaders）：用于里程碑的强调色胶囊按钮。按下后运行 `Action`；任务运行期间显示加载指示器和 `PendingLabel`；成功时从按钮轮廓处迸发彩纸，按钮轻微弹跳，文字通过 `SuccessLabel` 变为对勾，宽度以弹簧动画适配内容；失败时显示 `ErrorLabel`，不迸发彩纸。双向绑定的 `Status`（`CelebrateButtonStatus`）用于从外部驱动它，另有 `StatusChanged`（`CelebrateButtonStatusChangedEventArgs`）、`ResetAfter`（2.4 s）、`Cooldown`（1.2 s）、`ParticleCount`（44，空中最多 180 个）、`ConfettiColors`，以及 `Celebrate()` 和 `Reset()`。减弱动效时只保留文字的交叉淡化；彩纸循环在最后一片彩纸淡出时停止。
- `FeedbackMorph`（`TKCode.Arc.Special`，Special › Loaders）：一个反馈按钮，弹性展开为一个小表单（一个问题、五个心情表情、一段备注和一个发送按钮），收起后变为感谢胶囊，全部在同一个形状中完成（[ADR 0053](design/decisions/0053-code-and-feedback-design-reference.md)，[规格](design/components/special/loaders/feedback-morph.md)）。`SubmitHandler` 接收 `FeedbackMorphSubmission`（心情和备注）；发送失败时面板保持打开，显示错误并保留草稿。`Side` 和 `Align` 决定面板向哪个方向展开，`Moods` 替换默认的量表（`FeedbackMood`、`FeedbackMoodCollection`、`FeedbackFace`）；`SelectedMood`、`Message` 和 `IsOpen` 均为双向绑定，并提供 `Submitted`、`StateChanged` 和 `SelectionChanged`。
- `CodeMagicMove`（`TKCode.Arc.Special`，Special › Type）：一个可在代码片段的不同版本之间移动的代码块。保留不变的词会滑动到新的行和列，被删除的词淡出并向上移出，新代码在强调色插入符之后逐步出现，代码块则随新的行数调整高度。变化的行带有一条强调色标线的色带，标题显示新增和删除的行数，并提供步骤圆点；方向键和横向拖动（拖动可逐帧回放，超过三分之一或快速轻扫时提交，否则回退）可在 `Steps`（`CodeMagicMoveStep`：`Code`、`Title`、`Description`、`FileName`）之间切换。另有 `Value` / `ValueChanged`、`AutoPlay`、`Interval`、`Speed`、`IsPaused`、`Label` 和 `AccentBrush`；颜色来自高亮包（`UseArcHighlighting()`、`Language`）。减弱动效时步骤立即切换，并保持自动播放关闭（ADR 0053）。
- `CodeReview`（`TKCode.Arc.Blocks`，Blocks › Developer）：一张卡片中的拉取请求审查界面。文件标签页跟踪未解决的讨论以及已查看的内容；带语法着色的统一差异视图支持对任意一行发表评论（可附带建议修改）；讨论解决后折叠为一行；建议可直接应用到差异中；“批准”会提交审查及其待发送的评论，然后变为“已批准”（“撤销”可撤回）。数据类型包括 `CodeReviewPullRequest`、`CodeReviewFile`、`CodeReviewDiffLine`、`CodeReviewThread`、`CodeReviewComment`、`CodeReviewSuggestion`、`CodeReviewPerson`、`CodeReviewSubmission` 和 `CodeReviewLabels`；事件会报告每一次操作。差异的颜色通过本库的高亮契约提供（需安装 `UseArcHighlighting()`）。设计参考：Arc Code review（[ADR 0053](design/decisions/0053-code-and-feedback-design-reference.md)）。

## 1.2.0-preview.4（2026-11-19）

本预览版新增字段标签的自定义功能，并修复了选择器的本地化、Combobox 的指针交互以及 Drawer 的间距。ArcGallery 还会将所选的动效设置应用到自行设定动效级别的演示中（#161）。

### 新增

- `Field.LabelFontWeight` 用于设置字段或其字段容器上可见标签的字体粗细。逐个字段的值会覆盖继承的设置；未设置的标签使用主题的字重（#163）。

### 修复

- 单击 Combobox 的箭头会切换列表，并在打开时使搜索输入框获得焦点（#163）。
- DatePicker、Calendar、DateRangePicker 和 TimePicker 的内置文字使用 Arc 的语言资源。更改语言会更新已存在的控件，并保留应用提供的文字（#165）。
- Drawer 的标题和正文间距随窄布局变化，其模板边距现在可以通过样式覆盖（#164）。

## 1.2.0-preview.3（2026-11-17）

这是 1.2 的第三个预览版（1.2.0-preview.2 从未发布）。它新增一个 3D 引擎及其控件，作为四个新的预览包与本次发布版本号一致。其他包的 API 没有变化：它们会以 1.2.0-preview.3 重新发布，并包含 [#162](https://github.com/AIDotNet/TKCode.Arc/issues/162) 中 Terminal 的构建修复。

### Graphics3D（预览包）

`TKCode.Arc.Graphics3D`、`TKCode.Arc.Graphics3D.WebGpu`、`TKCode.Arc.Graphics3D.Controls` 和 `TKCode.Arc.Graphics3D.Browser` 与其他包一同作为预览版发布；它们的 API 可能在预览版之间变化，而无需经过弃用期。

- **`TKCode.Arc.Graphics3D`（新增，预览）**：一个不依赖 UI 的 .NET 3D 引擎，位于命名空间 `TKCode.Arc.Graphics3D` 中（[ADR 0051](design/decisions/0051-graphics3d-package.md)，[架构](design/architecture/graphics3d.md)）。包括场景图（`Scene`、`Object3D`、`Mesh`、`InstancedMesh`、`SkinnedMesh`、`Line`、`Points`、`Sprite`），几何体与曲线，基于节点的材质（`BasicMaterial`、`LambertMaterial`、`PhongMaterial`、`ToonMaterial`、`StandardMaterial`、`PhysicalMaterial`、`NodeMaterial`；节点图由 `Shading.Sl` 构建），带阴影贴图的灯光，来自 HDR 全景图的基于图像的照明，glTF 材质的各个层（清漆、光泽、高光、透射与体积、虹彩、各向异性），后期处理（环境光遮蔽、景深、轮廓、泛光、暗角、调色、FXAA，以及用着色器节点自建的全屏通道：`PostPass`），色调映射，雾效，动画（`AnimationMixer`），glTF 2.0 加载（`GltfLoader`）及内置的 PNG、JPEG、Radiance HDR 和 KTX2（Basis Universal 的 ETC1S 与 UASTC，解码为 RGBA）解码器，托管代码中的 Draco 与 meshopt 解压（`DracoDecoder`、`MeshoptDecoder`、`Ktx2Decoder`），材质、灯光和相机属性的动画（`KHR_animation_pointer`），带 BVH 的射线投射（`Raycaster`），`OrbitControls`，辅助对象，可选的渲染线程（`ThreadedGraphicsDevice`：调用线程录制每一帧，拥有上下文的线程负责回放），以及基于类 WebGPU 硬件接口的渲染器，附带 OpenGL ES 3.0 / OpenGL 3.3 后端。它不受弃用规则的约束：其 API 可能在预览版之间变化。
- **`TKCode.Arc.Graphics3D.WebGpu`（新增，预览）**：`WgpuDevice`，一个基于 [wgpu-native](https://github.com/gfx-rs/wgpu-native)（Metal、Vulkan、Direct3D 12）的 `GraphicsDevice`，支持计算着色器（[架构，第 12 节](design/architecture/graphics3d.md)）。原生库不包含在包中：请将 `libwgpu_native`（v29）的路径传给 `WgpuDevice.Create`。它与 OpenGL 设备使用相同的着色器文本，绘制出相同的画面。已在 macOS（Metal）上离屏验证，并在 Linux 容器中验证（Mesa 软件光栅器上的 Vulkan）；在窗口中通过 `Viewport3D.DeviceFactory` 显示（读回到位图），已在 macOS（Metal）和 Windows（Vulkan，NVIDIA 显卡）上尝试。在 wgpu 的 OpenGL ES 后端上，多重采样目标和渲染通道内的视口变化会显示错误；Direct3D 12 尚未运行。
- **`TKCode.Arc.Graphics3D` 硬件接口（为其新增）**：`ShaderLanguage.Glsl450`、`BufferUsage.Storage`、`DeviceCapabilities.ComputeShaders` / `MaxComputeWorkGroupSize` / `MaxComputeWorkGroups` / `MaxStorageBuffers`、`GraphicsDevice.CreateComputeProgram` / `SetStorageBuffer` / `DispatchCompute` / `ReadBuffer`（在 OpenGL 设备上它们会抛出 `NotSupportedException`，因为该设备没有计算阶段）、`GraphicsDevice.SupportsVertexFormat`，以及 `GpuCompute`，它在 GPU 上对数组运行 GLSL 内核（缓冲区输入，缓冲区输出）。
- **`TKCode.Arc.Graphics3D.Controls`（新增，预览）**：`Viewport3D` 在 Avalonia 合成树内绘制场景，并按需渲染；`ModelViewer` 可显示 glTF 文件或任何对象，附带工作室灯光、地面阴影、轨道控制、自动旋转和重置按钮。通过 `UseArcGraphics3D()` 注册。在 macOS 上，它可在 Avalonia 默认的 Metal 渲染器下工作（使用自己的 OpenGL 上下文，画面以 IOSurface 交给渲染器）；其他平台使用 `OpenGlControlBase`。两者都不可用时（软件渲染），它会退回到自己的离屏上下文和位图；`Viewport3D.Presentation` 说明当前使用的是哪种方式。`UseRenderThread` 在视口拥有其上下文的情况下将绘制移到渲染线程；`DeviceFactory` 允许使用应用选择的设备进行绘制（例如 WebGPU 后端），并读回到位图。`ModelViewer` 的内置文字提供 en-US、zh-CN 和 zh-TW；其 `Source` 可接受文件路径、`avares://` 资源或 `http(s)://` 地址。已在 macOS、Windows（一台带 NVIDIA 显卡的机器：ANGLE / Direct3D 11、软件模式、通过 WGL 的驱动 OpenGL，以及基于 Vulkan 的 WebGPU）和 Linux（X11 上使用 Mesa 软件 OpenGL，在容器中）上验证；真正的 Linux GPU 驱动、Wayland 以及其他 Windows 显卡尚未测试。
- **`TKCode.Arc.Graphics3D.Browser`（新增，预览）**：浏览器（WebAssembly）中的 `Viewport3D` 和 `ModelViewer`。Avalonia.Browser 既不共享其 WebGL 上下文也不共享纹理，并且 `OpenGlControlBase` 在那里从不启动，因此视口会在一个从不显示的画布上使用自己的 WebGL 2 上下文进行绘制，并将画面以位图形式呈现（`Viewport3D.Presentation` 读取为 `Bitmap`）：每绘制一帧就读回一次。浏览器应用需引用该包，并将 `UseArcGraphics3DBrowser()` 添加到 `UseArc(...)` 中，项目文件无需其他设置。没有该包时，`RendererError` 会指明缺少什么。已在无头 Chromium 中使用软件 WebGL 验证；真实显卡硬件、Firefox 和 Safari 尚未测试。
- `TKCode.Arc.Graphics3D`：OpenGL 后端为其调用的每种原生签名形状声明了一个委托（`GlSignatures`），这是 WebAssembly 构建生成解释器到原生的跳板所需的；缺少它们时，第一次 `glClearColor` 调用就会在浏览器中终止程序。`GlDevice` 在 WebGL 2 下根据 WebGL 自身的扩展名报告 ETC2、S3TC 和 ASTC 支持（WebGL 2 并不强制要求 ETC2）。

## 1.2.0-preview.1（2026-11-17）

1.2 的第一个预览版：架构评审（[#157](https://github.com/AIDotNet/TKCode.Arc/issues/157)）的修复，以及功能更丰富的 `TerminalView`。

- **终端。** `TerminalView` 绘制了终端核心已捕获的其余内容：粗体和斜体字形、所有下划线样式、字素簇和表情符号、框线字符与 Powerline 字形，以及闪烁的光标（[#139](https://github.com/AIDotNet/TKCode.Arc/issues/139)–[#143](https://github.com/AIDotNet/TKCode.Arc/issues/143)）。宿主可以添加自己的绘制内容和字形。
- **依赖项。** `TKCode.Arc.Special` 不再引入 StreamMark、Markdig 或 TextMate，`TKCode.Arc.Blocks` 也不再引入 TextMate。如需保留彩色代码，请自行调用 `UseArcHighlighting()`。
- **后端。** 音频、视频和 PDF 后端可以从 `UseArc(...)` 启用，控件会跟随晚到的后端，例如浏览器的 `UseAsync()`。
- **新的辅助工具。** 字体可以从 `UseArc(...)` 注册；Core 新增 `ArcColor` 和 `ArcFormatting.Bytes`。
- **公共 API 已受跟踪。** 每个包的公共 API 现在都列在 `PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt` 中，并在构建时检查。

没有移除任何内容，也没有签名变更。但有些默认值确实有变化：
- `UseArcSpecial()` / `UseArcBlocks()` 不再启用高亮；
- `TerminalView` 的外观不同，且其默认字体以 Geist Mono 开头。

两者见“变更”。使用 `--version 1.2.0-preview.1`（或 `--prerelease`）安装。

### 新增

- `ArcColor`（Core：`Lerp`、`LerpOklab`、`WithOpacity`）和 `ArcFormatting.Bytes`（"512 B"、"19 KB"、"2.4 MB"、"1.5 GB"）。这些是控件以前各自编写的共享辅助功能（[#148](https://github.com/AIDotNet/TKCode.Arc/issues/148)）。活动组件的字节大小现在来自 `ArcFormatting.Bytes`，它还会显示吉字节；此前超过 1 GB 的大小会以 MB 显示。
- `UseArcFonts()` 和 `UseArcPixelFonts()`（TKCode.Arc.Fonts）可在 `UseArc(...)` 中注册 Geist、Geist Mono 和像素字体，与 `WithArcFonts()` / `WithArcPixelFonts()` 相同；同时调用两者也没有问题。TKCode.Arc.Fonts 现在引用 TKCode.Arc.Foundation（[#151](https://github.com/AIDotNet/TKCode.Arc/issues/151)）。
- **后端跟随晚到的变化**（[#149](https://github.com/AIDotNet/TKCode.Arc/issues/149)）：
  - `ArcAudio.BackendChanged` 和 `ArcPdf.BackendChanged` 与 `ArcVideo.BackendChanged` 并列。三者在每次变化时只引发一次，再次设置相同的后端不会引发任何事件。
  - 当进程后端发生变化时（例如浏览器的 `UseAsync()` 在它们创建之后才完成），`VideoPlayer` 和 `MediaPlayer` 会替换其播放器。`MediaPlayer` 仅在未设置 `AudioBackend` 时这样做。
  - `PdfViewer` 和附加属性 `Pdf.Source` 会在因 `BackendUnavailable` 失败后重新打开其源。
- **平台后端的 `UseArc(...)` 条目**（[#149](https://github.com/AIDotNet/TKCode.Arc/issues/149)，[#151](https://github.com/AIDotNet/TKCode.Arc/issues/151)）：
  - `UseArcAudioNative()`、`UseArcAudioBrowser()`、`UseArcVideoNative()`、`UseArcVideoBrowser()`、`UseArcPdfNative()` 和 `UseArcPdfBrowser(assetsUrl)` 会在应用启动时启用后端，并显示在 `ArcRuntime.Packages` 中。
  - 视频和 PDF 的条目还会启用 `UseArcVideo()` / `UseArcPdf()`。
  - 浏览器的条目无需等待即开始加载；后端到达后控件会切换过去。
  - 静态的 `Use()` / `UseAsync()` 方法保持不变。
  - `TKCode.Arc.Audio.Native` 和 `TKCode.Arc.Audio.Browser` 现在为此引用 `TKCode.Arc.Foundation`。
- **`TKCode.Arc.Terminal`，文字**（[#139](https://github.com/AIDotNet/TKCode.Arc/issues/139)）：SGR 1 和 3 使用字族的粗体、斜体和粗斜体字形绘制，若字族没有则合成；备用字体也以相同样式请求。`TerminalView` 新增属性：`FontWeight`、`BoldFontWeight`（默认 `Bold`；低于 `SemiBold` 时不加粗）、`LineHeight`（默认 1）、`BoldIsBright`（默认 `false`）和 `TextBlink`（默认 `true`：SGR 5 和 6 的文字在屏幕上可见时闪烁）。
- **`TKCode.Arc.Terminal`，装饰**（[#140](https://github.com/AIDotNet/TKCode.Arc/issues/140)）：单线、双线、波浪、点状和虚线下划线，颜色取自 SGR 58 或前景色；删除线和上划线。`CellMetrics` 新增 `UnderlinePosition`、`StrikethroughPosition`、`StrikethroughThickness` 和 `BoxThickness`，均为仅初始化属性，因此其构造函数不变。`TerminalView.HoveredLink` 和 `LinkForeground` 为指针下方的链接添加下划线；若文字本身已有下划线，则以双线表示。
- **`TKCode.Arc.Terminal`，字素簇**（[#141](https://github.com/AIDotNet/TKCode.Arc/issues/141)）：组合记号、ZWJ 序列、旗帜、肤色修饰符和键帽使用 HarfBuzz 进行整形，并保持在网格内。VS15 和 VS16 选择文字或表情符号的呈现方式。表情符号从平台的彩色表情字体绘制，或从 `EmojiFontFamily` 绘制，并缩放以适应其单元格。ASCII 文本不进行整形。
- **`TKCode.Arc.Terminal`，自定义字形**（[#142](https://github.com/AIDotNet/TKCode.Arc/issues/142)）：框线字符、块元素、阴影、盲文和 Powerline 分隔符由视图以整数设备像素绘制，因此无论使用哪种字体，线条都能在单元格之间对齐。`CustomGlyphs`（默认 `true`）可将其关闭。`TerminalBuiltInGlyphs` 为公共成员。
- **`TKCode.Arc.Terminal`，光标与对比度**（[#143](https://github.com/AIDotNet/TKCode.Arc/issues/143)）：
  - `CursorBlink`（默认 `Program`：程序请求时光标闪烁）和 `CursorBlinkInterval`（600 ms）。光标仅在视图获得焦点时闪烁，输入或新输出会使其重新显示。
  - `UnfocusedCursorStyle`（`Hollow`、`None` 或 `Same`）和 `CursorBarWidth`（以 DIP 为单位）。
  - `CursorTextColor`；若光标会在单元格背景上消失，则它采用单元格的前景色。
  - 位于宽字符上的光标会覆盖其两个单元格。
  - `MinimumContrastRatio`（默认 1，即关闭；VS Code 使用 4.5）调整低于该比率的文字。框线、块、盲文、Powerline、表情符号和不可见单元格保持不变。
- **`TKCode.Arc.Terminal`，扩展点**：
  - `TerminalView.Layers` 接受 `ITerminalRenderLayer`，它们可绘制在文字下方、文字上方或光标上方（`TerminalLayerPlacement`）。可用于选区、搜索高亮或命令标记。它们会收到一个 `TerminalRenderContext`，其中提供单元格边界以及视图为每个单元格使用的颜色。
  - `TerminalView.GlyphProviders` 接受 `ITerminalGlyphProvider`，它们可以将你选择的码点（图标集、更多符号范围）绘制为 `TerminalGlyph` 形状，并优先于内置字形。
  - `TerminalView.CellBounds` 和 `CellAt` 在单元格与 DIP 坐标之间转换。
  - `TerminalColorMath` 提供 WCAG 亮度与对比度计算、混合以及对比度调整。

### 变更

- `TerminalView` 的淡色文字（SGR 2）现在会向单元格背景方向混合一半。以前它是变暗的，这使其在浅色主题下比普通文字还暗。
- 以下 `TerminalView` 默认值会改变终端的外观。要恢复之前的外观：
  - 设置 `UnfocusedCursorStyle="Same"`，使视图未获得焦点时不再绘制空心光标；
  - 设置 `CursorBlink="Never"` 和 `TextBlink="False"`，停止闪烁；
  - 设置 `CustomGlyphs="False"`，使框线和块字符重新从字体中读取。
- 当应用通过 `WithArcFonts()` 或 `UseArcFonts()` 注册字体时，`TerminalView` 的默认 `FontFamily` 以 Geist Mono（`fonts:GeistMono#Geist Mono`，Arc 的代码字体）开头；否则与之前的列表相同（[#150](https://github.com/AIDotNet/TKCode.Arc/issues/150)）。设置 `FontFamily` 可保留旧外观。
- `ArcPdfNative.Use()` 在持有锁时不再等待 PDFium 启动。第二个调用者等待同一次启动；三个原生包共享同一种在 `runtimes/<rid>/native` 下查找其库的方式（[#149](https://github.com/AIDotNet/TKCode.Arc/issues/149)）。
- **依赖项**（[#147](https://github.com/AIDotNet/TKCode.Arc/issues/147)）：`TKCode.Arc.Special` 不再依赖 `TKCode.Arc.Markdown` 或 `TKCode.Arc.Highlighting`，`TKCode.Arc.Blocks` 也不再依赖 `TKCode.Arc.Highlighting`。使用 Special 的应用不再携带 StreamMark、Markdig 或 TextMate；使用 Blocks 的应用不再携带 TextMate。显示代码的 Special 组件（AskYourData、CodeSuggestion、DesignToCode、InstallSnippet）以及 AI 和支持类区块，通过与 `CodeBlock` 相同的高亮器着色，该高亮器由 `UseArcHighlighting()` 安装。**要保留彩色代码**，请添加 `TKCode.Arc.Highlighting`，并在 `UseArc(...)` 中调用 `UseArcHighlighting()`：`UseArcSpecial()` 和 `UseArcBlocks()` 不再启用它，没有它时这些代码只显示为纯文本。`UseArcBlocks()` 仍会启用 `UseArcMarkdown()`。

## 1.1.1（2026-11-17）

这是 `1.1.1-preview.1` 至 `1.1.1-preview.5` 中发布的全部内容的稳定版，外加一项在此首次发布的变更：Markdown 和代码高亮移出主包（[#132](https://github.com/AIDotNet/TKCode.Arc/issues/132)，ADR 0050）。`TKCode.Arc` 不再依赖 StreamMark、Markdig、TextMateSharp、其语法文件以及原生 Oniguruma 库；对于一个完全不使用它们的裁剪应用而言，这些内容约占 8.5 MiB。**这是 1.x 中有意引入的一项破坏性变更**（见“从 1.1.0 升级”）；除此之外没有移除任何内容，不再适用的成员保留为 `[Obsolete]`（见“弃用”）。这些预览版还带来了 `MonthCalendar`、`SlideToConfirm`、`WindowRange` 和 `CursorTrailDraw`、左侧字段标签、Arc Mobile 文本字段的长按编辑菜单、iOS 和 Android 上的 `TerminalView`，以及重新构建的 `KeycapKeyboard`、`PrizeWheel`、`BranchGraph`、`SandText`、`SplitBar` 和 `TocProgress`。请不带 `--prerelease` 安装。各预览版的完整说明（包含所有细节和 issue 链接）见下文。

### 从 1.1.0 升级

- **Markdown 与高亮（破坏性变更）**：`Markdown`、`MarkdownHighlightPlugin`、`ChatThread` 和 `ChatComposer`（及其令牌）移至新的 `TKCode.Arc.Markdown` 程序集。它们的名称、`TKCode.Arc` 命名空间、`arc:` XAML 命名空间、属性、事件和令牌名称均未改变，但针对早期 `TKCode.Arc` 编译的代码必须重新构建。若不调用 `UseArcHighlighting()`，`CodeBlock`、`RichTextEditor` 的代码块以及 Markdown 的围栏代码都会显示为纯文本。
  - 使用 `Markdown`、`ChatThread` 或 `ChatComposer` 的应用：添加 `TKCode.Arc.Markdown` 并调用 `UseArcMarkdown()`。
  - 希望 `CodeBlock`、富文本编辑器或 Markdown 中的代码带有颜色的应用：添加 `TKCode.Arc.Highlighting` 并调用 `UseArcHighlighting()`。
  - 使用 `TKCode.Arc.Blocks`、`TKCode.Arc.Special` 或 `TKCode.Arc.A2UI` 的应用无需修改：这些包依赖这两个新包，并且 `UseArcBlocks()`、`UseArcSpecial()` 和 `UseArcA2UI()` 会启用它们。

  ```csharp
  AppBuilder.Configure<App>()
      .UsePlatformDetect()
      .UseArc(arc => arc.UseArcControls()
                        .UseArcMarkdown()        // Markdown, ChatThread, ChatComposer
                        .UseArcHighlighting());  // colored code
  ```

- **包**：`TKCode.Arc.Markdown` 和 `TKCode.Arc.Highlighting` 是 NuGet 上的新包。所有包仍以同一版本发布，请保持版本一致。
- **区块目录**：分组遵循 uiarc.dev。新增 Agents 分组，整页区块移到 Screens 分组（`BlockCatalog.ScreenGroups`），因此按分组代码筛选 `BlockCatalog.Blocks` 的代码可能需要新的代码。类名、命名空间和包均未改变。
- **您可能注意到的外观和行为变化**：`KeycapKeyboard` 是带文本区域的打字键盘（`ShowsText="False"` 可将其隐藏）；`PrizeWheel` 显示奖励面板（只显示转盘请设置 `IsPanelVisible="False"`），并通过轻扫或按住来旋转，而不再是点击其表面；`BranchGraph` 是合并策略预览；`SandText` 是落沙标题，会填满其宽度；`SplitBar` 和 `TocProgress` 遵循各自的 Arc 设计（`TocProgress` 显示剩余分钟数；`ShowsTimeLeft="False"` 可恢复百分比）。
- **Arc Mobile 语言**：`TKCode.Arc.Mobile` 现在有一个语言目录（`TextEditMenuLangResourceKind`，en-US、zh-CN、zh-TW）。启用 `UseArcMobile()` 并在 `UseLanguages` 中列出其他语言的应用，会在启动时遇到列出缺失文字的错误；在该包发布该语言之前，请只使用这三种语言。
- **已弃用的成员**仍可继续使用；方便时请改用新名称（见“弃用”）。

### 新增

- **`TKCode.Arc.Markdown`**（新包）：`Markdown`、`MarkdownHighlightPlugin`、`ChatThread` 和 `ChatComposer`，连同其令牌和主题一起从 `TKCode.Arc` 迁移至此。使用 `UseArcMarkdown()` 注册。它依赖 StreamMark，而不依赖 TextMate。
- **`TKCode.Arc.Highlighting`**（新包）：`CodeBlock`、`RichTextEditor` 代码块和 Markdown 围栏代码的 TextMate 高亮，颜色仍使用 Arc 的角色调色板。使用 `UseArcHighlighting()` 注册。MSBuild 属性 `ArcHighlightLanguages` 只保留裁剪发布所列出的语法，例如 `<ArcHighlightLanguages>csharp;json;xml</ArcHighlightLanguages>`；遇到未知名称会发出警告（ARCH001）。使用 `csharp;json` 时，语法程序集从 6.7 MB 降至 0.7 MB。它适用于 ILLink 进行裁剪的场景（PublishTrimmed、WebAssembly），不适用于 Native AOT。
- **`TKCode.Arc`**：独立字段上的 `LabelPlacement` 和 `LabelWidth`，以及继承的附加属性 `Field.LabelPlacement` / `Field.LabelWidth`，可将标签放在字段框架左侧的一列中（[#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)）；`ArcWindow`、`TitleBar` 和 `WindowCaptionButtons` 上的 `UnavailableCaptionButtons="Hide"` 会隐藏窗口无法使用的标题栏按钮（[#130](https://github.com/AIDotNet/TKCode.Arc/issues/130)），`TitleBar` 新增 `ShowMinimizeButton`、`ShowMaximizeButton` 和 `ShowCloseButton`；`UserMenu.StatusLabel`、`ThemeLabel`、`SignOutLabel` 和 `SigningOutLabel`；`ColorPicker.TriggerChipPart`、`TriggerNamePart` 和 `TriggerHexPart`。
- **`TKCode.Arc.Blocks`**：`MonthCalendar`（Screens › Calendars），一个围绕某个月的日历应用界面；`BlockCatalog.ScreenGroups` 和 `Agents` 分组。
- **`TKCode.Arc.Special`**：`SlideToConfirm`（Loaders），一个需拖到末端才能确认操作的滑块；`WindowRange`（Sliders），叠加在实时面积图上的可移动窗口；`CursorTrailDraw`（Cursor），一个素描白板；以及重新构建的 `KeycapKeyboard`、`PrizeWheel`、`BranchGraph`、`SandText`、`SplitBar` 和 `TocProgress` 的新成员。
- **`TKCode.Arc.Mobile`**：`TextEditMenu`，即 `TextField`、`Searchbar` 和任何 `TextBox` 的长按编辑菜单（剪切、复制、粘贴、全选）（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。
- **`TKCode.Arc.Terminal`**：为 Android（arm64、x64、arm；API 29 及更高版本）和 iOS 提供 libghostty-vt，因此 `TerminalView` 可在手机上运行，无论是否使用 NativeAOT（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。
- **图库**（[AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)）：为每个新组件提供英文、简体中文和繁體中文的文档与演示。

### 变更

- **破坏性变更**：`Markdown`、`MarkdownToken`、`MarkdownHighlightPlugin`、`ChatThread`、`ChatThreadToken`、`ChatComposer` 和 `ChatComposerToken` 位于 `TKCode.Arc.Markdown` 程序集中，高亮需要 `TKCode.Arc.Highlighting`（见“从 1.1.0 升级”）。在 `CodeBlock` 创建之后才启用的高亮器，会在其下一次变化时为其着色。
- `TKCode.Arc.Blocks`、`TKCode.Arc.Special` 和 `TKCode.Arc.A2UI` 依赖这两个新包，因此它们的外观和行为与之前一致。
- `KeycapKeyboard`、`PrizeWheel`、`BranchGraph`、`SandText`、`SplitBar` 和 `TocProgress` 依据各自的 Arc 设计重新构建；Blocks 目录的分组和源文件夹遵循 uiarc.dev 的侧边栏（详见 `1.1.1-preview.1`）。

### 修复

- `TKCode.Arc.Mobile` 中的 `TextField` 和 `Searchbar` 之前没有长按菜单，因此在手机上无法粘贴（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。
- Android 上的 `TerminalView`：默认字体列表会回退到等宽字体，单元格度量会跟随屏幕缩放（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。
- `DataGrid`：筛选行的边距列会随运行时的浅色/深色切换而更新（[#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)）。
- `ExpandableCard` 不再在卡片边缘截断其阴影（[#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)）。
- `UserMenu` 跟随应用的语言（[#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)）。
- `ColorPicker`：空标签不再占用一个空白行，变形的标题区会折叠回实际的触发器。
- Android 上的视频（`TKCode.Arc.Video.Native`）：平台抛出的 Java 异常会使播放器进入 `Failed` 状态，而不是关闭应用。
- 图表：窄于其工具提示的 `LineChart` 不再抛出异常；位于 `Card` 中的 `DonutChart` 和 `BarChart` 不再裁剪其大号数字。

### 弃用

没有移除任何内容。以下每一项都仍可使用，标记为 `[Obsolete]`，并至少保留两个稳定版本；只能在新的主版本中删除。

- **`SandText.Trigger`**：请使用 `IsDigEnabled`。
- **`SandText.Drift`、`Duration`、`Distance` 和 `MaxGrains`**：不再产生任何影响；请使用 `DigRadius` 和 `GrainSize`。
- **`BranchGraph.IsNewestFirst`**：不再起作用，最新的提交始终位于顶部。请将其移除。
- **`BranchGraphLabels.Ready`、`Drawing`、`Paused`、`Done`、`Speed`、`ReadyCaption`、`FirstCaption`、`CommitCaption`、`BranchCaption`、`MergeCaption`、`TagCaption` 和 `DoneCaption`**：不再显示；请使用 `BeforeSummary`、`MergeSummary`、`RebaseSummary` 和 `SquashSummary`。

### 已知限制

- `TKCode.Arc.Mobile.iOS`（为 Avalonia 文本框提供的 iOS 编辑操作）尚未发布到 NuGet，因为 CI 不打包 iOS 项目；目前请直接引用该项目。

## 1.1.1-preview.5（2026-11-16）

Mobile 文本字段获得了长按编辑菜单：`TKCode.Arc.Mobile` 中的 `TextField` 和 `Searchbar` 现在提供剪切、复制、粘贴和全选，因此可以在手机上粘贴文字（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。`TKCode.Arc.Terminal` 现在可在 iOS 和 Android 上运行（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。没有移除任何内容，现有成员的 API 也未改变。使用 `--version 1.1.1-preview.5`（或 `--prerelease`）安装。

### 新增

- `TextEditMenu`（`TKCode.Arc.Mobile`）：文本字段的长按编辑菜单，位于文字上方的一行中，包含剪切、复制、粘贴和全选（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。它派生自 Avalonia 的 `PopupFlyoutBase`，因此将其设为任何 `TextBox` 的 `ContextFlyout` 即可为其提供该菜单。它只显示适用的操作（没有选区或在密码框中时不显示剪切和复制；只读时不显示剪切和粘贴；全部已选中时不显示全选），打开时不获取焦点，因此软键盘保持显示；点击外部、输入文字或字段失去焦点时关闭。其文字来自新的 `TextEditMenuLangResourceKind` 目录（en-US、zh-CN、zh-TW），几何尺寸来自 `TextEditMenuToken`。`TextEditMenu.Platform`（一个 `ITextEditMenuPlatform`）允许平台包用系统自带的编辑菜单取代它。
- `TKCode.Arc.Terminal` 附带 Android（arm64、x64、arm；API 29 及更高版本）和 iOS（用于设备和模拟器的动态 `ghostty-vt.xcframework`）的 libghostty-vt，因此 `TerminalView` 可在手机上运行，无论是否使用 NativeAOT（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。无需构建目标：NuGet 会为 Android 的 RID 选择 `runtimes/android-*`，iOS SDK 从包中嵌入 xcframework。
- `TKCode.Arc.Mobile.iOS`（新项目，`net10.0-ios` 和 `net11.0-ios`；本预览版未发布到 NuGet，因为 CI 尚未打包 iOS 项目：目前请直接引用该项目）：为 Avalonia 文本框提供的 iOS 编辑操作（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。Avalonia.iOS 12.1.5 未实现 `cut:`、`copy:`、`paste:` 和 `selectAll:`，因此键盘上的“从……粘贴”建议没有任何作用。将应用委托改为派生自 `ArcAppDelegate<App>`（而非 `AvaloniaAppDelegate<App>`），这些操作便会作用于获得焦点的 `TextBox`，建议可以粘贴；在 iOS 16 及更高版本上，长按 `TextField` 会在文字上方打开系统编辑菜单。粘贴在系统的粘贴操作中读取剪贴板，因此 iOS 不会询问“允许粘贴？”。保留自己委托基类的应用需转发给 `ArcIosTextEditing`。Android 无需该包：Avalonia.Android 已经处理键盘的粘贴，Arc 菜单在那里也会显示。

### 修复

- `TextField` 和 `Searchbar`（`TKCode.Arc.Mobile`）之前没有长按菜单，因此在手机上无法粘贴（[#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)）。Avalonia 的 `TextBox` 会在长按和从选区手柄处显示其 `ContextFlyout`，但主题没有设置任何内容。现在它设置了 `TextEditMenu`；长按会在手指位置上方打开它，即使在尚未输入过文字的字段中也是如此。你为字段设置的 `ContextFlyout` 或 `ContextMenu` 仍会替换它。
- Android 上的 `TerminalView`：未知的字体族被解析为 Roboto 而不是未命中，因此默认字体列表停在“Menlo”；现在被替换的字体会视为未命中，列表会回退到等宽字体。单元格度量会在挂载时以及缩放变化时重新计算（手机在首次测量后才报告缩放，之前这会使网格停留在 1x）（[#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)）。

### 迁移

- `TKCode.Arc.Mobile` 现在有一个语言目录 `TextEditMenuLangResourceKind`，包含 en-US、zh-CN 和 zh-TW 文字。启用 `UseArcMobile()` 并在 `UseLanguages` 中列出其他语言的应用，会像其他 Arc 包的目录一样，在启动时遇到列出缺失文字的错误；在该包发布该语言之前，请只使用这三种语言。

## 1.1.1-preview.4（2026-11-16）

独立的 Arc 字段可以将标签放在左侧：字段上的 `LabelPlacement="Left"` 和 `LabelWidth`，或容器上的 `arc:Field.LabelPlacement` / `arc:Field.LabelWidth`（[#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)）。没有移除任何内容，默认值（标签在上方）保持不变。使用 `--version 1.1.1-preview.4`（或 `--prerelease`）安装。

### 新增

- `Field.LabelPlacement` 和 `Field.LabelWidth`（`TKCode.Arc`）：继承的附加属性，同时在 `Field`、`Input`、`Textarea`、`PasswordField`、`PasswordStrength`、`SearchField`、`NumberField`、`MoneyInput`、`PhoneInput`、各类选择器（`DatePicker`、`DateRangePicker`、`TimePicker`）、`TagInput`、`Select`、`Combobox`、`MultiSelect`、`TreeSelect`、`Cascader` 和 `MorphSelect` 上以 `LabelPlacement` / `LabelWidth` 的形式公开（[#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)）。使用 `Left` 时，标签位于框架左侧的一列中，并相对于字段 `Size`（36、44 或 50 px）的框架高度垂直居中；描述和错误行仍位于框架下方。`LabelWidth` 固定该列的宽度；`NaN`（默认）则让设置了放置方式的元素（或宽度，或 `Grid.IsSharedSizeScope`）下的每个字段都使用与其最宽标签一样宽的列，上限为 240 px（`Form` 的 `AutoLabelMaxWidth`），超出后标签换行。`FormItem` 内的字段仍将标签交给该项处理，`FormItem` 现在也会跟随继承的 `Field.LabelPlacement="Left"`。位于其他控件模板内的字段会忽略继承的值，`ColorPicker` 的标签仍位于上方。

## 1.1.1-preview.3（2026-11-16）

对 `DataGrid`（`TKCode.Arc.AdvancedCharts`）的一项修复：筛选行的边距列现在会随运行时的浅色/深色切换而变化（[#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)）。没有新增或移除任何内容，API 也未改变。使用 `--version 1.1.1-preview.3`（或 `--prerelease`）安装。

### 修复

- `DataGrid`：筛选行的边距单元格（位于全选框下方，清除筛选按钮所在的位置）在运行时切换浅色/深色后，在没有激活任何筛选时仍保留着前一主题的表面颜色（[#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)）。边距单元格自行绘制背景，而清除按钮隐藏时，没有任何东西要求它重绘。现在调色板变化会使其重绘，标题、筛选和合计行也会各自重绘其表面。

## 1.1.1-preview.2（2026-11-15）

新组件：`SlideToConfirm`（`TKCode.Arc.Special`，Special › Loaders），一个需拖到末端才能确认操作的滑块。`ArcWindow`、`TitleBar` 和 `WindowCaptionButtons` 可以通过 `UnavailableCaptionButtons="Hide"` 隐藏窗口无法使用的标题栏按钮（[#130](https://github.com/AIDotNet/TKCode.Arc/issues/130)），`ExpandableCard` 也不再在卡片边缘截断其阴影（[#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)）。没有移除任何内容，现有控件的默认行为未改变。使用 `--version 1.1.1-preview.2`（或 `--prerelease`）安装。

### 新增

- `SlideToConfirm`（TKCode.Arc.Special，图库：Special › Loaders）：需拖到末端才能确认操作的滑块。拖动时，液体填充会跟随滑块，当滑块领先时颈部收窄；轨道会在按下的滑块周围膨胀；提前松开则弹回；确认时，轨道被吸入滑块，在 `ConfirmAction` 运行期间显示加载指示器，箭头变为对勾。`Label`、`PendingLabel`、`ConfirmedLabel`、`ErrorLabel`、`ConfirmAction`、`Threshold`（0.9）、`ResetAfter`、`IsHintEnabled`、`AccentBrush`、只读的 `State`（`SlideToConfirmState`）和 `Progress`；事件 `Confirmed` 和 `StateChanged`（`SlideToConfirmStateChangedEventArgs`）；`Confirm()` 和 `Reset()`。方向键、Page、Home 和 End 键可移动滑块，按住 Space 或 Enter 会使其滑到末端。宽度小于 360 px 时轨道高 56 px，之上为 64 px。
- `UnavailableCaptionButtons`（`UnavailableCaptionButtonMode`：`Disable`、`Hide`），用于 `ArcWindow`、`TitleBar` 和 `WindowCaptionButtons`（issue #130）：当 `CanMinimize` 为 false 时，`Hide` 会隐藏最小化按钮；当 `CanResize` 或 `CanMaximize` 为 false 时，隐藏最大化按钮，而不是将其禁用。`Disable`（默认）保持当前行为。该属性是继承的，因此窗口上的 `UnavailableCaptionButtons="Hide"` 会作用到其标题栏；macOS 的交通灯按钮仍由系统控制。`TitleBar` 还新增 `ShowMinimizeButton`、`ShowMaximizeButton` 和 `ShowCloseButton`。

### 修复

- `ExpandableCard` 不再在卡片边缘截断其阴影（[#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)）：用于将标题和详情裁剪在圆角内的裁剪区，位于绘制阴影的边框上，这使得角旁边留下了笔直的竖直边缘。现在裁剪区位于一个内层边框上。

## 1.1.1-preview.1（2026-11-14）

新增组件：`MonthCalendar`（`TKCode.Arc.Blocks`，Screens › Calendars），一个围绕月视图的日历应用屏幕；以及 `WindowRange` 和 `CursorTrailDraw`（`TKCode.Arc.Special`）。`KeycapKeyboard` 变为打字键盘，`PrizeWheel`、`BranchGraph`、`SandText`、`SplitBar` 和 `TocProgress` 按照各自的 Arc 设计重新构建（外观和行为上的不同之处见“变更”）。区块目录遵循 uiarc.dev 的分组：新增 Agents 分组，整页区块移入新的 Screens 分组（`BlockCatalog.ScreenGroups`），因此按分组代码筛选 `BlockCatalog.Blocks` 的代码可能需要改用新的代码。`UserMenu` 跟随应用的语言（[#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)），`ColorPicker` 的标题区会重新折叠回其触发器上。没有任何内容被移除：不再适用的成员保留为 `[Obsolete]`（见“弃用”）。使用 `--version 1.1.1-preview.1`（或 `--prerelease`）安装。

### 新增

- `ColorPicker`：`TriggerChipPart`、`TriggerNamePart` 和 `TriggerHexPart` 为触发器的色块、标签和十六进制值命名（以 `[TemplatePart]` 声明）；自定义模板需保留这些名称，弹出层的标题区才能折叠到它们上面。
- `UserMenu.StatusLabel`、`ThemeLabel`、`SignOutLabel` 和 `SigningOutLabel`：用应用自己的文字替换 Status、Theme 和 Sign out 行的文字（以及正在退出登录时显示的文字）。`null`（默认值）使用本地化文字。
- `KeycapKeyboard` 现在是一个打字键盘：由同一个按键单位缩放而成的造型键帽（底座、键帽和凹面）、强调色的 Return 键或空格键、按下的键下方的光晕，以及键盘上方已输入的文字。新成员：`Value`（双向）和 `ValueChanged`、`Layout`（`KeycapLayout.Compact` 或 `Letters`）、`Rows` 以及新的 `KeycapRow` 项类（自定义行，例如宏键盘）、`MaxLength`（280）、`Placeholder`、`ShowsText` 和 `Clear()`。每个键都是一个 Tab 停靠点和一个无障碍按钮；文字区域是一个只读文本框。
- `PrizeWheel`（Special）：促销转盘的奖励面板和手势。新属性 `IsPanelVisible`、`IsOddsVisible`、`IsSingleSpin`、`DriftSpeed`、`IsDriftPaused`、`AccentBrush`、`WinnerPicker`、`Title`、`Description`、`HintText`、`WeakHintText`、`SpinAgainText`、`ClaimedText`、`CopyText`、`CopiedText`、`CopyFailedText`、`OddsTitle`、`SpinningText`、`WonAnnouncement` 和 `CodeAnnouncement`；事件 `SelectionChanged`（`PrizeWheelSelectionChangedEventArgs`，在 `Result` 变化时引发）和 `CodeCopied`；伪类 `:charging`、`:won` 和 `:claimed`。`PrizeWheelSegment` 新增 `Detail`、`Code` 和 `IsFeatured`。
- `BranchGraph`：`SelectedStrategy`（`BranchGraphStrategy`：`Before`、`Merge`、`Rebase`、`Squash`）和 `SelectionChanged`（`BranchGraphSelectionChangedEventArgs`，带有 `OldValue`、`NewValue`、`IsUserChange`）；`PullRequestTitle`、`PullRequestNumber`、`SourceBranch` 和 `TargetBranch`。`BranchGraphCommit`：`Hash`、`Body`、`AuthorAvatar`、`AuthorColor`、`Date`、`Additions`、`Deletions` 和 `Files`。`BranchGraphLabels`：各策略名称、摘要、合并与压缩提交的提交信息，以及无障碍名称。
- `BlockCatalog.ScreenGroups`：Screens 分组（Dashboards、Projects、Calendars、People and customers、Inbox and support、Commerce），与 uiarc.dev 一样列在 Blocks 分组之后。归入这些分组的区块，其 `Group` 设为某个屏幕分组代码（`Dashboards`、`ScreenProjects`、`Calendars`、`PeopleCustomers`、`InboxSupport`、`ScreenCommerce`）。
- `BlockCatalog.Groups` 新增 `Agents` 分组。
- `WindowRange`（TKCode.Arc.Special，图库：Components › Sliders）：叠加在实时面积图上的可移动窗口。拖动其边缘可调整大小，拖动或轻扫可带惯性平移，在图表其他位置按下则使其滑行到该处；起点、长度和终点读数会滚动到新值，新的 `Data` 会使图表形变过渡，`IsLive` 会让最新数据点上的圆点脉动。提供 `Start` / `End`、`SetRange`、`ValueChanged`、`ValueCommitted`、`MinSpan` / `MaxSpan`、`ValueFormatter`、`SpanFormatter`、`Ticks`（`WindowRangeTick`），以及三个键盘滑块（起始边缘、窗口、结束边缘）。
- **`SandText.DigRadius`、`IsDigEnabled`、`Palette`、`HeadingLevel` 和 `FontSizeRatio`**（`TKCode.Arc.Special`）：指针挖掘的范围（14 px）、是否挖掘、沙粒颜色（默认：文字颜色，现在为强调色）、向辅助技术报告的标题级别（2），以及随控件宽度变化的字号。
- `CursorTrailDraw`（Special › Cursor，`TKCode.Arc.Special`）：素描白板。墨迹平滑地跟随指针，宽度取自笔压或速度，两端渐细；激光笔留下会自行淡出的轨迹；粗略绘制的圆、椭圆、矩形、正方形、三角形、四边形和直线会在抬笔时以弹性动画吸附为规整图形，并附带一个小标签，可保留手绘原样。项以白板单位（宽 1000）通过 `ItemsChanged` 报告，并可通过 `SetItems` 重新载入。新类型：`CursorTrailDrawInk`、`CursorTrailDrawItem`、`CursorTrailDrawTool`、`CursorTrailDrawShape`、`CursorTrailDrawChange`、`CursorTrailDrawItemsChangedEventArgs`。
- `MonthCalendar`（TKCode.Arc.Blocks，Screens › Calendars）：围绕月视图的日历应用屏幕。月网格将全天和跨天事件条以及定时事件标签排入多条泳道，放不下时显示“N more”；停靠的日面板（宽度可在 300–460 之间调整，窗口宽度低于 1080 时为 sheet）显示忙碌时段、日程、可预留为专注时间的空闲间隙、包含回复、受邀者、备注、可复制链接和日历选择器的事件详情，以及新建事件表单；事件标签可拖到另一天，跨天拖动可规划一段时间，移动和删除可在提示消息（toast）中撤销；侧栏（宽度低于 900 时为 sheet）包含 Calendar、Upcoming、Invitations、带有 Only 和 All 的日历开关、同事的月历以及账户菜单（每周起始日、周末）；宽度小于 560 时，月视图显示负载指示条和当天的列表。数据类型 `MonthCalendarEvent`、`MonthCalendarSource`、`MonthCalendarPerson`、`MonthCalendarAttendee`、`MonthCalendarLabels`，枚举 `MonthCalendarRsvp`、`MonthCalendarTone`、`MonthCalendarView`，以及事件 `EventCreating`、`EventCreated`、`EventChanged`、`EventDeleted`、`RsvpChanged`、`EventInvoked`、`MonthChanged` 和 `SelectedDateChanged`。
- `SplitBar`：`Description`、`Unit`、`TotalLabel`（“Total”）、`SplitBarSegment.IsHidden`（双向）和 `HiddenChanged` 事件（`SplitBarHiddenChangedEventArgs`，带有 `Segment` 和 `IsHidden`）；模板部件 `PART_Status`（`SplitBar.StatusPart`），一个礼貌型（polite）实时区域。
- `TocProgress`：`ReadingOffset`（阅读线位于视口顶部下方的像素数；选中的标题会滚动到这条线）、`ShowsTimeLeft`（true）和 `ReadingTime`（分钟；未设置时按每分钟 230 个词根据文章字数估算），用于标题旁显示的剩余分钟数，它会滚动到每个新值，读完时以 Finished 和一个对勾结束。`TocProgressLabels` 新增 `TimeLeft` 和 `Finished`。

### 变更

- `KeycapKeyboard`：普通键盘现在会在键盘上方显示文字区域，并输入到 `Value` 中；`ShowsText="False"` 可隐藏它。紧凑键盘遵循 Arc 的 60% 布局（没有方向键；除非设置了 `Platform`，否则底行为 ctrl、opt 和 cmd，Windows 键盘则为 ctrl、win 和 alt）。除非设置了 `KeySize`，按键最大可增大到 54 px，键盘最宽为 760 px，键盘本身不再是 Tab 停靠点（其按键和文字区域是）。点击的 Ctrl、Alt 或 Command 键仅在存在 `Bindings` 时才会保持按下；点击的 Shift 会锁定到下一个字符。点亮的 `Shortcut` 以强调色绘制其按键；点击的键在指针按下时输入，`KeyInvoked` 仍在松开时引发。`KeycapKeyboard` 的主题令牌 `KeySize`、`KeyGap`、`KeyDepth` 和 `PlatePadding` 仍然保留，但不再被读取。
- `PrizeWheel` 的外观和动效与促销转盘一致（Arc Prize wheel，设计参考）：金属轮缘和轮毂、径向标签、抵住钉柱弯曲的胶囊形指针，以及转盘旁的奖励面板（标题、描述和提示，然后是包含奖品、奖品详情和可复制兑换码的奖励卡片，以及中奖概率列表），宽度低于 736 px 时面板位于转盘下方。面板默认显示；将 `IsPanelVisible` 设为 `False` 可保留旧的仅转盘外观。用户可以轻扫转盘，或按住轮毂（或 Enter / 空格键）蓄力后松开来旋转它；点击盘面不再旋转转盘，点击轮毂才会。手势旋转由其速度驱动；`Duration` 和 `Turns` 现在只作用于从代码启动的旋转（`Spin()`、`SpinTo()`）。转盘在第一次旋转前会缓慢漂移（`DriftSpeed`、`IsDriftPaused`）。实时区域现在播报“You won {prize}.”（`WonAnnouncement`），而不仅是奖品名称。未设置尺寸时，转盘最大为 480 px，而不是 360。`SizesByWeight` 保持其默认值（`True`）；将其设为 `False` 可得到等分的扇区。`PrizeWheel` 令牌值 `RimWidth` 和 `PointerLength` 现在以转盘 400 单位的绘制框为准（16 和 29）。
- `BranchGraph` 重建为合并策略预览，与 Arc 的 Branch graph 对齐（ADR 0047）：最新的提交位于顶部，44 px 的行带有作者、哈希和日期列，用策略控件（Before、Merge、Rebase、Squash）取代播放按钮、说明文字和速度控件，一行摘要，悬停或键盘聚焦时显示的详情卡片，以及首次加载时的扫描动画。`Explainer` 成员映射到自动播放循环（Before → Rebase → Merge → Squash）：`AutoPlay` 启动循环，`Pause()` 暂停循环，`StepForward()` 选择下一个策略，`Restart()` 重新绘制图形，`Speed` 缩放动画速度，`AreControlsVisible` 显示策略控件；`IsLooping` 不起作用（循环始终重复）。`StartsFinished` 跳过扫描动画和循环；`CommitDrawn` 和 `RevealedCount` 跟随扫描动画；`SelectedCommit` 是卡片被固定显示的提交（它不再高亮祖先提交）。`Tag` 显示为分支颜色的胶囊标签。`BranchGraphSamples.CreateCommits()` 返回一段新的虚构历史（`feat/filters` 上的一个拉取请求）。
- 目录分组遵循 uiarc.dev 的侧栏（2026-11-14）。`BlockCatalog`：智能体区块（`AgentRun`、`AgentTasks`、`AgentApprovals`、`AgentRoutines`、`AgentOrchestrator`、`McpServers`、`KnowledgeBase`、`EvalSuite`、`AgentBuilder`、`AgentGallery`）从 `Ai` 移到 `Agents`；`CallInsights` 和 `LeadScoring` 移到 `Ai`；`TwoFactorSetup` 移到 `Auth`；`OnboardingSurvey` 和 `SpendAlert` 移到 `Settings`；`WalletCard` 移到 `Commerce`；`ActivityFeed` 移到 `Support`；`FeedbackBoard` 和 `SmartScheduler` 移到 `Projects`；`ComparisonTable` 移到 `Features`；`TeamShowcase` 移到 `Content`；整页区块（`MetricsDashboard`、`MarketTerminal`、`KanbanBoard`、`ProjectBoard`、`GanttTimeline`、`WeekCalendar`、`TeamDirectory`、`InboxTriage`、`SupportConversation`、`HelpCenter`、`ProductListing`、`ProductDetail`、`InvoiceStudio`）移到 Screens 分组；同一分组内的区块按 Arc 的顺序排列。按分组代码筛选 `BlockCatalog.Blocks` 的代码可能需要改用新的代码。类名、命名空间和包均保持不变。
- 源代码文件夹遵循分组：`TKCode.Arc.Blocks` 的屏幕类区块位于 `Screens/<Group>/` 下；在 `TKCode.Arc.Special` 中，`SandText`、`TypewriterTerminal` 和 `KeycapKeyboard` 位于 `Type/` 下，`Photos/` 改为 `Galleries/`，停靠栏和标签页位于 `DocksTabs/` 下（包括 `MagnifyDock`），`EmojiPicker` 位于 `Pickers/` 下，`ConfirmPopover` 和 `ShareAccess` 位于 `Overlays/` 下，`UndoToast` 位于 `Messages/` 下，`MegaMenuMorph` 和 `TocProgress` 位于 `Navigation/` 下。没有任何类型移到其他包中。
- **`SandText` 现在是落沙标题**（`TKCode.Arc.Special`，ADR 0047）：沙粒从上方倾泻进字母中，指针（鼠标、笔或拖动的手指）在其中挖掘，沙粒堆积在文字下方；最后一次挖掘约 0.7 s 后字母会复原，洒落的沙子随之消失；新的 `Text` 会让旧字母塌成沙丘，同时新词倾泻而入。控件填满其宽度，高 1.55 em（以前按文字测量尺寸），使用强调色和 Medium 字重，不获取键盘焦点（它以前是 `Trigger="Click"` 的按钮），并作为标题被读出。在减弱动效下，字母始终保持成形，新文字会立即替换。`IsDissolved`、`Dissolve()`、`Gather()` 和 `Toggle()` 仍可使用：字母落下并消失，然后重新倾泻回来。每当一次倾泻使字母完整时（首次显示、新文字、`Gather()` 或复原）都会引发 `Gathered`；最后一粒沙消失时引发 `Dissolved`。
- `TocProgress` 遵循 Arc 的目录进度：导轨现在是一条线，按标题级别分入各自的通道，级别之间以 S 形弯曲过渡，轨道宽 1.5px，已读部分为强调色，7px 的标记周围留有小间隙；每个章节从其标题到下一个标题填充这条线，阅读位置通过临界阻尼弹簧跟随滚动。行使用 13px 常规字重的文字（当前行不再使用中等字重），换行而不是以省略号结尾，悬停时使后续行变亮，并在键盘焦点框下显示浅色填充。现在每一行都是一个 Tab 停靠点。接近文章末尾时，阅读线会缓缓下移到视口底部。标题区默认显示剩余分钟数而不是百分比；`ShowsTimeLeft="False"` 可恢复百分比（`ShowsPercent`）。选中的标题在整个滑动过程中不再保持高亮：标记会依次经过中间的各个章节（每个章节都会引发 `ActiveChanged`），而文章无法滚动到阅读线的标题会一直保持为当前项，直到读者滚动。在第一个标题之前，`ActiveIndex` 仍为 -1，但第一行显示为当前项。
- `SplitBar` 的外观和动效与 Arc 的 Split bar 一致（设计参考，ADR 0047）：44 px 的条形，各部分带有浅色调，每个部分末端有一条实色细条；能容纳标签的部分在内部显示标签，其他部分的标签放在带引导线的通道中；读数在总计与高亮部分之间切换；还有一个由开关组成的图例。高亮会加宽该部分（至少为条形的 4.5%，或足以容纳其标签），而不是将其抬起，并将其他部分调暗到一半。占比显示一位小数；图例条目显示占比，或在 `ShowsPercent="False"` 时显示数值（以前两者都显示），`IsSumVisible` 现在显示或隐藏该读数。键盘：聚焦条形不再高亮第一个部分，方向键循环切换，Enter 或空格键会在 `SegmentInvoked` 之后关闭高亮的部分，除非处理程序将该事件标记为已处理。默认颜色为系列 1 到 4，然后是两种中性色（以前是这四个系列颜色的较浅轮次）。`SplitBar` 令牌保留原有名称并使用新值（`BarHeight` 44、`SegmentGap` 2、`DimOpacity` 0.5、`HighlightLift` 0、`DotSize` 12、`LegendItemGap` 4、`LegendLineGap` 2），并为新部分新增几何、文字和填充值。

### 弃用

没有任何内容被移除。以下每一项都仍可使用，标记为 `[Obsolete]`，并至少保留两个稳定版本。

- **`SandText.Trigger`**：请改用 `IsDigEnabled`。`Trigger="None"` 将 `IsDigEnabled` 设为 false，`Click` 和 `Hover` 将其设为 true；两种情况下指针都会挖掘。
- **`SandText.Drift`、`Duration`、`Distance` 和 `MaxGrains`**：它们保留各自的值，但不再产生任何影响，因为沙子遵循固定的物理规则，每个 `GrainSize` 单元格一粒沙。请用 `DigRadius` 设置指针的挖掘范围，用 `GrainSize` 设置沙粒大小。枚举 `SandTextTrigger` 和 `SandTextDrift` 为这些成员而保留。
- `BranchGraph.IsNewestFirst`（以及 `IsNewestFirstProperty`）：不再起作用，最新的提交始终位于顶部。请将其移除。
- `BranchGraphLabels.Ready`、`Drawing`、`Paused`、`Done`、`Speed`、`ReadyCaption`、`FirstCaption`、`CommitCaption`、`BranchCaption`、`MergeCaption`、`TagCaption` 和 `DoneCaption`：图形不再有状态行、说明文字或速度控件；它们保留各自的值，但不会显示。图形下方的文字请使用 `BeforeSummary`、`MergeSummary`、`RebaseSummary` 和 `SquashSummary`。

### 修复

- `ColorPicker`：空标签不再在触发器或弹出层标题区中占用一个空行，十六进制值因此在其色块旁保持垂直居中。面板打开时更改的标签也会更新其可见性。点击 Done 后折叠回去时，形变的标题区现在会与实际触发器的色块尺寸和文字位置对齐，包括 Small 的 24px 色块和仅显示十六进制值的行，且不改变完全展开时的面板布局。标签行会在折叠时随十六进制值一起移动，因此十六进制值不再从标签行中滑过。
- `UserMenu` 跟随应用的语言（[#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)）：Status、Theme 和 Sign out 行、“Signing out”、状态和主题选项的名称以及无障碍名称以前始终为英文。现在它们来自新的 `UserMenuLangResourceKind` 目录（en-US、zh-CN、zh-TW），并在语言变化时随之改变，即使菜单处于打开状态也是如此。
- Android 上的视频（`TKCode.Arc.Video.Native`）：平台抛出异常时，播放不再导致应用关闭。来自 `MediaPlayer` 或 `ImageReader` 的 Java 异常（列出轨道、创建画面读取器、`Start`、不受支持的播放速率、解码器产生的图像格式被读取器拒绝）以前会逃出 `MediaPlayer` 回调或帧回调并结束进程。现在加载、启动以及画面读取器创建失败会使播放器进入 `VideoPlaybackState.Failed` 并引发 `Failed`；音量、循环、速率、跳转、文本轨道列表以及单个无法读取的帧出错时会被跳过（并记录跟踪信息）。平面小于其步长所承诺大小的帧会被丢弃，而不是抛出 `IndexOutOfRangeException`。
- 图表：宽度小于工具提示最小宽度的 `LineChart`（以及共用其工具提示的其他图表）在布局时不再从 `Math.Clamp` 抛出 `ArgumentException`；工具提示会缩小以适应绘图区。
- 放在 `Card` 中的 `DonutChart` 和 `BarChart`：大号总计（`PART_CenterValue`）和数值（`PART_ValueText`）不再继承卡片正文 1.4 × 14px 的行高（该行高会将它们裁切）；它们保持字体自身的行高。

## 1.1.0（2026-11-13）

这是 1.0.0 之后的第一个功能版本。它汇总了 `1.1.0-preview.1` 至 `1.1.0-preview.7` 中发布的全部内容
（`1.1.0-preview.5` 已准备但从未发布；其变更首次随 preview.6 发布）：每个包中的新控件（`TreeSelect`、`Form`、`RadialMenu`、`OnScreenKeyboard`、`WindRoseChart`、Special 的玻璃效果、停靠栏、图片与数据类组件，以及 59 个区块）、NuGet 上的视频包、应用反馈驱动的 `PageHeader`、`Dialog`、`Drawer`、`Slider`、`Popover` 和设置类区块改进、统一的item类与选择事件约定，以及大量修复。**相对 1.0.0 没有破坏性变更**（对 1.0.0 中已发布且带有 `net10.0` 构建的九个包进行的 API 对比，即 `TKCode.Arc`、`.Core`、`.Foundation`、`.Blocks`、`.AdvancedCharts`、`.Special`、`.Workflow`、`.Dock` 和 `.Mobile`，未发现任何破坏性变更），并且没有移除任何成员：少数被重命名的成员保留为 `[Obsolete]` 别名（见“弃用”）。请不带 `--prerelease` 安装。每个预览版的完整说明（包含所有细节和 issue 链接）见下文。

### 从 1.0.0 升级

- **包**：它们依赖 Avalonia 12.1.5 或任何更高的 12.x 版本（`[12.1.5, 13.0.0)`），因此应用无需等待 Arc 发布即可在 12 系列内升级 Avalonia。所有包仍以同一版本发布，请保持它们版本一致。`TKCode.Arc.Video`、`.Video.Native` 和 `.Video.Browser` 是 NuGet 上的新包（共 23 个包）。
- **您可能注意到的外观与行为变化**：头像状态点随头像尺寸变化（此前始终为 10 px 的中号点）；`InlineEdit` 多行输入框的按钮保留 38 px，而不是 66 px；绑定值出现校验错误时，`Checkbox`、`TimePicker` 和 `TagInput` 会被标记为无效；`Gauge` 的数字会随小圆环缩放；`ArcWindow` 在 Windows 上绘制顶部边框线；`TilePanel.IsAutoFill` 还会从侧面和下方填充空缺；`ChatThread` 的气泡跟随主题的圆角样式；加载指示器在减弱动效下保持静止并以不透明度呼吸，而不再冻结。在 Arc Mobile 中，页面内的 `Sheet` 或 `ActionSheet` 会保留页面的底部内边距，除非设置了 `SafeAreaBottom`（设为 `0` 可恢复旧布局）。
- **`Sidebar`** 在变窄或变宽时会再次折叠：请设置 `ExpandedWidth`，而不是 `Width`。在 NativeAOT 或裁剪环境下，请使用新增的 `*MemberBinding` 属性映射其 `ItemsSource`。
- **已迁移**：`AvatarUpload` 从 `TKCode.Arc.Special` 迁移至 `TKCode.Arc`（命名空间和 API 不变；`UseArcControls()` 现在会注册它，`UseArcSpecial()` 不再注册）。
- **弃用的成员**仍可继续使用；建议在方便时改用新名称（见“弃用”）。

### 新增

- **`TKCode.Arc`，输入与选择**：`TreeSelect`（单选或多选节点、三态勾选、搜索、支持数千个节点）；`Rating`；`ToggleGroup` 和 `SlotText`；`RangeHistogramSlider`、`RulerSlider`，以及每个滑块上的 `ThumbDiameter` / `TrackThickness`；`Combobox`、`MultiSelect`、`TreeSelect` 和 `Cascader` 上的 `Size`；`Form` 和 `FormItem`，并为 Arc 表单字段（`Checkbox`、`Switch`、`NumberField`、`DatePicker`、`Select`、`Slider` 等多种控件）的值属性提供数据校验；`OnScreenKeyboard`（QWERTY、数字和 PIN 键盘，以及自定义布局）；公开的项容器 `RadioGroupItem`、`RadioCard` 和 `ToggleGroupItem`。
- **`TKCode.Arc`，布局与反馈**：`Sticky`（类似 CSS `position: sticky`）；`BackToTop`；`RadialMenu`；`OnboardingChecklist`；`SplitBar`、`MetricTicker` 和 `PresenceStack`；`Popover` 的悬停触发（`TriggerMode`、`OpenDelay`、`CloseDelay`、`HasShadow`）；`ButtonVariant.Text`；`Drawer` 的全屏、自定义标题栏、拖拽柄和尺寸；`Dialog.ShowHeader`；`Tooltip.ShowOnDisabled`；`WindowCaptionButtons`；`WaterfallPanel.ItemSizing` 和 `TilePanel.IsAutoSpan`（同一模板的项自行布局）；`InlineEdit.ReserveActionSpace` 和 `Labels`；`EmptyState.Size`；更多 `AvatarStatus` 值（`Busy`、`Away`、`Connecting`）以及 `AvatarSize.LargePlus`；`CodeBlock`、Markdown 代码围栏和富文本编辑器中的差异着色；`AvatarUpload` 通过文件的前几个字节校验文件，并保存为 PNG 或 JPEG。
- **`TKCode.Arc.Core`**：`ArcMotion.MaxFrameRate` 限制实时循环的重绘频率；内容宽度令牌（`ContentMaxWidthSM` 至 `XL`）和媒体令牌（`MediaSizeSM` 至 `XL`）；`ArcBusyPulse` 减弱动效脉冲。
- **`TKCode.Arc.Blocks`**：59 个新区块，涵盖 AI（`AgentRun`、`ResearchRun`、`AgentTasks`、`McpServers`、`KnowledgeBase`、`EvalSuite` 等）、支持与内容、电商与金融、分析与项目，以及营销板块（`HeroSection`、`FaqSection`、`ContactSection`、`StatsBand`、`BlogGrid`、`ComparisonTable`、`ChangelogFeed`、`LogoMarquee`），还有应用外壳、认证与设置（`DocsSidebar`、`InboxSidebar`、`SelectionToolbar`、`TwoFactorSetup`、`ImportWizard`）。`Sidebar` 新增 `ExpandedWidth`、`SelectionChanged` 和项可见性；`PageHeader` 新增 `IsHeaderOnly`、`Size` 和 `IsTitleBar`；`CommandPalette` 可以列出应用提供的结果（`IsFilteringEnabled`）；`SettingsPage.SelectedValue`、`SettingsSection.BadgeTone`、`SettingsRow.Details` 和 `Leading`。
- **`TKCode.Arc.Special`**：新的分组，其设计独立于各组件的名称：玻璃效果（`GlassCard`、`GlassMenu`、`GlassSegmented`、`GlassTabBar`）、停靠与标签页（`MorphNav`、`LiquidTabBar`、`OrbitMenu`、`ActionMorph`、`ShareSheet`、`ToolDock`）、图片（`ProductGallery`、`LightboxGallery`、`PhotoGrid`、`CoverFlow`）、数据与小组件（`BookingPill`、`ActivityRings`、`TimeDial`、`DateReel`、`KeycapKeyboard`）、输入与发布（`EmojiPicker`、`ConfirmPopover`、`UndoToast`、`MegaMenuMorph`、`TocProgress`、`ShareAccess`）、讲解类（`DnsResolution`、`ModelTraining` 和 `BranchGraph`），以及趣味与光标类（`SandText`、`TypewriterTerminal`、`PrizeWheel`、`MagnifyDock`、`ImageTrail`）。
- **`TKCode.Arc.AdvancedCharts`**：`WindRoseChart`。
- **`TKCode.Arc.Mobile`**：`ListCell`、`ListItem.Leading`、`Picker`、`RadioCards`、`ActionSheetItem.IsChecked`、`Page.InheritedSafeArea`。
- **NuGet 上的视频包**：`TKCode.Arc.Video`、`.Video.Native` 和 `.Video.Browser`（`VideoPlayer` 和 `VideoSurface` 基于 Media Foundation、AVFoundation 或 GStreamer，WebAssembly 中则使用浏览器的 video 元素）。
- **图库**（现为独立仓库，[AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)）：每个新组件都提供英文、简体中文和繁體中文的文档与演示。

### 变更

- **项类与选择事件遵循统一约定**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)、[#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)）：`Sidebar`、`DocsSidebar`、`InboxSidebar`、`SiteHeader`、`Stepper`、`SegmentedControl`、`ToggleGroup`、`RadioGroup`、`RadioCards`、`BillingToggle`、`CommandPalette` 和 `SelectionToolbar` 的项类新增 `IsEnabled` 和 `IsVisible`；每个带选择状态的控件提供 `SelectionChanged`，“用户选择了它”则由 `ItemInvoked` 表示。已发布的成员今后不会再被一次性移除或重命名；它会保留为 `[Obsolete]`，并且仅在新的主版本中、在两个稳定版本之后才会删除。
- **性能**：`GhostMascot`、`CubeMascot`、`AiMascot`、`LiquidTabBar`、`AiSpark` 和 `RadarChart` 每帧的内存分配大幅减少，外观保持不变。
- **图库迁移至独立仓库**；各包保持不变。

### 修复

- **在 NativeAOT 下**，`Sidebar` 不再产生裁剪警告（新增 `LabelMemberBinding`、`KeyMemberBinding`、`IconMemberBinding`、`BadgeMemberBinding`、`IsEnabledMemberBinding`、`ChildrenMemberBinding`）。
- **布局**：`Combobox` 的高度重新与其触发器一致；没有标签和读数的 `Slider` 与 `ElasticSlider` 不再保留空的标题行；`TextFilterBox` 和 `NumberFilterBox` 不再重叠；头像状态点与 `InlineEdit` 多行保留区使用其文档中规定的尺寸；`Gauge` 的数字保持在小圆环之内；`Table` 在窄屏手机布局下或源变化后未进行布局时不再抛出异常；来自 `ItemsSource` 的 `SettingsGroup` 行不再有多余的细线；使用 `ListItem` 模板的 `ListGroup` 不再将行包裹两次。
- **弹出层与覆盖层**：`Dialog`、`Drawer`、`BottomSheet` 和 `Tooltip` 在圆角下方不再显示深色方角；`MegaMenuMorph` 在指针停留于触发器上时不再反复打开和关闭；模态框的内容在逻辑树中只出现一次；`OrbitMenu` 只打开一次。
- **动效**：加载指示器和旋转器在减弱动效下不再冻结。
- **绑定**：带有自定义 `SelectedValueBinding` 的 `ToggleGroup` 现在会报告绑定的值。
- **Windows**：`ArcWindow` 绘制顶部边缘；图库应用在 Windows 10 21H2 之前的版本上重新可以启动。

### 弃用

不移除任何内容。以下每一项仍可继续使用，均标记为 `[Obsolete]`，并至少保留两个稳定版本；只能在新的主版本中删除。

- **`SegmentedOption`、`ToggleGroupOption`、`RadioOption` 和 `RadioCardOption` 上的 `IsDisabled` 与 `IsDisabledProperty`**：请改用 `IsEnabled`，两者含义相反（`IsDisabled="True"` 改为 `IsEnabled="False"`）。两者保持同步。
- **`CommandPalette`、`CommandPaletteDialog`、`ExpandingSearch` 和 `AiCommandPalette` 上的 `ItemSelected` 与 `ItemSelectedEvent`**：请改用 `ItemInvoked`；两者都会触发，因此仍使用旧名称的处理程序继续被调用。
- **`ToolDock.ItemChosen` 与 `ItemChosenEvent`**（在 preview.5 中新增，从未出现在稳定版本中）：请改用 `ItemInvoked`。

### 已知限制

- `TKCode.Arc.Mobile` 目前在桌面端的手机外框中预览，尚未在 Android 或 iOS 设备上完成验证。
- `PdfViewer`：若文档未嵌入中文、日文或韩文字体，则显示依赖机器上的字体；不支持触摸拖动选择；纯文本网址仅在使用 PDFium 时可作为链接；Liberation 字体未包含在浏览器包中。

## 1.1.0-preview.7（2026-11-13）

新增控件：`Form` 和 `FormItem`，并为 Arc 字段的值属性提供数据验证（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）、`RadialMenu`（[#82](https://github.com/AIDotNet/TKCode.Arc/issues/82)）、`OnScreenKeyboard`（[#73](https://github.com/AIDotNet/TKCode.Arc/issues/73)）和 `WindRoseChart`（[#65](https://github.com/AIDotNet/TKCode.Arc/issues/65)）。Arc Mobile 新增 `ListCell`、`ListItem.Leading`、`Picker`、`RadioCards`，以及让页面底部安全区域保持空出的 sheet（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)）。项类获得 `IsEnabled` 和 `IsVisible`，带选中状态的控件获得 `SelectionChanged`，而 `Size="Small"` 的 `Combobox` 高度重新回到 36（[#121](https://github.com/AIDotNet/TKCode.Arc/issues/121)）。没有任何内容被移除：改名的成员保留为 `[Obsolete]` 别名（见“弃用”）。Arc Mobile 有一项行为变更：页面中的 sheet 现在会保留页面的底部内边距，除非设置了 `SafeAreaBottom`（见“变更”）。使用 `--version 1.1.0-preview.7`（或 `--prerelease`）安装。

项类与选择事件采用同一约定（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)），从 `Sidebar`（[#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)）开始。从今往后，已发布的成员不会在一步之内被移除或改名：旧成员保留为 `[Obsolete]`，转发到新成员，并在此列出其迁移方式；只有在新的主版本中、且至少经过两个稳定版本之后才会删除。

### 新增

- **`Sidebar.SelectionChanged`**（[#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)，`TKCode.Arc.Blocks`）：路由事件，每当 `SelectedItem` 发生变化时引发，无论是选择了某个页面、在代码中或通过绑定设置了 `SelectedItem` 或 `SelectedKey`，还是清除了选择。`SidebarSelectionChangedEventArgs` 携带 `OldItem`、`NewItem`、`OldKey` 和 `NewKey`。选择已经选中的页面时，与以前一样只引发 `ItemInvoked`。
- **`SidebarItem.IsVisible` 和 `SidebarSection.IsVisible`**（[#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)，`TKCode.Arc.Blocks`）：隐藏的页面（或分区）不占用空间，不再参与方向键、键入查找、筛选和侧栏菜单；隐藏的父级会隐藏其页面。页面保留在集合中，若它是当前选中的页面，则仍保持选中；只是不绘制选中块。对于数据绑定的页面，`IsVisibleMember` 和 `IsVisibleMemberBinding` 与 `IsEnabledMember` 一样读取数据成员。默认值（`true`）不产生任何变化。
- **导航和选项控件的项类上的 `IsEnabled` 和 `IsVisible`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：`DocsSidebarPage`、`InboxSidebarFolder`、`InboxSidebarLabel`、`SiteHeaderItem`、`StepperStep`、`SegmentedOption`、`ToggleGroupOption`、`RadioOption`、`RadioCardOption` 和 `BillingToggleOption` 两者都获得；`DocsSidebarSection`、`CommandPaletteItem` 和 `SelectionToolbarAction` 获得 `IsVisible`（后两者原本已有 `IsEnabled`）。隐藏的项不占用空间，并会被方向键、键入查找、搜索和筛选跳过；禁用的项会变暗，并被方向键跳过。两者都会跟随之后的变化。当隐藏的选项恰好是选中项时，控件保持选中，只是不绘制指示器。`DocsSidebar.GetAdjacentPage` 会跳过隐藏和禁用的页面。在 `Stepper` 中，隐藏的步骤等同于不在列表中（`CurrentIndex` 只计算可见的步骤），禁用的已完成步骤不能被选择。两者的默认值（`true`）均不产生任何变化。
- **`SelectionChanged` 事件**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：`InboxSidebar`（`InboxSidebarSelectionChangedEventArgs`：`OldKey`、`NewKey`、`NewFolder`、`NewLabel`）、`DocsSidebar`（`DocsSidebarSelectionChangedEventArgs`：`OldKey`、`NewKey`、`NewPage`；在 `CurrentKey` 变化时引发）、`ToolDock`（`ToolDockSelectionChangedEventArgs`：`OldValue`、`NewValue`），以及 `CoverFlow`、`PhotoGrid` 和 `ProductGallery`（`PhotosSelectionChangedEventArgs`：`OldIndex`、`NewIndex`）。每个事件都会在选择变化时引发，无论变化是如何发生的；再次选择同一项时不会引发。`ItemInvoked` 仍然是“用户选择了它”的事件。
- **`ToolDock.ItemInvoked`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：`ItemChosen` 的新名称（见“弃用”）。
- **`WindRoseChart`**（[#65](https://github.com/AIDotNet/TKCode.Arc/issues/65)，`TKCode.Arc.AdvancedCharts`）：风玫瑰图。每个方向扇区是一个花瓣，按风速分档自静风圆圈向外堆叠，坐标轴为百分比（包含静风）或计数，最大值和步长可自动或固定。静风占比位于中心。8、16 或 32 个扇区会以当前语言显示罗盘标签（4 到 72 之间的任意数量都可用），并支持起始角度、顺时针或逆时针扇区以及自定义标签。各分档有各自的上限、标签和颜色，也可以使用随主题第一种图表颜色变化、适应亮色和暗色的色阶；图例条目会高亮对应的分档。数据可以是 `WindRoseRow`（方向加各分档的值）、`WindRoseRecord`（方向、分档、值），或通过成员绑定得到的任意对象；`WindRoseBinning.Bin` 可将原始观测值（角度和风速）转换为行数据和静风计数。新数据会使每个条带弹性过渡到新长度；悬停和方向键会以工具提示和屏幕阅读器朗读的方式读取扇区，`ItemInvoked` 报告被选择的扇区，启用 `IsSelectionEnabled` 后，`SelectedIndex` 和 `SelectionChanged` 会随之变化。
- **移动端 `ListCell`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：`ListGroup` 中的一行，可容纳任意内容（文字、二维码、它自己的按钮），且不响应按下。它拥有 `ListItem` 的高度、内边距和分隔线，因此单元格与项可以在同一分组中混用；无论是内联编写，还是作为 `ItemTemplate` 的根，分组都会将其作为行使用。
- **移动端 `ListItem.Leading`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：标题之前的任意内容，例如头像。它与 `Icon` 共享第一列（两者同时设置时会替换它），因此 `Subtitle` 会留在它旁边，而不是移到它下方。新的 `ListItemToken` 令牌：`LeadingMargin`，以及头像尺寸 `AvatarSizeSM` / `MD` / `LG` / `XL` / `2XL`（32 / 40 / 48 / 64 / 88），可用作 `{arcm:ListItemTokenResource AvatarSizeXL}`。
- **移动端 `Picker`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：一个列表行，在末尾显示当前值（或 `PlaceholderText`），点击后打开一个包含各个选项的操作表，并勾选当前选项。支持 `ItemsSource` 或内联 `Items`、双向的 `SelectedItem` 和 `SelectedIndex`、用于文字的 `DisplayMemberBinding` 或 `ItemTemplate`，以及 `SheetTitle`、`SheetMessage`、`CancelText` 和 `IsOpen`；每次变化都会引发 `SelectionChanged`（`PickerSelectionChangedEventArgs`），选择某一行时引发 `ItemInvoked`。它在所在页面上方打开，无需在页面中添加任何内容；按下 Enter 或空格键即可打开。
- **移动端 `ActionSheetItem.IsChecked`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：在代表当前选项的行末尾显示勾选标记（`:checked`），文字仍保持居中。新增 `ActionSheetItemToken` 令牌 `CheckExtent` 和 `CheckedContentMargin`。
- **移动端 `RadioCards`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：由可选择的卡片组成的网格（`RadioCard`，由带有 `Value`、`Label`、`Description`、`Icon`、`IsEnabled` 和 `IsVisible` 的 `RadioCardOption` 生成，或由 `ItemsSource` 生成），按 `Columns` 等宽排列。一个圆环会平滑滑动到选中的卡片，其单选圆点以弹性动画弹入；按下时卡片会变暗（在完整动效下还会缩放），没有悬停状态。`ShowIndicator="False"` 可在紧凑的色块中不显示圆环。整个网格只有一个 Tab 停靠点，方向键在网格中移动。令牌标识为 `MobileRadioCards` 和 `MobileRadioCard`。
- **`Page.InheritedSafeArea`**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：页面将其 `SafeArea` 作为可继承的附加属性向下传递（用 `Page.GetInheritedSafeArea` 读取）；在 `Overlay` 中它就是页面的安全区域，在页眉、内容和页脚中为零，因为这些部分页面已经做了内缩。`Sheet.EffectiveSafeAreaBottom` 是 sheet 在其内容下方保留的空间。
- **`Form` 和 `FormItem`**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)，`TKCode.Arc`，新的 `Forms/` 文件夹）：轻量的表单作用域。校验规则仍保留在视图模型中（`INotifyDataErrorInfo`，例如 CommunityToolkit.Mvvm 的 `ObservableValidator`）；表单通过 Avalonia 的 `DataValidationErrors` 收集绑定报告的错误（不使用反射，支持 AOT 和裁剪），并决定错误何时以及在哪里显示。`FormItem`（即 `Field`）在进入逻辑树时加入最近的表单，因此 `ItemsControl` 模板中的项无需注册；它会绘制带必填星号或“可选”标记的标签（`IsRequired`、`RequiredIndicator`）、说明文字、正在验证时的“正在检查…”行（`IsValidating`），以及第一条错误（`Errors` 保存全部错误；显式设置的 `ErrorMessage`，例如服务器错误，优先显示并立即出现）。在表单、分区或项上设置的可继承附加属性有：`LabelPlacement`（Top，或在通过 `Grid.IsSharedSizeScope` 对齐的列中使用 Left）、`LabelWidth`、`ErrorTrigger`（Change、Blur（默认）或 Submit）、`ErrorPlacement`（Inline、Tooltip 或 None）、`RequiredIndicator` 和 `IsReadOnly`。`SubmitAsync()` 会显示所有错误，运行 `ValidateCommand`，等待正在进行的异步检查，然后引发 `SubmitFailed`（`FormSubmitFailedEventArgs`：`InvalidItems`、`FirstInvalidItem`、`FormErrors`、`SuppressFocus`），并按文档顺序滚动到第一个无效项并使其获得焦点；或者引发 `Submitted` 并运行 `SubmitCommand`。另有 `Validate()`、`ValidateAsync()`、`ResetFields()`（`ResetCommand`、`FieldsReset`）、`ClearValidation()`（即问题中的 `ClearValidate()`）、`FocusFirstError()`、`GetInvalidItems()`，以及只读的 `HasErrors`、`ErrorCount`、`IsValidating` 和 `IsSubmitAttempted`；可选的 `ErrorSource`（视图模型的 `HasErrors` 覆盖未挂载的字段，其实体级错误位于 `FormErrors` 中）；表单和项上的 `IsValidationEnabled`（禁用、隐藏和只读的项同样会被跳过）；以及用于按钮的 `arc:Form.Action="Submit"` / `"Reset"`（配合 `IsDefault="True"` 时按 Enter 即提交）。项内的 Arc 字段将标签行和错误行交给表单处理，仅在表单显示错误时变红。提交失败时会播报一条汇总（“2 个字段需要处理”），而不是逐条播报每个错误；这些文字已本地化（en-US、zh-CN、zh-TW）。令牌为 `FormToken` 和 `FormItemToken`。
- **Arc 字段值属性上的数据验证**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）：视图模型中绑定值的错误现在会传递到控件，与 `Text` 和 `SelectedItem` 原本的行为一致，因此这些控件可以在 `Form` 中使用。涉及：`Checkbox` 和 `Switch`（`IsChecked`）；`NumberField`、`MoneyInput` 和 `PhoneInput`（`Value`）以及 `DatePicker`（`SelectedDate`），它们像 `Text` 的错误一样在各自的错误行中显示错误；`TimePicker`（`SelectedTime`）、`DateRangePicker`（`SelectedRange`）、`ColorPicker`（`Color`）和 `TagInput`（`Value`），它们在错误行中显示错误，并提供只读的 `EffectiveErrorMessage`（显式设置的 `ErrorMessage`，否则为验证消息）；`Select`、`Combobox`、`MorphSelect`、`MultiSelect`、`RadioGroup`、`RadioCards`、`SegmentedControl`、`ChipGroup` 和 `ToggleGroup`（`SelectedValue`、`SelectedIndex`，以及 `MultiSelect` 和 `ChipGroup` 上的 `SelectedItems`）；`Cascader`（`SelectedItem`、`SelectedValue`）、`TreeSelect`（`SelectedItem`、`SelectedValue`、`SelectedValues`）、`Slider`（`Value`、`LowerValue`、`UpperValue`）、`Rating`、`ScrubInput` 和 `ShortcutRecorder`（`Value`），以及 `EnumSelector`（`SelectedEnum`）。与 Avalonia 一样，一个控件只保留一组错误：当绑定了两个经过验证的属性时，最后报告的错误生效。
- **派生字段的 `Field` 钩子**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）：受保护的 `GetLabelTarget()`（标签所指向并获得焦点的控件）、`GetAutomationErrorText()`、`UpdateContentAutomation()` 和 `LabelElement`，供 `FormItem` 使用。
- **`RadialMenu`**（[#82](https://github.com/AIDotNet/TKCode.Arc/issues/82)，`TKCode.Arc`）：由 `RadialMenuItem` 命令组成的饼状菜单（`Header`、`Icon`、`Command`、`CommandParameter`、`IsEnabled`、`IsVisible`），可呈整圆或扇形（`StartAngle`、`SweepAngle`、`InnerRadius`、`OuterRadius`、`SectorGap`）。用 `arc:RadialMenu.Menu` 可将其附加到任何控件上：默认情况下，右键按下或按住不放会在指针处打开它（`Trigger`：`RightPress`、`Hold`、`Click`），而 ContextMenu 键或 Shift+F10 会在控件上打开它。可以点击某一项，也可以保持按住并朝某一项移动后松开（方向决定选择，即使超出圆环也有效；在中心松开则取消），或者使用方向键、Tab、字母键和 Enter。`ItemInvoked`、每个项的命令以及 `ItemInvokedCommand` 都会报告所做的选择；`SelectedItem`（双向，并配合 `SelectionChanged`）是高亮的项，中心处会显示其名称。`ItemsSource`、`ItemTemplate` 和 `TextSelector` 支持 MVVM；`IsOpen`、`PlacementTarget`、`Placement`、`Open`、`OpenAt` 和 `Close` 可在代码中打开它。菜单靠近窗口边缘时，圆环会移动以保持完整。图库的 Extras 分组中有对应的文档页。
- **`OnScreenKeyboard`**（[#73](https://github.com/AIDotNet/TKCode.Arc/issues/73)，`TKCode.Arc`，Extras › Content）：适用于自助终端、触控面板和没有实体键盘的 HMI 的触摸键盘。`Preset` 可选择 QWERTY（字母、数字与符号页，以及第二个符号页，双击可开启大写锁定的 Shift）、带有当地小数点符号的数字键盘（`Numeric`、`SignedNumeric`），或 PIN 键盘（`Digits`）；`Layout` 接受你自己的 `OnScreenKeyboardLayout`，由页、行和 `OnScreenKeyboardKey` 组成，因此其他语言和特殊键盘都以数据形式提供。按键会输入到窗口中具有焦点的文本输入控件（Arc 的 `Input`、`Textarea`、`NumberField`，Avalonia 的 `TextBox` 等）或 `Target` 中，通过 Avalonia 的文本输入事件进行（插入符和选区均受尊重）；对于 Backspace、Enter、Tab 和方向键，则作为按键事件发送。按键从不获得焦点。按住 Backspace 和方向键时会重复（`RepeatDelay`、`RepeatInterval`、`TimeProvider`）。每个按键都会引发 `ItemInvoked`，可在处理程序中接管按键（例如 PIN 显示或清除键）。附加属性 `OnScreenKeyboard.Popup` / `PopupLayout` 会在字段获得焦点时在其下方打开键盘。

### 变更

- **移动端 `Sheet` 和 `ActionSheet` 自行保持页面底部安全区域空出**（[#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)，`TKCode.Arc.Mobile`）：位于 `Page.Overlay` 中且未设置 `SafeAreaBottom` 的 sheet，现在会在其内容下方保留页面 `SafeArea` 的底部空间，因此不再需要将 `SafeAreaBottom` 绑定到页面上。已设置的 `SafeAreaBottom`（数值、样式或绑定）仍然优先；若要保留旧布局，请将其设为 `0`。安全区域为零时（桌面端、测试），不产生任何变化。
- **验证错误现在会将 `Checkbox` 和 `TimePicker` 标记为无效**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）：当 `IsChecked` 绑定报告错误时，`Checkbox.IsInvalid` 也为 true（方框显示危险色边框）；当 `SelectedTime` 绑定报告错误时，`TimePicker.IsInvalid` 为 true。`TagInput.IsInvalid` 同样跟随其 `Value` 绑定。没有绑定错误时不产生任何变化。在 `FormItem` 内，只有当项显示其错误时，字段才会变为无效。
- **`Form.IsReadOnly` 会传递给只读编辑器**（[#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)）：当祖先元素设置 `arc:Form.IsReadOnly="True"` 时，Arc 文本字段、`Cascader`、`TreeSelect`、`Rating`、`TokenTextEditor` 和 `RichTextEditor` 的 `IsReadOnly` 为 true。它们自身的默认值（`false`）保持不变。

### 修复

- **`Combobox` 的高度重新与其触发器一致**（[#121](https://github.com/AIDotNet/TKCode.Arc/issues/121)）：其弹出层位于模板的 StackPanel 中，而 StackPanel 的间距在边框下方增加了 8px，因此 `Size="Small"` 的 Combobox 高 44 而非 36，并且比旁边的 `Size="Small"` 按钮高 4px。现在可以去掉 `Height="36"` 这一变通写法。
- **没有标签也没有读数的 `ElasticSlider` 不再保留其标题行**（是 [#101](https://github.com/AIDotNet/TKCode.Arc/issues/101) 的后续修复）：空标题及其下方 8px 的间距会把控件行向下推。当 `IsValueVisible="False"` 且没有 `Label` 时，两者都会退出布局（`:headerless`）。

### 弃用

没有任何内容被移除。以下每一项都仍可使用，标记为 `[Obsolete]`，并至少保留两个稳定版本；只有在新的主版本中才能删除。

- **`SegmentedOption`、`ToggleGroupOption`、`RadioOption` 和 `RadioCardOption` 上的 `IsDisabled` 与 `IsDisabledProperty`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：请改用 `IsEnabled`，它与之相反（`IsDisabled="True"` 对应 `IsEnabled="False"`）。两者在两个方向上保持同步，因此无论 XAML、绑定还是代码使用哪个名称，行为都相同。控件和图库现在使用 `IsEnabled`。
- **`ToolDock.ItemChosen` 和 `ItemChosenEvent`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：请改用 `ItemInvoked`。两者在每次选择时都会引发，因此旧名称的处理程序仍会被调用。
- **`CommandPalette`、`CommandPaletteDialog`、`ExpandingSearch` 和 `AiCommandPalette` 上的 `ItemSelected` 与 `ItemSelectedEvent`**（[#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)）：请改用 `ItemInvoked`，它在相同的选择时引发（事件参数类型名称保持不变）。两者都会引发，因此旧名称的处理程序仍会被调用；在 XAML 中，`ItemSelected="OnPicked"` 改为 `ItemInvoked="OnPicked"`。项目模板（`ArcAdminApp`、`ArcDevtoolApp`）和图库现在使用 `ItemInvoked`。

## 1.1.0-preview.6（2026-11-13）

自 1.1.0-preview.4 以来的第一个已发布版本。1.1.0-preview.5 已准备好但从未推送到 NuGet，因此本版本也包含下面 1.1.0-preview.5 列出的全部内容。本版本的新内容：`ImportWizard` 区块（四步 CSV 导入，包括列匹配、行内修复和分批导入）、`Combobox`、`MultiSelect`、`TreeSelect` 和 `Cascader` 上的 `Size`、悬停弹出框与 `ButtonVariant.Text`、可调尺寸的滑块手柄和轨道，以及没有标题行的滑块。图库和文档站点现在位于它们自己的仓库 [AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery) 中。相对 1.1.0-preview.5 没有破坏性变更。安装时使用 `--version 1.1.0-preview.6`（或 `--prerelease`）。

### 新增

- **`ImportWizard`**（`TKCode.Arc.Blocks`，Blocks › Developer）：集中在一张卡片中的四步 CSV 导入。拖入或选择文件并预览，将其列与你的字段匹配（每个猜测都带置信度），修复或清理有问题的单元格（计数同时递减），然后分批导入有效行并阅读汇总。字段以 `ImportTarget` 描述（表头名称、同义词、验证器、安全修复、值嗅探器），通过 `ImportBatchAction` 发送批次并读取 `Completed`；没有动作时导入为模拟。它以 Arc 的 Pro 导入向导为设计参考构建（ADR 0045），代码、文案和示例数据均为我们自己的。
- **`Popover.TriggerMode`、`OpenDelay`、`CloseDelay` 和 `HasShadow`**（[#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)）：`TriggerMode="Hover"` 在指针于触发器上停留 `OpenDelay`（100 ms）后打开弹出框，并在指针离开触发器和弹出框达 `CloseDelay`（140 ms）后关闭。悬停不会获取焦点；触发器上的 `Enter` / `Space` 为键盘打开弹出框并把焦点移入，触摸轻点则切换开关。`Manual` 忽略触发器（`IsOpen` / `ShowAt`）。`HasShadow="False"` 去掉弹出层的浮动阴影；此前当 `PopoverSurface` 被样式设为透明时，该阴影仍会在其周围可见。默认值（`Click`，阴影开启）不变。新增枚举 `PopoverTriggerMode`。
- **`ButtonVariant.Text`**（[#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)）：只包含内容的按钮，没有填充、边框、内边距或最小高度（`Size` 不适用）。静止时为次要文字色，悬停时为前景色，按下时变暗，禁用时变淡。用于仅图标或仅文字的操作，此时 `Ghost` 仍会增加悬停填充和内边距。
- **`Slider`、`ElasticSlider` 和 `RangeHistogramSlider` 上的 `ThumbDiameter` 与 `TrackThickness`**（[#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)）：可以通过控件或样式设置单个滑块的手柄和轨道尺寸。主题仍从控件的令牌填充默认值；此前该值作为本地值设在模板的导轨上，任何样式都无法覆盖。
- **`Combobox`、`MultiSelect`、`TreeSelect` 和 `Cascader` 上的 `Size`**（[#115](https://github.com/AIDotNet/TKCode.Arc/issues/115)）：与 `Select`、`Input` 和 `DatePicker` 相同的 `ControlSize`（Small 36、Medium 44 为默认值、Large 50）。它们的触发器高度原先固定为 44，因此一排设置了 `Height="36"` 的字段会溢出其槽位，文字比相邻的 `TextBlock` 低约 4px。要获得 36px 的行，请使用 `Size="Small"` 而不是 `Height`。现有布局不变（默认仍为 Medium）。

### 变更

- **图库迁移到 [AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)**：文档站点、演示、截图、桌面和浏览器宿主、`tools/docshots` 以及通过演示进行的测试都已离开本仓库。包本身不变。图库基于紧邻其旁的本仓库检出构建（`ArcRoot`），其发布版本带有相同的版本标签。

### 修复

- **没有标签也没有读数的 `Slider` 不再保留标题行**（[#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)）：当 `IsValueVisible="False"` 且没有 `Label` 时，空的标题仍会在控件行上方占用其行高，使滑块偏离工具栏或表格单元格的垂直中心。现在该行退出布局（`:headerless`），滑块与其控件行一样高。

## 1.1.0-preview.5（2026-11-12）

`TKCode.Arc.Special` 的“停靠与标签页”分组被重建（`OrbitMenu`、`LiquidTabBar`、`ShareSheet`、`ActionMorph` 和 `MorphNav` 的 API 有变化，迁移说明见下文；`ToolDock` 是新增的），`AvatarUpload` 移入编辑器分组，应用反馈（#107–#112）带来了 `WindowCaptionButtons`、设置页选项、内容与媒体令牌，以及 `WaterfallPanel` 和 `TilePanel` 的自动尺寸。相对 1.1.0-preview.4 的破坏性变更仅出现在这五个 Special 控件中。该版本没有发布到 NuGet，其中的变更首次随 1.1.0-preview.6 发布。

### 新增

- **`Drawer` 全屏、自定义标题、抓手与尺寸**（[#116](https://github.com/AIDotNet/TKCode.Arc/issues/116)）：`IsFullScreen` 沿面板的轴向铺满窗口，并去掉圆角、细边线和间距；`ShowHeader` 隐藏整个标题栏，`HeaderContent` 用你自己的内容替换标题行；`ShowGrabber` 显示或隐藏抓手（默认 `null`：仅底部抽屉）；`PanelCornerRadius` 覆盖主题圆角（`0` 为直角）；`PanelSize`、`PanelMaxHeight` 和 `PanelHeight` 直接在抽屉上设置尺寸。默认值不变。标题栏被隐藏或替换后，默认的关闭按钮也会消失，因此请为用户提供另一种关闭方式。
- **`WaterfallPanel` 和 `TilePanel` 自行排布同一模板的条目**（[#112](https://github.com/AIDotNet/TKCode.Arc/issues/112)，源自 [#86](https://github.com/AIDotNet/TKCode.Arc/issues/86)）：`WaterfallPanel.ItemSizing="Varied"` 让每个子项获得一个高度（以行数计的宽度），范围在 `MinItemSize` 与 `MaxItemSize` 之间，而不是测量其内容，因此用同一模板生成的卡片仍能组成瀑布墙；未设置的边界跟随列宽。`TilePanel.IsAutoSpan` 让未设置跨度的子项取 1×1、1×2、2×1 或 2×2，放在第一个空格并使较大的瓦片保持分开；设置 `IsAutoFill` 和 `Rows` 时，自动瓦片会铺满整个 `Columns` × `Rows` 网格。两个面板的尺寸都由子项的索引和新属性 `Seed` 决定，布局时从不使用随机值：相同的条目、种子和网格总得到相同的结果，调整大小也不会重新打乱。默认值（`Content` 尺寸、关闭自动跨度）保持现有布局不变。
- **`InlineEdit.ReserveActionSpace`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`False` 去掉单行在文本后为保存和取消按钮保留的 66 px，使输入框紧贴文本，标签或徽章可以跟在名称后面。静止时框外不绘制任何东西（没有铅笔提示、保存中的旋转指示或结果标记）；编辑时按钮覆盖其后的内容，控件绘制在同一面板中其后面兄弟的上方。编辑时不会再恢复这段保留空间，因此按钮出现时文本和标签都不会跳动。多行输入框保留 38 px。默认值（`True`）不变。
- **内容宽度与媒体令牌**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`ContentMaxWidthSM` / `MD` / `LG` / `XL`（640 / 760 / 880 / 1120）限制页面的内容栏（阅读栏或单个表单、设置页、文档页、全宽分区），`MediaSizeSM` / `MD` / `LG` / `XL`（64 / 128 / 192 / 256）设置方形媒体的尺寸（行内缩略图、卡片预览、二维码或封面图、大图预览）。用法为 `{arc:ArcDesignTokenResource ContentMaxWidthMD}`，覆盖方式与其他 ArcDesign 令牌相同。它们追加在 `ArcDesignTokenKind` 末尾，因此现有成员的编号不变。
- **`AvatarSize.LargePlus`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：64 px 的头像，介于 `Large`（48）和 `XLarge`（88）之间，带 `TypeLG` 首字母，状态点为 13 px，距角落向内 2 px。它追加在枚举末尾，因此现有成员的值不变；`AvatarGroup` 将其绘制为 `Large`。
- **`SettingsSection.BadgeTone`**（[#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)，`TKCode.Arc.Blocks`）：用 `BadgeTone` 为分区的导航徽章着色（“需要注意”用 `Warning`，检查失败用 `Danger`）。默认值 `Neutral` 保持现有外观。
- **`SettingsRow.Details` 和 `SettingsRow.Leading`**（[#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)，`TKCode.Arc.Blocks`）：`Details` 接受描述下方的任意内容，例如状态行、错误或一排标签（文字小且偏淡）。`Leading` 接受任意内容以替代图标块，例如 `Avatar`；它保持自己的尺寸，`LabelWidth` 也包含它。`Icon` 不变。
- **`SettingsPage.SelectedValue`**（[#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)，`TKCode.Arc.Blocks`）：新增的 `SettingsSection.Value` 标识一个分区（枚举成员或路由键），页面的双向 `SelectedValue` 即被选分区的 `Value`，因此显示的分区可以绑定到视图模型属性。设置 `SelectedValue` 会选中匹配的分区。没有 `Value` 的分区仍像以前一样报告自身；`SelectedValueBinding` 可用其他方式读取该值。
- **`RadioGroup`、`RadioCards` 和 `ToggleGroup` 的公共条目容器**（[#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)）：`RadioGroupItem`、`RadioCard` 和 `ToggleGroupItem`（以及它们的基类 `TogglesItem`，该类仅供库内派生）现为公共类型。数据绑定的条目与 Avalonia 的 `ListBoxItem` 行为相同：`arc|RadioGroupItem` 上的样式或分组的 `ItemContainerTheme` 可以绑定条目的 `Description`、`Icon`、`Meta`、`IsEnabled` 和 `AutomationProperties.Name`，因此条目不必是 `RadioOption` 或 `ToggleGroupOption` 也能获得这些功能。每个容器都有自己的令牌（`RadioGroupItem.MinRowHeight`、`RadioCard.GlyphSize`，以及 `ToggleGroupItem.PressScale`、`PressDownDuration` 和 `PressUpDuration`，用于原本固定的按下效果）；默认值保持现有外观，现有的 `RadioGroup`、`RadioCards` 和 `ToggleGroup` 令牌不变。
- **`WindowCaptionButtons`**（[#107](https://github.com/AIDotNet/TKCode.Arc/issues/107)）：最小化、最大化/还原和关闭，作为独立的控件，用于内容延伸到顶部的窗口（即 `IsTitleBarVisible="False"` 的 `ArcWindow`）。可以放在你自己的标题栏任意位置：它们操作所在的窗口，窗口最大化时显示还原，跟随 `CanResize`、`CanMaximize` 和 `CanMinimize`，在操作窗口时携带系统角色（Windows 11 上的贴靠布局），并保留本地化的提示文字。`ShowMinimizeButton`、`ShowMaximizeButton` 和 `ShowCloseButton` 隐藏某个按钮，`IsPreview` 只绘制按钮而不操作窗口。`TitleBar` 现在用此控件绘制其标题栏按钮，并在 `CaptionButtons` 为 `System` 或 `None` 时放弃这些角色，使窗口只保留一套按钮。
- **`PageHeader.IsTitleBar`**（[#107](https://github.com/AIDotNet/TKCode.Arc/issues/107)，`TKCode.Arc.Blocks`）：`True` 让页头（而非正文）成为窗口的标题栏：拖动其空白部分、标题或说明会移动窗口，双击会最大化它；面包屑、紧凑标题、操作、元信息行和标签页仍保持各自的点击。在 Windows 上，页头即系统标题栏，这些部分属于用户内容。`False`（默认）不改变任何东西。
- **应用中的 `ArcOverlayHost`**（[#107](https://github.com/AIDotNet/TKCode.Arc/issues/107)，`TKCode.Arc.Core`）：文档不再说应用不需要它。把应用内容放进一个宿主，标题栏放在它旁边，从内容打开的对话框、抽屉或面板只覆盖宿主，永远不覆盖标题栏及其窗口控制按钮（见窗口标题栏按钮页面）。
- **`AvatarUpload` 通过文件的开头字节检查文件，并保存编码后的图片**：所选、拖入或加载的文件，其类型先依据开头字节判定，再看文件名（把 PDF 改名为 `.png` 会被拒绝，名称奇怪的照片则不会），且在大小检查之后进行；即使流无法提供长度，读取也会在 `MaxFileSize` 处停止。新增的 `Accept` 收窄类型（MIME 类型、`image/*` 或扩展名），选择器随之过滤；`LoadAsync(byte[], name)` 接受粘贴的图片或相机拍摄结果。`AvatarUploadRequest` 新增 `Bytes`、`ContentType`、`SuggestedFileName` 和 `OpenStream()`：保存的正方形图片由新的 `OutputFormat` 编码（`Auto` 对 PNG 保持 PNG，对未知类型的图片也按 PNG 处理，对其他图片保存为 JPEG；`Png`、`Jpeg`），`JpegQuality`（默认 92，JPEG 以白色为底）。没有图片时 `DisplayName` 显示首字母，`AllowRemove` 隐藏移除按钮，结果和以四分之一为单位的进度通过实时区域播报给屏幕阅读器，拖过取景区边缘时会有阻力并弹回（保存的裁剪永远不包含拉伸的部分）。默认值不变。文档新增了示例照片和失败情况两个示例。

- **`ToolDock`**（`TKCode.Arc.Special`，停靠与标签页）：用于画布式编辑器的浮动工具或模式停靠栏。选中的工具位于一层色调上，色调从上一个工具弹簧式地滑过来；名称和快捷键提示标签会滑到鼠标或键盘焦点所在的工具上（触摸时从不如此）；分组（`ToolDockItem.Items`）会在停靠栏外长出一个托盘，成员都在一条细线轮廓内；徽章的计数滚动变化，归零时消失；`CanReorder` 让人们通过拖动或 Alt+左/右键移动工具（`Reordered`）。`SelectedValue` 是双向的，`ItemChosen` 报告每次选择；停靠栏作为一个 Tab 键焦点位置，采用工具栏的键盘模型。

### 变更

- **`TilePanel.IsAutoFill` 也会从侧面和下方填补空洞**（[#112](https://github.com/AIDotNet/TKCode.Arc/issues/112)）：瓦片向右和向下生长后，每个仍为空的空洞都会交给周围的瓦片，因此右侧或下方的邻居也可以长过来填补它。瓦片仍然不会移动、重叠或缩小，跨度上限依然有效。
- **`AvatarUpload` 从 `TKCode.Arc.Special` 移到 `TKCode.Arc`**（编辑器分组，在图库中位于 `SignaturePad` 和 `FileDropzone` 之间）：命名空间、类及其 API 都不变，因此代码像以前一样编译，并且 `UseArcControls()` 现在会注册它（`UseArcSpecial()` 不再注册）。它的文档页从 Special › 输入 移到了 组件 › 编辑器。
- **图库中 Special › Navigation 改名为“停靠与标签页”**，其下列出 Share sheet、Action morph、Morph nav、Tool dock、Liquid tab bar 和 Orbit menu，`MagnifyDock` 也从 Playful 移入此处。源文件夹、命名空间和 slug 不变。
- **破坏性变更：`OrbitMenu` 变成按下—拖动—松开的菜单。** 按下触发按钮会打开圆弧；朝某个操作拖动并松开即触发它（指针离开按钮一点距离后，朝向某个操作就已足够），轻点则让圆弧保持打开，以便悬停和点击。一个透镜滑到目标下方，靠近指针的操作会被吸向它，按钮的标记从三个点变为叉号，操作执行后变为对勾；一个药丸形标签指出目标，指针远离所有操作时显示 `CancelText`，然后显示该操作的 `DoneText` 1.4 s，开启 `Announces` 时会向屏幕阅读器播报。新增：`Direction`、`Spread`、`CancelText`、`Announces`、`OrbitMenuAction.DoneText` 和 `Tone`（`OrbitMenuActionTone.Danger`）、`OrbitMenuActionEventArgs.Item`。迁移：`StartAngle` / `SweepAngle` 由 `Direction`（圆弧的中点）和 `Spread`（圆弧的宽度；旧默认值为 `Direction="-90" Spread="180"`）替代；`Glyph`、`ClosesOnInvoke` 和 `OrbitMenuAction.FocusRingBrush` 已移除（圆弧总会收起并确认，请处理 `ActionInvoked`；键盘焦点以透镜显示）；`Radius` 默认值为 104；触发按钮为 56 px，操作为 46 px；操作不再有 Tooltip。
- **破坏性变更：`LiquidTabBar` 用透镜选择。** 选中项是一个药丸，会滑到所选标签处，途中拉伸其宽度而不变形，并以反色绘制其覆盖的内容，因此轮廓图标会变为实心（用 `ActiveGlyph` 绘制另一种）；旧标签的文字立即消失，新标签的文字在透镜到达时才出现；透镜会向悬停的标签倾斜，并可被拖动或轻弹。新增：`Labels`（`Active`、`Always`、`None`）、`LensBackground`、`LensForeground`，以及 `LiquidTabBarItem` 上的 `Value`、`Label`、`Glyph`、`ActiveGlyph`、`Badge`（变化时其数字滚动）和 `BadgeLabel`。迁移：`Viscosity` 已移除；为每一项设置 `Glyph` 和 `Label`（没有图标的项是文字标签）；`SelectedValue` 报告项的 `Value`；鼠标在松开时选中；上/下键不再移动选择；若要保留强调色透镜，把 `LensBackground` / `LensForeground` 设为 `Accent` / `AccentForeground`；`ItemsPanel`、`Padding` 和 `CornerRadius` 不再使用。
- **破坏性变更：`ShareSheet` 从自己的按钮扩展为分享面板。** 同一个形状从按钮弹出，变为一个面板，包含项目标题、链接和“复制”、访问权限列表、带待处理、完成和失败状态的渠道按钮（`ChannelHandler`），以及最近联系人（其头像飞入“发送给”一行）；“发送”运行 `SendHandler`，失败时显示错误并保留面板原样，成功时收缩为带撤销的确认卡片。宽度不超过 520 px 时，面板从底部升起覆盖在变暗的页面上，向下拖动即可关闭（`SheetOnPhones`），`Align` 选择保持不动的那一边。迁移：触发器不再是 `Content`（请设置 `Label` 和 `Glyph`）；`ShowAt`、`Presentation`、`Subtitle`、`Actions`、`ActionInvoked`、`Shared`、`ClosesOnShare` 以及页眉和复制标签相关属性已移除（请改用 `Title`、`Labels`、带 `ChannelHandler` 的 `Channels`，以及 `SendHandler` 或 `Sent`）；`People` 持有 `ShareSheetPerson`；`LinkCopied` 传递 `ShareSheetLinkCopiedEventArgs`。
- **破坏性变更：`ActionMorph` 从按钮变为菜单、表单和勾选。** 56 px 的按钮先长成一个简短的菜单，列出可创建的内容（每行带描述和字母快捷键，高亮会滑动），然后变为所选操作的表单（单行或多行输入框、可选的选项，按 Enter 或 Ctrl/⌘+Enter 提交），最后收回成带绘制对勾的按钮；`ResetAfter`（1.6 s）之后加号返回。`SubmitHandler`（或 `Submitted`）负责保存，空提交会抖动，提交失败则保留草稿并显示错误，每个操作都会记住未发送的文字，`Corner` 决定表面的生长方式。迁移：把每个面板描述为 `Actions` 中的 `ActionMorphAction`（`Title`、`Placeholder`、`IsMultiline`、`Choices`、`SubmitLabel`、`SuccessLabel`、`EmptyHint`），而不是内容；`Glyph`、`Variant`、`CollapsesOnOutsidePress`、`ShowsCloseButton` 和 `ActionMorph.Closes` 已移除；控件在布局中占 56 × 56，并在其相邻控件上方绘制表面，因此应把它放在 `Panel` 中角落位置的最后。
- **破坏性变更：`MorphNav` 是网站导航栏。** 一个表面容纳品牌、带滑动高亮的项目、搜索和一个主要操作；带链接的项目会把导航栏扩展为其面板（链接分为一或两列，可选的功能区如 `MorphNavStory` 和页脚），相邻项目的面板从其一侧滑入，悬停 60 ms 后打开、180 ms 后关闭，搜索从导航栏本身打开（空查询时给出建议，最多六个排序结果），`IsCompact` 让导航栏更紧凑，当导航栏窄于 `CollapseBelow`（720 px）时，各项会折叠为一个菜单项。迁移：`MorphNavSection` 即 `MorphNavItem`（`Header` → `Label`，另加 `Value`）；`MorphNavLink.Text` / `Glyph` / `Tag` 即 `Label` / `Icon` / `Href`；`Title` / `Mark` 即 `BrandName` / `BrandMark`；`CurrentLink` 即 `Current`（项目的 `Value`）；`LinkInvoked` 即 `Navigate`（`MorphNavNavigateEventArgs`）；`IsOpen`、`Open()`、`Close()` 和 `Toggle()` 即 `Open(value)`、`ClosePanel()` 和 `OpenValue`；导航的 `Footer` 移到 `MorphNavItem.Footer`；`PanelWidth` 和 `CloseLabel` 已移除。

### 修复

- **头像状态点尺寸**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：状态点现在按文档所述跟随头像尺寸（`Small` 时为 8 px 加 1.5 px 的圆环，`Medium` 为 10 px，`Large` 为 12 px，`XLarge` 为 14 px），忙碌横条在每种尺寸下都横跨状态点。以前每个头像都绘制 10 px 的中号状态点：旧模板中的局部值遮住了尺寸样式。
- **`InlineEdit` 多行保留空间**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：多行输入框现在按文档为其堆叠的保存和取消按钮保留 38 px，而不是 66 px，因此其文字比之前晚 28 px 才换行。模板自身的内边距曾遮住了多行样式。
- **`OrbitMenu` 首次打开**：菜单第一次打开时，各操作会在圆弧上的位置短暂显示，然后落回触发按钮并再次展开；现在它们只从触发按钮弹出一次。

## 1.1.0-preview.4（2026-11-11）

来自迁移到 Arc 的应用的反馈（#102–#110）：`PageHeader`、`Dialog`、`CommandPalette`、`Avatar`、`EmptyState`、`InlineEdit`、`CodeBlock` 和 `Tooltip` 增加了新选项，并修复了 `Table`、`ToggleGroup`、`SettingsGroup`、Mobile `ListGroup`、模态覆盖层、`Gauge` 和 `ArcWindow` 的问题。与 1.1.0-preview.3 相比没有破坏性变更。安装时使用 `--version 1.1.0-preview.4`（或 `--prerelease`）。

### 新增

- **适合设置页和侧栏的 `PageHeader`**（[#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)，`TKCode.Arc.Blocks`）：`IsHeaderOnly="True"` 只显示页头，没有标签页、分隔线和滚动区，用作页面顶部的标题和操作栏；`Size="Small"` 是紧凑页头（`TypeXL` 标题，周围留白更小）；`PageHeaderAction.IsVisible="False"` 隐藏操作的按钮和菜单行，而不是让它们变淡。
- **`Dialog.ShowHeader`**（[#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)）：设为 `False` 时隐藏标题行（标题、说明、关闭按钮和分隔线），适合自带标题的对话框。`Title` 仍是无障碍名称。
- **由应用提供结果的 `CommandPalette`**（[#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)，`TKCode.Arc.Blocks`）：在面板或对话框上设置 `IsFilteringEnabled="False"`，会按原样列出 `ItemsSource`，适合自己筛选和排序结果的应用。`CommandPaletteDialog` 新增 `Query`（双向）和 `ActiveItem`，在对话框第一次打开前就能读取。从代码设置的查询会把光标放在末尾。
- **更多头像在线状态**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`AvatarStatus` 新增 `Busy`（危险色，圆点上带一条横杠）、`Away`（警告色）和 `Connecting`（以不透明度呼吸的空心圆环，关闭动效时静止）。每种状态都是头像无障碍名称的一部分。
- **`EmptyState.Size`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`Small` 是用于列表栏和卡片的紧凑空状态（32 px 图标块，上下各 16 px，间距更紧凑），在任何窗口宽度下都生效。
- **`InlineEdit.Labels`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：`InlineEditLabels` 对象可本地化屏幕阅读器听到的所有文字：“Saving …”和“… saved”播报、保存和取消按钮的名称以及帮助文字。英文默认值不变。
- **代码中的 diff 着色**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：语言为 `diff` 或 `patch` 时，`CodeBlock`、Markdown 代码围栏和富文本编辑器的代码块会把新增行显示为成功色、删除行显示为危险色，文件头和块头显示为次要文字颜色。之前这些行借用了数字色和字符串色。文档中说明了 `text` 和 `plaintext` 显示为纯文本。
- **`Tooltip.ShowOnDisabled`**（[#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)）：在禁用的控件上显示提示，例如说明按钮为何不能使用。禁用的控件收不到指针输入，因此提示改为跟踪指针是否位于控件范围内。之前 Tooltip 文档说这已经可以使用，实际上并不能。

### 修复

- **小尺寸的 `Gauge`**：数字现在随圆环缩放（最大尺寸时为 `Type3XL`），因此在小表盘上也不会超出圆环；位于圆环中心的是数字的墨迹而不是行框，因此数字不再偏上。
- **Windows 上 `ArcWindow` 的上边框**（[#102](https://github.com/AIDotNet/TKCode.Arc/issues/102)）：客户区延伸到标题栏时，DWM 不绘制窗口顶部的边框线，因此窗口在 Windows 上处于正常状态时会自己用 `Border` 颜色画出这条线（`:top-edge` 伪类）。四条边一致；用 `ArcWindow:top-edge /template/ Border#PART_Root` 上的样式可以去掉它。
- **未布局时更换数据源的 Table**（[#103](https://github.com/AIDotNet/TKCode.Arc/issues/103)）：`Table` 在隐藏或不在可视树上时更换了 `ItemsSource`，之后切换主题（例如页面重新显示时）不再抛出 `ArgumentOutOfRangeException`。行会等到下一次布局再读取新的数据源。
- **使用 `ListItem` 模板的 `ListGroup`**（[#104](https://github.com/AIDotNet/TKCode.Arc/issues/104)，`TKCode.Arc.Mobile`）：当 `ItemTemplate` 的根是 `arcm:ListItem` 时，这一行直接作为容器，不再套第二层，因此可以在模板中绑定 `Title`、`Subtitle`、`Command` 等行属性。
- **使用自定义 `SelectedValueBinding` 的 `ToggleGroup`**（[#105](https://github.com/AIDotNet/TKCode.Arc/issues/105)）：`SelectedValues`、`SelectedValue` 和 `ValueChanged` 事件报告的是绑定取出的值而不是项本身，双向绑定的 `SelectedValue` 在控件显示时也不再被覆盖。
- **由 `ItemsSource` 生成行的 `SettingsGroup`**（[#106](https://github.com/AIDotNet/TKCode.Arc/issues/106)，`TKCode.Arc.Blocks`）：第一行上方不再多一条细线，模板生成的行上设置的 `ColumnSpan` 在第一次布局时就生效。
- **逻辑树中的模态内容**（[#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)）：`Dialog`、`Drawer` 或 `BottomSheet` 的内容在 `GetLogicalDescendants()` 中只出现一次（位于覆盖层之下），不再出现两次。

## 1.1.0-preview.3（2026-11-10）

性能更新：应用可以限制持续循环重绘的频率。与 1.1.0-preview.2 相比没有破坏性变更。安装时使用 `--version 1.1.0-preview.3`（或 `--prerelease`）。

### 新增

- **`ArcMotion.MaxFrameRate`**（`TKCode.Arc.Core`）：可继承的附加属性，限制元素之下每个 `LiveLoop`（吉祥物、骨架屏脉冲、闪烁高光、实时指示点）每秒最多推进的次数。每次推进传入自上次以来经过的时间，因此动作速度不变，跳过的帧不绘制任何内容。默认值 0 与之前一样每帧推进。在始终显示的小窗口上设置它，例如 `arc:ArcMotion.MaxFrameRate="24"`，缓慢的装饰动效就不会再以显示器的全帧率重绘窗口。

## 1.1.0-preview.2（2026-11-10）

NativeAOT 修复：使用 `Sidebar` 的应用发布时不再出现裁剪警告。与 1.1.0-preview.1 相比没有破坏性变更。安装时使用 `--version 1.1.0-preview.2`（或 `--prerelease`）。

### 修复

- **NativeAOT 下的 `Sidebar`**（[#100](https://github.com/AIDotNet/TKCode.Arc/issues/100)）：应用使用 `Sidebar` 时，`TKCode.Arc.Blocks` 不再产生裁剪警告（IL2026 / IL3053）。新增的 `LabelMemberBinding`、`KeyMemberBinding`、`IconMemberBinding`、`BadgeMemberBinding`、`IsEnabledMemberBinding` 和 `ChildrenMemberBinding` 用编译绑定映射 `ItemsSource` 的数据，例如 `LabelMemberBinding="{Binding Title, DataType={x:Type local:MenuNode}}"`。字符串形式的 `*Member` 路径仍然可用，但走反射；裁剪和 NativeAOT 应用请改用 `*MemberBinding` 属性。

## 1.1.0-preview.1（2026-11-10）

1.1.0 的首个预览版：`TKCode.Arc` 新增控件，`TKCode.Arc.Special` 新增分组，新增 58 个区块，视频包发布到 NuGet，并且无需等待 Arc 新版即可在 Avalonia 12 内升级。与 1.0.0 相比没有破坏性变更。安装时使用 `--version 1.1.0-preview.1`（或 `--prerelease`）；本版本新增的 API 在 1.1.0 之前仍可能变化。

### 新增

- **视频发布到 NuGet**：发布 `TKCode.Arc.Video`、`TKCode.Arc.Video.Native` 和 `TKCode.Arc.Video.Browser`。`VideoPlayer` 和 `VideoSurface` 在桌面上通过 Media Foundation、AVFoundation 或 GStreamer 播放，在 WebAssembly 中使用浏览器的 video 元素（`UseArcVideo()`、`ArcVideoNative.Use()`、`ArcVideoBrowser.UseAsync()`）。
- **`TreeSelect`**（[#80](https://github.com/AIDotNet/TKCode.Arc/issues/80)）：基于树的选择框，可单选一个节点或勾选多个，支持三态复选框、决定返回哪些节点的 `CheckStrategy`、保留每个匹配项路径的搜索、标签，以及可容纳数千节点的虚拟化行。
- **`Sticky`**（[#84](https://github.com/AIDotNet/TKCode.Arc/issues/84)）：附加属性，让滚动页面中的任意元素滚动到顶部后固定在那里，类似 CSS `position: sticky`，支持偏移、`IsStuck` 状态和 `StuckChanged` 事件。
- **`BackToTop`**（[#67](https://github.com/AIDotNet/TKCode.Arc/issues/67)）：列表或信息流滚动超过阈值后出现的圆形按钮，点击后平滑滚回顶部；可自行放置，也可用 `arc:BackToTop.IsAttached` 附加到角落。
- **更多控件**：`Rating`（半星、清除、只读、自定义形状）、`ToggleGroup` 与 `SlotText`、`RangeHistogramSlider` 与 `RulerSlider`、`OnboardingChecklist`，以及 `SplitBar`（图表）、`MetricTicker`（卡片）和 `PresenceStack`（头像）。
- **特殊组件**（`TKCode.Arc.Special`，仅根据名称独立设计）新增分组：玻璃（`GlassCard`、`GlassMenu`、`GlassSegmented`、`GlassTabBar`）、导航（`MorphNav`、`LiquidTabBar`、`OrbitMenu`、`ActionMorph`、`ShareSheet`）、照片（`ProductGallery`、`LightboxGallery`、`PhotoGrid`、`CoverFlow`）、数据（`BookingPill`、`ActivityRings`、`TimeDial`、`DateReel`）、小组件（`KeycapKeyboard`）、输入（`EmojiPicker`、`AvatarUpload`、`ConfirmPopover`、`UndoToast`）、出版（`MegaMenuMorph`、`TocProgress`、`ShareAccess`），讲解动画 `DnsResolution`、`ModelTraining` 和 `BranchGraph`，以及 `SandText`、`TypewriterTerminal`、`PrizeWheel`、`MagnifyDock` 和 `ImageTrail`。
- **区块**（`TKCode.Arc.Blocks`）：营销区块（`HeroSection`、`FaqSection`、`ContactSection`、`StatsBand`、`BlogGrid`、`ComparisonTable`、`ChangelogFeed`、`LogoMarquee`、`HeroSignup`、`TeamShowcase`、`StudioPerspectives`、`ScrollStory`、`SpotlightGrid`、`FeatureBento`）；AI（`AgentRun`、`ResearchRun`、`AiInlineEdit`、`AgentTasks`、`AgentApprovals`、`AgentRoutines`、`AgentOrchestrator`、`AgentBuilder`、`AgentGallery`、`McpServers`、`KnowledgeBase`、`EvalSuite`、`AiInsightCard`、`AiFeatureLaunch`、`AiSearchBar`、`AiSetupWizard`、`CatchUp`、`SmartScheduler`）；支持（`SupportConversation`、`SupportWidget`、`InboxTriage`、`FeedbackBoard`、`HelpCenter`、`FeatureVoting`、`ActivityFeed`）；商务与金融（`WalletCard`、`SpendAlert`、`InvoiceStudio`、`DeliveryTracker`、`ProductListing`、`ProductDetail`、`SeatMap`）；分析与项目（`CallInsights`、`LeadScoring`、`AccountHealth`、`GoalTracker`、`PivotBuilder`、`TaskBreakdown`）；应用外壳与认证（`DocsSidebar`、`InboxSidebar`、`SelectionToolbar`、`TwoFactorSetup`、`OnboardingSurvey`、`MagicLinkSignIn`）。
- **`Sidebar.ExpandedWidth`**（区块，[#92](https://github.com/AIDotNet/TKCode.Arc/issues/92)）：侧边栏展开时的宽度，折叠动画从这里弹出并弹回。

### 变更

- `GhostMascot`、`CubeMascot`、`AiMascot`、`LiquidTabBar`、`AiSpark` 和 `RadarChart` 每帧的内存分配大幅减少，外观不变。

### 修复

- 各个包不再把 Avalonia 锁定为一个确切版本（[#97](https://github.com/AIDotNet/TKCode.Arc/issues/97)）：现在接受 Avalonia 12.1.5 及任何更高的 12.x 版本，应用可以在 12 版本内升级 Avalonia，无需等待 Arc 发布新版。
- 减少动效时加载指示器不再冻结（[#93](https://github.com/AIDotNet/TKCode.Arc/issues/93)）：旋转图标和流动线条保持静止，改为透明度呼吸。
- `Dialog`、`Drawer`、`BottomSheet` 和 `Tooltip` 的圆角下方不再露出深色直角（[#75](https://github.com/AIDotNet/TKCode.Arc/issues/75)）。
- `Sidebar`（区块）调整大小后可以再次折叠，标题中居中的内容保持居中，内置文字跟随 Arc 语言（[#92](https://github.com/AIDotNet/TKCode.Arc/issues/92)）。请设置 `ExpandedWidth` 而不是 `Width`。
- 指针停留在触发项上时，`MegaMenuMorph` 不再反复打开和关闭。
- `TextFilterBox` 与 `NumberFilterBox` 的输入框不再重叠或被裁切：过长的标签会换行，空间较窄时标签移到输入框上方。
- `Table` 的紧凑手机布局比行内边距更窄时不再抛出 "Invalid Arrange rectangle"，`ChatThread` 气泡跟随主题的圆角风格。
- Windows 图库应用在 21H2 之前的 Windows 10 上可以再次启动（#76）。

## 1.0.0（2026-11-08）

TKCode.Arc 的首个正式版：以原生 Avalonia 12 控件呈现 Arc 的视觉语言和弹簧动效，并提供页面级区块、数据表格、工作流画布、停靠布局、终端、PDF 查看器和音频播放。目标框架为 `net8.0`、`net10.0` 和 `net11.0`，基于 Avalonia 12.1.4（`TKCode.Arc.Terminal` 为 `net10.0` 和 `net11.0`）。

### 稳定性

从这个版本起，Arc 按语义化版本发布，不再带 `-preview` 后缀：破坏性 API 变更只在新的主版本中出现，并在更新日志中列出。所有包以同一版本一起发布，请让它们保持同一版本。安装时不再需要 `--prerelease`。

### 包

以下 21 个包发布到 NuGet：`TKCode.Arc`、`TKCode.Arc.Core`、`TKCode.Arc.Foundation`、`TKCode.Arc.Fonts`、`TKCode.Arc.Icons.Lucide`、`TKCode.Arc.Blocks`、`TKCode.Arc.AdvancedCharts`、`TKCode.Arc.Special`、`TKCode.Arc.Workflow`、`TKCode.Arc.Dock`、`TKCode.Arc.Terminal`、`TKCode.Arc.Audio`、`TKCode.Arc.Audio.Native`、`TKCode.Arc.Audio.Browser`、`TKCode.Arc.Pdf`、`TKCode.Arc.Pdf.Native`、`TKCode.Arc.Pdf.Browser`、`TKCode.Arc.Themes.Pixel`、`TKCode.Arc.Themes.Corners`、`TKCode.Arc.Mobile`、`TKCode.Arc.Templates`。

### 从 0.4.0-preview.6 升级

对同样发布过 0.4.0-preview.6 且有 `net10.0` 构建的 11 个包（`TKCode.Arc`、`.Core`、`.Foundation`、`.Blocks`、`.AdvancedCharts`、`.Special`、`.Workflow`、`.Dock`、`.Mobile`、`.Terminal`、`.Audio`）做了 API 对比，没有发现破坏性变更。但有一点可能影响你：许多并非一直显示的部件不再放在控件模板中，而是在首次使用时由代码创建。自定义 `ControlTheme` 或查找这些 `PART_` 名称的代码需要处理部件不存在的情况。请从安装命令中去掉 `--prerelease`。

### 新增

- **Gallery 改为产品官网**：首页不再展示组件和项目，改为介绍 TKCode：做什么、规模数字、可以做什么、做事方式、三条命令上手、运行环境和 AI 支持，背景是实时点阵。其余内容放到两个新页面：`/components`（组件、区块、特效、移动端按标签切换，可筛选）和 `/projects`（StreamMark、Jaunt、Spyglass）；StreamMark 另有 `/streammark`。顶栏改为组件、开源项目、文档，右侧改用图标按钮。顶部赞助横条不变。
- **Gallery 的 Web 版与桌面版**：网站说明自身运行在 WebAssembly 中、性能不代表桌面版，并按访客系统优先列出最新版本的安装包。桌面版新增设置菜单，包含外观、语言和关于（版本号、更新检测、开源协议、源代码和第三方声明），首页改为显示更新状态。
- **Gallery 适配手机**：宽度小于 760 像素时侧边栏改为抽屉，文档页和首页使用手机边距，各区块改为纵向排列。
- **特殊组件 › 趣味**（`TKCode.Arc.Special`，参考 Arc Pro 行为与动效的原创设计）：`TicketTear`，一张活动门票，票根随手沿齿孔一孔一孔撕开，然后掉落。Enter、Space 或 `IsTorn` 会自动撕完。
- **PDF**（新包 `TKCode.Arc.Pdf`、`TKCode.Arc.Pdf.Native` 和 `TKCode.Arc.Pdf.Browser`；issue #51）：`PdfViewer` 从文件、字节、流或地址打开 PDF，侧栏带缩略图和目录，支持带计数和高亮的搜索、文字选择和复制、链接（外部链接只接受 `http`、`https` 和 `mailto`）、密码表单或 `PasswordRequested` 事件，以及加载和失败状态。`arc:Pdf.Source` 在普通 `PageViewer` 中只显示页面。桌面上由 PDFium 渲染（`ArcPdfNative.Use()`，在进程内，Windows、Linux 和 macOS 的 x64 与 arm64），浏览器中由 pdf.js 渲染（`await ArcPdfBrowser.UseAsync()`）。没有后端时文档会失败并给出提示，绝不伪造页面。需要了解的限制：没有嵌入中日韩字体的文档依赖本机字体，不支持触屏拖动选择，纯文本网址只有在 PDFium 下才是链接，浏览器包不含 Liberation 字体。文档和示例提供英文、简体中文和繁体中文。
- **`PageViewer`**（`TKCode.Arc`，媒体；issue #51）：缩放、平移并翻阅图片（`ItemsSource`）或按需渲染的页面（`IPageSource`），可连续或单页显示，带适应模式、工具栏，以及让你在页面上自行绘制和接收指针输入的 `PageLayer`。一个自绘表面只绘制可见页。文档和示例提供英文、简体中文和繁体中文。
- **模板**（新包 `TKCode.Arc.Templates`）：`dotnet new install TKCode.Arc.Templates` 后，用 `dotnet new tkcode-arc` 创建桌面应用，或用 `dotnet new tkcode-arc-xplat` 创建同时面向桌面和浏览器（WebAssembly）的应用。提供四种布局（`--layout blank|sidebar|header|dock`），以及这些选项：用 CommunityToolkit.Mvvm 的 MVVM（`--mvvm toolkit`）、依赖注入（`--di`）、保存偏好设置（`--settings`，默认开启：外观、强调色、窗口位置和布局状态在下次启动时恢复）、本地化（`--i18n`：English、简体中文和繁體中文的 `.xlf` 文件加语言切换；`--ui-language` 选择界面文字的语言）、Headless 测试项目（`--tests`）、Arc 标题栏（`--custom-titlebar`）、`--framework` 与 `--accent`。项模板可添加页面（`tkcode-arc-page`）、窗口（`tkcode-arc-window`）、可等待结果的对话框（`tkcode-arc-dialog`），以及带 Token 类和主题文件的 Arc 风格控件（`tkcode-arc-control`）。另有三个模板从完整的应用开始，由 Arc 的 Block 组成，示例数据放在服务接口后面，带 MVVM 和依赖注入：`tkcode-arc-admin`（登录、仪表盘、带搜索、筛选、分页和详情抽屉的客户表格、团队与角色、账单、设置、命令面板）、`tkcode-arc-ai-chat`（对话列表加 `AiChat`，回复由示例 responder 流式生成，可换成你的模型客户端；对话在两次运行之间保存）和 `tkcode-arc-devtool`（停靠布局：文件浏览、编辑器标签、属性表格、构建输出和问题列表，打开的文件随布局恢复）。此外还有 `tkcode-arc-workflow`（步骤面板、可撤销的流程画布、小地图和属性检查器、模拟运行、JSON 导入导出）、`tkcode-arc-projects`（看板、甘特时间线、周日历、发布检查清单）和 `tkcode-arc-analytics`（KPI 下钻、收入、留存分组、用量预测、服务状态）。`tkcode-arc-lib` 用于开始编写自己的控件库：示例控件及其设计 Token 和主题、`Use<Name>()` 注册、Headless 测试和示例应用，可直接 `dotnet pack`。新增的 **模板** 指南列出了全部内容；安装指南新增“从模板开始”一节。
- **`EnumSelector`**（`TKCode.Arc`；issue #56）：将枚举成员列为 `RadioGroup`，`[Flags]` 枚举则列为 `Checkbox`，`SelectedEnum` 支持双向绑定。成员数据来自 Foundation 为标记 `[EnumMetadata]` 的枚举新增的生成器，不使用反射。
- **`FluidTabControl`、`FluidTabItem`**（`TKCode.Arc`；issue #60）：与滚动联动的标签页。选择标签会平滑滚动到对应区段，滚动时会选中锚线所在区段的标签。
- **高级图表**（`TKCode.Arc.AdvancedCharts`）：`Sunburst`、`SankeyFlow`、`FunnelChart`、`RadarChart`（issue #66：多边形网格、可调填充透明度）、`RealtimeStream` 和 `RaceBarChart`。文档和示例提供英文、简体中文和繁体中文。
- **布局面板**（`TKCode.Arc`，新增 Layout 分组）：`WaterfallPanel`（不同高度的卡片排入等宽的列）、`TilePanel`（开始屏幕式磁贴，可跨行跨列并占据第一个空位）和 `CyclicPanel`（首尾无缝循环的列表）。
- **`TransferBox`**：在两个列表之间移动项目，可逐个、按选择或全部移动，支持全选、搜索，并直接修改绑定的集合。
- **`NumberFilterBox`、`TextFilterBox`**：各表示一个筛选条件。数字框有复选框、运算符和值，可设容差；文本框支持包含、开头是、结尾是、等于、正则表达式和区分大小写。
- **Gallery 社区区域**：首页和 README 显示 QQ 群二维码和群号，群号可以复制。

### 变更

- **全库性能优化**：控件中尚未显示的部分（焦点环、Info 徽章层、选择菜单等）改为首次使用时创建，控件很多的表单构建量大幅减少。主题改用伪类而不是属性选择器，每帧绘制的标签复用已排版的 `TextLayout`，表格保留已排版的单元格文本，`TerminalView` 缓存已渲染的行，动效引擎、内容切换、模态呈现、滚动数字、调色板和令牌查找的内存分配也减少了。这些改动的目标是保持动效和外观不变。
- **图片**：`ArcImageHeader` 从文件头读取图片尺寸，远大于显示区域的图片可以直接解码到该尺寸。
- **`GanttTimeline`**：缩放 60 个任务时，每帧分配从约 1.8 MB 降到约 100 KB，视图外的行、条和箭头不再绘制。
- **Gallery 浏览器版启动**：音频和视频模块只在有播放器的页面加载，中文访客在首帧前就取得字体，API 说明在首次显示时按语言加载，侧边栏在页面首次需要时才构建。
- **Gallery**：更换桌面图标；关于页只在预览构建上显示预览徽章。
- `tkcode-arc-lib` 模板的初始版本从 `0.1.0-preview.1` 改为 `0.1.0`。

### 变更

- 依赖升级为 Avalonia 12.1.5 与 StreamMark 0.1.2。

### 修复

- **`ThemeSwitcher`**（issue #74）：过渡开始前不再闪现新主题。现在从主题开始应用的那一刻起，窗口快照就覆盖整个窗口，四种过渡都已修复。
- **`Tooltip`**：作为提示内容传入的控件会显示控件本身，不再显示类型名。
- **`GanttTimeline`**（#72）：在 560 高的区块中，图表不再遮住工具栏和页脚。两个方向的滚动条与图表同步，今日线位于任务条下方，箭头在一天间隔和折叠阶段上走线正确，悬停时高亮行、任务条和箭头。
- **`SankeyFlow`**：粒子避让的标签列表不再因叠加层单独重绘而不断增长。
- **高级图表标签**：`RaceBarChart` 的标签在超越时淡出而不是重叠，`SankeyFlow` 的粒子避开文字，`RadarChart` 的内环在浅色背景上保持可见，`Sunburst` 图例占比始终显示一位小数。
- **`InstallSnippet`**：修复续延未在调度器上运行时高亮会永久挂起的问题。
- **`InkFluid`**：控制模拟节奏，让 UI 线程可以空闲。
- **模板**（#70）：修复生成的 `admin`、`devtool`、`workflow`、`ai-chat`、`projects`、`sidebar` 和 `header` 应用中的布局问题，如文字被裁剪、表格列不对齐、顶栏按钮被拉伸。
- **Gallery 浏览器版**：macOS 浏览器上的中文输入法可以正常组字，此前字母会落入文本框并中断组字。这项修复用模拟组字验证过，尚未在真实的 macOS 输入法上验证。
- **视频**（在仓库中，尚未发布到 NuGet）：Windows 上没有取帧时（如窗口最小化）播放不再停止，`VideoSurface` 正确读取 Media Foundation 纹理的方向。新增 `Stop`、内嵌文本轨道以及 iOS 和 Android 后端。
- **`TextReveal`、`InViewTitle`**：中文、日文和韩文可以在字符之间换行。之前没有空格的标题在窄栏中会被裁切。
- **`TKCode.Arc.Templates` 0.4.0-preview.6 无法安装**：该包发布时模板文件已移动，但指向它们的 `template.json` 没有更新，`dotnet new install` 报错（`MV012: Source ... does not exist`）。请使用此版本或更高版本。
- **Lucide 图标**：路径以移动命令紧接直线开头的 32 个图标（`UserCog`、`FileCog`、`ServerCog`、`Coins`、`Watch`、`ZapOff` 等）首次显示时抛出 “Invalid double value”：生成器把 `16.53.923` 读成了一个数。现在有测试解析每个图标的路径。

### 已知限制

- `TKCode.Arc.Mobile` 在桌面的手机框架中预览，尚未在 Android 或 iOS 真机上验证。
- `TKCode.Arc.Video`、`.Video.Native` 和 `.Video.Browser` 保留在仓库中，在 Windows 和真机验证完成前不发布到 NuGet。
- `PdfViewer`：未嵌入中日韩字体的文档依赖本机字体，不支持触摸拖动选择，纯文本网址只有在 PDFium 下才是链接，浏览器包不含 Liberation 字体。

## 0.4.0-preview.6（2026-11-08）

新增 8 个定价区块、`dotnet new` 模板包、SettingsGroup 多列布局，以及浏览器原生视频呈现。

### 新增

- **区块 › 定价**（`TKCode.Arc.Blocks`）：`PlanComparison`（移植自 Arc：带月付/年付切换的套餐卡片，价格滚动切换，突出推荐套餐并附功能对比表），以及参考 Arc Pro 行为的 7 个原创设计：`PricingCalculator`（按席位滑块与计费切换定价的套餐卡片，推荐徽标滑向合适的套餐）、`UsagePricing`（拖动席位与流量，套餐名变形、预估金额计数到新总额）、`CartDrawer`（商品飞入购物车、数量滚动，侧边抽屉含步进器、免运费进度条与结账）、`CheckoutSummary`（优惠码变为可移除的标签，折扣与税费行滑入，总额滚动，支付按钮经处理中到已支付）、`LiveCheckout`（订阅结账，摘要随每次修改实时重算并展开为收据）、`SeatManager`（头像行、席位用量条、带按比例计费的步进器、确认步骤，以及可重发或撤销并能撤回的邀请）和 `CreditTopUp`（余额与用量图、预设充值包、自定义金额滑块、自动充值，新余额像里程表一样滚入）。文档与示例提供 English、简体中文和繁體中文。
- **模板**（新包 `TKCode.Arc.Templates`）：`dotnet new install TKCode.Arc.Templates` 后运行 `dotnet new tkcode-arc`，支持 `--layout blank|sidebar`、`--mvvm none|toolkit`（用 CommunityToolkit.Mvvm 的 ViewModel 与编译绑定）、`--settings`（默认开启：外观、强调色、窗口位置和侧边栏的收起状态在下次启动时恢复）、`--framework` 与 `--accent`。项模板可添加页面（`tkcode-arc-page`，可带 ViewModel）、窗口（`tkcode-arc-window`）、可等待结果的对话框（`tkcode-arc-dialog`），以及带 Token 类和主题文件的 Arc 风格控件（`tkcode-arc-control`）。安装指南新增“从模板开始”一节。
- `SettingsGroup` 可按固定或自适应列数排列行（`Columns`、`MinColumnWidth`、`ColumnSpacing`、`RowSpacing`、附加属性 `ColumnSpan`），并向行共享 `LabelWidth`、`ContentAlignment` 与 `ContentSpacing`，行可单独覆盖。默认仍为单列布局。
- `VideoPlayer.BrowserPresentation="Native"` 在浏览器中改用浏览器自带的 video 元素：无需拷贝帧，浏览器能播放的格式都可用（例如 Safari 中的 HLS）。此时控制栏位于画面下方，字幕由浏览器显示。
- `VideoPlayer` 的系统全屏在浏览器中也可用（Fullscreen API）；通过窗口管理器或 Esc 退出全屏时，播放器也会一同退出全屏。

### 修复

- Linux 视频（GStreamer）：事件按发生顺序送达 .NET；事件批次已满时丢弃进度事件，而不是状态、错误或结束事件。
- 视频（原生后端）：在其他线程读取帧时加载或释放，不再释放正在读取的帧；上一个媒体的错误保留其错误信息。

## 0.4.0-preview.5（2026-11-08）

新增 14 个 Special 组件：界面（Surfaces）、音视频与加载器；Gallery 页面打开更快。

### 新增

- **Special 组件 › 界面**（`TKCode.Arc.Special`）：`SheetStack`（逐层升起、带景深的下钻面板，下拉关闭，宽屏上变为叠放对话框）、`WalletStack`（拉丝金属、扭索纹黑、磨砂玻璃与彩色的支付卡，可展开、轻扫切换并抽出查看余额与近期交易）、`ControlCenter`（快捷设置磁贴变形为详情，专注计时拨盘与橡皮筋式音量和字号滑条）、`HoloCard`（随指针透视倾斜、带全息箔片、闪粉与眩光并可翻面的卡片）、`CardToArticle`（故事卡片变形为完整文章，下拉缩回）和 `LinkUnfurl`（把粘贴的网址变成链接、显示加载并展开为预览卡片的输入框）。
- **Special 组件 › 音视频**（`TKCode.Arc.Special`）：`VoiceOrb`（会呼吸、泛起涟漪、旋转与脉动的语音模式球体，附 `VoiceTranscript` 实时字幕与 `VoiceControls` 通话控件）、`NowPlaying`（迷你播放条变形为带波形拖动条的完整播放器，附 `NowPlayingLevels`）和 `VoiceRecorder`（录入实时波形、回放拖动，再以语音气泡发送）。音频为模拟数据，经属性与事件接入，包不依赖任何音频库。
- **Special 组件 › 加载器**（`TKCode.Arc.Special`）：`StretchRefresh`（用鼠标、触摸或滚轮下拉刷新）、`MorphLoader`（四笔在圆点、柱条、圆环与方块间变形，并收成对勾或叉号）、`SkeletonMorph` 与 `MorphBlock`（骨架屏逐块伸展为加载完成的内容）、`BlackHole`（把条目卷入奇点的删除过渡，撤销时旋出复原）和 `ChargeSession`（实时充电卡片，可拖动充电上限并显示渐缓的充电曲线）。
- `TokenTextEditor.TryGetTokenBounds` 返回标记块在另一个视觉元素坐标系中的边界。

### 修复

- Gallery：文档页在首次进入视野时才构建示例，截图在看到时才解码，示例多的页面打开时间约减半；导航时侧栏与顶栏的工作量更少。
- 浏览器中的 Gallery：同时请求两次的标志不再显示为首字母，文档文本与截图每次会话只获取一次。

## 0.4.0-preview.4（2026-11-07）

Lucide 图标改为按需编译进应用：应用只携带自己用到的图标。

### 变更

- **Lucide 图标按应用编译**（`TKCode.Arc.Icons.Lucide`）：包不再携带全部 2155 个图标的路径数据，程序集从 655 KB 降到 67 KB（gzip：130 KB 降到 31 KB），应用每用到一个图标约增加 100 到 300 字节。包中附带的源生成器会在 C#（`LucideIconKind.Bell`）和 XAML（`Kind="Bell"`、`{lucide:LucideGeometry Bell}`、`{x:Static lucide:LucideIconKind.Bell}`、样式 Setter）中找到用到的图标，只把它们编译进项目。这样写的图标无需任何改动。
- **运行时才决定的图标需要声明**（破坏性变更）：来自绑定、数据或运行时加载的 XAML 的图标，需要在项目文件中用 `<LucideIcon Include="Bell;arrow-right" />` 声明（PascalCase 或 Lucide 原名均可），或用 `<LucideIconsIncludeAll>true</LucideIconsIncludeAll>` 编译全部图标。未编译进来的图标不绘制任何内容，并记录一条警告，指出需要添加的那一行；`LucideIconData.Get` 对它返回空字符串。新增 `LucideIconData.IsRegistered` 和 `TryGet`。

### 新增

- **视频**（新包 `TKCode.Arc.Video`、`TKCode.Arc.Video.Native`、`TKCode.Arc.Video.Browser`，仓库内，尚未发布到 NuGet；`UseArcVideo()`）：`VideoPlayer` 在画面上叠加 Arc 风格的控制条播放视频（带缓冲范围、章节和悬停时间的进度条，音量、倍速、字幕菜单、全屏、自动隐藏的控制条、键盘快捷键、读屏值文本），并自己绘制 WebVTT / SRT 字幕；`VideoSurface` 只显示画面。帧在合成树内绘制，所以控制条、圆角和变换都能叠在视频上；macOS 与 Windows 上帧以 GPU 图像传递，不经拷贝。解码使用系统播放器（Media Foundation、AVFoundation、GStreamer；`ArcVideoNative.Use()`），浏览器中使用 HTML video 元素（`ArcVideoBrowser.UseAsync()`）；应用不附带任何解码器。没有后端时播放器显示测试画面。内置文案有 en-US、zh-CN、zh-TW。Gallery 新增“视频”分组。
- **Lucide 图标的构建警告**：项目未声明任何图标时，XAML 中每处绑定 `LucideIcon.Kind`（特性、属性元素或样式 Setter）的位置都会报 `ARCL002`，因为生成器无法得知绑定会显示哪些图标；`ARCL001` 报告 `<LucideIcon Include>` 中不是 Lucide 图标的名称。声明图标或设置 `LucideIconsIncludeAll` 后 `ARCL002` 不再出现；`<NoWarn>ARCL002</NoWarn>` 也可关闭它。

## 0.4.0-preview.3（2026-11-06）

新增用于规划项目的 GanttTimeline、由自有数据生成行的 `Sidebar` `ItemsSource`，并修复标记扩展与 ArcWindow 示例的问题。

### 新增

- **GanttTimeline**（Blocks › Projects）：在日历上排布阶段与任务的项目时间线。拖动条形可移动，拖动两端可调整日期（按整天吸附，支持撤销与重置）；任务早于其依赖任务结束时，依赖箭头变红；阶段可折叠为一条汇总条；`Zoom` 在日、周、月之间切换；今日线标出计划进度。编辑通过 `TasksChanged` 报告。键盘：方向键在条形间移动，Alt+方向键移动任务，Alt+Shift+方向键调整结束日期。条形以弹簧动画落到吸附的日期；减少动效时直接跳转。
- **Sidebar `ItemsSource`**：用自有数据生成行（权限列表、服务端返回的菜单），数据变化时随之更新。`LabelMember`、`KeyMember`、`IconMember`、`BadgeMember`、`IsEnabledMember` 与 `ChildrenMember` 映射字段，`TrailingTemplate` 在行尾绘制额外内容（`DataContext` 为你的对象），你的对象保存在 `SidebarItem.Tag` 中。`ItemsSource` 中的 `SidebarItem` 子类原样使用。

### 修复

- **标记扩展**：生成的令牌与文本扩展（`ArcDesignTokenResource` 及本地化文本扩展）的 `ProvideValue` 返回 `object`，可用于任意属性类型。
- **Gallery**：ArcWindow 示例把标题栏预览裁剪在圆角边框内部，而不是边框本身。

## 0.4.0-preview.2（2026-11-06）

新包 `TKCode.Arc.Dock` 提供停靠布局；新增带 Arc 标题栏的 `ArcWindow`；`ResizablePanels` 支持竖直方向；控件更轻；修复弹层内再开弹层的问题和基础主题的问题（issue #35、#38、#39、#40）。

### 新增

- **停靠布局**（新包 `TKCode.Arc.Dock`，`UseArcDock()`；issue #35）：IDE 式的面板布局。面板（`DockPane`）组成标签组，嵌套在水平或竖直分割里，围绕中央的文档区；分割的分隔条就是 `ResizablePanels`。布局树可以写在 XAML 里（`DockSplit`、`DockGroup`、`DockDocumentArea`），也可以在代码里构建 `DockWorkspace`；模型会自动整理：空组移除，只剩一个子项的分割折叠，同方向的分割合并。面板用 `Move(pane, DockTarget)` 或标签菜单移动（关闭、关闭其他、全部关闭、移动到 › 左/右/上/下新组、停靠到 › 左/右/上/下），移动时保留内容实例；可以从标签、菜单或键盘关闭（`PaneClosing` 可取消）。标签放不下时可滚动，并列在溢出菜单里；文档标签显示关闭按钮和已修改圆点。键盘：方向键、Home、End 在标签间移动，Ctrl/⌘+Shift+方向键调整顺序，Delete 和 Ctrl+F4/⌘+W 关闭，Shift+F10 打开菜单。`SaveLayout` 与 `LoadLayout` 以 JSON 读写布局（`tkcode-arc-dock` 第 1 版，手写读写器，不用反射）。内置文案有 en-US、zh-CN、zh-TW。Gallery 新增“停靠布局”分组。
- **停靠布局：拖放与浮动**：沿标签栏拖动标签可调整顺序（其他标签以弹簧让位），拖离标签栏则开始停靠：幽灵标签跟随指针；指针下方组上的罗盘可合并或分割该组，文档区上的指示环停靠在所有文档旁边，边缘按钮沿整个布局停靠，标签栏里的竖线指出标签的落点，预览框在目标之间滑动。拖动标签栏的空白处可移动整个组，Esc 取消。`ShowDockIndicators="False"` 时不显示罗盘，按指针在组内的位置停靠。面板可以用 `Float`、标签菜单（浮动）或拖到布局外浮动，用 `Dock`（回到原处）、菜单、双击标题栏或把窗口拖到罗盘上停回。`FloatingMode`：`Auto`（经典桌面应用用附属窗口，浏览器等其他宿主用布局内的浮动卡片）、`Window`、`Overlay`、`Disabled`。浮动窗口与 `Workspace.Floats` 双向同步，随保存的布局一起恢复，并会被拉回可见屏幕；关闭浮动窗口会关闭其中可关闭的面板，其余面板停回。Wayland 上窗口由系统决定位置，通过菜单停回。新增 `FloatActiveCommand`。
- **停靠布局：自动隐藏、数据源、面板切换、最大化**：`AutoHide`（标签菜单，Shift+Esc）把工具面板收到离其所在组最近的布局边缘的侧栏；点击侧栏按钮，面板以卡片形式滑出覆盖在内容上（宽度与停靠时相同，最多为布局的 70%，内侧边缘可调整大小），点击外部、按 Esc 或焦点离开时滑回；`Pin`（卡片上的图钉、菜单、`Dock`）把它放回原组。自动隐藏的面板随布局保存，也可以在 XAML 里通过 `DockWorkspace.LeftHidden` / `RightHidden` / `TopHidden` / `BottomHidden` 声明。`DocumentsSource` / `ToolsSource` 配合 `DocumentTemplate` / `ToolTemplate` 为每个数据项生成一个面板（`DataContext` 为数据项；可选 `IDockItem` 提供 id 和标题；`DockPane.IdOf`）：添加数据项即打开面板，移除即关闭，关闭标签时会从可写列表中移除该项，保存的布局按 id 恢复这些面板。Ctrl+Tab 按最近使用顺序打开面板切换器（松开 Ctrl 即切换）。双击标签栏空白处（或菜单中的最大化）让一个组铺满布局，直到还原。新增 `AutoHideActiveCommand`、`ShowPaneSwitcherCommand`、`ToggleMaximizeCommand`。
- **ArcWindow**（Extras）：带 Arc 标题栏的桌面窗口，类似 WPF 的 `WindowChrome`（issue #38）。客户区延伸到窗口装饰里，顶部用主题颜色绘制 `TitleBar`，可通过 `LeftContent`、`CenterContent`（放得下时在整个标题栏上居中）和 `RightContent` 放入自己的控件。拖动标题栏移动窗口，双击最大化或还原，拖动边缘调整大小。在 Windows 上标题栏就是系统标题区（系统菜单、Aero Snap），最大化按钮会打开 Windows 11 的贴靠布局；macOS 上保留红绿灯按钮。`CaptionButtons`（`Auto`、`Drawn`、`System`、`None`）决定由谁绘制最小化、最大化和关闭按钮，标题栏的 `Height` 设置向系统申请的标题栏高度。标题栏按钮的提示已本地化（en-US、zh-CN、zh-TW）。

### 变更

- **ResizablePanels**：新增 `Orientation`（默认 `Horizontal`，或 `Vertical`）、`Gap`（窗格之间的间距，默认 1），并支持运行时增删窗格，留下的窗格保持原有尺寸（其他窗格按比例让出空间）。新增“竖直”示例。停靠布局的分割就是用它实现的。
- **控件**：很少用到的模板部件改为首次需要时才创建：键盘焦点环（Button、Checkbox、Switch、TabItem、Select 等）、Tabs 的滚动按钮和 Slider 的数值气泡。Button 的状态改用伪类。500 个按钮的列表分配内存从 61.7 MB 降到 52.7 MB，常驻从 41.7 MB 降到 35.5 MB。文本框、选择器、滑块和开关的动效与 Token 有小幅调整。
- **Gallery（桌面）**：Gallery 窗口改为 `ArcWindow`，原先自带的标题栏类已移除。

### 修复

- **弹层**：在 `ArcPopup` 对话框（原生弹出窗口）里打开 `Select`、提示或其他弹层，不再抛出 "Unable to create IPopupImpl and no overlay layer is found"，而是以原生弹出窗口打开（issue #40）。
- **基础主题**：应用为某个内置类型（例如 `PopupRoot`）提供的 `ControlTheme` 不再关掉整个基础主题，只跳过应用自己设置了样式的类型（issue #39）。
- **Gallery（WebAssembly）**：切换页面不再让网站卡死；WebAssembly 宿主默认不使用 AOT 编译发布（用 `-p:ArcAot=true` 开启）。

## 0.4.0-preview.1（2026-11-03）

新增编辑对象属性的 PropertyGrid、Table 多行单元格、Select 和 ColorPicker 的尺寸、在运行中的应用里加载包，并修复浏览器中 DataGrid 导出失败的问题（issue #30、#34、#36、#37）。

### 新增

- **PropertyGrid**（Extras）：以“标签 + 编辑器”的行编辑一个或多个对象的属性，类似 CAD 或建模软件的属性面板（issue #30）。给类标注 `[PropertyGridModel]`，Foundation 源生成器会在编译期用带类型的委托注册其属性（不使用反射，兼容 AOT 和裁剪），并读取 `[Category]`、`[DisplayName]`、`[Description]`、`[ReadOnly]`、`[Browsable]` 和新的 `[PropertyGridOptions]`。其他类型用 `PropertyGridTypes.Register<T>` 在代码中注册，Avalonia 对象按其已注册的属性描述。内置编辑器是 Arc 的小尺寸字段（`Input`、`NumberField`、`Switch`、`Select`、`ColorPicker`、`DatePicker`）；`Editors` 可按键、属性名或类型加入自定义编辑器。行按类别分组、可搜索过滤、显示选中行的说明，可展开嵌套值（结构体会写回其所有者）和列表（带添加与删除按钮），跟随 `INotifyPropertyChanged`，并支持同时编辑多个对象（`SelectedObjects`，带混合值）。行是 `PropertyGridItem` 控件，带用于样式的伪类。新增生成器诊断 ARCF030–ARCF032。
- **Table**：多行单元格（issue #37）。`DataTableColumn.TextWrapping`（默认 `NoWrap`，单行加省略号）和 `MaxLines` 让列显示换行符并折行长文本；每行的高度取行内最高的换行单元格，以 52 px（紧凑布局 64 px）为下限。设置了 `TextWrapping="Wrap"` 的 `CellTemplate` 列会把行撑到模板的高度。没有换行列的表格保持统一行高，没有额外开销；有换行列时，只在数据、字体或列宽变化时测量换行文本。新增“多行单元格”示例。
- **Select** 和 **ColorPicker**：`Size`（Select 为 `Small`、`Medium`、`Large`；ColorPicker 为 `Small` 和 `Medium`），可与小尺寸文本框对齐。默认仍为 Medium。
- **Foundation**：`ArcRuntime.UsePackages(arc => ...)` 在运行中的应用里启用包，例如浏览器应用在某个页面首次需要时才下载的程序集中的包（issue #34）。新包的设置与启动时相同：注册其令牌标识、控件主题、语言目录、预设和提交回调，并连同它们的令牌（包括主题作用域）重新发布当前主题。已启用的包会被跳过；冲突或缺少翻译会在任何改动之前抛出异常。

### 变更

- **Gallery（WebAssembly）**：Special 组件（`TKCode.Arc.Special`）改为在首个 Special 页面打开时下载，而不是启动时下载：首页少下载 1.2 MB（brotli），之前为 22.2 MB（issue #34）。Gallery 也不再在启动时运行每个已文档化控件的静态构造函数：API 表只在页面显示时才查找其类型和属性。

### 修复

- **DataGrid**：在浏览器中导出 xlsx 或 CSV 不再得到空文件并提示“导出失败”（issue #36）。浏览器的保存文件流只接受异步写入，因此导出内容先在内存中生成，再用 `WriteAsync` 写入。

## 0.3.2-preview.2（2026-10-30）

菜单支持多级子菜单，TreeView 支持行内容模板，内联选项支持绑定，并修复了 Windows 下的构建问题（issue #28、#29、#31、#32）。

### 新增

- **TreeView**：`ItemTemplate` 用你自己的内容排布每行的标签区，例如名称加类型、状态点或工具提示；行本身、填充、缩进、箭头和图标仍由树绘制，树仍然是虚拟化的（issue #28）。`DisabledSelector` 和 `TreeViewItem.IsDisabled` 显示不能被选中的节点；键盘焦点仍可到达它们，所以禁用的文件夹仍然可以展开。`RowHeight` 设置每一行的高度，例如用于两行内容。
- **菜单**：`DropdownMenu`、`ContextMenu` 和任意 `MenuSurface` 支持多级子菜单（issue #29）。在一行内嵌套 `MenuEntry` 元素（`MenuEntry.Items`，或 `MenuEntry.ItemsSource`），或为 `ItemsSource` 数据设置 `ChildrenSelector`。带子菜单的行会显示箭头，单击、按 ArrowRight、Enter 或 Space，或指针在其上停留 100 ms 后，子菜单会在菜单旁打开；指针移向子菜单途中经过其他行时不会关闭它。ArrowLeft 或 Escape 关闭一级，Tab 关闭全部，在任意一级选择一行都会关闭整个菜单并只引发一次 `ItemClicked`。右侧放不下时子菜单在左侧打开，更深的层级也沿用这个方向。新增成员：`MenuEntry.Items`、`MenuEntry.ItemsSource`、`MenuEntry.HasSubmenu`、`:submenu-open` 伪类，以及 `MenuSurface`、`DropdownMenu` 和 `ContextMenu` 上的 `ChildrenSelector`。
- **Core**：`SubmenuSafeZone`（`TKCode.Arc.Primitives`），指针移向已打开子菜单时的路径区域，由菜单和 `ModelMenu` 共用。

### 变更

- **破坏性变更：内联选项类型支持绑定。** `SegmentedOption`、`RadioOption`、`RadioCardOption`、`BillingToggleOption`、`FilterField`、`FilterOption`、`ReactionOption`、`SliderMark`、`GaugeThreshold`、`ActionSwapState`、`Announcement`、`ChatParticipant` 和 `HoverCardStat` 现在派生自 `AvaloniaObject`，属性改为样式属性。在 XAML 中内联书写的选项可以使用 `{Binding ...}` 和 `{DynamicResource ...}`（例如本地化的标签），显示它们的控件也会跟随之后的变化（issue #32）。构造函数、对象初始化器和属性名不变，但基于旧类型编译的代码需要重新编译，并且这些对象必须在 UI 线程上创建和修改。`FilterChip` 仍是不可变的值类型。
- `BillingToggle.DefaultOptions` 每次读取都返回新的选项，各个切换不再共用同一组选项。
- **菜单**：各级子菜单中的行都会在最外层菜单面板上引发 `MenuSurface.ItemClicked`，因此 `DropdownMenu.ItemClicked` 和 `ContextMenu.ItemClicked` 也会报告嵌套的行。

### 修复

- **Windows 构建**：Windows 下 `src/` 里的项目重新被识别为库，`dotnet pack` 能正常产包，XML 文档（Gallery 的 API 表）也会生成；磁盘上残留的生成代码（`GeneratedFiles/`）不会再被重复编译，每个目标框架写入各自的 `GeneratedFiles/<tfm>` 目录（issue #31）。CI 也增加了 Windows 构建。
- **圆角预设**：Analytics 分段切换、KPI 下钻、指标仪表盘、小倍数图、团队成员、来源引用和引力井的圆角改为取自圆角令牌，`t.Corners(...)` 能像其他控件一样把它们改成直角或按比例缩放。
- **用量预测**：关闭动效时，图表在变化后不再持续运行帧循环。

## 0.3.2-preview.1（2026-10-28）

Arc 不再依赖 AtomUI。每个包现在只依赖 Avalonia 和新的 MIT 包 `TKCode.Arc.Foundation`，整条依赖链都采用宽松许可，闭源应用可以把 Arc 以单文件或 NativeAOT 方式发布（issue #25）。应用的入口和主题 API 有变化；控件、控件属性和 XAML（`{arc:ArcDesignTokenResource ...}`、`{arc:XxxTokenResource ...}`）不变。见下文的*从 0.3.1 迁移到 0.3.2*。

### 新增

- **Foundation**（新包 `TKCode.Arc.Foundation`）：主题管理器（`ArcThemeManager`、`ArcTheme`、`ArcThemeState`、`ArcThemeBuilder`）、主题预设（`ArcThemePreset`）、局部主题（`ArcThemeScope`）、包注册（`AppBuilder.UseArc(...)`、`ArcBuilder`）、语言（`ArcLanguage`、`ArcLanguageManager`），以及生成令牌、主题文件和语言目录的源代码生成器。不使用反射，兼容裁剪与 NativeAOT。控件的主题在该类型的控件第一次使用时才加载。
- **ArcImage** 与 `ImageSource`（Core）：在后台加载图片（http、`avares://`、文件、`data:`、位图），带共享缓存，桌面与浏览器均可用。
- **ArcOverlayHost**（Core）：自带覆盖层的面板，在其中打开的对话框、抽屉和底部面板都限制在它的范围内。
- **基础主题**（Core）：Arc 为其模板用到的 Avalonia 控件提供自己的主题（`ScrollViewer`、`ScrollBar`、`ItemsControl`、`PathIcon`、`TextSelectionHandle` 和弹出层宿主）。应用使用 `FluentTheme` 或 `SimpleTheme` 时，它会让位。
- **滚动条**与 `ScrollArea` 一致：细长，指针悬停在视图上或滚动时显示，静止时隐藏。`ScrollViewer.AllowAutoHide="False"` 可让它们一直显示。
- **圆角主题**：`UseArcCorners()` 与 `t.Corners(style)`；现成的 `ArcCornerPresets.Square` 和 `ArcCornerPresets.Half`。
- **菜单**：较长的菜单在 `MaxDropDownHeight` 内滚动。
- **Gallery**：桌面窗口自己绘制标题栏（徽标、标题、置顶按钮；Windows 与 Linux 上还有窗口按钮）。

### 变更

- **不兼容：入口。** `AppBuilder.UseAtomUI(b => b.UseDesktopControls().UseArc())` 改为 `AppBuilder.UseArc(arc => arc.UseArcControls())`。`Application` 类不再需要 `partial`。
- **不兼容：主题 API。** `ThemeConfigBuilder`、`ThemeAlgorithm`、`IThemeManager.ApplyThemeAsync` 和 `WithArc(...)` 由 `ArcTheme.Apply(t => ...)`、`ArcThemeManager.Apply` / `ApplyAsync` 以及 `UseArc` 中的 `WithTheme(...)` 取代。
- **不兼容：Pixel 与 Corners** 改为主题预设：`t.Pixel()` 与 `t.Corners(style)`。`ArcPixelTheme`、`ArcPixelScope`、`WithArcCorners` 和 `ArcCornerScope` 已移除；预设会跳过应用没有注册的包。
- **不兼容：语言**移到 `TKCode.Arc.Localization`（`ArcLanguage`、`ArcLanguageManager`）；`UseLanguages` 在 `ArcBuilder` 上。
- **不兼容：图片与弹出层。** `AsyncImage` 由 `ArcImage` 取代（`IsLoaded` 改为 `IsImageLoaded`）。`ArcPopup` 派生自 Avalonia 的 `Popup`；`OpenMotion` 与 `CloseMotion` 的类型是 `ArcPopupMotion`，`AdjustPlacementAnchor` 去掉了 `ref flipX, ref flipY` 参数，`IsOpen` 会保持为 true 直到退场动效结束。`ArcPopupFrame` 取代 `BaseMotionActor`，`ArcOverlayHost` 取代 `ScopeAwareOverlayLayerPanel`。
- **不兼容：移动端令牌标识**改为 `MobileButton`、`MobileCheckbox`、`MobileDialog`、`MobileSwitch` 和 `MobileToast`，不再与桌面控件同名。
- Arc 不再与 AtomUI 控件共享主题；混用两者的应用请留在 0.3.1-preview.6。
- **性能**：`Button` 在第一次进入加载状态时才创建加载圈；`Select` 的值与字段消息只在需要时才排版文字。

### 修复

- **ToastStack**：在堆栈恢复计时器的过程中关闭某个 Toast，不再打断恢复。
- **DataGrid**：筛选列表的搜索框重新显示（之前它没有模板）。
- **PasswordField**：较长的强度标签不再与强度条重叠（#23）。
- **Gallery**：环境变量事件日志中的文本框重新显示（之前它没有模板）。
- **浮层**：菜单、选择器与气泡卡片重新完整显示阴影；之前浮层宿主把阴影裁掉了，圆角看起来是直角。
- **Gallery**：滑动操作的收件箱示例加上了标题、实时计数与头像，与 Arc 一致。

### 从 0.3.1 迁移到 0.3.2

1. 删除所有 `AtomUI.*` 包引用和 `using AtomUI...;`；Arc 会引入它需要的一切。
2. 把 `UseAtomUI(...)` 换成 `UseArc(...)`，并把 `UseArc()`（控件包）改名为 `UseArcControls()`。其他包的注册方法名不变，移到 `UseArc` 的回调中。
3. 把主题请求换成 `ArcTheme.Apply`。一次更改只写要改的部分，状态的其余部分保持不变。
4. `App` 类可以去掉 `partial` 关键字；不再有代码生成到它里面。
5. 使用 .NET 11 SDK 且 `PublishAot` 时，在应用项目中设置 `<UseOptimizedPublish>false</UseOptimizedPublish>`。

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
| `UseArc()`（控件包） | `UseArcControls()` |
| `IAtomUIBuilder` 上的 `UseArcCore`、`UseArcBlocks`、`UseArcAdvancedCharts`、`UseArcSpecial`、`UseArcWorkflow`、`UseArcMobile`、`UseArcPixelTheme`、`UseArcGallery` | `ArcBuilder` 上的同名方法；新增 `UseArcCorners()` |
| `builder.UseLanguages(...)` | `arc.UseLanguages(...)`，参数相同 |
| `partial class App`、`ApplicationStartup.Attach` | 不再需要 |
| `ThemeConfigBuilder`、`WithAlgorithms(ThemeAlgorithm.Dark)` | `t.Appearance(ArcAppearance.Dark)`（或 `Light`、`System`） |
| `IThemeManager.ApplyThemeAsync(new ThemeRequest(...))` | `ArcTheme.Apply(t => ...)`、`ArcThemeManager.Current.Apply` / `ApplyAsync`（请 await，切勿在 UI 线程上阻塞等待） |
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
| 按目录覆盖移动端令牌 | 标识 `MobileButton`、`MobileCheckbox`、`MobileDialog`、`MobileSwitch`、`MobileToast` |
| `AtomUI.Controls.ImageSource`、`AsyncImage`、`IsLoaded` | `TKCode.Arc.ImageSource`、`ArcImage`、`IsImageLoaded` |
| 基于 AtomUI `Popup` 的 `ArcPopup`、`BaseMotionActor` | 基于 Avalonia `Popup` 的 `ArcPopup`、`ArcPopupFrame`；`OpenMotion` / `CloseMotion` 的类型是 `ArcPopupMotion` |
| `AdjustPlacementAnchor(placement, ref flipX, ref flipY)` | `AdjustPlacementAnchor(placement)` |
| `ScopeAwareOverlayLayerPanel` | `ArcOverlayHost` |
| AtomUI 为 `ScrollViewer`、`ScrollBar`、`ItemsControl` 和弹出层宿主提供的主题 | Arc 的基础主题；滚动条静止时隐藏（`ScrollViewer.AllowAutoHide="False"` 让它们一直显示） |

- **窗口与覆盖层。** 没有了 AtomUI 的窗口主题，普通的 Avalonia `Window` 只有在模板中含有 `EnableOverlayLayer="True"` 的 `VisualLayerManager` 时才有覆盖层。`ThemeSwitcher` 的过渡效果需要它；没有时会直接切换。
- **AtomUI 控件。** 同时使用 AtomUI 控件的应用，不再能让两者共享同一个主题。在这些界面迁移到 Arc 之前，请留在 0.3.1-preview.6。

## 0.3.1-preview.6 (2026-10-28)

### 新增

- **Cascader**(Extras):按层级逐级选择一个节点,如省、市、区。字段、菜单、滑动高亮和清除按钮与 `Select` 一致;父节点的子级在右侧一列中展开,菜单宽度用弹簧过渡到新的宽度。数据通过委托读取(`ChildrenSelector`、`TextSelector`、`ValueSelector`),不使用反射。`SelectedItem`、`SelectedValue` 与 `SelectedPath` 始终保持一致,数据到达之前写入的值会被保留,数据到达后再解析。选项:`LeafOnly`、`ExpandTrigger`、`ShowFullPath`、`PathSeparator`、`IsClearable`、`IsReadOnly`;完整的键盘支持。

## 0.3.1-preview.5 (2026-10-28)

### 新增

- **Audio**(新包 `TKCode.Arc.Audio`、`TKCode.Arc.Audio.Native` 与 `TKCode.Arc.Audio.Browser`):媒体类 Block 使用的 `IAudioPlayer` 抽象,默认静音模拟;桌面经 miniaudio 播放(`ArcAudioNative.Use()`),WebAssembly 经 HTML audio 元素播放(`ArcAudioBrowser.UseAsync()`)。
- **Blocks**:`MediaPlayer`(封面、播放列表、进度条、上一首与下一首、音量与静音)和 `FileUpload`(拖放区、文件列表、进度、校验)。
- **Special**:新增 Cursor 分组,包含 `DotGrid`、`GravityWell` 和 `InkFluid` 三个指针效果。
- **Gallery**:`/demo` 下的 Northstar 仪表盘演示,复刻 uiarc.dev/demo 的十一个页面和登录页;从首页的"查看演示"或顶栏菜单的"演示"进入。

### 修复

- **ArcContentSwap**:控件被切换出去后再次显示不再抛出异常(在 Webhooks 检查面板里切换 Payload 与 Headers 会导致程序崩溃)。
- **Charts**:平均线旁边的坐标刻度保持隐藏,平均值标签不再与它重叠。
- **Webhooks**:Payload 与 Headers 切换后都从第一行开始显示。

## 0.3.1-preview.4 (2026-10-27)

### 新增

- **Terminal**(新包 `TKCode.Arc.Terminal`,net10.0 与 net11.0):`TerminalView` 控件和 libghostty-vt 的托管封装(VT 解析、屏幕状态、选区、输入编码)。原生库随包放在 `runtimes/<rid>/native`,覆盖 Windows、macOS 和 Linux。

## 0.3.1-preview.3 (2026-10-27)

### 新增

- **Blocks**：Analytics、Developer、People、Finance 与 LineCharts 新增约 25 个区块（API 密钥、Webhook、集成、环境变量、团队与角色、指标探索、MRR 瀑布图、同期群留存、分级统计地图、行情终端等），附 Gallery 页面、示例与测试。
- 新增 **RichTextEditor** 与 **ActionSwap** 控件。
- **行动端**：`Dialog`、`Toast`、`ActionSheet`、`Toolbar`、`PullToRefresh`、`Radio` 与 `IconButton`，键盘避让与 Arc 动效。
- **Gallery**：桌面端支持检查更新并设置 macOS Dock 图标；浏览器端通过 HTTP 加载地图数据。

### 变更

- 重做 **Table**、**Editors**、**Selects** 与 **Toggles**。

### 修复

- **TimePicker**、**FilterMenu**：行的空白区域不再响应指针输入 (#20)；**Combobox**：清除后不再打开列表。
- **Password**：显隐选择与输入状态保持一致 (#21)。
- **Gallery**：修复 Windows 上侧边栏搜索框重复提交输入法内容的问题。

## 0.3.1-preview.2 (2026-10-26)

### 新增

- **圆角主题**：新包 `TKCode.Arc.Themes.Corners`（`WithArcCorners(style, scope)`），只通过令牌覆盖为所有 Arc 控件切换直角或缩放圆角；颜色、边框、阴影和动效保持不变。
- **行动端**：`ListGroup` / `ListItem`、`Sheet`、`TextField` 与 `Searchbar`，大标题 `Navbar` 以及更多 `Button` 变体；Gallery 新增列表分组、导航栈与底部面板的页面和示例。
- **Core**：新增更多设计令牌与 `ArcTokens` 辅助方法，用于绑定圆角半径。

### 变更

- **像素主题**：圆角与主题资源改由共享的圆角表重新生成。
- **Blocks**：`WeekCalendar` 使用新的边线令牌绘制边缘。

### 修复

- **Stepper**：当前步骤的光晕不再被裁切 (#19)。

## 0.3.1-preview.1 (2026-10-26)

### 新增

- **移动端**：新包 `TKCode.Arc.Mobile`（`UseArcMobile()`），首批触摸优先控件：`Button`（按压态、44 × 44 触摸目标）、`Switch`、`Page`（页眉、内容与页脚位于安全区内）、`Navbar` 和 `Tabbar`。只依赖 `TKCode.Arc.Core`，有自己的命名空间。尚未在 Android 或 iOS 真机上验证，并且仍会经由 `TKCode.Arc.Core` 间接引入 `Avalonia.Desktop` 与 `AtomUI.Desktop.Controls`。
- **Gallery › Mobile**：新增 Mobile 区，用手机框预览（iPhone 15、Pixel、小屏手机、平板，竖屏与横屏，状态栏、模拟安全区、软键盘占位）。这是桌面上的模拟，不是真机。
- **像素风主题**：新包 `TKCode.Arc.Themes.Pixel`（`UseArcPixelTheme()`）：直角、硬边阴影、受限调色板，明暗两套；像素字体 Silkscreen 与 VT323（SIL OFL）随 `TKCode.Arc.Fonts` 提供（`WithArcPixelFonts()`）。Gallery 的外观面板新增「风格」切换：Arc 或 Pixel。
- **表格 › TreeTable**：带嵌套行、三态选择、保持层级的排序、懒加载子节点与 treegrid 键盘导航的表格。Gallery 用「New」标记新组件，持续 60 天。
- **Core**：边框宽度与圆角的设计 Token（`EdgeThickness`、`FocusEdgeThickness`、`RadiusStep*`、`EdgeThickness*`），主题可以改写它们；所有默认值与原先的取值一致。

### 变更

- **Gallery**（网页）：WebAssembly 宿主重新改为不做提前编译，因为编译版在启动时崩溃。图标地址带上版本号，浏览器会丢弃旧图标。

### 修复

- **Carousel**：计时已耗尽的幻灯片不再不让出线程就再次推进轮播，而是重新开始一个间隔。

## 0.3.0-preview.5 (2026-10-24)

### 新增

- **工作流画布**：新包 `TKCode.Arc.Workflow`（`UseArcWorkflow()`）：`WorkflowCanvas` 显示步骤与连线组成的图并播放运行过程，支持平移缩放、编辑、连线、撤销重做、复制粘贴、节点模板、小地图，500 个步骤的布局约 2 毫秒。另有 `WorkflowNodeCard` 与 `WorkflowZoomControls`。
- **Blocks › 认证**：`SignIn`、`SignupForm`、`LoginSplit`、`LoginCentered`、`LoginImmersive`、`OtpInput`、`OnboardingIllustration` 和 `MultiStepForm`。
- **Core**：`PanZoomTransform`、`WheelRouter` 和 `LayeredGraphLayout`。

### 变更

- **Gallery**（网页）：站点改为 WebAssembly 提前编译，慢速 CPU 上动画更流畅；首次访问下载量更大。

### 修复

- **内存**：许多控件（`TreeView`、`ChatThread`、`Markdown`、图表、`DataGrid`、AI、Projects 和 Special 区块等）在整个生命周期内都监听其显示的数据，使页面一直留在内存中；现在只在位于可视树时监听。`SiteFooter`、`SemanticZoom`、`AgentStatus` 和 Gallery 页面也不再泄漏。
- **菜单**：关闭的面板不再把遮罩留在窗口上。
- **ChatThread**：表情选择器不再向控制台写调试信息。
- **Accordion** 与 **ExpandableCard**：展开时分隔线开销更低，外观不变。
- **Markdown** 与 AI 回答改用 StreamMark `0.1.0`。

## 0.3.0-preview.4 (2026-10-24)

### 新增

- **特别组件 › AI**：`TKCode.Arc.Special` 中的五个智能体界面组件：`AgentStatus`（实时状态胶囊，可展开查看最近的步骤）、`ToolCall` 与 `ToolCallGroup`（显示输入与输出的工具调用行，可批准和重试）、`AgentPlan`（可编辑的计划草稿，批准后成为实时清单）、`AgentTimeline`（在同一时间轴上回放多智能体运行）和 `ContextWindow`（带压缩阈值的 200 格令牌预算网格）。
- **Blocks › 页眉与页脚**：`SiteHeader`、`SiteFooter`、`CtaSection` 和 `NewsletterSignup`，移植自 Arc 的免费区块。
- **Blocks › AI**：模型竞技场（`ModelArena`，两个模型的盲测：流式回答、投票和排行）和文档提取（`DocumentExtraction`，文档旁的表单随模型阅读逐项填写，每个值都链接到其来源文本）。九个 AI 区块现已全部可用。
- **AnnouncementBar**：`DismissalDuration` 让记住的关闭状态在一段时间后失效。

### 变更

- **Gallery**：语言在顶栏有了独立的菜单，首次启动跟随系统语言并会被记住。首页新增友情链接，文档页加载时显示占位内容。

### 修复

- **Combobox**（#9）：聚焦时不再显示深色的环，只把边框变为 `BorderStrong`，与 Arc 一致。
- **Gallery**（#8、#10）：示例不再切掉行内编辑框和焦点环的左侧。
- **Gallery**（#11）：以 NativeAOT 发布的桌面 Gallery 能重新加载文档页和截图。

## 0.3.0-preview.3 (2026-10-23)

### 修复

- **Select**：选项高亮是直角；现在使用主题的选项圆角（14）。
- **Select**：Full 动效级别下，选中后菜单会在字段下方的文字上淡出。现在按文档约定立即关闭；为此 `ArcPopup` 新增了 `IsExitInstant`。Reduced 级别仍然淡出。
- **Combobox、MorphSelect**：在 macOS 上点击输入框可能因 `NSInvalidArgumentException` 导致应用退出。无障碍实时区域不再接收空文本。

## 0.3.0-preview.2 (2026-10-23)

### 新增

- **特别组件**：新包 `TKCode.Arc.Special`（`UseArcSpecial()`）中的五个 AI 动画讲解：`AgentLoop`、`MixtureOfExperts`、`SpeculativeDecoding`、`PromptCache` 和 `ReasoningTree`，基于共用的 `Explainer` 基类。所有数字都由数据计算得出。
- **Blocks**：五个项目区块（`WeekCalendar`、`AvailabilityPicker`、`ProjectBoard`、`ReleaseReadiness`、`KanbanBoard`），六个展示区块（`ActivityTerrain`、`RevenueGlobe`、`CustomerGalaxy`、`SemanticZoom`、`LayoutMorph`、`ExplodedView`），以及首批 AI 区块（模型选择器、智能体记忆、AI 输入框、AI 聊天、AI 回答，以及侧边面板和提示词工作台）。
- **Core**：`ArcSurface.Elevation`（对话框、抽屉、气泡卡片和菜单的内容知道自己位于抬升的界面上）、`RollingDigitsFalloff.None`、新的弹簧、`ArcContentSwap` 模式、`ArcRing`、`WordDiff`、`WordPacer`、`DecoratedTextBlock`，以及另外 23 个 Lucide 图标。
- **Button**：抬升界面上的幽灵按钮现在有清晰可见的悬停和按下填充。
- **特殊输入**：`TokenTextEditor`，令牌作为整体处理的多行编辑器；`MentionInput` 基于它构建。
- **Gallery**：文档站点提供 `llms.txt`、`llms-full.txt`、每个页面的 Markdown 版本，以及供 AI 助手使用的代理技能。

### 变更

- **破坏性变更，仓库迁移**：仓库现在位于 `AIDotNet/TKCode.Arc`，XAML 命名空间随之改变。请把 `xmlns:arc="https://github.com/AtomUICommunity/TKCode.Arc"` 改为 `xmlns:arc="https://github.com/AIDotNet/TKCode.Arc"`（Lucide 命名空间同样处理）。
- **Sidebar**：`ResizeMode` 现在默认为 `Overlay`；设为 `ResizeMode="Push"` 可恢复之前的行为。
- **性能**：动效调度器每帧只推进每个驱动一次，隐藏的循环不再产生开销，缓存模糊效果和文本排版，ActivityTerrain 与 LayoutMorph 大幅提速。
- **Gallery**：WebAssembly 站点在首帧之前少下载约 1.5 MB。

### 修复

- **Tabs**、**PageHeader**、**Breadcrumb**、**ArcContentSwap**、**DataGrid**：模板不再以 `null` 数据上下文构建。
- **Core**：中途离开窗口的内容切换不再恢复为半透明；锚定弹层的阴影重新使用圆角。
- **Sidebar**：从侧栏轨道展开后，内容不再保留第一帧的宽度。
- **Motion**：从 `Transparent` 渐入或渐出填充时不再闪出灰色（`ArcBrushTransition` 使用预乘 alpha 混合）。
- **TagInput**、**Textarea**、**TimePicker**：去掉了粗重的焦点环；移除了 `FieldFrameToken` 的 `FocusRing*` 值。

完整清单见仓库中的 `CHANGELOG.md`。

## 0.3.0-preview.1 (2026-10-22)

### 新增

- **Core**：`ArcZoom.Scale`，一个可继承的附加属性，供缩放窗口内容的应用使用。锚定弹层（菜单、选择器、工具提示、悬停卡片、气泡卡片）绘制在窗口的覆盖层里，位于被缩放的容器之外，因此原先无法跟随缩放；现在它们会按继承到的比例排版。`ArcPopup.Surface` 返回赋给 `Child` 的那个界面元素（弹层现在把它放进一个缩放元素中，因此 `Child` 本身是那个元素）。
- **ExpandableContent**：把 ExpandableText 的截断、切换按钮和动效用在任意内容上，例如可选择的文本、只读编辑器或渲染后的 Markdown。截断停在内容中第一段可见文本的某一行上（`TextBlock`、`SelectableTextBlock`，或实现了新增 `IExpandableLineSource` 的控件）；其他内容按 `Lines × LineHeight` 截断。`ExpandableText` 与 `ExpandableContent` 共用新增的 `ExpandableClamp` 基类。
- **ExpandableText**、**ExpandableContent**：`IsFadeEnabled` 可以关闭最后一行上的渐隐。

### 变更

- AtomUI 锁定为 6.2.8；0.2.0-preview.1 基于 6.2.7 构建。
- **ExpandableText**：折叠时，文本只排版到截断线之后的一行，展开时才完整排版。600 行的文本折叠时测得约 1ms，而不是约 135ms。带有行内控件的文本仍会完整排版，以便截断线以下的链接可以获得焦点。截断现在停在文本自身的行边界上，而不是 `Lines × LineHeight`。
- **ExpandableText**：`Lines`、`IsExpanded`、`MoreLabel`、`LessLabel`、`LineHeight`、`IsOverflowing` 和 `ExpandedChanged` 现在声明在新增的 `ExpandableClamp` 基类上。通过 `ExpandableText` 使用它们的代码不受影响。

### 修复

- **ExpandableText**：随新的数据上下文到来的 `IsExpanded` 变化（例如在回收的项模板中）不再产生动画，也不再滚动页面。
- **Switch**、**Checkbox**：随新的数据上下文到来的值（例如详情视图被复用于下一项时）会立即显示；滑块不再滑动和拉伸，对勾也不再像用户点击过那样画出。
- **Progress**：`Value` 变化但整数百分比不变时，不再重启弹簧，也不再更新读数和无障碍状态。每秒汇报数百次的下载现在每个百分点只更新一次。
- **SegmentedControl** 以及其他带滑动指示条的切换控件：隐藏的控件不再在窗口的每次布局时放置指示条；控件再次显示时才会放置。
- **GlidingIndicator**：描边画笔在帧之间保留，不再每次渲染都新建。
- TreeView 和 JsonViewer：在下次布局之前对行再次做出更改，而第一次更改的行还在关闭过程中，会在 `RowTop` 中抛出 `IndexOutOfRangeException`。面板现在在行变化后立即刷新行的几何信息。

## 0.2.0-preview.1 (2026-10-21)

### 新增

- **目标框架**：库同时面向 `net8.0`，与 `net10.0`、`net11.0` 并列。net8.0 构建需要 StreamMark `0.1.0-alpha.25`，该版本为其包加入了 net8.0。
- **Markdown**（`TKCode.Arc`）：大纲与查找。提供 `GetOutline`、`ScrollToPoint`、`ScrollToAnchor`、`Find` 和 `GetSelectedText`，并有 `IsDocumentReady`、`MatchCount`、`CurrentMatchIndex`、`HasSelection` 属性，以及 `DocumentReady` 和 `SearchChanged` 事件。宿主可以围绕文档搭建大纲侧栏、查找栏和复制操作。
- **RichTextEditor**（`TKCode.Arc`）：`TrySetMarkdown` 导入 Markdown，并返回 `RichTextImportReport`，列出编辑器无法保留的内容（`RichTextImportIssueKind`：标题层级、代码围栏的信息字符串、波浪线围栏、表格等）。
- **DataGrid**（`TKCode.Arc.AdvancedCharts`，仓库内，尚未发布到 NuGet）：单元格渲染器（徽标、进度、链接、图标文字、复选框、操作）、校验规则（必填、范围、最大长度、模式）、条件格式规则、`CellInvoked` 事件、右键菜单事件、CSV 导出选项，以及筛选与布局状态。
- **Blocks**（`TKCode.Arc.Blocks`，仓库内，尚未发布到 NuGet）：命令面板对话框；带值与日期筛选、详情和操作的搜索结果；侧边栏的折叠与调整大小模式；重做的通知中心。

### 变更

- AtomUI 锁定为 6.2.7；0.1.1-preview.1 基于 6.2.6 构建。AtomUI 依赖随 Arc 版本一同变化。
- DataGrid 的 CSV 导出默认会处理电子表格公式（`NeutralizeCsvFormulas`），超过 `MaxPasteCells`（默认 1,000,000 个单元格）的粘贴会被拒绝。
- 在 .NET 8 和 9 上，DataGrid 的自然文本排序使用内置比较器；在 .NET 10 及更高版本上仍使用 `CompareOptions.NumericOrdering`。

### 修复

- `LiveLoop.Start` 在已经在输出帧时提前返回，因此每次指针移动都启动循环的调用方不再每次重新读取门控条件。

## 0.1.1-preview.1 (2026-10-21)

### 新增

- **组件**：Activity、Content、Editors、Illustrations、Media 和 SpecialInputs 分类，以及 ButtonGroup、SplitButton、Card、Reactions、SwipeActions，还有 Color、Date、DateRange 和 Time 选取器。
- **Core**：`MotionTimeline` 与 `LiveLoop` 动效驱动器、`SharedElement` 基础组件、`ArcBlur` 与 `ArcViewport`。
- **Blocks**（`TKCode.Arc.Blocks`）：AppShell 区块（Sidebar、PageHeader、CommandPalette、SearchResults）以及设置区块（SettingsPage、SecuritySettings、BillingOverview、UsageBilling、CancelFlow、SettingsCommand）。
- **AdvancedCharts**（`TKCode.Arc.AdvancedCharts`）：一个新项目，首先提供 DataGrid 控件。
- **图库**
  - 元件页面即其带实时示例的文档页面；每个示例都是一个 `.axaml` 文件，其“代码”标签页显示该源码。
  - 侧边栏新增文档区，按 `Cmd+K` 或 `Ctrl+K` 可在窗口任何位置聚焦搜索。
  - 从 XML 文档生成的 API 表格，附 zh-CN 与 zh-TW 翻译；外壳文本与文档页面提供 en-US、zh-CN 和 zh-TW 版本。
  - 通过 StreamMark `0.1.0-alpha.23` 实现 Markdown 渲染与代码高亮，这是首个可在浏览器中运行的版本。
  - WebAssembly 宿主（`TKCode.Arc.Gallery.Browser`），以及桌面和浏览器宿主的应用图标。
- **发布**
  - 图库的 WebAssembly 镜像在 GitHub 上构建，以 `ghcr.io/atomuicommunity/tkcode-arc-gallery` 发布，并采用 brotli、预压缩文件和浏览器缓存提供服务。
  - 图库桌面应用的发布构建：Windows 与 Linux（未签名），macOS（已签名并完成公证）。
  - 通过 nuget.org 可信发布，从 CI 打包并发布 NuGet 包。
- **工具**：API 文档翻译流程的脚本，以及图标构建器。
- 简体中文版 README 与赞助者部分。

### 变更

- 各分类的共享辅助代码由 Core 的共享基础组件取代。
- 图库页面从按分类编写的 C# 页面迁移为 Markdown 文档页面与 `.axaml` 示例。
- 为许多控件的公共属性和事件补充了 XML `<summary>` 文本；它们会填充图库的 API 表格。

### 修复

- 动效：等待暂停的循环可能让渲染器空闲且帧请求挂起；现在帧会持续产生。
- HoldToConfirm、ConfirmMorph（长按模式）、Tabs 面板与 Carousel 视口在复用裁剪区域时没有使被裁剪的视觉元素失效，因此长按填充不会移动，且增长中的面板或调整大小后的轮播会保留过期的裁剪区域。
- Countdown：静止的滚轮会被绘制为普通字形，使滴答作响的表盘帧时间减半。
- 当 XAML 将 `Minimum` 设得高于当前 `Maximum` 时（例如 `Minimum="360" Maximum="900"`），Slider 与 ElasticSlider 会因 `Math.Clamp` 抛出异常。
- 切换选中的标签页时，Tabs 不再滚动其所在的页面；标签列表会自行显示选中的标签页。
- 图库浏览器宿主：为 WebAssembly 构建原生 Skia，发布时跳过裁剪。

### 从 0.1.0-preview.1 升级

- 请将所有 TKCode.Arc 包同时更新到相同版本。
- 新增的分类与控件除 `UseArc()` 外无需额外设置。区块与 DataGrid 需要各自的注册（`UseArcBlocks()`、`UseArcAdvancedCharts()`）以及项目引用，详见**安装**。

## 0.1.0-preview.1 (2026-10-20)

首个预览版本。
