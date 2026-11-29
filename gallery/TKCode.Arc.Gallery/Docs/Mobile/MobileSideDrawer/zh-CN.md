---
title: 移动端侧滑抽屉
summary: 从屏幕左侧或右侧滑出的抽屉面板，自动继承安全区边距，支持侧滑、点击遮罩或系统返回关闭。
source-hash: b60528f4b6c8
---

<Demo name="Basic" />

## 何时使用

`SideDrawer` 用于展示覆盖在当前 `Page` 之上的二级导航、账号切换或筛选面板，可从左侧或右侧边缘滑出。

- **次级导航与筛选**：将 3–5 个一级入口放在 `Tabbar`，把工作区切换、文件夹树或筛选条件放进 `SideDrawer`。
- **平台兼容弹层**：置于 `Page.Overlay` 中时自动继承安全区（顶部状态栏、底部手势条以及横屏侧边挖孔），并接入 Android 系统返回协调。

实时示例在手机外框中运行，由鼠标模拟驱动；Android 与 iOS 真机上的侧滑手感与系统返回手势尚未在此验证。

## 何时不用

- **一级高频标签页**：优先使用 `Tabbar` 让核心目的地常驻底部。
- **底部快捷操作或表单流程**：使用 `Sheet`、`ActionSheet` 或 `ModalPage`。

## 用法

将 `SideDrawer` 放进 `Page.Overlay`，通过 `Side` 选择 `Left`（默认）或 `Right`，按需设置 `Header` / `Footer` 并双向绑定 `IsOpen`。

```xml
<arcm:SideDrawer xmlns="https://github.com/avaloniaui"
                 xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                 Side="Left"
                 DrawerWidth="280">
    <arcm:SideDrawer.Header>
        <arcm:Navbar Title="Navigation" />
    </arcm:SideDrawer.Header>
    <arcm:ListGroup Header="Views">
        <arcm:ListItem Content="Inbox" ShowChevron="True" />
        <arcm:ListItem Content="Archive" ShowChevron="True" />
    </arcm:ListGroup>
</arcm:SideDrawer>
```

### 关闭方式与系统返回

当 `IsDismissible` 为 true（默认）时，点击遮罩、向边缘横向拖拽（`EnableSwipeToClose`）、按 Escape 或触发 Android 系统返回均会关闭抽屉。当 `IsDismissible` 为 false 时，打开态会吸收系统返回事件，防止穿透误退底层 `NavigationStack` 页面。

### Token

`SideDrawerToken` 保存 `ScrimColor`、`DefaultWidth`（280）、`MaxWidthRatio`（0.85）与 `ContentInset`（0）。表面色、边框与浮动阴影均来自 ArcDesign Token。

## API 参考

<!-- api: MobileSideDrawer -->

## 无障碍

`SideDrawer` 支持聚焦并在允许关闭时响应 Escape 键；关闭时禁用命中测试，避免阻挡底层页面交互。

## 动效

水平位移由 `MotionValue<double>` 搭配 `Springs.Smooth` 驱动：拖拽一比一跟手，向内过度拉动时应用 `RubberBand` 阻尼，松手按速度投影决定停靠或关闭，遮罩透明度同步联动。减弱动效时直接切换开关态。

## 响应式

- `SideDrawer` 没有断点：`DrawerWidth`（默认 280 px）会自动钳位至视口宽度的 `MaxWidthRatio`（85%），在 360 px 窄屏手机上也能留出可点击的遮罩区域。
- 安全区内边距会自动作用于顶部、底部以及抽屉贴靠的侧边（左或右），在横屏异形屏上完整避让刘海与挖孔。

## 相关组件

- `MobileSheet`：支持多档停靠高度的底部抽屉。
- `MobileModalPage`：全屏或卡片式模态流程页。
- `MobileTabbar`：底部主标签导航栏。
