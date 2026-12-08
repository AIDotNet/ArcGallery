---
title: Server rack
summary: 以髮絲紋金屬 1U 和 2U 伺服器機架呈現的基礎設施狀態檢視，活動指示燈隨即時負載閃爍。點擊或向下拖曳任意裝置，即可沿伸縮導軌滑出抽屜，在頂蓋顯示器上檢視即時 CPU、記憶體與網路迷你折線圖。
source-hash: eb956ffe0e3d
---

<Demo name="Preview" />

## 何時使用

`ServerRack` 以實體機架形式展示伺服器、交換器與儲存櫃，適合維運人員依槽位與 U 高度一眼辨識異常主機。每顆活動指示燈隨即時負載閃爍，2U 伺服器六邊形網罩後的風扇隨負載旋轉，異常裝置以琥珀色脈動提示。

- **基礎設施監控面板**：資料中心、家庭實驗室、邊緣站點或本地機房等需要實體機架配置的場景。
- **故障排查檢視**：像抽屜一樣拉出主機檢視即時 CPU、記憶體、網路趨勢，並原地重啟裝置。
- **產品展示頁**：監控、託管或裸金屬產品頁中需要真實硬體觸感的互動展示。

## 何時不用

- **大規模主機叢集**：數十上百台主機請使用資料表格；機架最適合展示 4 到 12 台裝置。
- **單一指標**：不需要實體機架配置時，請使用 `MetricCard` 或 `Sparkline`。
- **無實體槽位的雲端執行個體**：使用附帶狀態徽章的一般清單即可。

## 用法

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:ServerRack Title="Rack A2" Location="Amsterdam, hall 1">
        <arc:ServerRackUnit Id="edge-sw" Name="edge-sw" Role="Top of rack switch" Kind="Switch" Load="0.30" Network="22" />
        <arc:ServerRackUnit Id="app-1" Name="app-1" Role="Checkout API" Load="0.52" Memory="0.61" Network="1.8" UptimeDays="12" />
        <arc:ServerRackUnit Id="app-2" Name="app-2" Role="Checkout API" Load="0.49" Memory="0.58" Network="1.7" Status="Error" Issue="Health check failing, 5xx rate at 22%" />
        <arc:ServerRackUnit Id="pg-1" Name="pg-1" Role="Postgres primary" Size="2" Load="0.66" Memory="0.80" Network="3.2" />
        <arc:ServerRackUnit Id="backup" Name="backup" Role="Backup storage" Kind="Storage" Size="2" Load="0.12" />
    </arc:ServerRack>
</UserControl>
```

`ServerRack` 位於 Special 套件中；請在 `UseArcControls()` 旁邊以 `UseArcSpecial()`（或 `UseArcSpecial(s => s.UseServerRack())`）註冊。未提供裝置清單時，預設顯示包含 8 台裝置的範例機架，其中 `api-03` 處於故障狀態。

### 自訂機架配置

自由組合 1U 與 2U 裝置（`Size`），將 `Kind` 設為 `Server`、`Switch` 或 `Storage`，並把 `PowerCycleRequested` 與 `UnitStatusChanged` 接入你的重啟與事件 API。

<Demo name="CustomRack" />

### 最佳實踐

**建議**

- 主機名稱盡量簡短（約十個字元以內），將職責說明放在 `Role` 中。
- 將具體故障原因寫在 `Issue` 中：`Status` 為 `Error` 時會顯示在頂蓋螢幕上。
- 將 `PowerCycleRequested` 接到真實重啟 API，並在 `UnitStatusChanged` 回報 `Healthy` 時清除故障狀態。

**避免**

- 在單一機架中放入數十台裝置：維持在 4 到 12 台以確保面板細節清晰。
- 僅靠顏色表達狀態：請為 `Status="Error"` 搭配明確的 `Issue` 文字。

## API 參考

<!-- api: ServerRack -->

<!-- api: ServerRackUnit -->

<!-- api: ServerRackUnitKind -->

<!-- api: ServerRackUnitStatus -->

## 無障礙

- 整個機架是一個具名群組（`Label`，預設取 `Title`）。每台裝置、面板電源鍵以及展開後的頂蓋重啟按鈕皆參與 Tab 焦點順序。
- 上／下方向鍵在裝置間移動，Home／End 跳至頂部或底部裝置，Enter／Space 拉出或收回裝置、觸發電源鍵，Escape 收回目前展開的抽屜並將焦點還給該裝置。
- 鍵盤聚焦時顯示 Arc 統一焦點環並將聚焦裝置輕微抬出機架；滑鼠點擊不繪製焦點環。
- 故障觸發、重啟與恢復皆透過禮貌即時區域播報，並附帶最新健康裝置統計。

## 動效

- 單一影格迴圈統一驅動全部彈簧、動態高光、指示燈閃爍、風扇旋轉與捲動迷你圖。
- 抽屜採用附帶硬止擋的彈簧：略微越過限位後以速度撞擊止擋並回彈，導軌卡榫閃白光，整個機架隨之產生輕微晃動與下沉緩衝。
- 拖曳與指標 1:1 跟隨，超出止擋後附帶橡皮筋阻尼，放手時依甩動速度決定展開或收回並無縫承接速度。
- 電源重啟依序執行熄燈、風扇滑行停轉、錯峰全燈自檢、啟動閃爍，恢復上線時觸發健康燈擴散光環、面板斜向掃光、整座機架綠色波浪以及頂部狀態膠囊彈跳。

| 變化 | Full | Reduced | Off |
|---|---|---|---|
| 抽屜展開／收回 | 硬止擋彈簧、伸縮導軌、手轉螺絲與機架微晃 | 短促透明度淡入淡出 | 立即到位 |
| 指示燈與風扇 | 隨負載泊松閃爍與風扇旋轉 | 燈光常亮，風扇靜止 | 燈光常亮，風扇靜止 |
| 迷你折線圖 | 連續平滑捲動與錯峰繪製顯現 | 直接顯示；數值仍會更新 | 直接顯示 |
| 電源重啟 | 完整關機、自檢、啟動與恢復慶祝動效 | 執行重啟流程，省略裝飾位移 | 完整完成狀態切換 |

## 響應式行為

- 裝置高度、掛耳寬度、頂蓋深度、機框厚度與螺絲尺寸隨容器寬度平滑縮放，最寬至 640 px。
- 寬度低於 480 px 時，1U 副標題隱藏、內邊距收緊、讀數框變窄、交換器連接埠自動裁切為兩列；低於 380 px 時隱藏 1U 散熱槽以讓位給標籤。
- 舞台區域對上下邊緣做裁切漸隱，拉出底部裝置觸發鏡頭上移時絕不抖動周圍頁面配置。

## 相關元件

- 不需要實體機架配置時，`MetricCard` 與 `Sparkline` 適合展示單一指標或趨勢。
