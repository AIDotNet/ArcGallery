---
title: Gradient mesh
summary: 实时交互式网格渐变编辑器与背景渲染器：拖动色点、调节扩散与胶片颗粒、无缝漂移动画，并导出为 CSS 或 2400px PNG。
source-hash: b61cd1ac4ed7
---

<Demo name="Preview" />

## 何时使用

`GradientMesh` 将直接操控的网格渐变编辑器与零装饰的动态背景渲染器合二为一。各个色点按列表顺序自底向上以平滑步进（smoothstep）径向色斑在线性光空间中叠画于 `BaseColor` 之上，并叠加可选的胶片颗粒与 20 秒无缝利萨如（Lissajous）漂移循环。

- **创意工具与主题工作室**：让用户在画布上直接拖动色点雕塑多点渐变，调节扩散范围与颗粒感，从内置色板或 HSV / 十六进制取色器选色、随机生成和谐方案，并一键导出可直接使用的 CSS 或 2400 × 1600 高清 PNG。
- **首屏横幅与氛围背景**：切换为 `Mode="Background"` 即可去除手柄、边框与悬浮检查器，在标题、卡片或引导页后方渲染不拦截指针事件的实时动态渐变。
- **随状态呼吸的氛围层**：在 `Background` 模式下替换 `Points` 或 `BaseColor`，所有色点都会在 OKLab 色彩空间中平滑滑移并自然变色。

## 何时不用

- **简单的双色渐变填充或微弱分隔底纹**：直接使用 Avalonia 内置的 `LinearGradientBrush` 或 `RadialGradientBrush` 更轻量直观。
- **真实摄影背景或实拍视频**：请使用 `ArcImage` 或 `VideoSurface`。
- **精确的数据可视化**：网格渐变表达的是氛围而非数值读数，展示数据请使用图表组件。

## 用法

`GradientMesh` 作为独立包 `TKCode.Arc.GradientMesh` 发布，不需要网格渐变渲染器的应用不会引入额外体积。安装 `TKCode.Arc.GradientMesh` 后，在 `UseArc(...)` 中与 `UseArcControls()` 一同调用 `UseArcGradientMesh()` 注册：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcGradientMesh());
```

直接放置不带额外属性的 `<arc:GradientMesh />` 即可启动完整的 `Editor` 体验：内置五个精选色点（`Ink`、`Iris`、`Vermillion`、`Apricot`、`Rose`）、暖奶油底色（`#F8EFE4`）、30% 胶片颗粒、实时漂移、44 px 可拖动手柄、画布操作提示与底部毛玻璃悬浮检查器。

```xml
<arc:GradientMesh Label="Hero gradient mesh"
                  BaseColor="#F8EFE4"
                  Grain="0.3"
                  IsAnimated="True"
                  Speed="1"
                  MaxPoints="8" />
```

### 编辑交互

在默认的 `Mode="Editor"` 模式下：

- **拖动**画布上的任意色点手柄即可移动对应色斑（按住期间该点的漂移会自动静置，松手后平滑融入漂移轨道）。
- **双击**画布空白区域可在点击处新增色点（最多 `MaxPoints` 个，范围 `2`–`8`）；**单击**空白处可选中底色 `BaseColor`（`SelectedPointIndex = -1`）。
- 在色点手柄上**滚动鼠标滚轮**可放大或收紧该点的扩散范围 `Spread`（`0.15`–`1.2`），画布上会同步绘制虚线影响范围椭圆。
- 使用**悬浮毛玻璃检查器**可在当前色点与 `BaseColor` 之间切换编辑目标，从 `Palette`（默认为 `DefaultPalette` 的 9 个命名色卡）或自定义 HSV / 十六进制取色面板选色，调节 `Spread` 与 `Grain`，开关 `Drift`（`IsAnimated`），删除色点（最少保留 2 个），点击 `Randomize` 随机变形，或点击 **Copy CSS** / **Save PNG** 导出。
- `Hint` 会在首次编辑前于画布上方显示提示胶囊；将其设为 `""` 可从一开始隐藏。

### 背景模式

设置 `Mode="Background"` 可让实时渐变边到边铺满容器，去除手柄、检查器、提示胶囊、边框、圆角与阴影。在 `Background` 模式下，控件会将 `IsHitTestVisible` 设为 `False` 并从无障碍树中隐藏，替换 `Points` 或 `BaseColor` 时会按槽位平滑过渡到新方案。

<Demo name="BackgroundMode" />

将背景网格放入带裁切的容器（例如圆角 `Border` 内的 `Grid`），即可继承面板圆角并自然置于常规控件下方：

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

### 代码控制与导出

可以直接绑定或设置 `Points`（按自底向上顺序排列）、`BaseColor`、`Grain`、`IsAnimated`、`Speed`、`IsPaused` 与 `SelectedPointIndex`，或调用 `AddPoint`、`RemovePoint`、`Randomize` 与 `GetSnapshot`。每次保存设计变更后都会触发 `Changed` 事件并附带不可变的 `GradientMeshValue` 快照。

导出方面，`ExportCss()` 生成完整可用的 CSS（包含多层平滑 `radial-gradient`、`@property` 与按 `20 / Speed` 秒循环的 `@keyframes gradient-mesh-drift`、`prefers-reduced-motion` 保护，以及 SVG `feTurbulence` 胶片颗粒伪元素）。`ExportPngBytes(width, height)` 采用纯托管的 RFC 2083 24 位 RGB PNG 编码器（默认 `2400 × 1600`），不依赖任何原生图像编解码库，在桌面端、移动端、浏览器 / WebAssembly 与无头环境下表现完全一致。`CopyCssAsync()` 与 `SavePngAsync()` 还会引发 `Exported` 事件；在事件处理程序中设置 `e.Handled = true` 即可接管保存逻辑而不弹出系统文件对话框。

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

### 最佳实践

**建议**

- 将 `Points` 数量控制在 3 到 6 个并分散排布，让色斑融合通透明快而不发灰。
- 在 `Mode="Background"` 上叠放文字时，确保整个漂移周期内文字都满足 WCAG 对比度（随浅色 / 深色主题切换配套色板，或将文案放在半透明表面上）。
- 在阅读区域后方使用 `IsPaused="True"` 或将 `Speed` 调至 `0.4`–`0.7`，保持背景柔和克制。
- 为自定义的 `GradientMeshSwatch` 与 `GradientMeshPoint` 填写可读的 `Name`，方便读屏软件清晰播报。

**避免**

- 在仅作装饰背景的场景中使用 `Editor` 模式；需要交互编辑时用 `Editor`，纯背景则用 `Background`。
- 在低功耗设备上同时运行多个全屏动画网格，静态或暂停状态已足够时可暂停漂移。

## API 参考

<!-- api: GradientMesh -->

## 无障碍

- 在 `Editor` 模式下，`GradientMesh` 暴露为由 `Label`（默认 `"Gradient mesh"`）命名的 `Group`；画布暴露为 `Image`，汇总当前色点数量、各色点名称、底色与颗粒百分比；礼貌模式实时区域会在拖动、微调、扩散调节、增删色点、随机与导出时播报结果。
- 每个色点手柄都是 `44 × 44 px` 的可聚焦切换按钮（`Button`），播报序号、色名、百分比坐标与扩散值（例如 `"Point 1, Ink, 10% across, 92% down, spread 78%"`）。指针聚焦不显示焦点环；键盘聚焦显示与 `AccentBrush` 选中环清晰区分的焦点环。
- 检查器中的色板条是支持漫游焦点的单选色卡组，每个色卡按其 `Name` 播报。
- 在 `Background` 模式下，控件与画布的 `IsControlElement` 和 `IsContentElement` 均为 `false`，向屏幕阅读器完全隐藏装饰性背景。
- 开启 `ReduceTransparency` 时，悬浮毛玻璃检查器会自动切换为不透明表面。

### 键盘交互

| 按键 | 操作 |
|---|---|
| Tab / Shift+Tab | 在色点手柄与检查器控件之间移动焦点。 |
| 方向键（色点手柄聚焦时） | 按画布尺寸的 `1%` 微调色点位置（按住 `Shift` 为 `10%`，按住 `Alt` 为 `0.25%`）。 |
| `+` / `-` 或 `]` / `[`（色点手柄聚焦时） | 将色点 `Spread` 增大或减小 `5%`。 |
| Delete / Backspace（色点手柄聚焦时） | 在色点数量大于 2 时删除当前聚焦的色点。 |
| Escape（色点手柄聚焦时） | 选中底色 `BaseColor`（`SelectedPointIndex = -1`）并将焦点移至检查器目标按钮。 |
| Enter 或 Space（色点手柄聚焦时） | 选中当前色点。 |
| 方向键 / Home / End（色板条内） | 在色板色卡间移动并立即应用选中的颜色。 |

## 动效

- 单个共享 `LiveLoop` 统一驱动临界阻尼的位置 / 扩散 / 绽放弹簧、OKLab 颜色平滑追随以及 20 秒无缝利萨如漂移（每周期 `20 / Speed` 秒），通过双缓冲可复用位图实现零逐帧分配，并仅用 `TranslateTransform` 更新手柄位置，不触发布局。
- 新增色点会从零半径平滑绽放；移除色点会优雅收缩消失；`Randomize()` 与 `Background` 模式下的动态换色会在位置、扩散与 OKLab 颜色上同步形变过渡。
- 拖动某个色点手柄时，该点的自主漂移会平滑归零以精准跟手，松手后再柔和融入漂移轨道。
- 在减弱或关闭动效模式下，漂移停止、检查器中的 Drift 开关变为禁用，编辑、随机与配色切换均立即到位。

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 利萨如漂移 | 连续 20 s 无缝循环（`20 / Speed` s） | 静止画面（Drift 开关禁用） | 静止画面（Drift 开关禁用） |
| 拖动、改色、增删色点 | 临界阻尼弹簧与 OKLab 色彩平滑过渡 | 立即更新 | 立即更新 |
| `Randomize` / `Background` 切换 | 位置、扩散、底色与各色点平滑形变 | 立即更新 | 立即更新 |
| 画布提示隐藏 | 平滑淡出 | 立即隐藏 | 立即隐藏 |

## 响应式行为

- 在 `Editor` 模式下，容器宽度达到 `640 px` 及以上时画布保持 `16:9` 比例（最小高度 `280 px`），毛玻璃检查器悬浮于画布底部。
- 宽度低于 `640 px` 的紧凑断点（`:compact`）时，画布切换为 `1:1` 正方形（紧凑密度下最小高度 `220 px`），检查器以不透明表面停靠在画布下方，色板条自动折行独立占行，确保触控目标舒适。
- 在 `Background` 模式下，渐变边到边拉伸填满父容器分配的任意尺寸，并在窗口调整大小时对渲染缓冲重建进行防抖处理。

## 相关组件

- `GlassCard` 在 `GradientMesh` 等丰富动态画面上方绘制带边缘高光的毛玻璃卡片。
- `VideoSurface` 在需要真实动态视频素材时于控件下方循环播放静音视频。
- `InfiniteMoodboard` 提供可自由抛动探索的无限二维照片与视觉灵感画布。

| 组件 | 适合的场景 |
|---|---|
| `GradientMesh` | 实时可编辑多点网格渐变或平滑动态色彩背景 |
| `GlassCard` | 浮于丰富背景之上的半透明毛玻璃前景卡片 |
| `VideoSurface` | 置于界面下方的循环实拍视频背景 |
| `InfiniteMoodboard` | 自由漫游的空间照片与参考画布 |
