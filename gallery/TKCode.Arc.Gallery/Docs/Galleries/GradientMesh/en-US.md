---
title: Gradient mesh
summary: "A live mesh gradient editor and background renderer: drag colour points, tune spread and grain, drift seamlessly, and export as CSS or a 2400px PNG."
---

<Demo name="Preview" />

## When to use

`GradientMesh` combines a direct-manipulation mesh gradient editor with a zero-chrome ambient background renderer. Color
points paint from bottom to top as smoothstep radial lobes blended in linear light over `BaseColor`, finished with
optional film grain and a seamless 20-second Lissajous drift loop.

- **Creative tooling and theme studios**: let people sculpt bespoke multi-point gradients by dragging handles directly on the canvas, tuning spread and grain, picking from curated swatches or an HSV/hex popover, randomizing schemes, and exporting production-ready CSS or a high-resolution 2400 × 1600 PNG.
- **Hero banners and ambient surfaces**: switch `Mode="Background"` to strip every handle, border, and inspector away and run a live, pointer-transparent gradient behind headlines, cards, or onboarding screens.
- **State-reactive atmospheres**: swap `Points` or `BaseColor` in `Background` mode and watch points glide and recolor smoothly in OKLab behind your UI.

## When not to use

- **Static two-stop fills or subtle dividers**: an ordinary Avalonia `LinearGradientBrush` or `RadialGradientBrush` is lighter and simpler.
- **Photographic backdrops or video**: use `ArcImage` or `VideoSurface` when the visual is real footage or photography.
- **High-density data visualizations**: color meshes carry mood, not quantitative readings; use a chart control instead.

## Usage

`GradientMesh` ships in its own standalone package, `TKCode.Arc.GradientMesh`, so applications that do not need the mesh
renderer pay zero footprint. Install `TKCode.Arc.GradientMesh` and register it with `UseArcGradientMesh()` alongside
`UseArcControls()` inside `UseArc(...)`:

```csharp
AppBuilder.Configure<App>()
    .UseArc(arc => arc.UseArcControls().UseArcGradientMesh());
```

Placing `<arc:GradientMesh />` with no extra properties launches the full `Editor` experience preloaded with five
curated color points (`Ink`, `Iris`, `Vermillion`, `Apricot`, and `Rose`) over a warm cream base (`#F8EFE4`), 30% film
grain, live drift, draggable 44 px handles, a canvas onboarding hint, and the floating frosted-glass inspector.

```xml
<arc:GradientMesh Label="Hero gradient mesh"
                  BaseColor="#F8EFE4"
                  Grain="0.3"
                  IsAnimated="True"
                  Speed="1"
                  MaxPoints="8" />
```

### Editing interactions

In `Mode="Editor"` (the default):

- **Drag** any point handle across the canvas to reposition its color lobe (its drift holds still while dragged and eases smoothly back when released).
- **Double-click** empty canvas space to add a new point at that spot (up to `MaxPoints`, clamped between `2` and `8`); **single-click** empty canvas space to target `BaseColor` (`SelectedPointIndex = -1`).
- **Scroll** the mouse wheel over a point handle to expand or tighten its `Spread` (`0.15`–`1.2`), previewed by a live dashed reach ellipse.
- Use the **floating frosted-glass inspector** to switch between the selected point and `BaseColor`, pick from `Palette` (defaults to `DefaultPalette`'s 9 named swatches) or the custom HSV/hex picker, adjust `Spread` and `Grain`, toggle `Drift` (`IsAnimated`), remove a point (down to the 2-point minimum), run `Randomize`, **Copy CSS**, or **Save PNG**.
- `Hint` displays a subtle floating pill over the canvas until the first edit; set `Hint=""` to hide it from the start.

### Background mode

Set `Mode="Background"` to render the live mesh edge to edge with no handles, inspector, hint pill, border, corner
radius, or shadow. In `Background` mode the control sets `IsHitTestVisible="False"`, removes itself from the assistive
technology tree, and smoothly morphs existing points by slot whenever you replace `Points` or `BaseColor`.

<Demo name="BackgroundMode" />

Wrap a background mesh inside a clipped container (such as a rounded `Border` with a `Grid`) so it inherits the panel's
corners and sits cleanly behind ordinary controls:

```xml
<Border Height="360"
        CornerRadius="{arc:ArcDesignTokenResource RadiusPanel}"
        ClipToBounds="True">
    <Grid>
        <arc:GradientMesh Mode="Background"
                          BaseColor="#0B1026"
                          Grain="0.28"
                          Speed="0.7" />
        <StackPanel HorizontalAlignment="Center"
                    VerticalAlignment="Center"
                    Spacing="12"
                    Margin="32">
            <TextBlock Text="Atmosphere that moves with your layout."
                       FontSize="28"
                       FontWeight="Medium"
                       HorizontalAlignment="Center" />
        </StackPanel>
    </Grid>
</Border>
```

### Programmatic control and export

Bind or assign `Points` (ordered bottom to top), `BaseColor`, `Grain`, `IsAnimated`, `Speed`, `IsPaused`, and
`SelectedPointIndex` directly, or call `AddPoint`, `RemovePoint`, `Randomize`, and `GetSnapshot`. `Changed` fires with
an immutable `GradientMeshValue` snapshot after every saved edit.

For export, `ExportCss()` produces self-contained CSS (layered smoothstep `radial-gradient` stops, `@property` +
`@keyframes gradient-mesh-drift` at `20 / Speed` seconds with a `prefers-reduced-motion` guard, and an SVG `feTurbulence`
grain pseudo-element). `ExportPngBytes(width, height)` uses a pure-managed RFC 2083 24-bit RGB PNG encoder (defaulting
to `2400 × 1600`) with zero native codec dependencies, so it works identically on desktop, mobile, browser/WebAssembly,
and headless environments. `CopyCssAsync()` and `SavePngAsync()` also raise `Exported`; set `e.Handled = true` inside
`Exported` to supply custom save handling instead of opening the platform file picker.

```csharp
Mesh.BaseColor = Color.Parse("#0B1026");
Mesh.Points =
[
    new GradientMeshPoint(Color.Parse("#1D4ED8"), 0.16, 0.22, 0.72, "Cobalt"),
    new GradientMeshPoint(Color.Parse("#14B8A6"), 0.84, 0.24, 0.68, "Teal"),
    new GradientMeshPoint(Color.Parse("#8B5CF6"), 0.78, 0.82, 0.62, "Violet"),
    new GradientMeshPoint(Color.Parse("#6EE7B7"), 0.20, 0.80, 0.56, "Mint")
];

Mesh.Changed += (_, e) => SaveDesign(e.Value);
Mesh.Exported += (_, e) =>
{
    if (e.Format == GradientMeshExportFormat.Css && e.Css is not null)
    {
        LogCss(e.Css);
    }
    else if (e.Format == GradientMeshExportFormat.Png && e.PngBytes is not null)
    {
        LogPng(e.PngBytes.Length);
    }
};

GradientMeshValue snapshot = Mesh.GetSnapshot();
GradientMeshPoint? added = Mesh.AddPoint(0.5, 0.5, Color.Parse("#FF5F3A"), spread: 0.58, name: "Vermillion");
Mesh.RemovePoint(0);
Mesh.Randomize();

string css = Mesh.ExportCss();
byte[] png = Mesh.ExportPngBytes(width: 2400, height: 1600);
await Mesh.CopyCssAsync();
await Mesh.SavePngAsync();
```

### Best practices

**Do**

- Keep `Points` to 3–6 well-separated color lobes so blends stay luminous rather than muddy.
- Ensure text placed over a `Mode="Background"` mesh keeps WCAG contrast across the full drift loop (adapt `BaseColor` and point luminance to light and dark themes, or place copy on a translucent surface).
- Use `IsPaused="True"` or `Speed="0.4"`–`0.7` behind reading surfaces so background motion stays calm.
- Give custom `GradientMeshSwatch` and `GradientMeshPoint` entries readable `Name` values for screen readers.

**Avoid**

- Putting interactive handles in `Background` mode—use `Editor` when users should edit the mesh and `Background` for purely decorative backdrops.
- Running several full-screen animated meshes simultaneously on low-power devices when a single static or paused mesh suffices.

## API reference

<!-- api: GradientMesh -->

## Accessibility

- In `Editor` mode, `GradientMesh` exposes a `Group` named by `Label` (default `"Gradient mesh"`), an `Image` peer on
  the live canvas summarizing the point count, named colors, base color, and grain percentage, and a polite live region
  that announces drags, nudges, spread changes, additions, removals, randomization, and export outcomes.
- Each point handle is a `44 × 44 px` focusable `Button` with toggle state announcing its index, color name, percentage
  coordinates, and spread (for example, `"Point 1, Ink, 10% across, 92% down, spread 78%"`). Pointer focus draws no
  focus ring; keyboard focus shows a crisp ring distinct from the `AccentBrush` selection ring.
- The inspector's palette bar is an accessible roving-focus swatch group whose buttons announce each swatch's `Name`.
- In `Background` mode, the control and its canvas return `false` from `IsControlElement` and `IsContentElement`, hiding
  the decorative gradient cleanly from screen readers.
- When `ReduceTransparency` is enabled, the floating glass inspector automatically switches to an opaque surface.

### Keyboard interactions

| Key | Action |
|---|---|
| Tab / Shift+Tab | Moves through the point handles and the inspector controls. |
| Arrow keys (on a point handle) | Nudges the point by `1%` of the canvas (`Shift` moves by `10%`; `Alt` moves by `0.25%`). |
| `+` / `-` or `]` / `[` (on a point handle) | Increases or decreases the point's `Spread` by `5%`. |
| Delete / Backspace (on a point handle) | Removes the focused point when more than two points remain. |
| Escape (on a point handle) | Selects `BaseColor` (`SelectedPointIndex = -1`) and moves focus to the inspector target button. |
| Enter or Space (on a point handle) | Selects that point. |
| Arrow keys / Home / End (in swatch bar) | Moves through the palette swatches and applies the chosen color immediately. |

## Motion

- One shared `LiveLoop` drives critically damped position/spread/bloom springs, OKLab color chases, and a seamless
  20-second Lissajous drift orbit (`20 / Speed` seconds per loop), writing into double-buffered reusable bitmaps with
  zero per-frame allocations and translating handles via `TranslateTransform` without triggering layout.
- Newly added points bloom smoothly from zero reach; removed points shrink away cleanly; `Randomize()` and live
  `Background` updates morph every point's position, spread, and OKLab color into place.
- Holding a point handle smoothly eases its own drift to zero so it tracks the pointer accurately, then releases it back
  into the orbit on drop.
- Under reduced or off motion, drift stops, the inspector's Drift switch disables, and edits, randomization, and palette
  updates settle immediately.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Lissajous drift | Continuous 20 s seamless loop (`20 / Speed` s) | Still frame (Drift toggle disabled) | Still frame (Drift toggle disabled) |
| Drag, recolor, add, remove | Critically damped springs and OKLab color chase | Updates immediately | Updates immediately |
| `Randomize` / `Background` swap | Morphs points, spread, base and colors smoothly | Updates immediately | Updates immediately |
| Canvas hint dismissal | Fades out cleanly | Hides immediately | Hides immediately |

## Responsive behavior

- In `Editor` mode, `GradientMesh` maintains a `16:9` stage aspect ratio on containers `640 px` wide or wider (minimum
  height `280 px`) with the frosted-glass inspector floating along the bottom edge.
- Below the `640 px` compact breakpoint (`:compact`), the stage shifts to a `1:1` square canvas (minimum `220 px` in
  compact density), the inspector docks cleanly underneath on an opaque surface, and the swatch bar wraps onto its own
  row so touch targets stay comfortable.
- In `Background` mode, the mesh stretches edge to edge to whatever bounds its parent gives it, debouncing render-buffer
  resizes gently as the window resizes.

## Related

- `GlassCard` draws a frosted-glass panel with specular edge lighting over live backdrops such as a `GradientMesh`.
- `VideoSurface` plays a muted looping video behind controls when real motion footage is needed.
- `InfiniteMoodboard` presents an endless throwable canvas of photos and visual studies.

| Component | Choose it when |
|---|---|
| `GradientMesh` | Live editable multi-point mesh gradients or smooth animated color backdrops |
| `GlassCard` | Translucent frosted-glass foreground surfaces placed over rich scenes |
| `VideoSurface` | Looping video footage behind UI overlays |
| `InfiniteMoodboard` | Free-roaming spatial photo and reference canvas |
