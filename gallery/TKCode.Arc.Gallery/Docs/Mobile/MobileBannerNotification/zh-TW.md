---
title: 行動端頂部通知橫幅
summary: 懸浮於頂部安全區下方的應用內通知橫幅，支援內嵌操作按鈕、自動倒數關閉與上滑關閉。
source-hash: 898704c85654
---

<Demo name="Basic" />

## 何時使用

`BannerNotification` 在螢幕頂部推播非阻塞式應用內通知（新訊息到達、同步成功、弱網警告或可重試錯誤），不中斷使用者目前操作。

- **自動避讓頂部安全區**：放進 `Page.Overlay` 後會自動依據 `Page.InheritedSafeArea.Top` 下移至 iOS 動態島/瀏海或 Android 狀態列下方。
- **語意觸覺與上滑關閉**：按語意自動匹配圖示與觸覺提示（`Success` / `Warning` / `Error` / `Light`），拖曳時暫停倒數，上滑即可流暢關閉。

即時範例在手機外框中執行，由滑鼠模擬驅動；Android 與 iOS 實機上的瀏海間距與震動效果尚未在此驗證。

## 何時不用

- **底部輕量狀態回饋**：使用 `Toast`。
- **需要使用者明確確認的阻塞決策**：使用 `Dialog`。

## 用法

將 `BannerNotification` 置於 `Page.Overlay`，可透過繫結 `Title`、`Message`、`Tone` 與 `IsOpen` 展示，或在程式碼中呼叫 `Show(...)`。設定 `ActionText`（搭配 `ActionInvoked` 或 `ActionCommand`）即可新增內嵌操作按鈕；將 `Duration` 設為 `0:0:0` 可停用自動消失。

```xml
<arcm:BannerNotification xmlns="https://github.com/avaloniaui"
                         xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                         Title="Changes saved"
                         Message="Synced across all devices."
                         Tone="Success" />
```

### 語意色調與觸覺回饋

`BannerTone` 支援 `Neutral`、`Info`、`Success`、`Warning` 與 `Danger`。當未自訂 `Icon` 時，非中性色調會自動顯示對應 Lucide 圖示與淺色底徽章，並透過 `Haptics` 觸發對應觸覺回饋。

### Token

`BannerNotificationToken` 保存 `TopGap`（8）、`HorizontalInset`（12）、`MaxWidth`（440）、`CardRadius`（14）與 `IconSize`（18）。抬升表面色、語意徽章著色、浮動陰影與字體均來自 ArcDesign Token。

## API 參考

<!-- api: MobileBannerNotification -->

## 無障礙

關閉狀態下停用命中測試，不會遮擋底部導覽列與頁面內容；內嵌操作按鈕沿用 `MobileButton`，保持 44 px 最小觸控高度。

## 動效

橫幅以 `Springs.Snappy` 彈入、`Springs.Smooth` 退出，垂直拖曳一比一跟手並在下拉超界時提供 `RubberBand` 阻尼，觸控拖曳期間暫停倒數。減弱動效時直接顯隱。

## 響應式

- `BannerNotification` 沒有斷點：手機端按 `HorizontalInset` 邊距鋪滿寬度，平板與橫向螢幕上限制最大寬度為 `MaxWidth`（440 px）。
- 頂部與左右安全區邊距均自動從 `Page` 繼承。

## 相關元件

- `MobileToast`：停靠在螢幕底部的輕量提示列。
- `MobileDialog`：置中阻塞式確認對話方塊。
- `MobilePage`：在 `Overlay` 槽中承載橫幅並提供安全區資訊。
