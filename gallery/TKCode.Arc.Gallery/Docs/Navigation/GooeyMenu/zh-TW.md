---
title: 黏液選單
summary: 浮動操作按鈕：點擊後操作項目如液滴般帶著融合頸橋向外生長並自然斷開，收起時連成一體回融。
source-hash: 7ae0d4f7ab58
---

<Demo name="Preview" />

## 何時使用

`GooeyMenu` 將三到六個高頻操作收納在一枚圓形浮動按鈕之後。開啟時，各操作氣泡沿直線依序萌發，相鄰圓之間以解析法繪製的元球（metaball）液頸自然拉細並在表面張力極限處俐落斷開；關閉時氣泡依逆序拉回，如同一股液體合併回觸發按鈕。垂直展開時每個氣泡旁會淡入帶選用快捷鍵徽章的浮動標籤，水平展開時則在懸停或聚焦氣泡上方浮現標籤。

- **角落新建按鈕**：在筆記、文件、畫布編輯器或儀表板中快速建立三到六類物件。
- **精簡觸發佔位**：在卡片或工具介面上僅能為觸發器預留 `Size × Size` 空間時。
- **支援快捷鍵的懸浮操作組**：熟練使用者開啟按鈕後直接按下單鍵（`N`、`U`、`S`、`D`）即可觸發操作。

## 何時不用

- **較長的命令清單、巢狀子選單或需要多行說明的項目**：請使用 `DropdownMenu` 或 `ContextMenu`。
- **只有一個主要操作**：直接使用一般 `Button`，避免多點一次。
- **需要持續顯示的模式或工具切換**：請使用 `ToolDock` 或 `SegmentedControl`。

## 用法

直接在 `GooeyMenu` 中宣告 `GooeyMenuItem` 子項（第一項緊鄰觸發按鈕），或透過 `ItemsSource` 繫結集合。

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

`GooeyMenu` 位於 `TKCode.Arc.Special` 套件中：請在 `UseArcControls()` 旁邊呼叫 `UseArcSpecial()` 註冊。可透過雙向繫結的 `IsOpen` 或 `Open()`、`Close()`、`Toggle()` 方法控制開關。每個 `GooeyMenuItem` 還支援 MVVM `Command` 與 `CommandParameter`、`IsDanger`（彈出後以危險色標示破壞性操作）、`IsEnabled` 與 `IsVisible`。

### 方向、標籤與版面佔位

在版面階段，`GooeyMenu` 嚴格只佔用觸發按鈕的直徑（`Size × Size`，預設 56 px）；操作氣泡（觸發器尺寸的 80%）、元球頸橋與標籤膠囊都在外圍無裁切繪製。請將 `Direction`（`Up`、`Down`、`Left` 或 `Right`）指向螢幕空曠一側，並在垂直選單中合理設定 `LabelSide`（`Start` 或 `End`）以免標籤超出視窗邊緣。`Gap`（預設 14 px）控制靜止狀態下氣泡邊緣間距。

### 顏色與觸發圖示

`LiquidBrush` 與 `LiquidForeground` 可覆寫液滴填色與內部圖示描邊顏色（預設使用主題的 `Accent` 與 `AccentForeground` 權杖）。`TriggerGlyph` 預設為 `ArcIcons.Plus`，開啟時旋轉 45° 自然化為關閉叉號。

### 最佳實務

- 保持三到五個操作項，讓氣泡佇列精簡易掃讀。
- 為每項提供簡短 `Label` 與辨識度高的 24 × 24 描邊 `Glyph`（如 `ArcIcons.*`）。
- 破壞性操作標記 `IsDanger="True"` 並置於佇列最遠端。
- 除非需要連續多次點擊同一選單內的項目，否則保持 `CloseOnOutsideClick` 與 `CloseOnInvoke` 開啟。

## API 參考

<!-- api: GooeyMenu -->

<!-- api: GooeyMenuItem -->

列舉與事件參數：

| 型別 | 值 / 屬性 |
|---|---|
| `GooeyMenuDirection` | `Up`（預設）、`Down`、`Left`、`Right` |
| `GooeyMenuLabelSide` | `Start`（預設）、`End` |
| `GooeyMenuItemInvokedEventArgs` | `Item`（`GooeyMenuItem`）、`Index`（`int`） |
| `GooeyMenuOpenChangedEventArgs` | `IsOpen`（`bool`） |

## 無障礙

- 觸發按鈕暴露實作 `IExpandCollapseProvider`（`ShowsMenu = true`）的 `Button` 對等節點，名稱來自 `Label`。
- 開啟時，每個可見的 `GooeyMenuItem` 暴露帶 `IInvokeProvider` 的 `MenuItem` 子節點，名稱取自 `Label`，並將 `Shortcut` 暴露為快捷鍵與存取鍵；關閉時子項從自動化樹中移除。
- 觸發操作後會透過隱藏的禮貌型即時區域朗讀項名稱，且在 `CloseOnInvoke` 開啟時將焦點交還觸發按鈕。
- 鍵盤焦點會在觸發按鈕或目前聚焦氣泡外繪製清晰的焦點環。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| 關閉時按 `Enter` / `Space` | 開啟選單並聚焦首個可用項 |
| 關閉時按 `↑` / `↓`（水平選單亦支援 `←` / `→`） | 開啟選單並聚焦首個可用項 |
| 開啟時按方向鍵 | 在可用項間循環移動 |
| 開啟時按 `Home` / `End` | 跳至首個或最後一個可用項 |
| 開啟時按單項快捷鍵字母/數字 | 直接觸發對應可用項 |
| 開啟時按 `Enter` / `Space` | 觸發目前聚焦項（無聚焦項時關閉） |
| `Escape` | 關閉選單並將焦點返回觸發按鈕 |
| `Tab` | 關閉選單並讓焦點自然移往下一個控制項 |

## 動態效果

- 單一 `LiveLoop` 以解析閉式彈簧驅動所有狀態，每格零堆積配置。展開時氣泡按 40 ms 錯峰沿彈性彈簧（視覺時長 0.42 s，回彈 0.32）向外生長，相鄰氣泡間以解析三次貝茲元球液頸連接，隨間距拉大逐漸收細並自然斷開。
- 收起時依逆序（25 ms 錯峰）沿臨界阻尼彈簧（0.32 s，無回彈）拉回，匯成一股流暢的液體回融。
- 懸停氣泡放大 12% 並向鄰近氣泡微微鼓脹；按下收縮至 91%；觸發圖示隨開關以彈簧旋轉 45°。
- 垂直選單的標籤膠囊隨氣泡顯露依序淡入，水平選單則在懸停或鍵盤聚焦的氣泡上方淡入；所有彈簧穩定或控制項卸載後迴圈立即停止。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 展開 / 收起氣泡 | 錯峰彈簧與解析元球頸橋 | 原地淡入淡出（160 ms），無位移與頸橋 | 立即顯示 / 隱藏 |
| 觸發圖示 | 45° 彈簧旋轉 | 立即切換至 45° / 0° | 立即切換 |
| 懸停放大與按下縮放 | 有 | 無 | 無 |
| 標籤膠囊 | 150 ms 淡入 / 110 ms 淡出 | 淡入 / 淡出 | 立即切換 |

## 響應式行為

- 觸發按鈕（預設 56 px）與操作氣泡（預設 44.8 px，命中目標直徑不小於 44 px）在任何螢幕寬度下都保持舒適的觸控尺寸。
- 選單繪製在自身版面框之外且不會自動翻轉方向，因此在窄視窗或行動裝置上請將 `Direction` 與 `LabelSide` 朝向視口內側放置。
- 在垂直選單中點擊或輕觸可見的標籤膠囊同樣會觸發對應的操作氣泡。

## 相關元件

- `OrbitMenu`：沿弧形展開、支援一筆按壓拖曳放開的快捷操作選單。
- `ActionMorph`：由角落按鈕變形為小型內嵌表單的操作控制項。
- `DropdownMenu`：適合較長文字命令清單或帶分組與子選單的情境。

| 元件 | 適用情境 |
|---|---|
| `GooeyMenu` | 三到五個圖示主導的操作從角落懸浮觸發器沿直線液態展開 |
| `OrbitMenu` | 操作沿弧形排列並支援單手勢方向瞄準 |
| `DropdownMenu` | 需要較長文字名稱、分組或子選單 |
