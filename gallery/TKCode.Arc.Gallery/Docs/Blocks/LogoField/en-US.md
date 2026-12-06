---
title: Logo field
summary: A magnetic customer logo wall where marks part around the pointer or keyboard focus on damped springs and open an inline case study card when selected.
---

<Demo name="Preview" />

## When to use

`LogoField` turns a static grid of customer marks into an interactive social-proof section. As the pointer glides across
the wall (or keyboard focus moves tile by tile), neighboring logos smoothly part on damped harmonic springs while the
focused mark elevates and reveals its headline metric. Selecting any brand with story metadata opens a centered case
study card right over the dimmed wall with previous and next navigation.

- **A Customers or Landing page** pairing recognized marks with proof metrics and short customer quotes.
- **An interactive logo wall** where visitors can inspect outcomes without leaving the page.
- **A dense social-proof showcase** of 6 to 18 teams arranged in a responsive grid.

## When not to use

- **A quiet, single-row strip of logos with no case studies**: use `LogoMarquee`.
- **Long testimonials without a logo grid**: use `StudioPerspectives`.
- **Marks you have no permission to display**: the twelve built-in companies and quotes are fictional; replace them only
  with brands you are authorized to represent.

## Usage

`LogoField` lives in `TKCode.Arc.Blocks.Marketing` (`UseArcBlocksMarketing()`, also included in the umbrella
`TKCode.Arc.Blocks` package via `UseArcBlocks()`). With no items assigned, it displays twelve fictional teams with brand
colors, geometric SVG marks and complete case study cards.

```xml
<arc:LogoField Heading="Loved by 24,000+ product teams"
               Subtitle="Move across the field or select any team to read their story." />
```

### Monochrome tone and fixed columns

Set `ShowBrandColors="False"` to adapt every mark and metric to theme ink instead of individual `BrandColor` tints, and
set `Columns` to lock a fixed column count rather than using the responsive 6 / 4 / 3 breakpoints.

<Demo name="Monochrome" />

### Custom brands and case study handling

Assign `Items` to a list of `LogoFieldItem` objects. Each item supports `Id`, `Name`, `BrandColor`, `IconPath` (SVG path
data), `MetricValue`, `MetricLabel`, `Quote`, `AuthorName`, `AuthorRole`, `Summary`, `Url`, `IsEnabled` and `IsVisible`.
Items without `Quote`, `MetricValue` or `Summary` (`HasCaseStudy == false`) display in the magnetic field without opening
a card. Handle `ItemInvoked` and set `e.Cancel = true` if you prefer to navigate to a dedicated customer story page
instead of opening the built-in overlay card.

```csharp
field.Items =
[
    new LogoFieldItem
    {
        Id = "veloce",
        Name = "Veloce",
        BrandColor = Color.Parse("#4F6BED"),
        IconPath = "M12 2a10 10 0 1 0 0 20 10 10 0 0 0 0-20zm0 5a5 5 0 1 1 0 10 5 5 0 0 1 0-10z",
        MetricValue = "3.4×",
        MetricLabel = "faster release cadence",
        Quote = "We moved our design system onto one token pipeline and eliminated weekly UI regressions.",
        AuthorName = "Maya Lindholm",
        AuthorRole = "VP of Engineering, Veloce"
    }
];
field.ItemInvoked += (_, e) =>
{
    if (!string.IsNullOrEmpty(e.Item.Url))
    {
        e.Cancel = true;
        OpenStory(e.Item.Url);
    }
};
```

### Tuning the magnetic field

- `RepelRadius` (default `220` px) sets the radius around the pointer or focused tile within which neighbors part.
- `RepelStrength` (default `34` px) sets the baseline radial push distance; fast pointer swipes amplify it up to `2×`
  before decaying calmly back to baseline.
- `SelectedItem` is two-way bindable; `OpenCaseStudy(item)` and `CloseCaseStudy()` control the overlay card from code,
  and `SelectionChanged` / `CaseStudyClosed` notify your app when the active story changes or closes.

## API reference

<!-- api: LogoField -->

## Accessibility

- The block is exposed as a `Region` landmark named from `Label` (falling back to `Heading`, then `"Customer logos"`).
  `Heading` is a level 2 heading.
- Interactive logo tiles use a roving tab stop and Arc's keyboard focus ring. Opening a case study card moves focus to
  the Close button; closing it restores focus to the originating logo tile.
- A polite live region announces the opened brand and headline metric as well as when the case study closes.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` / `Shift+Tab` | Enter the grid at the active tile (roving tab stop), or move through controls inside an open case study card. |
| `Left` / `Right` / `Up` / `Down` | Move focus across interactive tiles in the 2D grid (when closed); `Left` / `Right` also steps between stories while a case study card is open. |
| `Home` / `End` | Jump to the first or last interactive tile. |
| `Enter` / `Space` | Invoke the focused logo tile and open its case study card. |
| `Escape` | Close the open case study card and return focus to its tile. |

## Motion

| Change | Full | Reduced | Off |
|---|---|---|---|
| Magnetic parting | Underdamped harmonic springs (120 Hz sub-stepped on a `LiveLoop`) part neighbors and elevate the active tile to `1.08×`, auto-sleeping at rest | Disabled (`:static`); tiles remain anchored in place | Disabled (`:static`); tiles remain anchored in place |
| Case study card | Backdrop fades, logo wall dims and blurs `4 px`, card scales in on a `Snappy` spring, and the brand mark glides into the card header on `Morph` | Instant opacity fade, no blur or mark flight | Immediate |
| Tile hover surface | Fast brush and shadow transitions | Instant brush transition | Immediate |

## Responsive behavior

- When `Columns` is `null`, the grid adapts to its own width: 6 columns at 760 px and wider, 4 columns below 760 px
  (`:compact`), and 3 columns below 480 px (`:narrow`).
- Below 760 px (`:compact`), outer padding tightens from `(24, 64)` to `(16, 44)`, cell gaps step down from 14 to 10 px,
  tile height from 96 to 84 px and mark size from 28 to 24 px.
- Below 480 px (`:narrow`), header typography scales down and case study card padding tightens from `(28, 26)` to
  `(20, 20)`.

## Related

- `LogoMarquee` for a quiet, continuously drifting single-row strip of logos.
- `StudioPerspectives` for full-width editorial testimonials without a logo grid.
- `StatsBand` for standalone company metrics without brand marks.
