---
title: 全螢幕面板
summary: 將任意面板、圖表、編輯器或頁面局部放大至內容區、整個視窗或系統全螢幕，且不重建視覺內容、不遺失狀態。
source-hash: 6070096968e9
---

<Demo name="Preview" />

## 何時使用

當使用者需要將儀表板卡片、圖表、資料表、編輯器或預覽面板單獨放大檢視，並在結束後無縫返回原佈局時，使用 `FullScreenPanel` 包裹該區域。

- **完整保留狀態**：展開時僅將舞台節點暫時移至覆蓋層而不重新建立，資料繫結、捲動位置與互動狀態皆完整保留。
- **三種全螢幕範圍**：支援 `Content`（標題列下方或最近的 `ArcOverlayHost` 內）、`Window`（填滿整個視窗客戶區）與 `System`（同步進入系統 `WindowState.FullScreen`）。

## 何時不用

- **顯示獨立的模態任務或確認對話框**：使用 `Dialog` 或 `Drawer`。
- **僅在標題列切換整個視窗全螢幕**：使用 `TitleBar.ShowFullScreenButton="True"` 或 `ArcWindow.ToggleFullScreen()`。

## 用法

雙向繫結 `IsFullScreen`，或呼叫 `ToggleFullScreen()` / `ToggleFullScreenCommand`。預設按 Escape 離開全螢幕（`ExitOnEscape="True"`）。

```xml
<arc:FullScreenPanel IsFullScreen="{Binding IsExpanded}" Mode="Content">
    <Border Padding="16">
        <TextBlock Text="展開的儀表板檢視" />
    </Border>
</arc:FullScreenPanel>
```

## API 參考

<!-- api: FullScreenPanel -->

## 無障礙

- 當 `ExitOnEscape="True"` 且內部浮層或編輯器未先消費該按鍵時，按 Escape 可安全離開全螢幕。
- 舞台移入與移出覆蓋層期間會保留面板內部的鍵盤焦點。

## 動效

- 展開與還原透過無重建的舞台遷移即時完成，避免佈局閃爍，在所有 `ArcMotionLevel` 下表現一致。

## 響應式表現

- 展開期間覆蓋層宿主會隨視窗尺寸變化即時貼合目標層邊界。
- 還原前原位置保留等尺寸佔位，避免周圍佈局跳動。

## 相關元件

- `ArcWindow` 與 `TitleBar`（`ShowFullScreenButton`）：用於整個視窗全螢幕切換。
- `ArcOverlayHost`：用於限定應用程式內浮層與 `Content` 模式局部全螢幕的掛載範圍。
