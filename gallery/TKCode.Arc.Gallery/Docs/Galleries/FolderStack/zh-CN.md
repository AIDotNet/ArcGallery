---
title: Folder stack
summary: 翻盖张开并将照片像手牌一样扇形展开的文件夹组件，支持飞出大图预览。
source-hash: 070d4d679b97
---

<Demo name="Preview" />

## 何时使用

`FolderStack` 呈现一个带磨砂玻璃前盖、边缘微微露出照片的交互式文件夹。鼠标悬停或点击时，前盖以 3D 透视向前翻开，文件夹中的照片从中间向两侧扇形展开如同一手纸牌；悬停或聚焦任意卡片会将其抬起并把相邻卡片轻轻推开；点击卡片会将其飞出至舞台中央，在模糊遮罩前大图预览，其余卡片随之收回文件夹内。

- **首屏视觉与空状态**：一眼展示文件夹、相册或项目里包含的内容。
- **附件预览**：为少量图片附件提供富有触感与趣味的展开体验。
- **作品集与灵感板**：无需铺满网格即可精致呈现一组精选视觉素材。

## 何时不用

- **密集的文件管理器**：当用户需要浏览、筛选或排序大量文件时，请改用 `Table`、`DataGrid` 或 `PhotoGrid`。
- **大批量图片集合**：超过约 7 张图片时扇形手牌会显得拥挤；请改用 `LightboxGallery` 或 `PhotoGrid`。
- **没有缩略图的非图片文件**：卡片面向照片或视觉缩略图设计。

## 用法

`FolderStack` 位于 `TKCode.Arc.Special` 包中。在 `UseArc(...)` 中与 `UseArcControls()` 一同调用 `UseArcSpecial()`（或按需调用 `UseFolderStack()`）注册：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcSpecial());
```

可以直接在 `<arc:FolderStack>` 内编写 `FolderStackItem`（`Items` 为默认内容属性），也可以将 `ItemsSource` 绑定到 `FolderStackItem`、`ImageSource`、`Uri` 或路径字符串集合。通过设置 `Height` 可调整舞台高度（默认 `400`）。

```xml
<arc:FolderStack Label="Moodboard" Height="400">
    <arc:FolderStackItem Id="chair"
                         Title="lounge-chair.jpg"
                         Alt="Oak lounge chair"
                         ImageSource="https://example.com/photos/lounge-chair.jpg" />
    <arc:FolderStackItem Id="lamp"
                         Title="ceramic-lamp.jpg"
                         Alt="Ceramic lamp"
                         ImageSource="https://example.com/photos/ceramic-lamp.jpg" />
    <arc:FolderStackItem Id="throw"
                         Title="linen-throw.jpg"
                         Alt="Linen throws"
                         ImageSource="https://example.com/photos/linen-throw.jpg" />
</arc:FolderStack>
```

### 悬停、固定与预览控制

- `OpenOnHover`（默认 `true`）在鼠标移入文件夹时自动展开、移出舞台时收起，除非用户点击将其固定打开（点击触发器或调用 `Open()` 会固定展开）。触控与键盘始终通过点击/激活切换。
- `MaxVisible`（默认 `5`，范围 `1`–`12`）限制同时扇形展开的可见文件数量，底部标签仍统计所有可见文件总数。
- `IsOpen` 与 `SelectedItem` 支持双向绑定，配套 `OpenChanged`、`SelectionChanged` 和 `ItemInvoked` 事件，以及 `Open()`、`Close()`、`Toggle()`、`OpenPreview(item)` 与 `ClosePreview()` 方法。

### 性能设计

- 所有卡片、背板与磨砂玻璃前盖只在尺寸变化时布局一次，动画期间完全通过变换矩阵在单一共享弹簧循环中驱动，稳定后立即休眠——每帧零布局重排、零堆内存分配。
- 卡片控件按 `MaxVisible` 复用池化，图片通过 `ArcImage` 异步解码，合成器背景模糊在静止时自动放宽易失缓存，隐藏或开启 `ReduceTransparency` 时彻底关闭模糊。

## API 参考

<!-- api: FolderStack -->

<!-- api: FolderStackItem -->

## 无障碍

- 文件夹触发器暴露为带 `ExpandCollapse` 状态的 `Button`，无障碍名称由 `Label` 与可见文件总数构成（例如 `"Moodboard, 7 files"`）。
- 文件夹合上时露出的卡片不参与焦点与命中测试；展开后每张启用的卡片都是可聚焦的 `Button`，命名为 `"Preview {Title}"`（可通过 `PreviewLabelFormat` 自定义）。
- 打开预览时焦点移至关闭按钮（`CloseLabel`，默认 `"Close preview"`）；关闭预览时焦点回到对应文件卡片。

### 键盘交互

| 按键 | 操作 |
|---|---|
| Enter / Space（在文件夹上） | 打开或关闭文件夹。 |
| Tab | 文件夹展开后在扇形卡片间移动焦点。 |
| Left / Right（或 Up / Down） | 在启用的手牌卡片间切换焦点；聚焦的卡片自动抬起并推开相邻卡片。 |
| Enter / Space（在卡片上） | 飞出打开该文件预览并将焦点移至关闭按钮。 |
| Escape | 关闭预览并将焦点返回原卡片；再按一次则合上文件夹并将焦点返回触发器。 |

## 动效

- 磨砂玻璃前盖以带轻微弹性的弹簧沿底边进行 3D 透视翻折（`520 px` 透视下 `-34°`），照片从中间向两侧以每步 `35 ms` 交错扇形展开。
- 悬停或聚焦卡片会将其向上抬起 `16 px`、放大 `1.06×`，并将两侧相邻卡片各推开 `3.5°`。
- 点击卡片时它以形变弹簧飞到舞台中央（层级位于遮罩之上），其余卡片收回文件夹；关闭时从任意中途姿态平滑衔接反向收回。

| 变化 | 完整动效 | 减弱动效 | 关闭动效 |
|---|---|---|---|
| 展开 / 收起与悬停抬起 | 保留速度的物理弹簧与中心向外错峰 | 立即到位 | 立即到位 |
| 预览飞出与背景遮罩 | 形变弹簧 + 模糊遮罩淡入淡出 | 卡片立即到位，仅保留遮罩快速淡入淡出 | 立即切换 |

## 响应式表现

- 扇形半径与卡片缩放会跟随舞台宽度自适应缩小至最低 `55%`，在 `320 px` 窄屏上也能完整容纳。
- 预览尺寸会自动缩放以适配较窄或较矮的舞台，并在卡片下方保留标题空间。
- 悬停展开仅对鼠标指针生效；触控设备点击文件夹展开、点击卡片预览。

## 相关组件

- `LightboxGallery` 从瀑布流网格打开全屏可缩放照片查看器。
- `PhotoGrid` 以等高行或瀑布流排列较大规模的图片集合。
- `InfiniteMoodboard` 以惯性自由漫游无限二维视觉灵感画布。
