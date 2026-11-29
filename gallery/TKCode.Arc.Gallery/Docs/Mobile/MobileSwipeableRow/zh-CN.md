---
title: 移动端侧滑行
summary: 横向滑动即可露出左侧或右侧操作按钮（如置顶、归档、删除）的列表行，支持全滑触发。
source-hash: 9acde034acab
---

<Demo name="Basic" />

## 何时使用

`SwipeableRow` 包住 `ListItem`、`ListCell` 或自定义行，让用户不必点进详情，也无需在行尾堆砌按钮，就能对单行快速操作。

- **收件箱与信息流**：一次横向滑动即可置顶、归档、标为已读或删除消息。
- **可编辑列表**：在 `ListGroup` 中提供快捷移除或次要操作。

实时示例在手机外框中运行，由鼠标模拟驱动；Android 与 iOS 真机上的触感与震动反馈尚未在此验证。

## 何时不用

- **必须始终显眼的核心操作**：侧滑按钮默认隐藏，关键操作仍应保持可见或在详情页内提供入口。
- **单侧超过两到三个操作**：选项较多时应使用 `ActionSheet`。
- **行内包含横向滚动内容**：横向侧滑会与行内横滑争抢手势。

## 用法

用 `SwipeableRow` 包住 `ListItem`（或 `ListCell`），配置 `LeadingActions`（右滑露出）和 `TrailingActions`（左滑露出）。`ListGroup` 会把 `SwipeableRow` 视为原生行容器，不会二次包裹；在同一组内滑开一行会自动收起其他已展开的行。

```xml
<arcm:ListGroup xmlns="https://github.com/avaloniaui"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                xmlns:arc="https://github.com/AIDotNet/TKCode.Arc"
                xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                Header="Today">
    <arcm:SwipeableRow>
        <arcm:SwipeableRow.LeadingActions>
            <arcm:SwipeRowAction Label="Pin"
                                 Icon="{x:Static arc:ArcIcons.Pin}"
                                 Role="Primary"
                                 Command="{Binding PinCommand}" />
        </arcm:SwipeableRow.LeadingActions>
        <arcm:SwipeableRow.TrailingActions>
            <arcm:SwipeRowAction Label="Archive"
                                 Icon="{x:Static arc:ArcIcons.Archive}"
                                 Command="{Binding ArchiveCommand}" />
            <arcm:SwipeRowAction Label="Delete"
                                 Icon="{x:Static arc:ArcIcons.Trash2}"
                                 Role="Destructive"
                                 Command="{Binding DeleteCommand}" />
        </arcm:SwipeableRow.TrailingActions>
        <arcm:ListItem Content="Design review"
                       Subtitle="Updated the mobile safe-area tokens"
                       ShowChevron="True" />
    </arcm:SwipeableRow>
</arcm:ListGroup>
```

每个 `SwipeRowAction` 支持 `Label`、`Icon`、`Role`（`Normal`、`Primary` 或 `Destructive`）、`Command`、`CommandParameter`、`ClosesOnInvoke`、`IsEnabled` 与 `IsVisible`。点击滑开的内容区会收起操作条，不会误触内部 `ListItem`。

### 全滑触发与边缘兼容

开启 `AllowFullSwipe`（默认开启）时，拖过操作条并越过全滑阈值后，会通过 `Haptics` 触发中等震动提示，并在松手时自动执行该侧首个可见且可用的操作。位于可返回的 `NavigationStack` 中时，从左边缘（`NavigationStack.EdgeWidth`）开始的右滑会自动让路给页面栈的边缘返回手势，不与 `LeadingActions` 冲突。

### Token

`SwipeableRowToken` 保存几何尺寸：`ActionWidth`（76）、`IconExtent`（20）、`IconGap`（4）与 `DisabledOpacity`（0.5）。颜色（`Surface`、`SurfaceMuted`、`Accent`、`Danger`）全部来自 ArcDesign Token。

## API 参考

<!-- api: MobileSwipeableRow -->

<!-- api: MobileSwipeRowAction -->

## 无障碍

侧滑手势并非对所有用户都显而易见，关键操作应同时在详情页或 `ActionSheet` 中提供替代入口。每个露出的操作按钮都以 `Label` 作为无障碍名称，支持键盘焦点且高度至少 44 px。

## 动效

在操作条宽度内行内容一比一跟手滑动，超出后带橡皮筋阻尼，松手时将手指速度交给平滑弹簧吸附展开或收起。减弱动效时行直接跳到展开或收起位置，不拉伸，但全滑与点击操作仍正常工作。

## 响应式

- `SwipeableRow` 没有断点。它填满所在 `ListGroup` 或容器宽度，并将拖拽锁定在水平轴，不干扰列表的纵向滚动。
- 每个可见操作按钮宽 76 px（`ActionWidth`）、高至少 44 px；建议单侧控制在 1 到 3 个按钮，确保在 360 px 窄屏上行内容仍保留可见区域。
- 放在可返回的 `NavigationStack` 中时，左边缘起手的右滑会让路给系统/页面栈返回手势。
- 重要操作应搭配可见的替代入口。

## 相关组件

- `MobileListGroup`：将侧滑行与标准 `ListItem`、`ListCell` 组合在同一分组卡片中。
- `MobileActionSheet`：单行操作超过三个时更合适。
- `MobileNavigationStack`：与左边缘返回手势协同工作。
