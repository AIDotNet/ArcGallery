---
title: 界面缩放导览
summary: 随滚动驱动的产品导览区块：以平滑的对数镜头从完整工作区推近至图表、单个数据峰值与关联讨论，并同步切换字幕与可点击缩放胶囊。
source-hash: d0b5fd24d195
---

<Demo name="Preview" />

## 何时使用

`ZoomIntoUi` 让读者无需在多张割裂的截图中来回切换，即可在不同倍率下浏览同一产品界面。随着页面滚动或点击缩放胶囊，临界阻尼镜头以对数倍率缩放并配合反比例焦点平移，使目标区域笔直移向画面中央，同时聚光暗角、浮动标注芯片与方向感字幕同步切换。

- **产品功能深入导览**：从完整工作台一路推近到单个核心指标、曲线峰值或批注。
- **发布页产品展示**：用一次连贯的矢量缩放体验取代三张分散的静态截图。
- **自定义界面讲解**：通过 `CustomScreenContent` 将镜头推近到你自己的 Avalonia 视图中。

## 何时不用

- **展示多个互不相关的产品页面**：每一步对应完全不同画面时，请使用 `ScrollStory` 或 `Carousel`。
- **需要在舞台内填写复杂表单**：缩放舞台用于观察和讲解，不适合承载数据录入交互。
- **需要同时并排对比多项特性**：请使用 `FeatureBento` 或 `SpotlightGrid`。

## 用法

`ZoomIntoUi` 位于 `TKCode.Arc.Blocks.Marketing` 包中（通过 `UseArcBlocksMarketing()` 注册，也已包含在聚合包 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。不配置站点时，它会展示内置矢量仪表盘的四步导览（`1.0×` 全览、`1.85×` 营收趋势、`3.8×` 5 月 11 日峰值以及 `2.15×` 关联团队讨论）。

```xml
<arc:ZoomIntoUi Heading="From full workspace to single signal"
                Subtitle="Scroll or pick a zoom level to glide straight to the breakout metric." />
```

### 自定义画面与缩放站点

为 `CustomScreenContent` 传入任意 Avalonia 视图即可替换内置矢量仪表盘，并为 `Stops` 指定 `ZoomIntoUiStop` 列表。每个站点可配置 `Id`、`Eyebrow`、`Badge`、`Title`、`Description`、`Zoom`（`0.25` 到 `8.0`）、归一化焦点坐标 `FocusX` / `FocusY`（`0` 到 `1`）、浮动标注芯片的 `CalloutLabel` / `CalloutValue`，以及 `IsEnabled` 和 `IsVisible`。使用内置仪表盘时，`Target`（`"screen"`、`"chart"`、`"peak"` 或 `"insight"`）还会高亮对应面板。

<Demo name="CustomScreen" />

```csharp
tour.Stops =
[
    new ZoomIntoUiStop
    {
        Id = "overview",
        Eyebrow = "01 · Pipeline",
        Badge = "1.0×",
        Title = "Full release overview",
        Description = "See cluster health, canary latency and verification together.",
        Zoom = 1.0,
        FocusX = 0.50,
        FocusY = 0.50
    },
    new ZoomIntoUiStop
    {
        Id = "canary",
        Eyebrow = "02 · Latency",
        Badge = "2.2×",
        Title = "Inspect canary performance",
        Description = "Fly into the telemetry card to highlight edge p95 impact.",
        Zoom = 2.2,
        FocusX = 0.24,
        FocusY = 0.64,
        CalloutLabel = "Edge p95",
        CalloutValue = "14 ms"
    }
];
```

### 滚动联动与代码导航

- `TracksScroll`（默认 `true`）会将祖先 `ScrollViewer` 的滚动位置（无滚动祖先时则响应滚轮）映射到 `Progress`（`0` 到 `1`）。将其设为 `False` 可仅由属性绑定、步骤胶囊或键盘驱动 `Progress` 与 `SelectedIndex`。
- 可在代码中调用 `GoToStop(index)`、`NextStop()` 或 `PreviousStop()`，并监听 `ActiveStopChanged` 或 `SelectionChanged`（`ZoomIntoUiStopChangedEventArgs`）。
- 设置 `ShowStepControls="False"` 可隐藏步骤胶囊；同时省略 `Heading` 与 `Subtitle` 会自动收起标题区。

## API 参考

<!-- api: ZoomIntoUi -->

## 无障碍

- 整个区块及其可聚焦舞台区域均以 `Label` 命名；`Heading` 暴露为二级标题。
- 装饰性矢量产品舞台标记为 `AccessibilityView.Raw`，而每个缩放步骤胶囊均为可聚焦按钮，以对应站点的 `Title` 命名。
- 通过胶囊、键盘快捷键或代码切换站点时，礼貌实时区域会播报该站点的标题与说明。

### 键盘

| 按键 | 操作 |
|---|---|
| `Left` / `Up` / `PageUp` | 切换到上一个可用站点。 |
| `Right` / `Down` / `PageDown` | 切换到下一个可用站点。 |
| `Space`（舞台聚焦时） | 前进到下一个可用站点。 |
| `Home` / `End` | 跳到第一个或最后一个可用站点。 |
| `1`–`9` | 直接跳到对应序号的可用站点。 |

## 动效

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 镜头推拉 | 在 `LiveLoop` 上由临界阻尼弹簧（0.46 秒视觉时长）驱动对数缩放、反比例焦点平移以及 14% 站点停留 | 在离散站点姿势间直接切换，不做连续推拉 | 立即跳转至目标姿势 |
| 字幕切换 | 随前进或后退方向滚动切换（`ArcContentSwap`） | 立即切换 | 立即切换 |
| 步骤胶囊 | 快速背景与透明度过渡 | 瞬时过渡 | 立即 |

## 响应式

- 断点跟随区块自身宽度并与 `CompactWidth`（默认 `560` px）比较。
- 宽度小于 `CompactWidth`（`:compact`）时，外边距从 `(24, 64)` 收紧为 `(16, 40)`，舞台视口高度从 480 px 调整为 300 px，底部字幕栏内边距从 `(24, 20)` 调整为 `(16, 14)`，步骤胶囊移至字幕上方并等宽拉伸铺满。

## 相关组件

- `ScrollStory`：将滚动叙事步骤与不同的视觉场景并排展示。
- `ExplodedView`：将单个界面拆解为透视叠层。
- `ManifestoScroll`：纯大字排版驱动的滚动叙事区块。
