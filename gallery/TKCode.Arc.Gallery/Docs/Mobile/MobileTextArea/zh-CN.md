---
title: 移动端多行文本框
summary: 触摸优先的多行文本输入框，支持自动换行、可选清除按钮、字符计数器与长按编辑菜单。
source-hash: 753d7fe328ff
---

<Demo name="Basic" />

## 何时使用

`TextArea` 用于移动端表单中的多行输入：个人简介、评论、笔记与反馈。

- **多句输入**：自动换行并向平台声明多行软键盘提示。
- **有字数上限的字段**：配合 `MaxLength` 开启 `ShowCounter="True"` 实时显示字数进度。
- **受控增高**：使用继承的 `MinLines`（默认 3）与 `MaxLines` 控制自然增高并在超行后内部滚动。

实时示例在手机外框中运行，属于桌面模拟；真机软键盘表现尚未在此验证。

## 何时不用

- **单行字段**（姓名、邮箱、密码）：请使用 `TextField`。
- **搜索输入**：请使用 `Searchbar`。

## 用法

`TextArea` 派生自 Avalonia `TextBox`，默认开启 `AcceptsReturn="True"`、`TextWrapping="Wrap"`、`MinLines="3"` 与多行 `TextInputOptions`。

```xml
<arcm:TextArea xmlns="https://github.com/avaloniaui"
               xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               PlaceholderText="Tell people a little about yourself"
               MinLines="3"
               MaxLines="6"
               ShowCounter="True"
               MaxLength="140" />
```

### 长按编辑菜单与 iOS 集成

与 `TextField` 一样，`TextArea` 默认将 `TextEditMenu` 设为 `ContextFlyout`，长按提供剪切、复制、粘贴与全选。在引入 `TKCode.Arc.Mobile.iOS` 且继承 `ArcAppDelegate<App>` 的 iOS 应用中，长按会自动切换为 iOS 16+ 系统编辑菜单并避免“允许粘贴”弹窗。

### Token

`TextAreaToken`（标识 `MobileTextArea`）保存 `ContentPadding`（12 × 10）、`BorderWidth`（1）、`GlyphExtent`（18）与 `DisabledOpacity`（0.5）。颜色、圆角与字体均来自 ArcDesign Token。

## API 参考

<!-- api: MobileTextArea -->

## 无障碍

始终在 `TextArea` 上方提供可见标签，不要只依赖 `PlaceholderText`。达到 `MaxLength` 上限时计数器会转为危险色提示。

## 动效

获得或失去焦点时边框按快速曲线变色。开启 `ShowClearButton` 时清除按钮从 0.6 缩放弹出（`PresenceHost`），消失更快。减弱动效时全部即时切换。

## 响应式

- `TextArea` 没有断点，填满容器宽度并自动换行，无横向滚动。
- `MinLines` 与 `MaxLines` 随当前 `FontSize` 自动换算高度，自然适配大号字体。
- 放在开启 `AvoidKeyboard="True"` 的可滚动 `Page` 或 `ModalPage` 中，确保光标留在软键盘上方。
- 长表单建议设置 `MaxLines`，避免单个字段把提交按钮顶出屏幕。

## 相关组件

- `MobileTextField`：单行移动端文本输入框。
- `MobileModalPage`：适合撰写流程的全屏或卡片模态页。
- `MobilePage`：为表单提供软键盘避让。
