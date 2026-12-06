---
title: Padlock toggle
summary: A brushed-steel padlock privacy switch: push the shackle down or tap to snap it locked, ignite the accent keyhole and roll the label from Public to Private.
---

<Demo name="Preview" />

## When to use

`PadlockToggle` turns a consequential privacy or visibility choice into a physical object you can click, tap, press with
the keyboard or drag directly. Locking swings the 3D-projected steel shackle back into alignment with its socket until the
latch catches and slams it into the body, bouncing the steel block, lighting the keyhole in the accent, sweeping a metallic
glint across the grain and rolling the caption from `UnlockedLabel` ("Public") to `LockedLabel` ("Private"). Unlocking pops
the shackle against its collar and swivels it open on its long leg.

- **Share and visibility dialogs** where switching between Public and Private changes who can see a document, board or repository.
- **Security, encryption and vault panels** where a single prominent toggle carries the whole state and benefits from unmistakable visual weight.
- **Settings highlights or onboarding steps** introducing privacy defaults in a calm, tactile way.

## When not to use

- **Dense lists of boolean preferences**: use `Switch` so rows stay compact and scannable.
- **Irreversible or destructive confirmations** that need a deliberate hold or two-step guard: use `ArmingSwitch`, `HoldToConfirm` or `SlideToConfirm`.
- **Three or more visibility levels** (such as Private, Team and Public): use `RadioCards` or `SegmentedControl`.

## Usage

Bind `IsLocked` two-way (unlocked by default) and customize the labels and descriptions for your domain.

```xml
<arc:PadlockToggle x:Name="VisibilityLock"
                   LockedLabel="Private"
                   UnlockedLabel="Public"
                   LockedDescription="Only invited teammates can view"
                   UnlockedDescription="Anyone with the link can view" />
```

```csharp
VisibilityLock.LockedChanged += (_, e) =>
{
    document.IsPrivate = e.IsLocked;
};
VisibilityLock.Snapped += (_, e) =>
{
    // Runs at the physical impact frame: ideal for syncing a click sound or haptic tap.
    soundEffects.PlayLatch(e.IsLocked);
};
```

`PadlockToggle` lives in the `TKCode.Arc.Special` package: register it with `UseArcSpecial()` next to `UseArcControls()`.
Use `Lock()`, `Unlock()` and `Toggle()` to drive it from code. Both `LockedChanged` and `ValueChanged` fire whenever
`IsLocked` changes, while `Snapped` fires at the exact physical impact moment when the shackle seats in the body or strikes
its collar on the way out.

### Read-only and compact

Set `IsReadOnly` to keep the padlock focusable while refusing changes: clicks, Space or Enter rattle the shackle instead of
toggling. Set `ShowLabel="False"` to hide the rolling caption and render only the padlock, and use `Size` (48 to 360 px;
132 px by default) to scale the body.

<Demo name="ReadOnly" />

### Accent and color

When locked, the recessed keyhole glows in the theme's accent color—or falls back to clear sapphire blue when the theme uses
a neutral monochrome accent so the locked state stays vivid. Set `AccentBrush` to override the keyhole light and impact ring
color directly.

### Content guidelines

- **LockedLabel / UnlockedLabel**: one or two words that name the resulting state ("Private" / "Public", "Locked" / "Open",
  "Encrypted" / "Plain").
- **LockedDescription / UnlockedDescription**: a single short sentence explaining who has access; set to an empty string to
  omit descriptions while keeping the state word.
- **Label**: set an explicit accessible name when `ShowLabel` is false or when several padlocks appear on the same screen.

### Best practices

- Keep at most one `PadlockToggle` per card or dialog so it remains the clear focal point.
- Subscribe to `LockedChanged` (or `ValueChanged`) for state persistence, and use `Snapped` only for audio or haptic
  feedback—under reduced motion `Snapped` fires immediately with the state change.
- Use `IsReadOnly` instead of `IsEnabled="False"` when users should still inspect why a workspace policy locked the setting.

## API reference

<!-- api: PadlockToggle -->

Event arguments:

| Type | Properties |
|---|---|
| `PadlockToggleChangedEventArgs` | `OldValue` (`bool`), `NewValue` (`bool`), `IsLocked` (`bool`) |
| `PadlockToggleSnapEventArgs` | `IsLocked` (`bool`) |

## Accessibility

- Exposes a button peer with the localized control type `"switch"` and implements `IToggleProvider` (`On` when locked, `Off`
  when unlocked).
- Its accessible name comes from `Label`, falling back to `LockedLabel` ("Private") so screen readers announce
  `"Private, switch, on/off"`. Its help text reads the current state description (`LockedDescription` or `UnlockedDescription`).
- Every user toggle announces the new label and description in a hidden polite live region.
- Keyboard focus draws a rounded focus ring around the padlock and brightens the brushed light streak across the body.
- State never relies on color alone: the shackle visibly opens and swivels 148°, and the caption rolls between state words.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` | Move focus to or from the padlock |
| `Space` | Depress the padlock while held; release to toggle (or rattle when read-only) |
| `Enter` | Toggle immediately (or rattle when read-only) |
| `↓` | Lock the padlock |
| `↑` | Unlock the padlock |

## Motion

- One 240 Hz sub-stepped spring loop drives every physical part. Locking first swings the open shackle back over its socket
  (aligning within 18°), then slams it into the floor stop; the impact dips and squashes the steel block, nods the lock,
  ignites the keyhole past full glow, radiates an accent ring, sweeps a diagonal metallic glint across the face and rolls
  the caption downward.
- Unlocking springs the shackle upward against its collar stop with a small bounce before swiveling open to 148° with subtle
  recoil and rolling the caption upward.
- Vertical pointer drags track the shackle directly: pushing an open shackle down aligns it over the body shoulder until
  the latch catches; pulling a locked shackle up stretches against the latch with rubber-band tension before popping free,
  preserving flick velocity.
- Hovering with a mouse or pen tilts the lock subtly and glides a light streak across the brushed grain. While idle and on
  screen, ambient life runs at 30 fps (a calm keyhole breath when locked, a gentle open-shackle sway when unlocked and a
  slowly wandering light streak). The loop stops when detached or off screen.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Shackle travel and swivel | Two-phase spring choreography, collar bounce and floor impact | Snaps immediately | Snaps immediately |
| Body bounce, squash, ring, glint | Yes | None | None |
| Hover tilt, light streak and idle life | Yes (30 fps at rest) | None | None |
| Read-only attempt | Damped rattle | None | None |
| Caption transition | Clipped vertical roll (280 ms) | Swaps immediately | Swaps immediately |

## Responsive behavior

- The padlock is drawn in body-width units (`Size`, clamped to 48–360 px) and automatically shrinks to at most 56% of narrow
  containers so the shackle, collar, keyhole and shadows keep their proportions at any width.
- Caption font sizes scale gently with the effective padlock width and wrap up to 260 px.
- Touch drags operate on the shackle the same way a mouse does, while hover tilt and light-streak tracking apply to mouse
  and pen pointers only.

## Related

- `Switch` for everyday on/off settings in dense forms and lists.
- `ArmingSwitch` for high-risk actions that need a guarded cover, toggle and press-and-hold ritual.
- `SlideToConfirm` for a horizontal drag confirmation before a routine action.

| Component | Choose it when |
|---|---|
| `PadlockToggle` | A prominent reversible privacy or lock state deserves a tactile centerpiece |
| `Switch` | An ordinary setting toggles on and off inside a row |
| `ArmingSwitch` | A dangerous one-way action needs multi-step friction |
