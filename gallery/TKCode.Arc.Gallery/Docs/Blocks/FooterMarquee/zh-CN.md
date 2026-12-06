---
title: 跑马灯页脚
summary: 编辑风格网站页脚：整合品牌导语、总部实时时钟、响应式链接列、暂停与回到顶部控件，以及响应页面滚动与拖拽甩动的大字词标跑马灯。
source-hash: eb9c392c42b4
---

<Demo name="Preview" />

## 何时使用

`FooterMarquee` 在清晰的多列网站导航下方铺开一条横贯全宽的动态大字词标带，为营销页或创意工作室站点画上富有记忆点的句号。超大词标持续巡航，随页面纵向滚动加速并倾斜，指针悬停时平滑放缓，还支持横向按住拖擦与惯性甩动；底部工具行包含版权信息、法律链接、暂停/播放动效开关以及平滑回到顶部按钮。

- **旗舰落地页或设计工作室网站**：需要极具辨识度的字标排版收尾。
- **产品官网**：将四列站点导航、总部实时时钟与动态品牌词标带融为一体。
- **位于 `ScrollViewer` 内的长页面**：纵向滚动动量会自然带动底部词标加速倾斜。

## 何时不用

- **极简文档页脚或需要内联订阅表单的页脚**：请使用 `SiteFooter`，它提供带邮件订阅的 `Columns`、`Minimal` 以及 `Logo` 三种布局。
- **应用内部状态栏或高密度工作台底栏**：`FooterMarquee` 是面向整页的营销页脚。
- **收尾行动号召横幅**：请在页脚上方使用 `CtaSection`，让页脚专注承担导航与品牌落款。

## 用法

`FooterMarquee` 位于 `TKCode.Arc.Blocks.Marketing` 包中（通过 `UseArcBlocksMarketing()` 注册，也已包含在聚合包 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。不设置属性时会渲染示例 `Northwind` 品牌、苏黎世实时时钟、四列导航链接、法律链接以及带旋转 `✦` 星标的跑马灯。

```xml
<arc:FooterMarquee Wordmark="Northwind"
                   Tagline="Operations software for teams that move physical things."
                   Company="Northwind Labs" />
```

### 自定义品牌、链接列与链接

可通过 `Wordmark`、`Tagline`、`Company`、`Year`（或直接设置 `Copyright`）、`Location`（`FooterMarqueeLocation`，设为 `null` 隐藏实时时钟）与 `SeparatorText`（默认 `"✦"` 绘制旋转四角几何星，自定义文本则渲染为缓存排版分隔符）定制外观。为 `Columns`（`FooterMarqueeColumn`）和 `LegalLinks`（`FooterMarqueeLink`）传入链接数据，并监听 `LinkInvoked`（`FooterMarqueeLinkInvokedEventArgs`）或绑定 `LinkCommand`。若 `LinkInvoked` 未被标记为已处理，绝对 `http`、`https` 与 `mailto` 地址会自动通过系统启动器打开。

<Demo name="CustomBrand" />

```csharp
footer.Columns =
[
    new FooterMarqueeColumn(
        "Platform",
        new FooterMarqueeLink("Components", "/components"),
        new FooterMarqueeLink("Tokens", "/tokens", badge: "New")),
    new FooterMarqueeColumn(
        "Studio",
        new FooterMarqueeLink("Careers", "/careers", badge: "Hiring"),
        new FooterMarqueeLink("Status", "https://status.solstice.example", isExternal: true))
];
footer.LinkInvoked += (_, e) =>
{
    e.Handled = true;
    NavigateTo(e.Link.Href);
};
```

### 调节动效速度与滚动联动

- `BaseSpeed`（默认 `68` px/s）设定静止巡航速度；`HoverSpeedFactor`（默认 `0.18`）决定精细指针悬停时的减速倍率。
- `ScrollBoost`（默认 `1.8`，设为 `0` 禁用）将 `ScrollContainer`（或最近的祖先 `ScrollViewer`）的纵向滚动速度耦合为跑马灯加速度与倾斜角，最大倾角由 `MaxSkewDegrees`（默认 `12°`）限制。
- `IsDraggable`（默认 `true`）启用横向拖拽擦洗与惯性甩动；`IsPaused` 支持双向绑定，也可调用 `TogglePause()` 切换。还可从自定义滚动容器或代码调用 `ApplyScrollImpulse(deltaY)` 与 `Fling(velocityX)`。
- 监听 `BackToTopRequested` 并设置 `e.Handled = true` 可替换默认的平滑滚回顶部行为，或设置 `IsBackToTopVisible="False"` 隐藏该按钮。

## API 参考

<!-- api: FooterMarquee -->

## 无障碍

- 页脚暴露为 `ContentInfo` 地标，名称取自 `Label`；品牌导语中的词标为二级标题。
- 导航列分组以 `NavigationLabel` 命名，每列链接以列标题暴露为 `List`；法律链接分组以 `LegalLabel` 命名。
- 带 `Href` 的链接暴露为 `Hyperlink`，无 `Href` 的链接暴露为 `Button`；行内徽章会自动拼入无障碍名称。
- 超大跑马灯带标记为纯装饰（`AccessibilityView.Raw`），确保屏幕阅读器只读出一次品牌标题而不会重复朗读词标副本。
- 暂停/播放按钮实现 `IToggleProvider`，动态更新无障碍名称（`PauseActionName` / `PlayActionName`），并通过礼貌实时区域播报 `PausedAnnouncement` 或 `ResumedAnnouncement`。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` / `Shift+Tab` | 依次在导航链接、法律链接、暂停/播放开关与回到顶部按钮间移动焦点。 |
| `Enter` / `Space` | 激活当前聚焦链接、切换跑马灯动效或滚回页面顶部。 |

## 动效

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 词标跑马灯 | 在 `LiveLoop` 上持续巡航，经弹簧耦合滚动加速与倾斜，悬停减速至 0.18×，支持横向拖拽与惯性甩动及星标随路程旋转 | 单次居中直立显示并适配视口宽度；停止循环、禁用拖拽并隐藏暂停按钮（`:static`） | 与减弱相同 |
| 链接与工具按钮悬停 | 快速前景/背景过渡；外链箭头移向 `(1, -1)` px，回到顶部箭头上移 `2` px | 瞬时切换 | 瞬时切换 |
| 回到顶部滚动 | 在 `MotionValue<double>` 上执行 `Considered` 缓动滚回顶部（用户手动滚动时立即让位取消） | 立即跳回顶部 | 立即跳回顶部 |

## 响应式

- 断点跟随页脚自身宽度，而非窗口宽度。
- 宽度 ≤ 880 px（`:stacked`）时，品牌导语堆叠到链接列上方，间隔 36 px。
- 宽度 ≤ 560 px（`:narrow`）时，上下内边距收紧，链接网格从最多 4 列切为 2 列，底部法律与工具栏转为纵向堆叠。
- 超大词标字号随视口宽度自适应缩放（动态模式 `56`–`210` px，静态适配模式 `36`–`210` px）。

## 相关组件

- `SiteFooter`：提供经典分列（含邮件订阅）、极简与渐隐标志三种网站页脚布局。
- `CtaSection`：适合放在页脚正上方的收尾行动号召区块。
- `LogoMarquee`：适合展示客户标志循环条而非整站页脚。
