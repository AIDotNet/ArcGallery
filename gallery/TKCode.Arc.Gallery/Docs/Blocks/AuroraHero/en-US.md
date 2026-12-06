---
title: Aurora hero
summary: A full-screen cinematic hero with rising aurora light ribbons, a word-revealing headline, actions with a shortcut hint and a frosted glass product window running a live auto-triage inbox.
---

<Demo name="Preview" />

## When to use

`AuroraHero` opens a developer-tool, SaaS or AI-workflow landing page with atmosphere and a working product preview in
one screen. Seven rising aurora curtains glow behind the centered copy and cast a drifting specular rim highlight onto
a frosted glass product window where incoming reports arrive, shimmer while analyzing and route automatically to their
owning teams. Dark mode renders a deep midnight aurora; light mode switches to a luminous dawn palette.

- **A flagship SaaS or developer-tool launch** where live automation is the core pitch.
- **A dark-first or dual-theme landing page** needing atmospheric depth that still adapts cleanly to light mode.
- **An interactive hero preview** letting visitors file test items with a button or keyboard shortcut and inspect
  routing reasons immediately.

## When not to use

- **A hero that needs your own arbitrary media or install command**: use `HeroSection`, which offers `Centered`,
  `Split` and `Minimal` layouts plus a custom `Media` slot.
- **A hero focused solely on email capture**: use `HeroSignup`.
- **More than one hero on the same page**: `AuroraHero` fills the viewport and drives a continuous background canvas.

## Usage

`AuroraHero` lives in `TKCode.Arc.Blocks.Marketing` (`UseArcBlocksMarketing()`, also included in the umbrella
`TKCode.Arc.Blocks` package via `UseArcBlocks()`). With no properties set it renders a complete sample workspace
(`Halyard` / `Tidewater`) with five routed issues and a six-item live incoming queue.

```xml
<arc:AuroraHero Title="Every issue finds its owner"
                Description="Incoming reports trace code ownership and route to the right team automatically."
                PrimaryActionLabel="Start free"
                SecondaryActionLabel="File a test issue"
                ShortcutKey="C" />
```

### Custom triage items and programmatic control

Assign `TriageItems` to a list of `AuroraHeroTriageItem` entries: items with `IsRouted = true` populate the inbox
immediately, while items with `IsRouted = false` form the incoming queue that routes automatically on `TriageInterval`
(default `3.8 s`) after spending `RouteDelay` (default `1.8 s`) in the analyzing shimmer state. Set
`IsTriageLive="False"` to run strictly on demand via the secondary button, `ShortcutKey`, or `RouteNextItem()`, and call
`ResetTriage()` to restore the initial queue and counter.

<Demo name="CustomQueue" />

```csharp
hero.TriageItems =
[
    new AuroraHeroTriageItem
    {
        Id = "rel-edge-104",
        Key = "EDG-104",
        Title = "Regional DNS health probe flickered during certificate rotation",
        Team = "Infra",
        Priority = "High",
        Status = "Routed",
        AssigneeInitials = "AL",
        AssigneeName = "Amara Lin",
        IsRouted = true
    },
    new AuroraHeroTriageItem
    {
        Id = "inc-auth-1",
        Title = "SAML assertion clock skew rejects enterprise login",
        Team = "API",
        Priority = "Urgent",
        AssigneeInitials = "NR",
        AssigneeName = "Nadia Rao",
        IsRouted = false
    }
];
hero.TriageItemRouted += (_, e) => TrackRouting(e.Item.Key, e.RoutedCount);
```

### Actions, commands and atmosphere

- Pressing the primary button raises `PrimaryActionInvoked` and executes `PrimaryActionCommand`; unless a handler marks
  `e.Handled = true`, the button settles into `PrimaryDoneLabel` with a check glyph and swaps `Footnote` in place.
- Pressing the secondary button (or `ShortcutKey`, default `"C"`, when the hero is in view and focus is not inside a text
  field) raises `SecondaryActionInvoked`, runs `SecondaryActionCommand`, and files the next queued report unless handled.
  Set `ShortcutKey` to `null` or empty to disable the shortcut and hide the keycap.
- Adjust `AuroraIntensity` (`0` to `1`, default `0.85`) to soften or amplify the aurora and glass rim highlight, or set
  `IsAuroraAnimated="False"` to hold a still frame.

## API reference

<!-- api: AuroraHero -->

## Accessibility

- The hero landmark is named from `Title` (falling back to `Label`). The product window is exposed as a group named by
  `WindowTitle`, with its inspection pane named `"Selected issue"`.
- The aurora canvas, specular rim overlay and inline keycap graphic are marked decorative (`AccessibilityView.Raw`); the
  secondary action button communicates `ShortcutKey` in its help text.
- A polite live region announces incoming reports, completed routing (key, team and owner) and primary-action
  confirmation.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` / `Shift+Tab` | Move between the primary action, secondary action and interactive triage rows (at 860 px and wider). |
| `Up` / `Down` / `Home` / `End` | Navigate triage rows inside the product window. |
| `Enter` / `Space` | Invoke a focused action button or select a triage row to inspect its routing reasons. |
| `ShortcutKey` (default `C`) | File a test issue while the hero is visible and focus is not inside a text field. |

## Motion

| Change | Full | Reduced | Off |
|---|---|---|---|
| Entrance | Word-by-word headline reveal, 12 px copy rise, rising aurora curtains and a 16° perspective tilt settle over 1.55 s | Gentle opacity fade without tilt or rise | Shown at once |
| Aurora curtains and rim | Seven beams sway on offset 16.5–24.5 s loops at 30 fps (`LiveLoop`, paused off-screen), phase-locked to the glass rim | Still composed frame | Still composed frame |
| Live auto-triage | Incoming reports drop in on `TriageInterval`, shimmer for `RouteDelay`, glide selection highlight and tick `AnimatedCounter`; pauses on window hover | Automatic timer pauses; manual filing routes in at most 600 ms | Automatic timer pauses; manual filing routes immediately |

## Responsive behavior

- Breakpoints follow the hero's own width: the display headline scales fluidly from 30 px to 56 px.
- Below 760 px (`:compact`) and 560 px (`:narrow`) outer gutters and vertical rhythm tighten; below 360 px
  (`:stack-actions`) the primary and secondary action buttons stack vertically at full width.
- Inside the frosted glass window, the right detail pane hides below 860 px, and the workspace sidebar, top status group
  and row metadata chips hide below 620 px so the triage titles stay readable on phones.

## Related

- `HeroSection` for Centered, Split (workflow) or Minimal hero variants with a custom `Media` slot.
- `HeroSignup` when the hero centers on an inline email signup form.
- `ZoomIntoUi` for zooming deeper into a product screen further down the landing page.
