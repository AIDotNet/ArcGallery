---
title: Spoiler dust
summary: Hidden text and media sit under shimmering drifting particle dust: a tap blows the dust radially away from the touch point to reveal the content, and tapping again hides it.
---

<Demo name="Preview" />

## When to use

`SpoilerDust` wraps any inline phrase, paragraph, image or card under hundreds of fine drifting, twinkling dust motes.
Moving a mouse or pen across the dust parts the grains like sand; clicking or tapping sends a radial shockwave from the
touch point that scatters the dust outward as the hidden content uncovers. Tapping again settles fresh dust back across the
bounds. Content keeps its exact layout box in both states, so revealing never causes text or cards around it to jump.

- **Chat messages, forums and reviews** hiding plot spoilers, quiz answers or punchlines until the reader opts in.
- **Sensitive snippets** such as door codes, one-time tokens, invite links or account numbers that should stay shielded
  against shoulder surfing until tapped.
- **Spoiler images and preview cards** (`Mode="Media"`) obscured behind a blur, a translucent frosted veil and luminous dust.

## When not to use

- **Real access control or authorization**: `SpoilerDust` is a visual curtain only—never ship secret data to clients that are
  not permitted to see it.
- **Multi-section collapsible documentation**: use `Accordion` or `Disclosure` when collapsed content should free layout height.
- **Password inputs that users type into**: use `PasswordInput` instead.

## Usage

Wrap any Avalonia content inside `SpoilerDust` and give `Label` a short description of what is hidden (never the secret
itself—assistive technology reads `"Reveal <Label>"` while concealed).

```xml
<arc:SpoilerDust x:Name="DoorCode" Label="door code">
    <TextBlock Text="4829#" />
</arc:SpoilerDust>
```

For photos, cards and rich containers, set `Mode="Media"` to pair the luminous dust with a blurred frosted veil, and add an
optional `Hint` caption pill.

```xml
<arc:SpoilerDust Mode="Media"
                 Label="episode still"
                 Hint="Tap to reveal"
                 BlurRadius="12">
    <Border Width="280" Height="160" CornerRadius="12">
        <TextBlock Text="Finale preview" HorizontalAlignment="Center" VerticalAlignment="Center" />
    </Border>
</arc:SpoilerDust>
```

```csharp
DoorCode.RevealedChanged += (_, e) =>
{
    log.Info($"Revealed={e.IsRevealed}, Origin={e.Origin}");
};
DoorCode.Reveal(); // radiates from the center when origin is null
```

`SpoilerDust` lives in the `TKCode.Arc.Special` package: register it with `UseArcSpecial()` next to `UseArcControls()`.
Bind `IsRevealed` two-way or drive transitions with `Reveal(origin)`, `Hide(origin)` and `Toggle(origin)`. Set
`IsToggleable="False"` when revealed content holds buttons, links or selectable text that users need to interact with
without accidentally hiding the spoiler again (`Hide()` still works from code).

### Tuning dust and appearance

- `Density` (`0.25..2.0`, default `1.0`) scales the area-capped grain count (up to 1,400 grains).
- `Speed` (`>= 0`, default `1.0`) multiplies idle drift and twinkle speed; `0` or `IsPaused="True"` freezes resting drift
  while keeping reveals, hides and mouse/pen stirring animated.
- `ParticleColor` overrides the grain palette (solid or gradient brush), `MaskTint` overrides the background tint or frosted
  veil fill, and `BlurRadius` (`10` px default) sets the media blur and text unblur peak.

### Best practices

- Always set a helpful `Label` (such as `"door code"` or `"ending spoiler"`) so screen-reader users know what they are about
  to uncover without spoiling the hidden value.
- Set `IsToggleable="False"` whenever the revealed content contains interactive controls (links, copy buttons or selectable
  text).
- Keep `Hint` short ("Tap to reveal") or leave it `null` for compact inline words where pure shimmering dust reads cleaner.

## API reference

<!-- api: SpoilerDust -->

Enum and event arguments:

| Type | Values / Properties |
|---|---|
| `SpoilerDustMode` | `Text` (default), `Media` |
| `SpoilerDustRevealedChangedEventArgs` | `IsRevealed` (`bool`), `Origin` (`Point?`) |

## Accessibility

- Exposes a `Button` automation peer implementing `IToggleProvider` (`Off` while concealed, `On` while revealed).
- While concealed, the accessible name is `"Reveal <Label>"` and the wrapped content is shielded from hit testing, keyboard
  tab order (`KeyboardNavigationMode.None`) and the accessibility tree (`AccessibilityView.Raw`), so screen readers never
  leak the hidden text prematurely.
- Once revealed, the content returns to the tab order and accessibility tree, and a hidden polite live region announces
  `"<Label> revealed"` or `"<Label> hidden"`.
- `Hint` is exposed as assistive help text; keyboard focus draws a rounded focus ring matching the control's mode and gently
  strengthens the concealed veil tint.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` | Focus the spoiler (and, once revealed, any interactive children inside it) |
| `Enter` / `Space` | Reveal the spoiler from its center, or hide it again when `IsToggleable` is true |

## Motion

- Dust particles live in a preallocated struct array rendered across three luminance tones and eight immutable alpha buckets
  with zero per-frame heap allocations.
- While concealed, motes drift and twinkle inside the clipped rounded corners. Mouse and pen pointers stir nearby grains
  apart with velocity coupling and an underdamped spring return; touch moves do not stir so page scrolling remains smooth.
- Tapping launches a radial shockwave from the touch point: grains burst outward past the unclipped bounds under air drag
  while `Text` content unblurs and fades in radially, or `Media` opens a soft-edged circular aperture through the frosted
  veil. Tapping again settles fresh grains back across the surface from the tap origin.
- `LiveLoop` stops automatically once revealed, when paused with no active stir, when hidden, or when scrolled off screen.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Idle dust drift and twinkle | Continuous organic drift and twinkle | Static dust grains | Static dust grains |
| Mouse / pen pointer stirring | Velocity-coupled parting on springs | None | None |
| Reveal / hide transition | Radial shockwave burst / settle and circular mask | Snaps immediately | Snaps immediately |

## Responsive behavior

- Content is measured normally in both concealed and revealed states, guaranteeing zero layout reflow at any viewport width.
- Particle count scales sublinearly with the control's pixel area (clamped between 24 and 1,400 grains) so wide cards stay
  smooth while compact inline spans remain dense enough to read as dust.
- The optional `Hint` pill automatically hides itself if the control is narrower or shorter than the pill.
- Touch taps within 8 px toggle the spoiler, while drags scroll enclosing views naturally.

## Related

- `StickerPeel` for playful surfaces where users peel and rearrange badges.
- `SandText` for decorative display headlines built from interactive falling sand grains.
- `PasswordInput` for masked password entry fields.

| Component | Choose it when |
|---|---|
| `SpoilerDust` | Text or media should stay hidden in place until the reader taps to uncover it |
| `SandText` | A display headline itself should scatter and refill as sand |
| `PasswordInput` | A user is typing a secret into a form field |
