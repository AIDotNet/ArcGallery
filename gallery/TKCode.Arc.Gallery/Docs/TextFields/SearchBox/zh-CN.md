---
title: 搜索弹出框
summary: 带有自定义锚定弹出面板的搜索输入框，打开弹层时不会抢占输入框键盘焦点。
source-hash: 71980dec678b
---

<Demo name="Preview" />

## 何时使用

当搜索需要在输入框下方展示灵活的自定义内容（如按类别分组的工作区搜索结果、最近搜索、插画空状态或内联筛选控件），同时要求用户在弹出层打开期间持续输入、不被抢占焦点时，使用 `SearchBox`。

- **工作区或全局搜索**：在常驻搜索框下方展示丰富的分组结果与空状态。
- **不中断的键盘输入**：打开弹层不转移焦点；按一次 Escape 关闭弹层（保留输入文本），再按一次清空查询词。

## 何时不用

- **直接筛选页面上已有的列表或表格**：使用 `SearchField`。
- **以图标形式收起、展开后显示固定候选项列表**：使用 `ExpandingSearch`。
- **作为表单字段从固定候选中取值**：使用 `Combobox` 或 `Select`。

## 用法

通过 `PopupContent`（或直接写为子元素）提供任意自定义弹出内容，绑定 `Text` 与 `IsPopupOpen`，或按需开启 `OpenOnFocus` / `OpenOnInput`。

```xml
<arc:SearchBox Text="{Binding SearchText}"
               IsPopupOpen="{Binding IsSearchOpen}"
               PlaceholderText="搜索工作区"
               MatchAnchorWidth="True">
    <arc:SearchBox.PopupContent>
        <StackPanel Spacing="12">
            <TextBlock Text="搜索工作区" FontWeight="SemiBold" />
            <ItemsControl ItemsSource="{Binding Results}" />
        </StackPanel>
    </arc:SearchBox.PopupContent>
</arc:SearchBox>
```

## API 参考

<!-- api: SearchBox -->

## 无障碍

- `SearchBox` 继承 `SearchField` 的无障碍标签与键盘编辑模型，并通过 `AutomationProperties.ItemStatus` 同步 `Expanded` / `Collapsed` 状态。
- 按一次 Escape 优先关闭弹层而不清空 `Text`；按 Enter 触发 `SearchSubmitted`。

## 动效

- 锚定弹层复用 Arc 弹出层动效（5 px 位移与 0.97 缩放弹簧搭配快速淡入），并在翻转后自动跟随实际落点方向。
- 在 `ArcMotionLevel.Reduced` 下退化为短淡入淡出，在 `Off` 下即时显隐。

## 响应式表现

- 默认启用 `MatchAnchorWidth="True"`，弹层最小宽度随搜索框宽度自适应变化。
- 当下方空间不足时，弹层会自动翻转到相反方向。

## 相关组件

- `SearchField`：用于直接过滤页面上已展示的列表或表格。
- `ExpandingSearch`：用于工具栏中从图标展开并内置候选项列表的搜索。
- `Popover`（配合 `FocusPolicy="KeepAnchor"`）：用于通用的不抢占焦点锚定浮层。
