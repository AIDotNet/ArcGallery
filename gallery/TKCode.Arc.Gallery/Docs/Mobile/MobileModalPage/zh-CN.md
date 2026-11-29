---
title: 移动端模态页
summary: 从底部升起的全屏或卡片式模态页，内置安全区继承、软键盘避让、下拉关闭与系统返回拦截。
source-hash: 5a1d6b01cc57
---

<Demo name="Basic" />

## 何时使用

`ModalPage` 在当前 `Page` 上方呈现独立任务流程，无需压入主 `NavigationStack`。

- **撰写与编辑流程**：写消息、新建日程、编辑个人资料表单。
- **需要明确“取消/保存”的聚焦任务**：当底部 `Sheet` 的高度不足以容纳完整表单时。

实时示例在手机外框中运行，属于桌面模拟；真机软键盘动画时序与安全区过渡尚未在此验证。

## 何时不用

- **轻量选择或简短确认**：请使用 `Sheet`、`ActionSheet` 或 `Dialog`。
- **层级钻取浏览**：请压入 `NavigationStack`。

## 用法

将 `ModalPage` 放进 `Page.Overlay`，通过双向绑定的 `IsOpen` 控制开关。可在 `Header` 放 `Navbar`、在 `Footer` 放底部操作栏，长表单开启 `IsScrollable="True"`。

```xml
<arcm:Page xmlns="https://github.com/avaloniaui"
           xmlns:x="https://github.com/winfx/2006/xaml"
           xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile">
    <arcm:Page.Overlay>
        <arcm:ModalPage Presentation="Sheet" IsScrollable="True">
            <arcm:ModalPage.Header>
                <arcm:Navbar Title="New note" />
            </arcm:ModalPage.Header>
            <StackPanel Spacing="12" Margin="16">
                <arcm:TextField PlaceholderText="Title" />
                <arcm:TextArea PlaceholderText="Write something..." />
            </StackPanel>
        </arcm:ModalPage>
    </arcm:Page.Overlay>
</arcm:Page>
```

### 展示形态与关闭方式

- **`Sheet`（默认）**：近全屏圆角卡片并带顶部把手；`IsDismissible` 为 true 时，下拉把手或顶栏、点击顶部遮罩、按 Esc 或触发 Android 系统返回键均可关闭。
- **`FullScreen`**：贴边铺满整屏，不显示把手，并在内部自动留出顶部安全区。
- 必填流程可设 `IsDismissible="False"`；打开期间系统返回仍会被吸收，避免穿透误把底层 `NavigationStack` 退页。

### 安全区与软键盘避让

`ModalPage` 自动读取 `Page.InheritedSafeArea` 与 `Page.KeyboardInset`。`AvoidKeyboard` 默认为 true，软键盘弹出时会自动抬升底部内边距并将聚焦输入框滚入视野。

### Token

`ModalPageToken` 保存 `ScrimColor`、`SheetTopGap`（16）、`SheetRadius`（顶部圆角 16）、`GrabberWidth`（36）、`GrabberHeight`（4）与 `ContentInset`（0）。表面配色与字体均来自 ArcDesign Token。

## API 参考

<!-- api: MobileModalPage -->

## 无障碍

始终在 `Header` 提供可见的“取消/关闭”按钮，不要仅依赖下拉手势。可关闭模态页支持按 Esc 或 Android 系统返回键关闭。

## 动效

面板以平滑弹簧从底部滑入并伴随遮罩淡入，关闭更快。拖动把手或顶栏一比一跟手（向上越界带橡皮筋阻尼），松手时将速度交给弹簧决定关闭或回弹。减弱动效时直接跳变打开与关闭。

## 响应式

- `ModalPage` 没有断点，横竖屏均填满 `Page.Overlay`。
- 自动从宿主 `Page` 继承安全区（含横屏左右刘海）与软键盘高度。
- 内容含输入框时建议开启 `IsScrollable="True"`，确保软键盘弹出时可滚动到达所有字段。
- 需要充分利用纵向空间（如媒体浏览或长编辑页）时使用 `Presentation="FullScreen"`。

## 相关组件

- `MobileSheet`：适合较短内容的多档吸附底部面板。
- `MobilePage`：提供安全区与软键盘高度的宿主页面。
- `MobileNavigationStack`：层级式页面导航栈。
