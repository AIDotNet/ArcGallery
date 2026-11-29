---
title: 移动端顶部通知横幅
summary: 悬浮于顶部安全区下方的应用内通知横幅，支持内联操作按钮、自动倒计时关闭与上滑关闭。
source-hash: 898704c85654
---

<Demo name="Basic" />

## 何时使用

`BannerNotification` 在屏幕顶部推送非阻塞式应用内通知（新消息到达、同步成功、弱网警告或可重试错误），不打断用户当前操作。

- **自动避让顶部安全区**：放进 `Page.Overlay` 后会自动根据 `Page.InheritedSafeArea.Top` 下移至 iOS 灵动岛/刘海或 Android 状态栏下方。
- **语义触觉与上滑关闭**：按语义自动匹配图标与触觉提示（`Success` / `Warning` / `Error` / `Light`），拖拽时暂停倒计时，上滑即可流畅关闭。

实时示例在手机外框中运行，由鼠标模拟驱动；Android 与 iOS 真机上的刘海间距与震动效果尚未在此验证。

## 何时不用

- **底部轻量状态反馈**：使用 `Toast`。
- **需要用户明确确认的阻塞决策**：使用 `Dialog`。

## 用法

将 `BannerNotification` 置于 `Page.Overlay`，可通过绑定 `Title`、`Message`、`Tone` 与 `IsOpen` 展示，或在代码中调用 `Show(...)`。设置 `ActionText`（配合 `ActionInvoked` 或 `ActionCommand`）即可添加内联操作按钮；将 `Duration` 设为 `0:0:0` 可关闭自动消失。

```xml
<arcm:BannerNotification xmlns="https://github.com/avaloniaui"
                         xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                         Title="Changes saved"
                         Message="Synced across all devices."
                         Tone="Success" />
```

### 语义色调与触觉反馈

`BannerTone` 支持 `Neutral`、`Info`、`Success`、`Warning` 与 `Danger`。当未自定义 `Icon` 时，非中性色调会自动显示对应 Lucide 图标与浅色底徽章，并通过 `Haptics` 触发对应触觉反馈。

### Token

`BannerNotificationToken` 保存 `TopGap`（8）、`HorizontalInset`（12）、`MaxWidth`（440）、`CardRadius`（14）与 `IconSize`（18）。抬升表面色、语义徽章着色、浮动阴影与字体均来自 ArcDesign Token。

## API 参考

<!-- api: MobileBannerNotification -->

## 无障碍

关闭状态下禁用命中测试，不会遮挡底部导航栏与页面内容；内联操作按钮复用 `MobileButton`，保持 44 px 最小触控高度。

## 动效

横幅以 `Springs.Snappy` 弹入、`Springs.Smooth` 退出，垂直拖拽一比一跟手并在下拉超界时提供 `RubberBand` 阻尼，触摸拖拽期间暂停倒计时。减弱动效时直接显隐。

## 响应式

- `BannerNotification` 没有断点：手机端按 `HorizontalInset` 边距铺满宽度，平板与横屏上限制最大宽度为 `MaxWidth`（440 px）。
- 顶部与左右安全区边距均自动从 `Page` 继承。

## 相关组件

- `MobileToast`：停靠在屏幕底部的轻量提示条。
- `MobileDialog`：居中阻塞式确认对话框。
- `MobilePage`：在 `Overlay` 槽中承载横幅并提供安全区信息。
