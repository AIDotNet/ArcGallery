---
title: 点阵加载器
summary: 六种点阵图案加载器：等待时播放动态图案，收到进度后按图案顺序平滑填充，完成时由圆点绘出对勾或叉号。
source-hash: 33eead6de8dd
---

<Demo name="Preview" />

## 何时使用

`DotMatrixLoader` 在固定尺寸的方形点阵（默认 7 × 7）内完整呈现一次操作的整个生命周期。任务进度未知时，它播放六种标志性图案之一（`Wave`、`Spiral`、`Rain`、`Ripple`、`Snake` 或 `Scan`）；一旦传入确定进度 `Progress`（`0..1`），圆点会无缝衔接到同一图案的填充顺序中——`Wave` 自左向右推进、`Spiral` 像指针一样从 12 点顺时针扫过、`Rain` 像水槽一样自底向上蓄满、`Ripple` 由中心向外扩散成圆盘、`Snake` 由外向内逐圈收拢、`Scan` 像打印机一样逐行扫描。任务结束时，非图标圆点从中心淡出，同时沿笔画顺序点亮对勾（`Success`）或带阻尼水平抖动的叉号（`Error`）。

- **同步、索引、上传或模型执行卡片**：初始为不确定等待，随后流入真实进度百分比，最终落定为明确结果。
- **空状态、启动面板与紧凑状态徽章**：相比普通旋转圈，几何点阵更具辨识度与信息层次。
- **可复用的请求指示器**：在同一占位内循环切换 `Idle`、`Loading`、`Success` 和 `Error`，绝不引发布局抖动。

## 何时不用

- **14–20 px 的极小行内按钮图标**：低于约 28 px 时点阵细节难以分辨，请改用 `MorphLoader` 或 `Spinner`。
- **结构化卡片或列表的内容占位**：请使用 `Skeleton` 或 `SkeletonMorph` 预留版面。
- **包含多个独立步骤与操作的长流程**：请改用步骤条或任务列表。

## 用法

选定一种 `Variant`，再由业务状态驱动 `Status` 与可选的 `Progress`。总量未知前保持 `Progress` 为 `null`；提供 `0..1` 数值后，点阵会直接从当前运动位置平滑过渡到对应填充顺序，不会跳变。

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
SyncLoader.Progress = null; // 连接期间保持不确定动画

await foreach (var fraction in syncClient.RunAsync(cancellationToken))
{
    SyncLoader.Progress = fraction; // 平滑衔接为 Spiral 顺时针填充
}

SyncLoader.Status = DotMatrixLoaderStatus.Success;
SyncLoader.Settled += (_, e) =>
{
    // 对勾或叉号绘制、抖动及色彩渐变全部稳定后触发。
    statusText.Text = e.Status == DotMatrixLoaderStatus.Success ? "Up to date" : "Retry sync";
};
```

`DotMatrixLoader` 继承自 Avalonia 的 `Control` 并在 `Render` 中自绘，没有控件模板。它位于 `TKCode.Arc.Special` 包中：请在 `UseArcControls()` 旁边调用 `UseArcSpecial()` 注册。

### 图案与填充顺序

| 图案 | 不确定态动效 | 确定态填充顺序（`Progress` 0 → 1） |
|---|---|---|
| `Wave`（默认） | 斜向波浪横穿点阵 | 自左向右逐列填充 |
| `Spiral` | 双旋臂绕中心旋转 | 像时钟指针般从 12 点顺时针扫过 |
| `Rain` | 各列以独立速度落下光雨拖尾 | 自底向上逐行蓄满 |
| `Ripple` | 同心波纹自中心向外扩散 | 自中心向外生长为圆盘 |
| `Snake` | 多条贪吃蛇沿同心方环交替绕行 | 由最外圈向中心逐圈收拢 |
| `Scan` | 水平扫描光束带余晖上下往返 | 像打印机一样自上而下逐行填满 |

### 尺寸、网格密度与标签

使用 `SizePreset`（`Small` = 32 px、`Medium` = 48 px、`Large` = 64 px、`ExtraLarge` = 96 px），或直接设置 `Size` 覆盖预设。`GridSize` 可将每边点数调整在 5 到 15 之间（默认 7，即 49 个圆点）。开启 `ShowLabel="True"` 可在点阵下方（`Bottom`）或右侧（`Right`，由 `LabelPlacement` 控制）显示当前状态文本（`Label`、`SuccessLabel`、`ErrorLabel` 或 `IdleLabel`）。

<Demo name="Sizes" />

```xml
<arc:DotMatrixLoader Variant="Ripple"
                     SizePreset="Large"
                     Progress="0.65"
                     ShowLabel="True"
                     LabelPlacement="Right"
                     Label="Uploading assets" />
```

### 颜色

活跃圆点使用 `AccentBrush`（默认跟随主题 `Accent` 令牌，未设置时回退到 `Foreground`）。结果态会在 240 ms 内通过 OKLab 色彩空间平滑过渡到 `SuccessBrush`（`Success` 令牌）或 `ErrorBrush`（`Danger` 令牌）。设置 `InactiveBrush` 可单独指定背景轨道点的颜色。

### 最佳实践

- 在同一产品中保持统一的 `Variant`，让用户熟悉其进度填充方向。
- 当加载器位于已自行播报状态的按钮、提示条或面板内部时，设置 `IsDecorative="True"`。
- 重试时直接复用同一控件实例：将 `Status` 切回 `Loading` 会将对勾或叉号圆点平滑释放回活跃图案。

## API 参考

<!-- api: DotMatrixLoader -->

枚举与事件参数：

| 类型 | 值 / 属性 |
|---|---|
| `DotMatrixLoaderVariant` | `Wave`（默认）、`Spiral`、`Rain`、`Ripple`、`Snake`、`Scan` |
| `DotMatrixLoaderStatus` | `Loading`（默认）、`Success`、`Error`、`Idle` |
| `DotMatrixLoaderSize` | `Small`（32 px）、`Medium`（48 px，默认）、`Large`（64 px）、`ExtraLarge`（96 px） |
| `DotMatrixLabelPlacement` | `Bottom`（默认）、`Right` |
| `DotMatrixLoaderSettledEventArgs` | `Status`（`DotMatrixLoaderStatus`） |
| `DotMatrixLoaderStatusChangedEventArgs` | `OldStatus`（`DotMatrixLoaderStatus`）、`NewStatus`（`DotMatrixLoaderStatus`） |

## 无障碍

- 不可聚焦且不拦截指针命中（`Focusable="False"`、`IsHitTestVisible="False"`）。
- 实现 `IRangeValueProvider`（0–100）。在 `Loading` 或 `Idle` 状态下暴露 `ProgressBar` 角色且关闭实时播报（避免多加载器页面嘈杂），通过 `Value` 与状态文本反馈进度百分比。
- 进入 `Success` 或 `Error` 后切换为 `Image` 角色并启用 `Polite` 实时区域，播报一次 `SuccessLabel` 或 `ErrorLabel`。
- 结果从不只依赖颜色：成功与失败会形成清晰的对勾与叉号图形。
- `IsDecorative="True"` 将控件从辅助技术树隐藏（`AccessibilityView.Raw`）并静默所有播报。

### 键盘

`DotMatrixLoader` 是被动状态指示器，不接收键盘交互。

## 动效

- 每个圆点的过渡都从当前状态连续衔接且每帧零堆分配：切换 `Variant`、从不确定态交接到确定态 `Progress`、推进填充顺序以及进出 `Idle` 全部由临界阻尼弹簧驱动。
- 进入 `Success` 或 `Error` 时，非图标圆点在 130 ms 内自中心向外淡出，图标圆点沿笔画依次落位（对勾每点间隔 45 ms，叉号 30 ms）并带有约 8% 的轻柔落地回弹。`Error` 在 60 ms 停顿后附加 420 ms 阻尼水平抖动，颜色则在 240 ms 内于 OKLab 空间渐变。
- 当处于 `Idle`、结果已落定、控件隐藏或滚出视口时，`LiveLoop` 自动停止帧循环。

| 变化 | 完整 | 减少 | 关闭 |
|---|---|---|---|
| 加载图案 | 连续 60 fps 动画 | 停留在代表性姿态并平滑呼吸透明度 | 静止的代表性姿态 |
| 图案或进度变化 | 弹簧过渡与扫动 | 立即更新 | 立即更新 |
| 成功 / 失败结果 | 中心淡出、笔画依次绘制、轻弹、错误抖动与 240 ms OKLab 变色 | 立即切换图形与颜色，无抖动 | 立即切换图形与颜色 |

## 响应式行为

- `ShowLabel="False"`（默认）时控件严格占据 `Size × Size` 正方形，切换图案、填充进度或展示结果时均不引起周围布局重排。
- 点阵基于 70 × 70 矢量视口按任意像素尺寸等比缩放；默认 7 × 7 网格在 32 至 96 px 之间观感最佳。
- 开启 `ShowLabel="True"` 时，测量尺寸会自动包含下方（`Bottom`）或右侧（`Right`）的单行标签。

## 相关组件

- `MorphLoader`：适合按钮与表格行内的 16–32 px 紧凑线条加载器。
- `Progress`：适合带数字读数的线性确定进度条。
- `Skeleton` 与 `SkeletonMorph`：适合页面内容加载前的骨架占位。

| 组件 | 适用场景 |
|---|---|
| `DotMatrixLoader` | 单个点阵内依次呈现不确定等待、确定填充与对勾/叉号结果 |
| `MorphLoader` | 16–32 px 尺寸的行内紧凑加载指示 |
| `Progress` | 需要宽条形进度展示或明确阶段说明时 |
