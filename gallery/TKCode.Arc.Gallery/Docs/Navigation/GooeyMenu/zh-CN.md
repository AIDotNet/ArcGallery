---
title: 粘液菜单
summary: 浮动操作按钮：点击后操作项如液滴般带着融合颈桥向外生长并自然断开，收起时连成一体回融。
source-hash: 7ae0d4f7ab58
---

<Demo name="Preview" />

## 何时使用

`GooeyMenu` 将三到六个高频操作收纳在一枚圆形浮动按钮之后。打开时，各操作气泡沿直线依次萌发，相邻圆之间以解析法绘制的元球（metaball）液颈自然拉细并在表面张力极限处利落断开；关闭时气泡按逆序拉回，如同一股液体合并回触发按钮。垂直展开时每个气泡旁会淡入带可选快捷键徽章的浮动标签，水平展开时则在悬停或聚焦气泡上方浮现标签。

- **角落新建按钮**：在笔记、文档、画布编辑器或仪表盘中快速创建三到六类对象。
- **紧凑触发占位**：在卡片或工具界面上仅能为触发器预留 `Size × Size` 空间时。
- **支持快捷键的悬浮操作组**：熟练用户打开按钮后直接按下单键（`N`、`U`、`S`、`D`）即可触发操作。

## 何时不用

- **较长的命令列表、嵌套子菜单或需要多行说明的项目**：请使用 `DropdownMenu` 或 `ContextMenu`。
- **只有一个主要操作**：直接使用普通 `Button`，避免多点一次。
- **需要持续显示的模式或工具切换**：请使用 `ToolDock` 或 `SegmentedControl`。

## 用法

直接在 `GooeyMenu` 中声明 `GooeyMenuItem` 子项（第一项紧邻触发按钮），或通过 `ItemsSource` 绑定集合。

```xml
<arc:GooeyMenu x:Name="CreateMenu"
               Label="Create"
               Direction="Up"
               LabelSide="Start">
    <arc:GooeyMenuItem Id="note" Label="New note" Glyph="{x:Static arc:ArcIcons.FilePlus}" Shortcut="N" />
    <arc:GooeyMenuItem Id="upload" Label="Upload file" Glyph="{x:Static arc:ArcIcons.Upload}" Shortcut="U" />
    <arc:GooeyMenuItem Id="share" Label="Share link" Glyph="{x:Static arc:ArcIcons.Share2}" Shortcut="S" />
    <arc:GooeyMenuItem Id="delete" Label="Delete draft" Glyph="{x:Static arc:ArcIcons.Trash2}" Shortcut="D" IsDanger="True" />
</arc:GooeyMenu>
```

```csharp
CreateMenu.ItemInvoked += (_, e) =>
{
    HandleAction(e.Item.Id);
};
```

`GooeyMenu` 位于 `TKCode.Arc.Special` 包中：请在 `UseArcControls()` 旁边调用 `UseArcSpecial()` 注册。可通过双向绑定的 `IsOpen` 或 `Open()`、`Close()`、`Toggle()` 方法控制开关。每个 `GooeyMenuItem` 还支持 MVVM `Command` 与 `CommandParameter`、`IsDanger`（弹出后以危险色标示破坏性操作）、`IsEnabled` 与 `IsVisible`。

### 方向、标签与布局占位

在布局阶段，`GooeyMenu` 严格只占用触发按钮的直径（`Size × Size`，默认 56 px）；操作气泡（触发器尺寸的 80%）、元球颈桥与标签胶囊都在外围无裁切绘制。请将 `Direction`（`Up`、`Down`、`Left` 或 `Right`）指向屏幕空旷一侧，并在垂直菜单中合理设置 `LabelSide`（`Start` 或 `End`）以免标签超出窗口边缘。`Gap`（默认 14 px）控制静止状态下气泡边缘间距。

### 颜色与触发图标

`LiquidBrush` 与 `LiquidForeground` 可覆盖液滴填充与内部图标描边颜色（默认使用主题的 `Accent` 与 `AccentForeground` 令牌）。`TriggerGlyph` 默认为 `ArcIcons.Plus`，打开时旋转 45° 自然化为关闭叉号。

### 最佳实践

- 保持三到五个操作项，让气泡队列紧凑易扫读。
- 为每项提供简短 `Label` 和辨识度高的 24 × 24 描边 `Glyph`（如 `ArcIcons.*`）。
- 破坏性操作标记 `IsDanger="True"` 并置于队列最远端。
- 除非需要连续多次点击同一菜单内的项目，否则保持 `CloseOnOutsideClick` 与 `CloseOnInvoke` 开启。

## API 参考

<!-- api: GooeyMenu -->

<!-- api: GooeyMenuItem -->

枚举与事件参数：

| 类型 | 值 / 属性 |
|---|---|
| `GooeyMenuDirection` | `Up`（默认）、`Down`、`Left`、`Right` |
| `GooeyMenuLabelSide` | `Start`（默认）、`End` |
| `GooeyMenuItemInvokedEventArgs` | `Item`（`GooeyMenuItem`）、`Index`（`int`） |
| `GooeyMenuOpenChangedEventArgs` | `IsOpen`（`bool`） |

## 无障碍

- 触发按钮暴露实现 `IExpandCollapseProvider`（`ShowsMenu = true`）的 `Button` 对等节点，名称来自 `Label`。
- 打开时，每个可见的 `GooeyMenuItem` 暴露带 `IInvokeProvider` 的 `MenuItem` 子节点，名称取自 `Label`，并将 `Shortcut` 暴露为快捷键与访问键；关闭时子项从自动化树中移除。
- 触发操作后会通过隐藏的礼貌型实时区域朗读项名称，且在 `CloseOnInvoke` 开启时将焦点交还触发按钮。
- 键盘焦点会在触发按钮或当前聚焦气泡外绘制清晰的焦点环。

### 键盘

| 按键 | 操作 |
|---|---|
| 关闭时按 `Enter` / `Space` | 打开菜单并聚焦首个可用项 |
| 关闭时按 `↑` / `↓`（水平菜单亦支持 `←` / `→`） | 打开菜单并聚焦首个可用项 |
| 打开时按方向键 | 在可用项间循环移动 |
| 打开时按 `Home` / `End` | 跳至首个或最后一个可用项 |
| 打开时按单项快捷键字母/数字 | 直接触发对应可用项 |
| 打开时按 `Enter` / `Space` | 触发当前聚焦项（无聚焦项时关闭） |
| `Escape` | 关闭菜单并将焦点返回触发按钮 |
| `Tab` | 关闭菜单并让焦点自然移往下一个控件 |

## 动效

- 单一 `LiveLoop` 以解析闭式弹簧驱动所有状态，每帧零堆分配。展开时气泡按 40 ms 错峰沿弹性弹簧（视觉时长 0.42 s，回弹 0.32）向外生长，相邻气泡间以解析三次贝塞尔元球液颈连接，随间距拉大逐渐收细并自然断开。
- 收起时按逆序（25 ms 错峰）沿临界阻尼弹簧（0.32 s，无回弹）拉回，汇成一股流畅的液体回融。
- 悬停气泡放大 12% 并向邻近气泡微微鼓胀；按下收缩至 91%；触发图标随开关以弹簧旋转 45°。
- 垂直菜单的标签胶囊随气泡显露依次淡入，水平菜单则在悬停或键盘聚焦的气泡上方淡入；所有弹簧稳定或控件卸载后循环立即停止。

| 变化 | 完整 | 减少 | 关闭 |
|---|---|---|---|
| 展开 / 收起气泡 | 错峰弹簧与解析元球颈桥 | 原地淡入淡出（160 ms），无位移与颈桥 | 立即显示 / 隐藏 |
| 触发图标 | 45° 弹簧旋转 | 立即切换至 45° / 0° | 立即切换 |
| 悬停放大与按下缩放 | 有 | 无 | 无 |
| 标签胶囊 | 150 ms 淡入 / 110 ms 淡出 | 淡入 / 淡出 | 立即切换 |

## 响应式行为

- 触发按钮（默认 56 px）与操作气泡（默认 44.8 px，命中目标直径不小于 44 px）在任何屏幕宽度下都保持舒适的触控尺寸。
- 菜单绘制在自身布局框之外且不会自动翻转方向，因此在窄窗口或移动端请将 `Direction` 与 `LabelSide` 朝向视口内侧放置。
- 在垂直菜单中点击或轻触可见的标签胶囊同样会触发对应的操作气泡。

## 相关组件

- `OrbitMenu`：沿弧形展开、支持一笔按压拖拽释放的快捷操作菜单。
- `ActionMorph`：由角落按钮变形为小型内嵌表单的操作控件。
- `DropdownMenu`：适合较长文字命令列表或带分组与子菜单的场景。

| 组件 | 适用场景 |
|---|---|
| `GooeyMenu` | 三到五个图标主导的操作从角落悬浮触发器沿直线液态展开 |
| `OrbitMenu` | 操作沿弧形排列并支持单手势方向瞄准 |
| `DropdownMenu` | 需要较长文字名称、分组或子菜单 |
