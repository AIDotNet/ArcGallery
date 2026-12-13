---
title: Changelog
---

# Changelog

All notable changes to TKCode.Arc, newest first. Versions follow [Semantic Versioning](https://semver.org/). From 1.0.0 on, breaking API changes come only with a new major version; earlier `-preview` versions could change the API
between releases. The same list is kept in `CHANGELOG.md` in the repository.

NuGet packages published with each release: `TKCode.Arc`, `TKCode.Arc.Core`, `TKCode.Arc.Foundation` (from 0.3.2), `TKCode.Arc.Fonts` and
`TKCode.Arc.Icons.Lucide`, `TKCode.Arc.Blocks`, `TKCode.Arc.AdvancedCharts`, `TKCode.Arc.Special`, `TKCode.Arc.Workflow`, `TKCode.Arc.Dock` (from 0.4.0-preview.2), `TKCode.Arc.Themes.Pixel`, `TKCode.Arc.Themes.Corners`, `TKCode.Arc.Mobile`, `TKCode.Arc.Terminal`, `TKCode.Arc.Audio`, `TKCode.Arc.Audio.Native`, `TKCode.Arc.Audio.Browser`, `TKCode.Arc.Templates` (from 0.4.0-preview.6), `TKCode.Arc.Pdf`, `TKCode.Arc.Pdf.Native` and `TKCode.Arc.Pdf.Browser` (from 1.0.0), `TKCode.Arc.Video`, `TKCode.Arc.Video.Native` and `TKCode.Arc.Video.Browser` (from 1.1.0-preview.1), `TKCode.Arc.Markdown` and `TKCode.Arc.Highlighting` (from 1.1.1), `TKCode.Arc.Ribbon` (from 1.2.0), `TKCode.Arc.StreamMark`, `TKCode.Arc.StreamMark.TextMate`, `TKCode.Arc.StreamMark.RaTeX` and `TKCode.Arc.StreamMark.Mermaid` (from 1.3.0-preview.3), `TKCode.Arc.Editor`, `TKCode.Arc.Editor.Controls` and `TKCode.Arc.Editor.Lsp` (from 1.3.2-preview.1), `TKCode.Arc.QrCode` (from 1.3.2-preview.8), `TKCode.Arc.Monarch`, `TKCode.Arc.DataGrid`, `TKCode.Arc.RichTextEditor`, `TKCode.Arc.Special.Ai`, `TKCode.Arc.Blocks.Core`, `TKCode.Arc.Blocks.App`, `TKCode.Arc.Blocks.Ai`, `TKCode.Arc.Blocks.Analytics`, `TKCode.Arc.Blocks.Screens` and `TKCode.Arc.Blocks.Marketing` (from 1.3.3-preview.11), `TKCode.Arc.GradientMesh` (from 1.3.3-preview.12). Also, as previews that follow the main version: `TKCode.Arc.Graphics3D`, `TKCode.Arc.Graphics3D.WebGpu`, `TKCode.Arc.Graphics3D.Controls` and `TKCode.Arc.Graphics3D.Browser` (from 1.2.0-preview.3).

## 1.3.4-preview.6 (2026-12-13)

A patch preview adding `VirtualizingUniformWrapPanel` and `LazyValueField` for high-density live parameter screens, fixing `Dialog` backdrop blur artifacts and stale backgrounds during theme switches, hardening `StreamMark` narrow-table streaming boundaries, and completing the deeper lazy template-part optimization pass across `Input` and the `Field` family. No breaking API changes. Install it with `--version 1.3.4-preview.6` (or `--prerelease`).

### Added

- `VirtualizingUniformWrapPanel` (`TKCode.Arc`): responsive multi-column `VirtualizingPanel` (`UseVirtualizingUniformWrapPanel()`, `VirtualizingUniformWrapPanelTokens`) driven by `EffectiveViewportChanged` with container recycling, adaptive (`MinItemWidth`, `MinColumns`, `MaxColumns`) or fixed (`Columns`) column layouts, uniform `ItemHeight`, `OverscanRows`, 2D keyboard navigation, and shared outer `ScrollViewer` support ([#264](https://github.com/AIDotNet/TKCode.Arc/issues/264), PR [#270](https://github.com/AIDotNet/TKCode.Arc/pull/270)).
- `LazyValueField` (`TKCode.Arc`): zero-editor-at-rest value field (`UseLazyValueField()`, `LazyValueFieldTokens`, `LazyValueCommitMode`, `LazyValueChangedEventArgs`, `LazyValueCommittedEventArgs`, `LazyValueFieldEditContext`) that renders lightweight display text while idle, lazily mounts a default editor or custom `EditorTemplate` only while editing, supports `Immediate`/`Deferred` batch commit (`IsDirty` / `:dirty`, `Commit()`, `Revert()`), defaults `AnimateExternalUpdates` to `false` for 1 Hz polling while protecting active edits and dirty drafts, and provides an `IsReadOnly` fast path ([#264](https://github.com/AIDotNet/TKCode.Arc/issues/264), PR [#270](https://github.com/AIDotNet/TKCode.Arc/pull/270)).

### Fixed

- `ModalBackdrop` / `Dialog` (`TKCode.Arc.Core`): switched backdrop capture from 48-DPI `RenderTargetBitmap.Render` to a 96-DPI `VisualBrush` scaled capture over resolved ancestor window opaque background fills, eliminating Avalonia.Skia non-96-DPI `_postTransform` ghosting/doubled edges and sharp-text bleed-through behind blurred dialogs ([#265](https://github.com/AIDotNet/TKCode.Arc/issues/265), PR [#267](https://github.com/AIDotNet/TKCode.Arc/pull/267)).
- `ModalStack` / `ModalPresence` / `ThemeSwitcher` (`TKCode.Arc.Core`, `TKCode.Arc`): subscribed `ModalStack` to `ArcThemeManager.StateChanged`, `ActualThemeVariantChanged`, and `ResourcesChanged` to recapture `ModalBackdrop` on theme switches (including a settle recapture after `ArcBrushTransition` completes), invalidated cached `ReduceTransparency`, raised `ThemeSwitcherSnapshot` `ZIndex` above open modal hosts, and synchronized backdrop refresh before playing the reveal transition ([#266](https://github.com/AIDotNet/TKCode.Arc/issues/266), PR [#267](https://github.com/AIDotNet/TKCode.Arc/pull/267)).
- `StreamMark` (`TKCode.Arc.StreamMark`): replaced `Rune.GetRuneAt` with bounded `Rune.DecodeFromUtf16` (and backed `FirstDifference` off trailing high surrogates) so streamed chunks split mid-surrogate pair no longer throw `ArgumentException`, and backed `TextRunCache.InvalidateFrom` across `\r\n` boundaries on shrink/split ([#263](https://github.com/AIDotNet/TKCode.Arc/issues/263), PR [#268](https://github.com/AIDotNet/TKCode.Arc/pull/268)).

### Performance

- `Input` / `Field` / `FieldFrame` / `FieldTextBox` (`TKCode.Arc`): added opt-in `FieldLayout` chrome management so `PART_Label`, `PART_Description`, and `PART_Error` instantiate only on first non-empty text across `Field`, `Input`, `PasswordField`, `Textarea`, `SearchField`, `SearchBox`, and `PasswordStrength`; deferred `PART_Prefix` / `PART_Suffix` presenters and `AffixSpacing` binding in `FieldFrame` until non-null; lazily created `PART_Placeholder` (removing the per-instance `MultiBinding` and converters); and trimmed redundant per-instance `DynamicResource` setters—cutting a plain `Input` from 15 to 9 visual-tree descendants (−40%) and from 28–29 to 11 active `DynamicResource` subscriptions (−61%) ([#256](https://github.com/AIDotNet/TKCode.Arc/issues/256), PR [#269](https://github.com/AIDotNet/TKCode.Arc/pull/269)).

## 1.3.4-preview.5 (2026-12-11)

A patch preview adding `DateTimePicker` and `Calendar` year/month quick-pick, capping and scrolling long `ToastStack` notification bodies, switching `Tabs` to a `Grid` layout for scrollable tab pages, and trimming per-instance `FieldMessage` and `Input`/`Field` template overhead. No breaking API changes. Install it with `--version 1.3.4-preview.5` (or `--prerelease`).

### Added

- `DateTimePicker` (`TKCode.Arc`): standalone `DateTimePicker` control (`UseDateTimePicker()`, `DateTimePickerTokens`, `DateTimePickerSelectedDateTimeChangedEventArgs`) combining a `Calendar` and 12/24-hour `TimePicker`-style rolling columns, `Minute`/`Second` precision, `MinDateTime`/`MaxDateTime` clamping, `DisabledDates`, `DayDecorationProvider`, `Now`/`Clear`/`Confirm` draft workflow, responsive side-by-side and `:stacked` layouts, and `en-US`/`zh-CN`/`zh-TW` localization ([#254](https://github.com/AIDotNet/TKCode.Arc/issues/254), PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)).
- `Calendar` (`TKCode.Arc`): fast year/month quick-pick (`CalendarViewMode` `Day`/`Month`/`Year`, `Calendar.ViewMode`, 3×4 quick-pick grid, full keyboard navigation and `Escape` step-back, `MotionValue<double>` view transitions) ([#254](https://github.com/AIDotNet/TKCode.Arc/issues/254), PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)).

### Changed

- `DatePicker` (`TKCode.Arc`): opening the popup resets `Calendar.ViewMode` to `Day`, and `Escape` steps back from `Month`/`Year` quick-pick views before dismissing the popup ([#254](https://github.com/AIDotNet/TKCode.Arc/issues/254), PR [#261](https://github.com/AIDotNet/TKCode.Arc/pull/261)).
- `ToastStack` (`TKCode.Arc`): added `ToastStackTokenKind.MaxContentHeight` (default `240` px) and wrapped toast copy in a vertically scrollable `ScrollViewer` (PR [#260](https://github.com/AIDotNet/TKCode.Arc/pull/260)).
- `Tabs` (`TKCode.Arc`): switched `TabsTheme` root layout panel from a vertical `StackPanel` to a `Grid` (`RowDefinitions="Auto,*"`) so scrollable tab pages scroll out of the box ([#256](https://github.com/AIDotNet/TKCode.Arc/issues/256)).

### Performance

- `Input` / `Field` / `FieldMessage` (`TKCode.Arc`): lazily allocated `FieldMessage` internal collections and fast-pathed empty measure, replaced `PART_Label` `MultiBinding` with `HasVisibleLabel`, and trimmed redundant inherited `DynamicResource` setters ([#256](https://github.com/AIDotNet/TKCode.Arc/issues/256)).

## 1.3.4-preview.4 (2026-12-10)

A patch preview adding `SelectedItemBackground` and `SelectedItemForeground` to `FluidTabControl`, fixing shared localization catalog discovery during selective registration and `UseArcAuto()`, and updating StreamMark and template package dependencies. No breaking API changes. Install it with `--version 1.3.4-preview.4` (or `--prerelease`).

### Added

- `FluidTabControl` (`TKCode.Arc`): added `SelectedItemBackground` and inherited `SelectedItemForeground` matching `Tabs` ([#257](https://github.com/AIDotNet/TKCode.Arc/issues/257), PR [#258](https://github.com/AIDotNet/TKCode.Arc/pull/258)).

### Fixed

- Selective registration & `UseArcAuto()` (`TKCode.Arc.Foundation.Generators`): fixed shared localization catalog discovery for nested/prefixed XAML markup extensions so picker selective registration and `UseArcAuto()` register `PickerLangResources.Catalog` ([#255](https://github.com/AIDotNet/TKCode.Arc/issues/255), PR [#259](https://github.com/AIDotNet/TKCode.Arc/pull/259)).

### Changed

- Dependencies (`TKCode.Arc.StreamMark.TextMate`, `TKCode.Arc.StreamMark.Mermaid`, `TKCode.Arc.Templates`): updated `TextMateSharp` / `TextMateSharp.Grammars` to `3.0.1`, `Svg.*` managed packages to `5.2.5`, and template DI defaults.

## 1.3.4-preview.3 (2026-12-09)

A patch preview delivering a library-wide rendering, virtualization, theme-switching, and memory-leak optimization pass across 137 source files in `Foundation`, `Core`, `TKCode.Arc`, `AdvancedCharts`, `Editor.Controls`, `Markdown`, `Highlighting`, `DataGrid`, `GradientMesh`, `Special`, `Special.Ai`, `Blocks.*`, and `Mobile`. No existing public API changes. Install it with `--version 1.3.4-preview.3` (or `--prerelease`).

### Fixed

- `MrrWaterfall` (`TKCode.Arc.Blocks.Analytics`) and timer lifecycles (`CopyButton`, `PixelMascotLoop`, `CoverFlowStage`): fixed static label subscription leak and ensured timers stop cleanly on visual-tree detach.

### Performance

- **Theme & motion engine (`TKCode.Arc.Foundation`, `TKCode.Arc.Core`)**: skipped redundant full-tree motion walks and theme scope updates; replaced 113 fire-and-forget `AnimateTo` calls with zero-allocation `MotionValue<T>.Start`.
- **Tables, selects, search, charts, editor, markdown, GradientMesh, Special, Blocks, and Mobile**: viewport virtualization & row pooling in `TreeTable`, lazy subtrees in `CommentThread`, frame-paced background tokenization in `CodeEditor`/`DiffEditor`, pooled `Markdown` recycling in `ChatThread`, chunked `MonarchCodeHighlighter`, and cached bitmap layers across `GradientMesh`, `ServerRack`, `Special`, and `Blocks`.

## 1.3.4-preview.2 (2026-12-09)

A patch preview fixing Markdown text reflow and `SplashScreen` reopening, further optimizing `ServerRack` steady-state rendering, and updating project templates. No existing public API changes. Install it with `--version 1.3.4-preview.2` (or `--prerelease`).

### Fixed

- `StreamMark` (`TKCode.Arc.StreamMark`): repeated width reflow no longer disposes shaped text runs owned by Avalonia's `TextRunCache`.
- `SplashScreen` (`TKCode.Arc`): opening a splash screen whose initial template was applied while closed now restores control opacity correctly.

### Performance

- `ServerRack` (`TKCode.Arc.Special`): pre-baked procedural textures and render caches, reducing steady-state simulation hot-path allocations to effectively zero.

## 1.3.4-preview.1 (2026-12-09)

A patch preview adding the interactive `ServerRack` component in `TKCode.Arc.Special` alongside `FolderStack` spring, bitmap-cache, and incremental-update performance improvements. No existing public API changes. Install it with `--version 1.3.4-preview.1` (or `--prerelease`).

### Added

- **Special components (`TKCode.Arc.Special`)**:
  - `ServerRack` (`Data`): interactive infrastructure status rack of brushed-aluminum 1U and 2U devices (`ServerRackUnit`, `ServerRackUnitKind.Server`/`Switch`/`Storage`, `ServerRackUnitStatus`) with procedural metal and powder-coat textures, pointer-tracked specular sheen, load-driven Poisson-blink activity LEDs, 2U spinning fans behind perforated hex grilles, 24-port switch LEDs, 12-bay storage drive LEDs, recessed LCD readouts, 240 Hz hard-stop spring drawers with rubber-band drag physics, telescopic 3-layer rails with latch flash, backing-out knurled thumbscrews, whole-rack sway/bump feedback, dark-glass lid displays with 3 live Catmull-Rom scrolling sparklines (CPU, memory, network), full power-cycle sequence with recovery bloom/sweep/wave celebration, and full keyboard and live-region accessibility (`UseServerRack()`).

### Performance

- `FolderStack` (`TKCode.Arc.Special`): pre-baked static spring constants, zero-allocation geometry and motion hot paths, bitmap-cached card shadows and flap surface without extra border wrappers, incremental item property updates without waking motion, and scoped volatile scrim lifetime during preview transitions.

## 1.3.3 (2026-12-07)

Stable release of 1.3.3, consolidating `1.3.3-preview.1` through `1.3.3-preview.13` along with the new `FolderStack` component and a library-wide allocation, memory and visual-tree lifetime pass across every package. No existing public API changes since `1.3.3-preview.13`.

### Highlights

- **Modular package splits**: 10 new focused packages — `TKCode.Arc.Monarch`, `TKCode.Arc.DataGrid`, `TKCode.Arc.RichTextEditor`, `TKCode.Arc.Special.Ai`, `TKCode.Arc.Blocks.Core`, `TKCode.Arc.Blocks.App`, `TKCode.Arc.Blocks.Ai`, `TKCode.Arc.Blocks.Analytics`, `TKCode.Arc.Blocks.Screens` and `TKCode.Arc.Blocks.Marketing` — plus the standalone `TKCode.Arc.GradientMesh` package, so apps reference (and ship) only what they use.
- **Trim-safe on-demand & auto-registration**: source-generated per-component (`Use<Component>()`) and per-category (`Use<Category>()`) registration with cross-package dependency resolution, and consumer-side `<ArcAutoRegister>true</ArcAutoRegister>` / `UseArcAuto()` scanning — measured −90.6% Arc DLLs (trimmed) and −76.6% executable size (NativeAOT) on a typical app.
- **New components**: 17 uiarc.dev components (`WaveText`, `LensRange`, `ChordDiagram`, `Beeswarm`, `PadlockToggle`, `DotMatrixLoader`, `GooeyMenu`, `SpoilerDust`, `GestureOnboarding`, `InfiniteMoodboard`, `OfficesMap`, `ManifestoScroll`, `ZoomIntoUi`, `AuroraHero`, `LogoField`, `FooterMarquee`, `GradientMesh`), `FolderStack`, `SearchBox`, `SplashScreen`, `FullScreenPanel` + window fullscreen, `ArcSmoothScroll`, and Calendar day decorations with built-in Chinese lunar & 24 solar terms.
- **Monarch highlighting everywhere**: code highlighting moved onto Arc's own Monarch tokenizers (no TextMate): 7.7× faster streamed highlighting on average, about a tenth of the allocations, a 6× faster first block and no native libraries.
- **Code editor**: cursor, selection, undo/redo and find API, and LSP semantic highlighting out of the box.
- **Graphics3D**: beveled PBR card geometry, procedural studio softbox environment, HiDPI render scaling, and zero-copy GPU readback presentation on WebAssembly.
- **C# 15 / .NET 11**: compact token descriptor emission, native Zstandard on `net11.0`, and opt-in Runtime Async (`<ArcRuntimeAsync>true</ArcRuntimeAsync>`; off by default so `net11.0` libraries keep running on Mono-based WebAssembly).
- **Memory & allocations**: a library-wide pass — fire-and-forget motion without completion-task allocations, shared theme resource dictionaries, zero-cost smooth scrolling when disabled, lazy spinner loops, cached Lucide geometries, streaming image loads, and immutable pens and pooled visuals across render-heavy controls.

## 1.3.3-preview.13 (2026-12-07)

A hotfix preview that makes .NET 11 Runtime Async (`runtime-async=on`) opt-in (`<ArcRuntimeAsync>true</ArcRuntimeAsync>`) instead of default-on for `net11.0` builds, fixing runtime crashes when `net11.0` library assemblies run on Mono-based targets such as WebAssembly (`net11.0-browser`). Install it with `--version 1.3.3-preview.13` (or `--prerelease`).

### Fixed

- **Build (`net11.0` / WebAssembly)**: disabled `runtime-async=on` by default in `build/ProjectDefaults.props` (now opt-in via `<ArcRuntimeAsync>true</ArcRuntimeAsync>`). Mono-based runtimes (`net11.0-browser` WebAssembly) do not support .NET 11 Runtime Async and threw on entry into `async` methods compiled into `net11.0` packages, which also interrupted Avalonia Browser's initial resize pass and left high-DPI canvases stuck at `1.0` render scaling (top-left quarter viewport).

## 1.3.3-preview.12 (2026-12-07)

A patch preview adding 17 new uiarc.dev components, the standalone `TKCode.Arc.GradientMesh` package (`UseArcGradientMesh()`), `SearchBox`, `SplashScreen`, `FullScreenPanel`, `ArcSmoothScroll`, Calendar day decorations (including built-in Chinese lunar & 24 solar terms), `SelectedItemBackground`/`SelectedItemForeground` on `TreeView` and `Tabs` ([#249](https://github.com/AIDotNet/TKCode.Arc/issues/249)), a `ReorderableList` drag-preview shadow/corner fix ([#250](https://github.com/AIDotNet/TKCode.Arc/issues/250)), and hot-path rendering/export optimizations. No existing public API changes. Install it with `--version 1.3.3-preview.12` (or `--prerelease`).

### Added

- **New standalone package `TKCode.Arc.GradientMesh`** (`UseArcGradientMesh()`):
  - `GradientMesh`: live interactive mesh gradient editor and edge-to-edge background renderer with linear-light smoothstep color-point blending, 8 integer-frequency Lissajous drift orbits (seamless 20-second loop), deterministic film grain, draggable & keyboard-accessible color handles (scroll/keys to resize spread, double-click to add), floating frosted-glass inspector (9 curated swatches + HSV/hex picker, grain, drift toggle, smooth randomize morph), CSS export (`radial-gradient` + `@property`/`@keyframes` + SVG noise), and pure-managed RFC 2083 2400×1600 PNG export (`ExportPngBytes`, `SavePngAsync`).
- **Core components (`TKCode.Arc` & `TKCode.Arc.Core`)**:
  - `WaveText` (`TextEffects`): per-grapheme spring travelling wave text effect with `Wave`, `Bounce`, and `Scatter` variants, `Both`/`Hover`/`InView`/`Manual` triggers, `Play()`, and OKLab lift tinting.
  - `LensRange` (`Sliders`): dual-thumb magnifying fisheye tick range slider with Gaussian dock swell, magnetic preset detents, trailing-spring value bubbles that fuse into a single pill when they meet, and full keyboard/automation support.
  - `SearchBox` (`TextFields`): search input with an anchored non-focus-stealing custom popup panel (`PopupContent`, `PopupContentTemplate`, `IsPopupOpen`, `OpenOnFocus`, `OpenOnInput`, `MatchAnchorWidth`, `CloseOnEscape`, `CloseOnOutsidePress`).
  - `SplashScreen` (`Overlays`): launch screen overlay supporting brand content, title, subtitle, live status text, determinate/indeterminate progress, `MinimumDuration`, `AutoCloseAfter`, `DismissWhenAsync`, and motion-aware `SplashTransition` (`None`, `Fade`, `ScaleFade`, `SlideUp`).
  - `FullScreenPanel` (`Layout`) & window fullscreen (`ArcWindow`, `TitleBar`, `WindowCaptionButtons`): container that expands any panel, chart or editor across `Content`, `Window`, or `System` `FullScreenMode` without recreating its visual subtree, plus `ArcWindow.ToggleFullScreen()`, `TitleBar.ShowFullScreenButton` / `ToggleFullScreen()`, and localized `EnterFullScreen` / `ExitFullScreen` caption buttons.
  - `ArcSmoothScroll` (`TKCode.Arc.Core`): unified smooth mouse-wheel scrolling for `ScrollViewer` (`UseArcSmoothScrolling()`, `ArcSmoothScroll.DefaultEnabled`, attached `IsEnabled`, `Duration`, `StepSize`), passing trackpad gestures through to native OS inertia and respecting `ArcMotionLevel`.
  - `Calendar` & `DatePicker`: `DayDecorationProvider`, `RefreshDays()`, `CalendarDayDecoration`, `CalendarDayTone`, and built-in `CalendarDayProviders` (`ChineseLunar` with 24 solar terms, `WorkdaysAndHolidays`, `Compose`).
  - `Tabs` & `TreeView`: `SelectedItemBackground` and `SelectedItemForeground` brush properties for customizing active tab and selected tree-row colors ([#249](https://github.com/AIDotNet/TKCode.Arc/issues/249)).
  - `Popover`: `FocusPolicy` (`MoveIntoSurface` / `KeepAnchor`) and `MatchAnchorWidth`.
  - `Select`, `Combobox`, `MultiSelect`, `MorphSelect`, `Cascader` & `ChipGroup`: `RefreshItems()` and automatic option refresh on `INotifyPropertyChanged` / `ArcLanguage` changes.
- **Advanced charts (`TKCode.Arc.AdvancedCharts`)**:
  - `ChordDiagram`: circular flow diagram with planar bilateral cubic-Bézier ribbons, first-reveal ring draw and ribbon pour, spring dataset/period morphing, group isolation, gliding in-ring two-way tooltips, responsive legend, and keyboard navigation.
  - `Beeswarm`: collision-free circle-packed scatter plot with spring-morphing metric/row transitions, linear/log scales, size encoding, horizontal range brush with resize handles and live summary, reference/median line, and category legend filtering.
- **Special components (`TKCode.Arc.Special`)**:
  - `PadlockToggle` (`Loaders`): skeuomorphic brushed-steel padlock privacy switch with 240 Hz shackle push/snap/swivel physics, body bounce, accent keyhole glow with shockwave/glint, rolling Public/Private label, drag/keyboard control, and read-only rattle.
  - `DotMatrixLoader` (`Loaders`): 6 dot-grid animated patterns (`Wave`, `Spiral`, `Rain`, `Ripple`, `Snake`, `Scan`), pattern-ordered determinate progress fill with frontier highlight, and pixel-art dot check/cross resolution states.
  - `GooeyMenu` (`DocksTabs`): liquid floating action button menu using analytical tangent-continuous metaball bridges that stretch, pinch, and merge back seamlessly across `Up`/`Down`/`Left`/`Right` directions with floating label pills and shortcuts.
  - `SpoilerDust` (`Playful`): shimmering drifting particle dust mask for `Text` and `Media` spoilers with radial shockwave reveal from the tap point, mouse/pen parting, and toggleable re-concealment.
  - `GestureOnboarding` (`Cursor`): 4-slide interactive gesture tutorial carousel (`Swipe`, `PressAndHold`, `DoubleTap`, `PullToRefresh`) with live mini-interfaces, synchronized translucent hand coach overlay, completion summary, and full keyboard alternatives.
  - `InfiniteMoodboard` (`Galleries`): endless toroidal 2D photo canvas with zero-overlap tiled visual pooling, `DragTracker`/`VelocityTracker` momentum throw, velocity parallax/tilt, and live-tracked spring expansion morph to full frame.
- **Marketing blocks (`TKCode.Arc.Blocks.Marketing` & `BlockCatalog`)**:
  - `OfficesMap` (`Content`): dotted Natural Earth Robinson-projection world map shaded by live solar daylight/twilight terminator, pulsing open-office beacons, live local clocks, curved connecting arcs, and a gliding city detail card.
  - `ManifestoScroll` (`Content`): large display-type scroll manifesto with word-by-word reading-head illumination, `*emphasis*`/`Highlight`/`EmphasisWords` accents, staggered sentence lock press, sticky scroll tracking, and progressive arc-length calligraphic signature drawing.
  - `ZoomIntoUi` (`Features`): scroll-driven logarithmic zoom camera with inverse-scale non-drifting focus flying from a crisp vector product dashboard (or custom content) down to a single data point with synchronized captions and callouts.
  - `AuroraHero` (`Heroes`): full-screen hero with rising multi-curtain aurora light ribbons, phase-locked specular glass rim light on a frosted product window, word-by-word headline reveal, and live two-stage automated issue triage routing.
  - `LogoField` (`SocialProof`): brand-colored customer logo wall that magnetically parts around the pointer on damped springs, snaps back smoothly, and opens an inline/overlay case study card with roving keyboard grid navigation.
  - `FooterMarquee` (`HeadersFooters`): editorial footer with an oversized continuous wordmark marquee that couples to scroll velocity, leans dynamically via spring skew, scrubs/throws under drag with inertia, and slows smoothly on hover.

### Performance

- `GradientMesh` (`TKCode.Arc.GradientMesh`): hoisted per-row lobe culling, SIMD `Vector<float>` smoothstep pixel rasterization (4.1× faster at 256×170), parallel banded PNG encoding with `ArrayPool<byte>` (2.1× faster and −43% allocations at 2400×1600), and background `SavePngAsync` so PNG export never blocks the UI thread.
- `OfficesMap` & `InfiniteMoodboard`: batched ~1,600 landmass dots and canvas grid dots into cached `StreamGeometry` paths instead of per-dot draw calls.
- `DotMatrixLoader`, `ManifestoScroll`, `ChordDiagram`, `Beeswarm`, `GestureOnboarding` & `AuroraHero`: eliminated per-item and full-frame `PushOpacity` save-layers, cached static track geometry and tiled grain brushes, pre-sorted `BeeswarmLayout` row order, and replaced mutable `Pen` allocations with `ImmutablePen`.
- `PadlockToggle`: shared deterministic brushed-steel grain pixels across instances, disposed `WriteableBitmap` on visual-tree detach, skipped 240 Hz sub-stepping when idle, and cached token metrics.
- `SpoilerDust`, `GooeyMenu`, `LogoField` & `LensRange`: reused mutable `RadialGradientBrush` masks with LUT sine/Taylor curl, cached token/brand resources, and short-circuited far (>5σ) fisheye ticks.

### Fixed

- `ReorderableList` (`TKCode.Arc`): excluded the lifted row's box shadow from the drag preview `VisualBrush` and clipped preview corners to the item's rounded geometry ([#250](https://github.com/AIDotNet/TKCode.Arc/issues/250)).

## 1.3.3-preview.11 (2026-12-06)

A feature preview introducing modular package splits (10 new focused packages), source-generated trim-safe on-demand & auto-registration (`<ArcAutoRegister>true</ArcAutoRegister>` / `UseArcAuto()`), C# 15 / .NET 11 size and performance optimizations, and zero-readback browser Skia GL presentation in Graphics3D. Install it with `--version 1.3.3-preview.11` (or `--prerelease`).

### Added

- **Source-generated on-demand registration (`TKCode.Arc.Foundation` & `TKCode.Arc.Foundation.Generators`)**:
  - `[ArcComponentRegistry]` generates trim-safe, reflection-free per-component (`Use<Component>()`) and per-category (`Use<Category>()`) methods plus automatic same-assembly and cross-package semantic XAML/C# dependency resolution without referencing `ArcGeneratedAssets`, enabling ILLink and NativeAOT to strip unused controls, design tokens, localization catalogs and compiled XAML themes.
  - `ArcBuilder.ConfigurePackage` merges repeated and cross-package selective registrations additively (deduplicating tokens, themes and language catalogs per package).
  - Enabled on `TKCode.Arc`, `TKCode.Arc.AdvancedCharts`, `TKCode.Arc.DataGrid`, `TKCode.Arc.RichTextEditor`, `TKCode.Arc.Mobile`, `TKCode.Arc.Special`, `TKCode.Arc.Special.Ai` and all five `TKCode.Arc.Blocks.*` domain packages.
  - Consumer-side auto-registration: set `<ArcAutoRegister>true</ArcAutoRegister>` (and optional `<ArcComponent Include="..." />`) to scan the app's `.axaml` and `.cs` sources and generate `arc.UseArcAuto()`, reducing trimmed Arc DLLs by 90–94% and NativeAOT executables by 61–77%.
- **New split packages** (keeping existing `TKCode.Arc` namespaces and token identities):
  - `TKCode.Arc.Monarch`: standalone pure-.NET Monarch tokenizer and 90 built-in language definitions extracted from `TKCode.Arc.Editor`. `TKCode.Arc.Highlighting` now depends on `TKCode.Arc.Monarch` instead of `TKCode.Arc.Editor`.
  - `TKCode.Arc.DataGrid`: standalone spreadsheet `DataGrid` package (`UseArcDataGrid()`), extracted from `TKCode.Arc.AdvancedCharts`.
  - `TKCode.Arc.RichTextEditor`: standalone block-based `RichTextEditor` package (`UseArcRichTextEditor()`), extracted from `TKCode.Arc`.
  - `TKCode.Arc.Special.Ai`: standalone package for the 52 AI special components (`UseArcSpecialAi()`), extracted from `TKCode.Arc.Special`.
  - `TKCode.Arc.Blocks.Core`, `TKCode.Arc.Blocks.App`, `TKCode.Arc.Blocks.Ai`, `TKCode.Arc.Blocks.Analytics`, `TKCode.Arc.Blocks.Screens`, `TKCode.Arc.Blocks.Marketing`: domain-scoped block packages, while `TKCode.Arc.Blocks` remains an umbrella package referencing all five.

### Performance & Size (C# 15 / .NET 11)

- Enabled `runtime-async=on` for `net11.0` builds across library packages (opt-out via `<ArcRuntimeAsync>false</ArcRuntimeAsync>`), cutting `net11.0` Release assemblies by up to 5.1%.
- Compact `ArcTokenDescriptor.Create(...)` emission in `TKCode.Arc.Foundation.Generators` (~450 generated subclasses eliminated, ~195 KB saved).
- Native `System.IO.Compression.ZstandardDecoder` for KTX2 supercompression in `TKCode.Arc.Graphics3D` on `net11.0`, C# 15 `closed class` AST hierarchies and collection capacity expressions, and zero-readback `BrowserSkiaGlPresenter` in `TKCode.Arc.Graphics3D.Browser`.

### Changed / Migration

- Apps using `DataGrid`, `RichTextEditor` or AI special components add `TKCode.Arc.DataGrid` (`UseArcDataGrid()`), `TKCode.Arc.RichTextEditor` (`UseArcRichTextEditor()`) or `TKCode.Arc.Special.Ai` (`UseArcSpecialAi()`); `TKCode.Arc.Blocks` callers may keep the umbrella package or switch to individual `TKCode.Arc.Blocks.*` packages.

## 1.3.3-preview.10 (2026-12-04)

A patch preview optimizing WebAssembly and bitmap-presented `Viewport3D` performance (zero-copy GPU Y-flip readback, compact cubemap IBL prefiltering, and LUT-accelerated `StudioEnvironment`). Install it with `--version 1.3.3-preview.10` (or `--prerelease`).

### Changed

- `TKCode.Arc.Graphics3D.Controls`: single-threaded / browser `BitmapPresenter` reads OpenGL/WebGL framebuffers directly into the locked `WriteableBitmap` via `OffscreenFramebuffer.ReadInto` and flips vertically on the GPU in `Draw()`.
- `TKCode.Arc.Graphics3D`: `Renderer` no longer upscales compact procedural `CubeTexture` environments to `512×512` before IBL prefiltering, uses `64×64` / 32-sample GGX prefiltering on Browser WebAssembly, and accelerates `StudioEnvironment.Create` with a precomputed sRGB LUT.

## 1.3.3-preview.9 (2026-12-04)

A patch preview adding beveled PBR card geometry, a procedural studio softbox environment cubemap, and HiDPI render scaling controls to `TKCode.Arc.Graphics3D` / `Viewport3D`. Install it with `--version 1.3.3-preview.9` (or `--prerelease`).

### Added

- `TKCode.Arc.Graphics3D`: `RoundedCardGeometry` (chamfered rounded-rectangle card slab with front, mirrored back, smooth metallic rim and tangent frames) and `StudioEnvironment.CreateSoftbox(...)`.
- `Viewport3D` (`TKCode.Arc.Graphics3D.Controls`): `MaxRenderScale` (`double`, default `0`, unlimited) caps internal render scaling on HiDPI displays.

### Changed

- `TKCode.Arc.Graphics3D.Controls`: `BitmapPresenter` flips rendered rows via pinned `Buffer.MemoryCopy` instead of per-row `Marshal.Copy` allocations.

## 1.3.3-preview.8 (2026-12-03)

A patch preview improving LSP semantic highlighting in `CodeEditor` so connected language servers color classes, interfaces, methods, readonly variables and deprecated symbols out of the box. Install it with `--version 1.3.3-preview.8` (or `--prerelease`).

### Added

- `CodeEditor` (`TKCode.Arc.Editor.Controls`): `SemanticHighlighting` (`bool`, default `true`), mirroring Monaco's `semanticHighlighting.enabled` option.

### Fixed

- `TKCode.Arc.Editor` & `TKCode.Arc.Editor.Controls`: `StandaloneSemanticTokensTheme` matches only explicit rules, resolves modifiers regardless of legend order and falls back along standard LSP super-types; built-in `arc` light/dark themes include full VS Code Light+/Dark+ semantic token rules and marshal idle timers safely to the UI thread.

## 1.3.3-preview.7 (2026-12-03)

A dependency update preview: Avalonia 12.2.1, Mermaider 0.19.0 and the Svg 5.2.4 managed packages, with no Arc API changes. Install it with `--version 1.3.3-preview.7` (or `--prerelease`).

### Changed

- Avalonia 12.2.0 → 12.2.1 (`[12.2.1, 13.0.0)` across every package); `TKCode.Arc.StreamMark.Mermaid` updates Mermaider 0.18.0 → 0.19.0 and `Svg.Model` / `Svg.Custom` / `ShimSkiaSharp` / `Svg.SceneGraph` 5.2.3 → 5.2.4.

## 1.3.3-preview.6 (2026-12-03)

A preview moving code highlighting onto Arc's own Monarch tokenizers (no TextMate: 7.7× faster streamed highlighting on average, a tenth of the allocations, 6× faster first block and no native libraries), with new grammars for every language TextMate covered, and speeding up large documents in `CodeEditor`. Install it with `--version 1.3.3-preview.6` (or `--prerelease`).

### Changed

- `TKCode.Arc.Highlighting`: `UseArcHighlighting()` tokenizes with Arc's pure-.NET Monarch tokenizers instead of TextMate, covering every language TextMate knew (adding JSON, JSX/TSX, Makefile, TOML, LaTeX, BibTeX, AsciiDoc, Typst, Groovy, HLSL, ShaderLab, x86 assembly, log and ignore grammars plus patches to C#, Python, shell, YAML and TypeScript).
- `CodeEditor` & `TKCode.Arc.Editor`: coalesced `Text` rebuilds above 16 K characters, deferred word wrap, shared line-break computers, line-by-line bracket pair colorization, idle-sliced background tokenization and compiled regex search.

### Removed

- **Breaking (owner's decision):** removed `ArcHighlighting.SharedHighlighter` (which referenced TextMateSharp) and the `ArcHighlightLanguages` build property from `TKCode.Arc.Highlighting`. Code needing TextMate directly can reference `TKCode.Arc.StreamMark.TextMate`.

## 1.3.3-preview.5 (2026-12-02)

A patch preview adding unit-label visibility and formatting options to `Countdown` and removing the empty top placeholder on collapsed `Sidebar` sections. Install it with `--version 1.3.3-preview.5` (or `--prerelease`).

### Added

- `Countdown` (`TKCode.Arc`): `AreUnitLabelsVisible` (`bool`, default `true`) and `UnitLabelFormatter` (`Func<CountdownUnits, string?>?`) ([#242](https://github.com/AIDotNet/TKCode.Arc/issues/242)).

### Fixed

- `Sidebar` (`TKCode.Arc.Blocks`): hides the blank heading placeholder above the first visible icon and omits empty titled sections when collapsed to the icon rail ([#243](https://github.com/AIDotNet/TKCode.Arc/issues/243)).

## 1.3.3-preview.4 (2026-12-02)

A patch preview addressing five reported issues (`ThemeSwitcher` HiDPI transition ghosting, `NumberField` compact height, `SignaturePad` clipping and bounds, `Dock` auto-hide toggle button, and cross-package corner/pixel preset tolerance), with no public API changes. Install it with `--version 1.3.3-preview.4` (or `--prerelease`).

### Changed

- `DockGroupView` (`TKCode.Arc.Dock`): docked tool groups show a direct auto-hide toggle button (`PART_AutoHide`) beside overflow/menu buttons when auto-hide is allowed ([#240](https://github.com/AIDotNet/TKCode.Arc/issues/240)).

### Fixed

- `ThemeSwitcher` (`TKCode.Arc`): captures HiDPI page transitions at 96 DPI in physical pixel size via `VisualBrush` to avoid Skia double-scaling ghosting ([#232](https://github.com/AIDotNet/TKCode.Arc/issues/232)).
- `NumberField` (`TKCode.Arc`): implemented `NumberFieldToken.ApplyCompact` for compact `ControlSize` heights ([#238](https://github.com/AIDotNet/TKCode.Arc/issues/238)).
- `SignaturePad` (`TKCode.Arc`): clipped ink strokes and clear wipe to the inner rounded border and bounded off-pad drags ([#239](https://github.com/AIDotNet/TKCode.Arc/issues/239)).
- `TKCode.Arc.Foundation` / `TKCode.Arc.Themes.Corners` / `TKCode.Arc.Themes.Pixel`: built-in cross-package presets skip unknown token names when pairing newer themes with older control packages ([#241](https://github.com/AIDotNet/TKCode.Arc/issues/241)).

## 1.3.3-preview.3 (2026-12-01)

A preview adding the `CodeEditor` cursor, selection, undo/redo and find API, a `Ghost` variant for select controls, rectangle caption buttons, public `SegmentedItem`, selected-item colors for `ToggleGroup` / `SegmentedControl`, and thumbnail-sized Markdown images (`MarkdownServices.ImageMaxSize`), with fixes for select trigger states and the code editor's hover card shadow. Install it with `--version 1.3.3-preview.3` (or `--prerelease`).

### Added

- `CodeEditor` (`TKCode.Arc.Editor.Controls`): cursor/selection API (`GetPosition`, `SetPosition`, `GetSelection`, `SetSelection`, `RevealLine`/`RevealPosition`/`RevealRange`, `CursorPositionChanged`, `CursorSelectionChanged`, #228), programmatic undo/redo (`CanUndo`, `CanRedo`, `Undo`, `Redo`, `PushUndoStop`, `UndoRedoStateChanged`, #233), and `ShowFind()` / `ShowFindReplace()` / `CloseFind()` (#233).
- `ToggleGroup` & `SegmentedControl` (`TKCode.Arc`): `SelectedItemBackground` and `SelectedItemForeground` (#227); `SegmentedItem` made public with `SegmentedItemToken` (#231).
- `ArcWindow` / `TitleBar` / `WindowCaptionButtons`: `CaptionButtonVariant` (`Round` | `Rectangle`, #230).
- `Select`, `Combobox`, `MultiSelect` & `DropdownMenu`: `FieldVariant` (`Outline` | `Ghost`) and `DropdownMenu.Size` ([#229](https://github.com/AIDotNet/TKCode.Arc/issues/229)).
- `MarkdownServices.ImageMaxSize` & local header size probe (`TKCode.Arc.StreamMark`): caps rendered and decoded Markdown image dimensions to thumbnails while opening originals in the viewer.

### Fixed

- `Select`, `Combobox` & `MultiSelect`: moved trigger resting brushes and padding to style setters so hover, pressed, open, focus and `:has-selection` states override cleanly.
- `CodeEditor` (`TKCode.Arc.Editor.Controls`): stopped clipping hover, parameter-hint and problem card shadows at rounded corners.

## 1.3.3-preview.2 (2026-12-01)

A patch preview fixing spurious `HoverCard` openings, with no public API changes. Install it with `--version 1.3.3-preview.2` (or `--prerelease`).

### Fixed

- `HoverCard` (`TKCode.Arc`): a trigger appearing or shifting under a stationary pointer no longer opens the card; the open delay starts only after real pointer motion inside the trigger and re-arms on >24 px travel.

## 1.3.3-preview.1 (2026-11-30)

A patch preview focused on performance, memory, visual-tree lifecycle cleanup, and C# 13 / 14 / 15 syntax modernization across `TKCode.Arc.Editor`, `TKCode.Arc.Editor.Controls`, and `TKCode.Arc.Editor.Lsp`, with no public API changes. Install it with `--version 1.3.3-preview.1` (or `--prerelease`).

### Changed

- `TKCode.Arc.Editor`: PieceTree inline `Piece` structs and `string.Create` extraction (`-67.2%` 40K-line keystroke latency), Monarch `FrozenSet` / `ReadOnlySpan<char>` / pooled collectors (`-98.2%` allocation), arena-backed `MyersDiffAlgorithm` (`5.4×–7.0×` faster), SIMD BracketPairs & WordWrap fast paths, and C# 15 `closed` hierarchies.
- `TKCode.Arc.Editor.Controls` & `TKCode.Arc.Editor.Lsp`: eliminated redundant per-frame viewport queries (`-39.7%` hot-scroll allocation) and switched LSP framing to `ValueTask` + `Utf8Parser`/`Utf8Formatter` (`-43.4%` time, `-58.0%` allocation).

### Fixed

- `CodeEditorMinimap` & `CodeEditorView`: detach from the visual tree immediately releases the minimap `WriteableBitmap` and transient render caches.

## 1.3.2 (2026-11-30)

Stable release of 1.3.2, consolidating `1.3.2-preview.1` through `1.3.2-preview.8` along with additional stability, performance, and memory-management fixes across `TKCode.Arc`, `TKCode.Arc.Core`, `TKCode.Arc.StreamMark`, `TKCode.Arc.Blocks`, `TKCode.Arc.Mobile`, `TKCode.Arc.Workflow`, `TKCode.Arc.Pdf`, `TKCode.Arc.Video`, and `TKCode.Arc.Audio.Native`.

### Highlights

- **New packages**: `TKCode.Arc.Editor`, `TKCode.Arc.Editor.Controls`, `TKCode.Arc.Editor.Lsp`, and `TKCode.Arc.QrCode`.
- **Mobile**: 12 new touch controls, `TabbarItem` badges, Android back coordination, soft-keyboard avoidance, and cross-platform `Haptics`.
- **Controls & Foundation**: `TextContextMenu` default right-click menu on text inputs and `SelectableTextBlock`, `FontWeight` propagation and `ArcViewport` width capping on select menus, JSON language file support, and `WorkflowNode.PortLayout`.
- **Stability & Performance**: Visual-tree detachment cleanup, StreamMark cache/lifetime fixes, `MotionValue` allocation reductions, and `WorkflowCardShadow` performance improvements.

## 1.3.2-preview.8 (2026-11-29)

A patch preview introducing the standalone `TKCode.Arc.QrCode` package: zero-dependency, NativeAOT-safe ISO/IEC 18004 QR Code Model 2 encoding (`TKCode.Arc.Qr`) and the Arc-styled `QrCode` control (`UseArcQrCode()`) depending only on `TKCode.Arc.Core` so it works across both desktop and mobile apps. No existing public API changes. Install it with `--version 1.3.2-preview.8` (or `--prerelease`).

### Added

- `TKCode.Arc.QrCode` (new package, depends only on `TKCode.Arc.Core`; registered with `UseArcQrCode()`):
  - Pure .NET encoding engine (`TKCode.Arc.Qr`): `QrEncoder` (ISO/IEC 18004 Model 2, versions 1–40, L/M/Q/H error correction, GF(256) log/exp table Reed-Solomon, optimal Numeric/Alphanumeric/UTF-8 Byte DP segmentation, automatic ECC boosting, 8-mask penalty evaluation), immutable `QrMatrix`, `QrEncodeOptions`, `QrEncodeResult`, structured `QrPayload` builders (`WiFi`, `Totp`, `MailTo`, `Phone`, `Sms`, `Geo`, `VCard`), and streaming `QrSvgExporter`.
  - `QrCode` control and `QrCodeToken` (`TKCode.Arc`): `Small` / `Medium` / `Large` sizes (with `Compact` density support), `Bordered` / `Borderless` variants, device-pixel-snapped cached `StreamGeometry` rendering with `Square` / `Rounded` / `Dots` modules and independent `FinderShape` / `FinderBrush`, `Scannable` (default dark-on-light across themes) and `Adaptive` color schemes, safe center icon module excavation (`IconSource` / `CenterContent` with automatic `High` ECC floor), lazy localized `Status` overlays (`Active`, `Loading`, `Expired`, `Scanned`, `Error`) with keyboard-accessible refresh (`Refreshed`, `RefreshCommand`), privacy-preserving `AccessibleLabel` (never announces `Value` verbatim), `QrCodeLangResourceKind` (`en-US`, `zh-CN`, `zh-TW`), and `ToSvg()` / `RenderToBitmap()` / `CopyValueAsync()` export helpers.

## 1.3.2-preview.7 (2026-11-29)

A patch preview for [#211](https://github.com/AIDotNet/TKCode.Arc/issues/211), [#212](https://github.com/AIDotNet/TKCode.Arc/issues/212), [#214](https://github.com/AIDotNet/TKCode.Arc/issues/214) and [#218](https://github.com/AIDotNet/TKCode.Arc/issues/218): propagates `FontWeight` to dropdown menu options and menu width measurement across `Select`, `Combobox`, `MultiSelect`, `Cascader` and `TreeSelect`, adds the default localized Copy / Select all right-click menu to `SelectableTextBlock`, and caps select menus against `ArcViewport`. No existing public API changes. Install it with `--version 1.3.2-preview.7` (or `--prerelease`).

### Added

- `SelectableTextBlock` (`TKCode.Arc`, including `DecoratedTextBlock` and `CodeBlock`): shows the default localized Arc right-click / context-menu-key menu (`TextContextMenu`) with Copy and Select all, preserving selection while the menu is open. An app `ContextMenu`, `ContextFlyout` or `arc:ContextMenu.Menu` replaces it, and the inherited `TextContextMenu.IsEnabled` turns it off ([#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)).

### Fixed

- `Select`, `Combobox`, `MultiSelect`, `Cascader` and `TreeSelect` (`TKCode.Arc`): `FontWeight` set on the control or inherited from an ancestor now applies to dropdown menu options (and updates dynamically at run time) and is included when measuring menu and column widths; `MorphSelect` keeps its default `Medium` option weight ([#218](https://github.com/AIDotNet/TKCode.Arc/issues/218)).
- `Select`, `Combobox`, `MultiSelect` and `TreeSelect` (`TKCode.Arc`): the menu's width cap is now the viewport (`ArcViewport`: an `ArcViewportHost` such as a phone preview, otherwise the window) less 16 px on each side, instead of always the window, so a menu inside a narrow host no longer grows past it. The new menu-width properties also show their real descriptions in the API docs ([#212](https://github.com/AIDotNet/TKCode.Arc/issues/212), [#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)).

## 1.3.2-preview.6 (2026-11-27)

A patch preview for [#211](https://github.com/AIDotNet/TKCode.Arc/issues/211), [#212](https://github.com/AIDotNet/TKCode.Arc/issues/212), [#213](https://github.com/AIDotNet/TKCode.Arc/issues/213), [#214](https://github.com/AIDotNet/TKCode.Arc/issues/214) and [#215](https://github.com/AIDotNet/TKCode.Arc/issues/215), plus mobile, localization and rendering updates: expands `TKCode.Arc.Mobile` with 12 new touch controls, `TabbarItem` badges, Android back coordination, soft-keyboard avoidance and cross-platform `Haptics`; adds JSON language file support to `TKCode.Arc.Foundation` localization; adds default right-click context menus to text inputs, auto-widening select menus with trimmed-option tooltips, localized `RichTextEditor` UI and per-step `WorkflowNode.PortLayout`; and cuts per-frame work and memory for AI mascots in `TKCode.Arc.Special`. No existing public API changes. Install it with `--version 1.3.2-preview.6` (or `--prerelease`).

### Added

- Mobile component library expansion and platform compatibility (`TKCode.Arc.Mobile`, `TKCode.Arc.Mobile.iOS`):
  - Platform compatibility: built-in Android system back coordination (`TopLevel.BackRequested`, modal overlays prioritized LIFO above `NavigationStack`, non-dismissible modals absorbing back), soft-keyboard avoidance for `Sheet`, `ActionSheet`, `ModalPage` and `Toast`, and cross-platform `Haptics` / `IHapticsPlatform` / `HapticKind` abstraction with `IosHapticsPlatform` auto-wired in `ArcAppDelegate<TApp>`.
  - New mobile controls: `SwipeableRow` (+ `SwipeRowAction`), `ModalPage` (`Sheet` / `FullScreen`), `TextArea`, `NumberStepper`, `WheelPicker`, `DateWheelPicker` (`Date` / `Time` / `DateTime`), `TouchSlider`, `PinInput`, `InfiniteScroll`, `SideDrawer` (`Left` / `Right`), `BannerNotification` (`Neutral` / `Info` / `Success` / `Warning` / `Danger`) and `CarouselPager`.
  - `TabbarItem.Badge` and `TabbarItem.ShowBadgeDot` for numeric badges and unread indicator dots on bottom tabs.
- JSON localization files (`TKCode.Arc.Foundation`, `TKCode.Arc.Foundation.Generators`): `[LanguageCatalog]` enums now accept `Localization/<language>.json` alongside `Localization/<language>.xlf`, supporting both flat single-catalog maps (resolved automatically by directory or via `"$catalog"`) and multi-catalog maps keyed by the enum's full name, optional `"$schema"` / `"$language"` / `"$sourceLanguage"` metadata, and `[LanguageCatalog(SourceLanguage = "...")]` (default `en-US`) with full `ARCF020`–`ARCF027` build-time validation and identical AOT-safe generated code.
- `Select`, `Combobox`, `MultiSelect` and `TreeSelect` (`TKCode.Arc`): new `MenuMinWidth` (public on `Select`, where it was internal), `MenuMaxWidth` and `ShowTrimmedOptionToolTip` (default true; an option whose text is still trimmed shows its full text in a tooltip on hover) ([#212](https://github.com/AIDotNet/TKCode.Arc/issues/212), [#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)).
- Text inputs (`TKCode.Arc`: `Input`, `Textarea`, `PasswordField`, `SearchField`, `NumberField`, `MoneyInput`, `PhoneInput`, `DatePicker`) show a default right-click / context-menu-key menu with Undo, Redo, Cut, Copy, Paste and Select all, localized in en-US, zh-CN and zh-TW; items are disabled when they do not apply, and `PasswordField` never copies. An app `ContextMenu`, `ContextFlyout` or `arc:ContextMenu.Menu` replaces it; `IsDefaultContextMenuEnabled`, or the inheritable `TextContextMenu.IsEnabled` on a window or form, turns it off ([#211](https://github.com/AIDotNet/TKCode.Arc/issues/211)).
- `WorkflowNode.PortLayout` (`TKCode.Arc.Workflow`; `WorkflowLayoutDirection?`, default null = the canvas's `LayoutDirection`) puts a step's ports on its top and bottom or its left and right sides; edges (a mixed Bezier takes its handles from each end's own side, a mixed Step is one rounded elbow), the connect preview, port hit-testing and the clipboard JSON follow it per step. Auto layout still follows the canvas ([#213](https://github.com/AIDotNet/TKCode.Arc/issues/213)).

### Changed

- `Select`, `Combobox`, `MultiSelect` and `TreeSelect` menus are no longer exactly as wide as the field: they widen to fit their widest option (the first 200 are measured, with row padding, icon and check slot), at least as wide as the field and `MenuMinWidth`, at most `MenuMaxWidth` and the window width less 16 on each side. The field keeps its own size ([#212](https://github.com/AIDotNet/TKCode.Arc/issues/212), [#214](https://github.com/AIDotNet/TKCode.Arc/issues/214)).
- `RichTextEditor` (`TKCode.Arc`): its menus (slash commands, turn-into, table, code language), toolbar and find bar text, the default placeholder and block hint, accessible names and screen-reader announcements are localized resources that follow `ArcLanguage` (en-US, zh-CN, zh-TW); slash search matches the localized label and keywords as well as the English ones. An app-set `Placeholder` or `BlockHint` is shown unchanged. New generated catalog `RichTextEditorLangResourceKind` ([#215](https://github.com/AIDotNet/TKCode.Arc/issues/215)).
- AI mascots (`TKCode.Arc.Special`) draw with less work per frame and keep less memory; how they look is unchanged apart from anti-aliased edge pixels. `AiMascot` draws its form shade as one fixed crescent instead of clipping an ellipse to the body every frame (2x CPU raster time per frame down 24-40% in every status, 100 animated mascots 5.4 to 3.5 ms a frame). `PixelMascot` draws its 24 x 24 sprite as one bitmap with nearest-neighbor scaling instead of about a hundred rectangles (managed memory per mascot 43 to 13 KB, and a cheaper frame on a 1x window; a sprite change costs about 10-15 us more to rasterize on the 2x CPU path). `CubeMascot` draws each face as a unit square through the face's frame instead of rebuilding its path every frame (about 2 KB less allocated per frame, 21 to 16 KB per mascot). `GhostMascot` strokes its thinking swirl as one path instead of twenty segments. `AiSpark`'s Mark and Avatar variants no longer build the Pill's label parts (47 to 32 KB per spark); switching `Variant` to or from Pill at run time now applies the Pill's own template, so the mark restarts its motion from the current status. No public API changes.

## 1.3.2-preview.5 (2026-11-26)

A patch preview that cuts memory: the modal backdrop blur in `TKCode.Arc.Core` becomes a one-time blurred snapshot instead of a per-frame blur `Effect` on the whole window (about 100 MB less GPU memory on a Retina Metal window in a long session, about 1.5 MB while a blurring modal is open), and `TKCode.Arc.StreamMark.TextMate` stops compiling Markdown and its ~48 fenced languages into grammars that embed it (a shell snippet: about 66 MB to 14 MB of managed memory). No public API changes. Install it with `--version 1.3.2-preview.5` (or `--prerelease`).

### Changed

- Modal backdrop blur (`TKCode.Arc.Core`; `Dialog`, `Drawer`, `Card`, `CommandPaletteDialog` and every `ModalPresence` with a `BackdropBlur`): instead of setting a blur `Effect` on the window content, which re-blurs the whole window on every frame, the modal stack now takes one half-size snapshot of the content when the first blurring modal opens, blurs it once (with its edges extended so the window edges stay covered) and shows it scaled up at the bottom of the overlay layer, fading it with the scrim. On a Retina Metal window the old blur took several window-sized scratch textures per frame (3072×2048, about 24 MB each) that the Metal driver kept after the modal closed, about 100 MB of GPU memory in a long session; the snapshot is about 1.5 MB and is released when the last blurring modal closes. Stacked modals share one snapshot, blurred by the strongest radius; a new snapshot is taken when the content is resized. The content behind a blurred backdrop no longer updates while the modal is open. No public API changes.

### Fixed

- `TKCode.Arc.StreamMark.TextMate`: grammars other than Markdown no longer embed `text.html.markdown`. TextMate compiles every grammar a grammar can reach, and Markdown embeds about 48 fenced-code languages, so highlighting a shell snippet (whose heredocs embed Markdown, Ruby, Python and HTML) compiled 49 grammars and about 20,600 rules, about 66 MB of managed memory; it now compiles about 4,800 rules, about 14 MB (F#: 20,700 rules to 335). Only the colouring of Markdown embedded in other languages (shell heredocs, F# doc comments) is lost; Markdown itself still highlights its fenced code.

## 1.3.2-preview.4 (2026-11-26)

A patch preview for [#202](https://github.com/AIDotNet/TKCode.Arc/issues/202), [#204](https://github.com/AIDotNet/TKCode.Arc/issues/204), [#205](https://github.com/AIDotNet/TKCode.Arc/issues/205), [#207](https://github.com/AIDotNet/TKCode.Arc/issues/207), [#208](https://github.com/AIDotNet/TKCode.Arc/issues/208), [#209](https://github.com/AIDotNet/TKCode.Arc/issues/209) and [#210](https://github.com/AIDotNet/TKCode.Arc/issues/210): fixes memory and disposal retention in `TKCode.Arc.Dock`, `MenuSurface`, `TKCode.Arc.StreamMark` and `TKCode.Arc.StreamMark.TextMate`, exposes the shared TextMate highlighter in `TKCode.Arc.Highlighting`, adds NativeAOT/trim-safe selective registration for `TKCode.Arc.Blocks` and `TKCode.Arc.Special`, and ships Compact density (`ArcDensity`), `ProgressRing`, and horizontal/borderless `RadioGroup` modes. No existing public API changes. Install it with `--version 1.3.2-preview.4` (or `--prerelease`).

### Added

- Selective trim/NativeAOT-safe registration (`TKCode.Arc.Foundation.Generators`, `TKCode.Arc.Blocks`, `TKCode.Arc.Special`): the foundation generator now emits a `.cctor`-free `ArcGeneratedThemeAssets` class with per-theme factory methods, and `UseArcBlocks(Action<ArcBlocksBuilder>)` / `UseArcSpecial(Action<ArcSpecialBuilder>)` register only the selected controls, tokens, and compiled XAML themes without rooting the assembly-wide asset table ([#210](https://github.com/AIDotNet/TKCode.Arc/issues/210)).
- `ArcHighlighting.SharedHighlighter` (`TKCode.Arc.Highlighting`): exposes the shared `TextMateSyntaxHighlighter` instance used by `UseArcHighlighting()`, allowing host apps to reuse the same Light+ grammar registry and Oniguruma native heap instead of instantiating a second highlighter ([#209](https://github.com/AIDotNet/TKCode.Arc/issues/209)).
- Compact density theme axis (`ArcDensity`, `ArcThemeBuilder.Compact()`, `ArcThemeScope.Density`) ([#205](https://github.com/AIDotNet/TKCode.Arc/issues/205)).
- `ProgressRing` control and horizontal / borderless `RadioGroup` modes ([#202](https://github.com/AIDotNet/TKCode.Arc/issues/202), [#204](https://github.com/AIDotNet/TKCode.Arc/issues/204)).

### Fixed

- `TKCode.Arc.Dock` & `MenuSurface` (`TKCode.Arc`): `DockWorkspace._known` now tracks closed panes via `WeakReference<DockPane>` alongside a `HashSet<string>` of closed pane IDs so closed dynamic panes and their `Content` visual trees are garbage-collected while `SaveLayout()` preserves closed IDs and live strong-referenced panes remain restorable; `DockWorkspace.Flush()`, `DockLayout.FinishClose()` and `MenuSurface.OnPopupClosed()` also clear stale `_recentDocumentGroup`, `_paneBeforeFlyout`, `PlacementTarget` and `OverlayInputPassThroughElement` references ([#207](https://github.com/AIDotNet/TKCode.Arc/issues/207)).
- `TKCode.Arc.StreamMark`: `TextSegmentView`, `CodeBlockView`/`CodeTextView`, `DiffBlockView`/`DiffBodyView`, `DiagramBlockView` and `MathBlockView` now dispose cached `TextLayout` / `SegmentLayout` native resources, timers, and `CancellationTokenSource` instances when detached from the visual tree and lazily rebuild on re-attach; `TranscriptPanel` unsubscribes collection and document `SnapshotReady` handlers on detach ([#208](https://github.com/AIDotNet/TKCode.Arc/issues/208)).
- `TKCode.Arc.StreamMark.TextMate`: `TextMateHighlightSession.TokenizeLine` now passes a single-line substring slice to `OnigRegExp` instead of a slice over the full multi-line document string, preventing `OnigRegExp._lastSearchString` from pinning large multi-line code buffers while keeping intra-line regex caching active ([#209](https://github.com/AIDotNet/TKCode.Arc/issues/209)).

## 1.3.2-preview.3 (2026-11-25)

A patch preview focused on performance, memory and binary size across the library using C# 13, 14 and 15 features, with no public API changes: `TKCode.Arc.Editor.Lsp` moves its 16 untagged LSP 3.17 unions from `JsonElement` to C# 15 `union` types with a unified zero-allocation `System.Text.Json` 11 classifier, cutting DLL size by ~106 KB and speeding up batch decoding by up to 2.89× (`Completion`, `DocumentSymbols`, `Diagnostics`, `InlayHints`); `TKCode.Arc.Editor`, `TKCode.Arc`, `TKCode.Arc.StreamMark`, `TKCode.Arc.StreamMark.RaTeX`, `TKCode.Arc.Graphics3D`, `TKCode.Arc.Workflow`, `TKCode.Arc.AdvancedCharts`, `TKCode.Arc.Blocks` and `TKCode.Arc.Special` adopt internal C# 15 `union` types, `System.Threading.Lock`, `params ReadOnlySpan<T>`, `JsonSourceGenerationMode.Metadata`, explicit state enums, `field` and null-conditional assignments (`-181.5 KB` combined Release DLLs on `net11.0`, `-160.3 KB` generated `.g.cs`, `-12,441` LOC). Install it with `--version 1.3.2-preview.3` (or `--prerelease`).

### Changed

- `TKCode.Arc.Editor.Lsp`: replaced 16 untagged `JsonElement` LSP 3.17 union properties with C# 15 `union` types backed by a unified zero-allocation `JsonTypeClassifierFactory` on `net11.0` (with AOT-safe fallback converters on `net8.0` and `net10.0`), enabled `JsonSourceGenerationMode.Metadata` on `LspJsonContext`, converted 86 protocol DTOs from `record` to `sealed class`, and removed unused protocol types (`-16.7%` DLL size on `net11.0`, up to `2.89×` faster batch decoding and `-51.6%` GC allocation on `Completion`).
- `TKCode.Arc.Editor`, `TKCode.Arc` and `TKCode.Arc.StreamMark.RaTeX`: converted internal discriminated unions (`StringOrMarkdown`, `SemanticTokensOrEdits`, `SemanticTokensDto`, `PendingChange`, `MentionInputSuggestion` and `DrawOp`) to C# 15 `union` types (`-100%` wrapper heap allocation on `SemanticTokensOrEdits`, `-64.8%` allocation on `MentionInput` suggestions) and trimmed ~44 internal `TKCode.Arc.Editor` record types to `sealed class` (`-61 KB` DLL).
- Concurrency, hot paths and state machines: adopted C# 13 `System.Threading.Lock` on `net10.0+` across `TKCode.Arc.Editor`, `TKCode.Arc.StreamMark` and `TKCode.Arc.StreamMark.RaTeX` (19 locks); switched `ContextKeyExpr.And`/`Or`, `HierarchicalKind.Append`, `LspCapabilities` and `TKCode.Arc.Graphics3D` material helpers to `params ReadOnlySpan<T>` (`-47.8%` allocation on `HierarchicalKind.Append`); enabled `JsonSourceGenerationMode.Metadata` on `RaTeX`, `WorkflowClipboard` and `DataGridLayoutState` JSON contexts; replaced raw integer/boolean state fields with explicit `byte` enums in `Jpeg` (`AcRefineState`) and `StreamingDocument` (`WorkerState`); and simplified boilerplate across 14 packages with C# 14 `?.=` / `field` / `extension(...)`.

## 1.3.2-preview.2 (2026-11-25)

A patch preview for [#197](https://github.com/AIDotNet/TKCode.Arc/issues/197), [#198](https://github.com/AIDotNet/TKCode.Arc/issues/198), [#199](https://github.com/AIDotNet/TKCode.Arc/issues/199) and [#201](https://github.com/AIDotNet/TKCode.Arc/issues/201): `ArcWindow` keeps its title bar interactive during in-app modals and removes the duplicate X11 system title bar on Linux, `SettingsPage` / `SettingsSection` support viewport-height stretching and vertical centering, and `UsageMeter` adds `ArcLanguage` localization plus `UsageMeterLabels` overrides. No existing public API changes. Install it with `--version 1.3.2-preview.2` (or `--prerelease`).

### Added

- `ArcWindow.OverlayCoversTitleBar` (`TKCode.Arc`, default `false`): `ArcWindow`'s template now wraps its content in `ArcOverlayHost` (`PART_ContentOverlayHost`) so in-app modal overlays (`Dialog`, `Drawer`, `BottomSheet`) cover only the content area by default—keeping content backdrop blur while leaving `TitleBar` sharp, draggable, and its minimize/maximize/close buttons clickable (including for modals anchored to the window or title bar). Set `OverlayCoversTitleBar="True"` to cover the full window instead; `TitleBar` tooltips, menus and toasts continue to share the window overlay layer ([#197](https://github.com/AIDotNet/TKCode.Arc/issues/197)).
- `UsageMeter` localization (`TKCode.Arc`): new `UsageMeterLangResourceKind` (`ArcLanguage` built-in `en-US`, `zh-CN` and `zh-TW` resources with automatic refresh on runtime language changes) and `UsageMeter.Labels` (`UsageMeterLabels`) for custom overrides of summary captions, status badges, default legend labels and accessibility text. Existing English defaults and explicit `FreeLabel` / `OverLabel` values stay backward compatible ([#199](https://github.com/AIDotNet/TKCode.Arc/issues/199)).

### Fixed

- `ArcWindow` on Linux X11 (`TKCode.Arc`): while `ExtendClientAreaToDecorationsHint` is `true`, the theme now sets `WindowDecorations="BorderOnly"` on Linux (at theme priority so explicit local values still win, and reverting to `Full` when extended client area is turned off) and adds `:frame-edge` (`ArcWindow.FrameEdgePseudoClass`) to draw a 1 px border in the normal state, removing the duplicate server-side title bar on X11 window managers such as `ukwm` while keeping Avalonia's edge resize grips active ([#201](https://github.com/AIDotNet/TKCode.Arc/issues/201)).
- `SettingsPage` and `SettingsSection` (`TKCode.Arc.Blocks`): replaced the nested vertical `StackPanel` containers in `SettingsPageTheme.axaml` (`PART_ContentStack` and the `SettingsSection` template) with `Grid` layouts and bound `SettingsSection`'s `PART_ContentPresenter` to `VerticalContentAlignment` (default `Stretch`), so section content shorter than the viewport can vertically center, stretch, or anchor footers with `*`-sized rows while taller content continues to scroll normally and preserve `PART_SaveBarRoom` spacing when dirty ([#198](https://github.com/AIDotNet/TKCode.Arc/issues/198)).

## 1.3.2-preview.1 (2026-11-24)

A preview of the new code editor: three new packages, `TKCode.Arc.Editor` (an engine ported from the Monaco editor, the editor of Visual Studio Code), `TKCode.Arc.Editor.Controls` (`CodeEditor` and `DiffEditor`, enabled with `UseArcCodeEditor()`) and `TKCode.Arc.Editor.Lsp` (a Language Server Protocol client). `CodeEditor` highlights the 89 languages of the Monaco editor and has Monaco's editing features: find and replace, folding, multiple cursors, snippets, a minimap, sticky scroll and, from a language server, completion, hovers, problems, navigation, rename and code actions. `DiffEditor` compares two texts side by side or inline. This preview also carries the fixes and additions for [#186](https://github.com/AIDotNet/TKCode.Arc/issues/186) to [#195](https://github.com/AIDotNet/TKCode.Arc/issues/195) (`Tabs` card variant and closable tabs, `TimePicker` seconds, picker prefix icons, `Sidebar` section header content, native glass backdrops and several fixes). No existing public API changes. Install it with `--version 1.3.2-preview.1`.

### Added

- `TKCode.Arc.Editor` (new package): a code editor engine for .NET ported from the Monaco editor (vscode commit b57d5c9e, MIT) with its unit tests and no UI dependency: the piece tree text model with undo, find and decorations, cursors and the view model (word wrap, hidden areas, injected text), the Monarch tokenizer with the 89 built-in languages of monaco-editor and Monaco's themes, bracket pairs, indent guides, language feature providers, markers and the diff algorithms. Its types stay internal until their shape settles; `TKCode.Arc.Editor.Controls` is the public face.
- `TKCode.Arc.Editor.Controls` (new package): `CodeEditor`, the Avalonia control over the editor engine, enabled with `UseArcCodeEditor()`. Includes `Text` (two-way), `LanguageId`, `IsReadOnly`, `TabSize`, `InsertSpaces`, `WordWrap`, `ShowLineNumbers`, `ShowIndentGuides`, `SmoothScrolling` and `TextChanged`; Monaco's keybindings, auto-closing pairs and auto-indent; column selection, mouse selection, IME inline composition, layered rendering, overlay scroll bars, 89 Monaco languages with incremental Monarch highlighting, bracket pair colorization, indent guides, and `CodeEditorToken`.
- `CodeEditor` editing features, as in Monaco (Ctrl stands for Cmd on macOS):
  - Find and replace (Ctrl+F / Ctrl+H, match case, whole word, regular expression, find in selection, preserve case, replace all).
  - Code folding from indentation, `#region` markers and folding range providers (`Folding`, default true).
  - Line operations, line and block comments (Ctrl+/, Shift+Alt+A), bracket navigation, indentation commands, expand / shrink selection, cursor undo (Ctrl+U).
  - Multiple cursors, occurrence and symbol highlights, drag-and-drop text, clickable links (`LinkOpening`), and invisible or look-alike character highlighting.
  - VS Code syntax snippets (`InsertSnippet(string)`), minimap (`ShowMinimap`, default true) and overview ruler, sticky scroll (`StickyScroll`, `StickyScrollMaxLineCount`), CSS color swatches and picker (`ColorDecorators`), document / selection formatting (`FormatOnType`, `FormatOnPaste`), and linked HTML tag editing (`LinkedEditing`).
  - Language features from providers (completion, hovers, diagnostics with F8 / Shift+F8, parameter hints, code actions, rename, go to definition / references / implementations and peek views, code lenses, inlay hints, inline completions as ghost text, semantic tokens), screen reader accessibility, `TabFocusMode` (Ctrl+M), and touch selection and momentum scrolling.
- `DiffEditor` (new, `TKCode.Arc.Editor.Controls`): shows the differences between two texts like Monaco's diff editor, side by side with aligned lines or inline (`RenderSideBySide`), with changed lines and characters highlighted, moved blocks, an overview ruler of the changes, revert arrows, F7 / Shift+F7 navigation and collapsed unchanged regions (`HideUnchangedRegions`). Includes `OriginalText`, `ModifiedText` (two-way), `LanguageId`, `IgnoreTrimWhitespace`, `IsReadOnly`, `DiffComputed` and `DiffEditorToken`.
- `TKCode.Arc.Editor.Lsp` (new package): a Language Server Protocol client for the code editor. `LanguageClient` talks to any language server over a pair of streams (JSON-RPC 2.0, source-generated serialization, AOT and trimming safe); `CodeEditor.AttachLanguageClient(client, documentUri)` syncs the document incrementally and hooks up diagnostics, completion, hover, signature help, navigation, highlights, rename, code actions, code lenses, formatting, symbols, folding, selection ranges, semantic tokens, inlay hints, colors and linked editing.
- `Sidebar.SectionHeaderTrailingTemplate` and `Sidebar.TrailingPlacement` with `SidebarTrailingPlacement` (`TKCode.Arc.Blocks`): custom trailing content on section headers and `TrailingPlacement="End"` to align row trailing content to the right edge ([#186](https://github.com/AIDotNet/TKCode.Arc/issues/186)).
- `TimePicker` second precision and column drop-down layout: `Precision` (`Minute` / `Second`), `SecondStep`, and `DropDownLayout` (`Auto` / `List` / `Columns`) with keyboard navigation across columns ([#194](https://github.com/AIDotNet/TKCode.Arc/issues/194)).
- `DatePicker` and `TimePicker` prefix icon: `TimePicker.Prefix` (new) and `DatePicker.Prefix` now carry the calendar / clock icon and can be replaced or hidden via `Prefix="{x:Null}"` ([#195](https://github.com/AIDotNet/TKCode.Arc/issues/195)).
- `GlassBackdrop.Mode` (`Brush` or `Native`) and `GlassBackdrop.Cache` (`TKCode.Arc.Special`): `Native` uses Avalonia 12.2's `Visual.BackdropEffect` for `GlassCard`, `GlassMenu`, `GlassSegmented` and `GlassTabBar` without needing `GlassBackdrop.Source` ([#188](https://github.com/AIDotNet/TKCode.Arc/issues/188)).
- `Tabs` browser-style tabs (`TKCode.Arc`): `Tabs.Variant` (`Pill` or `Card`), closable tabs (`TabItem.IsClosable`, `Tabs.AreTabsClosable`, `TabCloseRequested`, `CloseTabCommand`), and an add-tab button (`Tabs.IsAddButtonVisible`, `TabAddRequested`, `AddTabCommand`) ([#187](https://github.com/AIDotNet/TKCode.Arc/issues/187)).

### Fixed

- `Tooltip` (`TKCode.Arc`): a control set as `arc:Tooltip.Tip` now inherits the trigger's `DataContext` via `ArcContentSwap` applying `ContentTemplate` only to non-control data, and tooltip text keeps the bubble's foreground even under host `TextBlock` styles ([#190](https://github.com/AIDotNet/TKCode.Arc/issues/190)).
- `WindowCaptionButtons`: on Windows, hovering minimize, maximize / restore or close no longer shows both the system tooltip and the Arc tooltip at once ([#191](https://github.com/AIDotNet/TKCode.Arc/issues/191)).
- `ArcGlyph` (and `LucideIcon`): a glyph without an explicit or inherited `Foreground` now draws in the theme's `Foreground` token instead of invisible or black ([#192](https://github.com/AIDotNet/TKCode.Arc/issues/192)).
- `ReorderableList` in a height-limited `ScrollViewer`: the lifted row and its shadow now draw in the overlay layer while dragging so they are not clipped by the scroll viewport ([#193](https://github.com/AIDotNet/TKCode.Arc/issues/193)).
- `ShareSheet`: the button and panel contents no longer jitter by a pixel while springing open or folding back ([#189](https://github.com/AIDotNet/TKCode.Arc/issues/189)).

## 1.3.1 (2026-11-23)

The stable patch release of everything shipped in `1.3.1-preview.1` (`Card` hover fix [#174](https://github.com/AIDotNet/TKCode.Arc/issues/174), `ArcThemeBuilder` `FontFamily` overloads [#173](https://github.com/AIDotNet/TKCode.Arc/issues/173)) and `1.3.1-preview.2` (`PdfViewer.Source` binding conversion [#175](https://github.com/AIDotNet/TKCode.Arc/issues/175)), plus the changes that ship here for the first time: `Slider` / `ElasticSlider` bubble visibility ([#176](https://github.com/AIDotNet/TKCode.Arc/issues/176)), `Sidebar` section and expanded-state data binding ([#177](https://github.com/AIDotNet/TKCode.Arc/issues/177)), StreamMark code block typography resources ([#178](https://github.com/AIDotNet/TKCode.Arc/issues/178)), nested block state isolation ([#179](https://github.com/AIDotNet/TKCode.Arc/issues/179)), `MarkdownStream.ShowCaret` ([#180](https://github.com/AIDotNet/TKCode.Arc/issues/180)), and dependency/native updates led by Avalonia `12.2.0`. No existing public API is removed or renamed. Install it without `--prerelease`. The notes of each preview follow below.

### Upgrading from 1.3.0

- Set every `TKCode.Arc*` package to `1.3.1`.
- Avalonia moves from `12.1.6` to `12.2.0` (package range `[12.2.0, 13.0.0)`). Update your application's Avalonia packages to `12.2.0` or any later `12.x` release.
- No existing public API changes; no code changes are required.

### Added

- `Slider.IsBubbleVisible` and `ElasticSlider.IsBubbleVisible` (`TKCode.Arc`, default `true`): set to `false` to hide the floating value bubble / drag tag during pointer interaction and dragging ([#176](https://github.com/AIDotNet/TKCode.Arc/issues/176)).
- `Sidebar.SectionsSource`, `SectionHeaderMember` / `SectionHeaderMemberBinding`, `SectionItemsMember` / `SectionItemsMemberBinding`, `SectionIsCollapsibleMember` / `SectionIsCollapsibleMemberBinding`, `SectionIsExpandedMember` / `SectionIsExpandedMemberBinding`, `SectionIsVisibleMember` / `SectionIsVisibleMemberBinding`, and `IsExpandedMember` / `IsExpandedMemberBinding` (`TKCode.Arc.Blocks`): bind grouped navigation sections and item/section expanded state directly from view-model collections, with `SidebarSection` passthrough, instance preservation across collection updates, and coexistence with `ItemsSource` and explicit `Sections` ([#177](https://github.com/AIDotNet/TKCode.Arc/issues/177)).
- `MarkdownResourceKeys.CodeFontSize` (`"Md.CodeFontSize"`) and `MarkdownResourceKeys.CodeLineHeight` (`"Md.CodeLineHeight"`), with `init` setters on `MarkdownStyle.CodeFontSize` and `MarkdownStyle.CodeLineHeight` (`TKCode.Arc.StreamMark`): override fenced code block font size and line height independently from body typography via Avalonia resources or `MarkdownResourceAlias` ([#178](https://github.com/AIDotNet/TKCode.Arc/issues/178)).
- `MarkdownStream.ShowCaret` (`TKCode.Arc.StreamMark`, default `true`): hide or toggle the streaming caret at construction time or mid-stream from any thread, with immediate repaint on change ([#180](https://github.com/AIDotNet/TKCode.Arc/issues/180)).

### Changed

- Updated dependencies:
  - Avalonia `12.1.6` → `12.2.0` (package range `[12.2.0, 13.0.0)`).
  - Mermaider `0.17.0` → `0.18.0` (`TKCode.Arc.StreamMark.Mermaid`).
  - Template package references (`TKCode.Arc.Templates`): `Microsoft.Extensions.DependencyInjection` `10.0.14` → `10.0.15`, `Microsoft.NET.Test.Sdk` `18.11.0` → `18.12.0`.
  - .NET SDK pin (`global.json`): `11.0.100-rc.2.26504.105` → `11.0.100` (GA).
  - Native and browser assets: PDFium `chromium/8111` → `chromium/8165` (`TKCode.Arc.Pdf.Native`), pdf.js `6.4.299` → `6.5.438` (`TKCode.Arc.Pdf.Browser`), miniaudio `0.11.25` → `0.11.26` (`TKCode.Arc.Audio.Native`), and RaTeX `ae391d72` → `d49c6fad` (`v0.1.16+`, `TKCode.Arc.StreamMark.RaTeX`).

### Fixed

- `TKCode.Arc.StreamMark`: nested code, diagram, diff, and collapsible blocks inside containers (such as blockquotes, callouts, lists, and collapsible sections) now isolate their `BlockStateStore` keys per block instead of colliding on the outer segment index, preventing sibling nested blocks from sharing highlight, collapsed, or rendered diagram state ([#179](https://github.com/AIDotNet/TKCode.Arc/issues/179)).

## 1.3.1-preview.2 (2026-11-23)

A patch preview for [#175](https://github.com/AIDotNet/TKCode.Arc/issues/175). `PdfViewer.Source` (and `Pdf.Source`)
now follows a binding to a path or address (`string`), a `Uri` or the document's bytes (`byte[]`), so a viewer bound to
a view model opens the document and switches when the view model changes; before, only a `PdfSource` reached it and the
viewer stayed empty. The new `PdfSourceConverter` does the conversion; a `PdfDocument` you opened yourself still goes to
`Document`. No existing public API changes. Install it with `--version 1.3.1-preview.2`.

## 1.3.1-preview.1 (2026-11-21)

A patch preview for two issues. `Card` no longer replays its hover lift when a text box or drop-down inside it takes the
pointer ([#174](https://github.com/AIDotNet/TKCode.Arc/issues/174)), and `ArcThemeBuilder` gained `BodyFontFamily`,
`DisplayFontFamily`, `MonoFontFamily` and `FontFamily` methods that take a `FontFamily`, with a new Fonts section in the
Theming guide ([#173](https://github.com/AIDotNet/TKCode.Arc/issues/173)). No existing public API changes. Install it with
`--version 1.3.1-preview.1`.

## 1.3.0 (2026-11-20)

The stable release of everything shipped in `1.3.0-preview.3` and `1.3.0-preview.4`, plus the changes that ship here
for the first time: the rebuilt `ModelTraining` explainer, the new `ArmingSwitch` (Special › Loaders) and a `Drawer`
whose content can fill the panel ([#168](https://github.com/AIDotNet/TKCode.Arc/issues/168)). The previews bring
StreamMark, the streaming Markdown engine under `Markdown` and `ChatThread`, into the TKCode.Arc repository as four
packages (`TKCode.Arc.StreamMark`, `.StreamMark.TextMate`, `.StreamMark.RaTeX`, `.StreamMark.Mermaid`), replace Markdig
with StreamMark's own incremental parser, and speed streaming up end to end. No public API of a package that shipped in
1.2.0 is removed or renamed. Install it without `--prerelease`. The notes of each preview follow below.

### Upgrading from 1.2.0

- Set every `TKCode.Arc*` package to `1.3.0`. Avalonia stays on 12.1.6 or a later 12.x.
- Apps that use `Markdown`, `ChatThread` or `TKCode.Arc.Highlighting` need no code change. Remove any direct
  `TKCode.StreamMark.*` reference, or move it to the matching `TKCode.Arc.StreamMark*` package (see `1.3.0-preview.3`
  below); the old and the new packages hold the same types and cannot be used together.
- Arc no longer brings Markdig. An app that used Markdig itself adds its own package reference; StreamMark plugins that
  registered Markdig extensions move to `MarkdownProfileBuilder.AddBlockRule` / `AddInlineRule`.
- `ModelTraining` looks and runs differently (see Changed). Its old label texts and token kinds still compile but are
  marked `[Obsolete]` and are no longer shown.

### Added

- `ArmingSwitch` (`TKCode.Arc.Special`, Special › Loaders): a guarded switch for an action that must never fire by
  accident. Lift the translucent cover, throw the chrome toggle until the lamp lights, then hold the lamp for
  `HoldDuration` to run `ConfirmAction`. `Status` with `StatusChanged`, `CoverOpenChanged`, `ArmedChanged` and
  `Confirmed`; `IsAutoSafeEnabled`, `IsLocked`, per-status texts, `OpenCover()`, `CloseCover()`, `Arm()` and
  `MakeSafe()`. Closing the cover or pressing Escape makes it safe; reduced motion is honoured.
- `Drawer.IsScrollable` (default true) turns the body's built-in scroller off, so content such as a `Grid` with a `*` row
  receives the drawer's remaining height; `Drawer.BodyPadding` sets the spacing around the body (#168).
- `ModelTraining`: properties for the classes, layers, data sizes, epochs, losses, accuracy and target, `DefaultStep`,
  `CurrentStep` and `GoToStep(int)`, and label texts for the new layout.

### Changed

- `ModelTraining` is rebuilt: stacks of training and held-out data, a 3-4-4-2 network on layered plates whose useful
  connections strengthen, class probabilities, loss and epoch readouts with a loss chart, a held-out evaluation and a
  five-step bar (batch, forward pass, backward pass, epochs, evaluate) with captions. The run loops seamlessly; picking a
  step jumps there; resting the pointer on a stack or layer shows a detail and slows the run. Reduced motion shows the
  finished run. The built-in sample loss now falls from 0.69 to 0.08.

### Deprecated

- `ModelTrainingLabels.PhaseNames` (use `Steps`, which it forwards to) and the label texts and token kinds the new
  `ModelTraining` layout no longer shows.

### Fixed

- `Drawer` content stretches to the panel's height, so a `Grid` with a `*` row fills the drawer, and actions sit at the
  bottom of a short body (#168).
- `TKCode.Arc.StreamMark`: a streaming paragraph that mixes Chinese and English now breaks its lines the same way as
  the finished paragraph, also when one font covers both scripts (as on Linux without CJK fonts).

## 1.3.0-preview.4 (2026-11-20)

StreamMark now parses Markdown incrementally without Markdig. It commits completed lines, reuses finished blocks,
list items and table rows, and resolves late link and footnote definitions without parsing the entire reply again.
`Markdown` and `ChatThread` keep their existing streaming APIs. This release batches UI updates and reduces work on
highlighting, layout and bubble resizing during fast streams.

Plugins that used Markdig hooks in `1.3.0-preview.3` can register `IBlockSyntaxRule` and `IInlineSyntaxRule` with
`MarkdownProfileBuilder.AddBlockRule` and `AddInlineRule`. For a complete document, use `MarkdownParser.Parse`.

## 1.3.0-preview.3 (2026-11-19)

StreamMark moves into the TKCode.Arc repository. Its four packages share the Arc version; the `StreamMark.*`
C# namespaces stay the same. TextMateSharp and its grammars update to 2.0.5, and Mermaider updates to 0.17.0.

### Migrate existing StreamMark references

Apps using only `TKCode.Arc.Markdown` or `TKCode.Arc.Highlighting` get the new dependencies on upgrade. Replace any
direct references to the old packages. The packages contain types with the same names, so remove the old references
before adding the new ones.

| Old package | New package |
|---|---|
| `TKCode.StreamMark.Core` and `TKCode.StreamMark.Avalonia` | `TKCode.Arc.StreamMark` |
| `TKCode.StreamMark.Highlighting.TextMate` | `TKCode.Arc.StreamMark.TextMate` |
| `TKCode.StreamMark.RaTeX` | `TKCode.Arc.StreamMark.RaTeX` |
| `TKCode.StreamMark.Mermaid` | `TKCode.Arc.StreamMark.Mermaid` |

If XAML names the assembly, change `assembly=StreamMark.Avalonia` to `assembly=TKCode.Arc.StreamMark`.
`TKCode.StreamMark.Theme.AtomUI` has no replacement; use `MarkdownResourceAlias` to map the `Md.*` resources to your theme.

## 1.2.0 (2026-11-19)

The stable release of everything shipped in `1.2.0-preview.1` to `1.2.0-preview.6`, plus two changes that ship here for
the first time: the new `TKCode.Arc.Ribbon` package, an Office-style ribbon for command-heavy desktop apps
([#166](https://github.com/AIDotNet/TKCode.Arc/issues/166)), and Avalonia 12.1.6. The previews bring a richer
`TerminalView` and the fixes of the architecture review ([#157](https://github.com/AIDotNet/TKCode.Arc/issues/157)),
public API tracking for every package, field label customization, `CodeMagicMove`, `CelebrateButton`, `FeedbackMorph`
and the `CodeReview` block, and the 3D engine with `Viewport3D` and `ModelViewer` as preview packages
(`TKCode.Arc.Graphics3D*`, whose API stays preview-grade). No public API is removed or renamed. Install it without
`--prerelease`. The notes of each preview, with every detail and issue link, follow below.

### Upgrading from 1.1.1

- Set every `TKCode.Arc*` package to `1.2.0`. The packages need Avalonia 12.1.6 or a later 12.x.
- `TKCode.Arc.Special` no longer brings StreamMark, Markdig or TextMate, and `TKCode.Arc.Blocks` no longer brings
  TextMate (since `1.2.0-preview.1`). An app that shows colored code in blocks or special components adds
  `TKCode.Arc.Highlighting` and calls `UseArcHighlighting()` inside `UseArc(...)`.

### Changed

- Avalonia 12.1.6 (was 12.1.5): the repository builds and tests against it, and the packages ask for
  `[12.1.6, 13.0.0)`. It brings browser clipboard and safe-area fixes and native resource leak fixes.

### Added

- **Ribbon** (new package `TKCode.Arc.Ribbon`, `UseArcRibbon()`; issue #166): `Ribbon` holds `RibbonTab`s, each tab
  holds `RibbonGroup`s, each group holds commands. `RibbonButton` lays out an icon and a label as `Large` (icon over
  label, the full height of the group), `Medium` (icon beside label, three to a column) or `Small` (icon alone);
  `RibbonToggleButton` stays on or off (`IsChecked`, `IsCheckedChanged`); `RibbonDropDownButton` opens a menu of Arc
  `MenuEntry` rows (inline, or `ItemsSource` / `ItemTemplate`); `RibbonSplitButton` runs its default action from the
  icon and opens its menu from the chevron part; `RibbonSeparator` starts a new column; any other control stacks like a
  medium command. Tooltips show the label with `Shortcut` and `Description`.
  - Adaptive groups: when the ribbon is narrower than its groups they shrink one step at a time (large to medium, then
    everything small, then the whole group collapses into a button that shows it in a drop-down). Each command stops
    at its `MinSize`; steps that would not save room are skipped; a higher `ReductionPriority` shrinks first and equal
    groups take turns from the right; `CanCollapse="False"` keeps a group expanded. The layout depends only on the width.
    Groups can show a launcher button (`IsLauncherVisible`, `LauncherClick`, `LauncherCommand`).
  - The ribbon: `SelectedIndex` / `SelectedTab` with `SelectionChanged`, an accent underline that glides between tabs,
    contextual tabs (`IsContextual`, hidden and shown with `IsVisible`), `LeftContent` / `RightContent` for a File menu or
    a search box, and `IsMinimized` (the end button, Ctrl+F1 or a double-click on a tab) to collapse it to its tab row;
    a tab then opens its groups in a pop-up until a command runs. `ItemInvoked` reports every command the user runs,
    with the menu row when it came from a menu.
  - `QuickAccessToolBar`: its own small commands (`Items`) and the ribbon commands pinned by their `QuickAccessKey`
    (`Keys`, an observable list to save and restore). Users pin and unpin commands from a command's context menu (also
    Shift+F10) or the toolbar's customize menu; a pinned copy runs the ribbon command and follows its icon and state.
    Place it in an `ArcWindow` title bar or above or below the ribbon, and link it with `Ribbon`.
  - Keyboard: the tab row is one tab stop (arrows, Home, End), ArrowDown enters the groups, arrows move between commands,
    Escape returns to the tab. Built-in text in en-US, zh-CN and zh-TW. AOT and trimming safe, no reflection.
  - Gallery: a new "Ribbon" group with seven examples.

## 1.2.0-preview.6 (2026-11-19)

This patch preview fixes a crash in `ModelViewer` when a model is replaced while the previous one is still loading.

### Fixed

- `ModelViewer` no longer throws `ObjectDisposedException` when a new `Source` or `Model` replaces a load that is still
  running. The finished load used to read the token of the source that the replacement had already disposed
  (`TKCode.Arc.Graphics3D.Controls`, preview).

## 1.2.0-preview.5 (2026-11-19)

This preview adds four components rebuilt after their Arc designs: `CodeMagicMove` (Special › Type), a code block that
animates between versions of a snippet; `CelebrateButton` and `FeedbackMorph` (Special › Loaders), a confetti success
button and a feedback button that morphs into a form; and the `CodeReview` block (Blocks › Developer), a pull request
review in one card.

### Added

- `CelebrateButton` (`TKCode.Arc.Special`, Special › Loaders): an accent capsule for milestones. A press runs
  `Action`; while its task runs a spinner and `PendingLabel` show, a success bursts confetti from the button's outline,
  kicks the button and turns the label into a check with `SuccessLabel` while the width springs to fit, and a failure
  shows `ErrorLabel` without a burst. Two-way `Status` (`CelebrateButtonStatus`) for driving it from outside,
  `StatusChanged` (`CelebrateButtonStatusChangedEventArgs`), `ResetAfter` (2.4 s), `Cooldown` (1.2 s),
  `ParticleCount` (44, at most 180 in the air), `ConfettiColors`, `Celebrate()` and `Reset()`. Reduced motion keeps
  only a crossfade of the label; the confetti loop stops when the last piece fades.
- `FeedbackMorph` (`TKCode.Arc.Special`, Special › Loaders): a feedback button that springs open into a small form (a question, five mood
  faces, a note and a send button) and folds into a thank-you pill, all in one shape
  ([ADR 0053](design/decisions/0053-code-and-feedback-design-reference.md),
  [spec](design/components/special/loaders/feedback-morph.md)). `SubmitHandler` receives a `FeedbackMorphSubmission`
  (mood and note); a failed send keeps the panel open with an error and the draft. `Side` and `Align` choose which way
  the panel grows, `Moods` replaces the scale (`FeedbackMood`, `FeedbackMoodCollection`, `FeedbackFace`), and
  `SelectedMood`, `Message` and `IsOpen` bind both ways, with `Submitted`, `StateChanged` and `SelectionChanged`.
- `CodeMagicMove` (`TKCode.Arc.Special`, Special › Type): a code block that moves between versions of a snippet. Words that stay glide to
  their new line and column, removed words fade and lift out, and new code types in behind an accent caret while the
  block follows the new line count. Changed lines carry a band with an accent rule, the header counts added and removed
  lines, and step dots, the arrow keys and a sideways drag (scrub, commit past a third or on a flick, otherwise rewind)
  walk through `Steps` (`CodeMagicMoveStep`: `Code`, `Title`, `Description`, `FileName`). `Value` / `ValueChanged`,
  `AutoPlay`, `Interval`, `Speed`, `IsPaused`, `Label` and `AccentBrush`; colors come from the highlighting package
  (`UseArcHighlighting()`, `Language`). Reduced motion changes steps at once and keeps autoplay off (ADR 0053).
- `CodeReview` (`TKCode.Arc.Blocks`, Blocks › Developer): a pull request review in one card. File
  tabs track open conversations and what was viewed, a syntax-colored unified diff takes a comment on any line (with an
  optional suggested change), threads fold to one line once resolved, suggestions are applied straight into the diff and
  Approve sends the review with its pending comments, then turns into Approved (Undo withdraws it). Data types
  `CodeReviewPullRequest`, `CodeReviewFile`, `CodeReviewDiffLine`, `CodeReviewThread`, `CodeReviewComment`,
  `CodeReviewSuggestion`, `CodeReviewPerson`, `CodeReviewSubmission` and `CodeReviewLabels`; events report every
  action. The diff is colored through the library's highlighting contract (install `UseArcHighlighting()`). Design
  reference: Arc Code review ([ADR 0053](design/decisions/0053-code-and-feedback-design-reference.md)).

## 1.2.0-preview.4 (2026-11-19)

This preview adds field label customization and fixes picker localization, Combobox pointer interaction, and
Drawer spacing. ArcGallery also applies the selected motion setting to demos that set their own motion level (#161).

### Added

- `Field.LabelFontWeight` sets the visible label's font weight on a field or on a container for its fields.
  Per-field values override the inherited setting, and unset labels use the theme weight (#163).

### Fixed

- Clicking the Combobox chevron toggles the list and focuses the search input on open (#163).
- DatePicker, Calendar, DateRangePicker and TimePicker use Arc language resources for their built-in text.
  Changing the language updates existing controls and leaves app-supplied text in place (#165).
- Drawer header and body spacing follows the narrow layout and its template margins can be overridden with styles (#164).

## 1.2.0-preview.3 (2026-11-17)

The third preview of 1.2 (1.2.0-preview.2 was never published) adds a 3D engine and its controls as four new preview packages that share the release version. Nothing changes in the other packages' API: they are republished at 1.2.0-preview.3 with the
Terminal build fix of [#162](https://github.com/AIDotNet/TKCode.Arc/issues/162). 

### Graphics3D (preview packages)

`TKCode.Arc.Graphics3D`, `TKCode.Arc.Graphics3D.WebGpu`, `TKCode.Arc.Graphics3D.Controls` and `TKCode.Arc.Graphics3D.Browser` are previews released with the other packages; their API may change between previews without a deprecation period.

- **`TKCode.Arc.Graphics3D` (new, preview)**: a 3D engine for .NET with no UI dependency, in the
  namespace `TKCode.Arc.Graphics3D` ([ADR 0051](design/decisions/0051-graphics3d-package.md),
  [architecture](design/architecture/graphics3d.md)). Scene graph (`Scene`, `Object3D`, `Mesh`, `InstancedMesh`,
  `SkinnedMesh`, `Line`, `Points`, `Sprite`), geometries and curves, node-based materials (`BasicMaterial`,
  `LambertMaterial`, `PhongMaterial`, `ToonMaterial`, `StandardMaterial`, `PhysicalMaterial`, `NodeMaterial`; graphs built
  with `Shading.Sl`), lights with shadow maps, image-based lighting from HDR panoramas, the glTF material layers (clear coat, sheen, specular, transmission and
  volume, iridescence, anisotropy), post-processing
  (ambient occlusion, depth of field, outlines, bloom, vignette, grading, FXAA, and full-screen passes of your own built
  from shader nodes: `PostPass`), tone mapping, fog, animation
  (`AnimationMixer`), glTF 2.0 loading (`GltfLoader`) with built-in PNG, JPEG, Radiance HDR and KTX2 (Basis Universal ETC1S and UASTC, decoded
  to RGBA) decoders, Draco and meshopt decompression in managed code (`DracoDecoder`, `MeshoptDecoder`, `Ktx2Decoder`) and animation of material, light
  and camera properties (`KHR_animation_pointer`), ray casting with a
  BVH (`Raycaster`), `OrbitControls`, helper objects, an optional render thread (`ThreadedGraphicsDevice`: the calling thread records each
  frame and a thread that owns the context plays it back), and a renderer over a WebGPU-shaped hardware interface with an OpenGL
  ES 3.0 / OpenGL 3.3 backend. It is not covered by the deprecation rule: its API may change
  between previews.
- **`TKCode.Arc.Graphics3D.WebGpu` (new, preview)**: `WgpuDevice`, a `GraphicsDevice` over
  [wgpu-native](https://github.com/gfx-rs/wgpu-native) (Metal, Vulkan, Direct3D 12), with compute shaders
  ([architecture, section 12](design/architecture/graphics3d.md)). The native library is not in the package: pass the
  path of `libwgpu_native` (v29) to `WgpuDevice.Create`. It draws the same pictures as the OpenGL device from the same
  shader text. Verified off-screen on macOS (Metal) and in a Linux container (Vulkan on Mesa's software rasterizer);
  in a window it shows through `Viewport3D.DeviceFactory` (read back into a bitmap), tried on macOS (Metal) and on
  Windows (Vulkan, an NVIDIA card). On wgpu's OpenGL ES backend multisampled targets and viewport changes inside a pass
  come out wrong, and Direct3D 12 has not been run.
- **`TKCode.Arc.Graphics3D` hardware interface, added for it**: `ShaderLanguage.Glsl450`, `BufferUsage.Storage`,
  `DeviceCapabilities.ComputeShaders` / `MaxComputeWorkGroupSize` / `MaxComputeWorkGroups` / `MaxStorageBuffers`,
  `GraphicsDevice.CreateComputeProgram` / `SetStorageBuffer` / `DispatchCompute` / `ReadBuffer` (they throw
  `NotSupportedException` on the OpenGL device, which has no compute stage), `GraphicsDevice.SupportsVertexFormat`, and
  `GpuCompute`, which runs a GLSL kernel over arrays on the GPU (buffers in, buffers out).
- **`TKCode.Arc.Graphics3D.Controls` (new, preview)**: `Viewport3D`, which draws a scene inside the
  Avalonia composition tree and renders on demand, and `ModelViewer`, which shows a glTF file or any object with studio
  lighting, a ground shadow, orbit controls, auto-rotation and a reset button; register them with `UseArcGraphics3D()`. On macOS it works under
  Avalonia's default Metal renderer (its own OpenGL context, pictures handed over as IOSurfaces); elsewhere it uses
  `OpenGlControlBase`. Where neither works (software rendering) it falls back to an off-screen context of its own and a
  bitmap; `Viewport3D.Presentation` says which way is in use. `UseRenderThread` moves the drawing to a render thread where the
  viewport owns its context, and `DeviceFactory` lets it draw with a device of the application's choice (the WebGPU
  backend, for example), read back into a bitmap. `ModelViewer`'s built-in text is in en-US, zh-CN and zh-TW, and its `Source` takes a file path, an `avares://`
  resource or an `http(s)://` address.
  Verified on macOS, on Windows (one machine with an NVIDIA card: ANGLE / Direct3D 11, the software mode, the driver's
  OpenGL through WGL, and WebGPU over Vulkan) and on Linux (X11 with Mesa's software OpenGL, in a container); real Linux
  GPU drivers, Wayland and other Windows graphics hardware are untested.
- **`TKCode.Arc.Graphics3D.Browser` (new, preview)**: `Viewport3D` and `ModelViewer` in the browser
  (WebAssembly). Avalonia.Browser shares neither its WebGL context nor textures and `OpenGlControlBase` never starts
  there, so the viewport draws in a WebGL 2 context of its own on a canvas that is never shown, and presents the picture
  as a bitmap (`Viewport3D.Presentation` reads `Bitmap`): one read-back per drawn frame. A browser app references the
  package and adds `UseArcGraphics3DBrowser()` to `UseArc(...)`; its project file needs nothing else. Without the
  package `RendererError` says what is missing. Verified in headless Chromium with software WebGL only; real graphics
  hardware, Firefox and Safari are untested.
- `TKCode.Arc.Graphics3D`: the OpenGL backend declares a delegate for every native signature shape it calls
  (`GlSignatures`), which the WebAssembly build needs to make its interpreter-to-native trampolines; without them the
  first `glClearColor` ends the program in the browser. `GlDevice` reports ETC2, S3TC and ASTC support from WebGL's own
  extension names under WebGL 2 (ETC2 is not mandatory there).

## 1.2.0-preview.1 (2026-11-17)

The first preview of 1.2: the fixes from the architecture review
([#157](https://github.com/AIDotNet/TKCode.Arc/issues/157)) and a richer `TerminalView`.

- **Terminal.** `TerminalView` draws the rest of what the terminal core already captures: bold and italic faces, every
  underline style, grapheme clusters and emoji, box drawing and Powerline glyphs, and a blinking cursor
  ([#139](https://github.com/AIDotNet/TKCode.Arc/issues/139)–[#143](https://github.com/AIDotNet/TKCode.Arc/issues/143)).
  Hosts can add their own drawing and glyphs.
- **Dependencies.** `TKCode.Arc.Special` no longer pulls in StreamMark, Markdig or TextMate, and `TKCode.Arc.Blocks` no
  longer pulls in TextMate. Call `UseArcHighlighting()` yourself to keep colored code.
- **Backends.** The audio, video and PDF backends can be enabled from `UseArc(...)`, and controls follow a backend
  that arrives late, as a browser's `UseAsync()` can.
- **New helpers.** Fonts can be registered from `UseArc(...)`; Core adds `ArcColor` and `ArcFormatting.Bytes`.
- **Public API is tracked.** Every package's public API is now listed in `PublicAPI.Shipped.txt` /
  `PublicAPI.Unshipped.txt` and checked at build time.

Nothing is removed and no signature changes. Some defaults do change:
- `UseArcSpecial()` / `UseArcBlocks()` no longer enable highlighting;
- `TerminalView` looks different, and its default font starts with Geist Mono.

See Changed for both. Install it with `--version 1.2.0-preview.1` (or `--prerelease`).

### Added

- `ArcColor` (Core: `Lerp`, `LerpOklab`, `WithOpacity`) and `ArcFormatting.Bytes` ("512 B", "19 KB", "2.4 MB",
  "1.5 GB"). These are the shared helpers that controls used to write for themselves
  ([#148](https://github.com/AIDotNet/TKCode.Arc/issues/148)). The activity components' byte sizes now come from
  `ArcFormatting.Bytes`, which also shows gigabytes; before, sizes over 1 GB read in MB.
- `UseArcFonts()` and `UseArcPixelFonts()` (TKCode.Arc.Fonts) register Geist, Geist Mono and the pixel fonts from
  `UseArc(...)`, the same as `WithArcFonts()` / `WithArcPixelFonts()`; calling both is harmless. TKCode.Arc.Fonts now
  references TKCode.Arc.Foundation ([#151](https://github.com/AIDotNet/TKCode.Arc/issues/151)).
- **Backends follow late arrivals** ([#149](https://github.com/AIDotNet/TKCode.Arc/issues/149)):
  - `ArcAudio.BackendChanged` and `ArcPdf.BackendChanged` join `ArcVideo.BackendChanged`. All three are raised once per
    change, and setting the same backend again raises nothing.
  - `VideoPlayer` and `MediaPlayer` replace their player when the process backend changes, for example when a browser's
    `UseAsync()` finishes after they were created. `MediaPlayer` does so only when its `AudioBackend` is not set.
  - `PdfViewer` and the attached `Pdf.Source` open the source again when it failed with `BackendUnavailable`.
- **`UseArc(...)` entries for the platform backends** ([#149](https://github.com/AIDotNet/TKCode.Arc/issues/149),
  [#151](https://github.com/AIDotNet/TKCode.Arc/issues/151)):
  - `UseArcAudioNative()`, `UseArcAudioBrowser()`, `UseArcVideoNative()`, `UseArcVideoBrowser()`, `UseArcPdfNative()`
    and `UseArcPdfBrowser(assetsUrl)` enable the backend when the app starts and show up in `ArcRuntime.Packages`.
  - The Video and Pdf ones also enable `UseArcVideo()` / `UseArcPdf()`.
  - The browser ones start loading without waiting; the controls move over when the backend arrives.
  - The static `Use()` / `UseAsync()` methods stay as they are.
  - `TKCode.Arc.Audio.Native` and `TKCode.Arc.Audio.Browser` now reference `TKCode.Arc.Foundation` for this.
- **`TKCode.Arc.Terminal`, text** ([#139](https://github.com/AIDotNet/TKCode.Arc/issues/139)): SGR 1 and 3 draw with the
  family's bold, italic and bold-italic faces, or synthesized ones when it has none; a fallback font is asked for the
  same style. New `TerminalView` properties: `FontWeight`, `BoldFontWeight` (default `Bold`; below `SemiBold` it is not
  emboldened), `LineHeight` (default 1), `BoldIsBright` (default `false`) and `TextBlink` (default `true`: SGR 5 and 6
  text blinks while it is on screen).
- **`TKCode.Arc.Terminal`, decorations** ([#140](https://github.com/AIDotNet/TKCode.Arc/issues/140)): single, double,
  curly, dotted and dashed underlines in the SGR 58 color or the foreground, strikethrough and overline. `CellMetrics`
  gains `UnderlinePosition`, `StrikethroughPosition`, `StrikethroughThickness` and `BoxThickness`, as init-only
  properties, so its constructor is unchanged. `TerminalView.HoveredLink` and `LinkForeground` underline the link under
  the pointer, with a double line where the text is already underlined.
- **`TKCode.Arc.Terminal`, clusters** ([#141](https://github.com/AIDotNet/TKCode.Arc/issues/141)): combining marks, ZWJ
  sequences, flags, skin tones and keycaps are shaped with HarfBuzz and stay on the grid. VS15 and VS16 pick text or
  emoji presentation. Emoji are drawn from the platform's color emoji font, or from `EmojiFontFamily`, and scaled to fit
  their cells. ASCII text is not shaped.
- **`TKCode.Arc.Terminal`, custom glyphs** ([#142](https://github.com/AIDotNet/TKCode.Arc/issues/142)): box drawing,
  block elements, shades, braille and Powerline separators are drawn by the view in whole device pixels, so lines meet
  across cells with any font. `CustomGlyphs` (default `true`) switches this off. `TerminalBuiltInGlyphs` is public.
- **`TKCode.Arc.Terminal`, cursor and contrast** ([#143](https://github.com/AIDotNet/TKCode.Arc/issues/143)):
  - `CursorBlink` (`Program` by default: the cursor blinks when the program asks) and `CursorBlinkInterval` (600 ms).
    The cursor blinks only while the view has focus, and typing or new output shows it again.
  - `UnfocusedCursorStyle` (`Hollow`, `None` or `Same`) and `CursorBarWidth` (in DIP).
  - `CursorTextColor`, and a cursor that would disappear on the cell's background takes the cell's foreground.
  - A cursor on a wide character covers both of its cells.
  - `MinimumContrastRatio` (default 1, which turns it off; VS Code uses 4.5) adjusts text that falls below the ratio.
    Box drawing, block, braille, Powerline, emoji and invisible cells are left alone.
- **`TKCode.Arc.Terminal`, extension points**:
  - `TerminalView.Layers` takes `ITerminalRenderLayer`s, drawn below the text, above it, or above the cursor
    (`TerminalLayerPlacement`). Use them for selection, search highlights or command marks. They get a
    `TerminalRenderContext` that gives cell bounds and the colors the view uses for each cell.
  - `TerminalView.GlyphProviders` takes `ITerminalGlyphProvider`s, which draw code points of your choice (icon sets, more
    symbol ranges) as `TerminalGlyph` shapes, ahead of the built-in glyphs.
  - `TerminalView.CellBounds` and `CellAt` convert between cells and DIP coordinates.
  - `TerminalColorMath` has the WCAG luminance and contrast math, mixing, and the contrast adjustment.

### Changed

- `TerminalView` faint text (SGR 2) is now mixed halfway towards the cell's background. It used to be darkened, which
  made it darker than normal text on light themes.
- `TerminalView` defaults that change how a terminal looks. To get the earlier look back:
  - set `UnfocusedCursorStyle="Same"` to stop drawing a hollow cursor while the view does not have focus;
  - set `CursorBlink="Never"` and `TextBlink="False"` to stop blinking;
  - set `CustomGlyphs="False"` to take box drawing and block characters from the font again.
- `TerminalView`'s default `FontFamily` starts with Geist Mono (`fonts:GeistMono#Geist Mono`), Arc's code font, when the
  app registers it with `WithArcFonts()` or `UseArcFonts()`; otherwise it is the same list as before
  ([#150](https://github.com/AIDotNet/TKCode.Arc/issues/150)). Set `FontFamily` to keep the old look.
- `ArcPdfNative.Use()` no longer waits for PDFium to start while it holds its lock. A second caller waits for the same
  start, and the three native packages share one way of finding their library under `runtimes/<rid>/native`
  ([#149](https://github.com/AIDotNet/TKCode.Arc/issues/149)).
- **Dependencies** ([#147](https://github.com/AIDotNet/TKCode.Arc/issues/147)): `TKCode.Arc.Special` no longer depends
  on `TKCode.Arc.Markdown` or `TKCode.Arc.Highlighting`, and `TKCode.Arc.Blocks` no longer depends on
  `TKCode.Arc.Highlighting`. An app that uses Special no longer carries StreamMark, Markdig or TextMate; one that uses
  Blocks no longer carries TextMate. The Special components that show code (AskYourData, CodeSuggestion, DesignToCode,
  InstallSnippet) and the AI and support blocks color it through the same highlighter as `CodeBlock`, which
  `UseArcHighlighting()` installs. **To keep colored code**, add `TKCode.Arc.Highlighting` and call
  `UseArcHighlighting()` in `UseArc(...)`: `UseArcSpecial()` and `UseArcBlocks()` no longer enable it, and without it
  that code is plain text. `UseArcBlocks()` still enables `UseArcMarkdown()`.

## 1.1.1 (2026-11-17)

The stable release of everything shipped in `1.1.1-preview.1` to `1.1.1-preview.5`, plus one change that ships here
for the first time: Markdown and code highlighting leave the main package
([#132](https://github.com/AIDotNet/TKCode.Arc/issues/132), ADR 0050). `TKCode.Arc` no longer depends on StreamMark,
Markdig, TextMateSharp, its grammars or the native Oniguruma library, which made up about 8.5 MiB of a trimmed app that
used none of them. **This is a breaking change inside 1.x**, made on purpose (see Upgrading from 1.1.0); apart from it
nothing is removed, and the members that no longer apply stay as `[Obsolete]` (see Deprecated). The previews also bring
`MonthCalendar`, `SlideToConfirm`, `WindowRange` and `CursorTrailDraw`, left-hand field labels, a long-press edit menu
for Arc Mobile text fields, `TerminalView` on iOS and Android, and rebuilt `KeycapKeyboard`, `PrizeWheel`,
`BranchGraph`, `SandText`, `SplitBar` and `TocProgress`. Install it without `--prerelease`. The notes of each preview,
with every detail and issue link, follow below.

### Upgrading from 1.1.0

- **Markdown and highlighting (breaking)**: `Markdown`, `MarkdownHighlightPlugin`, `ChatThread` and `ChatComposer` (and
  their tokens) moved to the new `TKCode.Arc.Markdown` assembly. Their names, the `TKCode.Arc` namespace, the `arc:` XAML
  namespace, properties, events and token names are unchanged, but code built against an earlier `TKCode.Arc` has to be
  rebuilt. Without `UseArcHighlighting()`, `CodeBlock`, the `RichTextEditor` code blocks and Markdown's fenced code show
  plain text.
  - An app that uses `Markdown`, `ChatThread` or `ChatComposer`: add `TKCode.Arc.Markdown` and call `UseArcMarkdown()`.
  - An app that wants colored code in `CodeBlock`, the rich text editor or Markdown: add `TKCode.Arc.Highlighting` and
    call `UseArcHighlighting()`.
  - An app that uses `TKCode.Arc.Blocks`, `TKCode.Arc.Special` or `TKCode.Arc.A2UI` needs no change: these packages
    depend on both new packages, and `UseArcBlocks()`, `UseArcSpecial()` and `UseArcA2UI()` enable them.

  ```csharp
  AppBuilder.Configure<App>()
      .UsePlatformDetect()
      .UseArc(arc => arc.UseArcControls()
                        .UseArcMarkdown()        // Markdown, ChatThread, ChatComposer
                        .UseArcHighlighting());  // colored code
  ```

- **Packages**: `TKCode.Arc.Markdown` and `TKCode.Arc.Highlighting` are new on NuGet. All packages
  are still released on one version; keep them on the same one.
- **Blocks catalog**: the groups follow uiarc.dev's. There is a new Agents group, and the whole-page blocks moved to the
  Screens groups (`BlockCatalog.ScreenGroups`), so code that filters `BlockCatalog.Blocks` by a group code may need the
  new codes. Class names, namespaces and packages are unchanged.
- **Look and behavior changes you may notice**: `KeycapKeyboard` is a typing board with a text area (`ShowsText="False"`
  hides it); `PrizeWheel` shows a reward panel (`IsPanelVisible="False"` for the wheel alone) and spins by flick or hold
  instead of a click on its face; `BranchGraph` is a merge strategy preview; `SandText` is a falling-sand headline that
  fills its width; `SplitBar` and `TocProgress` follow their Arc designs (`TocProgress` shows the minutes left;
  `ShowsTimeLeft="False"` brings the percentage back).
- **Arc Mobile languages**: `TKCode.Arc.Mobile` now has a language catalog (`TextEditMenuLangResourceKind`, en-US, zh-CN,
  zh-TW). An app that enables `UseArcMobile()` and lists another language in `UseLanguages` gets the startup error that
  lists missing text; keep to those three languages until the package ships that language.
- **Deprecated members** keep working; move to the new names when convenient (see Deprecated).

### Added

- **`TKCode.Arc.Markdown`** (new package): `Markdown`, `MarkdownHighlightPlugin`, `ChatThread` and `ChatComposer`, moved
  here from `TKCode.Arc` with their tokens and themes. Register with `UseArcMarkdown()`. It depends on StreamMark, not
  on TextMate.
- **`TKCode.Arc.Highlighting`** (new package): the TextMate highlighting of `CodeBlock`, the `RichTextEditor` code
  blocks and Markdown's fenced code, in Arc's role palette as before. Register with `UseArcHighlighting()`. The MSBuild
  property `ArcHighlightLanguages` keeps only the grammars a trimmed publish lists, for example
  `<ArcHighlightLanguages>csharp;json;xml</ArcHighlightLanguages>`; an unknown name warns (ARCH001). With `csharp;json`
  the grammars assembly goes from 6.7 MB to 0.7 MB. It applies wherever ILLink trims (PublishTrimmed, WebAssembly), not
  to Native AOT.
- **`TKCode.Arc`**: `LabelPlacement` and `LabelWidth` on the standalone fields, and the inherited attached properties
  `Field.LabelPlacement` / `Field.LabelWidth`, put the label in a column left of the frame
  ([#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)); `UnavailableCaptionButtons="Hide"` on `ArcWindow`,
  `TitleBar` and `WindowCaptionButtons` hides the caption buttons a window cannot use
  ([#130](https://github.com/AIDotNet/TKCode.Arc/issues/130)), and `TitleBar` gains `ShowMinimizeButton`,
  `ShowMaximizeButton` and `ShowCloseButton`; `UserMenu.StatusLabel`, `ThemeLabel`, `SignOutLabel` and `SigningOutLabel`;
  `ColorPicker.TriggerChipPart`, `TriggerNamePart` and `TriggerHexPart`.
- **`TKCode.Arc.Blocks`**: `MonthCalendar` (Screens › Calendars), a calendar app screen around a month;
  `BlockCatalog.ScreenGroups` and the `Agents` group.
- **`TKCode.Arc.Special`**: `SlideToConfirm` (Loaders), a slider you drag to the end to confirm an action; `WindowRange`
  (Sliders), a movable window over a live area chart; `CursorTrailDraw` (Cursor), a sketching whiteboard; the new members
  of the rebuilt `KeycapKeyboard`, `PrizeWheel`, `BranchGraph`, `SandText`, `SplitBar` and `TocProgress`.
- **`TKCode.Arc.Mobile`**: `TextEditMenu`, the long-press edit menu (Cut, Copy, Paste, Select All) of `TextField`,
  `Searchbar` and any `TextBox` ([#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)).
- **`TKCode.Arc.Terminal`**: libghostty-vt for Android (arm64, x64, arm; API 29 and later) and iOS, so `TerminalView`
  runs on phones, with or without NativeAOT ([#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)).
- **Gallery** ([AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)): docs and demos for every new component in
  English, 简体中文 and 繁體中文.

### Changed

- **Breaking:** `Markdown`, `MarkdownToken`, `MarkdownHighlightPlugin`, `ChatThread`, `ChatThreadToken`,
  `ChatComposer` and `ChatComposerToken` are in the `TKCode.Arc.Markdown` assembly, and highlighting needs
  `TKCode.Arc.Highlighting` (see Upgrading from 1.1.0). A highlighter that is enabled after a `CodeBlock` was created
  colors it on its next change.
- `TKCode.Arc.Blocks`, `TKCode.Arc.Special` and `TKCode.Arc.A2UI` depend on both new packages, so they look and behave
  as before.
- `KeycapKeyboard`, `PrizeWheel`, `BranchGraph`, `SandText`, `SplitBar` and `TocProgress` were rebuilt after their Arc
  designs; the Blocks catalog groups and source folders follow uiarc.dev's sidebar (details in `1.1.1-preview.1`).

### Fixed

- `TextField` and `Searchbar` (`TKCode.Arc.Mobile`) had no long-press menu, so on a phone there was no way to paste
  into them ([#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)).
- `TerminalView` on Android: the default font list falls through to monospace, and the cell metrics follow the screen's
  scaling ([#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)).
- `DataGrid`: the filter row's gutter follows a light/dark switch at run time
  ([#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)).
- `ExpandableCard` no longer cuts its shadow off at the card's edge
  ([#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)).
- `UserMenu` follows the app's language ([#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)).
- `ColorPicker`: an empty label no longer reserves a blank line, and the morphing header folds back onto the actual
  trigger.
- Video on Android (`TKCode.Arc.Video.Native`): a Java exception from the platform puts the player in `Failed` instead of
  closing the app.
- Charts: a `LineChart` narrower than its tooltip no longer throws; `DonutChart` and `BarChart` in a `Card` no longer
  clip their large numbers.

### Deprecated

Nothing is removed. Each of these keeps working, is marked `[Obsolete]` and stays for at least two stable releases; it can
only be deleted in a new major version.

- **`SandText.Trigger`**: use `IsDigEnabled`.
- **`SandText.Drift`, `Duration`, `Distance` and `MaxGrains`**: no longer change anything; use `DigRadius` and
  `GrainSize`.
- **`BranchGraph.IsNewestFirst`**: no longer has an effect, the newest commit is always on top. Remove it.
- **`BranchGraphLabels.Ready`, `Drawing`, `Paused`, `Done`, `Speed`, `ReadyCaption`, `FirstCaption`, `CommitCaption`,
  `BranchCaption`, `MergeCaption`, `TagCaption` and `DoneCaption`**: no longer shown; use `BeforeSummary`,
  `MergeSummary`, `RebaseSummary` and `SquashSummary`.

### Known limitations

- `TKCode.Arc.Mobile.iOS` (the iOS edit actions for Avalonia text boxes) is not on NuGet yet, because CI does not pack
  iOS projects; reference the project for now.

## 1.1.1-preview.5 (2026-11-16)

Mobile text fields get a long-press edit menu: `TextField` and `Searchbar` (`TKCode.Arc.Mobile`) now offer Cut, Copy,
Paste and Select All, so text can be pasted on a phone ([#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)).
`TKCode.Arc.Terminal` now runs on iOS and Android ([#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)). Nothing is
removed and the API of existing members is unchanged. Install it with `--version 1.1.1-preview.5` (or `--prerelease`).

### Added

- `TextEditMenu` (`TKCode.Arc.Mobile`): the long-press edit menu of a text field, a row of Cut, Copy, Paste and Select
  All above the text ([#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)). It derives from Avalonia's
  `PopupFlyoutBase`, so set it as the `ContextFlyout` of any `TextBox` to give it the menu. It shows only the actions
  that apply (no Cut or Copy without a selection or in a password box, no Cut or Paste when read only, no Select All
  once all is selected), opens without taking focus so the soft keyboard stays up, and closes on a tap outside, on
  typing and when the field loses focus. Its text comes from the new `TextEditMenuLangResourceKind` catalog (en-US,
  zh-CN, zh-TW), and its geometry from `TextEditMenuToken`. `TextEditMenu.Platform` (an `ITextEditMenuPlatform`) lets a
  platform package show the system's own edit menu in its place.
- `TKCode.Arc.Terminal` carries libghostty-vt for Android (arm64, x64, arm; API 29 and later) and iOS (a dynamic
  `ghostty-vt.xcframework` for devices and the simulator), so `TerminalView` runs on phones, with or without NativeAOT
  ([#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)). No build targets are needed: NuGet picks
  `runtimes/android-*` for the Android RIDs, and the iOS SDK embeds the xcframework from the package.
- `TKCode.Arc.Mobile.iOS` (new project, `net10.0-ios` and `net11.0-ios`; not on NuGet in this preview, because CI does
  not pack iOS projects yet: reference the project for now): the iOS edit actions for Avalonia text boxes
  ([#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)). Avalonia.iOS 12.1.5 does not implement `cut:`, `copy:`,
  `paste:` and `selectAll:`, so the keyboard's "Paste from …" suggestion did nothing. Derive the app delegate from
  `ArcAppDelegate<App>` (in place of `AvaloniaAppDelegate<App>`) and those actions reach the focused `TextBox`, the
  suggestion pastes, and on iOS 16 and later a long press on a `TextField` opens the system edit menu above the text.
  Paste reads the pasteboard inside the system's paste action, so iOS does not ask "Allow Paste?". An app that keeps
  its own delegate base forwards to `ArcIosTextEditing`. Android needs no package: Avalonia.Android already handles the
  keyboard's paste, and the Arc menu shows there.

### Fixed

- `TextField` and `Searchbar` (`TKCode.Arc.Mobile`) had no long-press menu, so on a phone there was no way to paste
  into them ([#137](https://github.com/AIDotNet/TKCode.Arc/issues/137)). Avalonia's `TextBox` shows its `ContextFlyout`
  on a long press and from the selection handles, but the theme set none. It now sets a `TextEditMenu`; a long press
  opens it above the field at the finger, also in a field nobody has typed in yet. A `ContextFlyout` or `ContextMenu`
  you set on the field still replaces it.
- `TerminalView` on Android: an unknown font family resolved to Roboto instead of a miss, so the default family list
  stopped at "Menlo"; a substituted face now counts as a miss and the list falls through to monospace. Cell metrics are
  recomputed on attach and when the scaling changes (phones report it after the first measure, which left the grid at
  1x) ([#136](https://github.com/AIDotNet/TKCode.Arc/issues/136)).

### Migration

- `TKCode.Arc.Mobile` now has a language catalog, `TextEditMenuLangResourceKind`, with en-US, zh-CN and zh-TW text. An
  app that enables `UseArcMobile()` and lists another language in `UseLanguages` gets the startup error that lists
  missing text, as it already does with the catalogs of the other Arc packages; keep to those three languages until the
  package ships that language.

## 1.1.1-preview.4 (2026-11-16)

Standalone Arc fields can put their label on the left: `LabelPlacement="Left"` and `LabelWidth` on the field, or
`arc:Field.LabelPlacement` / `arc:Field.LabelWidth` on a container ([#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)).
Nothing is removed and the default (label on top) is unchanged. Install it with `--version 1.1.1-preview.4` (or `--prerelease`).

### Added

- `Field.LabelPlacement` and `Field.LabelWidth` (`TKCode.Arc`): inherited attached properties, also exposed as
  `LabelPlacement` / `LabelWidth` on `Field`, `Input`, `Textarea`, `PasswordField`, `PasswordStrength`, `SearchField`,
  `NumberField`, `MoneyInput`, `PhoneInput`, the pickers (`DatePicker`, `DateRangePicker`, `TimePicker`), `TagInput`,
  `Select`, `Combobox`, `MultiSelect`, `TreeSelect`, `Cascader` and `MorphSelect` ([#131](https://github.com/AIDotNet/TKCode.Arc/issues/131)).
  With `Left`, the label sits in a column left of the frame, vertically centred on the frame height of the field's `Size`
  (36, 44 or 50 px), and the description and error rows stay under the frame. `LabelWidth` fixes the column; `NaN`
  (the default) gives every field under the element that sets the placement (or the width, or `Grid.IsSharedSizeScope`)
  one column as wide as its widest label, capped at 240 px (`Form`'s `AutoLabelMaxWidth`), after which labels wrap.
  A field inside a `FormItem` keeps leaving its label to the item, and `FormItem` now also follows an inherited
  `Field.LabelPlacement="Left"`. A field inside another control's template ignores an inherited value, and the
  `ColorPicker` keeps its label on top.

## 1.1.1-preview.3 (2026-11-16)

A fix for `DataGrid` (`TKCode.Arc.AdvancedCharts`): the filter row's gutter now follows a light/dark switch at run time
([#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)). Nothing is added or removed and the API is unchanged.
Install it with `--version 1.1.1-preview.3` (or `--prerelease`).

### Fixed

- `DataGrid`: the gutter cell of the filter row (below the select-all box, where the clear-filters button sits) kept the
  previous theme's surface after a light/dark switch at run time while no filter was active ([#135](https://github.com/AIDotNet/TKCode.Arc/issues/135)).
  The gutter paints its own background, and with the clear button hidden nothing asked it to repaint. A palette change
  now repaints it, and the header, filter and totals rows repaint their own surface as well.

## 1.1.1-preview.2 (2026-11-15)

New component: `SlideToConfirm` (`TKCode.Arc.Special`, Special › Loaders), a slider you drag to the end to confirm an action.
`ArcWindow`, `TitleBar` and `WindowCaptionButtons` can hide the caption buttons a window cannot use with
`UnavailableCaptionButtons="Hide"` ([#130](https://github.com/AIDotNet/TKCode.Arc/issues/130)), and `ExpandableCard` no longer
cuts its shadow off at the card's edge ([#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)). Nothing is removed and
the default behavior of existing controls is unchanged. Install it with `--version 1.1.1-preview.2` (or `--prerelease`).

### Added

- `SlideToConfirm` (TKCode.Arc.Special, gallery: Special › Loaders): a slider you drag to the end to confirm an action.
  A liquid fill trails the thumb and necks down when the thumb pulls ahead, the track swells around the pressed thumb,
  an early release springs back, and a confirm draws the track into the thumb, shows a spinner while `ConfirmAction`
  runs and turns the arrow into a check. `Label`, `PendingLabel`, `ConfirmedLabel`, `ErrorLabel`, `ConfirmAction`,
  `Threshold` (0.9), `ResetAfter`, `IsHintEnabled`, `AccentBrush`, read-only `State` (`SlideToConfirmState`) and
  `Progress`; events `Confirmed` and `StateChanged` (`SlideToConfirmStateChangedEventArgs`); `Confirm()` and `Reset()`.
  Arrow, Page, Home and End keys move the thumb, holding Space or Enter glides it to the end. The track is 56 px tall
  below 360 px of width and 64 px from there.
- `UnavailableCaptionButtons` (`UnavailableCaptionButtonMode`: `Disable`, `Hide`) on `ArcWindow`, `TitleBar` and
  `WindowCaptionButtons` (issue #130): `Hide` hides minimize while `CanMinimize` is false and maximize while `CanResize`
  or `CanMaximize` is false, instead of disabling them. `Disable` (the default) keeps today's behavior. The property is
  inherited, so `UnavailableCaptionButtons="Hide"` on the window reaches its title bar; the macOS traffic lights stay
  the system's. `TitleBar` also gains `ShowMinimizeButton`, `ShowMaximizeButton` and `ShowCloseButton`.

### Fixed

- `ExpandableCard` no longer cuts its shadow off at the card's edge ([#129](https://github.com/AIDotNet/TKCode.Arc/issues/129)): the clip that keeps the header and details
  inside the rounded corners sat on the border that draws the shadow, which left straight vertical edges beside the
  corners. The clip now sits on an inner border.

## 1.1.1-preview.1 (2026-11-14)

New components: `MonthCalendar` (`TKCode.Arc.Blocks`, Screens › Calendars), a calendar app screen around a month, and
`WindowRange` and `CursorTrailDraw` (`TKCode.Arc.Special`). `KeycapKeyboard` becomes a typing board, and `PrizeWheel`,
`BranchGraph`, `SandText`, `SplitBar` and `TocProgress` are rebuilt after their Arc designs (see Changed for what looks
and behaves differently). The Blocks catalog follows uiarc.dev's groups: a new Agents group, and the whole-page blocks
move to the new Screens groups (`BlockCatalog.ScreenGroups`), so code that filters `BlockCatalog.Blocks` by a group code
may need the new codes. `UserMenu` follows the app's language ([#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)),
and `ColorPicker`'s header folds back onto its trigger. Nothing is removed: members that no longer apply stay as
`[Obsolete]` (see Deprecated). Install it with `--version 1.1.1-preview.1` (or `--prerelease`).

### Added

- `ColorPicker`: `TriggerChipPart`, `TriggerNamePart` and `TriggerHexPart` name the trigger's chip, label and hex
  (declared with `[TemplatePart]`); a custom template keeps these names for the popup header to fold onto them.
- `UserMenu.StatusLabel`, `ThemeLabel`, `SignOutLabel` and `SigningOutLabel`: replace the text of the Status, Theme and
  Sign out rows (and the text shown while signing out) with the app's own. `null` (the default) uses the localized text.
- `KeycapKeyboard` is now a typing board: sculpted keycaps (housing, cap and
  dished face) scaled from one key unit, an accent Return or space bar, a glow under pressed keys and the typed text
  above the board. New members: `Value` (two-way) and `ValueChanged`, `Layout` (`KeycapLayout.Compact` or `Letters`),
  `Rows` with the new `KeycapRow` item class (custom rows such as a macro pad), `MaxLength` (280), `Placeholder`,
  `ShowsText` and `Clear()`. Every key is a tab stop and an accessibility button; the text area is a read-only text box.
- `PrizeWheel` (Special): the reward panel and gestures of a promo wheel. New properties `IsPanelVisible`,
  `IsOddsVisible`, `IsSingleSpin`, `DriftSpeed`, `IsDriftPaused`, `AccentBrush`, `WinnerPicker`, `Title`,
  `Description`, `HintText`, `WeakHintText`, `SpinAgainText`, `ClaimedText`, `CopyText`, `CopiedText`,
  `CopyFailedText`, `OddsTitle`, `SpinningText`, `WonAnnouncement` and `CodeAnnouncement`; events `SelectionChanged`
  (`PrizeWheelSelectionChangedEventArgs`, raised when `Result` changes) and `CodeCopied`; pseudo-classes `:charging`,
  `:won` and `:claimed`. `PrizeWheelSegment` gains `Detail`, `Code` and `IsFeatured`.
- `BranchGraph`: `SelectedStrategy` (`BranchGraphStrategy`: `Before`, `Merge`, `Rebase`, `Squash`) and `SelectionChanged`
  (`BranchGraphSelectionChangedEventArgs` with `OldValue`, `NewValue`, `IsUserChange`); `PullRequestTitle`,
  `PullRequestNumber`, `SourceBranch` and `TargetBranch`. `BranchGraphCommit`: `Hash`, `Body`, `AuthorAvatar`,
  `AuthorColor`, `Date`, `Additions`, `Deletions` and `Files`. `BranchGraphLabels`: the strategy names, the summaries, the
  merge and squash messages and the accessible names.
- `BlockCatalog.ScreenGroups`: the Screens groups (Dashboards, Projects, Calendars, People and customers, Inbox and
  support, Commerce), listed after the Blocks groups as on uiarc.dev. Blocks filed under them have their `Group` set to a
  screen group code (`Dashboards`, `ScreenProjects`, `Calendars`, `PeopleCustomers`, `InboxSupport`, `ScreenCommerce`).
- `BlockCatalog.Groups` has a new `Agents` group.
- `WindowRange` (TKCode.Arc.Special, gallery: Components › Sliders): a movable window over a live area chart. Drag its
  edges to resize it, drag or flick it to pan with momentum, or press elsewhere on the chart to glide it there; the start,
  length and end readouts roll to their new values, new `Data` morphs the chart, and `IsLive` pulses a dot on the latest
  point. `Start` / `End`, `SetRange`, `ValueChanged`, `ValueCommitted`, `MinSpan` / `MaxSpan`, `ValueFormatter`,
  `SpanFormatter`, `Ticks` (`WindowRangeTick`) and three keyboard sliders (start edge, window, end edge).
- **`SandText.DigRadius`, `IsDigEnabled`, `Palette`, `HeadingLevel` and `FontSizeRatio`** (`TKCode.Arc.Special`): how far
  the pointer digs (14 px), whether it digs, the grain colors (default: the text color, now the accent), the heading level
  reported to assistive technology (2) and a font size that follows the control's width.
- `CursorTrailDraw` (Special › Cursor, `TKCode.Arc.Special`): a sketching whiteboard. Ink follows the pointer with
  smoothing and takes its width from pen pressure or speed, tapering at both ends; the laser pointer leaves a trail that
  fades on its own; rough circles, ellipses, boxes, squares, triangles, four sided shapes and lines snap to clean shapes
  on a spring when the pen lifts, with a chip to keep them as drawn. Items are reported in board units (1000 wide)
  through `ItemsChanged` and load back with `SetItems`. New types: `CursorTrailDrawInk`, `CursorTrailDrawItem`,
  `CursorTrailDrawTool`, `CursorTrailDrawShape`, `CursorTrailDrawChange`, `CursorTrailDrawItemsChangedEventArgs`.
- `MonthCalendar` (TKCode.Arc.Blocks, Screens › Calendars): a calendar app screen around a month. A month grid packs
  all-day and multi-day bars and timed chips into lanes with "N more", a docked day panel (resizable 300–460, a sheet
  below 1080) shows busy time, the schedule, free gaps to block as focus time, event details with replies, guests, notes,
  a link to copy and a calendar picker, and a new event form; chips drag to another day, dragging across days plans a
  span, moves and deletes undo from a toast; a sidebar (a sheet below 900) has Calendar, Upcoming, Invitations, calendar
  toggles with Only and All, teammates' months and an account menu (week start, weekends); narrower than 560 the month
  shows load meters and the day's list. Data types `MonthCalendarEvent`, `MonthCalendarSource`, `MonthCalendarPerson`,
  `MonthCalendarAttendee`, `MonthCalendarLabels`, enums `MonthCalendarRsvp`, `MonthCalendarTone`, `MonthCalendarView`,
  and the events `EventCreating`, `EventCreated`, `EventChanged`, `EventDeleted`, `RsvpChanged`, `EventInvoked`,
  `MonthChanged` and `SelectedDateChanged`.
- `SplitBar`: `Description`, `Unit`, `TotalLabel` ("Total"), `SplitBarSegment.IsHidden` (two-way) and the
  `HiddenChanged` event (`SplitBarHiddenChangedEventArgs` with `Segment` and `IsHidden`); template part `PART_Status`
  (`SplitBar.StatusPart`), a polite live region.
- `TocProgress`: `ReadingOffset` (the reading line in pixels below the top of the viewport; chosen headings scroll to
  it), `ShowsTimeLeft` (true) and `ReadingTime` (minutes; estimated from the article's words at 230 a minute when not
  set) for the minutes left beside the title, which roll to each new value and end on Finished with a check.
  `TocProgressLabels` gains `TimeLeft` and `Finished`.

### Changed

- `KeycapKeyboard`: a plain keyboard now shows a text area above the board and types into `Value`; `ShowsText="False"`
  hides it. The compact board follows Arc's 60% layout (no arrow keys; ctrl, opt and cmd on the bottom row unless
  `Platform` is set, Windows boards read ctrl, win and alt). Keys grow up to 54 px unless `KeySize` is set, the board
  is at most 760 px wide, and the keyboard itself is no longer a tab stop (its keys and text area are). A clicked Ctrl,
  Alt or Command key holds only when there are `Bindings`; a clicked Shift latches for the next character. A lit
  `Shortcut` draws its keys in the accent; a clicked key types on pointer down, and `KeyInvoked` still comes on release.
  The theme tokens `KeySize`, `KeyGap`, `KeyDepth` and `PlatePadding` of `KeycapKeyboard` are kept but no longer read.
- `PrizeWheel` looks and moves like a promo wheel (Arc Prize wheel, design reference): a metal rim and hub, radial
  labels, a capsule pointer that bends against the pegs, and a reward panel beside the wheel (title, description and
  hint, then a reward card with the prize, its detail and a code to copy, and the odds list), under it below 736 px of
  width. The panel shows by default; set `IsPanelVisible` to `False` to keep the old wheel-only look. A person spins it
  by flicking the wheel or by holding the hub (or Enter / Space) to wind it up and letting go; a click on the face no
  longer spins it, a click on the hub does. Gesture spins are driven by their speed; `Duration` and `Turns` now apply
  only to spins started from code (`Spin()`, `SpinTo()`). The wheel drifts slowly before its first spin
  (`DriftSpeed`, `IsDriftPaused`). The live region now says "You won {prize}." (`WonAnnouncement`) instead of the prize
  alone. Without a size the wheel is up to 480 px instead of 360. `SizesByWeight` keeps its default (`True`); set it
  to `False` for equal slices. The `PrizeWheel` token values `RimWidth` and `PointerLength` are now in the wheel's
  400-unit drawing box (16 and 29).
- `BranchGraph` was rebuilt as a merge strategy preview, aligned with Arc's Branch graph (ADR 0047): newest commit on
  top, 44 px rows with author, hash and date columns, a strategy control (Before, Merge, Rebase, Squash) instead of the
  playback buttons, caption and speed control, a summary line, a detail card on hover or keyboard focus, and the
  first-load sweep. The `Explainer` members map onto the autoplay cycle (Before → Rebase → Merge → Squash):
  `AutoPlay` starts it, `Pause()` holds it, `StepForward()` picks the next strategy, `Restart()` draws the graph in
  again, `Speed` scales the animations, `AreControlsVisible` shows the strategy control; `IsLooping` has no effect (the
  cycle always repeats). `StartsFinished` skips the sweep and the cycle; `CommitDrawn` and `RevealedCount` follow the
  sweep; `SelectedCommit` is the commit whose card is pinned (it no longer highlights ancestors). `Tag` shows as a pill in
  the branch's color. `BranchGraphSamples.CreateCommits()` returns a new invented history (a pull request on
  `feat/filters`).
- Catalog groups follow uiarc.dev's sidebar (2026-11-14). `BlockCatalog`: the agent blocks (`AgentRun`, `AgentTasks`,
  `AgentApprovals`, `AgentRoutines`, `AgentOrchestrator`, `McpServers`, `KnowledgeBase`, `EvalSuite`, `AgentBuilder`,
  `AgentGallery`) moved from `Ai` to `Agents`; `CallInsights` and `LeadScoring` to `Ai`; `TwoFactorSetup` to `Auth`;
  `OnboardingSurvey` and `SpendAlert` to `Settings`; `WalletCard` to `Commerce`; `ActivityFeed` to `Support`;
  `FeedbackBoard` and `SmartScheduler` to `Projects`; `ComparisonTable` to `Features`; `TeamShowcase` to `Content`; the
  whole-page blocks (`MetricsDashboard`, `MarketTerminal`, `KanbanBoard`, `ProjectBoard`, `GanttTimeline`,
  `WeekCalendar`, `TeamDirectory`, `InboxTriage`, `SupportConversation`, `HelpCenter`, `ProductListing`,
  `ProductDetail`, `InvoiceStudio`) to the Screens groups; blocks within a group are in Arc's order. Code that filters
  `BlockCatalog.Blocks` by a group code may need the new codes. Class names, namespaces and packages are unchanged.
- Source folders follow the groups: `TKCode.Arc.Blocks` screens are under `Screens/<Group>/`; in `TKCode.Arc.Special`,
  `SandText`, `TypewriterTerminal` and `KeycapKeyboard` are under `Type/`, `Photos/` is `Galleries/`, the docks and tabs
  under `DocksTabs/` (with `MagnifyDock`), `EmojiPicker` under `Pickers/`, `ConfirmPopover` and `ShareAccess` under
  `Overlays/`, `UndoToast` under `Messages/`, `MegaMenuMorph` and `TocProgress` under `Navigation/`. No type moved to
  another package.
- **`SandText` is now a falling-sand headline** (`TKCode.Arc.Special`, ADR 0047): grains pour into the letters from above,
  the pointer (mouse, pen or a dragging finger) digs through them and the grains pile up under the text, the letters heal
  about 0.7 s after the last dig and the spilled sand disappears, and a new `Text` collapses the old letters into dunes
  while the new word pours in. The control fills its width and is 1.55 em tall (it measured to its text before), uses the
  accent color and the Medium weight, takes no keyboard focus (it was a button with `Trigger="Click"`) and reads as a
  heading. Under reduced motion the letters are always formed and a new text swaps at once. `IsDissolved`, `Dissolve()`,
  `Gather()` and `Toggle()` keep working: the letters fall and disappear, and pour back. `Gathered` is raised whenever a
  pour leaves the letters whole (first show, a new text, `Gather()` or healing); `Dissolved` when the last grain has gone.
- `TocProgress` follows Arc's table of contents progress: the rail is now a line that steps into one lane per heading
  level with an S bend between levels, a 1.5px track, the read part in the accent and a 7px marker with a small gap
  around it; each section fills the line from its heading to the next, and the reading position follows the scroll on a
  critically damped spring. Rows use 13px regular text (the current row is no longer medium weight), wrap instead of
  ending in an ellipsis, brighten upcoming rows on hover and show a quiet fill under the keyboard focus ring. Every row is
  now a tab stop. Near the end of the article the reading line eases down to the bottom of the viewport. The header shows
  the minutes left instead of the percentage by default; `ShowsTimeLeft="False"` brings the percentage back
  (`ShowsPercent`). A chosen heading no longer stays highlighted for the whole glide: the marker traces through the
  sections in between (`ActiveChanged` is raised for each), and a heading the article cannot bring to the line stays
  current until the reader scrolls. Before the first heading `ActiveIndex` is still -1, but the first row shows as current.
- `SplitBar` looks and moves like Arc's Split bar (design reference, ADR 0047): a 44 px bar with tinted parts and a solid
  strip at each part's end, labels inside the parts that fit them and in a lane with leader lines for the others, a
  readout that swaps between the total and the highlighted part, and a legend of toggles. Highlighting widens the part
  (at least 4.5% of the bar, or enough for its label) instead of lifting it, and dims the others to half. Shares read
  with one decimal; legend entries show the share, or the value with `ShowsPercent="False"` (they showed both), and
  `IsSumVisible` now shows or hides that readout. Keyboard: focusing the bar no longer highlights the first part, the arrow keys wrap, and Enter or
  Space switch the highlighted part off after `SegmentInvoked` unless a handler marks the event handled. Default colors
  are series 1 to 4 then two neutrals (they were lighter rounds of the four series). The `SplitBar` token keeps its
  names with new values (`BarHeight` 44, `SegmentGap` 2, `DimOpacity` 0.5, `HighlightLift` 0, `DotSize` 12,
  `LegendItemGap` 4, `LegendLineGap` 2) and gains geometry, type and fill values for the new parts.

### Deprecated

Nothing is removed. Each of these keeps working, is marked `[Obsolete]` and stays for at least two stable releases.

- **`SandText.Trigger`**: use `IsDigEnabled`. `Trigger="None"` sets `IsDigEnabled` to false,
  `Click` and `Hover` set it to true; the pointer digs in both cases.
- **`SandText.Drift`, `Duration`, `Distance` and `MaxGrains`**: they keep their values but no longer change anything,
  because the sand follows fixed physics with one grain per `GrainSize` cell. Use `DigRadius` for the reach of the pointer
  and `GrainSize` for the grain size. The enums `SandTextTrigger` and `SandTextDrift` stay for these members.
- `BranchGraph.IsNewestFirst` (and `IsNewestFirstProperty`): no longer has an effect, the newest commit is always on top.
  Remove it.
- `BranchGraphLabels.Ready`, `Drawing`, `Paused`, `Done`, `Speed`, `ReadyCaption`, `FirstCaption`, `CommitCaption`,
  `BranchCaption`, `MergeCaption`, `TagCaption` and `DoneCaption`: the graph has no status line, caption or speed control
  any more; they keep their values but are not shown. Use `BeforeSummary`, `MergeSummary`, `RebaseSummary` and
  `SquashSummary` for the words under the graph.

### Fixed

- `ColorPicker`: an empty label no longer reserves a blank line in the trigger or popup header, keeping the hex value
  vertically centered beside its color chip. Labels changed while the panel is open update their visibility too.
  The morphing header now meets the actual trigger's chip size and text position when folding back after Done,
  including Small's 24px chip and hex-only line, without changing the fully open panel layout. The label line moves
  with the hex as it folds, so the hex no longer slides through it.
- `UserMenu` follows the app's language ([#123](https://github.com/AIDotNet/TKCode.Arc/issues/123)): the Status, Theme and Sign out rows, "Signing out", the status and theme
  choice names and the accessible names were always English. They now come from the new `UserMenuLangResourceKind`
  catalog (en-US, zh-CN, zh-TW) and change when the language does, even while the menu is open.
- Video on Android (`TKCode.Arc.Video.Native`): playback no longer closes the app when the platform throws. A Java
  exception from `MediaPlayer` or `ImageReader` (listing the tracks, creating the picture reader, `Start`, an unsupported
  playback rate, an image the decoder produced in a format the reader refuses) used to leave the `MediaPlayer` callback or
  the frame callback and end the process. Loading, starting and a failed picture reader now put the player in
  `VideoPlaybackState.Failed` and raise `Failed`; volume, looping, rate, seeking, a text track list and a single unreadable
  frame are skipped (traced). A frame whose planes are smaller than their strides promise is dropped instead of throwing
  `IndexOutOfRangeException`.
- Charts: a `LineChart` (and the other charts that share its tooltip) narrower than the tooltip's minimum width no
  longer throws `ArgumentException` from `Math.Clamp` while laying out; the tooltip shrinks to the plot.
- `DonutChart` and `BarChart` placed in a `Card`: the large total (`PART_CenterValue`) and value (`PART_ValueText`)
  no longer inherit the card body's 1.4 × 14px line height, which clipped them; they keep the font's own line height.

## 1.1.0 (2026-11-13)

The first feature release after 1.0.0. It brings together everything shipped in `1.1.0-preview.1` to `1.1.0-preview.7`
(`1.1.0-preview.5` was prepared but never published; its changes first shipped in preview.6): new components in every
package (`TreeSelect`, `Form`, `RadialMenu`, `OnScreenKeyboard`, `WindRoseChart`, the Special glass, docks, photo and
data groups, 59 blocks), the video packages on NuGet, apps' feedback on `PageHeader`, `Dialog`, `Drawer`, `Slider`,
`Popover` and the settings blocks, one convention for item classes and selection events, and a lot of fixes. **There are
no breaking changes from 1.0.0** (an API comparison of the nine packages that shipped in 1.0.0 and have a `net10.0`
build, `TKCode.Arc`, `.Core`, `.Foundation`, `.Blocks`, `.AdvancedCharts`, `.Special`, `.Workflow`, `.Dock` and `.Mobile`,
found none), and nothing is removed: the few members that were renamed stay as `[Obsolete]`
aliases (see Deprecated). Install it without `--prerelease`. The notes of each preview, with every detail and issue
link, follow below.

### Upgrading from 1.0.0

- **Packages**: they depend on Avalonia 12.1.5 or any later 12.x release (`[12.1.5, 13.0.0)`), so an app can update
  Avalonia within version 12 without waiting for an Arc release. All packages are still released on one version; keep
  them on the same one. `TKCode.Arc.Video`, `.Video.Native` and `.Video.Browser` are new on NuGet (23 packages in all).
- **Look and behavior changes you may notice**: the avatar status dot follows the avatar's size (it was always the
  10 px medium dot); an `InlineEdit` multiline field keeps 38 px for its buttons instead of 66; a validation error on a
  bound value now marks `Checkbox`, `TimePicker` and `TagInput` invalid; `Gauge` numbers scale with a small ring;
  `ArcWindow` draws its top frame line on Windows; `TilePanel.IsAutoFill` also fills holes from the side and from below;
  `ChatThread` bubbles follow the theme's corner style; loaders hold still and breathe in opacity under reduced motion
  instead of freezing. In Arc Mobile a `Sheet` or `ActionSheet` in a page keeps the page's bottom inset unless
  `SafeAreaBottom` is set (set it to `0` for the old layout).
- **`Sidebar`** collapses again when it is made narrower or wider: set `ExpandedWidth` instead of `Width`. Under
  NativeAOT or trimming map its `ItemsSource` with the new `*MemberBinding` properties.
- **Moved**: `AvatarUpload` moved from `TKCode.Arc.Special` to `TKCode.Arc` (same namespace and API; `UseArcControls()`
  now registers it and `UseArcSpecial()` no longer does).
- **Deprecated members** keep working; move to the new names when convenient (see Deprecated).

### Added

- **`TKCode.Arc`, inputs and selection**: `TreeSelect` (one or many nodes, three-state checks, search, thousands of
  nodes); `Rating`; `ToggleGroup` and `SlotText`; `RangeHistogramSlider`, `RulerSlider` and `ThumbDiameter` /
  `TrackThickness` on every slider; `Size` on `Combobox`, `MultiSelect`, `TreeSelect` and `Cascader`; `Form` and
  `FormItem` with data validation on the value properties of the Arc fields (`Checkbox`, `Switch`, `NumberField`,
  `DatePicker`, `Select`, `Slider` and many more); `OnScreenKeyboard` (QWERTY, number and PIN pads, your own
  layouts); public item containers `RadioGroupItem`, `RadioCard` and `ToggleGroupItem`.
- **`TKCode.Arc`, layout and feedback**: `Sticky` (like CSS `position: sticky`); `BackToTop`; `RadialMenu`;
  `OnboardingChecklist`; `SplitBar`, `MetricTicker` and `PresenceStack`; `Popover` hover trigger (`TriggerMode`,
  `OpenDelay`, `CloseDelay`, `HasShadow`); `ButtonVariant.Text`; `Drawer` full screen, custom header, grabber and size;
  `Dialog.ShowHeader`; `Tooltip.ShowOnDisabled`; `WindowCaptionButtons`; `WaterfallPanel.ItemSizing` and
  `TilePanel.IsAutoSpan` (items of one template lay out by themselves); `InlineEdit.ReserveActionSpace` and `Labels`;
  `EmptyState.Size`; more `AvatarStatus` values (`Busy`, `Away`, `Connecting`) and `AvatarSize.LargePlus`; diff
  coloring in `CodeBlock`, Markdown fences and the rich text editor; `AvatarUpload` checks files by their first bytes
  and saves PNG or JPEG.
- **`TKCode.Arc.Core`**: `ArcMotion.MaxFrameRate` caps how often live loops repaint; content-width tokens
  (`ContentMaxWidthSM` to `XL`) and media tokens (`MediaSizeSM` to `XL`); the `ArcBusyPulse` reduced-motion pulse.
- **`TKCode.Arc.Blocks`**: 59 new blocks in AI (`AgentRun`, `ResearchRun`, `AgentTasks`, `McpServers`, `KnowledgeBase`,
  `EvalSuite` and more), support and content, commerce and finance, analytics and projects, marketing sections (`HeroSection`,
  `FaqSection`, `ContactSection`, `StatsBand`, `BlogGrid`, `ComparisonTable`, `ChangelogFeed`, `LogoMarquee`), and app shell, auth
  and settings (`DocsSidebar`, `InboxSidebar`, `SelectionToolbar`, `TwoFactorSetup`, `ImportWizard`). `Sidebar` gets
  `ExpandedWidth`, `SelectionChanged` and item visibility; `PageHeader` gets `IsHeaderOnly`, `Size` and `IsTitleBar`;
  `CommandPalette` can list results from the app (`IsFilteringEnabled`); `SettingsPage.SelectedValue`,
  `SettingsSection.BadgeTone`, `SettingsRow.Details` and `Leading`.
- **`TKCode.Arc.Special`**: new groups, designed independently from the components' names: Glass (`GlassCard`,
  `GlassMenu`, `GlassSegmented`, `GlassTabBar`), Docks and tabs (`MorphNav`, `LiquidTabBar`, `OrbitMenu`, `ActionMorph`,
  `ShareSheet`, `ToolDock`), Photos (`ProductGallery`, `LightboxGallery`, `PhotoGrid`, `CoverFlow`), Data and widgets
  (`BookingPill`, `ActivityRings`, `TimeDial`, `DateReel`, `KeycapKeyboard`), Inputs and publishing (`EmojiPicker`,
  `ConfirmPopover`, `UndoToast`, `MegaMenuMorph`, `TocProgress`, `ShareAccess`), the explainers `DnsResolution`,
  `ModelTraining` and `BranchGraph`, and Playful and Cursor (`SandText`, `TypewriterTerminal`, `PrizeWheel`,
  `MagnifyDock`, `ImageTrail`).
- **`TKCode.Arc.AdvancedCharts`**: `WindRoseChart`.
- **`TKCode.Arc.Mobile`**: `ListCell`, `ListItem.Leading`, `Picker`, `RadioCards`, `ActionSheetItem.IsChecked`,
  `Page.InheritedSafeArea`.
- **Video on NuGet**: `TKCode.Arc.Video`, `.Video.Native` and `.Video.Browser` (`VideoPlayer` and `VideoSurface` over
  Media Foundation, AVFoundation or GStreamer, and the browser's video element in WebAssembly).
- **Gallery** (now its own repository, [AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)): docs and demos for
  every new component in English, 简体中文 and 繁體中文.

### Changed

- **Item classes and selection events follow one convention** ([#117](https://github.com/AIDotNet/TKCode.Arc/issues/117),
  [#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)): `IsEnabled` and `IsVisible` on the item classes of
  `Sidebar`, `DocsSidebar`, `InboxSidebar`, `SiteHeader`, `Stepper`, `SegmentedControl`, `ToggleGroup`, `RadioGroup`,
  `RadioCards`, `BillingToggle`, `CommandPalette` and `SelectionToolbar`; `SelectionChanged` on every control with a
  selection and `ItemInvoked` for "the user chose it". A published member is from now on never removed or renamed in one
  step; it stays as `[Obsolete]` and is deleted only in a new major version, after two stable releases.
- **Performance**: `GhostMascot`, `CubeMascot`, `AiMascot`, `LiquidTabBar`, `AiSpark` and `RadarChart` allocate far less
  per frame and look the same.
- **The gallery moved to its own repository**; the packages are unchanged.

### Fixed

- **Under NativeAOT**, `Sidebar` no longer produces trim warnings (new `LabelMemberBinding`, `KeyMemberBinding`,
  `IconMemberBinding`, `BadgeMemberBinding`, `IsEnabledMemberBinding`, `ChildrenMemberBinding`).
- **Layout**: `Combobox` is as tall as its trigger again; `Slider` and `ElasticSlider` without a label and readout keep
  no empty header row; `TextFilterBox` and `NumberFilterBox` no longer overlap; the avatar status dot and `InlineEdit`
  multiline reserve use their documented sizes; `Gauge` numbers stay inside a small ring; `Table` no longer throws on a
  narrow phone layout or after a source change without layout; `SettingsGroup` rows from `ItemsSource` have no stray
  hairline; `ListGroup` with a `ListItem` template no longer wraps the row twice.
- **Popups and overlays**: `Dialog`, `Drawer`, `BottomSheet` and `Tooltip` no longer show dark square corners below
  rounded ones; `MegaMenuMorph` no longer opens and closes while the pointer rests on a trigger; the content of a modal
  appears once in the logical tree; `OrbitMenu` opens once.
- **Motion**: loaders and spinners no longer freeze under reduced motion.
- **Bindings**: `ToggleGroup` with a custom `SelectedValueBinding` reports the bound value.
- **Windows**: `ArcWindow` draws its top edge; the gallery app starts again on Windows 10 builds before 21H2.

### Deprecated

Nothing is removed. Each of these keeps working, is marked `[Obsolete]` and stays for at least two stable releases; it can
only be deleted in a new major version.

- **`IsDisabled` and `IsDisabledProperty` on `SegmentedOption`, `ToggleGroupOption`, `RadioOption` and `RadioCardOption`**:
  use `IsEnabled`, which is the inverse (`IsDisabled="True"` becomes `IsEnabled="False"`). The two stay in step.
- **`ItemSelected` and `ItemSelectedEvent` on `CommandPalette`, `CommandPaletteDialog`, `ExpandingSearch` and
  `AiCommandPalette`**: use `ItemInvoked`; both are raised, so a handler on the old name keeps being called.
- **`ToolDock.ItemChosen` and `ItemChosenEvent`** (new in preview.5, never in a stable release): use `ItemInvoked`.

### Known limitations

- `TKCode.Arc.Mobile` is previewed in a desktop phone frame and is not yet verified on Android or iOS devices.
- `PdfViewer`: documents without embedded Chinese, Japanese or Korean fonts depend on the machine's fonts, there is no
  touch drag selection, plain-text web addresses are links only with PDFium, and the Liberation fonts are not in the
  browser package.

## 1.1.0-preview.7 (2026-11-13)

New components: `Form` and `FormItem`, with data validation on the value properties of the Arc fields
([#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)), `RadialMenu` ([#82](https://github.com/AIDotNet/TKCode.Arc/issues/82)),
`OnScreenKeyboard` ([#73](https://github.com/AIDotNet/TKCode.Arc/issues/73)) and `WindRoseChart`
([#65](https://github.com/AIDotNet/TKCode.Arc/issues/65)). Arc Mobile gets `ListCell`, `ListItem.Leading`, `Picker`,
`RadioCards` and sheets that keep the page's bottom safe area free ([#111](https://github.com/AIDotNet/TKCode.Arc/issues/111)).
Item classes get `IsEnabled` and `IsVisible`, and controls with a selection get `SelectionChanged`, and a `Size="Small"`
`Combobox` measures 36 again ([#121](https://github.com/AIDotNet/TKCode.Arc/issues/121)). Nothing is removed: renamed
members stay as `[Obsolete]` aliases (see Deprecated). One behavior change, in Arc Mobile: a sheet in a page now keeps
the page's bottom inset unless `SafeAreaBottom` is set (see Changed). Install it with `--version 1.1.0-preview.7` (or
`--prerelease`).

Item classes and selection events get one convention ([#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)),
starting with `Sidebar` ([#114](https://github.com/AIDotNet/TKCode.Arc/issues/114)). From now on a published member is
never removed or renamed in one step: the old one stays as `[Obsolete]`, forwards to the new one, and is listed here with
its migration; it is deleted only in a new major version, after at least two stable releases.

### Added

- **`Sidebar.SelectionChanged`** ([#114](https://github.com/AIDotNet/TKCode.Arc/issues/114), `TKCode.Arc.Blocks`): a routed
  event raised whenever `SelectedItem` changes, whether a page was chosen, `SelectedItem` or `SelectedKey` was set in code
  or through a binding, or the selection was cleared. `SidebarSelectionChangedEventArgs` carries `OldItem`, `NewItem`,
  `OldKey` and `NewKey`. Choosing the page that is already selected raises `ItemInvoked` only, as before.
- **`SidebarItem.IsVisible` and `SidebarSection.IsVisible`** ([#114](https://github.com/AIDotNet/TKCode.Arc/issues/114),
  `TKCode.Arc.Blocks`): a hidden page (or section) takes no room, leaves the arrow keys, type-ahead, the filter and the rail
  menu, and a hidden parent hides its pages. The page stays in the collection and keeps being selected when it is the
  selected page; only the selection block is not drawn. For data-bound pages, `IsVisibleMember` and `IsVisibleMemberBinding`
  read a data member like `IsEnabledMember` does. The default (`true`) changes nothing.
- **`IsEnabled` and `IsVisible` on the item classes of the navigation and option controls**
  ([#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)): `DocsSidebarPage`, `InboxSidebarFolder`,
  `InboxSidebarLabel`, `SiteHeaderItem`, `StepperStep`, `SegmentedOption`, `ToggleGroupOption`, `RadioOption`,
  `RadioCardOption` and `BillingToggleOption` get both; `DocsSidebarSection`, `CommandPaletteItem` and `SelectionToolbarAction` get `IsVisible` (the
  last two already had `IsEnabled`). A hidden item takes no room and is skipped by the arrow keys, type-ahead, the search
  and the filter; a disabled one is dimmed and skipped by the arrow keys. Both follow later changes. When the hidden option
  is the selected one, the control keeps its selection and only the indicator is not drawn. `DocsSidebar.GetAdjacentPage`
  skips hidden and disabled pages. In a `Stepper` a hidden step is as if it were not in the list (`CurrentIndex` counts the
  visible steps) and a disabled completed step cannot be chosen. The default (`true`) for both changes nothing.
- **`SelectionChanged` events** ([#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)): `InboxSidebar`
  (`InboxSidebarSelectionChangedEventArgs`: `OldKey`, `NewKey`, `NewFolder`, `NewLabel`), `DocsSidebar`
  (`DocsSidebarSelectionChangedEventArgs`: `OldKey`, `NewKey`, `NewPage`; raised when `CurrentKey` changes), `ToolDock`
  (`ToolDockSelectionChangedEventArgs`: `OldValue`, `NewValue`) and `CoverFlow`, `PhotoGrid` and `ProductGallery`
  (`PhotosSelectionChangedEventArgs`: `OldIndex`, `NewIndex`). Each is raised when the selection changes, however it
  changed, and not when the same one is chosen again; `ItemInvoked` stays the "the user chose it" event.
- **`ToolDock.ItemInvoked`** ([#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)): the new name of `ItemChosen`
  (see Deprecated).
- **`WindRoseChart`** ([#65](https://github.com/AIDotNet/TKCode.Arc/issues/65), `TKCode.Arc.AdvancedCharts`): a wind
  rose. Each direction sector is a petal stacked by wind-speed bin from a calm circle outward, on a percent (calm
  included) or count axis with an automatic or fixed maximum and step; the calm share sits in the centre. 8, 16 or 32
  sectors get compass labels in the current language (any count from 4 to 72 works), with a start angle, clockwise or
  counter-clockwise sectors and custom labels. Bins have their own limits, labels and colors, or a light/dark-aware ramp
  from the theme's first chart color, and a legend whose entries highlight their bin. Data come as `WindRoseRow`
  (direction + values per bin), `WindRoseRecord` (direction, bin, value) or any objects through member bindings, and
  `WindRoseBinning.Bin` turns raw observations (degrees and speed) into rows and a calm count. New data springs every
  band to its new length; hover and the arrow keys read a sector with a tooltip and a screen-reader reading,
  `ItemInvoked` reports a chosen sector and, with `IsSelectionEnabled`, `SelectedIndex` and `SelectionChanged` follow it.
- **Mobile `ListCell`** ([#111](https://github.com/AIDotNet/TKCode.Arc/issues/111), `TKCode.Arc.Mobile`): a row of a
  `ListGroup` that holds any content (text, a QR code, a button of its own) and does not respond to a press. It has a
  `ListItem`'s height, padding and separator, so cells and items mix in one group, and the group uses it as the row
  whether it is written inline or is the root of the `ItemTemplate`.
- **Mobile `ListItem.Leading`** ([#111](https://github.com/AIDotNet/TKCode.Arc/issues/111), `TKCode.Arc.Mobile`): any
  content before the title, such as an avatar. It shares the first column with `Icon` (and replaces it when both are
  set), so the `Subtitle` stays beside it instead of moving under it. New `ListItemToken` tokens: `LeadingMargin` and the
  avatar sizes `AvatarSizeSM` / `MD` / `LG` / `XL` / `2XL` (32 / 40 / 48 / 64 / 88), usable as
  `{arcm:ListItemTokenResource AvatarSizeXL}`.
- **Mobile `Picker`** ([#111](https://github.com/AIDotNet/TKCode.Arc/issues/111), `TKCode.Arc.Mobile`): a list row that
  shows the current value at its end (or `PlaceholderText`) and opens an action sheet of the choices with the current one
  checked. `ItemsSource` or inline `Items`, two-way `SelectedItem` and `SelectedIndex`, `DisplayMemberBinding` or
  `ItemTemplate` for the text, `SheetTitle`, `SheetMessage`, `CancelText` and `IsOpen`; `SelectionChanged`
  (`PickerSelectionChangedEventArgs`) for every change and `ItemInvoked` when a row is chosen. It opens over the page it
  is in without anything added to the page, and Enter or Space open it.
- **Mobile `ActionSheetItem.IsChecked`** ([#111](https://github.com/AIDotNet/TKCode.Arc/issues/111),
  `TKCode.Arc.Mobile`): a check mark at the end of the row that is the current choice (`:checked`), with the label kept
  centered. New `ActionSheetItemToken` tokens `CheckExtent` and `CheckedContentMargin`.
- **Mobile `RadioCards`** ([#111](https://github.com/AIDotNet/TKCode.Arc/issues/111), `TKCode.Arc.Mobile`): a grid of
  selectable cards (`RadioCard`, from `RadioCardOption`s with `Value`, `Label`, `Description`, `Icon`, `IsEnabled` and
  `IsVisible`, or from `ItemsSource`) in `Columns` equal columns. A ring glides to the selected card and its radio dot
  springs in; a press shades the card (and scales it under full motion), with no hover state. `ShowIndicator="False"`
  leaves the ring alone for compact swatches. One tab stop, arrow keys move through the grid. Token identities
  `MobileRadioCards` and `MobileRadioCard`.
- **`Page.InheritedSafeArea`** ([#111](https://github.com/AIDotNet/TKCode.Arc/issues/111), `TKCode.Arc.Mobile`): the page
  passes its `SafeArea` down as an inherited attached property (read it with `Page.GetInheritedSafeArea`); it is the
  page's safe area in `Overlay` and zero in the header, content and footer, which the page already insets.
  `Sheet.EffectiveSafeAreaBottom` is the space a sheet keeps under its content.
- **`Form` and `FormItem`** ([#85](https://github.com/AIDotNet/TKCode.Arc/issues/85), `TKCode.Arc`, new `Forms/` folder): a
  light form scope. The rules stay in the view model (`INotifyDataErrorInfo`, for example CommunityToolkit.Mvvm's
  `ObservableValidator`); the form collects the errors the bindings report through Avalonia's `DataValidationErrors`
  (no reflection, AOT and trimming safe) and decides when and where they show. A `FormItem` (a `Field`) joins the nearest
  form when it enters the logical tree, so items in an `ItemsControl` template need no registration; it draws the label
  with a required asterisk or "Optional" mark (`IsRequired`, `RequiredIndicator`), the description, a "Checking…" row while
  `IsValidating`, and the first error (`Errors` keeps all of them; an explicit `ErrorMessage`, such as a server error,
  wins and shows at once). Inherited attached properties set on the form, a section or an item: `LabelPlacement` (Top, or
  Left in a column that lines up through `Grid.IsSharedSizeScope`), `LabelWidth`, `ErrorTrigger` (Change, Blur (default) or
  Submit), `ErrorPlacement` (Inline, Tooltip or None), `RequiredIndicator` and `IsReadOnly`. `SubmitAsync()` shows every
  error, runs `ValidateCommand`, waits for running asynchronous checks, then raises `SubmitFailed`
  (`FormSubmitFailedEventArgs`: `InvalidItems`, `FirstInvalidItem`, `FormErrors`, `SuppressFocus`) and scrolls to and
  focuses the first invalid item in document order, or raises `Submitted` and runs `SubmitCommand`. Also `Validate()`,
  `ValidateAsync()`, `ResetFields()` (`ResetCommand`, `FieldsReset`), `ClearValidation()` (the issue's `ClearValidate()`),
  `FocusFirstError()`, `GetInvalidItems()`, read-only `HasErrors`, `ErrorCount`, `IsValidating` and `IsSubmitAttempted`, the
  optional `ErrorSource` (the view model's `HasErrors` covers fields that are not mounted; its entity-level errors are in
  `FormErrors`), `IsValidationEnabled` on the form and on items (disabled, hidden and read-only items are skipped too) and
  `arc:Form.Action="Submit"` / `"Reset"` for buttons (with `IsDefault="True"` Enter submits). Arc fields inside an item
  leave their label and error rows to it and turn red only while it shows its errors. A failed submit announces one
  summary ("2 fields need attention") instead of every error; the texts are localized (en-US, zh-CN, zh-TW). Tokens
  `FormToken` and `FormItemToken`.
- **Data validation on the value properties of the Arc fields** ([#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)):
  a view model's error on a bound value now reaches the control, as it already did for `Text` and `SelectedItem`, so these
  controls work in a `Form`: `Checkbox` and `Switch` (`IsChecked`); `NumberField`, `MoneyInput` and `PhoneInput` (`Value`)
  and `DatePicker` (`SelectedDate`), which show the error in their own error row like `Text` errors; `TimePicker`
  (`SelectedTime`), `DateRangePicker` (`SelectedRange`), `ColorPicker` (`Color`) and `TagInput` (`Value`), which show it in
  their error row and get a read-only `EffectiveErrorMessage` (the explicit `ErrorMessage`, else the validation message);
  `Select`, `Combobox`, `MorphSelect`, `MultiSelect`, `RadioGroup`, `RadioCards`, `SegmentedControl`, `ChipGroup` and
  `ToggleGroup` (`SelectedValue`, `SelectedIndex`, and `SelectedItems` on `MultiSelect` and `ChipGroup`); `Cascader`
  (`SelectedItem`, `SelectedValue`), `TreeSelect` (`SelectedItem`, `SelectedValue`, `SelectedValues`), `Slider` (`Value`,
  `LowerValue`, `UpperValue`), `Rating`, `ScrubInput` and `ShortcutRecorder` (`Value`) and `EnumSelector` (`SelectedEnum`).
  Like Avalonia, a control keeps one set of errors: with two validated properties bound, the last report wins.
- **`Field` hooks for derived fields** ([#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)): the protected
  `GetLabelTarget()` (the control the label names and focuses), `GetAutomationErrorText()`, `UpdateContentAutomation()` and
  `LabelElement`, used by `FormItem`.
- **`RadialMenu`** ([#82](https://github.com/AIDotNet/TKCode.Arc/issues/82), `TKCode.Arc`): a pie menu of
  `RadialMenuItem` commands (`Header`, `Icon`, `Command`, `CommandParameter`, `IsEnabled`, `IsVisible`) in a full circle or
  a sector (`StartAngle`, `SweepAngle`, `InnerRadius`, `OuterRadius`, `SectorGap`). Attach it to any control with
  `arc:RadialMenu.Menu`: by default a right press or a press and hold opens it at the pointer (`Trigger`: `RightPress`,
  `Hold`, `Click`), and the ContextMenu key or Shift+F10 opens it on the control. Click an item, or keep holding, move
  toward an item and release (the direction chooses, even beyond the ring; releasing in the centre cancels), or use the
  arrow keys, Tab, a letter and Enter. `ItemInvoked`, each item's command and `ItemInvokedCommand` report the choice;
  `SelectedItem` (two-way, with `SelectionChanged`) is the highlighted item, which the centre names. `ItemsSource`,
  `ItemTemplate` and `TextSelector` cover MVVM; `IsOpen`, `PlacementTarget`, `Placement`, `Open`, `OpenAt` and `Close`
  open it from code. Near the edge of the window the ring shifts so it stays whole. Docs page in the gallery under
  Extras.
- **`OnScreenKeyboard`** ([#73](https://github.com/AIDotNet/TKCode.Arc/issues/73), `TKCode.Arc`, Extras › Content): a
  touch keyboard for kiosks, touch panels and HMIs without a physical keyboard. `Preset` picks QWERTY (letters, a numbers
  and symbols page and a second symbols page, Shift with caps lock on a double tap), a number pad with the culture's
  decimal separator (`Numeric`, `SignedNumeric`) or a PIN pad (`Digits`); `Layout` takes your own
  `OnScreenKeyboardLayout` of pages, rows and `OnScreenKeyboardKey`s, so other languages and special keypads are data.
  Keys type into the focused text input of the window (Arc `Input`, `Textarea`, `NumberField`, Avalonia `TextBox`...) or
  into `Target`, through Avalonia's text input event (so the caret and selection are respected) and, for Backspace,
  Enter, Tab and the arrows, as key presses; they never take focus. Backspace and the arrows repeat while held
  (`RepeatDelay`, `RepeatInterval`, `TimeProvider`). `ItemInvoked` is raised for every key and can be handled to take a
  key over (a PIN display, a Clear key). The attached `OnScreenKeyboard.Popup` / `PopupLayout` opens a keyboard under a
  field while it has focus.

### Changed

- **Mobile `Sheet` and `ActionSheet` keep the page's bottom safe area free by themselves**
  ([#111](https://github.com/AIDotNet/TKCode.Arc/issues/111), `TKCode.Arc.Mobile`): a sheet in `Page.Overlay` whose
  `SafeAreaBottom` is not set now leaves the bottom of the page's `SafeArea` free under its content, so binding
  `SafeAreaBottom` to the page is no longer needed. A set `SafeAreaBottom` (a value, a style or a binding) still wins;
  set it to `0` to keep the old layout. Where the safe area is zero (desktop, the tests) nothing changes.
- **A validation error now marks `Checkbox` and `TimePicker` invalid** ([#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)):
  `Checkbox.IsInvalid` is also true while the `IsChecked` binding reports an error (the square takes the danger border),
  and `TimePicker.IsInvalid` while the `SelectedTime` binding does; `TagInput.IsInvalid` follows its `Value` binding the
  same way. Without a binding error nothing changes. Inside a `FormItem` the fields turn invalid only while the item shows
  its errors.
- **`Form.IsReadOnly` reaches the read-only editors** ([#85](https://github.com/AIDotNet/TKCode.Arc/issues/85)): the
  `IsReadOnly` of the Arc text fields, `Cascader`, `TreeSelect`, `Rating`, `TokenTextEditor` and `RichTextEditor` reads true
  while an ancestor sets `arc:Form.IsReadOnly="True"`. Their own default (`false`) is unchanged.

### Fixed

- **`Combobox` is as tall as its trigger again** ([#121](https://github.com/AIDotNet/TKCode.Arc/issues/121)): its
  popup sat in the template's stack panel, whose spacing added 8px below the frame, so a `Size="Small"` Combobox measured
  44 instead of 36 and sat 4px higher than a `Size="Small"` button beside it. The `Height="36"` workaround can go.
- **`ElasticSlider` without a label and without a readout no longer keeps its header row** (follow-up to
  [#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)): the same empty header, and the 8px gap below it, pushed
  the control row down. With `IsValueVisible="False"` and no `Label` both leave the layout (`:headerless`).

### Deprecated

Nothing is removed. Each of these keeps working, is marked `[Obsolete]` and stays for at least two stable releases; it can
only be deleted in a new major version.

- **`IsDisabled` and `IsDisabledProperty` on `SegmentedOption`, `ToggleGroupOption`, `RadioOption` and `RadioCardOption`**
  ([#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)): use `IsEnabled`, which is the inverse (`IsDisabled="True"`
  becomes `IsEnabled="False"`). The two stay in step in both directions, so XAML, bindings and code written against either
  name behave the same. The controls and the gallery use `IsEnabled` now.
- **`ToolDock.ItemChosen` and `ItemChosenEvent`** ([#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)): use
  `ItemInvoked`. Both are raised for every choice, so a handler on the old name keeps being called.
- **`ItemSelected` and `ItemSelectedEvent` on `CommandPalette`, `CommandPaletteDialog`, `ExpandingSearch` and
  `AiCommandPalette`** ([#117](https://github.com/AIDotNet/TKCode.Arc/issues/117)): use `ItemInvoked`, which is raised for
  the same choice (the event argument types keep their names). Both are raised, so a handler on the old name keeps being
  called; in XAML, `ItemSelected="OnPicked"` becomes `ItemInvoked="OnPicked"`. The project templates (`ArcAdminApp`,
  `ArcDevtoolApp`) and the gallery use `ItemInvoked` now.

## 1.1.0-preview.6 (2026-11-13)

The first published build since 1.1.0-preview.4. 1.1.0-preview.5 was prepared but never pushed to NuGet, so this release
also carries everything listed under it below. New here: the `ImportWizard` block (a four step CSV import with column
matching, inline fixes and batched import), `Size` on `Combobox`, `MultiSelect`, `TreeSelect` and `Cascader`, hover
popovers and `ButtonVariant.Text`, sizable slider thumbs and tracks, and a slider without a header row. The gallery and
docs site now live in their own repository, [AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery). No breaking
changes from 1.1.0-preview.5. Install it with `--version 1.1.0-preview.6` (or `--prerelease`).

### Added

- **`ImportWizard`** (`TKCode.Arc.Blocks`, Blocks › Developer): a four step CSV import in one card. Drop or choose a file
  and preview it, match its columns to your fields with a confidence for each guess, fix or clean up the cells with
  problems while the counts roll down, then import the good rows in batches and read the summary. Describe the fields as
  `ImportTarget`s (header names, synonyms, a validator, a safe fix, a value sniffer), send batches with
  `ImportBatchAction` and read `Completed`; with no action the import is simulated. Built from Arc's Pro Import wizard as
  a design reference (ADR 0045) with our own code, copy and sample data.
- **`Popover.TriggerMode`, `OpenDelay`, `CloseDelay` and `HasShadow`** ([#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)):
  `TriggerMode="Hover"` opens the panel after the pointer rests on the trigger for `OpenDelay` (100 ms) and closes it once
  the pointer has been away from both the trigger and the panel for `CloseDelay` (140 ms). Hovering does not take focus;
  `Enter` / `Space` on the trigger opens it for the keyboard and moves focus in, and a touch tap toggles it. `Manual` ignores
  the trigger (`IsOpen` / `ShowAt`). `HasShadow="False"` drops the popup's floating shadow, which stayed visible around a
  `PopoverSurface` made transparent by a style. Defaults (`Click`, shadow on) are unchanged. New enum `PopoverTriggerMode`.
- **`ButtonVariant.Text`** ([#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)): a button that is only its content,
  with no fill, border, padding or minimum height (`Size` does not apply). Secondary text at rest, foreground on hover,
  dimmed while pressed, muted when disabled. Use it for icon and label-only actions where `Ghost` still adds a hover
  fill and padding.
- **`ThumbDiameter` and `TrackThickness` on `Slider`, `ElasticSlider` and `RangeHistogramSlider`**
  ([#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)): size the thumbs and the track of one slider from the
  control or a style. The theme still fills the default from the control's token; the value used to sit on the template's
  rail as a local value, which no style could override.
- **`Size` on `Combobox`, `MultiSelect`, `TreeSelect` and `Cascader`** ([#115](https://github.com/AIDotNet/TKCode.Arc/issues/115)):
  the same `ControlSize` as `Select`, `Input` and `DatePicker` (Small 36, Medium 44 default, Large 50). Their trigger height
  was fixed at 44, so a row of fields set to `Height="36"` overflowed the slot and their text sat about 4px below a
  neighbouring `TextBlock`. Use `Size="Small"` for 36px rows instead of `Height`. Existing layouts are unchanged (the default stays Medium).

### Changed

- **The gallery moved to [AIDotNet/ArcGallery](https://github.com/AIDotNet/ArcGallery)**: the docs site, the demos, the
  screenshots, the desktop and browser hosts, `tools/docshots` and the tests that go through the demos left this
  repository. The packages are unchanged. The gallery builds against a checkout of this repository next to it
  (`ArcRoot`), and its releases carry the same version tags.

### Fixed

- **`Slider` without a label and without a readout no longer keeps its header row**
  ([#101](https://github.com/AIDotNet/TKCode.Arc/issues/101)): with `IsValueVisible="False"` and no `Label`, the empty
  header still took its line height above the control row, so the slider sat off the vertical centre of a toolbar or
  table cell. The row now leaves the layout (`:headerless`), and the slider is as tall as its control row.

## 1.1.0-preview.5 (2026-11-12)

The Docks and tabs group of `TKCode.Arc.Special` is rebuilt (`OrbitMenu`, `LiquidTabBar`, `ShareSheet`, `ActionMorph`
and `MorphNav` change their API, with migrations below; `ToolDock` is new), `AvatarUpload` moves to the Editors group,
and feedback from apps (#107–#112) adds `WindowCaptionButtons`, settings page options, content and media tokens and
automatic sizing for `WaterfallPanel` and `TilePanel`. There are breaking changes from 1.1.0-preview.4 in those five
Special controls only. This version was not published to NuGet; its changes first ship in 1.1.0-preview.6.

### Added

- **`Drawer` full screen, custom header, grabber and size** ([#116](https://github.com/AIDotNet/TKCode.Arc/issues/116)):
  `IsFullScreen` fills the window along the panel's axis and drops the corner radius, hairline and gutter; `ShowHeader`
  hides the whole header and `HeaderContent` replaces its title row with your own content; `ShowGrabber` shows or hides
  the grabber (default `null`: bottom drawers only); `PanelCornerRadius` overrides the theme radius (`0` for square
  corners); `PanelSize`, `PanelMaxHeight` and `PanelHeight` set the size on the drawer itself. Defaults are unchanged.
  With a hidden or replaced header the default close button is gone too, so give the person another way to close.
- **`WaterfallPanel` and `TilePanel` lay out items of one template by themselves**
  ([#112](https://github.com/AIDotNet/TKCode.Arc/issues/112), from [#86](https://github.com/AIDotNet/TKCode.Arc/issues/86)):
  `WaterfallPanel.ItemSizing="Varied"` gives each child a height (a width in rows) between `MinItemSize` and `MaxItemSize`
  instead of measuring its content, so cards built from one template still form a masonry wall; an unset bound follows
  the lane size. `TilePanel.IsAutoSpan` gives children that set no span 1×1, 1×2, 2×1 or 2×2, placed at the first free
  cell and keeping larger tiles apart; with `IsAutoFill` and `Rows` set, the automatic tiles are sized to cover the
  whole `Columns` × `Rows` grid. Both panels pick sizes from the child's index and a new `Seed` property, never from
  random values during layout: the same items, seed and grid always give the same result, and resizing never reshuffles
  it. The defaults (`Content` sizing, auto span off) keep today's layouts.
- **`InlineEdit.ReserveActionSpace`** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): `False` drops the
  66 px a single line keeps after its text for the save and cancel buttons, so the box hugs its text and a tag or badge
  can follow the name. At rest nothing is drawn past the frame (no pencil hint, saving spinner or result mark); while
  editing the buttons overlay what follows and the control draws above its later siblings in the same panel. The
  reserve does not come back while editing, so neither the text nor the tag jumps when the buttons appear. A multiline
  field keeps its 38 px. The default (`True`) is unchanged.
- **Content-width and media tokens** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)):
  `ContentMaxWidthSM` / `MD` / `LG` / `XL` (640 / 760 / 880 / 1120) cap a page's content column (a reading column or
  a single form, a settings page, a document page, full-width sections), and `MediaSizeSM` / `MD` / `LG` / `XL`
  (64 / 128 / 192 / 256) size square media (a thumbnail in a row, a card preview, a QR code or cover art, a large image
  preview). Use them as `{arc:ArcDesignTokenResource ContentMaxWidthMD}` and override them like any ArcDesign token.
  They are appended to `ArcDesignTokenKind`, so the existing members keep their numbers.
- **`AvatarSize.LargePlus`** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): a 64 px avatar between
  `Large` (48) and `XLarge` (88), with `TypeLG` initials and a 13 px status dot set 2 px in from the corner. It is
  appended to the enum, so the existing members keep their values; `AvatarGroup` draws it as `Large`.
- **`SettingsSection.BadgeTone`** ([#109](https://github.com/AIDotNet/TKCode.Arc/issues/109), `TKCode.Arc.Blocks`):
  colors the section's navigation badge with a `BadgeTone` (`Warning` for "Needs attention", `Danger` for a failed
  check). `Neutral`, the default, keeps today's look.
- **`SettingsRow.Details` and `SettingsRow.Leading`** ([#109](https://github.com/AIDotNet/TKCode.Arc/issues/109),
  `TKCode.Arc.Blocks`): `Details` takes any content under the description, such as a status line, an error or a row of
  tags (text is small and muted). `Leading` takes any content in place of the icon tile, such as an `Avatar`; it keeps
  its own size and `LabelWidth` includes it. `Icon` is unchanged.
- **`SettingsPage.SelectedValue`** ([#109](https://github.com/AIDotNet/TKCode.Arc/issues/109), `TKCode.Arc.Blocks`):
  the new `SettingsSection.Value` identifies a section (an enum member or a route key), and the page's two-way
  `SelectedValue` is the selected section's `Value`, so the shown section binds to a view model property. Setting
  `SelectedValue` selects the matching section. A section without a `Value` reports itself, as before;
  `SelectedValueBinding` reads the value some other way.
- **Public item containers for `RadioGroup`, `RadioCards` and `ToggleGroup`**
  ([#109](https://github.com/AIDotNet/TKCode.Arc/issues/109)): `RadioGroupItem`, `RadioCard` and `ToggleGroupItem` (and
  their base `TogglesItem`, which only the library derives from) are public. Data-bound items work like Avalonia's
  `ListBoxItem`: a style on `arc|RadioGroupItem` or the group's `ItemContainerTheme` can bind an item's `Description`,
  `Icon`, `Meta`, `IsEnabled` and `AutomationProperties.Name`, so items no longer have to be `RadioOption` or
  `ToggleGroupOption` to get them. Each container has its own token (`RadioGroupItem.MinRowHeight`,
  `RadioCard.GlyphSize`, and `ToggleGroupItem.PressScale`, `PressDownDuration` and `PressUpDuration` for the press that
  was fixed before); the defaults keep today's look, and the existing `RadioGroup`, `RadioCards` and `ToggleGroup` tokens
  are unchanged.
- **`WindowCaptionButtons`** ([#107](https://github.com/AIDotNet/TKCode.Arc/issues/107)): minimize, maximize /
  restore and close as a control of their own, for a window whose content reaches the top (an `ArcWindow` with
  `IsTitleBarVisible="False"`). Put them anywhere in your own header: they drive the window they are in, show restore
  while it is maximized, follow `CanResize`, `CanMaximize` and `CanMinimize`, carry the system roles while they drive
  it (Snap Layouts on Windows 11), and keep the localized tooltips. `ShowMinimizeButton`, `ShowMaximizeButton` and
  `ShowCloseButton` hide a button, and `IsPreview` draws them without driving the window. `TitleBar` now draws its
  caption buttons with this control and gives up their roles while `CaptionButtons` is `System` or `None`, so the
  window keeps one set.
- **`PageHeader.IsTitleBar`** ([#107](https://github.com/AIDotNet/TKCode.Arc/issues/107), `TKCode.Arc.Blocks`):
  `True` makes the header, never the body, the window's title bar: dragging its empty part, title or description
  moves the window and a double click maximizes it, while the breadcrumbs, the compact title, the actions, the meta
  row and the tabs keep their clicks. On Windows the header is the system caption and those parts are user content.
  `False` (the default) changes nothing.
- **`ArcOverlayHost` in apps** ([#107](https://github.com/AIDotNet/TKCode.Arc/issues/107), `TKCode.Arc.Core`): the
  docs no longer say an app does not need it. Put the app's content in a host and the title bar beside it, and a
  dialog, drawer or sheet opened from the content covers the host only, never the title bar and its caption buttons
  (Window caption buttons page).
- **`AvatarUpload` checks files by their first bytes and saves encoded pictures**: the type of a picked, dropped or loaded
  file is decided from its first bytes before its name (a PDF renamed to `.png` is refused, a photo with an odd name is
  not), after the size check, and a read stops at `MaxFileSize` even when the stream cannot say how long it is. New
  `Accept` narrows the types (MIME types, `image/*` or extensions) and the picker follows it; `LoadAsync(byte[], name)`
  takes a pasted image or a camera capture. `AvatarUploadRequest` gains `Bytes`, `ContentType`, `SuggestedFileName` and
  `OpenStream()`: the saved square picture encoded by the new `OutputFormat` (`Auto` keeps a PNG, and a picture of unknown type, as PNG and saves
  other pictures as JPEG; `Png`, `Jpeg`) and `JpegQuality` (92), a JPEG on white. `DisplayName` shows initials while there is no
  picture, `AllowRemove` hides the Remove button, results and progress in quarters are announced through a live region, and
  a drag past an edge of the framing area resists and springs back (the saved crop never includes the stretch). Defaults
  are unchanged. Docs add the sample-photos and failures examples.

- **`ToolDock`** (`TKCode.Arc.Special`, Docks and tabs): a floating dock of tools or modes for canvas-style editors.
  The chosen tool sits on a tint that springs over from the last one, a name and key-hint label glides over the tool under the mouse or keyboard focus
  (never for touch), a group (`ToolDockItem.Items`) grows a tray of its members out of the dock inside one hairline
  outline, badges roll their count and leave at 0, and `CanReorder` lets people move tools by drag or Alt+Left/Right
  (`Reordered`). `SelectedValue` is two-way and `ItemChosen` reports every pick; the dock is one tab stop with the
  toolbar keyboard model.

### Changed

- **`TilePanel.IsAutoFill` also fills holes from the side and from below** ([#112](https://github.com/AIDotNet/TKCode.Arc/issues/112)):
  after tiles grow right and down, every hole still empty is offered to the tiles around it, so a neighbour on the
  right or below can grow over it too. Tiles still never move, overlap or shrink, and the span limits still hold.
- **`AvatarUpload` moved from `TKCode.Arc.Special` to `TKCode.Arc`** (Editors group, between `SignaturePad` and
  `FileDropzone` in the gallery): the namespace, the class and its API are unchanged, so code compiles as before, and
  `UseArcControls()` now registers it (`UseArcSpecial()` no longer does). Its docs page moved from Special › Inputs to
  Components › Editors.
- **Special › Navigation is now "Docks and tabs"** in the gallery, listed as Share sheet, Action morph, Morph nav,
  Tool dock, Liquid tab bar and Orbit menu, and `MagnifyDock` moved there from Playful. Source folders, namespaces and
  slugs are unchanged.
- **Breaking: `OrbitMenu` is a press-drag-release menu.** Pressing the trigger opens the arc; dragging toward an action
  and letting go fires it (heading toward an action is enough once the pointer is a little way out from the button),
  and a tap keeps the arc open for hover and click. A lens glides under the target, actions close to the pointer are
  drawn to it, the button's mark turns from three dots into a cross and, once an action runs, into a tick, and a pill
  names the target, says `CancelText` when the pointer is away from every action, then shows the action's
  `DoneText` for 1.4 s, announced when `Announces` is on. New: `Direction`, `Spread`, `CancelText`, `Announces`,
  `OrbitMenuAction.DoneText` and `Tone` (`OrbitMenuActionTone.Danger`), `OrbitMenuActionEventArgs.Item`. Migration:
  `StartAngle` / `SweepAngle` are replaced by `Direction` (the middle of the arc) and `Spread` (its width; the old
  default is `Direction="-90" Spread="180"`); `Glyph`, `ClosesOnInvoke` and `OrbitMenuAction.FocusRingBrush` are
  removed (the arc always folds and confirms, handle `ActionInvoked`; keyboard focus shows as the lens); `Radius`
  defaults to 104; the trigger is 56 px and actions 46 px; actions no longer have tooltips.
- **Breaking: `LiquidTabBar` selects with a lens.** The selection is a pill that travels to the chosen tab, taking its
  width on the way without stretching, and draws what it covers in reverse colors, so outline glyphs turn solid
  (`ActiveGlyph` to draw another); the old tab's label disappears right away and the new one appears when the lens gets
  there; the lens tips toward a hovered tab and can be dragged or flicked. New: `Labels` (`Active`, `Always`, `None`), `LensBackground`, `LensForeground`, and on
  `LiquidTabBarItem` `Value`, `Label`, `Glyph`, `ActiveGlyph`, `Badge` (its digits roll when it changes) and `BadgeLabel`. Migration:
  `Viscosity` is removed; give each item a `Glyph` and a `Label` (items without a glyph are text tabs);
  `SelectedValue` reports the item's `Value`; the mouse selects on release; Up and Down no longer move the selection;
  set `LensBackground` / `LensForeground` to `Accent` / `AccentForeground` to keep the accent lens; `ItemsPanel`,
  `Padding` and `CornerRadius` are no longer used.
- **Breaking: `ShareSheet` grows from its own button into a sharing panel.** One shape springs from the button into
  a panel with the item's title, its link and Copy, an access-level list, channel buttons with pending, done and failed
  states (`ChannelHandler`), and recent people whose avatars fly into a "Send to" row; Send runs `SendHandler`, shows an
  error and leaves the panel as it was if that fails, and on success shrinks to a confirmation card with Undo. Up to 520 px wide the panel
  rises from the bottom over a dimmed page and drags down to close (`SheetOnPhones`), and `Align` picks the edge that stays put. Migration:
  the trigger is no longer `Content` (set `Label` and `Glyph`); `ShowAt`, `Presentation`, `Subtitle`, `Actions`,
  `ActionInvoked`, `Shared`, `ClosesOnShare` and the header and copy label properties are removed (use `Title`,
  `Labels`, `Channels` with `ChannelHandler`, and `SendHandler` or `Sent`); `People` holds `ShareSheetPerson`;
  `LinkCopied` passes `ShareSheetLinkCopiedEventArgs`.
- **Breaking: `ActionMorph` goes from a button to a menu, a form and a check.** The 56 px button grows into a
  short menu of things to create (rows with a description and a letter shortcut, a gliding highlight), then into the picked action's
  form (one-line or multiline field, optional choices, submit with Enter or Ctrl/⌘+Enter), and folds back into the
  button with a drawn check; the plus returns after `ResetAfter` (1.6 s). `SubmitHandler` (or `Submitted`) saves, an
  empty submit shakes, a failed one keeps the draft with an error, each action remembers its unsent text, and `Corner` picks the
  way the surface grows. Migration: describe each panel as an `ActionMorphAction` in `Actions` (`Title`,
  `Placeholder`, `IsMultiline`, `Choices`, `SubmitLabel`, `SuccessLabel`, `EmptyHint`) instead of content; `Glyph`,
  `Variant`, `CollapsesOnOutsidePress`, `ShowsCloseButton` and `ActionMorph.Closes` are removed; the control takes
  56 × 56 in the layout and draws its surface over its neighbours, so place it last in a `Panel` at a corner.
- **Breaking: `MorphNav` is a site navigation bar.** One surface holds the brand, the items with a gliding highlight,
  search and one primary action; an item with links grows the bar into its panel (links in one or two columns, an
  optional feature such as `MorphNavStory` and a footer), a neighbour's panel slides in from its side, hover opens after
  60 ms and closes after 180 ms, search opens from the bar itself (suggestions on an empty query, at most six ranked
  results), `IsCompact` tightens the bar, and when the nav is narrower than `CollapseBelow` (720 px) the items collapse
  into a single Menu item. Migration:
  `MorphNavSection` is `MorphNavItem` (`Header` → `Label`, plus a `Value`); `MorphNavLink.Text` / `Glyph` / `Tag` are
  `Label` / `Icon` / `Href`; `Title` / `Mark` are `BrandName` / `BrandMark`; `CurrentLink` is `Current` (an item's
  `Value`); `LinkInvoked` is `Navigate` (`MorphNavNavigateEventArgs`); `IsOpen`, `Open()`, `Close()` and `Toggle()` are
  `Open(value)`, `ClosePanel()` and `OpenValue`; the nav's `Footer` moves to `MorphNavItem.Footer`; `PanelWidth` and
  `CloseLabel` are removed.

### Fixed

- **Avatar status dot size** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): the dot now follows the
  avatar's size as documented (8 px with a 1.5 px ring at `Small`, 10 px at `Medium`, 12 px at `Large`, 14 px at
  `XLarge`), and the Busy bar spans the dot at every size. Before, every avatar drew the 10 px medium dot: the old
  template's local values hid the size styles.
- **`InlineEdit` multiline reserve** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): a multiline field
  now keeps 38 px for its stacked save and cancel buttons, as documented, instead of 66 px, so its text wraps 28 px
  later. The template's own padding had hidden the multiline style.
- **`OrbitMenu` first opening**: the first time the menu opened, the actions showed at their places on the arc for a
  moment, dropped back into the trigger and fanned out again; they now leave the trigger once.

## 1.1.0-preview.4 (2026-11-11)

Feedback from apps moving to Arc (#102–#110): new options on `PageHeader`, `Dialog`, `CommandPalette`, `Avatar`,
`EmptyState`, `InlineEdit`, `CodeBlock` and `Tooltip`, and fixes to `Table`, `ToggleGroup`, `SettingsGroup`, Mobile
`ListGroup`, modal overlays, `Gauge` and `ArcWindow`. There are no breaking changes from 1.1.0-preview.3. Install it
with `--version 1.1.0-preview.4` (or `--prerelease`).

### Added

- **`PageHeader` for settings pages and side panes** ([#108](https://github.com/AIDotNet/TKCode.Arc/issues/108),
  `TKCode.Arc.Blocks`): `IsHeaderOnly="True"` shows only the header, with no tabs, rule or scrolling body, as a title
  and action bar on top of a page; `Size="Small"` is a compact header (a `TypeXL` title and tighter space around it);
  `PageHeaderAction.IsVisible="False"` hides an action's button and menu row instead of dimming them.
- **`Dialog.ShowHeader`** ([#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)): `False` hides the title row
  (title, description, close button and rule) for a dialog that brings its own heading. `Title` stays the accessible
  name.
- **`CommandPalette` with results from the app** ([#108](https://github.com/AIDotNet/TKCode.Arc/issues/108),
  `TKCode.Arc.Blocks`): `IsFilteringEnabled="False"` on the palette or the dialog lists `ItemsSource` as given, for
  apps that filter and rank results themselves. `CommandPaletteDialog` now has `Query` (two-way) and `ActiveItem`,
  readable before the dialog first opens. A query set from code leaves the caret at its end.
- **More avatar presence** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): `AvatarStatus` gains `Busy`
  (danger color with a bar across the dot), `Away` (warning color) and `Connecting` (a hollow ring that breathes in
  opacity and rests with motion off). Each status is part of the avatar's accessible name.
- **`EmptyState.Size`** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): `Small` is a compact empty state
  for list panes and cards (a 32 px icon block, 16 px above and below, tighter gaps) at every window width.
- **`InlineEdit.Labels`** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): an `InlineEditLabels` object
  localizes everything a screen reader hears: the "Saving …" and "… saved" announcements, the save and cancel button
  names and the help text. The English defaults are unchanged.
- **Diff coloring in code** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): `CodeBlock`, Markdown fences
  and the rich text editor's code blocks with the `diff` or `patch` language color added lines in the success color,
  removed lines in the danger color and the file and hunk headers in the secondary text color. Before, those lines
  borrowed the number and string colors. `text` and `plaintext` are documented as plain text.
- **`Tooltip.ShowOnDisabled`** ([#110](https://github.com/AIDotNet/TKCode.Arc/issues/110)): shows a tooltip over a
  disabled control, for example to say why a button cannot be used. A disabled control gets no pointer input, so the
  tooltip follows the pointer over its bounds. The Tooltip docs said this already worked; it did not.

### Fixed

- **`Gauge` on a small ring**: the number now scales with the ring (`Type3XL` at the largest size), so it stays
  inside a small dial, and its ink, not its line box, sits on the ring's center, so it no longer rides high.
- **`ArcWindow` top edge on Windows** ([#102](https://github.com/AIDotNet/TKCode.Arc/issues/102)): DWM draws no
  frame line on the top edge of a window whose client area extends into the title bar, so the window now draws it in the
  `Border` color while it is in its normal state on Windows (`:top-edge` pseudo-class). All four edges match; a style on
  `ArcWindow:top-edge /template/ Border#PART_Root` can remove it.
- **Table after a source change without layout** ([#103](https://github.com/AIDotNet/TKCode.Arc/issues/103)): a
  `Table` whose `ItemsSource` changed while it was hidden or off the visual tree no longer throws
  `ArgumentOutOfRangeException` when the theme changes (for example when the page is shown again). Rows wait for the
  next layout before they read the new source.
- **`ListGroup` with a `ListItem` template** ([#104](https://github.com/AIDotNet/TKCode.Arc/issues/104),
  `TKCode.Arc.Mobile`): when the `ItemTemplate`'s root is an `arcm:ListItem`, that row is the container instead of
  being wrapped in a second row, so `Title`, `Subtitle`, `Command` and the other row properties can be bound in the
  template.
- **`ToggleGroup` with a custom `SelectedValueBinding`** ([#105](https://github.com/AIDotNet/TKCode.Arc/issues/105)):
  `SelectedValues`, `SelectedValue` and the `ValueChanged` event report the value the binding selects, not the item,
  and a two-way bound `SelectedValue` is no longer overwritten when the group is shown.
- **`SettingsGroup` rows from `ItemsSource`** ([#106](https://github.com/AIDotNet/TKCode.Arc/issues/106),
  `TKCode.Arc.Blocks`): the first generated row no longer draws a hairline above it, and a `ColumnSpan` set on a
  templated row applies on the first layout.
- **Modal content in the logical tree** ([#108](https://github.com/AIDotNet/TKCode.Arc/issues/108)): the content of a
  `Dialog`, `Drawer` or `BottomSheet` appears once in `GetLogicalDescendants()`, under the overlay, instead of twice.

## 1.1.0-preview.3 (2026-11-10)

A performance release: apps can cap how often continuous loops repaint. There are no breaking changes from
1.1.0-preview.2. Install it with `--version 1.1.0-preview.3` (or `--prerelease`).

### Added

- **`ArcMotion.MaxFrameRate`** (`TKCode.Arc.Core`): an inherited attached property that caps how many times a second
  every `LiveLoop` under an element steps (mascots, skeleton pulses, shimmers, live dots). Each step gets the time since
  the last one, so the motion keeps its speed, and skipped frames draw nothing. The default, 0, steps on every frame, as
  before. Set it on a small always-on window, e.g. `arc:ArcMotion.MaxFrameRate="24"`, to stop slow decorative motion
  from repainting the window at the display's full rate.

## 1.1.0-preview.2 (2026-11-10)

A fix for NativeAOT: apps that use `Sidebar` publish without trim warnings. There are no breaking changes from 1.1.0-preview.1. Install it with `--version 1.1.0-preview.2` (or `--prerelease`).

### Fixed

- **`Sidebar` under NativeAOT** ([#100](https://github.com/AIDotNet/TKCode.Arc/issues/100)): `TKCode.Arc.Blocks` no longer produces trim warnings (IL2026 / IL3053) when an app uses `Sidebar`. The new `LabelMemberBinding`, `KeyMemberBinding`, `IconMemberBinding`, `BadgeMemberBinding`, `IsEnabledMemberBinding` and `ChildrenMemberBinding` map `ItemsSource` data with compiled bindings, e.g. `LabelMemberBinding="{Binding Title, DataType={x:Type local:MenuNode}}"`. The string `*Member` paths keep working but use reflection; trimmed and NativeAOT apps should move to the `*MemberBinding` properties.

## 1.1.0-preview.1 (2026-11-10)

The first preview of 1.1.0: new controls in `TKCode.Arc`, new groups in `TKCode.Arc.Special`, 58 new blocks, the video packages on NuGet, and Avalonia updates within version 12 without a new Arc release. There are no breaking changes from 1.0.0. Install it with `--version 1.1.0-preview.1` (or `--prerelease`); the API added in this version may still change before 1.1.0.

### Added

- **Video on NuGet**: `TKCode.Arc.Video`, `TKCode.Arc.Video.Native` and `TKCode.Arc.Video.Browser` are published. `VideoPlayer` and `VideoSurface` play through Media Foundation, AVFoundation or GStreamer on desktop and the browser's video element in WebAssembly (`UseArcVideo()`, `ArcVideoNative.Use()`, `ArcVideoBrowser.UseAsync()`).
- **`TreeSelect`** ([#80](https://github.com/AIDotNet/TKCode.Arc/issues/80)): a select field over a tree that picks one node or checks several, with three-state checkboxes, a `CheckStrategy` for what is reported, a search that keeps the path to every match, chips, and virtualized rows for thousands of nodes.
- **`Sticky`** ([#84](https://github.com/AIDotNet/TKCode.Arc/issues/84)): attached properties that keep any element at the top of a scrolling page once it scrolls there, like CSS `position: sticky`, with an offset, an `IsStuck` state and a `StuckChanged` event.
- **`BackToTop`** ([#67](https://github.com/AIDotNet/TKCode.Arc/issues/67)): a round button that appears once a list or feed has scrolled past a threshold and smoothly scrolls it back, placed yourself or attached to a corner with `arc:BackToTop.IsAttached`.
- **More controls**: `Rating` (half stars, clearing, read-only, custom shapes), `ToggleGroup` and `SlotText`, `RangeHistogramSlider` and `RulerSlider`, `OnboardingChecklist`, and `SplitBar` (Charts), `MetricTicker` (Cards) and `PresenceStack` (Avatars).
- **Special components** (`TKCode.Arc.Special`, designed independently from their names alone) in new groups: Glass (`GlassCard`, `GlassMenu`, `GlassSegmented`, `GlassTabBar`), Navigation (`MorphNav`, `LiquidTabBar`, `OrbitMenu`, `ActionMorph`, `ShareSheet`), Photos (`ProductGallery`, `LightboxGallery`, `PhotoGrid`, `CoverFlow`), Data (`BookingPill`, `ActivityRings`, `TimeDial`, `DateReel`), Widgets (`KeycapKeyboard`), Inputs (`EmojiPicker`, `AvatarUpload`, `ConfirmPopover`, `UndoToast`), Publishing (`MegaMenuMorph`, `TocProgress`, `ShareAccess`), the explainers `DnsResolution`, `ModelTraining` and `BranchGraph`, and `SandText`, `TypewriterTerminal`, `PrizeWheel`, `MagnifyDock` and `ImageTrail`.
- **Blocks** (`TKCode.Arc.Blocks`): marketing sections (`HeroSection`, `FaqSection`, `ContactSection`, `StatsBand`, `BlogGrid`, `ComparisonTable`, `ChangelogFeed`, `LogoMarquee`, `HeroSignup`, `TeamShowcase`, `StudioPerspectives`, `ScrollStory`, `SpotlightGrid`, `FeatureBento`); AI (`AgentRun`, `ResearchRun`, `AiInlineEdit`, `AgentTasks`, `AgentApprovals`, `AgentRoutines`, `AgentOrchestrator`, `AgentBuilder`, `AgentGallery`, `McpServers`, `KnowledgeBase`, `EvalSuite`, `AiInsightCard`, `AiFeatureLaunch`, `AiSearchBar`, `AiSetupWizard`, `CatchUp`, `SmartScheduler`); support (`SupportConversation`, `SupportWidget`, `InboxTriage`, `FeedbackBoard`, `HelpCenter`, `FeatureVoting`, `ActivityFeed`); commerce and finance (`WalletCard`, `SpendAlert`, `InvoiceStudio`, `DeliveryTracker`, `ProductListing`, `ProductDetail`, `SeatMap`); analytics and projects (`CallInsights`, `LeadScoring`, `AccountHealth`, `GoalTracker`, `PivotBuilder`, `TaskBreakdown`); app shell and auth (`DocsSidebar`, `InboxSidebar`, `SelectionToolbar`, `TwoFactorSetup`, `OnboardingSurvey`, `MagicLinkSignIn`).
- **`Sidebar.ExpandedWidth`** (Blocks, [#92](https://github.com/AIDotNet/TKCode.Arc/issues/92)): the width of the open sidebar, which the collapse springs from and back to.

### Changed

- `GhostMascot`, `CubeMascot`, `AiMascot`, `LiquidTabBar`, `AiSpark` and `RadarChart` allocate far less per frame and look the same.

### Fixed

- The packages no longer pin Avalonia to one exact version ([#97](https://github.com/AIDotNet/TKCode.Arc/issues/97)): they accept Avalonia 12.1.5 or any later 12.x release, so an app can update Avalonia within version 12 without waiting for an Arc release.
- Loading indicators no longer freeze under reduced motion ([#93](https://github.com/AIDotNet/TKCode.Arc/issues/93)): spinners and running lines hold still and breathe in opacity instead.
- `Dialog`, `Drawer`, `BottomSheet` and `Tooltip` no longer show dark square corners below their rounded ones ([#75](https://github.com/AIDotNet/TKCode.Arc/issues/75)).
- `Sidebar` (Blocks) collapses again when resized, keeps centred header content centred, and its built-in text follows the Arc language ([#92](https://github.com/AIDotNet/TKCode.Arc/issues/92)). Set `ExpandedWidth` instead of `Width`.
- `MegaMenuMorph` no longer opens and closes over and over while the pointer rests on a trigger.
- `TextFilterBox` and `NumberFilterBox` no longer overlap or cut off their fields: a long label wraps, and in a narrow space the label moves above the fields.
- `Table` no longer throws "Invalid Arrange rectangle" in a compact phone layout narrower than the row's insets, and `ChatThread` bubbles follow the theme's corner style.
- The Windows gallery app starts again on Windows 10 builds before 21H2 (#76).

## 1.0.0 (2026-11-08)

The first stable release of TKCode.Arc: Arc's visual language and spring motion as native Avalonia 12 controls, with page-level blocks, a data grid, a workflow canvas, docking, a terminal, a PDF viewer and audio playback around them. It targets `net8.0`, `net10.0` and `net11.0` on Avalonia 12.1.4 (`TKCode.Arc.Terminal`: `net10.0` and `net11.0`).

### Stability

From this version on, Arc follows Semantic Versioning without a `-preview` suffix: breaking API changes come only with a new major version, and the changelog lists them. All packages are released together on one version, so keep them on the same one. Installing no longer needs `--prerelease`.

### Packages

These 21 packages are published to NuGet: `TKCode.Arc`, `TKCode.Arc.Core`, `TKCode.Arc.Foundation`, `TKCode.Arc.Fonts`, `TKCode.Arc.Icons.Lucide`, `TKCode.Arc.Blocks`, `TKCode.Arc.AdvancedCharts`, `TKCode.Arc.Special`, `TKCode.Arc.Workflow`, `TKCode.Arc.Dock`, `TKCode.Arc.Terminal`, `TKCode.Arc.Audio`, `TKCode.Arc.Audio.Native`, `TKCode.Arc.Audio.Browser`, `TKCode.Arc.Pdf`, `TKCode.Arc.Pdf.Native`, `TKCode.Arc.Pdf.Browser`, `TKCode.Arc.Themes.Pixel`, `TKCode.Arc.Themes.Corners`, `TKCode.Arc.Mobile`, `TKCode.Arc.Templates`.

### Upgrading from 0.4.0-preview.6

An API comparison of the 11 packages that also shipped in 0.4.0-preview.6 and have a `net10.0` build (`TKCode.Arc`, `.Core`, `.Foundation`, `.Blocks`, `.AdvancedCharts`, `.Special`, `.Workflow`, `.Dock`, `.Mobile`, `.Terminal`, `.Audio`) found no breaking changes. One thing can still affect you: many parts that are not always shown are no longer in the control templates and are created in code on first use. A custom `ControlTheme` or code that looks up one of those `PART_` names should handle it being absent. Remove `--prerelease` from your install commands.

### Added

- **Gallery as a product site**: the home page now introduces TKCode without showing components or projects: what it does, its size in numbers, what you can build, how it works, three commands to start, where it runs and its AI support, over a live dot field. Two new pages hold the rest: `/components` (components, blocks, effects and mobile, by tab, with a filter) and `/projects` (StreamMark, Jaunt and Spyglass); StreamMark also has `/streammark`. The top bar is now Components, Open source and Docs, with icon buttons. The sponsor banner is unchanged.
- **Gallery on the web and on the desktop**: the site says it runs in WebAssembly and that its performance does not represent the desktop app, and offers the newest release's files with the visitor's system first. The desktop app has a settings menu with Appearance, Language and About (version, update check, license, source and third-party notices), and its home page shows the update state instead of the recommendation.
- **Gallery on phones**: below 760 px the sidebar opens as a drawer, the docs pages and the home page use a phone's margins, and sections stack.
- **Special components › Playful** (`TKCode.Arc.Special`, an original design that takes Arc's Pro behaviour and motion as reference): `TicketTear`, an event ticket whose stub tears along the perforation hole by hole, following the hand, then falls away. Enter, Space or `IsTorn` finishes the tear on its own.
- **PDF** (new packages `TKCode.Arc.Pdf`, `TKCode.Arc.Pdf.Native` and `TKCode.Arc.Pdf.Browser`; issue #51): `PdfViewer` opens a PDF from a file, bytes, a stream or an address, with thumbnails and a table of contents in a sidebar, search with counts and highlights, text selection and copy, links (external ones only for `http`, `https` and `mailto`), a password form or a `PasswordRequested` event, and loading and failure states. `arc:Pdf.Source` shows only the pages in a plain `PageViewer`. PDFium renders on desktop (`ArcPdfNative.Use()`, in-process, x64 and arm64 for Windows, Linux and macOS) and pdf.js in a browser (`await ArcPdfBrowser.UseAsync()`). Without a backend a document fails with a hint; pages are never faked. Know the limits: documents without embedded Chinese, Japanese or Korean fonts depend on the machine's fonts, there is no touch drag selection, plain-text web addresses are links only with PDFium, and the Liberation fonts are not in the browser package. Docs and demos in English, 简体中文 and 繁體中文.
- **`PageViewer`** (`TKCode.Arc`, Media; issue #51): zoom, pan and page through pictures (`ItemsSource`) or pages rendered on demand (`IPageSource`), continuous or one page at a time, with fit modes, a toolbar and `PageLayer` for your own drawing and pointer input on the pages. One self-drawn surface draws only the visible pages. Docs and demos in English, 简体中文 and 繁體中文.
- **Templates** (new package `TKCode.Arc.Templates`): `dotnet new install TKCode.Arc.Templates`, then `dotnet new tkcode-arc` for a desktop app or `dotnet new tkcode-arc-xplat` for the desktop and the browser (WebAssembly). Four layouts (`--layout blank|sidebar|header|dock`) and options for MVVM with CommunityToolkit.Mvvm (`--mvvm toolkit`), dependency injection (`--di`), saved preferences (`--settings`, on by default: the appearance, the accent, the window placement and the layout's state come back on the next start), localization (`--i18n`: English, 简体中文 and 繁體中文 in `.xlf` files with a language switch; `--ui-language` picks the text's language), a headless test project (`--tests`), Arc's title bar (`--custom-titlebar`), `--framework` and `--accent`. Item templates add a page (`tkcode-arc-page`), a window (`tkcode-arc-window`), a dialog with an awaitable result (`tkcode-arc-dialog`) and an Arc-style control with its token class and theme file (`tkcode-arc-control`). Three more templates start from a finished app built from Arc's blocks, with sample data behind service interfaces, MVVM and dependency injection: `tkcode-arc-admin` (sign-in, a dashboard, a customer table with search, filters, paging and a detail drawer, team and roles, billing, settings, a command palette), `tkcode-arc-ai-chat` (a conversation list beside `AiChat` with streamed replies from a sample responder you replace with your model client, conversations kept between runs) and `tkcode-arc-devtool` (a dock layout with a file explorer, editor tabs, a property grid, build output and problems, the open files restored with the layout). Also `tkcode-arc-workflow` (a step palette, an editable workflow canvas with undo, a minimap and an inspector, a simulated run, JSON import and export), `tkcode-arc-projects` (Kanban board, Gantt timeline, week calendar, release checklist) and `tkcode-arc-analytics` (KPI drill-down, revenue, cohort retention, usage forecast, service status). `tkcode-arc-lib` starts a control library of your own: an example control with its design tokens and theme, a `Use<Name>()` registration, headless tests and a sample app, ready for `dotnet pack`. The new **Templates** guide lists them all; the Installation guide gains a “Start from a template” section.
- **`EnumSelector`** (`TKCode.Arc`; issue #56): lists an enum's members as a `RadioGroup`, or as `Checkbox`es for a `[Flags]` enum, with `SelectedEnum` binding two-way. Member data comes from a new Foundation generator for enums marked `[EnumMetadata]`, so nothing is reflected.
- **`FluidTabControl`, `FluidTabItem`** (`TKCode.Arc`; issue #60): scroll-linked tabs. Picking a tab scrolls smoothly to its section, and scrolling selects the tab of the section on the anchor line.
- **Advanced charts** (`TKCode.Arc.AdvancedCharts`): `Sunburst`, `SankeyFlow`, `FunnelChart`, `RadarChart` (issue #66: polygon grid, adjustable fill opacity), `RealtimeStream` and `RaceBarChart`. Docs and demos in English, 简体中文 and 繁體中文.
- **Layout panels** (`TKCode.Arc`, new Layout group): `WaterfallPanel` (cards of different heights flow into equal columns), `TilePanel` (start-screen tiles that span rows and columns and take the first free place) and `CyclicPanel` (a list that loops without a seam).
- **`TransferBox`**: move items between two lists, one by one, as a selection or all at once, with select all, search and the bound collections edited in place.
- **`NumberFilterBox`, `TextFilterBox`**: one filter condition each. The number box has a checkbox, an operator and a value with an optional tolerance; the text box has contains, starts with, ends with, equals, a regular expression and case sensitivity.
- **Gallery community section**: the home page and the READMEs show the QQ group's QR code and number, which can be copied.

### Changed

- **Performance across the library**: controls create parts that are not showing (focus rings, Info badge layers, select menus and more) on first use, so a form with many controls builds much less. Themes select on pseudo-classes instead of property selectors, labels painted every frame reuse a shaped `TextLayout`, tables keep shaped cell text, `TerminalView` caches rendered rows, and the motion engine, content swap, modal presence, rolling digits, palette and token lookups allocate less. These changes are meant to leave motion and appearance as they were.
- **Pictures**: `ArcImageHeader` reads a picture's size from its file header, so a picture much larger than its slot decodes straight to the slot's size.
- **`GanttTimeline`**: zooming 60 tasks allocates about 100 KB per frame instead of 1.8 MB, and rows, bars and arrows outside the view are not drawn.
- **Gallery startup in the browser**: audio and video modules load only on pages with a player, a visitor reading Chinese gets the font ahead of the first frame, API descriptions load per language when first shown, and the sidebar is built when a page first needs it.
- **Gallery**: new desktop icons, and the About page shows its preview badge only on preview builds.
- The `tkcode-arc-lib` template starts at version `0.1.0` instead of `0.1.0-preview.1`.

### Changed

- Depends on Avalonia 12.1.5 and StreamMark 0.1.2.

### Fixed

- **`ThemeSwitcher`** (issue #74): the new theme no longer flashes before the transition starts. The window's snapshot now covers it from the moment the theme begins to apply, in all four variants.
- **`Tooltip`**: a control passed as the tip is shown itself, not its type name.
- **`GanttTimeline`** (#72): the chart no longer covers the toolbar and footer in a 560 high block. Scroll bars on both axes stay in step with the chart, the today line runs under the bars, arrows route correctly over one-day gaps and to folded phases, and hover highlights the row, bar and arrows.
- **`SankeyFlow`**: the list of labels that particles avoid no longer grows while the overlay repaints alone.
- **Advanced chart labels**: `RaceBarChart` labels fade instead of overlapping when a bar is passed, `SankeyFlow` particles stay off text, `RadarChart` inner rings stay visible on a muted stage, and `Sunburst` legend shares always show one decimal.
- **`InstallSnippet`**: highlighting could hang forever when its continuation never ran on the dispatcher.
- **`InkFluid`**: the simulation is paced so the UI thread can go idle.
- **Templates** (#70): fixed layout problems in the generated `admin`, `devtool`, `workflow`, `ai-chat`, `projects`, `sidebar` and `header` apps, such as clipped text, misaligned table columns and stretched top bar buttons.
- **Gallery in the browser**: Chinese input methods can compose on macOS browsers, where letters used to land in the text box and end the composition. This was checked with simulated composition, not with a real macOS input method.
- **Video** (in this repository, not on NuGet yet): Windows playback no longer stops when nothing pulls frames, such as a minimized window, and `VideoSurface` reads Media Foundation textures the right way up. `Stop`, embedded text tracks and iOS and Android backends were added.
- **`TextReveal`, `InViewTitle`**: Chinese, Japanese and Korean text wraps between characters. A title without spaces was cut off at the edge of a narrow column.
- **`dotnet new install TKCode.Arc.Templates` failed for 0.4.0-preview.6**: the package was released with its template files moved but not the `template.json` that points at them, so it could not be installed (`MV012: Source ... does not exist`). Use this version or later.
- **Lucide icons**: 32 icons whose path starts with a move followed directly by a line (`UserCog`, `FileCog`, `ServerCog`, `Coins`, `Watch`, `ZapOff`, ...) threw "Invalid double value" when first shown; the generator read `16.53.923` as one number. A test now parses every icon's path.

### Known limitations

- `TKCode.Arc.Mobile` is previewed in a desktop phone frame and is not yet verified on Android or iOS devices.
- `TKCode.Arc.Video`, `.Video.Native` and `.Video.Browser` stay in the repository and are not published to NuGet, until Windows and real devices are verified.
- `PdfViewer`: documents without embedded Chinese, Japanese or Korean fonts depend on the machine's fonts, there is no touch drag selection, plain-text web addresses are links only with PDFium, and the Liberation fonts are not in the browser package.

## 0.4.0-preview.6 (2026-11-08)

Eight Pricing blocks, a `dotnet new` template package, SettingsGroup columns and a browser-native video presentation.

### Added

- **Blocks › Pricing** (`TKCode.Arc.Blocks`): `PlanComparison` (an Arc port: plan cards with a monthly or yearly switch that rolls every price, a highlighted plan and a feature matrix) and seven original designs that take Arc's Pro behaviour as a reference: `PricingCalculator` (plan cards priced by a seat slider and a billing switch, with a recommended badge that glides to the plan that fits), `UsagePricing` (drag seats and traffic and the plan name morphs while the estimate counts to the new total), `CartDrawer` (items fly into the cart, a rolling count and a side drawer with steppers, a free-shipping bar and checkout), `CheckoutSummary` (a promo code that turns into a chip, sliding discount and tax lines, rolling totals and a pay button that walks to paid), `LiveCheckout` (a subscription checkout whose summary recalculates live and unfolds into a receipt), `SeatManager` (an avatar row, a seat meter, a stepper with prorated charges, a confirm step and invites you can resend or revoke with undo) and `CreditTopUp` (a balance with a usage chart, preset packs, a custom amount slider, auto top-up and a new balance that rolls in like an odometer). Docs and demos in English, 简体中文 and 繁體中文.
- **Templates** (new package `TKCode.Arc.Templates`): `dotnet new install TKCode.Arc.Templates`, then `dotnet new tkcode-arc` with `--layout blank|sidebar`, `--mvvm none|toolkit` (view models with CommunityToolkit.Mvvm and compiled bindings), `--settings` (on by default: the appearance, the accent, the window placement and the folded sidebar come back on the next start), `--framework` and `--accent`. Item templates add a page (`tkcode-arc-page`, optionally with a view model), a window (`tkcode-arc-window`), a dialog with an awaitable result (`tkcode-arc-dialog`) and an Arc-style control with its token class and theme file (`tkcode-arc-control`). The Installation guide gains a “Start from a template” section.
- `SettingsGroup` lays rows out in a fixed or responsive number of columns (`Columns`, `MinColumnWidth`, `ColumnSpacing`, `RowSpacing`, attached `ColumnSpan`) and shares `LabelWidth`, `ContentAlignment` and `ContentSpacing` with its rows, which can override them. Defaults keep the single-column layout.
- `VideoPlayer.BrowserPresentation="Native"` shows the browser's own video element instead of the canvas: no copies, and every format the browser plays (HLS in Safari, for example). The control bar then sits below the picture and the captions are the browser's.
- `VideoPlayer` system full screen also works in the browser (Fullscreen API), and leaving full screen through the window manager or Escape leaves the player's full screen too.

### Fixed

- Video on Linux (GStreamer): events reach .NET in the order they happened, and a full event batch drops progress events instead of state, error or end events.
- Video (native backends): loading or disposing while a frame is read on another thread no longer frees the frame under the reader, and an error of the previous media keeps its message.

## 0.4.0-preview.5 (2026-11-08)

Fourteen new Special components: Surfaces, Audio and video, and Loaders; Gallery pages open faster.

### Added

- **Special components › Surfaces** (`TKCode.Arc.Special`): `SheetStack` (drill-down panels that rise over one another with depth, drag down to close and become stacked dialogs on wide screens), `WalletStack` (payment cards in brushed metal, guilloche black, frosted glass and color that fan, cycle with a flick and lift out into a balance and recent activity), `ControlCenter` (quick settings tiles that morph into their details, a focus-session dial and rubber-band volume and text-size meters), `HoloCard` (a card that tilts in perspective toward the pointer under a holographic foil, glitter and glare and turns over), `CardToArticle` (story cards that morph into a full article and shrink back when pulled down) and `LinkUnfurl` (a composer that turns a pasted address into a link, shows it loading and unrolls it into a preview card).
- **Special components › Audio and video** (`TKCode.Arc.Special`): `VoiceOrb` (a voice-mode sphere that breathes, ripples, swirls and pulses, with `VoiceTranscript` live captions and `VoiceControls` call controls), `NowPlaying` (a mini player bar that morphs into a full player with a waveform scrubber, plus `NowPlayingLevels`) and `VoiceRecorder` (record into a live waveform, review and scrub, then send the take as a voice bubble). Audio is simulated and wired through properties and events, so the package takes no audio dependency.
- **Special components › Loaders** (`TKCode.Arc.Special`): `StretchRefresh` (pull-to-refresh by mouse, touch or wheel), `MorphLoader` (four strokes that morph between dots, bars, a ring and a square and fold into a check or a cross), `SkeletonMorph` with `MorphBlock` (skeletons that stretch into the loaded content block by block), `BlackHole` (a delete transition that spirals items into a singularity and spins them back out on undo) and `ChargeSession` (a live charging card with a draggable charge limit and a tapering charge curve).
- `TokenTextEditor.TryGetTokenBounds` returns a token chip's bounds in another visual's coordinates.

### Fixed

- Gallery: a docs page builds its demos when it first comes into view and screenshots are decoded when seen, so pages with many demos open in about half the time; the sidebar and top bar do less work while navigating.
- Gallery in the browser: a logo asked for twice at once no longer shows as initials, and docs text and screenshots are fetched once per session.

## 0.4.0-preview.4 (2026-11-07)

Lucide icons are compiled into each app on demand: an app ships only the icons it uses.

### Changed

- **Lucide icons per app** (`TKCode.Arc.Icons.Lucide`): the package no longer carries the path data of all 2155 icons; its assembly drops from 655 KB to 67 KB (gzip: 130 KB to 31 KB), and an app adds about 100 to 300 bytes per icon it uses. A source generator shipped in the package finds the icons in C# (`LucideIconKind.Bell`) and XAML (`Kind="Bell"`, `{lucide:LucideGeometry Bell}`, `{x:Static lucide:LucideIconKind.Bell}`, style setters) and compiles only those into the project. Nothing changes for icons written like this.
- **Icons chosen at run time must be declared** (breaking): an icon that comes from a binding, from data or from XAML loaded at run time is declared in the project file with `<LucideIcon Include="Bell;arrow-right" />` (PascalCase or Lucide's own names), or every icon is compiled in with `<LucideIconsIncludeAll>true</LucideIconsIncludeAll>`. An icon that is not compiled in draws nothing and logs a warning naming the line to add; `LucideIconData.Get` returns an empty string for it. New: `LucideIconData.IsRegistered` and `TryGet`.

### Added

- **Video** (new packages `TKCode.Arc.Video`, `TKCode.Arc.Video.Native`, `TKCode.Arc.Video.Browser`, in the repository and not yet on NuGet; `UseArcVideo()`): `VideoPlayer` plays a video with Arc controls over the picture (seek bar with buffered range, chapters and hover time, volume, speed, captions menu, full screen, auto-hiding bar, keyboard shortcuts, screen-reader value texts) and draws WebVTT / SRT captions itself; `VideoSurface` shows the picture alone. Frames are drawn inside the composition tree, so controls, rounded corners and transforms work over the video; on macOS and Windows they arrive as GPU images without a copy. Decoding uses the system player (Media Foundation, AVFoundation, GStreamer; `ArcVideoNative.Use()`) or an HTML video element in the browser (`ArcVideoBrowser.UseAsync()`); no codecs ship with the app. Without a backend the player shows a test picture. Built-in text in en-US, zh-CN and zh-TW. New gallery group "Video".
- **Build warnings for Lucide icons**: `ARCL002` marks each place where XAML binds `LucideIcon.Kind` (attribute, property element or style setter) while the project declares no icons, since the generator cannot see which icons a binding shows; `ARCL001` reports a `<LucideIcon Include>` name that is not a Lucide icon. Declaring icons or setting `LucideIconsIncludeAll` ends `ARCL002`; `<NoWarn>ARCL002</NoWarn>` silences it.

## 0.4.0-preview.3 (2026-11-06)

GanttTimeline for planning projects, `Sidebar` rows built from your own data, and fixes for the markup extensions and the ArcWindow demos.

### Added

- **GanttTimeline** (Blocks › Projects): a project timeline of phases and tasks on a calendar. Drag a bar to move it or an end to resize it (snapping to whole days, with undo and reset), dependency arrows turn red when a task starts before one it depends on has ended, phases fold into one summary bar, `Zoom` switches between day, week and month, and a today line marks where the plan stands. Edits are reported through `TasksChanged`. Keyboard: arrows move between bars, Alt+arrows move a task, Alt+Shift+arrows change its end. Bars spring to their snapped day; reduced motion jumps instead.
- **Sidebar `ItemsSource`**: builds the rows from your own data (a permission list, a menu the server returns) and follows it when it changes. `LabelMember`, `KeyMember`, `IconMember`, `BadgeMember`, `IsEnabledMember` and `ChildrenMember` map the fields, `TrailingTemplate` draws extra content at the end of a row with your object as `DataContext`, and your object is kept in `SidebarItem.Tag`. `SidebarItem` subclasses in `ItemsSource` are used as they are.

### Fixed

- **Markup extensions**: the generated token and text extensions (`ArcDesignTokenResource` and the localized text extensions) return `object` from `ProvideValue`, so they resolve in every property type.
- **Gallery**: the ArcWindow demos clip their title bar preview inside the rounded border instead of on the border itself.

## 0.4.0-preview.2 (2026-11-06)

A Dock layout in the new package `TKCode.Arc.Dock`, `ArcWindow` with an Arc title bar, vertical `ResizablePanels`, lighter controls and fixes for popups inside popups and for the base theme (issues #35, #38, #39 and #40).

### Added

- **Dock layout** (new package `TKCode.Arc.Dock`, `UseArcDock()`; issue #35): an IDE-style layout of panes (`DockPane`) in tab groups, nested in horizontal and vertical splits whose dividers are `ResizablePanels`, around a central document area. Write the tree in XAML (`DockSplit`, `DockGroup`, `DockDocumentArea`) or build a `DockWorkspace` in code; the model tidies itself (emptied groups go, one-child splits collapse, same-direction splits merge). Panes move with `Move(pane, DockTarget)` or the tab menu (Close, Close others, Close all, Move to › New group left/right/above/below, Dock to › Left/Right/Top/Bottom), keep their content instance when they move, and close from the tab, the menu or the keyboard (`PaneClosing` can cancel). Tabs scroll and list themselves in an overflow menu when they do not fit; document tabs show a close button and a modified dot. Keyboard: arrows, Home and End between tabs, Ctrl/⌘+Shift+arrows to reorder, Delete and Ctrl+F4/⌘+W to close, Shift+F10 for the menu. `SaveLayout` and `LoadLayout` write and read the layout as JSON (`tkcode-arc-dock`, version 1, hand-written reader and writer, no reflection). Built-in text in en-US, zh-CN and zh-TW. New gallery group "Dock".
- **Dock layout: drag and drop, floating**: drag a tab along its strip to reorder it (the other tabs spring aside) or away from it to dock it: a ghost follows the pointer, a compass over the group under the pointer joins or splits it, a ring over the document area docks beside all documents, edge buttons dock along the whole layout, a line in a tab strip shows where the tab goes, and the preview glides between targets. Drag a strip's empty part to move the whole group; Escape cancels. `ShowDockIndicators="False"` docks by the pointer's place in a group without the compass. Panes float with `Float`, the tab menu (Float) or by dropping them outside the layout, and dock back with `Dock` (to where they were), the menu, a double click on the title bar or by dragging their window onto the compass. `FloatingMode`: `Auto` (owned windows in classic desktop apps, floating cards inside the layout elsewhere, such as the browser), `Window`, `Overlay`, `Disabled`. Floating windows follow `Workspace.Floats` both ways and come back with a saved layout, pulled onto a visible screen; closing one closes its panes that can close and docks the others. On Wayland, windows open where the system puts them and dock back from the menu. New `FloatActiveCommand`.
- **Dock layout: auto hide, item sources, pane switcher, maximize**: `AutoHide` (tab menu, Shift+Escape) moves a tool to a strip on the layout edge nearest its group; its strip button slides it out over the content as a card (as wide as it was docked, at most 70% of the layout, inner edge resizable), and a click outside, Escape or focus leaving slides it back; `Pin` (the card's pin, the menu, `Dock`) returns it to its group. Auto-hidden panes are saved with the layout and can be declared in XAML through `DockWorkspace.LeftHidden` / `RightHidden` / `TopHidden` / `BottomHidden`. `DocumentsSource` / `ToolsSource` with `DocumentTemplate` / `ToolTemplate` make one pane per item (`DataContext` = item, optional `IDockItem` for id and title, `DockPane.IdOf`): adding an item opens its pane, removing it closes it, closing a tab removes the item from a writable list, and saved layouts restore these panes by id. Ctrl+Tab opens a pane switcher in most-recently-used order (release Ctrl to switch). A double click on a tab strip's empty part (or Maximize in the menu) makes a group fill the layout until restored. New `AutoHideActiveCommand`, `ShowPaneSwitcherCommand`, `ToggleMaximizeCommand`.
- **ArcWindow** (Extras): a desktop window with an Arc title bar, like WPF's `WindowChrome` (issue #38). The client area extends into the decorations and a `TitleBar` is drawn at the top in the theme's colors, with `LeftContent`, `CenterContent` (centered on the whole bar while it fits) and `RightContent` for your own controls. Dragging the bar moves the window, a double click maximizes or restores it, and the edges resize it. On Windows the bar is the system caption (system menu, Aero Snap) and its maximize button opens Windows 11 Snap Layouts; on macOS the traffic lights stay. `CaptionButtons` (`Auto`, `Drawn`, `System`, `None`) picks who draws minimize, maximize and close, and the bar's `Height` sets the title bar height the window asks the system for. Caption button tooltips are localized (en-US, zh-CN, zh-TW).

### Changed

- **ResizablePanels**: `Orientation` (`Horizontal`, the default, or `Vertical`), `Gap` (the space between panes, 1 by default) and panes added or removed at run time, which keep the sizes of the panes that stay (the others give up room in proportion). New `Vertical` example. The Dock layout uses it for its splits.
- **Controls**: rarely used template parts are built when first needed: the keyboard focus ring (Button, Checkbox, Switch, TabItem, Select and others), the Tabs scroll buttons and the Slider value bubbles. Button states map to pseudo-classes. A list of 500 buttons allocates 52.7 MB instead of 61.7 MB and keeps 35.5 MB instead of 41.7 MB. Text fields, selects, sliders and toggles get small motion and token updates.
- **Gallery (desktop)**: the gallery window is an `ArcWindow`; its own title bar class is gone.

### Fixed

- **Popups**: a `Select`, tooltip or other popup opened inside an `ArcPopup` dialog (a native popup window) no longer throws "Unable to create IPopupImpl and no overlay layer is found"; it opens as a native popup window (issue #40).
- **Base theme**: an application `ControlTheme` for one built-in type (for example `PopupRoot`) no longer turns off the whole base theme; only the types the app styles itself are skipped (issue #39).
- **Gallery (WebAssembly)**: switching pages no longer freezes the site; the WebAssembly host is published without ahead-of-time compilation by default (`-p:ArcAot=true` turns it on).

## 0.4.0-preview.1 (2026-11-03)

PropertyGrid for editing the properties of objects, multiline Table cells, Select and ColorPicker sizes, loading packages into a running app and a fix for DataGrid exports in the browser (issues #30, #34, #36 and #37).

### Added

- **PropertyGrid** (Extras): edits the properties of one or more objects in rows of label and editor, like the properties palette of a CAD or modeling tool (issue #30). Mark a class `[PropertyGridModel]` and the Foundation generator registers its properties with typed delegates at compile time (no reflection; AOT and trimming safe), reading `[Category]`, `[DisplayName]`, `[Description]`, `[ReadOnly]`, `[Browsable]` and the new `[PropertyGridOptions]`. Other types are registered in code with `PropertyGridTypes.Register<T>`, and Avalonia objects are described by their registered properties. Built-in editors are Arc's small fields (`Input`, `NumberField`, `Switch`, `Select`, `ColorPicker`, `DatePicker`); `Editors` adds custom ones by key, property name or type. Rows group by category, filter by search, show the selected row's description, expand nested values (structs are written back to their owner) and lists (with add and remove buttons), follow `INotifyPropertyChanged`, and edit several objects at once (`SelectedObjects`, with mixed values). Rows are `PropertyGridItem` controls with pseudo-classes for styling. New generator diagnostics ARCF030–ARCF032.
- **Table**: multiline cells (issue #37). `DataTableColumn.TextWrapping` (default `NoWrap`, one line with an ellipsis) and `MaxLines` let a column show line breaks and wrap long text; each row is as tall as its tallest wrapped cell, with 52 px (64 px in the compact layout) as the minimum. `CellTemplate` columns with `TextWrapping="Wrap"` grow the row to the template. Tables without a wrapping column keep the uniform row height and cost nothing extra; with one, wrapped text is measured only when data, font or column width changes. New `Multiline cells` example.
- **Select** and **ColorPicker**: `Size` (`Small`, `Medium`, `Large` for Select; `Small` and `Medium` for ColorPicker), so they line up with small text fields. The default stays Medium.
- **Foundation**: `ArcRuntime.UsePackages(arc => ...)` enables packages in a running application, for example the package of an assembly that a browser app downloads when a page first needs it (issue #34). The new packages are set up as at startup: their token identities, control themes, language catalogs, presets and commit callbacks are registered, and the applied theme is published again with their tokens, theme scopes included. Packages that are already enabled are skipped, and a conflict or a missing translation throws before anything changes.

### Changed

- **Gallery (WebAssembly)**: the Special components (`TKCode.Arc.Special`) are downloaded when the first Special page opens instead of at startup: the home page downloads 1.2 MB less (brotli), 22.2 MB before (issue #34). The gallery also stops running the static constructor of every documented control at startup: the API tables look up their types and properties only when a page shows them.

### Fixed

- **DataGrid**: exporting to xlsx or CSV in the browser no longer ends with an empty file and "export failed" (issue #36). The browser's save-file stream accepts only asynchronous writes, so the export is built in memory and then written with `WriteAsync`.

## 0.3.2-preview.2 (2026-10-30)

Nested submenus for the menus, row templates for TreeView, bindable inline options and a fix for building on Windows (issues #28, #29, #31 and #32).

### Added

- **TreeView**: `ItemTemplate` lays out the label area of each row with your own content, such as a name with its type, a status dot or a tooltip, while the tree keeps drawing the row, its fills, indent, chevron and icon and stays virtualized (issue #28). `DisabledSelector` and `TreeViewItem.IsDisabled` show nodes that cannot be selected; keyboard focus still reaches them, so a disabled folder still opens. `RowHeight` sets the height of every row, for example for two-line content.
- **Menus**: nested submenus for `DropdownMenu`, `ContextMenu` and any `MenuSurface` (issue #29). Nest `MenuEntry` elements inside a row (`MenuEntry.Items`, or `MenuEntry.ItemsSource`), or set `ChildrenSelector` for `ItemsSource` data. A row with a submenu shows a chevron and opens the submenu beside the menu on a click, ArrowRight, Enter or Space, or after the pointer rests on it for 100 ms; the pointer can cross other rows on its way into it. ArrowLeft or Escape close one level, Tab closes them all, and choosing a row at any level closes the whole menu and raises `ItemClicked` once. Submenus open on the left when there is no room on the right and keep that direction at deeper levels. New members: `MenuEntry.Items`, `MenuEntry.ItemsSource`, `MenuEntry.HasSubmenu`, the `:submenu-open` pseudo-class, and `ChildrenSelector` on `MenuSurface`, `DropdownMenu` and `ContextMenu`.
- **Core**: `SubmenuSafeZone` (`TKCode.Arc.Primitives`), the pointer path toward an open submenu, shared by the menus and `ModelMenu`.

### Changed

- **Breaking: inline option types are bindable.** `SegmentedOption`, `RadioOption`, `RadioCardOption`, `BillingToggleOption`, `FilterField`, `FilterOption`, `ReactionOption`, `SliderMark`, `GaugeThreshold`, `ActionSwapState`, `Announcement`, `ChatParticipant` and `HoverCardStat` now derive from `AvaloniaObject`, and their properties are styled properties. Options written inline in XAML take `{Binding ...}` and `{DynamicResource ...}` (for example a localized label), and the control that shows them follows later changes (issue #32). Constructors, object initializers and property names are unchanged, but code compiled against the old types must be rebuilt, and these objects must be created and changed on the UI thread. `FilterChip` stays an immutable value type.
- `BillingToggle.DefaultOptions` returns new options on each read, so toggles no longer share them.
- **Menus**: `MenuSurface.ItemClicked` is raised on the outermost surface for rows of every submenu level, so `DropdownMenu.ItemClicked` and `ContextMenu.ItemClicked` report nested rows too.

### Fixed

- **Build on Windows**: projects under `src/` count as libraries again on Windows, so `dotnet pack` produces packages and the XML documentation (the gallery's API tables) is written; generated sources left on disk (`GeneratedFiles/`) are never compiled a second time, and each target framework writes its own `GeneratedFiles/<tfm>` folder (issue #31). CI also builds on Windows.
- **Corners preset**: the analytics segment switches, KPI drilldown, metrics dashboard, small multiples, team members, source citations and gravity well take their radii from the radius tokens, so `t.Corners(...)` squares or scales them like the rest.
- **Usage forecast**: with motion off the chart no longer keeps a frame loop running after a change.

## 0.3.2-preview.1 (2026-10-28)

Arc no longer depends on AtomUI. Every package now depends only on Avalonia and on the new MIT package `TKCode.Arc.Foundation`, so the whole dependency chain is under permissive licenses and closed-source applications can publish Arc as a single file or with NativeAOT (issue #25). The application entry point and the theme API change; the controls, their properties and the XAML (`{arc:ArcDesignTokenResource ...}`, `{arc:XxxTokenResource ...}`) do not. See *Migrating from 0.3.1 to 0.3.2* below.

### Added

- **Foundation** (new package `TKCode.Arc.Foundation`): the theme manager (`ArcThemeManager`, `ArcTheme`, `ArcThemeState`, `ArcThemeBuilder`), theme presets (`ArcThemePreset`), local themes (`ArcThemeScope`), package registration (`AppBuilder.UseArc(...)`, `ArcBuilder`), languages (`ArcLanguage`, `ArcLanguageManager`) and a source generator for tokens, theme files and language catalogs. No reflection; trimming and NativeAOT safe. A control's theme loads the first time a control of that type is used.
- **ArcImage** and `ImageSource` (Core): background image loading (http, `avares://`, files, `data:`, bitmaps) with a shared cache, on desktop and in the browser.
- **ArcOverlayHost** (Core): a panel with its own overlay layer, so dialogs, drawers and sheets opened inside it stay within it.
- **Base theme** (Core): Arc's own themes for the Avalonia controls its templates use (`ScrollViewer`, `ScrollBar`, `ItemsControl`, `PathIcon`, `TextSelectionHandle` and the popup hosts). It steps aside when the application uses `FluentTheme` or `SimpleTheme`.
- **Scroll bars** look like `ScrollArea`: thin, shown while the pointer is over the view or while it scrolls, hidden at rest. `ScrollViewer.AllowAutoHide="False"` keeps them visible.
- **Corners theme**: `UseArcCorners()` and `t.Corners(style)`; ready-made `ArcCornerPresets.Square` and `ArcCornerPresets.Half`.
- **Menus**: long menus scroll inside `MaxDropDownHeight`.
- **Gallery**: the desktop window draws its own title bar (logo, title, pin on top; window buttons on Windows and Linux).

### Changed

- **Breaking: entry point.** `AppBuilder.UseAtomUI(b => b.UseDesktopControls().UseArc())` is now `AppBuilder.UseArc(arc => arc.UseArcControls())`. The `Application` class no longer needs to be `partial`.
- **Breaking: theme API.** `ThemeConfigBuilder`, `ThemeAlgorithm`, `IThemeManager.ApplyThemeAsync` and `WithArc(...)` are replaced by `ArcTheme.Apply(t => ...)`, `ArcThemeManager.Apply` / `ApplyAsync` and `WithTheme(...)` in `UseArc`.
- **Breaking: Pixel and Corners** are theme presets: `t.Pixel()` and `t.Corners(style)`. `ArcPixelTheme`, `ArcPixelScope`, `WithArcCorners` and `ArcCornerScope` are removed; a preset skips the packages the application has not registered.
- **Breaking: languages** move to `TKCode.Arc.Localization` (`ArcLanguage`, `ArcLanguageManager`); `UseLanguages` is on `ArcBuilder`.
- **Breaking: images and popups.** `AsyncImage` is replaced by `ArcImage` (`IsLoaded` is now `IsImageLoaded`). `ArcPopup` derives from Avalonia's `Popup`; `OpenMotion` and `CloseMotion` are `ArcPopupMotion`, `AdjustPlacementAnchor` lost its `ref flipX, ref flipY` parameters, and `IsOpen` stays true until the exit motion finishes. `ArcPopupFrame` replaces `BaseMotionActor`, and `ArcOverlayHost` replaces `ScopeAwareOverlayLayerPanel`.
- **Breaking: mobile token identities** are `MobileButton`, `MobileCheckbox`, `MobileDialog`, `MobileSwitch` and `MobileToast`, so they no longer share names with the desktop controls.
- Arc no longer shares its theme with AtomUI controls; applications that mix the two stay on 0.3.1-preview.6.
- **Performance**: `Button` builds its loading spinner the first time it loads; `Select` values and field messages shape their text only when needed.

### Fixed

- **ToastStack**: a toast dismissed while the stack resumes its timers no longer breaks the resume.
- **DataGrid**: the search box of the filter list is drawn again (it had no template).
- **PasswordField**: long strength labels no longer overlap the strength bar (#23).
- **Gallery**: the text box of the env variables event log is drawn again (it had no template).
- **Popups**: menus, selects and popovers draw their whole shadow again; the popup host clipped it, so their corners looked square.
- **Gallery**: the swipe actions inbox demo has its header, a live count and avatars, like Arc's.

### Migrating from 0.3.1 to 0.3.2

1. Remove every `AtomUI.*` package reference and `using AtomUI...;` line; Arc brings in what it needs.
2. Replace `UseAtomUI(...)` with `UseArc(...)` and rename `UseArc()` (the controls) to `UseArcControls()`. The other package calls keep their names and move into the `UseArc` callback.
3. Replace theme requests with `ArcTheme.Apply`. A change names only what changes; the rest of the state stays.
4. The `App` class may drop its `partial` keyword; nothing generates code into it any more.
5. With the .NET 11 SDK and `PublishAot`, set `<UseOptimizedPublish>false</UseOptimizedPublish>` in the application project.

```csharp
// 0.3.1
AppBuilder.Configure<App>()
          .UsePlatformDetect()
          .UseAtomUI(builder =>
          {
              builder.UseDesktopControls();
              builder.UseArc();
              builder.UseArcBlocks();
              builder.UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.ZhCN]);
          });

// 0.3.2
AppBuilder.Configure<App>()
          .UsePlatformDetect()
          .UseArc(arc => arc
              .UseArcControls()
              .UseArcBlocks()
              .UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.ZhCN])
              .WithTheme(t => t.Appearance(ArcAppearance.System)));
```

```csharp
// 0.3.1
var builder = new ThemeConfigBuilder()
    .WithAlgorithms(ThemeAlgorithm.Default, ThemeAlgorithm.Dark)
    .WithArc(arc => arc.Accent(ArcAccentPreset.Blue).MotionMode(ArcMotionLevel.Reduced));
await manager.ApplyThemeAsync(new ThemeRequest(IThemeManager.DEFAULT_THEME_ID, builder.Build(),
                                               ThemeTransitionReason.UserRequest));

// 0.3.2
ArcTheme.Apply(t => t
    .Appearance(ArcAppearance.Dark)
    .Accent(ArcAccentPreset.Blue)
    .MotionLevel(ArcMotionLevel.Reduced));
```

| 0.3.1 (AtomUI) | 0.3.2 |
|---|---|
| `AppBuilder.UseAtomUI(b => ...)`, `UseDesktopControls()` | `AppBuilder.UseArc(arc => ...)` |
| `UseArc()` (the controls) | `UseArcControls()` |
| `UseArcCore`, `UseArcBlocks`, `UseArcAdvancedCharts`, `UseArcSpecial`, `UseArcWorkflow`, `UseArcMobile`, `UseArcPixelTheme`, `UseArcGallery` on `IAtomUIBuilder` | The same names on `ArcBuilder`; new `UseArcCorners()` |
| `builder.UseLanguages(...)` | `arc.UseLanguages(...)`, same arguments |
| `partial class App`, `ApplicationStartup.Attach` | Not needed |
| `ThemeConfigBuilder`, `WithAlgorithms(ThemeAlgorithm.Dark)` | `t.Appearance(ArcAppearance.Dark)` (or `Light`, `System`) |
| `IThemeManager.ApplyThemeAsync(new ThemeRequest(...))` | `ArcTheme.Apply(t => ...)`, `ArcThemeManager.Current.Apply` / `ApplyAsync` (await it; never block on it on the UI thread) |
| `WithArc(a => a.Accent(preset or color))` | `t.Accent(preset or color)` |
| `WithArc(a => a.Token(name, value))` | `t.Token(name, value)` |
| `WithArc(a => a.ControlToken(catalog, control, name, value))` | `t.Token(identity, name, value)` |
| `WithArc(a => a.MotionMode(level))` | `t.MotionLevel(level)` |
| `WithArcCorners(style, scope)`, `arc.Corners(style, scope)`, `ArcCornerScope` | `t.Corners(style)`, `ArcCornerPresets` |
| `ArcPixelTheme.CreateRequest(...)`, `WithArcPixel(...)`, `ArcPixelScope` | `t.Pixel()`, `ArcPixelPresets`; back to Arc with `t.RemovePreset(ArcPixelPresets.Slot)` |
| `using AtomUI.Localization;` | `using TKCode.Arc.Localization;` |
| `Application.Current.GetLanguageManager()`, `ILanguageManager` | `ArcLanguageManager.Current` |
| `GetLocalizer().Get(kind)`, `Format(kind, args)` | `XxxLangResources.Get(kind)`, `XxxLangResources.Format(kind, args)` |
| `LanguageChanged`, `ChangeLanguage(tag)` | `Changed`, `Set(tag)` (or `ArcLanguage.Changed`, `ArcLanguage.Set`) |
| `FormattingCulture`, `CurrentLanguage` | `ArcLanguage.Culture`, `ArcLanguage.Current` |
| Mobile token overrides by catalog | Identities `MobileButton`, `MobileCheckbox`, `MobileDialog`, `MobileSwitch`, `MobileToast` |
| `AtomUI.Controls.ImageSource`, `AsyncImage`, `IsLoaded` | `TKCode.Arc.ImageSource`, `ArcImage`, `IsImageLoaded` |
| `ArcPopup` on AtomUI's `Popup`, `BaseMotionActor` | `ArcPopup` on Avalonia's `Popup`, `ArcPopupFrame`; `OpenMotion` / `CloseMotion` are `ArcPopupMotion` |
| `AdjustPlacementAnchor(placement, ref flipX, ref flipY)` | `AdjustPlacementAnchor(placement)` |
| `ScopeAwareOverlayLayerPanel` | `ArcOverlayHost` |
| AtomUI's themes for `ScrollViewer`, `ScrollBar`, `ItemsControl` and the popup hosts | Arc's base theme; scroll bars hide at rest (`ScrollViewer.AllowAutoHide="False"` keeps them) |

- **Windows and overlays.** Without AtomUI's window theme, a plain Avalonia `Window` has no overlay layer unless its template has a `VisualLayerManager` with `EnableOverlayLayer="True"`. `ThemeSwitcher` needs one for its transition; without it, it switches directly.
- **AtomUI controls.** An application that also uses AtomUI controls no longer gets one shared theme for both. Stay on 0.3.1-preview.6 until those screens are moved to Arc.

## 0.3.1-preview.6 (2026-10-28)

### Added

- **Cascader** (Extras): pick one node of a hierarchy level by level, such as province, city and district. The field, menu, gliding highlight and clear button match `Select`; a parent opens its children in a column to the right and the menu width springs to its new size. Data is read through delegates (`ChildrenSelector`, `TextSelector`, `ValueSelector`), so nothing is reflected. `SelectedItem`, `SelectedValue` and `SelectedPath` stay in step, and a value written before the data arrives is kept and resolved when it does. Options: `LeafOnly`, `ExpandTrigger`, `ShowFullPath`, `PathSeparator`, `IsClearable`, `IsReadOnly`; full keyboard support.

## 0.3.1-preview.5 (2026-10-28)

### Added

- **Audio** (new packages `TKCode.Arc.Audio`, `TKCode.Arc.Audio.Native` and `TKCode.Arc.Audio.Browser`): the `IAudioPlayer` abstraction behind the media blocks, silent by default, with desktop playback through miniaudio (`ArcAudioNative.Use()`) and WebAssembly playback through an HTML audio element (`ArcAudioBrowser.UseAsync()`).
- **Blocks**: `MediaPlayer` (cover art, playlist, seek bar, previous and next, volume with mute) and `FileUpload` (drop zone, file list, progress, validation).
- **Special**: a Cursor group with the `DotGrid`, `GravityWell` and `InkFluid` pointer effects.
- **Gallery**: the Northstar dashboard demo at `/demo`, a copy of uiarc.dev/demo with eleven pages and a sign-in page; open it from "Live demo" on the home page or "Demo" in the top menu.

### Fixed

- **ArcContentSwap**: showing a control again after it was swapped out no longer throws (switching the Webhooks inspector between Payload and Headers crashed the app).
- **Charts**: the axis tick next to the average line stays hidden, so the average label no longer overlaps it.
- **Webhooks**: Payload and Headers each open at their first line.

## 0.3.1-preview.4 (2026-10-27)

### Added

- **Terminal** (new package `TKCode.Arc.Terminal`, net10.0 and net11.0): the `TerminalView` control and a managed facade over libghostty-vt (VT parsing, screen state, selection, input encoding). The native library ships under `runtimes/<rid>/native` for Windows, macOS and Linux.

## 0.3.1-preview.3 (2026-10-27)

### Added

- **Blocks**: about 25 new blocks in Analytics, Developer, People, Finance and LineCharts (API keys, webhooks, integrations, env variables, team and roles, metric explorer, MRR waterfall, cohort retention, choropleth, market terminal and more), with Gallery pages, demos and tests.
- **RichTextEditor** and **ActionSwap** controls.
- **Mobile**: `Dialog`, `Toast`, `ActionSheet`, `Toolbar`, `PullToRefresh`, `Radio` and `IconButton`, keyboard avoidance and Arc motion.
- **Gallery**: the Desktop app checks for updates and sets the macOS Dock icon; the Browser host loads map data over HTTP.

### Changed

- **Table**, **Editors**, **Selects** and **Toggles** are reworked.

### Fixed

- **TimePicker**, **FilterMenu**: the empty area of a row ignores pointer input (#20); **Combobox**: clearing no longer opens the list.
- **Password**: the show/hide choice stays consistent with the input state (#21).
- **Gallery**: a duplicated IME commit in the sidebar search box on Windows.

## 0.3.1-preview.2 (2026-10-26)

### Added

- **Corners theme**: the new `TKCode.Arc.Themes.Corners` package (`WithArcCorners(style, scope)`): square or scaled corners for every Arc control through token overrides only; colors, borders, shadows and motion are unchanged.
- **Mobile**: `ListGroup` / `ListItem`, `Sheet`, `TextField` and `Searchbar`, a large-title `Navbar` and more `Button` variants, with Gallery pages and demos for list groups, navigation stacks and sheets.
- **Core**: more design tokens and `ArcTokens` helpers for binding corner radii.

### Changed

- **Pixel theme**: radii and theme resources are regenerated from the shared corner table.
- **Blocks**: `WeekCalendar` draws its edges with the new edge tokens.

### Fixed

- **Stepper**: the glow of the current step is no longer clipped (#19).

## 0.3.1-preview.1 (2026-10-26)

### Added

- **Mobile**: the new `TKCode.Arc.Mobile` package (`UseArcMobile()`) with the first touch-first controls: `Button` (press state, 44 x 44 touch target), `Switch`, `Page` (header, content and footer inside the safe area), `Navbar` and `Tabbar`. It depends on `TKCode.Arc.Core` only and has its own namespace. It has not been verified on Android or iOS devices yet, and it still pulls `Avalonia.Desktop` and `AtomUI.Desktop.Controls` in through `TKCode.Arc.Core`.
- **Gallery › Mobile**: a Mobile section with a phone-frame preview (iPhone 15, Pixel, small phone, tablet, portrait and landscape, status bar, simulated safe area, soft-keyboard placeholder). It is a desktop simulation, not a device.
- **Pixel theme**: the new `TKCode.Arc.Themes.Pixel` package (`UseArcPixelTheme()`): square corners, hard shadows and a limited palette in light and dark, with the Silkscreen and VT323 pixel fonts (SIL OFL) in `TKCode.Arc.Fonts` (`WithArcPixelFonts()`). The Gallery's Appearance panel has a Style switch, Arc or Pixel.
- **Tables › TreeTable**: a table with nested rows, tri-state selection, hierarchy-preserving sort, lazy-loaded children and treegrid keyboard navigation. The Gallery marks new components with a New badge for 60 days.
- **Core**: design tokens for border widths and corner radii (`EdgeThickness`, `FocusEdgeThickness`, `RadiusStep*`, `EdgeThickness*`) so a theme can change them; every default equals the value it replaces.

### Changed

- **Gallery** (web): the WebAssembly host is published without ahead-of-time compilation again, because the compiled build crashed at startup. Its icon URLs are versioned so browsers drop the old favicon.

### Fixed

- **Carousel**: a slide whose timer had already run out no longer advances the rotation again without yielding; it starts a fresh interval.

## 0.3.0-preview.5 (2026-10-24)

### Added

- **Workflow canvas**: the new `TKCode.Arc.Workflow` package (`UseArcWorkflow()`): `WorkflowCanvas` shows a graph of steps and connections and plays its runs, with pan and zoom, editing, connections, undo and redo, copy and paste, node templates, a minimap and layout of 500 steps in about 2 ms. Also `WorkflowNodeCard` and `WorkflowZoomControls`.
- **Blocks › Auth**: `SignIn`, `SignupForm`, `LoginSplit`, `LoginCentered`, `LoginImmersive`, `OtpInput`, `OnboardingIllustration` and `MultiStepForm`.
- **Core**: `PanZoomTransform`, `WheelRouter` and `LayeredGraphLayout`.

### Changed

- **Gallery** (web): the site is compiled ahead of time to WebAssembly, which smooths animations on slow CPUs; the first visit downloads more.

### Fixed

- **Memory**: many controls (`TreeView`, `ChatThread`, `Markdown`, the charts, `DataGrid`, the AI, Projects and Special blocks and more) listened to the data they show for their whole life and kept their page in memory. They now listen only while in a visual tree. `SiteFooter`, `SemanticZoom`, `AgentStatus` and the Gallery pages no longer leak either.
- **Menus**: a closed sheet no longer leaves its scrim over the window.
- **ChatThread**: the reaction picker no longer writes debug lines to the console.
- **Accordion** and **ExpandableCard**: cheaper dividers while opening, with an unchanged look.
- **Markdown** and the AI answers use StreamMark `0.1.0`.

## 0.3.0-preview.4 (2026-10-24)

### Added

- **Special components › AI**: five agent UI components in `TKCode.Arc.Special`: `AgentStatus` (a live status pill that
  opens into the recent steps), `ToolCall` and `ToolCallGroup` (tool call rows with input and output, approval and
  retry), `AgentPlan` (an editable draft plan that becomes a live checklist), `AgentTimeline` (a replay of a multi-agent
  run on one time axis) and `ContextWindow` (a 200-cell token budget grid with a compaction threshold).
- **Blocks › Headers and footers**: `SiteHeader`, `SiteFooter`, `CtaSection` and `NewsletterSignup`, ported from Arc's
  free blocks.
- **Blocks › AI**: the model arena (`ModelArena`, a blind test of two models with streamed answers, a vote and
  standings) and document extraction (`DocumentExtraction`, a document beside a form that fills in as the model reads,
  with links from each value to its source text). All nine AI blocks are now available.
- **AnnouncementBar**: `DismissalDuration` lets a remembered dismissal expire.

### Changed

- **Gallery**: the language has its own menu in the top bar, starts from the system language and is remembered. The
  home page has a Friends section, and a docs page shows a placeholder while it loads.

### Fixed

- **Combobox** (#9): a focused field no longer draws a dark ring; only its border turns `BorderStrong`, as in Arc.
- **Gallery** (#8, #10): the examples no longer cut off the left side of the inline edit frame and of focus rings.
- **Gallery** (#11): a NativeAOT publish of the desktop gallery loads its docs pages and screenshots again.

## 0.3.0-preview.3 (2026-10-23)

### Fixed

- **Select**: the option highlight was square; it now takes the option corner radius of the theme (14).
- **Select**: with the Full motion level the menu faded out after a pick, over the text below the field. It now closes at
  once, as documented; `ArcPopup` has a new `IsExitInstant` for this. Reduced still fades out.
- **Combobox, MorphSelect**: clicking the input on macOS could end the app with an `NSInvalidArgumentException`. The
  accessibility live region no longer receives an empty text.

## 0.3.0-preview.2 (2026-10-23)

### Added

- **Special components**: five animated AI explainers in the new package `TKCode.Arc.Special` (`UseArcSpecial()`):
  `AgentLoop`, `MixtureOfExperts`, `SpeculativeDecoding`, `PromptCache` and `ReasoningTree`, built on the shared
  `Explainer` base. Every number is computed from the data.
- **Blocks**: five Projects blocks (`WeekCalendar`, `AvailabilityPicker`, `ProjectBoard`, `ReleaseReadiness`,
  `KanbanBoard`), six Showpieces (`ActivityTerrain`, `RevenueGlobe`, `CustomerGalaxy`, `SemanticZoom`, `LayoutMorph`,
  `ExplodedView`) and the first AI blocks (Model picker, Agent memory, AI composer, AI chat, AI answer, plus the side
  panel and prompt studio).
- **Core**: `ArcSurface.Elevation` (dialogs, drawers, popovers and menus content knows it sits on a raised surface),
  `RollingDigitsFalloff.None`, new springs, `ArcContentSwap` modes, `ArcRing`, `WordDiff`, `WordPacer`,
  `DecoratedTextBlock` and 23 more Lucide glyphs.
- **Button**: a ghost button on a raised surface now has a visible hover and press fill.
- **Special inputs**: `TokenTextEditor`, a multi-line editor whose tokens act as single units; `MentionInput` is built
  on it.
- **Gallery**: the docs site serves `llms.txt`, `llms-full.txt`, every page as Markdown and an agent skill for AI
  assistants.

### Changed

- **Breaking, repository move**: the repository is now `AIDotNet/TKCode.Arc` and the XAML namespace follows it. Change
  `xmlns:arc="https://github.com/AtomUICommunity/TKCode.Arc"` to `xmlns:arc="https://github.com/AIDotNet/TKCode.Arc"`
  (and the Lucide namespace likewise).
- **Sidebar**: `ResizeMode` now defaults to `Overlay`; set `ResizeMode="Push"` for the previous behavior.
- **Performance**: the motion scheduler advances each driver once per frame, hidden loops cost nothing, cached blur
  effects and text layouts, and a much cheaper ActivityTerrain and LayoutMorph.
- **Gallery**: the WebAssembly site downloads about 1.5 MB less before its first frame.

### Fixed

- **Tabs**, **PageHeader**, **Breadcrumb**, **ArcContentSwap**, **DataGrid**: templates are no longer built with a
  `null` data context.
- **Core**: a content swap that left the window mid-change no longer comes back half transparent; anchored popups draw
  their shadow with rounded corners again.
- **Sidebar**: content no longer keeps the first-frame width after the sidebar opens from the rail.
- **Motion**: fading a fill from or out to `Transparent` no longer flashes a gray (`ArcBrushTransition` mixes with
  premultiplied alpha).
- **TagInput**, **Textarea**, **TimePicker**: the heavy focus ring is gone; `FieldFrameToken` `FocusRing*` values are
  removed.

The full list is in `CHANGELOG.md` in the repository.

## 0.3.0-preview.1 (2026-10-22)

### Added

- **Core**: `ArcZoom.Scale`, an inherited attached property for apps that scale their window content. Anchored popups
  (menus, selects, tooltips, hover cards, popovers) draw in the window's overlay layer, outside the scaled container, so
  they could not follow the zoom; they now lay out at the inherited scale. `ArcPopup.Surface` returns the surface that
  was assigned to `Child` (the popup now hosts it in a scaling element, so `Child` itself is that element).
- **ExpandableContent**: the ExpandableText clamp, toggle and motion around any content, such as selectable text, a
  read-only editor or rendered Markdown. The clamp ends on a line of the content's first visible text (`TextBlock`,
  `SelectableTextBlock`, or a control that implements the new `IExpandableLineSource`); other content clamps at
  `Lines × LineHeight`. `ExpandableText` and `ExpandableContent` share the new `ExpandableClamp` base class.
- **ExpandableText**, **ExpandableContent**: `IsFadeEnabled` turns off the fade over the last line.

### Changed

- AtomUI is pinned to 6.2.8; 0.2.0-preview.1 was built on 6.2.7.
- **ExpandableText**: while collapsed, the text is laid out only to the line after the clamp, and in full when it opens.
  A 600-line text measured about 1ms collapsed instead of about 135ms. Text with inline controls is still laid out in
  full, so a link below the clamp can take focus. The clamp now ends on the text's own line boundaries instead of
  `Lines × LineHeight`.
- **ExpandableText**: `Lines`, `IsExpanded`, `MoreLabel`, `LessLabel`, `LineHeight`, `IsOverflowing` and
  `ExpandedChanged` are now declared on the new `ExpandableClamp` base class. Code that uses them through
  `ExpandableText` is unchanged.

### Fixed

- **ExpandableText**: a change of `IsExpanded` that arrives with a new data context, for example in a recycled item
  template, no longer animates or scrolls the page.
- **Switch**, **Checkbox**: a value that arrives with a new data context, for example when a detail view is reused for
  the next item, shows at once; the thumb no longer slides and stretches, and the check mark no longer draws in, as if
  the user had clicked.
- **Progress**: a `Value` change that leaves the whole percentage unchanged no longer restarts the spring or updates the
  readout and the accessibility status. A download that reports hundreds of times a second now costs one update per
  percent.
- **SegmentedControl** and the other gliding-indicator toggles: a hidden control no longer places its indicator on
  every layout pass of the window; it is placed when the control is shown again.
- **GlidingIndicator**: the outline pen is kept between frames instead of being created on every render.
- TreeView and JsonViewer: a second change to the rows before the next layout pass, while rows from the first change were
  still closing, threw `IndexOutOfRangeException` in `RowTop`. The panel now refreshes its row geometry as soon as the
  rows change.

## 0.2.0-preview.1 (2026-10-21)

### Added

- **Targets**: the libraries also build for `net8.0`, next to `net10.0` and `net11.0`. The net8.0 build needs StreamMark
  `0.1.0-alpha.25`, which adds net8.0 to its packages.
- **Markdown** (`TKCode.Arc`): an outline and find. `GetOutline`, `ScrollToPoint`, `ScrollToAnchor`, `Find` and
  `GetSelectedText`, with the `IsDocumentReady`, `MatchCount`, `CurrentMatchIndex` and `HasSelection` properties and the
  `DocumentReady` and `SearchChanged` events. A host can build an outline sidebar, a find bar and a copy action around the
  document.
- **RichTextEditor** (`TKCode.Arc`): `TrySetMarkdown` imports Markdown and returns a `RichTextImportReport` that lists what
  the editor could not keep (`RichTextImportIssueKind`: heading depth, fence info strings, tilde fences, tables and so on).
- **DataGrid** (`TKCode.Arc.AdvancedCharts`, in the repository, not on NuGet yet): cell renderers (badge, progress, link,
  icon text, checkbox, actions), validation rules (required, range, max length, pattern), conditional format rules, a
  `CellInvoked` event, a context menu event, CSV export options, and filter and layout state.
- **Blocks** (`TKCode.Arc.Blocks`, in the repository, not on NuGet yet): the command palette dialog; search results with
  value and date filters, details and actions; sidebar collapse and resize modes; the reworked notification center.

### Changed

- AtomUI is pinned to 6.2.7; 0.1.1-preview.1 was built on 6.2.6. The AtomUI dependency moves with the Arc version.
- DataGrid CSV export neutralizes spreadsheet formulas by default (`NeutralizeCsvFormulas`), and a paste larger than
  `MaxPasteCells` (1,000,000 cells by default) is refused.
- On .NET 8 and 9 the DataGrid's natural text sort uses a built-in comparer; on .NET 10 and later it uses
  `CompareOptions.NumericOrdering`, as before.

### Fixed

- `LiveLoop.Start` returns early when it is already delivering frames, so a caller that starts the loop on every pointer
  move no longer re-reads the gates each time.

## 0.1.1-preview.1 (2026-10-21)

### Added

- **Components**: the Activity, Content, Editors, Illustrations, Media and SpecialInputs categories, plus ButtonGroup,
  SplitButton, Card, Reactions, SwipeActions and the Color, Date, DateRange and Time pickers.
- **Core**: the `MotionTimeline` and `LiveLoop` motion drivers, the `SharedElement` primitives, `ArcBlur` and
  `ArcViewport`.
- **Blocks** (`TKCode.Arc.Blocks`): the AppShell blocks (Sidebar, PageHeader, CommandPalette, SearchResults) and the
  Settings blocks (SettingsPage, SecuritySettings, BillingOverview, UsageBilling, CancelFlow, SettingsCommand).
- **AdvancedCharts** (`TKCode.Arc.AdvancedCharts`): a new project that starts with the DataGrid control.
- **Gallery**
  - A component's page is its docs page with live examples; each example is an `.axaml` file, and its Code tab shows
    that source.
  - A Docs section in the sidebar, and `Cmd+K` or `Ctrl+K` to focus the search from anywhere in the window.
  - API tables generated from the XML documentation, with zh-CN and zh-TW translations; shell text and docs pages in
    en-US, zh-CN and zh-TW.
  - Markdown rendering and code highlighting through StreamMark `0.1.0-alpha.23`, the first release that runs in the
    browser.
  - A WebAssembly host (`TKCode.Arc.Gallery.Browser`) and app icons for the desktop and browser hosts.
- **Distribution**
  - The gallery's WebAssembly image is built on GitHub and published as
    `ghcr.io/atomuicommunity/tkcode-arc-gallery`, served with brotli, pre-compressed files and browser caching.
  - Release builds of the gallery desktop app: Windows and Linux (unsigned), macOS (signed and notarized).
  - NuGet packing and publishing from CI with nuget.org Trusted Publishing.
- **Tools**: scripts for the API docs translation pipeline and the icon builder.
- A Simplified Chinese README and a Sponsors section.

### Changed

- The per-category shared helpers are replaced by the shared Core primitives.
- Gallery pages moved from per-category C# pages to Markdown docs pages and `.axaml` examples.
- XML `<summary>` text added to public properties and events on many controls; it feeds the gallery's API tables.

### Fixed

- Motion: a loop waiting out a pause could leave the renderer idle with its frame request pending; frames now keep
  coming.
- HoldToConfirm, ConfirmMorph (hold mode), the Tabs panel and the Carousel viewport changed a reused clip without
  invalidating the clipped visual, so the hold fill did not move and a growing panel or resized carousel kept a stale
  clip.
- Countdown: a wheel at rest is drawn as a plain glyph, which halves the frame time of a ticking face.
- Slider and ElasticSlider threw from `Math.Clamp` when XAML set `Minimum` above the current `Maximum` (for example
  `Minimum="360" Maximum="900"`).
- Tabs no longer scrolls the page around it when the selected tab changes; the tab list reveals the selected tab
  itself.
- Gallery browser host: native Skia is built for WebAssembly, and trimming is skipped on publish.

### Upgrading from 0.1.0-preview.1

- Update all TKCode.Arc packages together, to the same version.
- The new categories and controls need no setup beyond `UseArc()`. Blocks and the DataGrid need their own
  registration (`UseArcBlocks()`, `UseArcAdvancedCharts()`) and project references, as described in **Installation**.

## 0.1.0-preview.1 (2026-10-20)

First preview release.
