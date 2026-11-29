---
title: Mobile swipeable row
summary: A list row that slides sideways to reveal leading and trailing actions such as Pin, Archive or Delete, with full-swipe support.
---

<Demo name="Basic" />

## When to use

`SwipeableRow` wraps a `ListItem`, `ListCell` or custom row so the person can act on a single row without opening it or cluttering the row with extra buttons.

- **Inboxes and feeds**: pin, archive, mark read or delete a message with one horizontal swipe.
- **Editable lists**: quick removal or secondary actions in a `ListGroup`.

The live demo runs inside a phone frame, a desktop simulation driven by the mouse; touch feel and haptics on Android and iOS devices have not been verified here.

## When not to use

- **Primary actions that must always be discoverable**: swipe actions are hidden until dragged, so keep essential commands visible or offer them inside the detail screen too.
- **More than two or three actions per side**: use an `ActionSheet` when a row has many options.
- **Horizontally scrolling row content**: a sideways swipe would compete with scrolling inside the row.

## Usage

Wrap a `ListItem` (or `ListCell`) in a `SwipeableRow` and populate `LeadingActions` (revealed by swiping right) and `TrailingActions` (revealed by swiping left). `ListGroup` treats `SwipeableRow` as a native row container without wrapping it again, and opening one row closes any open sibling row in the same group.

```xml
<arcm:ListGroup xmlns="https://github.com/avaloniaui"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                xmlns:arc="https://github.com/AIDotNet/TKCode.Arc"
                xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile"
                Header="Today">
    <arcm:SwipeableRow>
        <arcm:SwipeableRow.LeadingActions>
            <arcm:SwipeRowAction Label="Pin"
                                 Icon="{x:Static arc:ArcIcons.Pin}"
                                 Role="Primary"
                                 Command="{Binding PinCommand}" />
        </arcm:SwipeableRow.LeadingActions>
        <arcm:SwipeableRow.TrailingActions>
            <arcm:SwipeRowAction Label="Archive"
                                 Icon="{x:Static arc:ArcIcons.Archive}"
                                 Command="{Binding ArchiveCommand}" />
            <arcm:SwipeRowAction Label="Delete"
                                 Icon="{x:Static arc:ArcIcons.Trash2}"
                                 Role="Destructive"
                                 Command="{Binding DeleteCommand}" />
        </arcm:SwipeableRow.TrailingActions>
        <arcm:ListItem Content="Design review"
                       Subtitle="Updated the mobile safe-area tokens"
                       ShowChevron="True" />
    </arcm:SwipeableRow>
</arcm:ListGroup>
```

Each `SwipeRowAction` accepts `Label`, `Icon`, `Role` (`Normal`, `Primary` or `Destructive`), `Command`, `CommandParameter`, `ClosesOnInvoke`, `IsEnabled` and `IsVisible`. Tapping the slid-aside content closes the tray without clicking the wrapped `ListItem`.

### Full swipe and edge compatibility

With `AllowFullSwipe` on (the default), dragging far past the tray width arms and triggers the first visible enabled action on that side on release, firing a medium haptic cue through `Haptics`. Inside a `NavigationStack` that can go back, a rightward swipe starting within the left edge (`NavigationStack.EdgeWidth`) yields to the stack's edge-back gesture instead of opening `LeadingActions`.

### Tokens

`SwipeableRowToken` holds the geometry: `ActionWidth` (76), `IconExtent` (20), `IconGap` (4) and `DisabledOpacity` (0.5). Colors (`Surface`, `SurfaceMuted`, `Accent`, `Danger`) come from the ArcDesign tokens.

## API reference

<!-- api: MobileSwipeableRow -->

<!-- api: MobileSwipeRowAction -->

## Accessibility

Swipe gestures are not discoverable to every user, so provide an alternative way to invoke the same actions (such as inside the detail page or an `ActionSheet`). Each revealed button takes its `Label` as its accessible name, is focusable and is at least 44 px tall.

## Motion

The row follows the finger 1:1 up to the tray width, stretches with rubber-band resistance beyond it and hands the release velocity to a smooth spring to settle open or closed. Under reduced motion the row jumps open and closed without stretching while full-swipe and button taps still work.

## Responsive behavior

- `SwipeableRow` has no breakpoint. It stretches to the width of its `ListGroup` or container and locks drags to the horizontal axis so vertical scrolling keeps working.
- Each visible action button is 76 px wide (`ActionWidth`) and at least 44 px tall; keep trays to one to three actions so the row content remains partly visible on a 360 px screen.
- When placed inside a `NavigationStack` with `CanGoBack`, rightward swipes from the left edge yield to the stack's back gesture.
- Pair hidden swipe actions with a visible fallback when an action is critical.

## Related

- `MobileListGroup`: groups swipeable rows with standard `ListItem` and `ListCell` rows.
- `MobileActionSheet`: better when a row needs more than three actions.
- `MobileNavigationStack`: cooperates with left-edge back swipes.
