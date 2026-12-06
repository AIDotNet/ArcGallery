---
title: 劇透星塵
summary: 隱藏文字或媒體被閃爍漂浮的粒子星塵覆蓋：輕點即可從觸點向外吹散星塵顯露內容，再次輕點重新覆蓋。
source-hash: 016c15c69489
---

<Demo name="Preview" />

## 何時使用

`SpoilerDust` 用數百顆細膩漂浮、微微閃爍的塵粒遮蓋任意行內片語、段落、圖片或卡片。滑鼠或觸控筆劃過時，塵粒會像細沙般向兩側分開並回彈；點擊或輕觸會從觸點發出一道徑向衝擊波，將星塵吹散至邊界之外並顯露內容；再次點擊則從觸點重新落回星塵。內容在隱藏與顯露兩種狀態下始終保持完全一致的版面尺寸，絕不會讓周圍文字或卡片發生跳動。

- **聊天訊息、社群與評論區**：隱藏劇情劇透、測驗答案或笑點，直到讀者主動點開。
- **敏感資訊片段**：如門禁密碼、一次性權杖、邀請連結或帳號尾碼，防止旁人窺屏。
- **劇透圖片與預覽卡片**（`Mode="Media"`）：用靜態模糊、半透明磨砂面紗與微光星塵遮罩視覺內容。

## 何時不用

- **真正的權限控制或驗證**：`SpoilerDust` 僅作視覺遮擋——切勿把無權檢視的機密資料下發到用戶端。
- **需要釋放版面高度的多段摺疊內容**：請使用 `Accordion` 或 `Disclosure`。
- **供使用者輸入的密碼框**：請使用 `PasswordInput`。

## 用法

用 `SpoilerDust` 包裹任意 Avalonia 內容，並透過 `Label` 簡短描述隱藏的內容類型（切勿寫入劇透內容本身——隱藏時輔助技術會朗讀 `"Reveal <Label>"`）。

```xml
<arc:SpoilerDust x:Name="DoorCode" Label="door code">
    <TextBlock Text="4829#" />
</arc:SpoilerDust>
```

對於圖片、卡片或富文字容器，設定 `Mode="Media"` 以結合模糊磨砂面紗與發光塵粒，並可附加選用的 `Hint` 提示膠囊。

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
DoorCode.Reveal(); // origin 為 null 時從中心向外擴散
```

`SpoilerDust` 位於 `TKCode.Arc.Special` 套件中：請在 `UseArcControls()` 旁邊呼叫 `UseArcSpecial()` 註冊。可透過雙向繫結的 `IsRevealed` 或 `Reveal(origin)`、`Hide(origin)`、`Toggle(origin)` 控制狀態。當顯露後的內容包含按鈕、連結或可選取文字時，將 `IsToggleable="False"` 設為避免點擊互動時意外重新遮住（程式碼中仍可呼叫 `Hide()`）。

### 調整塵粒與外觀

- `Density`（`0.25..2.0`，預設 `1.0`）依比例調整隨面積封頂的塵粒數量（最高 1,400 顆）。
- `Speed`（`>= 0`，預設 `1.0`）控制靜置漂移與閃爍倍率；設為 `0` 或開啟 `IsPaused="True"` 會凍結待機漂移，但顯露、隱藏與滑鼠/觸控筆撥動仍維持動畫。
- `ParticleColor` 可覆寫粒子色調（支援純色或漸層畫刷），`MaskTint` 覆寫遮罩底色或磨砂面紗填色，`BlurRadius`（預設 `10` px）決定媒體模糊半徑與文字顯露去模糊峰值。

### 最佳實務

- 始終設定清晰的 `Label`（如 `"door code"` 或 `"ending spoiler"`），讓螢幕閱讀器使用者在點開前知道內容主題且不被劇透。
- 若顯露後內部包含可互動控制項（連結、複製按鈕或可選文字），務必設定 `IsToggleable="False"`。
- 保持 `Hint` 簡短（如 "Tap to reveal"），或在精簡的行內片語上保持為 `null`，讓純粹的星塵更乾淨。

## API 參考

<!-- api: SpoilerDust -->

列舉與事件參數：

| 型別 | 值 / 屬性 |
|---|---|
| `SpoilerDustMode` | `Text`（預設）、`Media` |
| `SpoilerDustRevealedChangedEventArgs` | `IsRevealed`（`bool`）、`Origin`（`Point?`） |

## 無障礙

- 暴露實作 `IToggleProvider` 的 `Button` 自動化對等節點（隱藏時為 `Off`，顯露時為 `On`）。
- 隱藏期間無障礙名稱為 `"Reveal <Label>"`，內部內容同時屏蔽命中測試、鍵盤 Tab 順序（`KeyboardNavigationMode.None`）與輔助技術樹（`AccessibilityView.Raw`），確保螢幕閱讀器絕不提前洩露文字。
- 顯露後內容恢復參與焦點順序與無障礙樹，隱藏的禮貌型即時區域會朗讀 `"<Label> revealed"` 或 `"<Label> hidden"`。
- `Hint` 作為輔助說明文字暴露；鍵盤聚焦時會繪製符合目前模式的圓角焦點環，並輕微加深遮罩底色。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` | 聚焦劇透區域（顯露後亦可繼續 Tab 進入內部可互動元素） |
| `Enter` / `Space` | 從中心顯露內容，或在 `IsToggleable` 為 true 時重新隱藏 |

## 動態效果

- 所有塵粒存放在預配置的結構體陣列中，使用三種亮度層級與八檔不可變透明畫刷繪製，影格迴圈零堆積配置。
- 隱藏狀態下塵粒在圓角邊界內緩慢漂移閃爍；滑鼠與觸控筆移動會帶速度耦合地撥開附近塵粒，再由欠阻尼彈簧回位；觸控滑動不觸發撥動以確保頁面捲動順暢。
- 點擊觸發從觸點擴散的徑向衝擊波：塵粒突破圓角邊界飛散並受空氣阻力減速消隱，同時 `Text` 內容徑向去模糊淡入，或 `Media` 磨砂面紗自觸點打開柔邊圓形視口；再次點擊則從觸點向外沉降新塵粒。
- 顯露完成、暫停且無撥動、控制項隱藏或捲出視口時，`LiveLoop` 自動停止。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 待機漂移與閃爍 | 持續自然漂移與閃爍 | 靜止星塵 | 靜止星塵 |
| 滑鼠 / 觸控筆撥動 | 速度耦合的彈簧撥散 | 無 | 無 |
| 顯露 / 隱藏過渡 | 徑向衝擊波吹散 / 沉降與圓形遮罩 | 立即切換 | 立即切換 |

## 響應式行為

- 內容在隱藏與顯露狀態下依原樣量測，任何螢幕寬度下都不會引發版面重排。
- 塵粒數量隨控制項面積次線性縮放（限制在 24 至 1,400 顆之間），寬卡片流暢不掉格，窄行內片語依然保有清晰的星塵質感。
- 若控制項寬度或高度不足以放下選用 `Hint` 膠囊，膠囊會自動隱藏。
- 觸控螢幕上 8 px 容差內的輕點會切換狀態，超出容差的拖曳則正常捲動外層容器。

## 相關元件

- `StickerPeel`：可撕下並自由排布貼紙的趣味互動表面。
- `SandText`：由可互動散落的沙粒構成的展示型標題。
- `PasswordInput`：用於遮罩輸入密碼的表單輸入框。

| 元件 | 適用情境 |
|---|---|
| `SpoilerDust` | 讓文字或媒體原地隱藏在星塵之下，等待讀者主動輕點揭開 |
| `SandText` | 大號展示標題本身需要沙粒傾瀉與撥散效果 |
| `PasswordInput` | 使用者在表單中輸入私密憑證 |
