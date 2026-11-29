---
title: 移动端分页轮播
summary: 支持橡皮筋越界阻尼、速度吸附、可点击圆点指示器及首屏左缘让路给返回手势的横向触摸分页轮播。
source-hash: 6a522f5fa75a
---

<Demo name="Basic" />

## 何时使用

`CarouselPager` 用于展示一组满宽横向可滑动页面（引导页、商品图集或精选卡片），并在下方提供可点击的圆点指示器。

- **嵌套滚动友好**：垂直方向拖拽自动让给父级 `Page` 滚动；第 1 页左侧 24 px 边缘自动让路给 `NavigationStack` 的右滑返回手势，不产生手势冲突。
- **跟手吸附与触觉**：横向拖拽一比一跟手，首尾页越界呈现橡皮筋阻力，松手按速度投影平滑吸附，并在切页时触发 `HapticKind.Selection`。

实时示例在手机外框中运行，由鼠标模拟驱动；Android 与 iOS 真机上的甩动惯性与震动效果尚未在此验证。

## 何时不用

- **带文字标签的并列视图切换**：使用 `Segmented` 或 `Tabbar`。
- **长列表流**：使用 `ListGroup` 或 `InfiniteScroll`。

## 用法

直接在 `CarouselPager` 内放置页面控件（内联 `Items`），或绑定 `ItemsSource` 与 `ItemTemplate`。双向绑定 `SelectedIndex`，按需启用 `Loop="True"`、关闭指示器 `ShowIndicators="False"`，或配置 `AutoPlayInterval`（拖拽期间自动暂停）。

```xml
<arcm:CarouselPager xmlns="https://github.com/avaloniaui"
                    xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                    Height="180"
                    Loop="True">
    <Border Padding="16">
        <TextBlock Text="First slide" />
    </Border>
    <Border Padding="16">
        <TextBlock Text="Second slide" />
    </Border>
</arcm:CarouselPager>
```

### 编程控制翻页

代码中可调用 `Next()`、`Previous()` 或 `GoTo(index)` 翻页；`SelectionChanged` 会携带 `OldIndex` 与 `NewIndex`。

### Token

`CarouselPagerToken` 保存 `IndicatorSize`（7）、`ActiveIndicatorWidth`（18）、`IndicatorSpacing`（6）与 `IndicatorStripHeight`（32）。激活与未激活指示点颜色来自 ArcDesign Token（`Accent` 与 `BorderStrong`）。

## API 参考

<!-- api: MobileCarouselPager -->

## 无障碍

`CarouselPager` 支持键盘聚焦并使用左/右/Home/End 键切换页面。下方指示点具备 32 px 高的可点热区，无需滑动即可直达任意页。

## 动效

轨道水平位移由 `MotionValue<double>` 搭配 `Springs.Smooth` 驱动：拖拽一比一跟手，首尾越界使用 `RubberBand`，松手将速度交给弹簧停靠。减弱动效时直接切换页面。

## 响应式

- `CarouselPager` 没有断点：每个子页自动匹配视口精确宽度，从 360 px 窄屏手机到横屏与平板均可随尺寸变化实时重排。
- 建议为 `CarouselPager` 指定明确 `Height`（或放入有限高容器），以保证页面视口高度稳定。

## 相关组件

- `MobileNavigationStack`：首屏左边缘滑动时会主动让路给其返回手势。
- `MobileSegmented`：带文字标签的横向分段切换控件。
- `MobileInfiniteScroll`：垂直触底分页加载容器。
