---
title: Mobile banner notification
summary: An in-app top notification banner that floats below the top safe area, supports an inline action and dismisses automatically or by swiping up.
---

<Demo name="Basic" />

## When to use

`BannerNotification` delivers transient in-app alerts at the top of the screen—incoming messages, sync confirmations, offline warnings or retryable failures—without interrupting the current task.

- **Safe-area aware**: placed in `Page.Overlay`, it automatically offsets below the iOS Dynamic Island / notch or Android status bar (`Page.InheritedSafeArea.Top`).
- **Tactile & swipeable**: picks a tone-appropriate icon and haptic cue (`Success`, `Warning`, `Error`, `Light`), pauses its auto-dismiss timer while dragged and closes cleanly with an upward swipe.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse; real-device notch spacing and haptics on Android and iOS have not been verified here.

## When not to use

- **Low-key confirmations near the bottom**: use `Toast`.
- **Blocking decisions that require explicit confirmation**: use `Dialog`.

## Usage

Place `BannerNotification` in `Page.Overlay` and trigger it either by setting `Title`, `Message`, `Tone` and `IsOpen="True"` or by calling `Show(...)` in code. Set `ActionText` (plus `ActionInvoked` or `ActionCommand`) to include an inline button, or `Duration="0:0:0"` to keep the banner visible until dismissed.

```xml
<arcm:BannerNotification xmlns="https://github.com/avaloniaui"
                         xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                         Title="Changes saved"
                         Message="Synced across all devices."
                         Tone="Success" />
```

### Tones and haptics

`BannerTone` supports `Neutral`, `Info`, `Success`, `Warning` and `Danger`. When `Icon` is null, non-neutral tones automatically display a matching Lucide glyph in a tinted badge and trigger the corresponding `HapticKind` through `Haptics`.

### Tokens

`BannerNotificationToken` holds `TopGap` (8), `HorizontalInset` (12), `MaxWidth` (440), `CardRadius` (14) and `IconSize` (18). Raised surface, semantic badge tints, floating shadow and typography come from the ArcDesign tokens.

## API reference

<!-- api: MobileBannerNotification -->

## Accessibility

When closed, `BannerNotification` disables hit-testing so the navbar and content underneath remain unobstructed. Inline action buttons use `MobileButton` with a 44 px minimum touch target.

## Motion

The card springs down on `Springs.Snappy` and dismisses smoothly on `Springs.Smooth`, tracking vertical drags 1:1 with `RubberBand` resistance when pulled downward and pausing the countdown while touched. Under reduced motion the banner jumps in and out.

## Responsive behavior

- `BannerNotification` has no breakpoint: it stretches across phone widths with `HorizontalInset` margins and caps its width at `MaxWidth` (440 px) on tablets and landscape screens.
- Safe-area top, left and right insets are inherited automatically from `Page`.

## Related

- `MobileToast`: compact transient message near the bottom of the screen.
- `MobileDialog`: blocking centered alert or confirmation modal.
- `MobilePage`: hosts `BannerNotification` in its `Overlay` slot and supplies safe-area insets.
