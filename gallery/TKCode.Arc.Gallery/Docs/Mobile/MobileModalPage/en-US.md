---
title: Mobile modal page
summary: A full-screen or card-style modal page that rises over a screen with safe-area, keyboard avoidance, pull-down dismiss and system back support.
---

<Demo name="Basic" />

## When to use

`ModalPage` presents a self-contained task over the current `Page` without pushing onto the main `NavigationStack`.

- **Compose and edit flows**: writing a message, creating an event, editing profile fields.
- **Focused tasks with explicit Cancel and Save actions**: when a bottom `Sheet` is too short for a full form.

The live demo runs inside a phone frame, a desktop simulation; real-device soft keyboard timing and safe-area transitions have not been verified here.

## When not to use

- **Quick pickers or short confirmations**: use `Sheet`, `ActionSheet` or `Dialog`.
- **Hierarchical drill-down**: push onto a `NavigationStack` instead.

## Usage

Place `ModalPage` in `Page.Overlay` and toggle `IsOpen` (two-way). Put a `Navbar` in `Header`, optional bottom actions in `Footer`, and set `IsScrollable="True"` for tall forms.

```xml
<arcm:Page xmlns="https://github.com/avaloniaui"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           xmlns:arcm="https://github.com/AIDotNet/TKCode.Arc.Mobile">
    <arcm:Page.Overlay>
        <arcm:ModalPage Presentation="Sheet" IsScrollable="True">
            <arcm:ModalPage.Header>
                <arcm:Navbar Title="New note" />
            </arcm:ModalPage.Header>
            <StackPanel Spacing="12" Margin="16">
                <arcm:TextField PlaceholderText="Title" />
                <arcm:TextArea PlaceholderText="Write something..." />
            </StackPanel>
        </arcm:ModalPage>
    </arcm:Page.Overlay>
</arcm:Page>
```

### Presentations and dismissal

- **`Sheet` (default)**: near-full-screen rounded card with a grabber; pulling the grabber or header down, tapping the top scrim, pressing Escape or triggering Android system back dismisses it while `IsDismissible` is true.
- **`FullScreen`**: covers edge to edge with no grabber and pads its top safe area inside the surface.
- Set `IsDismissible="False"` for mandatory flows; system back is still absorbed while open so the underlying `NavigationStack` is not popped behind it.

### Safe area and keyboard avoidance

`ModalPage` reads `Page.InheritedSafeArea` and `Page.KeyboardInset` automatically. When `AvoidKeyboard` is true (default), opening the soft keyboard lifts the bottom padding above the keyboard and scrolls the focused input into view.

### Tokens

`ModalPageToken` holds `ScrimColor`, `SheetTopGap` (16), `SheetRadius` (16 at the top corners), `GrabberWidth` (36), `GrabberHeight` (4) and `ContentInset` (0). Surface colors and typography come from the ArcDesign tokens.

## API reference

<!-- api: MobileModalPage -->

## Accessibility

Always provide a visible Cancel or Close button in `Header` rather than relying on the pull-down gesture alone. Pressing Escape or Android system back closes a dismissible modal page.

## Motion

The surface slides up on a smooth spring while the scrim fades in, and leaves faster on dismissal. Dragging the grabber or header follows the finger 1:1 with rubber-band resistance upward, handing the release velocity to the spring. Under reduced motion the surface jumps open and closed.

## Responsive behavior

- `ModalPage` has no breakpoint; it fills the `Page.Overlay` slot in both portrait and landscape orientations.
- Safe-area insets (including landscape left/right notches) and soft-keyboard height are applied automatically from the hosting `Page`.
- Enable `IsScrollable="True"` whenever the body contains inputs so fields remain reachable with a soft keyboard open.
- Use `Presentation="FullScreen"` when a screen needs every vertical pixel, such as a media viewer or long editor.

## Related

- `MobileSheet`: a resizable bottom panel for shorter content.
- `MobilePage`: the host page that supplies safe-area and keyboard insets.
- `MobileNavigationStack`: hierarchical screen navigation.
