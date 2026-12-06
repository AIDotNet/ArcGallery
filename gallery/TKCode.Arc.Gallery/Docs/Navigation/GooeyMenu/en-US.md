---
title: Gooey menu
summary: A floating action button whose actions bud off like liquid droplets with organic metaball bridges and merge back in.
---

<Demo name="Preview" />

## When to use

`GooeyMenu` hides three to six frequent actions behind a single floating round trigger. Opening buds each action bubble
outward along a straight line with analytical metaball necks that stretch, thin and snap off cleanly as surface tension
breaks; closing pulls the droplets back in reverse order so they merge into the trigger as one liquid motion. Vertical menus
fade floating label pills (with optional shortcut badges) beside every bubble, while horizontal menus reveal the label pill
above the hovered or keyboard-focused bubble.

- **Corner create buttons** in notes, documents, canvas editors or dashboards that create three to six kinds of item.
- **Compact action triggers** on cards or tool surfaces where only the trigger's footprint (`Size × Size`) can be reserved
  in layout.
- **Shortcut-friendly floating palettes** where power users open the button and tap a single key (`N`, `U`, `S`, `D`) to
  run an action.

## When not to use

- **Long menus, nested submenus or items that need multi-line descriptions**: use `DropdownMenu` or `ContextMenu`.
- **A single primary action**: use a plain `Button` instead of adding an extra click.
- **Persistent mode or tool switches** that need to stay visible while working: use `ToolDock` or `SegmentedControl`.

## Usage

Declare `GooeyMenuItem` children directly inside `GooeyMenu` (the first item sits nearest the trigger), or bind a collection
to `ItemsSource`.

```xml
<arc:GooeyMenu x:Name="CreateMenu"
               Label="Create"
               Direction="Up"
               LabelSide="Start">
    <arc:GooeyMenuItem Id="note" Label="New note" Glyph="{x:Static arc:ArcIcons.FilePlus}" Shortcut="N" />
    <arc:GooeyMenuItem Id="upload" Label="Upload file" Glyph="{x:Static arc:ArcIcons.Upload}" Shortcut="U" />
    <arc:GooeyMenuItem Id="share" Label="Share link" Glyph="{x:Static arc:ArcIcons.Share2}" Shortcut="S" />
    <arc:GooeyMenuItem Id="delete" Label="Delete draft" Glyph="{x:Static arc:ArcIcons.Trash2}" Shortcut="D" IsDanger="True" />
</arc:GooeyMenu>
```

```csharp
CreateMenu.ItemInvoked += (_, e) =>
{
    HandleAction(e.Item.Id);
};
```

`GooeyMenu` lives in the `TKCode.Arc.Special` package: register it with `UseArcSpecial()` next to `UseArcControls()`.
Control open state through two-way `IsOpen` or the `Open()`, `Close()` and `Toggle()` methods. Each `GooeyMenuItem` also
supports MVVM `Command` and `CommandParameter`, `IsDanger` (switches the emerged bubble to the theme's danger tone),
`IsEnabled` and `IsVisible`.

### Direction, labels and footprint

In layout, `GooeyMenu` measures strictly to its trigger diameter (`Size × Size`, 56 px by default); action bubbles (80% of
`Size`), metaball bridges and label pills draw unclipped beyond it. Choose `Direction` (`Up`, `Down`, `Left` or `Right`)
toward open room on screen, and set `LabelSide` (`Start` or `End`) for vertical menus so pills extend inward rather than
off the window edge. `Gap` (14 px by default) sets the resting edge-to-edge space between bubbles.

### Colors and trigger icon

`LiquidBrush` and `LiquidForeground` override the liquid fill and inner glyph stroke (defaulting to the theme's `Accent`
and `AccentForeground` tokens). `TriggerGlyph` defaults to `ArcIcons.Plus` and rotates 45° on open so a plus morphs cleanly
into a close mark.

### Best practices

- Keep to three to five items so the line of bubbles stays compact and easy to scan.
- Give every item a concise `Label` and a distinct 24 × 24 stroked `Glyph` (such as `ArcIcons.*`).
- Mark destructive actions with `IsDanger="True"` and put them at the far end of the list.
- Leave `CloseOnOutsideClick` and `CloseOnInvoke` on unless the menu drives multi-tap adjustments.

## API reference

<!-- api: GooeyMenu -->

<!-- api: GooeyMenuItem -->

Enums and event arguments:

| Type | Values / Properties |
|---|---|
| `GooeyMenuDirection` | `Up` (default), `Down`, `Left`, `Right` |
| `GooeyMenuLabelSide` | `Start` (default), `End` |
| `GooeyMenuItemInvokedEventArgs` | `Item` (`GooeyMenuItem`), `Index` (`int`) |
| `GooeyMenuOpenChangedEventArgs` | `IsOpen` (`bool`) |

## Accessibility

- The trigger exposes a `Button` peer implementing `IExpandCollapseProvider` (`ShowsMenu = true`) named by `Label`.
- While open, each visible `GooeyMenuItem` exposes a `MenuItem` child peer with `IInvokeProvider`, named by its `Label` and
  reporting `Shortcut` as its accelerator and access key. Closed items are omitted from the automation tree.
- Invoking an item announces its label in a hidden polite live region and returns focus to the trigger when `CloseOnInvoke`
  is true.
- Keyboard focus draws a crisp focus ring around the trigger or the active bubble.

### Keyboard

| Keys | Action |
|---|---|
| `Enter` / `Space` (closed) | Open the menu and focus the first enabled item |
| `↑` / `↓` (or `←` / `→` when horizontal) while closed | Open the menu and focus the first enabled item |
| Arrow keys (open) | Move between enabled items (wrapping at ends) |
| `Home` / `End` (open) | Jump to the first or last enabled item |
| Item shortcut key (open) | Invoke the matching enabled item directly |
| `Enter` / `Space` (open) | Invoke the focused item (or close if none is focused) |
| `Escape` | Close the menu and return focus to the trigger |
| `Tab` | Close the menu and let focus move naturally to the next control |

## Motion

- Closed-form springs run on one `LiveLoop` with zero per-frame allocations. Opening buds bubbles outward on a bouncy spring
  (0.42 s visual duration, 0.32 bounce) staggered 40 ms apart while analytical cubic-Bezier metaball necks bridge each
  adjacent pair and thin down to surface-tension pinch-off.
- Closing pulls bubbles back in reverse order (25 ms stagger) on a critically damped spring (0.32 s, zero bounce) so they
  coalesce as one smooth pull.
- Hovering a bubble swells it by 12% so it bulges organically toward neighbors; pressing dips it to 91%; the trigger rotates
  45° on a spring when opening or closing.
- Label pills fade in beside vertical menus once each bubble emerges and fade above the hovered or focused bubble on
  horizontal menus. The loop stops immediately once all springs settle or when detached.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Open / close bubbles | Staggered springs with analytical metaball bridges | Fade in place (160 ms), no bridges or travel | Appear / disappear immediately |
| Trigger icon | 45° spring rotation | Jumps to 45° / 0° | Jumps |
| Hover swell and press dip | Yes | None | None |
| Label pills | 150 ms fade in / 110 ms fade out | Fade in / out | Instant |

## Responsive behavior

- The trigger (56 px default) and action bubbles (44.8 px default, with at least a 44 px hit target diameter) remain
  comfortable touch targets at every screen width.
- Because the menu draws outside its layout box without automatic viewport flipping, choose `Direction` and `LabelSide` to
  point toward the interior of the screen—especially on narrow windows or mobile layouts.
- Clicking or tapping a visible floating label pill on vertical menus activates its paired action just like tapping the bubble.

## Related

- `OrbitMenu` for press-drag-release actions fanned along a curved arc.
- `ActionMorph` when a corner button should expand into a small inline form.
- `DropdownMenu` for longer labeled action lists or nested submenus.

| Component | Choose it when |
|---|---|
| `GooeyMenu` | Three to five icon-led actions bud out linearly from a floating corner trigger |
| `OrbitMenu` | Actions should fan around a curved arc with one-gesture drag aiming |
| `DropdownMenu` | Actions need longer text labels, grouping or submenus |
