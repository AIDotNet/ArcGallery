---
title: 移动端日期滚轮选择器
summary: 点击后从底部弹出多列联动滚轮面板的列表行，用于选择日期、时间或日期时间。
source-hash: d48d8e66dce7
---

<Demo name="Basic" />

## 何时使用

`DateWheelPicker` 继承自 `ListItem`，在行尾显示已选中的日期或时间，点击后弹出带取消与确认栏的底部 `Sheet`，内含联动 `WheelPicker` 滚轮列。

- **移动端表单与日程**：无需在狭小的日历格中点选，单手即可快速拨选生日、提醒时间或日程开始时间。
- **自动校验日历天数**：切换年份或月份时，日期滚轮会自动按平年/闰年与大小月更新为 28、29、30 或 31 天并平滑钳位。

实时示例在手机外框中运行，由鼠标模拟驱动；Android 与 iOS 真机上的惯性手感与震动反馈尚未在此验证。

## 何时不用

- **从任意文本标签中选择**：使用 `Picker`（弹出 `ActionSheet`）或直接使用 `WheelPicker`。
- **桌面端日期范围或整月视图**：使用桌面端 `DatePicker` 或 `Calendar`。

## 用法

直接将 `DateWheelPicker` 放进 `Page` 内的 `ListGroup`。通过 `Mode` 选择 `Date`、`Time` 或 `DateTime`，按需配置 `MinYear`、`MaxYear` 与 `MinuteInterval`（例如 `5` 或 `15`），并双向绑定 `SelectedDateTime`。

```xml
<arcm:ListGroup xmlns="https://github.com/avaloniaui"
                xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                Header="Schedule">
    <arcm:DateWheelPicker Content="Reminder"
                          Mode="Time"
                          MinuteInterval="5"
                          SheetTitle="Reminder time" />
</arcm:ListGroup>
```

### 面板托管与系统返回

点击列表行时，`DateWheelPicker` 会将底部 `Sheet` 挂载到最近的祖先 `Page` 上，自动继承安全区边距并接入 `MobileBackNavigation`（按下 Android 系统返回键会关闭面板而不提交）。点击“Done”提交 `SelectedDateTime` 并触发 `ValueChanged`；点击“Cancel”、遮罩或下拉关闭则放弃修改。

### Token

`DateWheelPickerToken` 保存 `ValueMaxWidth`（180）与 `HeaderHeight`（44）。列表行布局继承 `ListItemToken`，底部面板继承 `SheetToken`，滚轮列继承 `WheelPickerToken`。

## API 参考

<!-- api: MobileDateWheelPicker -->

## 无障碍

由于继承自 `ListItem`，点击列表行或聚焦后按 Enter / Space 均可打开面板。面板内每个滚轮均支持点击跳转与上/下/Home/End 键操作，取消与确认按钮均具备完整的 44 px 命中区域。

## 动效

底部面板沿用 `Sheet` 的弹簧进出动效，各列沿用 `WheelPicker` 的惯性滚动与越界橡皮筋回弹。减弱动效时面板与滚轮均直接定位。

## 响应式

- `DateWheelPicker` 没有断点，可自适应手机与平板宽度的 `ListGroup`，行尾过长读数按 `ValueMaxWidth` 省略截断。
- `DateTime` 模式下五列采用比例列宽（`1.4*, *, *, *, *`），即使在 360 px 窄屏上四位年份与两位月/日/时/分也能清晰显示。
- 底部安全区边距自动从宿主 `Page` 继承。

## 相关组件

- `MobileWheelPicker`：`DateWheelPicker` 内部使用的单列惯性滚轮。
- `MobilePicker`：点击后弹出 `ActionSheet` 的通用选项行。
- `MobileSheet`：承载滚轮选择器的底部抽屉容器。
