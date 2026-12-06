---
title: 透镜范围滑块
summary: 精密刻度尺上的双滑块范围输入：滑块下方如程序坞般放大，带有磁性预设吸附点，两个浮动数值气泡靠近时自动融合成一枚胶囊。
source-hash: 38be832266ee
---

<Demo name="Preview" />

## 何时使用

`LensRange` 用于在带有参考地标的连续刻度上选择下限与上限。移动滑块时，附近的刻度像程序坞透镜一样向上隆起并向两侧分开，命名预设点会对滑块产生柔和的磁性吸附，两个浮动数值气泡沿弹簧尾随滑块——当上下限靠近时，它们平滑融合成一枚单独的范围胶囊。

- **薪资或薪酬区间筛选**：用预设点标出“入门”“中位数”“前四分之一”，让招聘人员一键吸附到基准线，或在基准之间微调。
- **预算、贷款或价格档位**：带有明确参考节点的数值刻度，同时需要在滑块上方始终清晰显示精确端点。
- **温度、频率或容差带**：上下限可能靠得很近的窄区间，普通双滑块标签容易重叠，而气泡融合能自然化解冲突。
- **发布或容量阈值**：在同一条校准刻度上设定预警线与临界线，通过着色清晰区分范围内外的刻度。

## 何时不用

- **背后有真实数据分布的范围筛选**：使用 `RangeHistogramSlider`，让使用者先看到数据集中在哪里。
- **叠在实时时间序列上的可平移窗口**：使用 `WindowRange`。
- **只需要单个数值**：使用 `Slider`、`RulerSlider` 或 `ElasticSlider`。
- **必须由键盘键入的精确数字**：使用 `NumberField`。
- **工具栏中垂直高度紧凑、放不下浮动气泡的筛选器**：使用开启 `IsRange="True"` 的 `Slider`。

## 用法

设置 `Minimum`、`Maximum`、`Step`，并双向绑定 `RangeStart` 与 `RangeEnd`。提供 `ValueFormatter` 以格式化浮动气泡与屏幕阅读器播报内容，并通过 `Presets` 配置磁性参考停靠点。

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:LensRange Label="Annual salary"
                   Minimum="30000"
                   Maximum="180000"
                   Step="2500"
                   RangeStart="{Binding MinSalary}"
                   RangeEnd="{Binding MaxSalary}" />
</UserControl>
```

```csharp
salary.ValueFormatter = v => string.Create(CultureInfo.InvariantCulture, $"€{v / 1000.0:0.#}k");
salary.Presets =
[
    new LensRangePreset(45_000, "Entry"),
    new LensRangePreset(85_000, "Median"),
    new LensRangePreset(135_000, "Top quarter")
];
```

`LensRange` 是一个 `TemplatedControl`，其交互表面（`PART_Surface`）使用缓存的画刷查找表与 `TextLayout` 直接绘制放大刻度尺、预设停靠点与浮动气泡，拖动过程中不产生逐帧堆分配。若初始化期间未显式设置 `RangeStart` 与 `RangeEnd`，控件默认落在刻度中间一半（`25%` 至 `75%`）。将 `Label` 设为 `null` 或空字符串会激活 `:headerless` 伪类并折叠标题行。

### 结构

1. **标题**（`Label`）：刻度上方的可见名称，同时作为无障碍分组名称，并用于生成两个滑块的默认名称。
2. **浮动数值气泡**：带倾斜指向尾尖的高对比度胶囊，沿弹簧尾随各自滑块，并使用等宽数字（`tnum`）防止数值变化时横向抖动。
3. **放大透镜刻度尺**：均匀排布的次刻度与主刻度（每 5 格及两端为主刻度）。所选范围内的刻度使用 `AccentBrush`（或主题的 `ControlOn` 令牌）；靠近滑块的刻度在高斯鱼眼透镜下向上隆起并向两侧分开。
4. **胶囊滑块**：两个可聚焦的竖向胶囊，悬停、获得焦点或拖动时会顺滑增高。
5. **磁性预设点与标签**（`Presets`）：刻度基线下方的参考圆点与可聚焦、可点击的标签行，激活后会将最近的滑块直接移动到对应值。

### 磁性预设与滑块间距

每个 `LensRangePreset` 会在基线下方绘制一个停靠圆点，并在下方行生成可点击按钮（仅显示位于 `[Minimum, Maximum]` 内的预设，按 `Value` 升序排列）。拖动进入 `MagnetRadius` 像素（默认 `16 px`）内时，滑块会以非线性挣脱阻力停留在预设点，并精确取该预设的 `Value`——即便该值落在两个 `Step` 之间。将 `MagnetRadius` 设为 `0` 可关闭磁性吸附，同时保留停靠圆点与可点击的预设标签。

使用 `MinStepsBetweenThumbs` 以 `Step` 步数限制两枚滑块的最小间隔（默认 `0`，允许接触或重合）。当两枚滑块叠在同一数值时，首次水平拖动方向决定移动哪一枚滑块。

```xml
<arc:LensRange Label="Salary band"
               Minimum="30000"
               Maximum="180000"
               Step="2500"
               MagnetRadius="0"
               MinStepsBetweenThumbs="2" />
```

### 尾随与融合气泡

每枚滑块上方都有一枚沿阻尼弹簧尾随的浮动气泡，其底部尖角会顺着移动倾斜指向滑块。当两枚气泡的间距小于 `8 px` 时，中间桥接并平滑融合成一枚格式为 `"{start} – {end}"` 的范围胶囊，同时激活 `:fused` 伪类；拉开超过 `12 px` 时再干净地拆分为两枚气泡，迟滞阈值避免在临界点闪烁。

<Demo name="FusedBubbles" />

### 代码更新与提交事件

调用 `SetRange(start, end)` 可在单次 `ValueChanged` 事件中原子更新上下限，自动排序、夹紧并遵守 `MinStepsBetweenThumbs`。拖动期间用 `ValueChanged` 更新实时读数，在松手、按键调整或激活预设后用 `ValueCommitted` 发起数据查询。

```csharp
salary.SetRange(55_000, 115_000);
salary.ValueCommitted += (_, e) => LoadRoles(e.RangeStart, e.RangeEnd);
```

## API 参考

<!-- api: LensRange -->

<!-- api: LensRangePreset -->

## 无障碍

- `LensRange` 公开为 `AutomationControlType.Group`，由 `Label` 命名。
- 两枚滑块均为真实可聚焦的滑杆自动化节点（`AutomationControlType.Slider`，实现 `IRangeValueProvider`），默认命名为 `"{Label}, minimum"` 与 `"{Label}, maximum"`，可通过 `MinThumbLabel` 与 `MaxThumbLabel` 覆盖。每枚滑块报告受另一枚滑块与 `MinStepsBetweenThumbs` 约束的动态 `[Minimum, Maximum]`，并通过 `ValueFormatter` 更新朗读的 `ItemStatus`。
- 刻度下方的每个命名预设均为可聚焦按钮（`AutomationControlType.Button`，实现 `IInvokeProvider`），命名为 `"{Preset.Label}, {FormattedValue}"`。
- 键盘导航（`:focus-visible`）及方向键操作后显示焦点环。禁用控件时整体不透明度降至 `0.5`，并将滑块与预设按钮移出 Tab 顺序。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` | 依次经过下限滑块、上限滑块及各预设按钮 |
| `Right` / `Up` | 将当前聚焦滑块提高一个 `Step` |
| `Left` / `Down` | 将当前聚焦滑块降低一个 `Step` |
| `Shift` + 方向键、`PageUp` / `PageDown` | 按 `LargeStep` 移动聚焦滑块（默认约为总跨度的十分之一） |
| `Home` / `End` | 将聚焦滑块移到当前可到达的最小值或最大值 |
| `Enter` / `Space`（在预设按钮上） | 将最近的滑块直接移动到该预设值 |
| 在边界处按方向键 | 数值不变，滑块朝按键方向弹性轻撞后回弹 |

## 动效

- 单一 240 Hz `LiveLoop` 以零逐帧分配解析步进全部耦合弹簧：滑块滑行、透镜放大强度、气泡尾随位置、胶囊宽度动画、气泡融合进度及预设发光/脉冲。
- 静止时滑块周围保持克制的透镜隆起（`0.28`），悬停或键盘聚焦时升至 `0.68`，拖动时达到 `1.0`。刻度尺两端始终固定，内部刻度在透镜下向两侧舒展。
- 吸附或点击预设时，圆点与标签弹出脉冲（`360 ms`），按住期间点亮柔和的强调色光晕。
- 在 `Reduced` 或 `Off` 动效级别下，所有弹簧立即落位：滑块、气泡、刻度高度与融合状态直接跳至目标，无尾随、挣脱弯曲、撞边回弹或预设脉冲。

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 拖动滑块 | 1:1 跟随，伴随磁性弯折、透镜隆起与气泡尾随 | 直接跟随，无隆起、弯折或尾随 | 直接跟随，无隆起、弯折或尾随 |
| 点击刻度 / 预设 / 按键 | 滑块与气泡沿弹簧滑行，预设脉冲反馈 | 立即跳至目标 | 立即跳至目标 |
| 滑块间距小于 `8 px` | 两枚胶囊桥接并交叉淡入为一枚融合胶囊 | 立即切换为融合胶囊 | 立即切换为融合胶囊 |
| 在边界按方向键 | 滑块朝极限方向轻撞并弹回 | 无撞击动效 | 无撞击动效 |

## 响应式

- `LensRange` 填满父级提供的宽度，并自动按宽度计算刻度数量（约每 `7 px` 一根刻度，最少 15 根），从窄屏手机列到宽卡片都能保持均衡密度。
- 预设圆点始终停留在精确的数值位置上，下方的预设按钮行采用两遍防重叠布局，窄宽下相邻标签也不会相互遮挡。
- 浮动气泡始终夹紧在控件边界内，避免端点数值溢出裁切；每枚滑块提供触摸友好的 `44 px` 水平命中区（`±22 px`）与 `44 px` 高的刻度交互带，不依赖悬停。

## 相关组件

- `RangeHistogramSlider`：叠在实时数据直方图上的双滑块范围选择。
- `WindowRange`：在时间序列面积图上平移与缩放连续窗口。
- `RulerSlider`：沿校准刻度尺精细调节单个数值。
- `Slider`：不带浮动气泡与预设点的轻量单值或范围滑块。

| 组件 | 适用场景 |
|---|---|
| `RangeHistogramSlider` | 筛选带分布形状的数据集，需要背后展示直方图 |
| `WindowRange` | 在时间序列面积图上平移或缩放连续时段 |
| `RulerSlider` | 单个数值需要精细的刻度尺手感调节 |
| `Slider` | 空间紧凑，需要轻量的单值或双值滑块 |
| `NumberField` | 需要直接键入精确的数值边界 |
