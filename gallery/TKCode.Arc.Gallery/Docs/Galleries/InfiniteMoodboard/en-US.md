---
title: Infinite moodboard
summary: An endless 2D canvas of photos you can throw around with momentum, where a click smoothly grows any photo to fill the frame.
---

<Demo name="Preview" />

## When to use

`InfiniteMoodboard` arranges a collection of photos and visual studies across a boundless two-dimensional plane that
wraps seamlessly in every direction. Dragging and releasing throws the canvas with momentum; each tile carries a
deterministic depth so tiles trail and lean subtly as you pan. Clicking or activating any tile expands it in a single
continuous spring morph to fill the frame, blurs and dims the board behind it, and flies the photo back to its exact
live slot on close.

- **Creative references and mood boards**: exploratory walls of photography, materials, palettes, and sketches that invite roaming rather than reading top to bottom.
- **Editorial showcases and portfolios**: visual archives where visitors discover work spatially and inspect pieces full frame without leaving the canvas.
- **Design direction reviews**: curated sets of studies (with or without external images, backed by `AccentColor` procedural compositions while images load).

## When not to use

- **Ordered lists or searchable catalogs**: an infinite wraparound plane has no clear start or end; use `PhotoGrid` or a filterable grid when order matters.
- **Full-window lightbox with deep zoom**: if visitors need pinch-to-zoom and pan inside an individual high-resolution photograph, use `LightboxGallery`.
- **A few product angles beside copy**: for a fixed strip of thumbnails around one item, use `ProductGallery`.

## Usage

`InfiniteMoodboard` lives in the `TKCode.Arc.Special` package. Register it with `UseArcSpecial()` alongside
`UseArcControls()` inside `UseArc(...)`:

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcSpecial());
```

Write `MoodboardItem` entries directly inside `<arc:InfiniteMoodboard>` (`Items` is the content property), or assign an
`IList<MoodboardItem>` (including an `ObservableCollection<MoodboardItem>`) in code or via binding. Give the board an
explicit height or place it in a stretched `Grid` cell.

```xml
<arc:InfiniteMoodboard Height="420"
                       Label="Studio references"
                       CellWidth="200"
                       CellHeight="220"
                       Gap="18">
    <arc:MoodboardItem Id="kiln"
                       Title="Kiln glaze No. 4"
                       Caption="Stoneware test tile fired in reduction."
                       ImageSource="https://example.com/studio/kiln.jpg"
                       AccentColor="#C96A4B"
                       AspectRatio="0.78" />
    <arc:MoodboardItem Id="harbour"
                       Title="Harbour dusk"
                       Caption="Sodium streetlamps across slack tide."
                       ImageSource="https://example.com/studio/harbour.jpg"
                       AccentColor="#2E4A7D"
                       AspectRatio="1.48" />
    <arc:MoodboardItem Id="arcade"
                       Title="Limestone arcade"
                       Caption="Afternoon shadows along the cloister."
                       AccentColor="#C9A97E"
                       AspectRatio="0.72" />
</arc:InfiniteMoodboard>
```

Each `MoodboardItem` displays its `ImageSource` once decoded and fades it smoothly over a deterministic editorial
composition tinted by `AccentColor` (so cards look composed immediately even when `ImageSource` is omitted or still
loading). Setting `AspectRatio` (width divided by height) sizes each tile accurately before its image arrives; when left
at `0`, the tile adopts the loaded image's natural ratio or a deterministic editorial ratio. Setting `IsEnabled="False"`
dims a tile and excludes it from activation and keyboard focus; `IsVisible="False"` removes it from tiling altogether.

### Grid spacing and momentum

- `CellWidth` (default `200`, clamped `48`–`800`) and `CellHeight` (default `220`, clamped `48`–`800`) define the
  bounding slot of each tile on the toroidal grid, while `Gap` (default `18`, clamped `0`–`160`) guarantees minimum
  clearance between neighbors so tiles never overlap anywhere on the plane.
- `Friction` (default `0.94`, clamped `0.5`–`0.995`) sets the per-60Hz-frame momentum retention while coasting after a
  drag fling. Higher values glide farther before settling; lower values stop briskly.
- The board tiles items modulo a deterministic row stride chosen to maximize spacing between repeats, and mounts only
  the visible cells plus an overscan ring in a recycled tile pool so panning arbitrarily far allocates no new controls.

### Expanding and inspecting photos

`SelectedItem` holds the currently expanded `MoodboardItem` (or `null` on the board) and supports two-way binding.
Clicking a tile raises `ItemInvoked` (carrying `Item` and `Index`) and, when `IsZoomEnabled` is `true` (default),
expands that tile and raises `SelectionChanged` (carrying `OldItem` and `NewItem`). `ShowCaptions` (default `true`)
controls the floating title and caption pill beneath the expanded photo.

You can also drive inspection and camera navigation from code with `Open(item)`, `Close()`, `PanBy(delta)`, and
`ResetView()`:

```csharp
Board.SelectionChanged += (_, e) =>
{
    StatusText.Text = e.NewItem is { } item ? $"Viewing {item.Title}" : "Board";
};
Board.ItemInvoked += (_, e) =>
{
    LogInvoke(e.Index, e.Item.Id);
};

Board.Open(featuredItem);
Board.Close();
Board.PanBy(new Vector(240, -120));
Board.ResetView();
```

### Best practices

**Do**

- Provide at least 8–12 distinct `MoodboardItem` entries so repeats stay far apart across typical viewport sizes.
- Mix portrait, square, and landscape `AspectRatio` values to give the staggered grid a natural editorial rhythm.
- Supply `Title` (and optionally `Caption`) on every item so the expanded caption bar and screen readers describe each piece.
- Pair a `ResetView()` button with free-roaming boards so visitors can always glide back to the origin.

**Avoid**

- Using only two or three items on a large viewport, which makes toroidal repetition obvious.
- Omitting `Height` inside an unconstrained `StackPanel`; give the board a clear height or stretch it inside a `Grid`.
- Setting `Friction` close to `0.995` in small frames where long coasting feels hard to stop.

## API reference

<!-- api: InfiniteMoodboard -->

## Accessibility

- The board exposes itself as a `Group` named by `Label` (default `"Moodboard"`) with help text `"Pannable board"`. A
  polite live region announces the active photo whenever an expanded view opens or switches.
- Every visible, enabled tile is a focusable `Button` named by its `Title` (falling back to `Caption`, `Id`, or
  `"Photo N"`). Disabled items are skipped during keyboard navigation, and hidden items are excluded from the tree.
- Pointer focus draws no focus ring; keyboard focus displays the shared focus ring around the active tile or expanded
  photo card.
- Expanding a photo moves focus to the expanded card (`Close`, `Previous photo`, and `Next photo` buttons are also
  accessible); closing returns focus to the photo's home tile on the board.

### Keyboard interactions

| Key | Action |
|---|---|
| Arrow keys (on board) | Glides the board by one cell in that direction and moves focus to the neighboring enabled tile. |
| Home (on board) | Resets the view to `(0, 0)` and focuses the tile closest to the center. |
| End (on board) | Glides to and focuses the last enabled item in `Items`. |
| Enter or Space | On a focused tile, invokes and expands it; on the expanded photo card, closes it. |
| Left / Right (expanded) | Steps to the previous or next enabled photo. |
| Home / End (expanded) | Jumps to the first or last enabled photo. |
| Escape (expanded) | Closes the expanded photo and returns focus to its tile. |

## Motion

- Dragging tracks the pointer directly; releasing projects the flick velocity (capped at 4200 px/s) through
  frame-rate-independent exponential momentum controlled by `Friction`.
- Each cell receives a deterministic parallax depth (`0.72`–`1.28`), creating gentle depth trailing and velocity-driven
  tile lean (up to ±2.4°) during fast pans, plus a subtle `1.022×` hover lift — applied via per-frame `MatrixTransform`
  with zero layout passes.
- Expanding morphs the photo from its live tile rectangle to fill the frame on a `0.44 s` visual spring (bounce `0.04`)
  while the board recedes (`0.965×`), blurs (up to `6 px`), and dims behind the scrim. Closing flies it cleanly back to
  its live tile on a critically damped `0.38 s` spring.
- Dragging the expanded photo downward scales it slightly and clears the backdrop; past `88 px` or flicked above
  `480 px/s` it closes, otherwise it springs back (`0.28 s`).

| Change | Full | Reduced | Off |
|---|---|---|---|
| Drag and fling | Momentum coasting, depth parallax trailing and subtle velocity tilt | Direct pan with no coasting, parallax or tilt | Direct pan with no coasting, parallax or tilt |
| Open and close | Shared-element spring morph from and back to the live tile | Crossfades in place (fast tween) | Opens and closes immediately |
| Pull-down cancel / `ResetView` | Springs back or glides smoothly to origin | Snaps immediately | Snaps immediately |

## Responsive behavior

- `InfiniteMoodboard` fills the width and height its layout grants, with a minimum height of `240 px`. Place it in a
  stretched `Grid` cell or set an explicit `Height`.
- Only tiles overlapping the viewport plus a small overscan ring are mounted; resizing the window expands or trims the
  reusable pool automatically.
- Below `520 px` wide, the expanded photo switches to tighter compact margins so the image keeps room on phones and
  narrow panes.
- Pointer dragging, touch dragging, and two-axis wheel or trackpad panning all roam the board; while expanded, vertical
  dragging pulls down to dismiss.

## Related

- `LightboxGallery` opens photos from a uniform thumbnail grid into a full-window zoomable lightbox.
- `PhotoGrid` lays out photos of mixed aspect ratios in justified rows or masonry columns without wrapping infinitely.
- `CoverFlow` arranges square or portrait covers in a 3D perspective shelf.
- `GradientMesh` provides a live interactive mesh gradient editor and ambient background renderer.

| Component | Choose it when |
|---|---|
| `InfiniteMoodboard` | Free-roaming spatial exploration across an endless canvas |
| `LightboxGallery` | Finite photo grid with full-window zoom and pan |
| `PhotoGrid` | Ordered photos of mixed shapes that reflow cleanly |
| `CoverFlow` | Sequential covers browsed one by one in perspective |
