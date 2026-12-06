---
title: 啟動畫面
summary: 跨平台的視窗內首屏啟動遮罩，支援品牌內容、即時狀態文案、進度指示、最短顯示時間與可設定的進出場轉場動畫。
source-hash: 447c7dbe8827
---

<Demo name="Preview" />

## 何時使用

將 `SplashScreen` 放在應用程式根檢視最上層，在初始化期間呈現品牌識別與啟動進度，避免獨立啟動視窗在桌面切換閃爍以及 Wayland、行動裝置與瀏覽器平台的限制。

- **可設定動效與轉場時間**：支援 `Fade`、`ScaleFade`、`SlideUp`、`None`，並可自訂 `EnterDuration`、`ExitDuration`、`MinimumDuration` 與 `AutoCloseAfter`。
- **任務驅動關閉**：可透過 `DismissWhenAsync(task)` 等待非同步啟動任務完成，或雙向繫結 `IsOpen` 並即時更新 `StatusText` 與 `Progress`（0–100）。

## 何時不用

- **僅在已開啟的頁面內載入某張卡片或局部區域**：使用 `Skeleton` 或 `ProgressRing`。
- **工作階段中途需要使用者確認或決策的模態遮罩**：使用 `Dialog`。

## 用法

將 `SplashScreen` 置於根容器頂層，在初始化完成後關閉它。

```xml
<Grid>
    <Border Padding="24">
        <TextBlock Text="主工作區" />
    </Border>
    <arc:SplashScreen IsOpen="{Binding IsStarting}"
                      Title="Arc Studio"
                      Subtitle="設計工作區"
                      StatusText="{Binding StartupStatus}"
                      Progress="{Binding StartupProgress}"
                      MinimumDuration="0:0:0.6"
                      ExitTransition="ScaleFade"
                      ExitDuration="0:0:0.32">
        <arc:ArcGlyph Data="{x:Static arc:ArcIcons.Sparkles}" Size="32" />
    </arc:SplashScreen>
</Grid>
```

## API 參考

<!-- api: SplashScreen -->

## 無障礙

- 預設 `BlocksInput="True"`，開啟期間防止誤觸底層尚未就緒的控制項。
- 進入關閉階段時立即釋放命中測試，讓顯示出的主介面能第一時間回應互動。

## 動效

- 支援 `None`、`Fade`、`ScaleFade` 與 `SlideUp`，可自訂 `EnterDuration` 與 `ExitDuration`。
- 在 `ArcMotionLevel.Reduced` 下將縮放與位移降級為短淡入淡出，在 `Off` 下即時顯示與隱藏。

## 響應式表現

- 在桌面、行動裝置與瀏覽器檢視區下皆自動填滿宿主容器，核心品牌欄於 `MaxContentWidth` 內置中，`Footer` 固定貼底。

## 相關元件

- `Progress` 與 `ProgressRing`：用於頁面內嵌進度指示。
- `Skeleton`：用於頁面已顯示時的局部資料載入佔位。
