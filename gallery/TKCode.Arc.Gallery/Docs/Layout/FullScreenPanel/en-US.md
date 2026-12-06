---
title: Full-screen panel
summary: Expand any panel, chart, editor or page into the content area, window or full screen without recreating its visual content or losing state.
---

<Demo name="Preview" />

## When to use

Wrap a dashboard card, chart, data grid, editor or preview pane in `FullScreenPanel` when people need to focus on that single panel at full size and return to the surrounding workspace seamlessly.

- **State preservation**: the inner content is moved into the overlay layer rather than recreated, keeping bindings, scroll positions and interactive state intact.
- **Flexible scopes**: choose `Content` (below the `TitleBar` or inside the nearest `ArcOverlayHost`), `Window` (full client area), or `System` (`WindowState.FullScreen`).

## When not to use

- **Showing a separate modal task or confirmation**: use `Dialog` or `Drawer`.
- **Toggling the whole window from the title bar**: use `TitleBar.ShowFullScreenButton="True"` or `ArcWindow.ToggleFullScreen()`.

## Usage

Bind `IsFullScreen` (two-way) or call `ToggleFullScreen()` / `ToggleFullScreenCommand`. Pressing Escape exits full screen by default (`ExitOnEscape="True"`).

```xml
<arc:FullScreenPanel IsFullScreen="{Binding IsExpanded}" Mode="Content">
    <Border Padding="16">
        <TextBlock Text="Expanded dashboard view" />
    </Border>
</arc:FullScreenPanel>
```

## API reference

<!-- api: FullScreenPanel -->

## Accessibility

- Pressing Escape exits full screen when `ExitOnEscape="True"` unless an inner overlay or editor handles the key first.
- Keyboard focus inside the panel is preserved when moving into and out of the overlay layer.

## Motion

- Expanding and restoring reparents the stage immediately without re-instantiating content, avoiding layout flicker and working identically across all `ArcMotionLevel` settings.

## Responsive behavior

- While expanded, the overlay host tracks the target layer's bounds as the window resizes.
- A same-size placeholder holds the panel's original footprint in the surrounding layout until restored.

## Related

- `ArcWindow` and `TitleBar` (`ShowFullScreenButton`) for whole-window full screen.
- `ArcOverlayHost` for scoping where in-app overlays and content-mode full-screen panels mount.
