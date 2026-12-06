---
title: 全屏面板
summary: 将任意面板、图表、编辑器或页面局部放大到内容区、整个窗口或系统全屏，且不重建视觉内容、不丢失状态。
source-hash: 6070096968e9
---

<Demo name="Preview" />

## 何时使用

当用户需要把仪表盘卡片、图表、数据表格、编辑器或预览面板单独放大查看，随后无缝返回原布局时，使用 `FullScreenPanel` 包裹该区域。

- **完整保留状态**：展开时仅将舞台节点临时移入覆盖层而不重新实例化，数据绑定、滚动位置和交互状态完全保留。
- **三种全屏作用域**：支持 `Content`（标题栏下方或最近的 `ArcOverlayHost` 内）、`Window`（铺满整个窗口客户区）和 `System`（同步进入系统 `WindowState.FullScreen`）。

## 何时不用

- **展示独立的模态任务或确认对话框**：使用 `Dialog` 或 `Drawer`。
- **仅在标题栏切换整个窗口全屏**：使用 `TitleBar.ShowFullScreenButton="True"` 或 `ArcWindow.ToggleFullScreen()`。

## 用法

双向绑定 `IsFullScreen`，或调用 `ToggleFullScreen()` / `ToggleFullScreenCommand`。默认按 Escape 退出全屏（`ExitOnEscape="True"`）。

```xml
<arc:FullScreenPanel IsFullScreen="{Binding IsExpanded}" Mode="Content">
    <Border Padding="16">
        <TextBlock Text="展开的仪表盘视图" />
    </Border>
</arc:FullScreenPanel>
```

## API 参考

<!-- api: FullScreenPanel -->

## 无障碍

- 当 `ExitOnEscape="True"` 且内部浮层或编辑器未先消费该按键时，按 Escape 可安全退出全屏。
- 舞台移入与移出覆盖层期间保留面板内部的键盘焦点。

## 动效

- 展开与还原通过无重建的舞台迁移即时完成，避免布局闪烁，在所有 `ArcMotionLevel` 下表现一致。

## 响应式表现

- 展开期间覆盖层宿主会随窗口尺寸变化实时贴合目标层边界。
- 还原前原位置保留等尺寸占位，避免周围布局跳动。

## 相关组件

- `ArcWindow` 与 `TitleBar`（`ShowFullScreenButton`）：用于整窗全屏切换。
- `ArcOverlayHost`：用于限定应用内浮层与 `Content` 模式局部全屏的挂载范围。
