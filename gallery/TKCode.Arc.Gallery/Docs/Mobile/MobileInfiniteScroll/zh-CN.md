---
title: 移动端无限滚动
summary: 接近列表底部时自动触发加载更多的垂直滚动容器，内置加载指示器、已无更多与点击重试状态。
source-hash: 1b0e21a43ba8
---

<Demo name="Basic" />

## 何时使用

`InfiniteScroll` 将信息流、动态时间线或搜索结果包裹在垂直 `ScrollViewer` 中，在用户滚到底部前自动加载下一页。

- **无缝预加载**：通过 `Threshold`（默认 `80` px）控制距离底部多少像素时触发加载。
- **友好的异步生命周期**：可在 `LoadMoreRequested` 中调用 `GetDeferral()`（与 `PullToRefresh` 一致），或直接双向绑定 `IsLoading` 与 `Command`。
- **完善的失败与结束态**：设置 `HasError="True"` 会呈现 52 px 的点击重试底栏，设置 `HasMore="False"` 则显示 `FinishedText`。

实时示例在手机外框中运行，由鼠标模拟驱动；Android 与 iOS 真机上的触控惯性滚动尚未在此验证。

## 何时不用

- **短固定设置页**：直接将 `ListGroup` 放进可滚动 `Page`。
- **顶部下拉刷新**：可将 `InfiniteScroll` 放进 `PullToRefresh` 中组合使用。

## 用法

将 `InfiniteScroll` 放进 `IsScrollable="False"` 的 `Page` 中，使其内部 `ScrollViewer` 接管视口高度，并监听 `LoadMoreRequested` 或绑定 `Command`。

```xml
<arcm:InfiniteScroll xmlns="https://github.com/avaloniaui"
                     xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                     Threshold="80"
                     LoadingText="Loading more…"
                     FinishedText="You're all caught up">
    <arcm:ListGroup Header="Feed">
        <arcm:ListItem Content="Item 1" />
        <arcm:ListItem Content="Item 2" />
    </arcm:ListGroup>
</arcm:InfiniteScroll>
```

### 与 `PullToRefresh` 组合

`PullToRefresh` 会自动查找子树中的 `ScrollViewer` 且仅在 `Offset.Y <= 0` 时接管下拉，因此直接将 `<arcm:InfiniteScroll>` 作为 `<arcm:PullToRefresh>` 的内容即可同时拥有顶部下拉刷新与底部无限加载，且无手势冲突。

### Token

`InfiniteScrollToken` 保存 `FooterMinHeight`（52）、`SpinnerSize`（18）、`SpinnerThickness`（2）与 `ContentGap`（8）。加载旋转器强调色、状态文字颜色与字体均来自 ArcDesign Token。

## API 参考

<!-- api: MobileInfiniteScroll -->

## 无障碍

错误重试底栏保持 52 px 最小触控高度（`FooterMinHeight`），便于在触屏上轻松点按重试；加载、完成与错误状态均以可读文本呈现。

## 动效

`IsLoading` 为 true 时底栏显示 `ArcSpinner`；加载、已无更多与错误态之间即时切换，避免额外抖动。

## 响应式

- `InfiniteScroll` 没有断点，在竖屏手机、横屏手机与平板上均自动铺满 `Page` 内容区域。
- 默认禁用水平滚动，保证内部 `ListGroup` 与 `SwipeableRow` 保持满宽排布。

## 相关组件

- `MobilePullToRefresh`：可包裹在 `InfiniteScroll` 外层的下拉刷新容器。
- `MobileListGroup`：常放于 `InfiniteScroll` 内的分组列表容器。
- `MobileSwipeableRow`：信息流中支持左右侧滑操作的列表行。
