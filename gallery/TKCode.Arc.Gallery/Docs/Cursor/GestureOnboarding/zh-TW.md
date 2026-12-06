---
title: 手勢引導
summary: 互動式手勢教學輪播：在可操作的迷你介面上配合動態手勢教練，依序教授左滑封存、長按預覽、雙擊按讚與下拉重新整理。
source-hash: 960a7190df3b
---

<Demo name="Preview" />

## 何時使用

`GestureOnboarding` 讓使用者在引導卡片內直接動手練習隱藏的觸控與指標手勢。每一頁都將一個 10:9 的真實可互動迷你介面（可左滑的收件匣列、可長按的相簿圖塊、可雙擊的圖文貼文、可下拉重新整理的動態串流）與半透明動態手勢教練配對，無縫循環示範完整動作。一旦使用者觸碰或點擊舞台，教練立即退讓；完成手勢後目前步驟自動勾選、進度環推進，並在開啟自動翻頁時滑向下一頁，最終以完成總結頁收尾。

- **重度依賴觸控、平板或觸控板的應用首次引導**：直覺教會左滑封存、長按預覽等非顯性手勢。
- **新功能發現卡片與版本導覽**：用可親手嘗試的舞台替代靜態插圖。
- **設定中的手勢說明對話框**：讓使用者隨時重播並依自己的節奏複習手勢。

## 何時不用

- **純圖文功能介紹或行銷輪播**：使用一般輪播或彈窗卡片即可。
- **多欄位初始化表單**（註冊、權限授予、團隊邀請）：應使用分步精靈或表單流程。
- **所有操作都由可見按鈕直接呈現的應用**：沒有隱藏手勢時不要在啟動階段增加引導阻力。

## 用法

零設定放置 `GestureOnboarding` 即可開箱獲得全部四頁精選手勢教學。

```xml
<arc:GestureOnboarding x:Name="Onboarding"
                       Label="Workspace gesture tour"
                       AutoAdvance="True"
                       ShowSkip="True" />
```

```csharp
Onboarding.StepCompleted += (_, e) =>
{
    analytics.Track("gesture_learned", e.Step.Id);
};
Onboarding.Completed += (_, _) =>
{
    preferences.MarkOnboardingSeen();
};
```

`GestureOnboarding` 位於 `TKCode.Arc.Special` 套件中：請在 `UseArcControls()` 旁邊呼叫 `UseArcSpecial()` 註冊。可透過 `Next()`、`Previous()`、`GoTo(index)`、`CompleteCurrentStep()`、`Reset()` 從程式碼控制流程，或對 `CurrentIndex` 與 `IsCompleted` 進行雙向繫結。

### 內建手勢與自訂步驟

當 `Steps` 為 `null` 或空集合時，控制項自動使用 `GestureOnboarding.CreateDefaultSteps()`。可在程式碼中傳入自訂的 `GestureOnboardingStep` 清單，以僅保留應用支援的手勢、調整順序或在地化標題、說明、提示與完成徽章。

```csharp
Onboarding.Steps =
[
    new GestureOnboardingStep(
        id: "archive",
        gesture: GestureKind.Swipe,
        title: "Swipe to archive",
        description: "Drag a thread left past the mark to file it out of your inbox.",
        hint: "Swipe the message left",
        completedLabel: "Archived",
        label: "Swipe"),
    new GestureOnboardingStep(
        id: "refresh",
        gesture: GestureKind.PullToRefresh,
        title: "Pull to refresh",
        description: "Pull the feed downward until the ring arms, then release.",
        hint: "Pull the feed down",
        completedLabel: "Updated",
        label: "Refresh")
];
```

| 手勢（`GestureKind`） | 互動迷你介面 | 完成方式 |
|---|---|---|
| `Swipe` | 收件匣訊息清單 | 將未讀訊息向左拖過門檻（或向左輕甩） |
| `PressAndHold` | 相簿圖片格線 | 按住高亮照片 600 ms 直到圓環填滿 |
| `DoubleTap` | 社群照片卡片 | 在照片任意位置 450 ms 內連續輕點兩次 |
| `PullToRefresh` | 動態資訊流 | 頂著橡皮筋阻力向下拉過觸發線並放開 |

### 調整教練與流程

- `AutoAdvance`（預設 `true`）在手勢完成後停頓 1.3 秒自動滑向下一頁；設為 `false` 可讓使用者停留在成功狀態並手動翻頁。
- `CoachDelay`（預設 2.4 秒）控制一次未完成的嘗試後手勢教練再次浮現前的等待時長。
- `Speed`（預設 `1.0`）調整教練播放倍率；設為 `0` 或開啟 `IsPaused="True"` 會將手勢教練定格在每個手勢的經典關鍵影格，同時保留全部互動練習。
- `ShowSkip` 與 `ShowProgress` 控制略過按鈕與步驟清單/進度環的顯隱；`AccentBrush` 可統一覆寫水波紋、軌跡線、進度環、按讚愛心與完成勾號的強調色。

### 最佳實務

- 只納入產品真實支援的手勢——兩到三頁聚焦練習比冗長導覽更有效。
- 維持 `ShowSkip="True"`，避免熟悉產品的使用者被困在引導流程中。
- 同時監聽 `Skipped` 與 `Completed` 以可靠持久化引導狀態。

## API 參考

<!-- api: GestureOnboarding -->

<!-- api: GestureOnboardingStep -->

列舉與事件參數：

| 型別 | 值 / 屬性 |
|---|---|
| `GestureKind` | `Swipe`、`PressAndHold`、`DoubleTap`、`PullToRefresh` |
| `GestureOnboardingStepCompletedEventArgs` | `Step`（`GestureOnboardingStep`）、`Index`（`int`） |
| `GestureOnboardingSelectionChangedEventArgs` | `OldIndex`（`int`）、`NewIndex`（`int`）、`OldStep`（`GestureOnboardingStep?`）、`NewStep`（`GestureOnboardingStep?`） |

## 無障礙

- 整個輪播是以 `Label` 命名的群組；10:9 練習舞台是可聚焦的按鈕（`IInvokeProvider`），其無障礙名稱說明目前頁與操作目標，說明文字同時介紹手勢與等效鍵盤按鍵。
- 寬螢幕步驟清單與窄螢幕圓點列均作為分頁列（`Tab` / `TabItem`，實作 `ISelectionItemProvider`），播報每步序號、名稱及 `"done"` 完成狀態。
- 翻頁、單步完成與整套引導結束都會透過隱藏的禮貌型即時區域（`PART_Status`）播報。
- 舞台、步驟分頁與操作按鈕在鍵盤導覽時均繪製清晰的焦點環。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` | 在練習舞台、步驟清單/圓點與上一步 / 略過 / 下一步 / 重播按鈕之間移動 |
| 在左滑舞台按 `←` / `Delete` / `Backspace` | 封存未讀訊息 |
| 在長按舞台按住 `Space` / `Enter`（`Escape` 關閉） | 填滿長按圓環並開啟快速預覽 |
| 在雙擊舞台連按兩次 `Enter` / `Space` | 觸發愛心爆發並按讚貼文 |
| 在下拉重新整理舞台按 `↓` / `Enter` / `Space` | 觸發重新整理並滑入新動態列 |
| 在步驟清單或圓點列按方向鍵 / `Home` / `End` | 在可用步驟間切換 |
| 在輪播其他位置按 `←` / `→` | 切換上一頁或下一頁 |
| `Escape` | 若快速預覽已開啟則關閉它，否則在 `ShowSkip` 開啟時略過目前頁 |

## 動態效果

- 單一共享的 `LiveLoop`（啟用視口追蹤，捲出螢幕自動暫停）以零每格堆積配置驅動全部物理動態：平滑彈簧輪播滑動、保留放開速度的左滑拋出與列高收攏、徑向長按填環與欠阻尼預覽浮起、以觸點為中心的愛心彈跳、帶旋轉重新整理弧線的橡皮筋下拉，以及附帶分段拖尾與同心觸控漣漪的玻璃態手勢教練。
- 使用者開始互動的瞬間，教練沿阻尼彈簧迅速淡出；若嘗試未完成，則在等待 `CoachDelay` 後重新淡入示範。
- 整套引導完成時，總結頁的勾號徽章在 420 ms 內沿筆畫繪製顯現。

| 變化 | 完整 | 減少或暫停 | 關閉 |
|---|---|---|---|
| 動態手勢教練 | 帶軌跡線與觸控漣漪的無縫循環示範 | 靜態停留在各手勢關鍵姿態 | 停留在關鍵姿態 |
| 輪播切換與舞台物理 | 彈簧、慣性拋出、橡皮筋下拉、愛心爆發 | 狀態直接到位，所有手勢仍可完成 | 狀態立即切換 |
| 總結勾號與提示徽章 | 筆畫繪製動畫與底色過渡 | 立即顯示完成標記 | 立即顯示 |

## 響應式行為

- 舞台在自身 400 × 360 設計座標系中維持 10:9 縱橫比，可清晰等比縮放到任意卡片寬度。
- 寬度達到 600 px 及以上時採用左右雙欄版面：左側為舞台（`1.12*`），右側為文案、帶標籤的垂直步驟清單與底部操作列（`0.88*`）。
- 寬度小於 600 px（`:compact`）時切換為上下堆疊版面：舞台居上，內距與標題字級收緊，垂直步驟清單替換為水平延展圓點指示列。
- 水平左滑與垂直下拉拖曳均過濾交叉軸手勢，確保外層觸控捲動容器維持流暢。

## 相關元件

- `StretchRefresh`：用於實際資訊流的下拉重新整理容器。
- `CursorTrailDraw`：支援圖形吸附的互動式指標白板。
- `SlideToConfirm`：用於單次水平滑動確認操作的控制項。

| 元件 | 適用情境 |
|---|---|
| `GestureOnboarding` | 引導新使用者在可操作輪播中親手練習應用核心手勢 |
| `StretchRefresh` | 在真實動態串流中提供下拉重新整理體驗 |
| `SlideToConfirm` | 需要一次審慎的滑動確認操作而非手勢教學 |
