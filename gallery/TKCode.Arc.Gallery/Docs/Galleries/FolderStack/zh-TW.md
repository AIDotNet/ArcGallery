---
title: Folder stack
summary: 翻蓋張開並將照片如手牌般扇形展開的資料夾元件，支援飛出大圖預覽。
source-hash: 070d4d679b97
---

<Demo name="Preview" />

## 何時使用

`FolderStack` 呈現一個附磨砂玻璃前蓋、邊緣微微露出照片的互動式資料夾。滑鼠懸停或點擊時，前蓋以 3D 透視向前翻開，資料夾中的照片從中間向兩側扇形展開如同一手紙牌；懸停或聚焦任意卡片會將其抬起並把相鄰卡片輕輕推開；點擊卡片會將其飛出至舞台中央，在模糊遮罩前大圖預覽，其餘卡片隨之收回資料夾內。

- **首屏視覺與空狀態**：一眼展示資料夾、相簿或專案裡包含的內容。
- **附件預覽**：為少量圖片附件提供富有觸感與趣味的展開體驗。
- **作品集與靈感板**：無需鋪滿網格即可精緻呈現一組精選視覺素材。

## 何時不用

- **密集的檔案管理器**：當使用者需要瀏覽、篩選或排序大量檔案時，請改用 `Table`、`DataGrid` 或 `PhotoGrid`。
- **大批量圖片集合**：超過約 7 張圖片時扇形手牌會顯得擁擠；請改用 `LightboxGallery` 或 `PhotoGrid`。
- **沒有縮圖的非圖片檔案**：卡片面向照片或視覺縮圖設計。

## 用法

`FolderStack` 位於 `TKCode.Arc.Special` 套件中。在 `UseArc(...)` 中與 `UseArcControls()` 一同呼叫 `UseArcSpecial()`（或按需呼叫 `UseFolderStack()`）註冊：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcSpecial());
```

可以直接在 `<arc:FolderStack>` 內編寫 `FolderStackItem`（`Items` 為預設內容屬性），也可以將 `ItemsSource` 繫結至 `FolderStackItem`、`ImageSource`、`Uri` 或路徑字串集合。透過設定 `Height` 可調整舞台高度（預設 `400`）。

```xml
<arc:FolderStack Label="Moodboard" Height="400">
    <arc:FolderStackItem Id="chair"
                         Title="lounge-chair.jpg"
                         Alt="Oak lounge chair"
                         ImageSource="https://example.com/photos/lounge-chair.jpg" />
    <arc:FolderStackItem Id="lamp"
                         Title="ceramic-lamp.jpg"
                         Alt="Ceramic lamp"
                         ImageSource="https://example.com/photos/ceramic-lamp.jpg" />
    <arc:FolderStackItem Id="throw"
                         Title="linen-throw.jpg"
                         Alt="Linen throws"
                         ImageSource="https://example.com/photos/linen-throw.jpg" />
</arc:FolderStack>
```

### 懸停、固定與預覽控制

- `OpenOnHover`（預設 `true`）在滑鼠移入資料夾時自動展開、移出舞台時收起，除非使用者點擊將其固定打開（點擊觸發器或呼叫 `Open()` 會固定展開）。觸控與鍵盤始終透過點擊／啟用切換。
- `MaxVisible`（預設 `5`，範圍 `1`–`12`）限制同時扇形展開的可見檔案數量，底部標籤仍統計所有可見檔案總數。
- `IsOpen` 與 `SelectedItem` 支援雙向繫結，配套 `OpenChanged`、`SelectionChanged` 與 `ItemInvoked` 事件，以及 `Open()`、`Close()`、`Toggle()`、`OpenPreview(item)` 與 `ClosePreview()` 方法。

### 效能設計

- 所有卡片、背板與磨砂玻璃前蓋只在尺寸變化時排版一次，動畫期間完全透過變換矩陣在單一共用彈簧迴圈中驅動，穩定後立即休眠——每幀零排版重算、零堆積記憶體配置。
- 卡片控制項按 `MaxVisible` 重複使用池化，圖片透過 `ArcImage` 非同步解碼，合成器背景模糊在靜止時自動放寬易失快取，隱藏或開啟 `ReduceTransparency` 時徹底關閉模糊。

## API 參考

<!-- api: FolderStack -->

<!-- api: FolderStackItem -->

## 無障礙

- 資料夾觸發器公開為附 `ExpandCollapse` 狀態的 `Button`，無障礙名稱由 `Label` 與可見檔案總數構成（例如 `"Moodboard, 7 files"`）。
- 資料夾合上時露出的卡片不參與焦點與命中測試；展開後每張啟用的卡片都是可聚焦的 `Button`，命名為 `"Preview {Title}"`（可透過 `PreviewLabelFormat` 自訂）。
- 開啟預覽時焦點移至關閉按鈕（`CloseLabel`，預設 `"Close preview"`）；關閉預覽時焦點回到對應檔案卡片。

### 鍵盤互動

| 按鍵 | 操作 |
|---|---|
| Enter / Space（在資料夾上） | 開啟或關閉資料夾。 |
| Tab | 資料夾展開後在扇形卡片間移動焦點。 |
| Left / Right（或 Up / Down） | 在啟用的手牌卡片間切換焦點；聚焦的卡片自動抬起並推開相鄰卡片。 |
| Enter / Space（在卡片上） | 飛出開啟該檔案預覽並將焦點移至關閉按鈕。 |
| Escape | 關閉預覽並將焦點返回原卡片；再按一次則合上資料夾並將焦點返回觸發器。 |

## 動效

- 磨砂玻璃前蓋以附輕微彈性的彈簧沿底邊進行 3D 透視翻折（`520 px` 透視下 `-34°`），照片從中間向兩側以每步 `35 ms` 交錯扇形展開。
- 懸停或聚焦卡片會將其向上抬起 `16 px`、放大 `1.06×`，並將兩側相鄰卡片各推開 `3.5°`。
- 點擊卡片時它以形變彈簧飛到舞台中央（層級位於遮罩之上），其餘卡片收回資料夾；關閉時從任意中途姿態平滑銜接反向收回。

| 變化 | 完整動效 | 減弱動效 | 關閉動效 |
|---|---|---|---|
| 展開／收起與懸停抬起 | 保留速度的物理彈簧與中心向外錯峰 | 立即到位 | 立即到位 |
| 預覽飛出與背景遮罩 | 形變彈簧 + 模糊遮罩淡入淡出 | 卡片立即到位，僅保留遮罩快速淡入淡出 | 立即切換 |

## 響應式表現

- 扇形半徑與卡片縮放會跟隨舞台寬度自適應縮小至最低 `55%`，在 `320 px` 窄螢幕上也能完整容納。
- 預覽尺寸會自動縮放以適配較窄或較矮的舞台，並在卡片下方保留標題空間。
- 懸停展開僅對滑鼠指標生效；觸控裝置點擊資料夾展開、點擊卡片預覽。

## 相關元件

- `LightboxGallery` 從瀑布流網格開啟全螢幕可縮放照片檢視器。
- `PhotoGrid` 以等高列或瀑布流排列較大規模的圖片集合。
- `InfiniteMoodboard` 以慣性自由漫遊無限二維視覺靈感畫布。
