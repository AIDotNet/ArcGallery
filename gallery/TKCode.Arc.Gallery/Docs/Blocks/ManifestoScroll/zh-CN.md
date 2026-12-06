---
title: 宣言滚动
summary: 大号排版的编辑宣言区块：文字随滚动或拖动进度逐句亮起并锁定，最后自动绘出连笔手写签名。
source-hash: 751e0468faa1
---

<Demo name="Preview" />

## 何时使用

`ManifestoScroll` 把创始人寄语、产品理念或品牌宣言变成一段有节奏的阅读体验。未读词语以柔和的淡墨停驻，随阅读头扫过逐词点亮，句末锁定为清晰前景色并保留高亮短语，最终以一笔流利的 SVG 手写签名和升起的落款收尾。

- **关于我们或产品理念区块**：用三到五句精炼的原则阐明核心主张。
- **发布会宣言或创始人来信**：以手写签名自然收束。
- **独立编辑卡片**：既可随页面滚动驱动，也可通过滚轮、键盘方向键或右侧进度条交互浏览。

## 何时不用

- **长篇多段文章或技术文档**：请使用 `Markdown`。此区块专为 30 到 60 词的大号标题排版设计。
- **配合界面截图讲解产品流程**：请使用 `ScrollStory` 或 `ZoomIntoUi`。
- **简短的客户评价轮播**：请使用 `StudioPerspectives`。

## 用法

`ManifestoScroll` 位于 `TKCode.Arc.Blocks.Marketing` 包中（通过 `UseArcBlocksMarketing()` 注册，也已包含在聚合包 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。放在可滚动页面里时，`TracksScroll`（默认 `true`）会把祖先 `ScrollViewer` 的滚动位置映射到 `Progress`（`0` 到 `1`），在区块高于视口时平滑固定舞台。

```xml
<arc:ManifestoScroll Label="Manifesto"
                     AuthorName="Elena Vance"
                     AuthorRole="Founder, Northstar Studio" />
```

### 自定义句子与强调短语

为 `Sentences` 设置 `ManifestoSentence` 列表。在 `Text` 中用单个星号包裹任意短语（`*...*`），或设置 `Highlight`、`EmphasisWords`，即可在句子锁定后继续以 `Series1` 强调色保持点亮。为 `SignaturePath` 传入自定义 SVG 路径（支持 `M`、`L`、`C`、`S`、`Q`、`T`、`A`、`Z` 命令）即可绘制专属签名；将 `SignaturePath`、`AuthorName` 与 `AuthorRole` 设为 `null` 则隐藏签名区域。

```csharp
manifesto.Sentences =
[
    new ManifestoSentence("Software should feel *considered,* never merely assembled.", label: "Craft"),
    new ManifestoSentence("Every millisecond of hesitation is a *quiet tax* on attention.", label: "Speed"),
    new ManifestoSentence("Less noise, clearer defaults, and *nothing in the way.*", label: "Clarity")
];
manifesto.ActiveSentenceChanged += (_, e) => UpdateChapter(e.NewIndex, e.LockedCount);
manifesto.SignatureCompleted += (_, e) => ShowFollowUp(e.AuthorName);
```

### 拖动进度与代码控制

将 `TracksScroll="False"` 可改为完全由双向绑定（如 `arc:Slider`）、鼠标滚轮、点击或拖动右侧进度条（`ShowProgressRail`）以及键盘快捷键驱动 `Progress`。调用 `JumpToSentence(index)` 可直接跳到指定句子，调用 `Replay()` 可将进度重置为 `0`、解锁全部句子并清空签名笔画。

## API 参考

<!-- api: ManifestoScroll -->

## 无障碍

- 区块支持聚焦（`Focusable="True"`）并带有 Arc 延迟键盘焦点环，无障碍名称取自 `Label`（`"{Label}, scroll to read"`）。
- 去掉星号标记的完整宣言全文与签名落款会作为帮助文本暴露给辅助技术，屏幕阅读器无需拖动滚动位置即可完整朗读。
- 动效低于完整级别时，滚动阻尼、词语位移倾斜与锁定按压都会关闭，但句子仍随 `Progress` 清晰点亮。

### 键盘

| 按键 | 操作 |
|---|---|
| `Down` / `PageDown` / `Space` | 前进到下一句，或在最后一句将签名绘制完成。 |
| `Up` / `PageUp` | 返回上一句，或在第一句回到起点（`0`）。 |
| `Home` / `End` | 直接跳至开头（`0`）或完全结束（`1`）。 |

## 动效

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 滚动进度平滑 | 在 `LiveLoop` 上通过临界阻尼弹簧（0.24 秒视觉时长）平滑跟随 | 立即贴合 `Progress` | 立即贴合 `Progress` |
| 词语点亮 | 阅读头扫过时，词语上升 14 px 并从最高 ±2.2° 倾斜回正 | 仅透明度点亮，无位移或倾斜 | 仅透明度点亮，无位移或倾斜 |
| 句子锁定 | 每词错开 20 ms 触发 94% 弹性轻压，普通词从高亮色落回正文色 | 立即落定 | 立即落定 |
| 签名与落款 | 按平滑展开的弧长逐步绘制笔画并伴随笔尖微光；落款上升 12 px | 沿路径绘制，无笔尖微光或上升 | 沿路径绘制，无笔尖微光或上升 |

## 响应式

- 大号排版在 920 px 最大内容列宽内随区块宽度自适应缩放，字号介于 30 px 到 64 px（行高系数 `1.18`）。
- 宽度低于 640 px（`:compact`）时，外边距从 `(48, 56)` 收紧至 `(20, 32)`，右侧进度条高度从 220 px 缩短至 132 px，并隐藏进度条上方的数字计数。

## 相关组件

- `ScrollStory`：将滚动叙事步骤与固定视觉舞台并排展示。
- `ZoomIntoUi`：随滚动在产品界面上平滑推拉镜头。
- `Markdown`：用于长篇文章与技术文档阅读。
