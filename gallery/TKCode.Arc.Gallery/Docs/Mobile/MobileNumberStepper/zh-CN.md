---
title: 移动端数值步进器
summary: 触摸优先的加减数值步进器，带 44 px 命中热区、长按连发加速与触觉反馈。
source-hash: 18c4271af177
---

<Demo name="Basic" />

## 何时使用

`NumberStepper` 用拇指按离散步长调整有上下界的数值。

- **数量与人数**：入住人数、商品数量、重复次数。
- **紧凑设置行**：可直接放进 `ListItem.Trailing`，无需弹出软键盘。

实时示例在手机外框中运行，属于桌面模拟；真机触觉反馈尚未在此验证。

## 何时不用

- **超大范围（如 0 到 10,000）**：直接用 `TextField` 输入更快。
- **连续无离散步长的调节**：不需要精确步进时滑块更合适。

## 用法

配置 `Minimum`、`Maximum`、`Step` 和双向绑定的 `Value`。用 `FormatString`（默认 `"0.##"`）格式化显示文本，需要首尾循环时开启 `IsWrapping="True"`。

```xml
<arcm:ListItem xmlns="https://github.com/avaloniaui"
               xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               Content="Adults">
    <arcm:ListItem.Trailing>
        <arcm:NumberStepper Minimum="1" Maximum="10" Step="1" Value="2" />
    </arcm:ListItem.Trailing>
</arcm:ListItem>
```

### 长按连发与触觉反馈

按住 `-` 或 `+` 超过 400 ms 后自动连续步进，并在连续若干步后加速，松手或到达极值时立即停止。每次步进通过 `Haptics` 触发 `HapticKind.Selection`，触顶/触底触发 `HapticKind.Light`。

### Token

`NumberStepperToken` 保存 `TouchTarget`（44）、`ValueMinWidth`（44）、`ValuePadding`（左右 8）、`IconExtent`（16）与 `DisabledOpacity`（0.4）。颜色、圆角与字体均来自 ArcDesign Token。

## API 参考

<!-- api: MobileNumberStepper -->

## 无障碍

加减按钮均为 44 × 44 触摸目标，到达 `Minimum` / `Maximum` 时自动禁用（未开启 `IsWrapping` 时）。获得焦点时支持上/右递增、下/左递减，Home / End 跳至极值。

## 动效

按压按钮时背景按快速曲线变暗，无悬停态。减弱动效时即时切换。

## 响应式

- `NumberStepper` 没有断点，整体保持由两个 44 px 按钮与数值区构成的紧凑宽度。
- 在 360 px 窄屏上可直接嵌入 `ListItem.Trailing`，与标题和副标题自然并排。
- 合理设置 `FormatString` 控制数值长度，为左侧标签留出足够空间。
- 若需在手机上输入大跨度数字，改用带数字软键盘的 `TextField`。

## 相关组件

- `MobileListGroup`：常在 `ListItem.Trailing` 中嵌入步进器。
- `MobileWheelPicker`：适合从较长的有序列表中滚动选择。
- `MobileSwitch`：适合二元开/关设置。
