---
title: 行動端模態頁
summary: 從底部升起的全螢幕或卡片式模態頁，內建安全區繼承、軟鍵盤避讓、下拉關閉與系統返回攔截。
source-hash: 5a1d6b01cc57
---

<Demo name="Basic" />

## 何時使用

`ModalPage` 在目前 `Page` 上方呈現獨立任務流程，無需壓入主 `NavigationStack`。

- **撰寫與編輯流程**：寫訊息、新增行程、編輯個人資料表單。
- **需要明確「取消／儲存」的聚焦任務**：當底部 `Sheet` 的高度不足以容納完整表單時。

即時範例在手機外框中執行，屬於桌面模擬；實機軟鍵盤動畫時序與安全區過渡尚未在此驗證。

## 何時不用

- **輕量選擇或簡短確認**：請使用 `Sheet`、`ActionSheet` 或 `Dialog`。
- **層級鑽取瀏覽**：請壓入 `NavigationStack`。

## 用法

將 `ModalPage` 放進 `Page.Overlay`，透過雙向繫結的 `IsOpen` 控制開關。可在 `Header` 放 `Navbar`、在 `Footer` 放底部操作列，長表單開啟 `IsScrollable="True"`。

```xml
<arcm:Page xmlns="https://github.com/avaloniaui"
           xmlns:x="https://github.com/winfx/2006/xaml"
           xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile">
    <arcm:Page.Overlay>
        <arcm:ModalPage Presentation="Sheet" IsScrollable="True">
            <arcm:ModalPage.Header>
                <arcm:Navbar Title="New note" />
            </arcm:ModalPage.Header>
            <StackPanel Spacing="12" Margin="16">
                <arcm:TextField PlaceholderText="Title" />
                <arcm:TextArea PlaceholderText="Write something..." />
            </StackPanel>
        </arcm:ModalPage>
    </arcm:Page.Overlay>
</arcm:Page>
```

### 展示形態與關閉方式

- **`Sheet`（預設）**：近全螢幕圓角卡片並帶頂部把手；`IsDismissible` 為 true 時，下拉把手或頂列、點擊頂部遮罩、按 Esc 或觸發 Android 系統返回鍵均可關閉。
- **`FullScreen`**：貼邊鋪滿整螢幕，不顯示把手，並在內部自動留出頂部安全區。
- 必填流程可設 `IsDismissible="False"`；開啟期間系統返回仍會被吸收，避免穿透誤把底層 `NavigationStack` 退頁。

### 安全區與軟鍵盤避讓

`ModalPage` 自動讀取 `Page.InheritedSafeArea` 與 `Page.KeyboardInset`。`AvoidKeyboard` 預設為 true，軟鍵盤彈出時會自動抬升底部內距並將聚焦輸入框捲入視野。

### Token

`ModalPageToken` 保存 `ScrimColor`、`SheetTopGap`（16）、`SheetRadius`（頂部圓角 16）、`GrabberWidth`（36）、`GrabberHeight`（4）與 `ContentInset`（0）。表面配色與字體均來自 ArcDesign Token。

## API 參考

<!-- api: MobileModalPage -->

## 無障礙

始終在 `Header` 提供可見的「取消／關閉」按鈕，不要僅依賴下拉手勢。可關閉模態頁支援按 Esc 或 Android 系統返回鍵關閉。

## 動效

面板以平滑彈簧從底部滑入並伴隨遮罩淡入，關閉更快。拖曳把手或頂列一比一跟手（向上越界帶橡皮筋阻尼），放開時將速度交給彈簧決定關閉或回彈。減弱動效時直接跳變開啟與關閉。

## 響應式

- `ModalPage` 沒有斷點，橫豎螢幕均填滿 `Page.Overlay`。
- 自動從宿主 `Page` 繼承安全區（含橫螢幕左右劉海）與軟鍵盤高度。
- 內容含輸入框時建議開啟 `IsScrollable="True"`，確保軟鍵盤彈出時可捲動到達所有欄位。
- 需要充分利用縱向空間（如媒體瀏覽或長編輯頁）時使用 `Presentation="FullScreen"`。

## 相關元件

- `MobileSheet`：適合較短內容的多檔吸附底部面板。
- `MobilePage`：提供安全區與軟鍵盤高度的宿主頁面。
- `MobileNavigationStack`：層級式頁面導覽堆疊。
