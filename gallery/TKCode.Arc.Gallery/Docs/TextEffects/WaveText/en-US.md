---
title: Wave text
summary: Display text whose letters ride a springy travelling wave on hover, viewport entry, or programmatic playback.
---

<Demo name="Preview" />

## When to use

`WaveText` adds a tactile, physical wave to a short headline or statement. Each grapheme rides its own spring or gravity
body, lifting and tinting toward `WaveForeground` in OKLab before settling back to `Foreground`. It belongs on expressive
surfaces where a pointer passing across the headline should feel alive without delaying reading.

- **A product hero or campaign headline**: a short statement at the top of a landing page that sweeps once as it enters
  view and ripples whenever the pointer crosses it.
- **A celebration or milestone title**: "Launch day is here" or "10,000 workspaces shipped", where `Bounce` or `Scatter`
  gives the headline playful weight.
- **An interactive brand mark or wordmark**: a short title in an about dialog or splash header set to `Trigger="Hover"`
  so it stays quiet until touched.
- **A guided trigger in a showcase**: paired with `Trigger="Manual"` and `Play()` so a step change or button click sends
  a single wave through the heading.

## When not to use

- **A calm first-frame entrance for an onboarding or setup screen**: use `TextReveal`. Its words rise once out of a clip
  and rest permanently without reacting to hover.
- **Section headings revealed on scroll down a long page**: use `InViewTitle`.
- **A status line showing ongoing background work**: use `TextShimmer`, which loops gently while work runs.
- **A short label whose wording changes between states**: use `TextMorph`, which pairs shared letters between old and
  new text.
- **Long paragraphs, body copy, or form labels**: use `TextBlock`. Per-letter physics on dense text distracts the eye
  and adds visual noise while reading.

## Usage

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:WaveText Text="Motion that answers every gesture"
                  Level="H1" />
</UserControl>
```

`WaveText` derives from Avalonia's `Control` and draws directly in one control. Text is segmented into Unicode grapheme
clusters (so combining marks, emoji, and CJK characters stay intact), shaped once into cached `TextLayout` runs, and
driven with zero per-frame heap allocations on Core's `LiveLoop`. Words wrap as whole words, `\n` forces a line break,
and `ClipToBounds` defaults to `False` so lifting or scattering letters are never cut off at the top edge.

### Anatomy

1. **Text** (`Text`): the displayed headline or short paragraph. Words wrap cleanly within the available width, and CJK
   punctuation stays attached to its neighbors.
2. **Level** (`Level`): `H1`, `H2` (default), `H3`, or `Paragraph`. Headings use display type, medium weight, and tight
   leading (`1.1`); `Paragraph` uses body type, regular weight, and `1.4` leading.
3. **Physics variant** (`Variant`): `Wave` (default), `Bounce`, or `Scatter`, determining each letter's displacement,
   tilt, and squash-and-stretch profile.
4. **Color lift** (`WaveForeground`): the brush letters tint toward in OKLab at the peak of their lift (the theme's
   `Accent` by default), smoothly returning to `Foreground` as each letter settles.
5. **Hit envelope**: a transparent fill across the whole bounds so pointer movement between strokes never drops hover
   tracking.

### Variants

Pick the physics style with `Variant`:

- `Wave` (default): a smooth travelling vertical spring (`Amplitude` in em) with a subtle directional tilt that leans in
  the direction the wave is moving.
- `Bounce`: a gravity-driven hop that stretches slightly in flight and lands on the baseline with a damped squash before
  settling.
- `Scatter`: a deterministic upward scatter with rotation that springs each letter back into alignment.

<Demo name="Variants" />

### Amplitude, stagger and timing

`Amplitude` controls the peak vertical lift as a fraction of `FontSize` (default `0.4` em). `Stagger` sets the delay
between neighbouring letters as the wave travels (default `32 ms`), and `Delay` waits before the in-view entrance sweep
starts.

```xml
<arc:WaveText Text="Release notes for spring"
              Level="H2"
              Variant="Bounce"
              Amplitude="0.45"
              Stagger="0:0:0.028" />
```

Keep `Amplitude` between `0.25` and `0.6` em so tall letters stay legible while airborne and leave enough top margin in
the parent container so lifted glyphs do not collide with controls above.

### Triggers and color lift

`Trigger` selects what starts the wave:

- `Both` (default): sweeps once from letter 0 when at least 60% of the control enters the viewport, and ripples on
  pointer hover or touch drag.
- `Hover`: ripples only on pointer hover or touch drag.
- `InView`: sweeps once on viewport entry and ignores the pointer afterwards.
- `Manual`: runs only when `Play()` or `Play(int from)` is called from code.

When a pointer first enters the text, the ripple travels across the whole line from the hovered letter. Moving along the
letters afterwards sends a short local swell (`reach: 2`) that follows the pointer or finger without over-pumping letters
you linger on. Set `WaveForeground` to `{x:Null}` or the same brush as `Foreground` to keep the text a single color
throughout the wave.

```xml
<arc:WaveText Text="Hover to send a ripple"
              Level="H2"
              Trigger="Hover"
              WaveForeground="{arc:ArcDesignTokenResource Foreground}" />
```

### Programmatic playback

Call `Play()` to sweep from the first letter, or `Play(int from)` to originate a wave outward from any zero-based letter
index. `IsPlaying` is `true` while any letter is in motion or waiting on a scheduled kick.

```csharp
headline.Play();
headline.Play(from: 6);
```

Changing `Variant` resets any in-flight motion to rest; call `Play()` right after if you want to preview the new style
immediately.

## API reference

<!-- api: WaveText -->

## Accessibility

- The control exposes `AutomationControlType.Text` and sets `AutomationProperties.Name` to the full plain `Text` once
  (with line breaks collapsed to spaces), so screen readers read the complete sentence rather than individual letters.
- Heading levels set `AutomationProperties.HeadingLevel` (`H1` to 1, `H2` to 2, `H3` to 3); `Paragraph` sets no heading
  level.
- `WaveText` is not focusable and has no keyboard interaction, so it never adds an unexpected tab stop.
- Color tinting during flight is purely decorative; resting contrast always comes from `Foreground` against its surface.

## Motion

- Entering the text sends a full-line wave from the pointer letter; sliding across letters sends a tight local swell
  following the pointer or touch drag.
- Each letter integrates on a single zero-allocation `LiveLoop` that stops automatically as soon as every letter settles.
- `Wave` uses a damped vertical and rotational spring; `Bounce` uses gravity, floor restitution, and a baseline squash
  spring; `Scatter` applies a deterministic per-letter hash impulse and softer return spring.
- Both `Reduced` and `Off` motion levels disable all wave physics, hover ripples, viewport sweeps, and `Play()` calls,
  rendering static text at rest.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Enters viewport (60% visible) | Sweeps from letter 0 after `Delay` (when `InView` or `Both`) | Static text at rest | Static text at rest |
| Pointer enters text | Full-line wave from the hovered letter (when `Hover` or `Both`) | Static text at rest | Static text at rest |
| Pointer moves or touch drags | Local swell follows the active letter | Static text at rest | Static text at rest |
| `Play()` / `Play(from)` | Outward wave from the chosen letter | No-op | No-op |
| `Variant` changes | Resets letters to rest | Static text at rest | Static text at rest |

## Responsive behavior

- `WaveText` wraps whole words cleanly within its available width and preserves explicit `\n` line breaks. Set
  `MaxWidthInChars` above `0` to cap the line measure in `"0"` glyph widths (`0` disables the cap by default).
- CJK text wraps between characters while keeping opening and closing punctuation attached to the right neighbor.
- On touch screens, pressing and dragging along the headline ripples letters under the finger; lifting the finger clears
  the active letter so the next tap starts a fresh full-line wave.
- Leave vertical breathing room above the headline equal to roughly `Amplitude × FontSize` so rising letters stay inside
  cards or scroll containers cleanly.

## Related

- `TextReveal` for a calm one-shot word entrance at the top of a screen.
- `InViewTitle` for section titles that reveal as the reader scrolls.
- `TextMorph` for short labels that transition between two states letter by letter.
- `TextShimmer` for status lines indicating ongoing work.

| Component | Choose it when |
|---|---|
| `TextReveal` | A headline should rise in once on load and stay still afterwards |
| `InViewTitle` | A section title reveals as it scrolls into view |
| `TextMorph` | A short status label changes wording in place |
| `TextShimmer` | A status line loops subtly while background work runs |
