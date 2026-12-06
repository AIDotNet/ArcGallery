---
title: 手势引导
summary: 交互式手势教学轮播：在可操作的迷你界面上配合动态手势教练，依次教授左滑归档、长按预览、双击点赞和下拉刷新。
source-hash: 960a7190df3b
---

<Demo name="Preview" />

## 何时使用

`GestureOnboarding` 让用户在引导卡片内直接动手练习隐藏的触控与指针手势。每一页都将一个 10:9 的真实可交互迷你界面（可左滑的收件箱行、可长按的相册图块、可双击的图文动态、可下拉刷新的动态流）与半透明动态手势教练配对，无缝循环演示完整动作。一旦用户触碰或点击舞台，教练立即退让；完成手势后当前步骤自动勾选、进度环推进，并在开启自动翻页时滑向下一页，最终以完成总结页收尾。

- **重度依赖触控、平板或触控板的应用首次引导**：直观教会左滑归档、长按预览等非显性手势。
- **新功能发现卡片与版本导览**：用可亲手尝试的舞台替代静态插图。
- **设置中的手势帮助弹窗**：让用户随时重放并按自己的节奏复习手势。

## 何时不用

- **纯图文功能介绍或营销轮播**：使用常规轮播或弹窗卡片即可。
- **多字段初始化表单**（注册、权限授予、团队邀请）：应使用分步向导或表单流程。
- **所有操作都由可见按钮直接呈现的应用**：没有隐藏手势时不要在启动阶段增加引导阻力。

## 用法

零配置放置 `GestureOnboarding` 即可开箱获得全部四页精选手势教学。

```xml
<arc:GestureOnboarding x:Name="Onboarding"
                       Label="Workspace gesture tour"
                       AutoAdvance="True"
                       ShowSkip="True" />
```

```csharp
Onboarding.StepCompleted += (_, e) =>
{
    analytics.Track("gesture_learned", e.Step.Id);
};
Onboarding.Completed += (_, _) =>
{
    preferences.MarkOnboardingSeen();
};
```

`GestureOnboarding` 位于 `TKCode.Arc.Special` 包中：请在 `UseArcControls()` 旁边调用 `UseArcSpecial()` 注册。可通过 `Next()`、`Previous()`、`GoTo(index)`、`CompleteCurrentStep()`、`Reset()` 从代码控制流程，或对 `CurrentIndex` 与 `IsCompleted` 进行双向绑定。

### 内置手势与自定义步骤

当 `Steps` 为 `null` 或空集合时，控件自动使用 `GestureOnboarding.CreateDefaultSteps()`。可在代码中传入自定义的 `GestureOnboardingStep` 列表，以仅保留应用支持的手势、调整顺序或本地化标题、说明、提示与完成徽章。

```csharp
Onboarding.Steps =
[
    new GestureOnboardingStep(
        id: "archive",
        gesture: GestureKind.Swipe,
        title: "Swipe to archive",
        description: "Drag a thread left past the mark to file it out of your inbox.",
        hint: "Swipe the message left",
        completedLabel: "Archived",
        label: "Swipe"),
    new GestureOnboardingStep(
        id: "refresh",
        gesture: GestureKind.PullToRefresh,
        title: "Pull to refresh",
        description: "Pull the feed downward until the ring arms, then release.",
        hint: "Pull the feed down",
        completedLabel: "Updated",
        label: "Refresh")
];
```

| 手势（`GestureKind`） | 交互迷你界面 | 完成方式 |
|---|---|---|
| `Swipe` | 收件箱消息列表 | 将未读消息向左拖过阈值（或向左轻甩） |
| `PressAndHold` | 相册图片网格 | 按住高亮照片 600 ms 直到圆环填满 |
| `DoubleTap` | 社交照片卡片 | 在照片任意位置 450 ms 内连续轻点两次 |
| `PullToRefresh` | 动态信息流 | 顶着橡皮筋阻力向下拉过触发线并松手 |

### 调节教练与流程

- `AutoAdvance`（默认 `true`）在手势完成后停顿 1.3 秒自动滑向下一页；设为 `false` 可让用户停留在成功状态并手动翻页。
- `CoachDelay`（默认 2.4 秒）控制一次未完成的尝试后手势教练再次浮现前的等待时长。
- `Speed`（默认 `1.0`）调节教练播放倍率；设为 `0` 或开启 `IsPaused="True"` 会将手势教练定格在每个手势的经典关键帧，同时保留全部交互练习。
- `ShowSkip` 与 `ShowProgress` 控制跳过按钮与步骤列表/进度环的显隐；`AccentBrush` 可统一覆盖水波纹、轨迹线、进度环、点赞桃心与完成对勾的强调色。

### 最佳实践

- 只纳入产品真实支持的手势——两到三页聚焦练习比冗长导览更有效。
- 保持 `ShowSkip="True"`，避免熟悉产品的用户被困在引导流程中。
- 同时监听 `Skipped` 与 `Completed` 以可靠持久化引导状态。

## API 参考

<!-- api: GestureOnboarding -->

<!-- api: GestureOnboardingStep -->

枚举与事件参数：

| 类型 | 值 / 属性 |
|---|---|
| `GestureKind` | `Swipe`、`PressAndHold`、`DoubleTap`、`PullToRefresh` |
| `GestureOnboardingStepCompletedEventArgs` | `Step`（`GestureOnboardingStep`）、`Index`（`int`） |
| `GestureOnboardingSelectionChangedEventArgs` | `OldIndex`（`int`）、`NewIndex`（`int`）、`OldStep`（`GestureOnboardingStep?`）、`NewStep`（`GestureOnboardingStep?`） |

## 无障碍

- 整个轮播是以 `Label` 命名的分组；10:9 练习舞台是可聚焦的按钮（`IInvokeProvider`），其无障碍名称说明当前页与操作目标，帮助文本同时介绍手势和等效键盘按键。
- 宽屏步骤列表与窄屏圆点条均作为标签栏（`Tab` / `TabItem`，实现 `ISelectionItemProvider`），播报每步序号、名称及 `"done"` 完成状态。
- 翻页、单步完成与整套引导结束都会通过隐藏的礼貌型实时区域（`PART_Status`）播报。
- 舞台、步骤标签与操作按钮在键盘导航时均绘制清晰的焦点环。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` | 在练习舞台、步骤列表/圆点与上一步 / 跳过 / 下一步 / 重放按钮之间移动 |
| 在左滑舞台按 `←` / `Delete` / `Backspace` | 归档未读消息 |
| 在长按舞台按住 `Space` / `Enter`（`Escape` 关闭） | 填满长按圆环并打开快速预览 |
| 在双击舞台连按两次 `Enter` / `Space` | 触发桃心爆发并点赞动态 |
| 在下拉刷新舞台按 `↓` / `Enter` / `Space` | 触发刷新并滑入新动态行 |
| 在步骤列表或圆点条按方向键 / `Home` / `End` | 在可用步骤间切换 |
| 在轮播其他位置按 `←` / `→` | 切换上一页或下一页 |
| `Escape` | 若快速预览已打开则关闭它，否则在 `ShowSkip` 开启时跳过当前页 |

## 动效

- 单一共享的 `LiveLoop`（启用视口追踪，滚出屏幕自动暂停）以零每帧堆分配驱动全部物理动效：平滑弹簧轮播滑动、保留释放速度的左滑抛出与行高收拢、径向长按填环与欠阻尼预览浮起、以触点为中心的桃心弹跳、带旋转刷新弧线的橡皮筋下拉，以及附带分段拖尾和同心触控涟漪的玻璃态手势教练。
- 用户开始交互的瞬间，教练沿阻尼弹簧迅速淡出；若尝试未完成，则在等待 `CoachDelay` 后重新淡入演示。
- 整套引导完成时，总结页的对勾徽章在 420 ms 内沿笔画绘制显现。

| 变化 | 完整 | 减少或暂停 | 关闭 |
|---|---|---|---|
| 动态手势教练 | 带轨迹线与触控涟漪的无缝循环演示 | 静态停留在各手势关键姿态 | 停留在关键姿态 |
| 轮播切换与舞台物理 | 弹簧、惯性抛出、橡皮筋下拉、桃心爆发 | 状态直接到位，所有手势仍可完成 | 状态立即切换 |
| 总结对勾与提示徽章 | 笔画绘制动画与底色过渡 | 立即显示完成标记 | 立即显示 |

## 响应式行为

- 舞台在自身 400 × 360 设计坐标系中维持 10:9 纵横比，可清晰等比缩放到任意卡片宽度。
- 宽度达到 600 px 及以上时采用左右双栏布局：左侧为舞台（`1.12*`），右侧为文案、带标签的垂直步骤列表与底部操作栏（`0.88*`）。
- 宽度小于 600 px（`:compact`）时切换为上下堆叠布局：舞台居上，内边距与标题字号收紧，垂直步骤列表替换为水平延展圆点指示条。
- 水平左滑与垂直下拉拖拽均过滤交叉轴手势，确保外层触摸滚动容器保持流畅。

## 相关组件

- `StretchRefresh`：用于实际信息流的下拉刷新容器。
- `CursorTrailDraw`：支持图形吸附的交互式指针白板。
- `SlideToConfirm`：用于单次水平滑动确认操作的控件。

| 组件 | 适用场景 |
|---|---|
| `GestureOnboarding` | 引导新用户在可操作轮播中亲手练习应用核心手势 |
| `StretchRefresh` | 在真实动态流中提供下拉刷新体验 |
| `SlideToConfirm` | 需要一次审慎的滑动确认操作而非手势教学 |
