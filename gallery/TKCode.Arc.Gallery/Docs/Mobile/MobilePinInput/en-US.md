---
title: Mobile PIN input
summary: A row of touch-sized code cells backed by a single input for SMS verification codes and PINs, with paste filtering and haptics.
---

<Demo name="Basic" />

## When to use

`PinInput` collects short fixed-length verification codes, one-time passwords (OTP) or numeric PINs.

- **SMS auto-fill and full-code paste**: all cells share a single hidden `TextField`, so iOS and Android soft keyboards, SMS auto-fill suggestions and pasting `"482-916"` populate every cell cleanly without focus jumping.
- **Passcode masking**: set `MaskChar="•"` to hide entered characters for PINs or unlock codes.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse and keyboard; mobile soft keyboard content-type switching and SMS auto-fill on Android and iOS devices have not been verified here.

## When not to use

- **Free-form passwords or usernames**: use `TextField` with `PasswordChar`.
- **Long multi-line text**: use `TextArea`.

## Usage

Set `Length` (1 to 12, default `6`) and bind two-way `Code`. Keep `NumericOnly="True"` (default) for digits-only codes so the soft keyboard requests a numeric layout and non-digits are stripped automatically on paste, or set `NumericOnly="False"` for alphanumeric codes.

```xml
<arcm:PinInput xmlns="https://github.com/avaloniaui"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               Length="6"
               Placeholder="·" />
```

### Completion, errors and haptics

Entering a character triggers `HapticKind.Selection`, reaching `Length` sets `IsComplete`, raises `Completed` and triggers `HapticKind.Success`. Setting `HasError="True"` switches the cell borders to the danger token (`:error` pseudo-class) and triggers `HapticKind.Error`. Call `Clear()` to wipe the code and refocus the input.

### Tokens

`PinInputToken` holds `CellHeight` (48), `CellMaxWidth` (52), `CellSpacing` (8), `BorderWidth` (1), `ActiveBorderWidth` (2) and `DisabledOpacity` (0.4). Surface fills, active accent borders, danger borders and typography come from the ArcDesign tokens.

## API reference

<!-- api: MobilePinInput -->

## Accessibility

Tapping anywhere on the row focuses the backing input (`TextInputContentType.Digits` when `NumericOnly` is true, with a Done return key). Backspace deletes the last character, pasting fills from the start, and assistive help text reports how many characters have been entered.

## Motion

Cell borders and the active caret switch immediately on each keystroke so rapid digit entry and SMS paste stay crisp without trailing animations. No hover state is attached.

## Responsive behavior

- `PinInput` has no breakpoint: cells sit in an equal-width star `Grid` bounded by `CellMaxWidth`, so 4-, 6- and 8-character codes adapt cleanly from 360 px phones to tablets without overflowing.
- Every cell keeps at least `CellHeight` (48 px) vertical touch area, exceeding the 44 px minimum target.

## Related

- `MobileTextField`: single-line filled text input.
- `MobileTextArea`: multiline text input with character counter.
- `MobileNumberStepper`: discrete minus/plus numeric control.
