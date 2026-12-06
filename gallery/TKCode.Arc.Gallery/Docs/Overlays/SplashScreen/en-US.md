---
title: Splash screen
summary: A cross-platform launch screen overlay with brand content, live status text, progress, minimum duration, and configurable transitions.
---

<Demo name="Preview" />

## When to use

Place `SplashScreen` above your root content to present branding and startup progress while the application initializes—without the window flicker or Wayland/mobile/browser limitations of a separate splash window.

- **Configurable transitions & timings**: pick `Fade`, `ScaleFade`, `SlideUp` or `None` with custom `EnterDuration`, `ExitDuration`, `MinimumDuration` and `AutoCloseAfter`.
- **Task-driven dismissal**: await initialization via `DismissWhenAsync(task)` or bind `IsOpen` (two-way) and update `StatusText` and `Progress` (0–100) as startup advances.

## When not to use

- **Loading a single card or section inside an already-open page**: use `Skeleton` or `ProgressRing`.
- **Blocking an action mid-session with confirmation or choices**: use `Dialog`.

## Usage

Place `SplashScreen` as the top layer of your root container and close it once startup finishes.

```xml
<Grid>
    <Border Padding="24">
        <TextBlock Text="Main workspace" />
    </Border>
    <arc:SplashScreen IsOpen="{Binding IsStarting}"
                      Title="Arc Studio"
                      Subtitle="Design workspace"
                      StatusText="{Binding StartupStatus}"
                      Progress="{Binding StartupProgress}"
                      MinimumDuration="0:0:0.6"
                      ExitTransition="ScaleFade"
                      ExitDuration="0:0:0.32">
        <arc:ArcGlyph Data="{x:Static arc:ArcIcons.Sparkles}" Size="32" />
    </arc:SplashScreen>
</Grid>
```

## API reference

<!-- api: SplashScreen -->

## Accessibility

- While open with `BlocksInput="True"` (default), underlying uninitialized controls cannot be accidentally clicked.
- Once closing starts, hit-testing is released immediately so the revealed interface responds without delay.

## Motion

- Supports `None`, `Fade`, `ScaleFade` and `SlideUp` with custom `EnterDuration` and `ExitDuration`.
- Under `ArcMotionLevel.Reduced`, spatial scaling and vertical translation degrade to a short opacity fade; under `Off`, show and hide snap immediately.

## Responsive behavior

- Stretches to fill its host container across desktop, mobile and browser viewports, centering brand content within `MaxContentWidth` and anchoring `Footer` at the bottom edge.

## Related

- `Progress` and `ProgressRing` for inline progress indicators.
- `Skeleton` for content placeholders while data loads inside an active page.
