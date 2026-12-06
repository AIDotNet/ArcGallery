---
title: 波浪文字
summary: 懸停、進入可視範圍或透過程式碼播放時，每個字母沿彈性行進波起伏的展示文字。
source-hash: 874b2d0c1885
---

<Demo name="Preview" />

## 何時使用

`WaveText` 為簡短標題或標語賦予富有觸感的物理波浪。每個字素各自擁有獨立的彈簧或重力體，在躍起時於 OKLab 空間向 `WaveForeground` 過渡，隨後平穩回落至 `Foreground`。它適用於強調表現力的介面，讓指標掠過標題時產生生動回應，同時不拖慢閱讀。

- **產品首屏或活動標題**：落地頁頂部的簡短標語，進入可視範圍時掃過一次，指標劃過時泛起漣漪。
- **慶祝或里程碑標題**：「發布日到來」或「已服務 10,000 個工作區」，用 `Bounce` 或 `Scatter` 增添輕快的分量感。
- **互動式品牌字標**：關於對話方塊或啟動頁標題，搭配 `Trigger="Hover"` 在未被觸碰前保持安靜。
- **展示頁中的受控觸發**：搭配 `Trigger="Manual"` 與 `Play()`，在步驟切換或按鈕點按時送出一道完整波浪。

## 何時不用

- **引導頁或設定頁的平靜首格進場**：使用 `TextReveal`。它的詞從裁剪區升起一次後便靜止，不回應懸停。
- **長頁面中隨捲動出現的分節標題**：使用 `InViewTitle`。
- **表示背景持續工作的狀態列**：使用 `TextShimmer`，它會在工作進行期間柔和循環。
- **在狀態間切換文案的短標籤**：使用 `TextMorph`，它會在新舊文字間配對共享字母。
- **長段落、內文或表單標籤**：使用 `TextBlock`。在密集文字上使用逐字物理動態效果會分散注意力並造成閱讀干擾。

## 用法

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:WaveText Text="Motion that answers every gesture"
                  Level="H1" />
</UserControl>
```

`WaveText` 衍生自 Avalonia 的 `Control`，在單一控制項內直接繪製。文字依 Unicode 字素簇切分（組合變音符、emoji 與中日韓字元皆保持完整），預先塑形為快取的 `TextLayout`，並在 Core 的 `LiveLoop` 上以零逐格堆積配置驅動。英文依整詞換行，`\n` 強制換行，`ClipToBounds` 預設為 `False`，確保躍起或散開的字母不會在頂部被裁切。

### 結構

1. **文字**（`Text`）：展示的標題或短段落。單字在可用寬度內整詞換行，中日韓標點會緊隨相鄰字元避免行首行尾孤立。
2. **層級**（`Level`）：`H1`、`H2`（預設）、`H3` 或 `Paragraph`。標題使用展示字型、中等字重與緊湊行高（`1.1`）；`Paragraph` 使用內文字型、一般字重與 `1.4` 行高。
3. **物理風格**（`Variant`）：`Wave`（預設）、`Bounce` 或 `Scatter`，決定每個字母的位移、傾斜與擠壓拉伸方式。
4. **色彩抬升**（`WaveForeground`）：字母躍升至最高點時在 OKLab 中過渡的目標筆刷（預設為主題 `Accent`），落地時平滑回到 `Foreground`。
5. **命中區域**：覆蓋整塊邊界的透明填滿，保證指標經過筆畫間隙時不會遺失懸停追蹤。

### 風格變體

使用 `Variant` 選擇物理風格：

- `Wave`（預設）：平滑行進的縱向彈簧波（高度由以 em 為單位的 `Amplitude` 決定），伴隨順著行進方向的輕微傾斜。
- `Bounce`：受重力驅動的跳躍，空中輕微拉伸，落回基線時帶有阻尼擠壓回彈。
- `Scatter`：確定的向上散射與旋轉，隨後每個字母沿彈簧歸位對齊。

<Demo name="Variants" />

### 振幅、錯落與時機

`Amplitude` 控制以 `FontSize` 比例表示的峰值抬升高度（預設 `0.4` em）。`Stagger` 設定波浪傳遞時相鄰字母的間隔（預設 `32 ms`），`Delay` 設定進入可視範圍後開始首次掃過的等待時間。

```xml
<arc:WaveText Text="Release notes for spring"
              Level="H2"
              Variant="Bounce"
              Amplitude="0.45"
              Stagger="0:0:0.028" />
```

建議將 `Amplitude` 保持在 `0.25` 至 `0.6` em 之間，確保字母躍起時依然清晰可讀，並在父層容器上方留出足夠間距，避免高挑字形撞到上方控制項。

### 觸發方式與色彩抬升

`Trigger` 決定由什麼啟動波浪：

- `Both`（預設）：至少 60% 區域進入可視範圍時從第 0 個字母掃過一次，並在指標懸停或觸控拖曳時泛起漣漪。
- `Hover`：僅在指標懸停或觸控拖曳時觸發漣漪。
- `InView`：僅在進入可視範圍時掃過一次，之後忽略指標。
- `Manual`：僅在程式碼中呼叫 `Play()` 或 `Play(int from)` 時執行。

指標首次移入文字時，波浪從懸停字母向整行擴散；隨後在字母間滑動時，僅推送一道跟隨指標或手指的局部短波（`reach: 2`），不會因停留而把字母越推越高。將 `WaveForeground` 設為 `{x:Null}` 或與 `Foreground` 相同的筆刷，即可在整個波浪過程中維持單一文字顏色。

```xml
<arc:WaveText Text="Hover to send a ripple"
              Level="H2"
              Trigger="Hover"
              WaveForeground="{arc:ArcDesignTokenResource Foreground}" />
```

### 程式碼播放

呼叫 `Play()` 從首字母發起行進波，或呼叫 `Play(int from)` 從任意零基字母索引向兩側擴散。只要仍有字母在運動或等待已排程的脈衝，`IsPlaying` 即為 `true`。

```csharp
headline.Play();
headline.Play(from: 6);
```

切換 `Variant` 會將進行中的動態效果重設回靜止狀態；若想立刻預覽新風格，在切換後呼叫 `Play()` 即可。

## API 參考

<!-- api: WaveText -->

## 無障礙

- 控制項公開 `AutomationControlType.Text`，並將完整的純文字一次性寫入 `AutomationProperties.Name`（換行符折疊為空格），螢幕閱讀器會朗讀完整句子，而不會逐字母拆讀。
- 標題層級會設定 `AutomationProperties.HeadingLevel`（`H1` 為 1，`H2` 為 2，`H3` 為 3）；`Paragraph` 不設定標題層級。
- `WaveText` 無法取得焦點，也沒有鍵盤互動，不會在頁面中增加多餘的 Tab 停留點。
- 躍起時的著色僅作裝飾，靜止時的對比度始終由 `Foreground` 與背景決定。

## 動態效果

- 指標進入文字時從懸停字母觸發整行波浪；在字母間移動或觸控拖曳時產生貼身跟隨的局部短波。
- 所有字母在同一個零配置的 `LiveLoop` 上積分計算，一旦全部靜止即自動停止循環。
- `Wave` 採用縱向與旋轉阻尼彈簧；`Bounce` 結合重力、基線反彈與擠壓彈簧；`Scatter` 施加確定性的逐字散射衝量並經柔和彈簧回位。
- `Reduced` 與 `Off` 動態效果層級皆會關閉全部波浪物理、懸停漣漪、可視範圍掃過與 `Play()` 播放，始終以靜止文字呈現。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 進入可視範圍（60% 可見） | 延遲 `Delay` 後從首字母掃過（`InView` 或 `Both` 時） | 保持靜止文字 | 保持靜止文字 |
| 指標移入文字 | 從懸停字母向整行擴散（`Hover` 或 `Both` 時） | 保持靜止文字 | 保持靜止文字 |
| 指標滑動或觸控拖曳 | 局部短波跟隨目前字母 | 保持靜止文字 | 保持靜止文字 |
| `Play()` / `Play(from)` | 從指定字母向兩側擴散波浪 | 無操作 | 無操作 |
| `Variant` 變化 | 重設字母回到靜止狀態 | 保持靜止文字 | 保持靜止文字 |

## 響應式

- `WaveText` 在可用寬度內依整詞換行，並保留明確的 `\n` 換行符。將 `MaxWidthInChars` 設為大於 `0` 可依 `"0"` 字形寬度限制行長（預設 `0` 表示不限寬）。
- 中日韓文字可在字元間換行，同時保持開閉標點附著在正確的相鄰字元上。
- 在觸控螢幕上，按住並沿標題滑動會讓手指下方的字母泛起波浪；抬手後清除目前字母，下一次輕觸會重新觸發整行波浪。
- 建議在標題上方保留約 `Amplitude × FontSize` 的垂直留白，確保躍起的字母在卡片或捲動容器中不被遮擋。

## 相關元件

- `TextReveal`：頁面頂部的平靜一次性逐詞進場標題。
- `InViewTitle`：隨捲動進入可視範圍呈現的分節標題。
- `TextMorph`：在兩種狀態間逐字母過渡的短標籤。
- `TextShimmer`：指示工作持續進行的狀態列。

| 元件 | 適用情境 |
|---|---|
| `TextReveal` | 標題在載入時升起一次後保持靜止 |
| `InViewTitle` | 分節標題隨捲動進入可視範圍時呈現 |
| `TextMorph` | 簡短狀態標籤在原地切換文案 |
| `TextShimmer` | 狀態列在背景工作執行期間柔和循環 |
