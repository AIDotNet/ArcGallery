---
title: 启动屏
summary: 跨平台的窗口内首屏启动遮罩，支持品牌内容、实时状态文案、进度指示、最小展示时长与可配置的进出场动画。
source-hash: 447c7dbe8827
---

<Demo name="Preview" />

## 何时使用

将 `SplashScreen` 放在应用根视图顶层，在初始化期间展示品牌形象与启动进度，避免独立启动窗口在桌面切窗闪烁以及 Wayland、移动端和浏览器平台的限制。

- **可配置动效与过渡时长**：支持 `Fade`、`ScaleFade`、`SlideUp`、`None`，并可自定义 `EnterDuration`、`ExitDuration`、`MinimumDuration` 与 `AutoCloseAfter`。
- **任务驱动关闭**：可通过 `DismissWhenAsync(task)` 等待异步启动任务完成，或双向绑定 `IsOpen` 并实时更新 `StatusText` 与 `Progress`（0–100）。

## 何时不用

- **仅在已打开的页面内加载某张卡片或局部区域**：使用 `Skeleton` 或 `ProgressRing`。
- **会话中途需要用户确认或决策的模态遮罩**：使用 `Dialog`。

## 用法

将 `SplashScreen` 置于根容器顶层，在初始化完成后关闭它。

```xml
<Grid>
    <Border Padding="24">
        <TextBlock Text="主工作区" />
    </Border>
    <arc:SplashScreen IsOpen="{Binding IsStarting}"
                      Title="Arc Studio"
                      Subtitle="设计工作区"
                      StatusText="{Binding StartupStatus}"
                      Progress="{Binding StartupProgress}"
                      MinimumDuration="0:0:0.6"
                      ExitTransition="ScaleFade"
                      ExitDuration="0:0:0.32">
        <arc:ArcGlyph Data="{x:Static arc:ArcIcons.Sparkles}" Size="32" />
    </arc:SplashScreen>
</Grid>
```

## API 参考

<!-- api: SplashScreen -->

## 无障碍

- 默认 `BlocksInput="True"`，打开期间防止误点底层尚未就绪的控件。
- 进入关闭阶段时立即释放命中测试，让呈现出的主界面可第一时间响应交互。

## 动效

- 支持 `None`、`Fade`、`ScaleFade` 与 `SlideUp`，可自定义 `EnterDuration` 和 `ExitDuration`。
- 在 `ArcMotionLevel.Reduced` 下将缩放与位移降级为短淡入淡出，在 `Off` 下即时显隐。

## 响应式表现

- 在桌面、移动端与浏览器视口下均自动铺满宿主容器，核心品牌列在 `MaxContentWidth` 内居中，`Footer` 固定贴底。

## 相关组件

- `Progress` 与 `ProgressRing`：用于页面内嵌进度指示。
- `Skeleton`：用于页面已展示时的局部数据加载占位。
