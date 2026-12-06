---
title: 全球办公室地图
summary: 按真实天文日光着色的点阵世界地图，带有营业中办公室脉冲信标、实时当地时间、城市连线弧线以及平滑滑行的详情卡片。
source-hash: aea65101400b
---

<Demo name="Preview" />

## 何时使用

`OfficesMap` 在一张世界地图上展示分布式团队的全球办公室或区域工作室。陆地点阵随实时太阳晨昏线明暗变化，每个地点展示当地时间与工作日营业状态，弯曲的弧线在城市之间传递动态，点选任意信标都会让详情卡片平滑滑行到对应城市旁，呈现地址、职责说明、团队规模与成员头像。

- **关于我们或招聘页面**：展示团队分布与当前正在办公的城市。
- **联系页面**：在访客联系之前呈现各地办公室的当地时间与工作时段。
- **跨时区支持说明**：直观展示“日不落”式的全球区域覆盖。

## 何时不用

- **街道级导航或缩放地图**：这是一个点阵编辑风格的世界地图，不是可缩放的瓦片地图。
- **只有单个办公地点并需要联系表单**：请使用 `ContactSection`。
- **同一座城市内密集分布的数十个门店**：信标间距面向区域和全球级办公室分布。

## 用法

`OfficesMap` 位于 `TKCode.Arc.Blocks.Marketing` 包中（通过 `UseArcBlocksMarketing()` 注册，也已包含在聚合包 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。不设置属性时会使用实时 UTC 时间展示六个虚构的全球办公室，并默认选中总部。

```xml
<arc:OfficesMap Heading="Six offices, one working day"
                Subtitle="Pick any city to see local hours, open status and team size." />
```

### 自定义办公室与固定时间

为 `Offices` 传入 `OfficeLocation` 列表（组件会自动按经度 `Longitude` 从西向东排序）。每一项支持 `Id`、`City`、`Country`、`Address`、`Latitude`、`Longitude`、`TimeZoneId`（可附带 `UtcOffset` 回退偏移）、`Headcount`、`Members`（`OfficeTeamMember`）、`Note`、`ActionLabel`、`IsHeadquarters`、`LabelSide`、`IsEnabled` 与 `IsVisible`。设置 `ReferenceTimeUtc` 可锁定某个 UTC 时刻而不跟踪实时时钟。

<Demo name="CustomOffices" />

```csharp
map.ReferenceTimeUtc = new DateTimeOffset(2026, 6, 17, 14, 30, 0, TimeSpan.Zero);
map.Offices =
[
    new OfficeLocation
    {
        Id = "montreal",
        City = "Montreal",
        Country = "Canada",
        Address = "400 Rue Saint-Paul Ouest",
        Latitude = 45.5017,
        Longitude = -73.5673,
        TimeZoneId = "America/Toronto",
        Headcount = 26,
        IsHeadquarters = true,
        ActionLabel = "View Montreal studio",
        Members = [new OfficeTeamMember("Camille Bouchard", "Principal Designer")]
    }
];
map.OfficeInvoked += (_, e) => OpenCareers(e.Office.Id);
```

### 控制显示与选中状态

- `ShowDaylight`、`ShowArcs` 与 `ShowLocalTime` 分别控制日光晨昏线着色、城市连接弧线以及当地时间显示。
- `OpenHourStart`（默认 `9`）与 `OpenHourEnd`（默认 `18`）定义各办公室当地时区的工作日营业时段。
- `SelectedOfficeId` 支持双向绑定；也可以通过 `SelectOffice(id)`、`NextOffice()`、`PreviousOffice()` 与 `ClearSelection()` 在代码中切换。`SelectionChanged` 报告选中变化；点击卡片操作链接、在信标上按 `Enter` / `Space` 或再次点击已选中的信标会触发 `OfficeInvoked`。
- 启用 `AutoCycle` 后，完整动效下空闲时每 5 秒自动轮换一个办公室，指针悬停或键盘聚焦在区块内时自动暂停。

## API 参考

<!-- api: OfficesMap -->

## 无障碍

- 区块以 `Heading` 命名（暴露为二级标题）。
- 点阵地图画布和日光图例标记为纯装饰（`AccessibilityView.Raw`）；每个可见办公室信标都是可聚焦按钮，其无障碍名称包含城市、国家、当地时间、营业/非营业状态与人数。
- 礼貌实时区域会播报新选中的城市，以及跨过营业时间边界时的在营办公室数量变化。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` / `Shift+Tab` | 通过漫游 Tab 焦点进入当前选中的信标，并移入详情卡片中的控件。 |
| `Left` / `Right` | 按从西向东的顺序选中并聚焦上一个或下一个可用办公室。 |
| `Home` / `End` | 跳到最西端或最东端的可用办公室。 |
| `Enter` / `Space` | 为当前聚焦的办公室触发 `OfficeInvoked`。 |
| `Escape` | 关闭详情卡片并将焦点返回到对应信标。 |

## 动效

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 营业中办公室信标与弧线 | 在 `LiveLoop` 上运行同心脉冲环与最多三条带抵达波纹的环境弧线（离开视口自动暂停） | 静止信标与静态弧线 | 静止信标与静态弧线 |
| 详情卡片切换 | 沿保留速度的 `Smooth` 弹簧滑行至新城市，内容快速模糊上升切换 | 直接就位，无滑行 | 立即 |
| `AutoCycle` | 空闲时每 5 秒轮换一次（悬停或聚焦时暂停） | 禁用 | 禁用 |

## 响应式

- 断点跟随区块自身宽度。宽度小于 620 px（`:compact`）时隐藏桌面端地图标签和浮动图例，点阵切换为紧凑密度，信标从 32 px 缩小至 28 px，实时营业统计胶囊换行到标题下方。
- 小于 620 px 时，浮动详情卡片切换为地图下方的可横向滚动城市标签栏（`GlidingPillBar`）加停靠卡片，确保窄屏上不会遮挡任何信标。

## 相关组件

- `ContactSection`：适合单个地址搭配联系表单或支持渠道。
- `TeamShowcase`：适合展示团队成员而非工作室地理分布。
- `StatsBand`：适合在地图旁呈现公司核心规模指标。
