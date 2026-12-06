---
title: Manifesto scroll
summary: A large-type editorial manifesto whose words illuminate and lock sentence by sentence as you scroll or scrub, ending in a self-drawing calligraphic signature.
---

<Demo name="Preview" />

## When to use

`ManifestoScroll` turns a founder's note, product philosophy or brand statement into a paced editorial reading moment.
Upcoming words rest in muted ghost ink, illuminate as the reading head sweeps across each sentence, lock into crisp
foreground ink while preserving marked accent phrases, and conclude with a calligraphic SVG signature and rising byline.

- **An About or Philosophy section** that states three to five concise product principles.
- **A launch manifesto or founder's letter** closing with a personal signature.
- **A standalone editorial card** driven by page scroll, mouse wheel, keyboard arrows or an interactive progress rail.

## When not to use

- **Long multi-paragraph articles or documentation**: use `Markdown`. This block is tuned for 30 to 60 words set in large
  display typography.
- **Feature tours paired with screenshots**: use `ScrollStory` or `ZoomIntoUi`.
- **Short customer quotes**: use `StudioPerspectives`.

## Usage

`ManifestoScroll` lives in `TKCode.Arc.Blocks.Marketing` (`UseArcBlocksMarketing()`, also included in the umbrella
`TKCode.Arc.Blocks` package via `UseArcBlocks()`). Inside a scrolling page, `TracksScroll` (`true` by default) maps
passage through the ancestor `ScrollViewer` onto `Progress` (`0` to `1`), pinning the stage smoothly whenever the block
is taller than the viewport.

```xml
<arc:ManifestoScroll Label="Manifesto"
                     AuthorName="Elena Vance"
                     AuthorRole="Founder, Northstar Studio" />
```

### Custom sentences and accent phrases

Assign `Sentences` to a list of `ManifestoSentence` items. Wrap any phrase in single asterisks (`*...*`) inside `Text`,
set `Highlight`, or populate `EmphasisWords` to keep key phrases glowing in the `Series1` highlight ink after a sentence
locks. Pass your own SVG path string to `SignaturePath` (supporting `M`, `L`, `C`, `S`, `Q`, `T`, `A` and `Z` commands)
to draw a custom signature, or set `SignaturePath`, `AuthorName` and `AuthorRole` to `null` to omit the closing sign-off.

```csharp
manifesto.Sentences =
[
    new ManifestoSentence("Software should feel *considered,* never merely assembled.", label: "Craft"),
    new ManifestoSentence("Every millisecond of hesitation is a *quiet tax* on attention.", label: "Speed"),
    new ManifestoSentence("Less noise, clearer defaults, and *nothing in the way.*", label: "Clarity")
];
manifesto.ActiveSentenceChanged += (_, e) => UpdateChapter(e.NewIndex, e.LockedCount);
manifesto.SignatureCompleted += (_, e) => ShowFollowUp(e.AuthorName);
```

### Scrubbing and programmatic control

Set `TracksScroll="False"` to drive `Progress` purely through two-way binding (such as an `arc:Slider`), mouse wheel,
clicking or dragging the trailing progress rail (`ShowProgressRail`), or keyboard shortcuts. Call
`JumpToSentence(index)` to move straight to a sentence and `Replay()` to reset progress to `0`, unlock all sentences and
clear the signature stroke.

## API reference

<!-- api: ManifestoScroll -->

## Accessibility

- The block is focusable (`Focusable="True"`) with Arc's lazy keyboard focus ring and is named from `Label`
  (`"{Label}, scroll to read"`).
- The entire manifesto text (stripped of asterisk markers) plus the signatory line is exposed as help text so assistive
  technology can read the full statement without scrubbing through scroll positions.
- Below full motion, scroll damping, word rise/tilt and lock presses turn off while sentences still illuminate cleanly
  with `Progress`.

### Keyboard

| Keys | Action |
|---|---|
| `Down` / `PageDown` / `Space` | Advance to the next sentence, or draw the signature to completion from the final sentence. |
| `Up` / `PageUp` | Move back to the previous sentence, or return to the start (`0`). |
| `Home` / `End` | Jump directly to the beginning (`0`) or full completion (`1`). |

## Motion

| Change | Full | Reduced | Off |
|---|---|---|---|
| Scroll progress smoothing | Critically damped spring (0.24 s visual duration) on a `LiveLoop` | Snaps immediately to `Progress` | Snaps immediately to `Progress` |
| Word reveal | Words rise 14 px and settle from up to ±2.2° tilt as the reading head sweeps through | Opacity illumination only, no offset or tilt | Opacity illumination only, no offset or tilt |
| Sentence lock | 20 ms staggered tactile press (94% rebound spring) as non-emphasized words settle from highlight to ink | Settles immediately | Settles immediately |
| Signature and byline | Stroke draws along its flattened path length with a live ink nib glint; byline rises 12 px | Draws along path length without nib glint or rise | Draws along path length without nib glint or rise |

## Responsive behavior

- Display typography scales fluidly with the block's width between 30 px and 64 px (line-height factor `1.18`) inside a
  920 px maximum content column.
- Below 640 px (`:compact`), outer padding tightens from `(48, 56)` to `(20, 32)`, the trailing progress rail shortens
  from 220 px to 132 px, and the numeric step counter above the rail hides.

## Related

- `ScrollStory` for pairing scroll-driven text steps with a pinned visual stage.
- `ZoomIntoUi` for flying a camera across a product interface as the reader scrolls.
- `Markdown` for long-form articles and technical writing.
