---
title: 移动端验证码输入
summary: 由单个底层输入框驱动的触控宫格验证码与 PIN 输入控件，支持整串粘贴过滤与触觉反馈。
source-hash: d9f9aa90a3a3
---

<Demo name="Basic" />

## 何时使用

`PinInput` 用于采集短定长的短信验证码（OTP）或数字 PIN 密码。

- **短信自动填充与整串粘贴**：所有宫格共享同一个隐藏 `TextField`，让 iOS / Android 软键盘、短信验证码自动填充与粘贴 `"482-916"` 都能顺畅填入，避免在多个输入框之间反复切焦点。
- **密码掩码**：设置 `MaskChar="•"` 可隐藏已输入字符，用于解锁 PIN 或支付口令。

实时示例在手机外框中运行，由鼠标与桌面键盘模拟驱动；Android 与 iOS 真机上的数字软键盘切换与短信自动填充尚未在此验证。

## 何时不用

- **常规账号或密码**：使用 `TextField` 并配合 `PasswordChar`。
- **大段多行文本**：使用 `TextArea`。

## 用法

配置 `Length`（1 到 12，默认 `6`）并双向绑定 `Code`。默认 `NumericOnly="True"` 会请求数字软键盘并在粘贴时自动滤除非数字字符；需要字母数字混合码时将其设为 `False`。

```xml
<arcm:PinInput xmlns="https://github.com/avaloniaui"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               Length="6"
               Placeholder="·" />
```

### 完成态、错误态与触觉反馈

每输入一位会触发 `HapticKind.Selection`；达到 `Length` 位时设置 `IsComplete`、触发 `Completed` 与 `HapticKind.Success`。将 `HasError` 设为 `True` 会切换到危险色边框（`:error` 伪类）并触发 `HapticKind.Error`。调用 `Clear()` 可清空并重新聚焦输入。

### Token

`PinInputToken` 保存 `CellHeight`（48）、`CellMaxWidth`（52）、`CellSpacing`（8）、`BorderWidth`（1）、`ActiveBorderWidth`（2）与 `DisabledOpacity`（0.4）。背景填充、聚焦强调边框、错误边框与字体均来自 ArcDesign Token。

## API 参考

<!-- api: MobilePinInput -->

## 无障碍

点击控件任意区域都会聚焦底层输入（`NumericOnly` 为 true 时设置 `TextInputContentType.Digits` 与 Done 回车键）。退格键逐位删除，粘贴自动填充，并通过辅助说明播报已输入位数。

## 动效

焦点边框与光标在每次按键时即时切换，确保快速输入与短信粘贴利落无拖影，不附带悬停态动效。

## 响应式

- `PinInput` 没有断点：字符格排布在受 `CellMaxWidth` 约束的等宽 `Grid` 中，4 位、6 位与 8 位验证码从 360 px 窄屏手机到平板都能自适应且不溢出。
- 每个格子保持至少 `CellHeight`（48 px）的垂直触控高度，满足 44 px 以上触控标准。

## 相关组件

- `MobileTextField`：单行填充文本输入框。
- `MobileTextArea`：带字符计数的多行文本框。
- `MobileNumberStepper`：离散加减数值步进器。
