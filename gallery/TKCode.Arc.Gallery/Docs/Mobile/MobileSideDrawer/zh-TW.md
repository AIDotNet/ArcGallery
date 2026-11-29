---
title: 行動端側滑抽屜
summary: 從螢幕左側或右側滑出的抽屜面板，自動繼承安全區邊距，支援側滑、點擊遮罩或系統返回關閉。
source-hash: b60528f4b6c8
---

<Demo name="Basic" />

## 何時使用

`SideDrawer` 用於展示覆蓋在目前 `Page` 之上的次級導覽、帳號切換或篩選面板，可從左側或右側邊緣滑出。

- **次級導覽與篩選**：將 3–5 個一級入口放在 `Tabbar`，把工作區切換、資料夾樹或篩選條件放進 `SideDrawer`。
- **平台相容彈層**：置於 `Page.Overlay` 中時自動繼承安全區（頂部狀態列、底部手勢列以及橫向側邊挖孔），並接入 Android 系統返回協調。

即時範例在手機外框中執行，由滑鼠模擬驅動；Android 與 iOS 實機上的側滑手感與系統返回手勢尚未在此驗證。

## 何時不用

- **一級高頻分頁**：優先使用 `Tabbar` 讓核心目的地常駐底部。
- **底部快捷操作或表單流程**：使用 `Sheet`、`ActionSheet` 或 `ModalPage`。

## 用法

將 `SideDrawer` 放進 `Page.Overlay`，透過 `Side` 選擇 `Left`（預設）或 `Right`，按需設定 `Header` / `Footer` 並雙向繫結 `IsOpen`。

```xml
<arcm:SideDrawer xmlns="https://github.com/avaloniaui"
                 xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                 Side="Left"
                 DrawerWidth="280">
    <arcm:SideDrawer.Header>
        <arcm:Navbar Title="Navigation" />
    </arcm:SideDrawer.Header>
    <arcm:ListGroup Header="Views">
        <arcm:ListItem Content="Inbox" ShowChevron="True" />
        <arcm:ListItem Content="Archive" ShowChevron="True" />
    </arcm:ListGroup>
</arcm:SideDrawer>
```

### 關閉方式與系統返回

當 `IsDismissible` 為 true（預設）時，點擊遮罩、向邊緣橫向拖曳（`EnableSwipeToClose`）、按 Escape 或觸發 Android 系統返回均會關閉抽屜。當 `IsDismissible` 為 false 時，開啟態會吸收系統返回事件，防止穿透誤退底層 `NavigationStack` 頁面。

### Token

`SideDrawerToken` 保存 `ScrimColor`、`DefaultWidth`（280）、`MaxWidthRatio`（0.85）與 `ContentInset`（0）。表面色、邊框與浮動陰影均來自 ArcDesign Token。

## API 參考

<!-- api: MobileSideDrawer -->

## 無障礙

`SideDrawer` 支援聚焦並在允許關閉時回應 Escape 鍵；關閉時停用命中測試，避免阻擋底層頁面互動。

## 動效

水平位移由 `MotionValue<double>` 搭配 `Springs.Smooth` 驅動：拖曳一比一跟手，向內過度拉動時套用 `RubberBand` 阻尼，放開按速度投影決定停靠或關閉，遮罩透明度同步聯動。減弱動效時直接切換開關態。

## 響應式

- `SideDrawer` 沒有斷點：`DrawerWidth`（預設 280 px）會自動鉗位至檢視區寬度的 `MaxWidthRatio`（85%），在 360 px 窄螢幕手機上也能留出可點擊的遮罩區域。
- 安全區內邊距會自動套用於頂部、底部以及抽屜貼靠的側邊（左或右），在橫向異形螢幕上完整避讓瀏海與挖孔。

## 相關元件

- `MobileSheet`：支援多檔停靠高度的底部抽屜。
- `MobileModalPage`：全螢幕或卡片式模態流程頁。
- `MobileTabbar`：底部主標籤導覽列。
