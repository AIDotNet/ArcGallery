---
title: Mobile touch slider
summary: A touch-first slider with a 44 px hit area, a floating value bubble while dragging and haptic cues on steps and bounds.
---

<Demo name="Basic" />

## When to use

`TouchSlider` lets the person scrub continuously or across discrete steps along a horizontal range—volume, display brightness, playback position or font scale.

- **Thumb-safe feedback**: while dragging, a floating bubble rises above the thumb so the person's finger never hides the current value.
- **Tactile steps and limits**: crossing a discrete `Step` triggers a selection tick, and reaching `Minimum` or `Maximum` triggers a light impact through `Haptics`.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse; touch feel and haptics on Android and iOS devices have not been verified here.

## When not to use

- **Exact integer quantities (1–99)**: use `NumberStepper` when tapping `+` / `-` is more accurate than scrubbing.
- **Named options**: use `Segmented`, `Picker` or `WheelPicker`.
- **Two-state toggle**: use `Switch`.

## Usage

Set `Minimum`, `Maximum` and two-way `Value`. Leave `Step` at `0` for continuous scrubbing, or set a positive `Step` to snap values cleanly. Customize the floating readout with `FormatString` (default `"0.##"`) or hide it with `ShowValueBubble="False"`.

```xml
<arcm:TouchSlider xmlns="https://github.com/avaloniaui"
                  xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                  Minimum="0"
                  Maximum="100"
                  Step="5"
                  Value="60"
                  FormatString="0'%'" />
```

### Floating bubble and haptics

Pressing anywhere along the 44 px hit strip jumps the thumb to that point and begins dragging. While `IsDragging` is true, the `:dragging` pseudo-class highlights the thumb border with the accent color and positions the value bubble above the thumb, clamped inside the control's horizontal bounds so it stays readable at the edges.

### Tokens

`TouchSliderToken` holds `TouchTarget` (44), `TrackHeight` (6), `ThumbSize` (28) and `DisabledOpacity` (0.4). Track fill, thumb surface, shadow, bubble colors and typography come from the ArcDesign tokens.

## API reference

<!-- api: MobileTouchSlider -->

## Accessibility

`TouchSlider` is focusable and announces its `FormattedValue` as its assistive name when no explicit `AutomationProperties.Name` is provided. While focused, Left / Down decrease and Right / Up increase by `Step` (or 5% of the range when continuous); Home and End jump to `Minimum` and `Maximum`.

## Motion

Thumb, fill and floating value bubble track the pointer 1:1 with zero lag during a drag so scrubbing stays crisp on touch screens. No hover animations are attached.

## Responsive behavior

- `TouchSlider` has no breakpoint: it stretches horizontally to fill its container and maintains a 44 px minimum touch height across 360 px phones and tablets alike.
- The floating value bubble clamps its horizontal offset inside the control width so values at 0% and 100% never clip off-screen.
- Keep surrounding vertical spacing comfortable (at least 12–16 px above the slider) so the floating bubble has room to appear cleanly over adjacent labels.

## Related

- `MobileNumberStepper`: discrete minus and plus stepping with hold-to-repeat.
- `MobileWheelPicker`: vertical inertia wheel for ordered lists.
- `MobileSwitch`: binary on/off setting toggle.
