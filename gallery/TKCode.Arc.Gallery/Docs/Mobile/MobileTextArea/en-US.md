---
title: Mobile text area
summary: A multiline touch-first text box with wrapping text, optional clear button, character counter and the long-press edit menu.
---

<Demo name="Basic" />

## When to use

`TextArea` is a multiline text input for mobile forms: bios, comments, notes and feedback.

- **Multi-sentence answers**: wraps text automatically and opens the platform's multiline soft keyboard.
- **Bounded inputs**: enable `ShowCounter="True"` with `MaxLength` to show remaining length inline.
- **Controlled growth**: use inherited `MinLines` (3 by default) and `MaxLines` so the box grows naturally and then scrolls inside.

The live demo runs inside a phone frame, a desktop simulation; real-device soft keyboard behavior has not been verified here.

## When not to use

- **Single-line fields** (names, emails, passwords): use `TextField`.
- **Search queries**: use `Searchbar`.

## Usage

`TextArea` derives from Avalonia's `TextBox` with `AcceptsReturn="True"`, `TextWrapping="Wrap"`, `MinLines="3"` and multiline `TextInputOptions` enabled by default.

```xml
<arcm:TextArea xmlns="https://github.com/avaloniaui"
               xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               PlaceholderText="Tell people a little about yourself"
               MinLines="3"
               MaxLines="6"
               ShowCounter="True"
               MaxLength="140" />
```

### Edit menu and iOS integration

Like `TextField`, `TextArea` uses `TextEditMenu` as its `ContextFlyout` for Cut, Copy, Paste and Select All on long press. In an iOS app that references `TKCode.Arc.Mobile.iOS` and derives from `ArcAppDelegate<App>`, long press automatically uses the native iOS 16+ system edit menu without the "Allow Paste" prompt.

### Tokens

`TextAreaToken` (identity `MobileTextArea`) holds `ContentPadding` (12 by 10), `BorderWidth` (1), `GlyphExtent` (18) and `DisabledOpacity` (0.5). Colors, corners and typography come from the ArcDesign tokens.

## API reference

<!-- api: MobileTextArea -->

## Accessibility

Always pair `TextArea` with a visible label above it rather than relying on `PlaceholderText` alone. The counter turns to the danger color when `Text` reaches `MaxLength`.

## Motion

The border changes color on the fast curve when focus enters or leaves. When `ShowClearButton` is on, the clear button pops in from scale 0.6 (`PresenceHost`) and fades out faster on exit. Under reduced motion both switch at once.

## Responsive behavior

- `TextArea` has no breakpoint. It fills its container width and wraps text cleanly without horizontal scrolling.
- `MinLines` and `MaxLines` scale with the active `FontSize`, adapting naturally to larger text sizes.
- Place inside a scrollable `Page` or `ModalPage` with `AvoidKeyboard="True"` so the caret stays visible above the soft keyboard.
- Set `MaxLines` on long forms so one field does not push submit actions off screen.

## Related

- `MobileTextField`: single-line mobile text input.
- `MobileModalPage`: full-screen or sheet modal for compose flows.
- `MobilePage`: handles soft-keyboard avoidance for forms.
