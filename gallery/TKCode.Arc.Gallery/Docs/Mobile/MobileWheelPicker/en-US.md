---
title: Mobile wheel picker
summary: An iOS-style vertical inertia wheel with rubber-band bounds, velocity snapping and a selection haptic tick per item.
---

<Demo name="Basic" />

## When to use

`WheelPicker` lets the person flick through an ordered list of choices—hours, minutes, years, quantities or sizes—and settle cleanly onto one value.

- **Multi-column pickers**: place two or three wheels side by side in a `Grid` (for example hour and minute, or date components) inside a `Sheet` or `ModalPage`.
- **Medium ordered lists**: faster than tapping `-` / `+` when jumping across 10 to 60 values.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse; touch inertia and per-tick haptics on Android and iOS devices have not been verified here.

## When not to use

- **Two to four options**: use `Segmented` or `RadioCards`.
- **Settings row choosing from a few labels**: `Picker` keeps the form compact and opens an `ActionSheet`.
- **Long searchable lists**: combine `Searchbar` with a scrollable `ListGroup`.

## Usage

Populate `Items` inline or bind `ItemsSource` (with optional `DisplayMemberBinding`), and bind two-way `SelectedIndex` or `SelectedItem`. Set `VisibleItemCount` (forced odd, default 5) to control how many rows show at once.

```xml
<arcm:WheelPicker xmlns="https://github.com/avaloniaui"
                  xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                  xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                  VisibleItemCount="5">
    <arcm:WheelPicker.Items>
        <x:String>09:00</x:String>
        <x:String>10:00</x:String>
        <x:String>11:00</x:String>
        <x:String>12:00</x:String>
    </arcm:WheelPicker.Items>
</arcm:WheelPicker>
```

### Inertia and haptics

Dragging vertically follows the finger 1:1 and resists like a rubber band past the first and last items. On release, the velocity projects forward and springs to the nearest item. Every item crossed during a drag, tap or key press triggers `HapticKind.Selection` through `Haptics`.

### Tokens

`WheelPickerToken` holds `ItemHeight` (40), `BandInset` (8) and `DisabledOpacity` (0.5). The center selection band, colors and typography come from the ArcDesign tokens.

## API reference

<!-- api: MobileWheelPicker -->

## Accessibility

Tapping any visible row above or below center scrolls straight to it. While focused, Up / Down step by one item and Home / End jump to the first or last item.

## Motion

The wheel position is a `MotionValue<double>` that follows drags 1:1, stretches past bounds with `RubberBand` and settles on a smooth spring with release velocity. Rows fade progressively away from center. Under reduced motion the wheel jumps directly to the selected item.

## Responsive behavior

- `WheelPicker` has no breakpoint. Its height is `VisibleItemCount * ItemHeight` (200 px by default), and it fills its column width.
- Side-by-side wheels inside a `Grid` (`ColumnDefinitions="*,*"`) share narrow 360 px screens cleanly; long item labels truncate with an ellipsis.
- Place inside a `Sheet` or `ModalPage` when the wheel is transient rather than permanently occupying screen height.
- Mouse wheel and keyboard arrows work alongside touch drags in desktop and tablet layouts.

## Related

- `MobilePicker`: list row that opens an `ActionSheet` of choices.
- `MobileSheet`: common bottom container for transient wheel pickers.
- `MobileNumberStepper`: compact inline numeric adjustment.
