---
title: 惰性值字段
summary: 静息态零编辑器的值字段，闲置时仅渲染轻量文本、仅在编辑时按需挂载编辑器，专为高密度实时轮询参数网格设计。
source-hash: 024112bad240
---

<Demo name="Preview" />

## 何时使用

在高密度参数网格、工业 HMI/SCADA 看板或实时诊断界面中同时展示数十到数百个参数项（其中大量只读点位以 1 Hz 持续轮询刷新，操作员偶发点选单项修改并批量提交）时，使用 `LazyValueField`。

- **静息态零编辑器**：未编辑时视觉树中不包含 `TextBox`、`ScrollViewer`、`FieldMessage` 或切换动画容器；可选的 `Label` 与 `Unit` 仅在非空时按需创建。
- **编辑态按需挂载**：点击、按 Enter/F2/Space 或调用 `BeginEdit()` 时才挂载编辑器，提交、取消或容器回收时立即移除。
- **批量提交与实时轮询友好**：支持 `CommitMode="Deferred"`、`:dirty` / `IsDirty`、`Commit()` 与 `Revert()`；默认关闭 `AnimateExternalUpdates`，并在编辑中或存在未提交草稿时保护用户输入不被外部轮询覆盖。

## 何时不用

- **常规表单录入（需要校验提示与常驻输入光标）**：使用 `Input` 或 `NumberField`。
- **单字段即时重命名并带异步保存状态反馈**：使用 `InlineEdit`。

## 用法

双向绑定 `Value`，按需配置 `OriginalValue`、`CommitMode`、`Label`、`Unit` 或 `IsReadOnly`。若编辑态需要自定义控件（如 `NumberField` 或 `Switch`），可通过 `EditorTemplate` 指定。

```xml
<arc:LazyValueField Label="Temperature setpoint"
                    Unit="°C"
                    Value="{Binding Setpoint}"
                    OriginalValue="{Binding SavedSetpoint}"
                    CommitMode="Deferred" />
```

## API 参考

<!-- api: LazyValueField -->

## 无障碍

- 使用 `LazyFocusRing` 提供键盘焦点环，静息态不预分配焦点边框。
- 支持 `Enter`、`F2`、`Space` 进入编辑，`Enter` 提交，`Escape` 取消并将焦点归还字段。
- 根据 `Label` 设置 `AutomationProperties.Name`，并严格遵循 `IsReadOnly`。

## 动效

- `AnimateExternalUpdates` 默认为 `False`，避免 1 Hz 遥测刷新触发模糊或位移动画。
- 边框底色与焦点过渡遵循 `ArcMotionLevel`。

## 响应式表现

- 适配在 `VirtualizingUniformWrapPanel` 单元格与紧凑卡片网格中拉伸排布，支持 `Small`、`Medium`、`Large` 三种 `Size`。
- 容器回收切换 `DataContext` 时自动清理临时编辑状态。

## 相关组件

- `VirtualizingUniformWrapPanel`：用于多列响应式虚拟化参数网格。
- `InlineEdit`：用于带异步保存周期反馈的单字段即时重命名。
- `Input`：用于常规单行表单输入。
