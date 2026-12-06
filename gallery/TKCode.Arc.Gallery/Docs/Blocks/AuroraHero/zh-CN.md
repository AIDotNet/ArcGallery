---
title: 极光首屏
summary: 电影感全屏首屏区块：缓缓升腾的极光光带、逐词显现的标题、带快捷键提示的行动按钮，以及内置实时自动分诊收件箱的磨砂玻璃产品窗口。
source-hash: 94ca653862d8
---

<Demo name="Preview" />

## 何时使用

`AuroraHero` 为开发者工具、SaaS 或 AI 工作流落地页在一屏之内同时呈现氛围光影与可运行的产品界面。七道极光光幕在居中标题后方升起，并把流动的高光边缘洒在磨砂玻璃产品窗口的顶部；窗口内的收件箱会实时接收新报告、在分析时呈现微光骨架，随后自动分派到对应团队。深色模式下呈现静谧午夜极光，浅色模式则切换为通透晨曦色调。

- **旗舰 SaaS 或开发者工具发布页**：以“自动化流程正在运转”作为第一屏核心卖点。
- **深色优先或双主题落地页**：需要富有层次的背景光感，同时在浅色模式下保持清晰克制。
- **可交互首屏体验**：让访客用按钮或快捷键提交测试工单并立刻查看路由依据。

## 何时不用

- **需要放置自定义媒体或安装命令的首屏**：请使用 `HeroSection`，它提供 `Centered`、`Split`、`Minimal` 布局以及自定义 `Media` 插槽。
- **核心目标是收集邮箱地址**：请使用 `HeroSignup`。
- **同一页面放置多个首屏**：`AuroraHero` 会占满一屏并驱动连续动画背景。

## 用法

`AuroraHero` 位于 `TKCode.Arc.Blocks.Marketing` 包中（通过 `UseArcBlocksMarketing()` 注册，也已包含在聚合包 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。不配置属性时会展示完整的示例工作区（`Halyard` / `Tidewater`），包含五条已分派工单和六条实时进入队列。

```xml
<arc:AuroraHero Title="Every issue finds its owner"
                Description="Incoming reports trace code ownership and route to the right team automatically."
                PrimaryActionLabel="Start free"
                SecondaryActionLabel="File a test issue"
                ShortcutKey="C" />
```

### 自定义分诊队列与代码控制

为 `TriageItems` 设置 `AuroraHeroTriageItem` 列表：`IsRouted = true` 的条目会立即显示在收件箱中，`IsRouted = false` 的条目组成待进入队列，在完整动效下按 `TriageInterval`（默认 `3.8` 秒）自动到达，经过 `RouteDelay`（默认 `1.8` 秒）的微光分析后完成分派。设置 `IsTriageLive="False"` 可改为仅由次要按钮、`ShortcutKey` 或 `RouteNextItem()` 按需推进，调用 `ResetTriage()` 可恢复初始队列与计数。

<Demo name="CustomQueue" />

```csharp
hero.TriageItems =
[
    new AuroraHeroTriageItem
    {
        Id = "rel-edge-104",
        Key = "EDG-104",
        Title = "Regional DNS health probe flickered during certificate rotation",
        Team = "Infra",
        Priority = "High",
        Status = "Routed",
        AssigneeInitials = "AL",
        AssigneeName = "Amara Lin",
        IsRouted = true
    },
    new AuroraHeroTriageItem
    {
        Id = "inc-auth-1",
        Title = "SAML assertion clock skew rejects enterprise login",
        Team = "API",
        Priority = "Urgent",
        AssigneeInitials = "NR",
        AssigneeName = "Nadia Rao",
        IsRouted = false
    }
];
hero.TriageItemRouted += (_, e) => TrackRouting(e.Item.Key, e.RoutedCount);
```

### 操作按钮、命令与光影氛围

- 点击主按钮会触发 `PrimaryActionInvoked` 并执行 `PrimaryActionCommand`；除非处理程序设置 `e.Handled = true`，按钮会变形为带勾选图标的 `PrimaryDoneLabel`，并原地替换 `Footnote`。
- 点击次要按钮（或在首屏可见且焦点不在文本输入框中时按下 `ShortcutKey`，默认 `"C"`）会触发 `SecondaryActionInvoked`、执行 `SecondaryActionCommand`，并在未标记处理时提交下一条队列报告。将 `ShortcutKey` 设为 `null` 或空字符串即可关闭快捷键并隐藏键帽提示。
- 调整 `AuroraIntensity`（`0` 到 `1`，默认 `0.85`）可强弱调节极光和玻璃顶边高光；设置 `IsAuroraAnimated="False"` 则保持静止画面。

## API 参考

<!-- api: AuroraHero -->

## 无障碍

- 首屏地标以 `Title` 命名（缺省时回退到 `Label`）。产品窗口以 `WindowTitle` 暴露为分组，右侧详情面板命名为 `"Selected issue"`。
- 极光画布、玻璃高光覆层和内联键帽均标记为纯装饰（`AccessibilityView.Raw`）；次要按钮通过帮助文本向辅助技术说明 `ShortcutKey`。
- 礼貌实时区域会播报新到达的报告、完成分派的工单编号/团队/负责人，以及主按钮确认信息。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` / `Shift+Tab` | 在主按钮、次要按钮以及可交互分诊行（宽度 ≥ 860 px）之间移动焦点。 |
| `Up` / `Down` / `Home` / `End` | 在产品窗口的分诊行间导航。 |
| `Enter` / `Space` | 激活聚焦按钮，或选中分诊行查看其路由依据。 |
| `ShortcutKey`（默认 `C`） | 首屏可见且焦点不在输入框时提交一条测试工单。 |

## 动效

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 入场 | 逐词显现标题、文案上浮 12 px、极光自地平线升起，磨砂玻璃窗口在 1.55 秒内从 16° 透视倾角平滑落正 | 柔和淡入，无倾斜或位移 | 立即呈现 |
| 极光光幕与玻璃边光 | 七道光束以 16.5–24.5 秒错峰周期在 30 fps 的 `LiveLoop` 上摇曳（离屏自动暂停），与玻璃高光边同步 | 静止单帧 | 静止单帧 |
| 实时自动分诊 | 按 `TriageInterval` 落入新报告，微光分析 `RouteDelay` 后完成路由，选中高亮平滑跟随并滚动 `AnimatedCounter`；悬停窗口时暂停 | 暂停自动到达；手动提交最多 600 ms 完成分派 | 暂停自动到达；手动提交立即完成分派 |

## 响应式

- 断点跟随首屏自身宽度：标题字号随宽度在 30 px 到 56 px 之间平滑缩放。
- 宽度低于 760 px（`:compact`）与 560 px（`:narrow`）时外边距与行距逐步收紧；低于 360 px（`:stack-actions`）时两个操作按钮改为垂直全宽堆叠。
- 磨砂玻璃产品窗口内部在低于 860 px 时隐藏右侧详情面板，在低于 620 px 时隐藏左侧工作区栏、顶部状态组和行尾元数据标签，确保小屏上工单标题依然易读。

## 相关组件

- `HeroSection`：提供居中、分栏（工作流）与极简三种首屏布局及自定义 `Media` 插槽。
- `HeroSignup`：以行内邮箱注册表单为核心的首屏区块。
- `ZoomIntoUi`：在落地页下方进一步推近展示产品界面细节。
