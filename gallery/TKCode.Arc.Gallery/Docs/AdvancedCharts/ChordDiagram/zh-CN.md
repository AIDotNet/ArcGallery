---
title: 弦图
summary: 围绕圆环以双向弦带展示各分组之间的流量，支持交互隔离、环内平滑跟随提示框，以及跨数据集的弹簧变形。
source-hash: d82a5b3d625f
---

<Demo name="Preview" />

## 何时使用

`ChordDiagram` 用来描绘同一封闭集合内各分组之间的双向流动关系。每个分组占据一段与总流出量成比例的外环圆弧，每对相连分组之间共享一条弯曲弦带，弦带两端的宽度分别代表各自方向的流量。所有分组排在同一圆环上，不对称关系与双向循环一目了然。

- **跨团队交接或升级流转**：追踪产品、设计、研发与支持团队在不同季度的工作交接，通过弹簧变形看清从改版期到发布期的重心迁移。
- **区域贸易、迁移或资金流向**：4 至 12 个地区或币种之间的双边往来，双向流量同等重要。
- **服务间调用流量**：微服务之间的 RPC 请求或事件量，快速识别紧耦合路径与主要调用方。
- **方案或产品切换**：同一统计周期内客户在不同套餐或产品线之间的流动。

## 何时不用

- **沿有序阶段单向推进的流程**，例如获客 → 引导 → 转化：使用 `SankeyFlow`。
- **层层嵌套的整体与部分**：使用 `Sunburst` 或 `Treemap`。
- **超过约 12 至 15 个分组**：细碎圆弧与交错弦带会降低可读性。请先将小分组归并至“其他”，或用 `DataGrid` 展示矩阵。
- **需要精确对比单个数值大小**：弧长不如柱高容易精确判断，请使用 `BarChart`。
- **跨大量连续时间点的趋势变化**：使用 `LineChart` 或 `Streamgraph`。弦图一次展示一个截面（或在少量离散时期之间平滑变形）。

## 用法

`ChordDiagram` 位于 `TKCode.Arc.AdvancedCharts` 包中。在应用启动时通过 `UseArcAdvancedCharts()` 启用（或按需调用 `UseArcAdvancedCharts(charts => charts.UseChordDiagram())`）：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcAdvancedCharts());
```

提供环上的 `Groups`、可选的 `Categories`，以及方阵 `Matrix`，其中 `Matrix[i][j]` 表示从 `Groups[i]` 流向 `Groups[j]` 的数值。对角线自环（`i == j`）以及非正或非有限数值会被忽略。

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:ChordDiagram Label="Product team handoffs"
                      Matrix="{Binding Flows}">
        <arc:ChordDiagram.Categories>
            <arc:ChordCategory Id="product" Label="Product" />
            <arc:ChordCategory Id="engineering" Label="Engineering" />
        </arc:ChordDiagram.Categories>
        <arc:ChordDiagram.Groups>
            <arc:ChordGroup Id="design" Label="Design" Category="product" />
            <arc:ChordGroup Id="frontend" Label="Frontend" Category="engineering" />
            <arc:ChordGroup Id="backend" Label="Backend" Category="engineering" />
        </arc:ChordDiagram.Groups>
    </arc:ChordDiagram>
</UserControl>
```

```csharp
chart.ValueFormatter = v => $"{v:N0} handoffs";
chart.Matrix =
[
    [0, 58, 10],
    [34, 0, 38],
    [6, 44, 0]
];
```

`ChordDiagram` 派生自 Avalonia 的 `Control`，使用缓存的 `StreamGeometry` 直接绘制圆弧、弦带、切向标签与提示框。替换 `Matrix`、`Groups` 或 `Categories`，或修改可观察集合时，图表都会重新布局并让相同 id 平滑变形。

### 结构

1. **外环分组弧**：圆环外周的圆角弧段，每段弧度与该分组占全部流出量的比例一致。
2. **双向弦带**：每对活跃无序分组 `(A, B)` 共享一条二次贝塞尔弦带，与外环内缘留出清晰间隙，并在两端按逆循环顺序排布，避免共享同一分组的弦带交叉。弦带取主导发送方的颜色。
3. **切向弧标签**：当弧段足够宽敞、能舒适容纳文字（`sweepAngle >= 0.12` 弧度且弧长充足）时绘于外环外侧；较窄的弧仍可在图例与提示框中读取。
4. **环内滑行提示框**：在圆环内部沿敏捷弹簧平滑跟随，悬停分组时显示流出、流入与总占比，悬停弦带时同时展示双向数值及合并总量。
5. **交互图例**（`IsLegendVisible`）：列出每个分组的流出总量（配置 `Categories` 时顶部附带最多四种分类色条），支持悬停预览隔离与点击锁定。

### 分类与配色

设置 `Categories`（或 `ChordGroup.Category`）后，前四个分类依次映射至 `Series1..4` 色相，并在分组列表上方显示紧凑分类条；超出四个的分类回退为柔和中性色。未配置分类时，各分组按顺序循环使用 `Series1..4`（超过四个后略微柔和化）。

### 隔离与受控选择

悬停在外环圆弧、弦带或图例行上时，无关弦带临时淡退（`7%` 不透明度），让相关连接立刻凸显。点击或轻触圆弧或图例行可将隔离锁定写入双向属性 `ActiveGroupId`，再次点击即解除。点击弦带会在主导发送方、对方分组与全部展示之间循环切换；点击圆环内部空白区域也会清除隔离。

```xml
<arc:ChordDiagram Label="Product team handoffs"
                  Groups="{Binding Teams}"
                  Matrix="{Binding Flows}"
                  ActiveGroupId="{Binding SelectedTeamId, Mode=TwoWay}"
                  RingSize="340" />
```

```csharp
chart.ActiveGroupChanged += (_, e) =>
{
    status.Text = e.Group is { } team ? $"Isolated {team.Label} from {e.ChangeSource}" : "All teams";
};
```

### 跨时期变形与空状态

请为每个 `ChordGroup` 在不同时期保持稳定的 `Id`。更换 `Matrix` 时，所有圆弧与双向弦带（按与顺序无关的规范分组 id 对匹配）会在同一根弹簧上平滑变形到新角度，快速切换时还会自然延续当前速度。新增分组或弦带从零宽展开，移除项平滑收缩消失。当矩阵全为零或 `Groups` 为空时，图表绘制空环并居中显示 `EmptyLabel`，同时隐藏图例。

## API 参考

<!-- api: ChordDiagram -->

<!-- api: ChordGroup -->

<!-- api: ChordCategory -->

## 无障碍

- 圆环是一个由 `Label` 命名的可聚焦区域，启用 `AutomationLiveSetting.Polite`，礼貌播报当前悬停、聚焦或隔离分组的流出、流入与占比，或当前弦带的双向数值。
- `Summary` 提供包含分组数、弦带数、总量与各分组进出总计的纯文本摘要；无障碍帮助文本还附带制表符分隔的完整流量矩阵，方便屏幕阅读器逐格查阅。
- 每条图例行均为可聚焦按钮，以分组名称和格式化后的流出总量命名。
- 隔离同时结合透明度淡退、焦点弧环与提示框读数，绝不只依赖颜色传递信息。流量全为零时，圆环自动跳过 Tab 顺序。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` | 聚焦圆环（高亮已锁定或首个活跃分组），随后依次经过各图例行 |
| `Left` / `Right` | 沿圆环切换到上一个或下一个分组，并隔离其弦带 |
| `Home` / `End` | 跳到第一个或最后一个分组 |
| `Down` / `Up` | 按总流量从大到小遍历当前聚焦分组所连的弦带 |
| `Enter` / `Space` | 锁定或解除当前分组（或图例行）的隔离（`ActiveGroupId`） |
| `Escape` | 从弦带退回到所属分组，再按一次清除隔离 |

## 动效

- 首次进入视口（可见 25%）时，外环圆弧顺时针展开（`0.65 s` 弹簧），`140 ms` 后弦带倾泻显现（`0.75 s` 弹簧）。
- 修改 `Matrix` 或 `Groups` 时，所有圆弧与弦带在共享弹簧上同步变形（`0.68 s`，柔和的 `0.06` 回弹），中途打断仍保留速度连续过渡。
- 悬停、聚焦或锁定隔离时，无关弦带经快速缓动淡出，环内提示框沿 `ArcMotionPresets.Snappy` 平滑跟随。
- 在 `Reduced` 或 `Off` 动效级别下，首次显现、数据切换、淡退与提示框定位均立即落位，不播放展开或变形动画。

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 首次显示 | 外环先展开，`140 ms` 后弦带倾泻进入 | 立即绘制 | 立即绘制 |
| 数据 / 时期切换 | 圆弧与弦带在共享弹簧上变形 | 立即绘制 | 立即绘制 |
| 隔离分组或弦带 | 无关弦带快速淡退，提示框平滑跟随 | 立即完成 | 立即完成 |

## 响应式

- `ChordDiagram` 依据自身宽度而非窗口宽度调整布局。当宽度足以容纳 `min(RingSize, 240)` 加图例间距与 `LegendMinWidth`（`200 px`）时，图例以单列可滚动形式位于右侧；否则移至圆环下方（`>= 260 px` 时两列，更窄时单列）。
- 圆环可随窄容器平滑缩小（最小至 `140 px`），并自动隐藏放不下的外侧切向标签，保留在图例与提示框中查看。
- 提示框自动约束在圆环内部（极小尺寸下约束在控件边界内）。在触摸屏上，轻触圆弧、弦带或图例行即可直接锁定或切换隔离，无需悬停。

## 相关组件

- `SankeyFlow`：从源头经多个有序阶段流向结果的单向流向图。
- `Sunburst`：用同心圆环呈现的层级占比结构。
- `RadarChart`：在多个共享数值维度上对比少量分组。
- `DataGrid`：以可排序表格精确查阅完整流量矩阵。

| 组件 | 适用场景 |
|---|---|
| `SankeyFlow` | 数量沿明确阶段向前流转，而非同级分组间的双向交互 |
| `Sunburst` | 数据属于父子层级关系，而非对等节点间的两两往来 |
| `BarChart` | 精确比较各分组总量比两两关系更重要 |
| `DataGrid` | 需要逐格查阅大型多对多矩阵的每个精确数值 |
