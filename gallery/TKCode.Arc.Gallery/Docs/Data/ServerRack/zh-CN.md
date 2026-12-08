---
title: Server rack
summary: 以拉丝金属 1U 和 2U 服务器机架呈现的基础设施状态视图，活动指示灯随实时负载闪烁。点击或向下拖动任意设备，即可沿伸缩导轨滑出抽屉，在顶盖显示屏上查看实时 CPU、内存和网络迷你折线图。
source-hash: eb956ffe0e3d
---

<Demo name="Preview" />

## 何时使用

`ServerRack` 用物理机架形式展示服务器、交换机和存储柜，适合运维人员按槽位与 U 高度快速发现异常主机。每颗活动指示灯按实时负载闪烁，2U 服务器六边形网罩后的风扇随负载旋转，异常设备以琥珀色脉动提示。

- **基础设施监控面板**：数据中心、家庭实验室、边缘站点或本地机房等需要直观机架布局的场景。
- **故障排查视图**：像抽屉一样拉出主机查看实时 CPU、内存、网络趋势，并原地重启设备。
- **产品展示页**：监控、托管或裸金属产品页中需要真实硬件触感的交互演示。

## 何时不用

- **大规模主机集群**：几十上百台主机请使用数据表格；机架最适合展示 4 到 12 台设备。
- **单一指标**：不需要物理机架布局时，请使用 `MetricCard` 或 `Sparkline`。
- **无物理槽位的云实例**：使用带状态徽章的普通列表即可。

## 用法

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:ServerRack Title="Rack A2" Location="Amsterdam, hall 1">
        <arc:ServerRackUnit Id="edge-sw" Name="edge-sw" Role="Top of rack switch" Kind="Switch" Load="0.30" Network="22" />
        <arc:ServerRackUnit Id="app-1" Name="app-1" Role="Checkout API" Load="0.52" Memory="0.61" Network="1.8" UptimeDays="12" />
        <arc:ServerRackUnit Id="app-2" Name="app-2" Role="Checkout API" Load="0.49" Memory="0.58" Network="1.7" Status="Error" Issue="Health check failing, 5xx rate at 22%" />
        <arc:ServerRackUnit Id="pg-1" Name="pg-1" Role="Postgres primary" Size="2" Load="0.66" Memory="0.80" Network="3.2" />
        <arc:ServerRackUnit Id="backup" Name="backup" Role="Backup storage" Kind="Storage" Size="2" Load="0.12" />
    </arc:ServerRack>
</UserControl>
```

`ServerRack` 位于 Special 包中；请在 `UseArcControls()` 旁边通过 `UseArcSpecial()`（或 `UseArcSpecial(s => s.UseServerRack())`）注册。未提供设备列表时，默认显示包含 8 台设备的示例机架，其中 `api-03` 处于故障状态。

### 自定义机架布局

自由组合 1U 与 2U 设备（`Size`），将 `Kind` 设为 `Server`、`Switch` 或 `Storage`，并把 `PowerCycleRequested` 与 `UnitStatusChanged` 接入你的重启与告警接口。

<Demo name="CustomRack" />

### 最佳实践

**建议**

- 主机名尽量简短（约十个字符以内），把职责说明写在 `Role` 中。
- 把具体故障原因写在 `Issue` 中：`Status` 为 `Error` 时会显示在顶盖屏幕上。
- 将 `PowerCycleRequested` 接到真实重启 API，并在 `UnitStatusChanged` 报告 `Healthy` 时消除故障状态。

**避免**

- 在单个机架中放入几十台设备：保持在 4 到 12 台以保证面板细节清晰。
- 仅依赖颜色表达状态：请为 `Status="Error"` 配上明确的 `Issue` 文本。

## API 参考

<!-- api: ServerRack -->

<!-- api: ServerRackUnit -->

<!-- api: ServerRackUnitKind -->

<!-- api: ServerRackUnitStatus -->

## 无障碍

- 整个机架是一个带名称的分组（`Label`，默认取 `Title`）。每台设备、面板电源键以及展开后的顶盖重启按钮都参与 Tab 焦点顺序。
- 上/下方向键在设备间移动，Home/End 跳到顶部或底部设备，Enter/Space 拉出或收回设备、触发电源键，Escape 收回当前展开的抽屉并将焦点还给该设备。
- 键盘聚焦时显示 Arc 统一焦点环并将聚焦设备轻微抬出机架；鼠标点击不绘制焦点环。
- 故障触发、重启与恢复均通过礼貌实时区域播报，并附带最新健康设备统计。

## 动效

- 单一帧循环统一驱动全部弹簧、动态高光、指示灯闪烁、风扇旋转与滚动迷你图。
- 抽屉采用带硬止挡的弹簧：略微越过限位后以速度撞击止挡并回弹，导轨卡扣闪白光，整个机架随之产生轻微晃动与下沉缓冲。
- 拖动与指针 1:1 跟随，超出止挡后带橡皮筋阻尼，松手时按甩动速度决定展开或收回并无缝继承速度。
- 电源重启依次执行熄灯、风扇滑行停转、错峰全灯自检、启动闪烁，恢复在线时触发健康灯扩散光环、面板斜向扫光、整机架绿色波浪以及顶部状态胶囊弹跳。

| 变化 | Full | Reduced | Off |
|---|---|---|---|
| 抽屉展开 / 收回 | 硬止挡弹簧、伸缩导轨、手拧螺丝与机架微晃 | 短促透明度淡入淡出 | 立即到位 |
| 指示灯与风扇 | 随负载泊松闪烁与风扇旋转 | 灯光常亮，风扇静止 | 灯光常亮，风扇静止 |
| 迷你折线图 | 连续平滑滚动与错峰绘制显现 | 直接显示；数值仍会更新 | 直接显示 |
| 电源重启 | 完整关机、自检、启动与恢复庆祝动效 | 执行重启流程，省略装饰位移 | 完整完成状态切换 |

## 响应式行为

- 设备高度、挂耳宽度、顶盖深度、机框厚度与螺丝尺寸随容器宽度平滑缩放，最宽至 640 px。
- 宽度低于 480 px 时，1U 副标题隐藏、内边距收紧、读数框变窄、交换机端口自动裁剪为两行；低于 380 px 时隐藏 1U 散热槽以让位给标签。
- 舞台区域对上下边缘做裁剪渐隐，拉出底部设备触发镜头上移时绝不抖动周围页面布局。

## 相关组件

- 不需要物理机架布局时，`MetricCard` 与 `Sparkline` 适合展示单一指标或趋势。
