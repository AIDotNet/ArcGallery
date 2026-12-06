---
title: 宣言捲動
summary: 大字排版的編輯宣言區塊：文字隨捲動或拖曳進度逐句亮起並鎖定，最後自動繪出流暢的手寫簽名。
source-hash: 751e0468faa1
---

<Demo name="Preview" />

## 何時使用

`ManifestoScroll` 將創辦人寄語、產品理念或品牌宣言化為富有節奏的閱讀體驗。未讀詞語以柔和淡墨停駐，隨閱讀頭掃過逐詞點亮，句末鎖定為清晰前景色並保留強調短語，最後以一筆流暢的 SVG 手寫簽名與升起的落款收尾。

- **關於我們或產品理念區塊**：用三到五句精煉原則闡述核心主張。
- **發表會宣言或創辦人公開信**：以手寫簽名自然收束。
- **獨立編輯卡片**：可由頁面捲動驅動，也能透過滑鼠滾輪、鍵盤方向鍵或右側進度軌互動瀏覽。

## 何時不用

- **長篇多段文章或技術文件**：請使用 `Markdown`。此區塊專為 30 至 60 詞的大字標題排版設計。
- **搭配介面畫面講解產品流程**：請使用 `ScrollStory` 或 `ZoomIntoUi`。
- **精簡客戶見證輪播**：請使用 `StudioPerspectives`。

## 用法

`ManifestoScroll` 位於 `TKCode.Arc.Blocks.Marketing` 套件中（透過 `UseArcBlocksMarketing()` 註冊，也已包含在整合套件 `TKCode.Arc.Blocks` / `UseArcBlocks()` 中）。放在可捲動頁面內時，`TracksScroll`（預設 `true`）會將祖先 `ScrollViewer` 的捲動位置映射到 `Progress`（`0` 到 `1`），當區塊高於檢視區時平滑固定舞台。

```xml
<arc:ManifestoScroll Label="Manifesto"
                     AuthorName="Elena Vance"
                     AuthorRole="Founder, Northstar Studio" />
```

### 自訂句子與強調短語

為 `Sentences` 指派 `ManifestoSentence` 清單。在 `Text` 中以單個星號包裹任意短語（`*...*`），或設定 `Highlight`、`EmphasisWords`，即可在句子鎖定後持續以 `Series1` 強調色點亮。為 `SignaturePath` 傳入自訂 SVG 路徑（支援 `M`、`L`、`C`、`S`、`Q`、`T`、`A`、`Z` 指令）即可繪製專屬簽名；將 `SignaturePath`、`AuthorName` 與 `AuthorRole` 設為 `null` 則隱藏簽名區。

```csharp
manifesto.Sentences =
[
    new ManifestoSentence("Software should feel *considered,* never merely assembled.", label: "Craft"),
    new ManifestoSentence("Every millisecond of hesitation is a *quiet tax* on attention.", label: "Speed"),
    new ManifestoSentence("Less noise, clearer defaults, and *nothing in the way.*", label: "Clarity")
];
manifesto.ActiveSentenceChanged += (_, e) => UpdateChapter(e.NewIndex, e.LockedCount);
manifesto.SignatureCompleted += (_, e) => ShowFollowUp(e.AuthorName);
```

### 拖曳進度與程式碼控制

設定 `TracksScroll="False"` 即可改由雙向繫結（例如 `arc:Slider`）、滑鼠滾輪、點擊或拖曳右側進度軌（`ShowProgressRail`）以及鍵盤快捷鍵驅動 `Progress`。呼叫 `JumpToSentence(index)` 可直接跳至指定句子，呼叫 `Replay()` 則將進度重設為 `0`、解鎖全部句子並清除簽名筆畫。

## API 參考

<!-- api: ManifestoScroll -->

## 無障礙

- 區塊支援聚焦（`Focusable="True"`）並帶有 Arc 延遲鍵盤焦點環，無障礙名稱取自 `Label`（`"{Label}, scroll to read"`）。
- 去除星號標記的完整宣言全文與簽名落款會作為說明文字公開給輔助技術，螢幕報讀器無需拖曳捲動位置即可完整朗讀。
- 動效低於完整層級時，捲動阻尼、詞語位移傾斜與鎖定按壓都會關閉，但句子仍隨 `Progress` 清晰點亮。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Down` / `PageDown` / `Space` | 前進至下一句，或在最後一句將簽名繪製完成。 |
| `Up` / `PageUp` | 返回上一句，或在第一句回到起點（`0`）。 |
| `Home` / `End` | 直接跳至開頭（`0`）或完全結束（`1`）。 |

## 動效

| 變化 | 完整 | 減弱 | 關閉 |
|---|---|---|---|
| 捲動進度平滑 | 在 `LiveLoop` 上以臨界阻尼彈簧（0.24 秒視覺時長）平滑跟隨 | 立即貼合 `Progress` | 立即貼合 `Progress` |
| 詞語點亮 | 閱讀頭掃過時，詞語上升 14 px 並由最高 ±2.2° 傾斜回正 | 僅透明度點亮，無位移或傾斜 | 僅透明度點亮，無位移或傾斜 |
| 句子鎖定 | 每詞錯開 20 ms 觸發 94% 彈性輕壓，一般詞語從強調色落回正文色 | 立即落定 | 立即落定 |
| 簽名與落款 | 依展開後的弧長逐步繪製筆畫並伴隨筆尖微光；落款上升 12 px | 沿路徑繪製，無筆尖微光或上升 | 沿路徑繪製，無筆尖微光或上升 |

## 響應式

- 大字排版在 920 px 最大內容欄寬內隨區塊寬度自適應縮放，字級介於 30 px 到 64 px（行高係數 `1.18`）。
- 寬度低於 640 px（`:compact`）時，外邊距從 `(48, 56)` 收緊至 `(20, 32)`，右側進度軌高度從 220 px 縮短至 132 px，並隱藏進度軌上方的數字計數。

## 相關元件

- `ScrollStory`：將捲動敘事步驟與固定視覺舞台並排呈現。
- `ZoomIntoUi`：隨捲動在產品介面上平滑推拉鏡頭。
- `Markdown`：用於長篇文章與技術文件閱讀。
