---
title: 剧透星尘
summary: 隐藏文字或媒体被闪烁漂浮的粒子星尘覆盖：轻点即可从触点向外吹散星尘显露内容，再次轻点重新覆盖。
source-hash: 016c15c69489
---

<Demo name="Preview" />

## 何时使用

`SpoilerDust` 用数百颗细腻漂浮、微微闪烁的尘粒遮盖任意行内短语、段落、图片或卡片。鼠标或手写笔划过时，尘粒会像细沙般向两侧分开并回弹；点击或轻触会从触点发出一道径向冲击波，将星尘吹散至边界之外并显露内容；再次点击则从触点重新落回星尘。内容在隐藏与显露两种状态下始终保持完全一致的布局尺寸，绝不会让周围文字或卡片发生跳动。

- **聊天消息、社区与评论区**：隐藏剧情剧透、测验答案或包袱，直到读者主动点开。
- **敏感信息片段**：如门禁密码、一次性令牌、邀请链接或账号尾号，防止旁人窥屏。
- **剧透图片与预览卡片**（`Mode="Media"`）：用静态模糊、半透明磨砂面纱与微光星尘遮罩视觉内容。

## 何时不用

- **真正的权限控制或鉴权**：`SpoilerDust` 仅作视觉遮挡——切勿把无权查看的机密数据下发到客户端。
- **需要释放版面高度的多段折叠内容**：请使用 `Accordion` 或 `Disclosure`。
- **供用户输入的密码框**：请使用 `PasswordInput`。

## 用法

用 `SpoilerDust` 包裹任意 Avalonia 内容，并通过 `Label` 简短描述隐藏的内容类型（切勿写入剧透内容本身——隐藏时辅助技术会朗读 `"Reveal <Label>"`）。

```xml
<arc:SpoilerDust x:Name="DoorCode" Label="door code">
    <TextBlock Text="4829#" />
</arc:SpoilerDust>
```

对于图片、卡片或富文本容器，设置 `Mode="Media"` 以结合模糊磨砂面纱与发光尘粒，并可附加可选的 `Hint` 提示胶囊。

```xml
<arc:SpoilerDust Mode="Media"
                 Label="episode still"
                 Hint="Tap to reveal"
                 BlurRadius="12">
    <Border Width="280" Height="160" CornerRadius="12">
        <TextBlock Text="Finale preview" HorizontalAlignment="Center" VerticalAlignment="Center" />
    </Border>
</arc:SpoilerDust>
```

```csharp
DoorCode.RevealedChanged += (_, e) =>
{
    log.Info($"Revealed={e.IsRevealed}, Origin={e.Origin}");
};
DoorCode.Reveal(); // origin 为 null 时从中心向外扩散
```

`SpoilerDust` 位于 `TKCode.Arc.Special` 包中：请在 `UseArcControls()` 旁边调用 `UseArcSpecial()` 注册。可通过双向绑定的 `IsRevealed` 或 `Reveal(origin)`、`Hide(origin)`、`Toggle(origin)` 控制状态。当显露后的内容包含按钮、链接或可选中文本时，将 `IsToggleable="False"` 设为避免点击交互时意外重新遮住（代码中仍可调用 `Hide()`）。

### 调整尘粒与外观

- `Density`（`0.25..2.0`，默认 `1.0`）按比例调整随面积封顶的尘粒数量（最高 1,400 颗）。
- `Speed`（`>= 0`，默认 `1.0`）控制静置漂移与闪烁倍率；设为 `0` 或开启 `IsPaused="True"` 会冻结待机漂移，但显露、隐藏与鼠标/手写笔拨动仍保持动画。
- `ParticleColor` 可覆盖粒子色调（支持纯色或渐变画刷），`MaskTint` 覆盖遮罩底色或磨砂面纱填充，`BlurRadius`（默认 `10` px）决定媒体模糊半径与文本显露去模糊峰值。

### 最佳实践

- 始终设置清晰的 `Label`（如 `"door code"` 或 `"ending spoiler"`），让屏幕阅读器用户在点开前知道内容主题且不被剧透。
- 若显露后内部包含可交互控件（链接、复制按钮或可选文字），务必设置 `IsToggleable="False"`。
- 保持 `Hint` 简短（如 "Tap to reveal"），或在紧凑的行内短语上保持为 `null`，让纯粹的星尘更干净。

## API 参考

<!-- api: SpoilerDust -->

枚举与事件参数：

| 类型 | 值 / 属性 |
|---|---|
| `SpoilerDustMode` | `Text`（默认）、`Media` |
| `SpoilerDustRevealedChangedEventArgs` | `IsRevealed`（`bool`）、`Origin`（`Point?`） |

## 无障碍

- 暴露实现 `IToggleProvider` 的 `Button` 自动化对等节点（隐藏时为 `Off`，显露时为 `On`）。
- 隐藏期间无障碍名称为 `"Reveal <Label>"`，内部内容同时屏蔽命中测试、键盘 Tab 顺序（`KeyboardNavigationMode.None`）与辅助技术树（`AccessibilityView.Raw`），确保屏幕阅读器绝不提前泄露文本。
- 显露后内容恢复参与焦点顺序与无障碍树，隐藏的礼貌型实时区域会朗读 `"<Label> revealed"` 或 `"<Label> hidden"`。
- `Hint` 作为辅助帮助文本暴露；键盘聚焦时会绘制匹配当前模式的圆角焦点环，并轻微加深遮罩底色。

### 键盘

| 按键 | 操作 |
|---|---|
| `Tab` | 聚焦剧透区域（显露后亦可继续 Tab 进入内部可交互元素） |
| `Enter` / `Space` | 从中心显露内容，或在 `IsToggleable` 为 true 时重新隐藏 |

## 动效

- 所有尘粒存放在预分配的结构体数组中，使用三种亮度层级与八档不可变透明画刷绘制，帧循环零堆分配。
- 隐藏状态下尘粒在圆角边界内缓慢漂移闪烁；鼠标与手写笔移动会带速度耦合地拨开附近尘粒，再由欠阻尼弹簧回位；触摸滑动不触发拨动以保证页面滚动顺畅。
- 点击触发从触点扩散的径向冲击波：尘粒突破圆角边界飞散并受空气阻力减速消隐，同时 `Text` 内容径向去模糊淡入，或 `Media` 磨砂面纱自触点打开柔边圆形视口；再次点击则从触点向外沉降新尘粒。
- 显露完成、暂停且无拨动、控件隐藏或滚出视口时，`LiveLoop` 自动停止。

| 变化 | 完整 | 减少 | 关闭 |
|---|---|---|---|
| 待机漂移与闪烁 | 持续自然漂移与闪烁 | 静止星尘 | 静止星尘 |
| 鼠标 / 手写笔拨动 | 速度耦合的弹簧拨散 | 无 | 无 |
| 显露 / 隐藏过渡 | 径向冲击波吹散 / 沉降与圆形遮罩 | 立即切换 | 立即切换 |

## 响应式行为

- 内容在隐藏和显露状态下按原样测量，任何屏幕宽度下都不会引发布局重排。
- 尘粒数量随控件面积次线性缩放（限制在 24 至 1,400 颗之间），宽卡片流畅不掉帧，窄行内短语依然保有清晰的星尘质感。
- 若控件宽度或高度不足以放下可选 `Hint` 胶囊，胶囊会自动隐藏。
- 触摸屏上 8 px 容差内的轻点会切换状态，超出容差的拖拽则正常滚动外层容器。

## 相关组件

- `StickerPeel`：可撕下并自由排布贴纸的趣味互动表面。
- `SandText`：由可交互散落的沙粒构成的展示型标题。
- `PasswordInput`：用于掩码输入密码的表单输入框。

| 组件 | 适用场景 |
|---|---|
| `SpoilerDust` | 让文本或媒体原地隐藏在星尘之下，等待读者主动轻点揭开 |
| `SandText` | 大号展示标题本身需要沙粒倾泻与拨散效果 |
| `PasswordInput` | 用户在表单中输入私密凭据 |
