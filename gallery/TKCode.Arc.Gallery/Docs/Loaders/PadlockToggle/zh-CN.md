---
title: 挂锁开关
summary: 拉丝钢质感的挂锁隐私开关：向下按压锁梁或轻点即可咔哒落锁、点亮强调色锁孔，并将标签从 Public 滚动切换为 Private。
source-hash: 2dd53caab017
---

<Demo name="Preview" />

## 何时使用

`PadlockToggle` 把重要的隐私或可见性决定变成一件可以点击、轻触、用键盘操作或直接拖拽的实体控件。上锁时，3D 透视绘制的钢制锁梁先旋回锁孔上方对齐，再由锁舌拉入锁体并撞击到底座，带动钢块下沉与压缩回弹、以强调色点亮锁孔、在拉丝表面扫过一道金属高光，同时将下方文字从 `UnlockedLabel`（"Public"）滚动切换为 `LockedLabel`（"Private"）。解锁时弹簧将锁梁顶向套环弹开，随后绕长臂旋开。

- **分享与可见性对话框**：在 Public 与 Private 之间切换会直接改变文档、看板或仓库的访问范围。
- **安全、加密与保险库面板**：单个醒目的开关承载整个安全状态，需要明确的视觉分量。
- **设置亮点或引导步骤**：以克制且富有触感的方式介绍默认隐私策略。

## 何时不用

- **密集的布尔偏好列表**：请使用 `Switch`，保持行高紧凑、易于扫读。
- **不可逆或破坏性确认**：需要按住或两步保护时，使用 `ArmingSwitch`、`HoldToConfirm` 或 `SlideToConfirm`。
- **三种及以上的可见性级别**（如私有、团队与公开）：请使用 `RadioCards` 或 `SegmentedControl`。

## 用法

对 `IsLocked` 进行双向绑定（默认处于解锁状态），并根据业务语境自定义标签与说明文字。

```xml
<arc:PadlockToggle x:Name="VisibilityLock"
                   LockedLabel="Private"
                   UnlockedLabel="Public"
                   LockedDescription="Only invited teammates can view"
                   UnlockedDescription="Anyone with the link can view" />
```

```csharp
VisibilityLock.LockedChanged += (_, e) =>
{
    document.IsPrivate = e.IsLocked;
};
VisibilityLock.Snapped += (_, e) =>
{
    // 在物理落锁或弹开撞击的那一帧触发：适合同步清脆音效或触觉反馈。
    soundEffects.PlayLatch(e.IsLocked);
};
```

`PadlockToggle` 位于 `TKCode.Arc.Special` 包中：请在 `UseArcControls()` 旁边调用 `UseArcSpecial()` 注册。可通过 `Lock()`、`Unlock()` 和 `Toggle()` 从代码驱动状态。每次 `IsLocked` 改变都会触发 `LockedChanged` 与 `ValueChanged`，而 `Snapped` 会在锁梁落入锁体或弹出撞击套环的瞬间触发。

### 只读与紧凑模式

设置 `IsReadOnly` 可在保持控件可聚焦的同时拒绝修改：点击或按下 Space、Enter 时挂锁会轻微晃动提示无法切换。将 `ShowLabel="False"` 设为隐藏底部滚动文案以仅保留挂锁本体，并通过 `Size`（48 到 360 px，默认 132 px）调节尺寸。

<Demo name="ReadOnly" />

### 强调色与色彩

落锁时，凹陷锁孔会以主题强调色点亮；当主题使用中性黑白强调色时，会自动回退为清澈的蓝宝石色，保证上锁状态依然鲜明易辨。设置 `AccentBrush` 可直接覆盖锁孔光晕与落锁冲击环的颜色。

### 内容准则

- **LockedLabel / UnlockedLabel**：一到两个词说明切换后的状态（如 "Private" / "Public"、"Locked" / "Open"）。
- **LockedDescription / UnlockedDescription**：用一句简短说明解释访问范围；设为空字符串即可仅保留状态词。
- **Label**：当 `ShowLabel` 为 false 或同一界面出现多个挂锁时，显式提供无障碍名称。

### 最佳实践

- 每张卡片或对话框中最多放置一个 `PadlockToggle`，保持其视觉焦点地位。
- 持久化状态请订阅 `LockedChanged`（或 `ValueChanged`），`Snapped` 仅用于同步音效或触觉反馈——在减少动效模式下 `Snapped` 会随状态切换立即触发。
- 当设置被工作区策略锁定时，优先使用 `IsReadOnly` 而非 `IsEnabled="False"`，让用户仍能聚焦并查看原因。

## API 参考

<!-- api: PadlockToggle -->

事件参数：

| 类型 | 属性 |
|---|---|
| `PadlockToggleChangedEventArgs` | `OldValue`（`bool`）、`NewValue`（`bool`）、`IsLocked`（`bool`） |
| `PadlockToggleSnapEventArgs` | `IsLocked`（`bool`） |

## 无障碍

- 暴露本地化控件类型为 `"switch"` 的按钮自动化对等节点，并实现 `IToggleProvider`（锁定为 `On`，解锁为 `Off`）。
- 无障碍名称取自 `Label`，未设置时回退到 `LockedLabel`（"Private"），屏幕阅读器会朗读为 "Private, switch, on/off"；帮助文本返回当前状态的描述文案。
- 每次用户切换都会通过隐藏的礼貌型实时区域朗读新标签与说明。
- 键盘聚焦时在挂锁外围绘制圆角焦点环，并提亮拉丝锁面上的光带。
- 状态从不只依赖颜色：锁梁会明显弹起并旋转 148°，底部文案也会在两种状态词之间滚动切换。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` | 移入或移出挂锁焦点 |
| `Space` | 按住时压下挂锁，松开时切换状态（只读时晃动提示） |
| `Enter` | 立即切换状态（只读时晃动提示） |
| `↓` | 上锁 |
| `↑` | 解锁 |

## 动效

- 单一 240 Hz 子步弹簧循环驱动所有物理部件。上锁时锁梁先在锁孔上方旋回 18° 以内对齐，再猛然落入锁槽；撞击带动钢体下沉压缩与点头、将锁孔点亮至超调、向外扩散强调色冲击环、在拉丝表面扫过斜向高光，并将状态文案向下滚入。
- 解锁时弹簧将锁梁向上顶至套环并轻微回弹，随后绕长臂旋开至 148°，锁体轻震，文案向上滚出。
- 垂直指针拖拽直接牵引锁梁：下压敞开的锁梁会先带动旋转对齐再触发落锁；向上拉动已锁的锁梁会在锁舌处产生橡皮筋张力，越过阈值后弹开，并保留甩动速度。
- 鼠标或手写笔悬停时，挂锁轻微倾斜并让高光带沿拉丝纹理跟随指针。静止且可见时以 30 fps 运行微弱待机动效（锁定时锁孔缓慢呼吸、解锁时锁梁轻摆、光带缓缓游移）；离开视图或卸载时停止循环。

| 变化 | 完整 | 减少 | 关闭 |
|---|---|---|---|
| 锁梁行程与旋转 | 两阶段弹簧编排、套环回弹与落底撞击 | 立即到位 | 立即到位 |
| 锁体弹跳、压缩、冲击环与高光 | 有 | 无 | 无 |
| 悬停倾斜、光带与待机动效 | 有（静止时 30 fps） | 无 | 无 |
| 只读操作反馈 | 阻尼晃动 | 无 | 无 |
| 文案切换 | 裁切垂直滚动（280 ms） | 立即切换 | 立即切换 |

## 响应式行为

- 挂锁以锁体宽度为单位按比例绘制（`Size`，限制在 48–360 px），在窄容器中会自动缩小至不超过可用宽度的 56%，保持锁梁、套环、锁孔与阴影比例协调。
- 底部文案字号随实际锁体宽度适度缩放，说明文字最宽按 260 px 自动换行。
- 触摸屏拖拽同样可直接推拉锁梁，而悬停倾斜与光带跟随仅对鼠标和手写笔生效。

## 相关组件

- `Switch`：用于密集表单和列表中的日常开关设置。
- `ArmingSwitch`：用于需要掀盖、拨杆与按住三步仪式的高风险操作。
- `SlideToConfirm`：用于常规操作前的水平滑动确认。

| 组件 | 适用场景 |
|---|---|
| `PadlockToggle` | 需要突出触感与仪式感的可逆隐私或锁定开关 |
| `Switch` | 行内切换普通配置项 |
| `ArmingSwitch` | 需要多步阻力的不可逆高危操作 |
