---
title: 二维码
summary: "零外部依赖的 ISO/IEC 18004 二维码生成与展示控件：支持方块、圆角与圆点模块、定位角定制、中心图标安全挖空、状态遮罩、常用 Payload 构造与 SVG 导出。"
source-hash: 4fad71a1fc0b
---

<Demo name="Preview" />

## 何时使用

- 扫码登录、设备配对、Wi-Fi 配网、双因素认证（`otpauth://`）、收款链接或核销凭证等需要手机直接扫描屏幕的场景。
- 桌面端或移动端应用需要离线、零第三方依赖、NativeAOT 安全的二维码生成，以及矢量 SVG 或高清位图导出。
- 二维码具有过期、刷新、加载中或已扫描等生命周期状态，希望开箱即用带本地化文案的遮罩交互。

## 何时不用

- 用户就在当前设备上复制粘贴的文本或令牌：使用 `CopyButton` 或 `CodeBlock`。
- 普通品牌图片或装饰插图：使用 `ArcImage` 或 `Avatar`。
- 用户直接在当前应用内点击跳转的链接：使用 `Button` 或行内链接。

## 用法

安装独立包 `TKCode.Arc.QrCode` 并在 `UseArc` 中注册。该包仅依赖 `TKCode.Arc.Core`，桌面端（`UseArcControls()`）与移动端（`UseArcMobile()`）均可直接使用：

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcQrCode());
```

将 `Value` 绑定到任意文本或 URI。内置的 ISO/IEC 18004 Model 2 编码器支持 Version 1–40，自动在数字、字母数字与 UTF-8 字节模式间做最优分段，并在最小适用版本有剩余容量时自动提升纠错等级：

```xml
<arc:QrCode Value="https://docs.tkcode.si"
            AccessibleLabel="TKCode.Arc documentation link" />
```

### 尺寸与变体

`Size` 提供 `Small`（128 px）、`Medium`（180 px，默认）和 `Large`（240 px）三档预设；开启紧凑密度后会自动收紧至 104、144 和 196 px。显式设置 `Width` 和 `Height` 会覆盖预设尺寸。`Variant="Bordered"`（默认）为二维码包裹带阴影和主题圆角的 Arc 卡片；`Variant="Borderless"` 仅绘制码区与静区。

<Demo name="SizesAndVariants" />

### 模块形状与配色方案

`ModuleShape` 支持 `Square`（默认，按设备像素对齐并合并行路径，高 DPI 下无发丝白缝）、`Rounded` 和 `Dots`。`FinderShape` 可独立配置三个定位角的样式（`Auto`、`Square`、`Rounded` 或 `Circle`），`FinderBrush` 可为其单独着色（例如 `{arc:ArcDesignTokenResource Accent}`）。

默认 `ColorScheme="Scannable"` 在浅色与深色主题下都保持高对比度「深码浅底」，确保各类手机与扫码枪稳定识别；如需跟随当前主题的 `Foreground` 和 `Surface` 令牌（深色下反色），可切换为 `ColorScheme="Adaptive"`。

<Demo name="ShapesAndStyling" />

### 中心图标

设置 `IconSource` 可通过 `ArcImage` 异步加载 Logo 图片，或通过 `CenterContent` 与 `CenterContentTemplate` 放入任意 XAML 内容（例如 `ArcGlyph`）。当存在中心图标且 `BoostErrorCorrection` 为 `True`（默认）时，`QrCode` 会自动将纠错下限提升至 `High`（30%），并按完整模块网格挖空图标下方的数据区，绝不破坏定位角、时序或格式区。

<Demo name="CenterIcon" />

### 状态遮罩

`Status` 覆盖会话二维码的完整生命周期：`Active`（默认）、`Loading`（旋转 `ArcSpinner`）、`Expired`（过期提示与刷新按钮）、`Scanned`（描边勾选动画）以及 `Error`（当 `Value` 超出 `MaxVersion` 容量时也会自动进入此状态）。点击内置刷新按钮会触发 `Refreshed` 事件并执行 `RefreshCommand`（携带 `RefreshCommandParameter`）；设置 `StatusContent` 与 `StatusContentTemplate` 可完全替换默认遮罩。

<Demo name="StatusOverlays" />

### 常用 Payload 与 SVG 导出

纯 .NET 命名空间 `TKCode.Arc.Qr` 提供零 UI 依赖的 `QrEncoder`、`QrMatrix`、`QrSvgExporter` 以及 `QrPayload` 构造辅助（`WiFi`、`Totp`、`MailTo`、`Phone`、`Sms`、`Geo`、`VCard`）。在控件实例上可直接调用 `ToSvg()`、`RenderToBitmap(pixelSize)` 或 `CopyValueAsync()`。

<Demo name="Payloads" />

```csharp
using TKCode.Arc.Qr;

string wifi = QrPayload.WiFi("Studio-5G", "arc-2026-guest");
QrMatrix matrix = QrEncoder.Encode(wifi, QrErrorCorrectionLevel.High);
string svg = matrix.ToSvg(new QrSvgOptions { ModuleShape = QrModuleShape.Rounded });
```

## API 参考

<!-- api: QrCode -->

## 无障碍

- **保护隐私的无障碍名称**：`QrCode` 暴露为 `Image` 自动化类型，默认播报本地化的“二维码”与当前状态（生成中、已过期、已扫描、错误），**绝不**将 `Value` 原文读给屏幕阅读器，避免泄露 2FA 密钥或登录令牌；可通过 `AccessibleLabel` 提供业务语义描述。
- **键盘刷新**：`Active` 状态下不占用 Tab 焦点；在 `Expired` 或 `Error` 态显示刷新按钮时，按钮进入 Tab 顺序并带有键盘焦点环，支持 Enter / Space 触发。
- **降低透明度**：开启 `ReduceTransparency` 时，半透明状态遮罩会自动切换为不透明表面。

## 动效

- 状态遮罩在 180 ms 内淡入，同时柔和压暗底层二维码；`Loading` 态运行 `ArcSpinner`，`Scanned` 态以描边动画绘制确认勾选。
- 减弱动效模式下，遮罩在 100 ms 内快速淡入，不启用画布模糊与描边动画；关闭动效时直接切换状态。

| 变化 | 完整 | 减弱 | 关闭 |
|---|---|---|---|
| 状态遮罩切换 | 180 ms 不透明度淡入并柔和压暗码区 | 100 ms 不透明度淡入 | 立即切换 |
| `Scanned` 确认勾选 | 描边绘制动画 | 静态勾选 | 静态勾选 |

## 响应式

- `QrCode` 默认按 `Size` 预设保持正方形（`Small` 128 px、`Medium` 180 px、`Large` 240 px；紧凑密度下收紧为 104、144 和 196 px），也可显式设置 `Width` 和 `Height`，内部码区始终保持 1:1 网格比例。
- 在高 DPI 屏幕上，`Square` 模块按物理设备像素对齐，小尺寸下边缘依然锐利清晰、无发丝白缝，确保稳定扫码。

## 相关组件

| 组件 | 适用场景 |
|---|---|
| `CopyButton` | 用户在同一台设备上复制令牌、验证码或链接，而不是用另一台设备扫码 |
| `CodeBlock` | 需要展示可读密钥、命令或带语法高亮与复制按钮的多行代码片段 |
| `ArcImage` | 展示普通图片、照片或插图，而非实时生成的二维码 |
| `Button` | 用户直接在当前应用内点击跳转链接 |
