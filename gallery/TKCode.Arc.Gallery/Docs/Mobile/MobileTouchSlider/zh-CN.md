---
title: 移动端触控滑块
summary: 触控优先的移动端滑块，具备 44 px 命中热区、拖拽时悬浮数值气泡以及步进与边界触觉反馈。
source-hash: 5617ddb52cb2
---

<Demo name="Basic" />

## 何时使用

`TouchSlider` 让用户在水平区间内连续拖动或按固定步长调节数值，适合音量、屏幕亮度、播放进度或字号缩放。

- **防手指遮挡读数**：拖拽期间，拇指上方会浮现数值气泡，避免手指挡住当前值。
- **步进与边界手感**：在离散 `Step` 模式下跨过每一档都会触发选择滴答，到达 `Minimum` 或 `Maximum` 端点时通过 `Haptics` 触发轻撞击反馈。

实时示例在手机外框中运行，由鼠标模拟驱动；Android 与 iOS 真机上的触控手感与震动反馈尚未在此验证。

## 何时不用

- **精确小范围整数（1–99）**：需要逐一微调时优先使用 `NumberStepper`。
- **具名枚举选项**：使用 `Segmented`、`Picker` 或 `WheelPicker`。
- **二态开关**：使用 `Switch`。

## 用法

配置 `Minimum`、`Maximum` 并双向绑定 `Value`。`Step` 保持 `0` 表示连续调节，设为正数则按步长吸附。可通过 `FormatString`（默认 `"0.##"`）定制气泡格式，或设置 `ShowValueBubble="False"` 关闭气泡。

```xml
<arcm:TouchSlider xmlns="https://github.com/avaloniaui"
                  xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                  Minimum="0"
                  Maximum="100"
                  Step="5"
                  Value="60"
                  FormatString="0'%'" />
```

### 悬浮气泡与触觉反馈

点击 44 px 命中区域内任意位置都会立即定位滑块并进入拖拽。`IsDragging` 为 true 时，`:dragging` 伪类会用强调色描边高亮滑块圆钮，并在其上方显示数值气泡；气泡会自动限制在控件左右边界内，贴近 0% 或 100% 时也不会裁切。

### Token

`TouchSliderToken` 保存 `TouchTarget`（44）、`TrackHeight`（6）、`ThumbSize`（28）与 `DisabledOpacity`（0.4）。轨道填充、圆钮表面与阴影、气泡配色和字号均来自 ArcDesign Token。

## API 参考

<!-- api: MobileTouchSlider -->

## 无障碍

`TouchSlider` 支持键盘聚焦，未显式设置 `AutomationProperties.Name` 时自动以 `FormattedValue` 作为无障碍名称。获得焦点时支持左/下减小、右/上增大（步长为 `Step`，连续模式下为总区间 5%），Home / End 跳至最小值与最大值。

## 动效

拖拽过程中圆钮、进度填充与悬浮气泡一比一紧跟指针，零延迟响应。控件不附带悬停态动效。

## 响应式

- `TouchSlider` 没有断点：水平方向自动铺满容器，在 360 px 窄屏手机与平板上均保持 44 px 最小触控高度。
- 悬浮数值气泡会自动约束在控件宽度内，起点与终点处也不会溢出屏幕边缘。
- 建议在滑块上方保留至少 12–16 px 的垂直间距，让悬浮气泡有充裕的展示空间。

## 相关组件

- `MobileNumberStepper`：带长按加速的减/加步进器。
- `MobileWheelPicker`：适合有序列表的垂直惯性滚轮。
- `MobileSwitch`：二态开关控件。
