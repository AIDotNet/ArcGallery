---
title: Mobile date wheel picker
summary: A list row that opens a bottom sheet of synchronized wheel pickers for selecting a date, time or date and time.
---

<Demo name="Basic" />

## When to use

`DateWheelPicker` is a `ListItem` row that shows the selected date or time at its trailing edge and opens a bottom `Sheet` containing synchronized `WheelPicker` columns with Cancel and Done actions.

- **Mobile forms and schedules**: pick a birthday, reminder time or event start without dropping into tiny calendar cells.
- **Valid calendar math**: changing the year or month automatically adjusts the day wheel for 28-, 29-, 30- and 31-day months (including leap years) and clamps the day cleanly.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse; touch inertia and haptics on Android and iOS devices have not been verified here.

## When not to use

- **Selecting from arbitrary labels**: use `Picker` (backed by an `ActionSheet`) or `WheelPicker` directly.
- **Desktop date ranges or month grids**: use the desktop `DatePicker` or `Calendar` controls.

## Usage

Place `DateWheelPicker` directly inside a `ListGroup` inside a `Page`. Choose `Mode` (`Date`, `Time` or `DateTime`), optionally set `MinYear`, `MaxYear` and `MinuteInterval` (for example `5` or `15`), and bind two-way `SelectedDateTime`.

```xml
<arcm:ListGroup xmlns="https://github.com/avaloniaui"
                xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                Header="Schedule">
    <arcm:DateWheelPicker Content="Reminder"
                          Mode="Time"
                          MinuteInterval="5"
                          SheetTitle="Reminder time" />
</arcm:ListGroup>
```

### Sheet hosting and back navigation

When tapped, `DateWheelPicker` mounts its bottom `Sheet` on the nearest ancestor `Page` so it inherits safe-area insets and participates in `MobileBackNavigation` (pressing Android's system back button dismisses the sheet without committing). Tapping `Done` commits `SelectedDateTime` and raises `ValueChanged`; tapping `Cancel`, the scrim or pulling down discards the draft.

### Tokens

`DateWheelPickerToken` holds `ValueMaxWidth` (180) and `HeaderHeight` (44). The row layout inherits `ListItemToken`, the sheet inherits `SheetToken`, and the wheels inherit `WheelPickerToken`.

## API reference

<!-- api: MobileDateWheelPicker -->

## Accessibility

Because `DateWheelPicker` derives from `ListItem`, tapping or activating the row with Enter / Space opens the sheet. Each wheel inside the sheet supports tap-to-scroll and Up / Down / Home / End keys, and Cancel / Done buttons expose full 44 px hit targets.

## Motion

The picker sheet rises and settles with `Sheet`'s spring physics, while each column uses `WheelPicker`'s inertia and rubber-band bounds. Under reduced motion both the sheet and the wheels snap directly without spring overshoot.

## Responsive behavior

- `DateWheelPicker` has no breakpoint: it fits into `ListGroup` at any phone or tablet width and truncates long formatted values cleanly at `ValueMaxWidth`.
- In `DateTime` mode, the five columns use proportional widths (`1.4*, *, *, *, *`) so 4-digit years and 2-digit month/day/hour/minute columns stay readable even on 360 px screens.
- Safe-area bottom padding is inherited automatically from the hosting `Page`.

## Related

- `MobileWheelPicker`: single-column inertia wheel used inside `DateWheelPicker`.
- `MobilePicker`: list row that opens an `ActionSheet` of arbitrary choices.
- `MobileSheet`: bottom container that hosts the picker wheels.
