---
title: 磁力标志墙
summary: 带阻尼弹簧磁力场交互的客户标志墙：指针或键盘焦点经过时相邻标志平滑避让，点选任意品牌即可原地展开案例卡片。
source-hash: 5eab1c77bfa9
---

<Demo name="Preview" />

## 何时使用

`LogoField` 将静态的客户标志网格升级为具有物理触感的社会证明区块。指针滑过标志墙（或键盘焦点在格间移动）时，周围标志会沿阻尼谐振弹簧平滑让开，当前焦点标志微微放大并浮现核心成果指标；点选带有案例数据的品牌会在柔和变暗的标志墙上方展开居中案例卡片，并支持切换上一篇/下一篇故事。

- **客户页或落地页**：将有辨识度的品牌标志与量化成果指标、简短引语结合展示。
- **可探索的标志墙**：让访客无需跳转页面即可快速浏览各家客户成效。
- **高密度社会证明区**：在响应式网格中陈列 6 到 18 家合作团队。

## 何时不用

- **只需一行安静滚动的标志条且不需要案例卡片**：请使用 `LogoMarquee`。
- **侧重长段客户证言而非标志网格**：请使用 `StudioPerspectives`。
- **未获得展示授权的品牌标志**：内置的 12 家公司与引语均为虚构示例；上线前请仅替换为你有权展示的品牌。

## 用法

`LogoField` 位于 `TKCode.Arc.Blocks.Marketing` 包中（通过 `UseArcBlocksMarketing()` 注册，也已包含在聚合包 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。不设置 `Items` 时会展示 12 家虚构团队，自带品牌色、几何 SVG 标志与完整案例卡片。

```xml
<arc:LogoField Heading="Loved by 24,000+ product teams"
               Subtitle="Move across the field or select any team to read their story." />
```

### 单色调与固定列数

设置 `ShowBrandColors="False"` 可让所有标志与指标跟随当前主题前景色而非各自 `BrandColor`；设置 `Columns` 可锁定固定列数，替代默认的 6 / 4 / 3 响应式列数。

<Demo name="Monochrome" />

### 自定义品牌与案例处理

为 `Items` 传入 `LogoFieldItem` 列表。每一项支持 `Id`、`Name`、`BrandColor`、`IconPath`（SVG 路径数据）、`MetricValue`、`MetricLabel`、`Quote`、`AuthorName`、`AuthorRole`、`Summary`、`Url`、`IsEnabled` 与 `IsVisible`。未提供 `Quote`、`MetricValue` 或 `Summary` 的项目（`HasCaseStudy == false`）仍参与磁力场交互，但不会打开案例卡片。若想自行跳转到独立客户故事页，可订阅 `ItemInvoked` 并设置 `e.Cancel = true` 以阻止内置浮层打开。

```csharp
field.Items =
[
    new LogoFieldItem
    {
        Id = "veloce",
        Name = "Veloce",
        BrandColor = Color.Parse("#4F6BED"),
        IconPath = "M12 2a10 10 0 1 0 0 20 10 10 0 0 0 0-20zm0 5a5 5 0 1 1 0 10 5 5 0 0 1 0-10z",
        MetricValue = "3.4×",
        MetricLabel = "faster release cadence",
        Quote = "We moved our design system onto one token pipeline and eliminated weekly UI regressions.",
        AuthorName = "Maya Lindholm",
        AuthorRole = "VP of Engineering, Veloce"
    }
];
field.ItemInvoked += (_, e) =>
{
    if (!string.IsNullOrEmpty(e.Item.Url))
    {
        e.Cancel = true;
        OpenStory(e.Item.Url);
    }
};
```

### 调节磁力场参数

- `RepelRadius`（默认 `220` px）控制指针或聚焦磁贴周围触发相邻标志避让的作用半径。
- `RepelStrength`（默认 `34` px）控制基准径向推离距离；快速划过指针时推力最高放大至 `2×` 并柔和回落。
- `SelectedItem` 支持双向绑定；可在代码中调用 `OpenCaseStudy(item)` 与 `CloseCaseStudy()` 控制浮层，并监听 `SelectionChanged` 与 `CaseStudyClosed`。

## API 参考

<!-- api: LogoField -->

## 无障碍

- 区块暴露为 `Region` 地标，名称取自 `Label`（依次回退至 `Heading` 与 `"Customer logos"`）；`Heading` 为二级标题。
- 可交互标志磁贴采用漫游 Tab 焦点和 Arc 键盘焦点环。打开案例卡片时焦点移至关闭按钮，关闭后自动将焦点还给来源磁贴。
- 礼貌实时区域会播报打开的品牌与核心指标，以及案例卡片关闭的状态。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` / `Shift+Tab` | 通过漫游 Tab 焦点进入当前活动磁贴，或在打开的案例卡片内移动焦点。 |
| `Left` / `Right` / `Up` / `Down` | 卡片关闭时在二维网格的可交互磁贴间移动焦点；卡片打开时按 `Left` / `Right` 切换上一篇或下一篇案例。 |
| `Home` / `End` | 跳到第一个或最后一个可交互磁贴。 |
| `Enter` / `Space` | 激活聚焦的标志磁贴并打开其案例卡片。 |
| `Escape` | 关闭当前案例卡片并将焦点返回到来源磁贴。 |

## 动效

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 磁力避让 | 在 `LiveLoop` 上以 120 Hz 子步进运行欠阻尼谐振弹簧，邻近标志让开、焦点标志放大至 `1.08×`，静止后自动休眠零开销 | 禁用（`:static`）；磁贴固定在原位 | 禁用（`:static`）；磁贴固定在原位 |
| 案例卡片 | 背景遮罩淡入、标志墙变暗并模糊 `4 px`，卡片以 `Snappy` 弹簧缩放出现，品牌徽标沿 `Morph` 弹簧飞入卡片头部 | 瞬时透明度切换，无模糊与徽标飞入 | 立即 |
| 磁贴悬停表面 | 快速填充与阴影过渡 | 瞬时颜色过渡 | 立即 |

## 响应式

- `Columns` 为 `null` 时，列数跟随区块自身宽度：≥ 760 px 为 6 列，低于 760 px（`:compact`）为 4 列，低于 480 px（`:narrow`）为 3 列。
- 低于 760 px（`:compact`）时，外边距从 `(24, 64)` 收紧到 `(16, 44)`，网格间距从 14 降至 10 px，磁贴高度从 96 降至 84 px，标志尺寸从 28 降至 24 px。
- 低于 480 px（`:narrow`）时，标题字号进一步缩小，案例卡片内边距从 `(28, 26)` 收紧为 `(20, 20)`。

## 相关组件

- `LogoMarquee`：单行安静循环移动的品牌标志条。
- `StudioPerspectives`：无标志网格的全宽大号客户证言舞台。
- `StatsBand`：不带品牌标志的独立数据指标条。
