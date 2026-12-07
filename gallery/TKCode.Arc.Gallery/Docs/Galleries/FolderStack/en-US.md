---
title: Folder stack
summary: A folder that falls open and fans its photos out like a hand of cards, with a fly-out preview.
---

<Demo name="Preview" />

## When to use

`FolderStack` renders an interactive folder with photos peeking above its frosted glass front flap. Hovering or clicking
swings the front flap open in 3D perspective while the files fan out into an arc like a hand of cards. Hovering or
focusing a card lifts it and nudges its neighbours apart; clicking a card flies it into a centred preview behind a
blurred scrim while the rest settle back into the folder.

- **Hero and empty states**: show what a folder, album, or project holds at a glance.
- **Attachment previews**: give a compact set of image attachments a tactile, playful reveal.
- **Portfolios and moodboards**: present a curated bundle of visual studies without filling the page with a grid.

## When not to use

- **Dense file managers**: for scanning or sorting many files, use a `Table`, `DataGrid`, or `PhotoGrid`.
- **Large collections**: more than about seven files crowds the fan; use `LightboxGallery` or `PhotoGrid` instead.
- **Non-image files without thumbnails**: cards are designed for visual artwork or photo thumbnails.

## Usage

`FolderStack` lives in the `TKCode.Arc.Special` package. Register it with `UseArcSpecial()` (or selectively with
`UseFolderStack()`) alongside `UseArcControls()` inside `UseArc(...)`:

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcSpecial());
```

Write `FolderStackItem` entries directly inside `<arc:FolderStack>` (`Items` is the content property), or bind
`ItemsSource` to a collection of `FolderStackItem`s, `ImageSource`s, `Uri`s, or path strings. Set `Height` to change the
stage height (default `400`).

```xml
<arc:FolderStack Label="Moodboard" Height="400">
    <arc:FolderStackItem Id="chair"
                         Title="lounge-chair.jpg"
                         Alt="Oak lounge chair"
                         ImageSource="https://example.com/photos/lounge-chair.jpg" />
    <arc:FolderStackItem Id="lamp"
                         Title="ceramic-lamp.jpg"
                         Alt="Ceramic lamp"
                         ImageSource="https://example.com/photos/ceramic-lamp.jpg" />
    <arc:FolderStackItem Id="throw"
                         Title="linen-throw.jpg"
                         Alt="Linen throws"
                         ImageSource="https://example.com/photos/linen-throw.jpg" />
</arc:FolderStack>
```

### Hover, pinning and preview control

- `OpenOnHover` (default `true`) opens the folder when a mouse pointer enters the folder body and closes it when the
  pointer leaves the stage, unless the folder was clicked open (`Open()` or clicking the trigger pins it open). Touch
  and keyboard always toggle via tap or activation.
- `MaxVisible` (default `5`, clamped `1`–`12`) limits how many visible files fan out at once while the bottom label
  counts all visible files.
- `IsOpen` and `SelectedItem` support two-way binding and pair with `OpenChanged`, `SelectionChanged`, and
  `ItemInvoked`, plus programmatic `Open()`, `Close()`, `Toggle()`, `OpenPreview(item)`, and `ClosePreview()`.

### Performance

- All cards, the back plate, and the frosted glass flap are arranged once and animated solely with transform matrices in
  a single shared spring loop that sleeps as soon as every channel settles — zero layout passes and zero heap
  allocations per frame.
- Card visuals are pooled up to `MaxVisible`, images decode asynchronously through `ArcImage`, and the compositor
  backdrop blur relaxes its volatile cache when idle and turns off completely when hidden or under `ReduceTransparency`.

## API reference

<!-- api: FolderStack -->

<!-- api: FolderStackItem -->

## Accessibility

- The folder trigger exposes `Button` with `ExpandCollapse` state, named by `Label` and the total visible file count
  (for example `"Moodboard, 7 files"`).
- Peeking cards are excluded from focus and hit-testing while the folder is closed; once open, each enabled card is a
  focusable `Button` named `"Preview {Title}"` (customizable via `PreviewLabelFormat`).
- Opening a preview moves keyboard focus to the close button (`CloseLabel`, default `"Close preview"`); closing returns
  focus to that file's card.

### Keyboard interactions

| Key | Action |
|---|---|
| Enter / Space (on folder) | Opens or closes the folder. |
| Tab | Moves through the fanned file cards once the folder is open. |
| Left / Right (or Up / Down) | Moves focus between enabled cards in the hand; the focused card lifts and nudges its neighbours. |
| Enter / Space (on a card) | Opens the file in the fly-out preview and focuses the close button. |
| Escape | Closes the preview and returns focus to its card; pressed again, closes the folder and returns focus to the trigger. |

## Motion

- The frosted front flap hinges open in 3D perspective (`-34°` at `520 px` perspective) on a slightly bouncy spring
  while cards fan out from the middle outward with a `35 ms` stagger per step.
- Hovering or focusing a card lifts it `16 px`, scales it `1.06×`, and nudges neighbouring cards apart by `3.5°`.
- Clicking a card flies it to the centre on the morph spring (`z-index` above the scrim) while other cards tuck back into
  the folder; closing reverses both motions seamlessly from any mid-flight pose.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Open / close & hover lift | Velocity-preserving springs with centre-outward stagger | Snaps immediately | Snaps immediately |
| Preview fly-out & scrim | Morph spring + blurred scrim fade | Card snaps; scrim fades quickly | Instant |

## Responsive behavior

- Fan radius and card scale track the stage width down to `55%` on narrow viewports so the fanned hand fits cleanly on
  compact widths (`320 px`).
- Preview scale automatically shrinks to fit narrow or short stages while keeping room for the file title underneath.
- Hover opening applies only to mouse pointers; touch taps the folder to open and taps a card to preview.

## Related

- `LightboxGallery` opens a masonry grid of photos into a full-screen zoomable viewer.
- `PhotoGrid` lays out larger photo sets in justified rows or masonry columns.
- `InfiniteMoodboard` pans an endless two-dimensional canvas of visual studies with momentum.
