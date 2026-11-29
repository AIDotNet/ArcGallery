---
title: Mobile number stepper
summary: A touch-first minus and plus stepper with 44 px hit targets, hold-to-repeat acceleration and haptic feedback.
---

<Demo name="Basic" />

## When to use

`NumberStepper` adjusts a bounded numeric value by discrete increments with a thumb.

- **Quantities and counts**: guest counts, cart quantities, alarm repeats.
- **Compact settings rows**: fits directly in `ListItem.Trailing` without opening a keyboard.

The live demo runs inside a phone frame, a desktop simulation; real-device haptics have not been verified here.

## When not to use

- **Wide ranges (such as 0 to 10,000)**: typing into a `TextField` is much faster.
- **Continuous non-discrete values**: a slider fits better when exact step increments are unnecessary.

## Usage

Set `Minimum`, `Maximum`, `Step` and two-way `Value`. Format the readout with `FormatString` (default `"0.##"`), and set `IsWrapping="True"` when stepping past one end should wrap to the other.

```xml
<arcm:ListItem xmlns="https://github.com/avaloniaui"
               xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
               xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
               Content="Adults">
    <arcm:ListItem.Trailing>
        <arcm:NumberStepper Minimum="1" Maximum="10" Step="1" Value="2" />
    </arcm:ListItem.Trailing>
</arcm:ListItem>
```

### Hold-to-repeat and haptics

Holding either `-` or `+` for 400 ms starts repeating the step and accelerates after several steps, stopping automatically on release or at a bound. Each step emits `HapticKind.Selection` through `Haptics`, and hitting a bound emits `HapticKind.Light`.

### Tokens

`NumberStepperToken` holds `TouchTarget` (44), `ValueMinWidth` (44), `ValuePadding` (8 horizontally), `IconExtent` (16) and `DisabledOpacity` (0.4). Colors, corners and typography come from the ArcDesign tokens.

## API reference

<!-- api: MobileNumberStepper -->

## Accessibility

Both buttons are 44 by 44 touch targets and disable automatically at `Minimum` / `Maximum` (unless `IsWrapping` is on). While focused, Up / Right increment, Down / Left decrement, and Home / End jump to the bounds.

## Motion

Pressed buttons shade their background on the fast curve with no hover state. Under reduced motion the shade switches immediately.

## Responsive behavior

- `NumberStepper` has no breakpoint; its width stays compact around two 44 px buttons and the formatted readout.
- Works directly inside `ListItem.Trailing` on 360 px screens alongside a title and subtitle.
- Use `FormatString` to keep the readout concise so the row label retains enough horizontal space.
- For large numeric entry on a phone, prefer `TextField` with a numeric soft keyboard instead.

## Related

- `MobileListGroup`: hosts rows with a stepper in `ListItem.Trailing`.
- `MobileWheelPicker`: better when choosing from a longer ordered list.
- `MobileSwitch`: for binary on/off settings.
