---
title: QR code
summary: "Generate and render scannable ISO/IEC 18004 QR codes with zero external dependencies: square, rounded or dot modules, finder styling, safe center icon excavation, status overlays, payload builders and SVG export."
---

<Demo name="Preview" />

## When to use

- Sign-in handoff, device pairing, Wi-Fi onboarding, two-factor authentication (`otpauth://`), payment links or check-in passes that a phone camera scans directly from the screen.
- Desktop or mobile apps that need offline, zero-dependency, NativeAOT-safe QR generation and vector SVG or bitmap export.
- Session codes that expire, refresh or confirm once scanned, using built-in localized status overlays.

## When not to use

- Long-form text or copyable tokens that users paste on the same device: use `CopyButton` or `CodeBlock`.
- General brand images or illustrations: use `ArcImage` or `Avatar`.
- Links that users click directly inside the app rather than scanning with another device: use a `Button` or inline link.

## Usage

Add the standalone `TKCode.Arc.QrCode` package and register it in `UseArc`. It depends only on `TKCode.Arc.Core`, so it works in both desktop (`UseArcControls()`) and mobile (`UseArcMobile()`) applications:

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcQrCode());
```

Bind `Value` to any text or URI. The built-in ISO/IEC 18004 Model 2 encoder supports versions 1–40, optimizes Numeric, Alphanumeric and UTF-8 Byte segments automatically, and boosts error correction whenever the smallest fitting version has spare capacity:

```xml
<arc:QrCode Value="https://docs.tkcode.si"
            AccessibleLabel="TKCode.Arc documentation link" />
```

### Sizes and variants

`Size` chooses between `Small` (128 px), `Medium` (180 px, the default) and `Large` (240 px); compact density tightens them to 104, 144 and 196 px. Setting an explicit `Width` and `Height` overrides the preset. `Variant="Bordered"` (default) frames the code in an Arc card with resting shadow and theme-aware corners; `Variant="Borderless"` draws only the symbol and its quiet zone.

<Demo name="SizesAndVariants" />

### Shapes and color schemes

`ModuleShape` switches data modules between `Square` (default, pixel-snapped horizontal runs for crisp high-DPI output), `Rounded` and `Dots`. `FinderShape` customizes the three corner eyes independently (`Auto`, `Square`, `Rounded` or `Circle`), and `FinderBrush` highlights them with any brush such as `{arc:ArcDesignTokenResource Accent}`.

By default `ColorScheme="Scannable"` keeps dark modules on a high-contrast light surface in both light and dark themes so every camera and hardware scanner reads the code reliably. Switch to `ColorScheme="Adaptive"` when you want the modules and surface to follow the active theme's `Foreground` and `Surface` tokens.

<Demo name="ShapesAndStyling" />

### Centered icon

Set `IconSource` to load a logo image asynchronously through `ArcImage`, or supply arbitrary XAML (such as an `ArcGlyph`) through `CenterContent` and `CenterContentTemplate`. When an icon is present and `BoostErrorCorrection` is `True` (default), `QrCode` automatically upgrades the error correction floor to `High` (30%) and excavates whole modules behind the centered badge without touching finder, timing or format patterns.

<Demo name="CenterIcon" />

### Status overlays

`Status` covers the full lifecycle of a session QR code: `Active` (default), `Loading` (animated `ArcSpinner`), `Expired` (warning glyph and refresh button), `Scanned` (drawn checkmark) and `Error` (also entered automatically when `Value` exceeds the configured `MaxVersion` capacity). Clicking the built-in refresh button raises `Refreshed` and runs `RefreshCommand` with `RefreshCommandParameter`. Set `StatusContent` and `StatusContentTemplate` to replace the built-in overlay.

<Demo name="StatusOverlays" />

### Structured payloads and SVG export

The pure .NET `TKCode.Arc.Qr` namespace provides `QrEncoder`, `QrMatrix`, `QrSvgExporter` and `QrPayload` helpers (`WiFi`, `Totp`, `MailTo`, `Phone`, `Sms`, `Geo`, `VCard`) with no UI dependency. On the control itself, call `ToSvg()`, `RenderToBitmap(pixelSize)` or `CopyValueAsync()`.

<Demo name="Payloads" />

```csharp
using TKCode.Arc.Qr;

string wifi = QrPayload.WiFi("Studio-5G", "arc-2026-guest");
QrMatrix matrix = QrEncoder.Encode(wifi, QrErrorCorrectionLevel.High);
string svg = matrix.ToSvg(new QrSvgOptions { ModuleShape = QrModuleShape.Rounded });
```

## API reference

<!-- api: QrCode -->

## Accessibility

- **Privacy-preserving accessible name**: `QrCode` exposes the `Image` automation control type and announces the localized "QR code" label plus its current status (`Loading`, `Expired`, `Scanned`, `Error`). It intentionally never exposes `Value` verbatim so 2FA secrets or session tokens are not spoken aloud; set `AccessibleLabel` to describe what the code represents.
- **Keyboard refresh**: In `Active` state the control does not take tab focus. When `Expired` or `Error` shows the built-in refresh button, the button joins the tab order with a keyboard focus ring and activates on Enter or Space.
- **Reduce transparency**: With `ReduceTransparency` enabled, the translucent overlay scrim switches to an opaque surface.

## Motion

- Status overlays fade in over 180 ms and softly dim the underlying symbol; the `Loading` overlay animates `ArcSpinner` and the `Scanned` overlay draws a checkmark stroke.
- Under reduced motion, overlays fade quickly over 100 ms without canvas blur or stroke animation. With motion off, status changes switch immediately.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Status overlay transition | 180 ms opacity fade with subtle symbol dim | 100 ms opacity fade | Immediate |
| `Scanned` confirmation check | Drawn checkmark stroke | Static checkmark | Static checkmark |

## Responsive behavior

- `QrCode` stays square at its `Size` preset (`Small` 128 px, `Medium` 180 px, `Large` 240 px; compact density tightens them to 104, 144 and 196 px), or fits inside any explicit `Width` and `Height` while keeping a 1:1 module grid.
- On high-DPI screens, `Square` modules snap to physical device pixels so crisp edges stay scannable at small sizes without hairline seams.

## Related

| Component | Choose it when |
|---|---|
| `CopyButton` | Users copy a token, code or URL on the same device instead of scanning from another screen |
| `CodeBlock` | You want to show a readable secret, command or multi-line snippet with syntax highlighting and copy |
| `ArcImage` | You are displaying a regular bitmap, photo or illustration rather than generating a scannable QR symbol |
| `Button` | Users click or tap a link directly inside the app |
