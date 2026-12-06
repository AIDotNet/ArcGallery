---
title: 蜂群图
summary: 将每条个体记录作为无重叠圆点绘制在数值横轴上，支持切换指标与分组时的弹簧流动过渡、水平刷选区间以及图例分类筛选。
source-hash: f056fa698e93
---

<Demo name="Preview" />

## 何时使用

`Beeswarm` 用来展示数据分布的真实形态，而不会把个体记录隐藏在直方图柱体或箱线汇总背后。每条记录都准确落在横轴对应数值上，并围绕所在行的中轴线对称紧密排布、互不重叠。异常值、聚集区与多峰空隙一目了然，同时每个圆点都可直接悬停、点击或框选。

- **客户或账户组合分析**：按月经常性收入（对数刻度）、活跃席位或健康度绘制 30 至 400 个账户，随时切换观察指标，让每个圆点沿弹簧流向新的坐标。
- **跨群体对比延迟、耗时或评分分布**：通过 `GroupBy` 将蜂群拆分为多个水平行（如地区、套餐或环境），在共享横轴上直观比较各组的中位数与离散程度。
- **交互式群体刷选**：在绘图区水平拖动刷选一段数值范围，立即检视落在该区间内的具体条目。
- **薪酬、定价或基准评审**：在一条垂直中位数或目标参考线旁展示每个岗位或方案的真实位置。

## 何时不用

- **数千条极高密度记录**：当圆点缩至 `MinDotRadius` 且各行仍然拥挤时，单点检视会失去意义；请使用 `RangeHistogramSlider`、`BarChart` 或先做聚合。
- **连续时间上的趋势变化**：使用 `LineChart` 或 `Streamgraph`。
- **两个连续数值变量的相关性**：蜂群图的纵坐标仅用于防重叠排布，并不代表第二个维度。
- **整体与部分占比**：使用 `DonutChart`、`Sunburst` 或 `Treemap`。
- **需要精确查阅并排序多列属性**：将 `Beeswarm` 与 `DataGrid` 搭配使用，或在以精确表格阅读为主时直接使用 `DataGrid`。

## 用法

`Beeswarm` 位于 `TKCode.Arc.AdvancedCharts` 包中。在应用启动时通过 `UseArcAdvancedCharts()` 启用（或按需调用 `UseArcAdvancedCharts(charts => charts.UseBeeswarm())`）：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcAdvancedCharts());
```

对于单一指标，可以直接内联声明 `Categories` 与 `Items`（使用 `BeeswarmItem.Value`），也可以从视图模型绑定列表：

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:Beeswarm Label="Response time by endpoint"
                  Unit=" ms"
                  PlotHeight="240">
        <arc:Beeswarm.Categories>
            <arc:BeeswarmCategory Key="api" Label="API" />
            <arc:BeeswarmCategory Key="edge" Label="Edge" />
        </arc:Beeswarm.Categories>
        <arc:Beeswarm.Items>
            <arc:BeeswarmItem Id="r1" Label="GET /users" Category="api" Value="42" />
            <arc:BeeswarmItem Id="r2" Label="POST /orders" Category="api" Value="118" />
            <arc:BeeswarmItem Id="r3" Label="GET /health" Category="edge" Value="14" />
        </arc:Beeswarm.Items>
    </arc:Beeswarm>
</UserControl>
```

`Beeswarm` 派生自 Avalonia 的 `Control`，按行计算确定且无碰撞的排布；当某一行较为密集时，圆点半径会自动从 `DotRadius`（`5 px`）向 `MinDotRadius`（`1.4 px`）缩放，避免越出行带边界。可选的 `BeeswarmItem.Size` 可以用面积编码额外数值，同时依然保证零重叠。

### 结构

1. **实时摘要行**（`IsSummaryVisible`）：静止时显示可见条目数与中位数；激活刷选时展示选中数量、区间、占比以及可点击的 `Clear` 胶囊。可通过 `Summarize` 自定义文案。
2. **紧密排布的圆点行**：每个可见条目位于精确横坐标并围绕行中轴线对称排布，颜色按分类声明顺序取 `Series1..4`（除非设置了 `BeeswarmCategory.Color`）。
3. **参考线**（`ShowReferenceLine`）：贯穿各行的虚线纵线，默认标出当前可见条目的中位数，也可通过 `ReferenceValue` 与 `ReferenceLabel` 指定固定基准。
4. **范围刷选遮罩**：在绘图区水平拖动形成的着色选区，左右两侧带有可调节手柄。
5. **横轴与刻度**：支持线性（`BeeswarmScale.Linear`）与以 10 为底的对数刻度（`BeeswarmScale.Log`），依次使用当前指标的 `TickFormatter` 或图表的 `TickFormatter` / `ValueFormatter` 格式化。
6. **交互分类图例**（`IsLegendVisible`）：位于横轴下方的切换筹码，悬停时隔离该分类，点击时隐藏或恢复该分类。

### 多指标视角与按属性分组

为每个 `BeeswarmItem` 提供稳定的 `Id`、按指标键索引的 `Values` 字典，以及按分组属性索引的 `Groups` 字典。切换 `Metric` 可让所有圆点流向新刻度（`Linear` 或 `Log`），设置 `GroupBy` 可将蜂群拆分为多个水平行（按 `GroupOrder` 排序，未列出的分组按出现顺序排在后面）。将 `GroupBy` 设回 `null` 即可重新汇合为单行。

```csharp
chart.Metrics =
[
    new BeeswarmMetric("mrr", "MRR", BeeswarmScale.Log, v => $"${v:N0}"),
    new BeeswarmMetric("seats", "Seats", BeeswarmScale.Linear, v => $"{v:N0} seats")
];
chart.Metric = "mrr";
chart.GroupBy = "region";
```

配置多个 `Metrics` 时，浮动提示框还会一并预览最多两个次要指标，让切换维度时的对应关系更直观。

### 范围刷选与分类筛选

在绘图区任意处水平拖动即可刷选一段数值范围。拖动左右边缘手柄调整宽度，拖动选区主体平移区间，双击或点击空白处清除刷选，也可以点击摘要行中的 `Clear` 胶囊。双向绑定 `Brush`（或 `BrushStart` 与 `BrushEnd`），并读取 `BrushedItems` 或监听 `BrushChanged` 实现联动筛选。切换 `Metric` 或 `Scale` 时，由于横轴单位发生变化，当前刷选会自动清除。

点击图例筹码或调用 `ToggleCategory(key)` 会更新双向属性 `HiddenCategories` 并触发 `HiddenCategoriesChanged`。被隐藏的圆点在原地收缩消失，其余圆点平滑重新排布。

```xml
<arc:Beeswarm Label="Customer accounts"
              Items="{Binding Accounts}"
              Metrics="{Binding Metrics}"
              Metric="{Binding ActiveMetric}"
              GroupBy="{Binding ActiveGrouping}"
              Brush="{Binding SelectedRange, Mode=TwoWay}"
              HiddenCategories="{Binding HiddenPlans, Mode=TwoWay}"
              ReferenceValue="5000"
              ReferenceLabel="Target MRR" />
```

```csharp
chart.BrushChanged += (_, e) =>
{
    var count = e.SelectedItems.Count;
    status.Text = e.Range is { } r ? $"{count} accounts between {r.Start:N0} and {r.End:N0}" : "All accounts";
};
```

## API 参考

<!-- api: Beeswarm -->

<!-- api: BeeswarmItem -->

<!-- api: BeeswarmMetric -->

<!-- api: BeeswarmCategory -->

## 无障碍

- 绘图区是一个由 `Label` 命名的可聚焦分组，启用 `AutomationLiveSetting.Polite`，朗读当前悬停或键盘聚焦圆点的名称、格式化数值、分类、所在行（分组时）以及是否位于刷选区间内。
- `Summary` 公开实时条目数与中位数（或刷选摘要），自动化帮助文本会将当前读数与完整键盘操作说明结合播报。
- 每个分类图例项都是 Tab 顺序中的可聚焦切换按钮。悬停或聚焦图例按钮会临时隔离该分类而不改变隐藏状态，激活按钮则隐藏或恢复该分类。
- 刷选会将未选中圆点淡退（`22%` 不透明度）并绘制清晰的选区边界与调节手柄，不单纯依赖颜色表达选中状态。没有可见条目时显示 `EmptyLabel` 并跳过 Tab 顺序。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` | 聚焦绘图区并选中最小值圆点，随后依次经过各分类图例开关 |
| `Left` / `Right` | 按横轴数值升序移至上一个或下一个圆点 |
| `Up` / `Down` | 移至相邻行中横坐标最接近的圆点（未分组时上下寻找临近圆点） |
| `Shift` + `Left` / `Right` / `Home` / `End` | 从锚点圆点创建或扩展水平范围刷选 |
| `Home` / `End` | 跳到最小值或最大值可见圆点 |
| `Enter` / `Space` | 激活当前圆点（触发 `ItemInvoked`），或切换当前聚焦的图例分类 |
| `Escape` | 清除当前圆点高亮以及任何激活的范围刷选 |

## 动效

- 首次进入视口（可见 25%）时，圆点从各行中轴线按自左向右的波次展开（`0.28 s` 波次，可打断的 `0.38 s` 弹簧）。
- 切换 `Metric`、更改 `GroupBy` 或切换分类可见性时，拥有相同 `Id` 的圆点会在 `0.16 s` 自左向右波次中沿可打断弹簧（`0.44 s`，`0.08` 回弹）流向新坐标；隐藏或移除的圆点原地缩小消失，其余圆点平滑重新收拢。
- 提示框沿 `ArcMotionPresets.Snappy` 跟随当前圆点，即使圆点仍在飞行途中也能平滑追踪位置。
- 在 `Reduced` 动效下，圆点直接落位，摘要更新仅做短暂淡入过渡；在 `Off` 动效下，一切布局与读数变化均立即完成。

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 首次显示 | 圆点自左向右从行中轴线弹性展开 | 立即绘制 | 立即绘制 |
| 指标 / 分组 / 筛选变化 | 圆点沿可打断弹簧流动，移除点原地缩消 | 立即绘制；摘要短暂淡入 | 立即绘制 |
| 刷选或悬停圆点 | 选区实时更新，提示框以敏捷弹簧跟随 | 立即完成；摘要短暂淡入 | 立即完成 |

## 响应式

- 宽度大于等于 `420 px` 时，分组行标签位于每行左侧自动测宽的边栏（`68 px` 至 `128 px`）；低于 `420 px` 时，行标签自动移至各行上方的紧凑标题位，把全部宽度留给横轴。
- 容器尺寸变化时重新排布圆点且不重复播放自左向右的波次延迟；水平空间变窄导致拥挤时自动缩小圆点半径。
- 在触摸屏上，水平拖动触发范围刷选，纵向手势则自然让位给页面滚动；轻触圆点即可查看详情，再次轻触同一点或空白处关闭提示框，不依赖悬停。

## 相关组件

- `RangeHistogramSlider`：用聚合柱状直方图而非独立圆点筛选数值分布。
- `Ridgeline`：按分类堆叠平滑密度曲线以比较多个群体。
- `ChordDiagram`：展示封闭分组集合之间的双向流量。
- `DataGrid`：查看并排序每条记录的完整多列属性表。

| 组件 | 适用场景 |
|---|---|
| `RangeHistogramSlider` | 区间分箱计数比点击检视单条记录更重要 |
| `Ridgeline` | 多个群体的平滑密度曲线比离散圆点更易横向比较 |
| `BarChart` | 每个分类只需要比较单一汇总指标 |
| `DataGrid` | 需要排序、筛选并阅读每条数据的所有字段 |
