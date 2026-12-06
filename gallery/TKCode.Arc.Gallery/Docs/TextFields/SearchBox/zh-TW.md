---
title: 搜尋彈出框
summary: 帶有自訂錨定彈出面板的搜尋輸入框，開啟彈層時不會搶占輸入框鍵盤焦點。
source-hash: 71980dec678b
---

<Demo name="Preview" />

## 何時使用

當搜尋需要在輸入框下方顯示彈性的自訂內容（例如分組的工作區搜尋結果、最近搜尋、插畫空狀態或內嵌篩選控制項），且希望彈層顯示期間輸入框持續保有焦點時，使用 `SearchBox`。

- **工作區或全域搜尋**：在常駐搜尋框下方顯示豐富的分組結果與空狀態。
- **不中斷的鍵盤輸入**：開啟彈層不會搶占焦點；按一次 Escape 關閉彈層（保留文字），再按一次清除查詢詞。

## 何時不用

- **直接篩選頁面上已有的清單或表格**：使用 `SearchField`。
- **以圖示收合、展開後顯示固定候選清單**：使用 `ExpandingSearch`。
- **作為表單欄位從清單中選值**：使用 `Combobox` 或 `Select`。

## 用法

透過 `PopupContent`（或直接寫為子元素）設定任意彈出內容，繫結 `Text` 與 `IsPopupOpen`，或視需求啟用 `OpenOnFocus` / `OpenOnInput`。

```xml
<arc:SearchBox Text="{Binding SearchText}"
               IsPopupOpen="{Binding IsSearchOpen}"
               PlaceholderText="搜尋工作區"
               MatchAnchorWidth="True">
    <arc:SearchBox.PopupContent>
        <StackPanel Spacing="12">
            <TextBlock Text="搜尋工作區" FontWeight="SemiBold" />
            <ItemsControl ItemsSource="{Binding Results}" />
        </StackPanel>
    </arc:SearchBox.PopupContent>
</arc:SearchBox>
```

## API 參考

<!-- api: SearchBox -->

## 無障礙

- `SearchBox` 繼承 `SearchField` 的無障礙標籤與鍵盤編輯模型，並透過 `AutomationProperties.ItemStatus` 同步 `Expanded` / `Collapsed` 狀態。
- 按一次 Escape 優先關閉彈層而不清除 `Text`；按 Enter 觸發 `SearchSubmitted`。

## 動效

- 錨定彈層沿用 Arc 彈出層動效（5 px 位移與 0.97 縮放彈簧搭配快速淡入），並在翻轉後自動跟隨實際落點方向。
- 在 `ArcMotionLevel.Reduced` 下退化為短淡入淡出，在 `Off` 下即時顯示與隱藏。

## 響應式表現

- 預設啟用 `MatchAnchorWidth="True"`，彈層最小寬度隨搜尋框寬度自動調整。
- 當下方空間不足時，彈層會自動翻轉至相反方向。

## 相關元件

- `SearchField`：用於直接篩選頁面上已顯示的清單或表格。
- `ExpandingSearch`：用於工具列中從圖示展開並內建候選清單的搜尋。
- `Popover`（搭配 `FocusPolicy="KeepAnchor"`）：用於通用的不搶占焦點錨定浮層。
