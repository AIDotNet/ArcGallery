---
title: Search box
summary: A search input with an anchored custom popup panel that never steals keyboard focus while typing.
---

<Demo name="Preview" />

## When to use

Use `SearchBox` when searching needs a flexible anchored panel beneath the input—such as grouped workspace results, recent searches, custom empty states, or inline filters—while keeping keyboard focus firmly inside the text box.

- **Workspace or global search**: show rich result sections, hints, and empty states under an always-visible search field.
- **Uninterrupted typing**: opening the popup never steals focus from the input; Escape closes the popup first and clears the query on a second press.

## When not to use

- **In-place filtering of a list already on screen**: use `SearchField`.
- **A compact toolbar button that expands into a fixed suggestion list**: use `ExpandingSearch`.
- **Picking a form value from a list**: use `Combobox` or `Select`.

## Usage

Set `PopupContent` (or place child content directly inside `<arc:SearchBox>`) and bind `Text` and `IsPopupOpen`, or enable `OpenOnFocus` / `OpenOnInput`.

```xml
<arc:SearchBox Text="{Binding SearchText}"
               IsPopupOpen="{Binding IsSearchOpen}"
               PlaceholderText="Search workspace"
               MatchAnchorWidth="True">
    <arc:SearchBox.PopupContent>
        <StackPanel Spacing="12">
            <TextBlock Text="Search workspace" FontWeight="SemiBold" />
            <ItemsControl ItemsSource="{Binding Results}" />
        </StackPanel>
    </arc:SearchBox.PopupContent>
</arc:SearchBox>
```

## API reference

<!-- api: SearchBox -->

## Accessibility

- `SearchBox` inherits `SearchField`'s accessible label and keyboard editing model, and reports `Expanded` / `Collapsed` via `AutomationProperties.ItemStatus`.
- Pressing Escape closes the popup before clearing `Text`; pressing Enter raises `SearchSubmitted`.

## Motion

- The anchored popup uses Arc's popover presence motion (5 px offset, 0.97 scale spring with a fast opacity fade) and follows the side the popup actually lands on after flipping.
- Under `ArcMotionLevel.Reduced`, spatial travel and scale degrade to a short opacity fade; under `Off`, the popup snaps immediately.

## Responsive behavior

- With `MatchAnchorWidth="True"` (default), the popup's minimum width tracks the search field as the layout resizes.
- The anchored popup automatically flips to the opposite side when viewport space runs out.

## Related

- `SearchField` for filtering items already visible on the page.
- `ExpandingSearch` for a toolbar icon that expands into a built-in suggestion list.
- `Popover` with `FocusPolicy="KeepAnchor"` for general non-focus-stealing anchored surfaces.
