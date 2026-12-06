---
title: 波浪文字
summary: 悬停、进入视口或通过代码播放时，每个字母沿弹性行进波起伏的展示文字。
source-hash: 874b2d0c1885
---

<Demo name="Preview" />

## 何时使用

`WaveText` 为简短标题或标语赋予富有触感的物理波浪。每个字素各自拥有独立的弹簧或重力体，在跃起时于 OKLab 空间向 `WaveForeground` 过渡，随后平稳回落至 `Foreground`。它适用于强调表现力的界面，让指针掠过标题时产生生动回应，同时不拖慢阅读。

- **产品首屏或活动标题**：落地页顶部的简短标语，进入视口时扫过一次，指针划过时泛起涟漪。
- **庆祝或里程碑标题**：“发布日到来”或“已服务 10,000 个工作区”，用 `Bounce` 或 `Scatter` 增添轻快的分量感。
- **交互式品牌字标**：关于对话框或启动页标题，配合 `Trigger="Hover"` 在未被触碰前保持安静。
- **展示页中的受控触发**：配合 `Trigger="Manual"` 与 `Play()`，在步骤切换或按钮点击时送出一道完整波浪。

## 何时不用

- **引导页或设置页的平静首帧入场**：使用 `TextReveal`。它的词从裁剪区升起一次后便静止，不响应悬停。
- **长页面中随滚动出现的分节标题**：使用 `InViewTitle`。
- **表示后台持续工作的状态行**：使用 `TextShimmer`，它会在任务进行期间柔和循环。
- **在状态间切换文案的短标签**：使用 `TextMorph`，它会在新旧文本间匹配共享字母。
- **长段落、正文或表单标签**：使用 `TextBlock`。在密集文本上使用逐字物理动效会分散注意力并造成阅读干扰。

## 用法

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:WaveText Text="Motion that answers every gesture"
                  Level="H1" />
</UserControl>
```

`WaveText` 派生自 Avalonia 的 `Control`，在单个控件内直接绘制。文本按 Unicode 字素簇切分（组合变音符、emoji 与中日韩字符均保持完整），预先塑形为缓存的 `TextLayout`，并在 Core 的 `LiveLoop` 上以零逐帧堆分配驱动。英文按整词换行，`\n` 强制换行，`ClipToBounds` 默认为 `False`，确保跃起或散开的字母不会在顶部被裁切。

### 结构

1. **文本**（`Text`）：展示的标题或短段落。单词在可用宽度内整词换行，中日韩标点会紧随相邻字符避免行首行尾孤立。
2. **级别**（`Level`）：`H1`、`H2`（默认）、`H3` 或 `Paragraph`。标题使用展示字体、中等字重与紧凑行高（`1.1`）；`Paragraph` 使用正文字体、常规字重与 `1.4` 行高。
3. **物理风格**（`Variant`）：`Wave`（默认）、`Bounce` 或 `Scatter`，决定每个字母的位移、倾斜与挤压拉伸方式。
4. **色彩抬升**（`WaveForeground`）：字母跃升至最高点时在 OKLab 中过渡的目标画刷（默认为主题 `Accent`），落地时平滑回到 `Foreground`。
5. **命中区域**：覆盖整块边界的透明填充，保证指针经过笔画间隙时不会丢失悬停追踪。

### 风格变体

使用 `Variant` 选择物理风格：

- `Wave`（默认）：平滑行进的纵向弹簧波（高度由以 em 为单位的 `Amplitude` 决定），伴随顺着行进方向的轻微倾斜。
- `Bounce`：受重力驱动的跳跃，空中轻微拉伸，落回基线时带有阻尼挤压回弹。
- `Scatter`：确定的向上散射与旋转，随后每个字母沿弹簧归位对齐。

<Demo name="Variants" />

### 振幅、错落与时机

`Amplitude` 控制以 `FontSize` 比例表示的峰值抬升高度（默认 `0.4` em）。`Stagger` 设置波浪传递时相邻字母的间隔（默认 `32 ms`），`Delay` 设置进入视口后开始首次扫过的等待时间。

```xml
<arc:WaveText Text="Release notes for spring"
              Level="H2"
              Variant="Bounce"
              Amplitude="0.45"
              Stagger="0:0:0.028" />
```

建议将 `Amplitude` 保持在 `0.25` 至 `0.6` em 之间，确保字母跃起时依然清晰可读，并在父容器上方留出足够间距，避免高挑字形撞到上方控件。

### 触发方式与色彩抬升

`Trigger` 决定由什么启动波浪：

- `Both`（默认）：至少 60% 区域进入视口时从第 0 个字母扫过一次，并在指针悬停或触摸拖动时泛起涟漪。
- `Hover`：仅在指针悬停或触摸拖动时触发涟漪。
- `InView`：仅在进入视口时扫过一次，之后忽略指针。
- `Manual`：仅在代码中调用 `Play()` 或 `Play(int from)` 时运行。

指针首次移入文本时，波浪从悬停字母向整行扩散；随后在字母间滑动时，仅推送一道跟随指针或手指的局部短波（`reach: 2`），不会因停留而把字母越推越高。将 `WaveForeground` 设为 `{x:Null}` 或与 `Foreground` 相同的画刷，即可在整个波浪过程中保持单一文字颜色。

```xml
<arc:WaveText Text="Hover to send a ripple"
              Level="H2"
              Trigger="Hover"
              WaveForeground="{arc:ArcDesignTokenResource Foreground}" />
```

### 代码播放

调用 `Play()` 从首字母发起行进波，或调用 `Play(int from)` 从任意零基字母索引向两侧扩散。只要仍有字母在运动或等待已排程的脉冲，`IsPlaying` 即为 `true`。

```csharp
headline.Play();
headline.Play(from: 6);
```

切换 `Variant` 会将进行中的动效重置回静止状态；若想立刻预览新风格，在切换后调用 `Play()` 即可。

## API 参考

<!-- api: WaveText -->

## 无障碍

- 控件公开 `AutomationControlType.Text`，并将完整的纯文本一次性写入 `AutomationProperties.Name`（换行符折叠为空格），屏幕阅读器会朗读完整句子，而不会逐字母拆读。
- 标题级别会设置 `AutomationProperties.HeadingLevel`（`H1` 为 1，`H2` 为 2，`H3` 为 3）；`Paragraph` 不设置标题级别。
- `WaveText` 不可获得焦点，也没有键盘交互，不会在页面中增加多余的 Tab 停靠点。
- 跃起时的着色仅作装饰，静止时的对比度始终由 `Foreground` 与背景决定。

## 动效

- 指针进入文本时从悬停字母触发整行波浪；在字母间移动或触摸拖动时产生贴身跟随的局部短波。
- 所有字母在同一个零分配的 `LiveLoop` 上积分计算，一旦全部静止即自动停止循环。
- `Wave` 采用纵向与旋转阻尼弹簧；`Bounce` 结合重力、基线反弹与挤压弹簧；`Scatter` 施加确定性的逐字散射冲量并经柔和弹簧回位。
- `Reduced` 与 `Off` 动效级别均会关闭全部波浪物理、悬停涟漪、视口扫过与 `Play()` 播放，始终以静止文本呈现。

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 进入视口（60% 可见） | 延迟 `Delay` 后从首字母扫过（`InView` 或 `Both` 时） | 保持静止文本 | 保持静止文本 |
| 指针移入文本 | 从悬停字母向整行扩散（`Hover` 或 `Both` 时） | 保持静止文本 | 保持静止文本 |
| 指针滑动或触摸拖动 | 局部短波跟随当前字母 | 保持静止文本 | 保持静止文本 |
| `Play()` / `Play(from)` | 从指定字母向两侧扩散波浪 | 无操作 | 无操作 |
| `Variant` 变化 | 重置字母回到静止状态 | 保持静止文本 | 保持静止文本 |

## 响应式

- `WaveText` 在可用宽度内按整词换行，并保留显式的 `\n` 换行符。将 `MaxWidthInChars` 设为大于 `0` 可按 `"0"` 字形宽度限制行长（默认 `0` 表示不限宽）。
- 中日韩文本可在字符间换行，同时保持开闭标点附着在正确的相邻字符上。
- 在触摸屏上，按住并沿标题滑动会让手指下方的字母泛起波浪；抬手后清除当前字母，下一次轻触会重新触发整行波浪。
- 建议在标题上方保留约 `Amplitude × FontSize` 的垂直留白，确保跃起的字母在卡片或滚动容器中不被遮挡。

## 相关组件

- `TextReveal`：页面顶部的平静一次性逐词入场标题。
- `InViewTitle`：随滚动进入视口呈现的分节标题。
- `TextMorph`：在两种状态间逐字母过渡的短标签。
- `TextShimmer`：指示任务持续进行的状态行。

| 组件 | 适用场景 |
|---|---|
| `TextReveal` | 标题在加载时升起一次后保持静止 |
| `InViewTitle` | 分节标题随滚动进入视口时呈现 |
| `TextMorph` | 简短状态标签在原地切换文案 |
| `TextShimmer` | 状态行在后台任务运行期间柔和循环 |
