---
title: Infinite moodboard
summary: 可以带着惯性四处抛动的无限二维照片画布，点击任意照片即可平滑放大至占满画框。
source-hash: 3212b367fd4f
---

<Demo name="Preview" />

## 何时使用

`InfiniteMoodboard` 将一组照片与视觉参考铺展在向四周无缝延展的二维画布上。拖动松手后画布会带着惯性继续滑行；每个卡片带有确定的景深层级，在快速平移时呈现出细腻的视差尾随与轻微倾角。点击或激活任意卡片，它会以连续的弹簧形变放大至占满画框，背景画布随之虚化变暗，关闭时再准确飞回画布上的原位置。

- **创意参考与灵感板**：适合以自由漫游的方式浏览摄影、材质、配色与草图，而非自上而下逐行阅读。
- **作品集与编辑式展陈**：让访客在空间中发现作品，并在不离开画布的情况下全画幅端详细节。
- **设计方向评审**：支持展示精选视觉研究卡片（即使暂未提供外部图片或仍在加载，也会依据 `AccentColor` 渲染成套的几何渐变构图）。

## 何时不用

- **有明确顺序或需要检索的目录**：无限循环画布没有固定的起点和终点；如果顺序很重要，请改用 `PhotoGrid` 或可筛选网格。
- **需要全窗灯箱与高倍细节缩放**：如果用户需要在单张高清照片内双指缩放与拖动查看细节，请使用 `LightboxGallery`。
- **单件商品的少量多角度展示**：固定缩略图条搭配主图更适合用 `ProductGallery`。

## 用法

`InfiniteMoodboard` 位于 `TKCode.Arc.Special` 包中。在 `UseArc(...)` 里与 `UseArcControls()` 一同调用 `UseArcSpecial()` 注册：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcSpecial());
```

可以直接在 `<arc:InfiniteMoodboard>` 内编写 `MoodboardItem`（`Items` 为默认内容属性），也可以在代码或绑定中传入 `IList<MoodboardItem>`（包括 `ObservableCollection<MoodboardItem>`）。请为画板指定明确的高度，或将其放在拉伸的 `Grid` 单元格中。

```xml
<arc:InfiniteMoodboard Height="420"
                       Label="Studio references"
                       CellWidth="200"
                       CellHeight="220"
                       Gap="18">
    <arc:MoodboardItem Id="kiln"
                       Title="Kiln glaze No. 4"
                       Caption="Stoneware test tile fired in reduction."
                       ImageSource="https://example.com/studio/kiln.jpg"
                       AccentColor="#C96A4B"
                       AspectRatio="0.78" />
    <arc:MoodboardItem Id="harbour"
                       Title="Harbour dusk"
                       Caption="Sodium streetlamps across slack tide."
                       ImageSource="https://example.com/studio/harbour.jpg"
                       AccentColor="#2E4A7D"
                       AspectRatio="1.48" />
    <arc:MoodboardItem Id="arcade"
                       Title="Limestone arcade"
                       Caption="Afternoon shadows along the cloister."
                       AccentColor="#C9A97E"
                       AspectRatio="0.72" />
</arc:InfiniteMoodboard>
```

每个 `MoodboardItem` 会在 `ImageSource` 解码完成后淡入显示，此前（或未提供图片时）则绘制由 `AccentColor` 派生的编辑式渐变构图，确保初始画面立刻饱满协调。设置 `AspectRatio`（宽除以高）可在图片加载前锁定卡片比例；保持默认的 `0` 时，卡片会采用图片实际比例或确定的预设比例。将 `IsEnabled` 设为 `False` 会降低卡片不透明度并将其移出点击与键盘焦点；将 `IsVisible` 设为 `False` 则将其完全移出平铺。

### 网格间距与惯性摩擦

- `CellWidth`（默认 `200`，范围 `48`–`800`）与 `CellHeight`（默认 `220`，范围 `48`–`800`）决定环形网格中每个槽位的边界尺寸，`Gap`（默认 `18`，范围 `0`–`160`）保证相邻卡片的最小间距，使任意位置都不会重叠。
- `Friction`（默认 `0.94`，范围 `0.5`–`0.995`）控制甩动滑行时每 60Hz 帧的速度保留系数。数值越高滑行越远，数值越低则停得越利落。
- 画板采用确定的行步长进行环形平铺以拉开相同卡片的距离，并只挂载当前视口加少量缓冲区内的复用卡片池，无论平移多远都不会分配新的可视化控件。

### 放大查看与代码控制

`SelectedItem` 表示当前放大的 `MoodboardItem`（未展开时为 `null`），支持双向绑定。点击卡片会引发 `ItemInvoked`（携带 `Item` 与 `Index`），且在 `IsZoomEnabled` 为 `true`（默认）时展开卡片并引发 `SelectionChanged`（携带 `OldItem` 与 `NewItem`）。`ShowCaptions`（默认 `true`）控制展开后底部的标题与说明胶囊是否显示。

也可以通过 `Open(item)`、`Close()`、`PanBy(delta)` 与 `ResetView()` 在代码中控制展开状态与视角：

```csharp
Board.SelectionChanged += (_, e) =>
{
    StatusText.Text = e.NewItem is { } item ? $"Viewing {item.Title}" : "Board";
};
Board.ItemInvoked += (_, e) =>
{
    LogInvoke(e.Index, e.Item.Id);
};

Board.Open(featuredItem);
Board.Close();
Board.PanBy(new Vector(240, -120));
Board.ResetView();
```

### 最佳实践

**建议**

- 至少提供 8 到 12 张不同的 `MoodboardItem`，在常见视口尺寸下让重复出现隔得足够远。
- 混搭竖版、方形与横版的 `AspectRatio`，赋予错落网格自然的编辑节奏。
- 为每项填写 `Title`（可选填 `Caption`），既方便展开时展示说明，也能让读屏软件准确播报。
- 为自由漫游的画板配一个 `ResetView()` 按钮，方便用户随时回到原点。

**避免**

- 在大视口里只放两三张卡片，否则环形重复会很明显。
- 在没有高度约束的 `StackPanel` 里省略 `Height`；请设置明确高度或放入拉伸的 `Grid`。
- 在较小的画框里把 `Friction` 调到接近 `0.995`，过长的滑行会不易停住。

## API 参考

<!-- api: InfiniteMoodboard -->

## 无障碍

- 画板暴露为由 `Label`（默认 `"Moodboard"`）命名的 `Group`，附带帮助文本 `"Pannable board"`；内置礼貌模式状态区域会在展开或切换照片时播报当前卡片名称。
- 每个可见且启用的卡片都是可聚焦的 `Button`，名称取自 `Title`（依次回退到 `Caption`、`Id` 或 `"Photo N"`）。禁用项会被键盘导航跳过，隐藏项不会进入可访问树。
- 指针点击聚焦不绘制焦点环；键盘聚焦时在当前卡片或展开照片周围显示统一的焦点环。
- 展开照片后焦点会移至展开卡片（同时提供可访问的关闭、上一张与下一张按钮）；关闭时焦点自动回到画板上的原卡片。

### 键盘交互

| 按键 | 操作 |
|---|---|
| 方向键（画板状态） | 沿对应方向平移一格并将焦点移至相邻的启用卡片。 |
| Home（画板状态） | 将视角重置到 `(0, 0)` 并聚焦最接近中心的卡片。 |
| End（画板状态） | 平滑移至并聚焦 `Items` 中最后一项启用卡片。 |
| Enter 或 Space | 在画板卡片上触发并展开；在展开的大图上关闭返回。 |
| Left / Right（展开状态） | 切换到上一张或下一张启用照片。 |
| Home / End（展开状态） | 跳转到第一张或最后一张启用照片。 |
| Escape（展开状态） | 关闭展开照片并将焦点还给原卡片。 |

## 动效

- 拖动直接跟随指针；松手后以与帧率无关的指数衰减按 `Friction` 延续甩动速度（上限 4200 px/s）。
- 每个网格槽位带有确定的视差深度（`0.72`–`1.28`），高速平移时产生细腻的深度尾随与微幅速度倾角（最高 ±2.4°），指针悬停时卡片轻抬 `1.022×`——全程仅写入每帧 `MatrixTransform`，不触发布局重排。
- 展开时照片以 `0.44 s` 视觉弹簧（弹性 `0.04`）从当前实时槽位形变至全画幅，同时底层画布微缩（`0.965×`）、虚化（最高 `6 px`）并由遮罩压暗；关闭时以 `0.38 s` 临界阻尼弹簧干净飞回原槽位。
- 展开状态下向下拖动照片会轻微缩小并渐隐遮罩；下拉超过 `88 px` 或甩动速度超过 `480 px/s` 即关闭，否则以 `0.28 s` 弹簧回弹。

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 拖动与甩动 | 惯性滑行、景深视差尾随与轻微速度倾角 | 直接平移，无滑行、视差与倾角 | 直接平移，无滑行、视差与倾角 |
| 展开与关闭 | 与实时槽位之间的共享元素弹簧形变 | 原地快速淡入淡出 | 立即打开与关闭 |
| 下拉取消 / `ResetView` | 弹簧回弹或平滑滑回原点 | 立即到位 | 立即到位 |

## 响应式行为

- `InfiniteMoodboard` 占满布局分配的宽高，最小高度为 `240 px`。请放入拉伸的 `Grid` 单元格或显式指定 `Height`。
- 只有与视口相交的卡片及外围一圈缓冲区会被挂载；窗口尺寸变化时复用池会自动增减。
- 宽度小于 `520 px` 时，展开照片自动切换为更紧凑的边距，在手机或窄栏中保留充足画面空间。
- 同时支持鼠标拖动、触屏拖动以及双轴滚轮与触控板平移；展开后支持竖直下拉关闭。

## 相关组件

- `LightboxGallery` 从等大缩略图网格全屏打开支持缩放的灯箱。
- `PhotoGrid` 将不同比例的照片排成等高行或瀑布流，不作无限循环平铺。
- `CoverFlow` 以三维透视书架的方式呈现方形或竖版封面。
- `GradientMesh` 提供实时交互式网格渐变编辑器与动态背景渲染器。

| 组件 | 适合的场景 |
|---|---|
| `InfiniteMoodboard` | 在无边界画布上自由漫游与空间浏览 |
| `LightboxGallery` | 有限照片网格，支持全窗放大与拖动查看细节 |
| `PhotoGrid` | 需要清晰顺序、按各自比例自适应重排的照片集 |
| `CoverFlow` | 带有透视感的逐张封面翻阅 |
