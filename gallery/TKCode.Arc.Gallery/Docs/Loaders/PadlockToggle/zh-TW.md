---
title: 掛鎖開關
summary: 髮絲紋鋼質感的掛鎖隱私開關：向下按壓鎖梁或輕點即可喀噠落鎖、點亮強調色鎖孔，並將標籤從 Public 捲動切換為 Private。
source-hash: 2dd53caab017
---

<Demo name="Preview" />

## 何時使用

`PadlockToggle` 把重要的隱私或可見性決定變成一件可以點擊、輕觸、用鍵盤操作或直接拖曳的實體控制項。上鎖時，3D 透視繪製的鋼製鎖梁先旋回鎖孔上方對齊，再由鎖舌拉入鎖體並撞擊到底座，帶動鋼塊下沉與壓縮回彈、以強調色點亮鎖孔、在髮絲紋表面掃過一道金屬高光，同時將下方文字從 `UnlockedLabel`（"Public"）捲動切換為 `LockedLabel`（"Private"）。解鎖時彈簧將鎖梁頂向套環彈開，隨後繞長臂旋開。

- **分享與可見性對話框**：在 Public 與 Private 之間切換會直接改變文件、看板或儲存庫的存取範圍。
- **安全、加密與保險庫面板**：單一醒目的開關承載整個安全狀態，需要明確的視覺分量。
- **設定亮點或引導步驟**：以克制且富有觸感的方式介紹預設隱私策略。

## 何時不用

- **密集的布林偏好清單**：請使用 `Switch`，維持列高精簡、易於掃讀。
- **不可逆或破壞性確認**：需要按住或兩步保護時，使用 `ArmingSwitch`、`HoldToConfirm` 或 `SlideToConfirm`。
- **三種以上的可見性層級**（如私有、團隊與公開）：請使用 `RadioCards` 或 `SegmentedControl`。

## 用法

對 `IsLocked` 進行雙向繫結（預設處於解鎖狀態），並依業務語境自訂標籤與說明文字。

```xml
<arc:PadlockToggle x:Name="VisibilityLock"
                   LockedLabel="Private"
                   UnlockedLabel="Public"
                   LockedDescription="Only invited teammates can view"
                   UnlockedDescription="Anyone with the link can view" />
```

```csharp
VisibilityLock.LockedChanged += (_, e) =>
{
    document.IsPrivate = e.IsLocked;
};
VisibilityLock.Snapped += (_, e) =>
{
    // 在物理落鎖或彈開撞擊的那一格觸發：適合同步清脆音效或觸覺回饋。
    soundEffects.PlayLatch(e.IsLocked);
};
```

`PadlockToggle` 位於 `TKCode.Arc.Special` 套件中：請在 `UseArcControls()` 旁邊呼叫 `UseArcSpecial()` 註冊。可透過 `Lock()`、`Unlock()` 與 `Toggle()` 從程式碼驅動狀態。每次 `IsLocked` 改變都會觸發 `LockedChanged` 與 `ValueChanged`，而 `Snapped` 會在鎖梁落入鎖體或彈出撞擊套環的瞬間觸發。

### 唯讀與精簡模式

設定 `IsReadOnly` 可在維持控制項可聚焦的同時拒絕修改：點擊或按下 Space、Enter 時掛鎖會輕微晃動提示無法切換。將 `ShowLabel="False"` 設為隱藏底部捲動文案以僅保留掛鎖本體，並透過 `Size`（48 到 360 px，預設 132 px）調整尺寸。

<Demo name="ReadOnly" />

### 強調色與色彩

落鎖時，凹陷鎖孔會以主題強調色點亮；當主題使用中性黑白強調色時，會自動退回清澈的藍寶石色，確保上鎖狀態依然鮮明易辨。設定 `AccentBrush` 可直接覆寫鎖孔光暈與落鎖衝擊環的顏色。

### 內容準則

- **LockedLabel / UnlockedLabel**：一到兩個詞說明切換後的狀態（如 "Private" / "Public"、"Locked" / "Open"）。
- **LockedDescription / UnlockedDescription**：用一句簡短說明解釋存取範圍；設為空字串即可僅保留狀態詞。
- **Label**：當 `ShowLabel` 為 false 或同一畫面出現多個掛鎖時，明確提供無障礙名稱。

### 最佳實務

- 每張卡片或對話框中最多放置一個 `PadlockToggle`，保持其視覺焦點地位。
- 持久化狀態請訂閱 `LockedChanged`（或 `ValueChanged`），`Snapped` 僅用於同步音效或觸覺回饋——在減少動態效果模式下 `Snapped` 會隨狀態切換立即觸發。
- 當設定被工作區原則鎖定時，優先使用 `IsReadOnly` 而非 `IsEnabled="False"`，讓使用者仍能聚焦並檢視原因。

## API 參考

<!-- api: PadlockToggle -->

事件參數：

| 型別 | 屬性 |
|---|---|
| `PadlockToggleChangedEventArgs` | `OldValue`（`bool`）、`NewValue`（`bool`）、`IsLocked`（`bool`） |
| `PadlockToggleSnapEventArgs` | `IsLocked`（`bool`） |

## 無障礙

- 暴露在地化控制項型別為 `"switch"` 的按鈕自動化對等節點，並實作 `IToggleProvider`（鎖定為 `On`，解鎖為 `Off`）。
- 無障礙名稱取自 `Label`，未設定時退回至 `LockedLabel`（"Private"），螢幕閱讀器會朗讀為 "Private, switch, on/off"；說明文字回傳目前狀態的描述文案。
- 每次使用者切換都會透過隱藏的禮貌型即時區域朗讀新標籤與說明。
- 鍵盤聚焦時在掛鎖外圍繪製圓角焦點環，並提亮髮絲紋鎖面上的光帶。
- 狀態從不只依賴顏色：鎖梁會明顯彈起並旋轉 148°，底部文案也會在兩種狀態詞之間捲動切換。

### 鍵盤

| 按鍵 | 操作 |
|---|---|
| `Tab` | 移入或移出掛鎖焦點 |
| `Space` | 按住時壓下掛鎖，放開時切換狀態（唯讀時晃動提示） |
| `Enter` | 立即切換狀態（唯讀時晃動提示） |
| `↓` | 上鎖 |
| `↑` | 解鎖 |

## 動態效果

- 單一 240 Hz 子步彈簧迴圈驅動所有物理部件。上鎖時鎖梁先在鎖孔上方旋回 18° 以內對齊，再猛然落入鎖槽；撞擊帶動鋼體下沉壓縮與點頭、將鎖孔點亮至超調、向外擴散強調色衝擊環、在髮絲紋表面掃過斜向高光，並將狀態文案向下捲入。
- 解鎖時彈簧將鎖梁向上頂至套環並輕微回彈，隨後繞長臂旋開至 148°，鎖體輕震，文案向上捲出。
- 垂直指標拖曳直接牽引鎖梁：下壓敞開的鎖梁會先帶動旋轉對齊再觸發落鎖；向上拉動已鎖的鎖梁會在鎖舌處產生橡皮筋張力，越過閾值後彈開，並保留甩動速度。
- 滑鼠或觸控筆懸停時，掛鎖輕微傾斜並讓高光帶沿髮絲紋理跟隨指標。靜止且可見時以 30 fps 執行微弱待機動態（鎖定時鎖孔緩慢呼吸、解鎖時鎖梁輕擺、光帶緩緩游移）；離開檢視或卸載時停止迴圈。

| 變化 | 完整 | 減少 | 關閉 |
|---|---|---|---|
| 鎖梁行程與旋轉 | 兩階段彈簧編排、套環回彈與落底撞擊 | 立即到位 | 立即到位 |
| 鎖體彈跳、壓縮、衝擊環與高光 | 有 | 無 | 無 |
| 懸停傾斜、光帶與待機動態 | 有（靜止時 30 fps） | 無 | 無 |
| 唯讀操作回饋 | 阻尼晃動 | 無 | 無 |
| 文案切換 | 裁切垂直捲動（280 ms） | 立即切換 | 立即切換 |

## 響應式行為

- 掛鎖以鎖體寬度為單位按比例繪製（`Size`，限制在 48–360 px），在窄容器中會自動縮小至不超過可用寬度的 56%，維持鎖梁、套環、鎖孔與陰影比例協調。
- 底部文案字級隨實際鎖體寬度適度縮放，說明文字最寬按 260 px 自動換行。
- 觸控螢幕拖曳同樣可直接推拉鎖梁，而懸停傾斜與光帶跟隨僅對滑鼠與觸控筆生效。

## 相關元件

- `Switch`：用於密集表單與清單中的日常開關設定。
- `ArmingSwitch`：用於需要掀蓋、撥桿與按住三步儀式的高風險操作。
- `SlideToConfirm`：用於例行操作前的水平滑動確認。

| 元件 | 適用情境 |
|---|---|
| `PadlockToggle` | 需要突出觸感與儀式感的可逆隱私或鎖定開關 |
| `Switch` | 列內切換一般設定項 |
| `ArmingSwitch` | 需要多步阻力的不可逆高危操作 |
