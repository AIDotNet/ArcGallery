---
title: 移动端滚轮选择器
summary: iOS 风格的垂直惯性滚轮选择器，带越界橡皮筋阻尼、速度吸附与逐项触觉哒哒反馈。
source-hash: 9b419f5577fe
---

<Demo name="Basic" />

## 何时使用

`WheelPicker` 让用户快速拨动有序列表（小时、分钟、年份、尺寸等），并干净地吸附到单个选项。

- **多列组合选择**：在 `Grid` 中并排摆放两到三个滚轮（如时/分或年/月/日），常放进 `Sheet` 或 `ModalPage`。
- **中等长度有序列表**：在 10 到 60 个选项间跳转时，比反复点击 `-` / `+` 高效得多。

实时示例在手机外框中运行，由鼠标模拟驱动；Android 与 iOS 真机上的惯性手感与逐项震动尚未在此验证。

## 何时不用

- **两到四个选项**：使用 `Segmented` 或 `RadioCards`。
- **紧凑设置行**：使用 `Picker`（点击弹出 `ActionSheet`）。
- **需搜索的超长列表**：使用 `Searchbar` 搭配可滚动 `ListGroup`。

## 用法

内联填写 `Items` 或绑定 `ItemsSource`（可选 `DisplayMemberBinding`），双向绑定 `SelectedIndex` 或 `SelectedItem`。通过 `VisibleItemCount`（自动取奇数，默认 5）控制同时可见的行数。

```xml
<arcm:WheelPicker xmlns="https://github.com/avaloniaui"
                  xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                  xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                  VisibleItemCount="5">
    <arcm:WheelPicker.Items>
        <x:String>09:00</x:String>
        <x:String>10:00</x:String>
        <x:String>11:00</x:String>
        <x:String>12:00</x:String>
    </arcm:WheelPicker.Items>
</arcm:WheelPicker>
```

### 惯性与触觉反馈

垂直拖拽一比一跟手，越过首尾项后呈现橡皮筋阻力；松手时按速度向前投影并以平滑弹簧吸附到最近的项。每次滚过选项边界、点选行或按键切换都会通过 `Haptics` 触发 `HapticKind.Selection`。

### Token

`WheelPickerToken` 保存 `ItemHeight`（40）、`BandInset`（8）与 `DisabledOpacity`（0.5）。中间高亮带、配色与字体均来自 ArcDesign Token。

## API 参考

<!-- api: MobileWheelPicker -->

## 无障碍

点击中心上方或下方的任意可见行会直接滚至该项。获得焦点时支持上/下方向键逐项移动以及 Home / End 跳至首尾。

## 动效

滚轮位置由 `MotionValue<double>` 驱动：拖拽一比一跟手，越界使用 `RubberBand`，松手将速度交给平滑弹簧停靠。选项随偏离中心的距离渐隐。减弱动效时直接跳至选中项。

## 响应式

- `WheelPicker` 没有断点，高度固定为 `VisibleItemCount * ItemHeight`（默认 200 px），宽度填满所在列。
- 多列滚轮放进等宽 `Grid`（`ColumnDefinitions="*,*"`）在 360 px 窄屏上也能良好排布，过长文字自动省略号截断。
- 临时选择场景建议放进 `Sheet` 或 `ModalPage`，避免常驻占用屏幕高度。
- 在桌面与平板设备上同时支持鼠标滚轮与键盘方向键。

## 相关组件

- `MobilePicker`：点击后弹出 `ActionSheet` 的列表行选择器。
- `MobileSheet`：承载临时滚轮选择器的常用底部面板。
- `MobileNumberStepper`：适合行内紧凑数值微调。
