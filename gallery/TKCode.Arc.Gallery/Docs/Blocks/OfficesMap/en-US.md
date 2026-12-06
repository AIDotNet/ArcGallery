---
title: Offices map
summary: A dotted world map shaded by real astronomical daylight, with pulsing open-office beacons, live local clocks, connecting arcs and a detail card that glides between cities.
---

<Demo name="Preview" />

## When to use

`OfficesMap` presents a distributed company's studios or regional hubs on a single world map. Land dots brighten and dim
from the real-time solar terminator, each office shows its local clock and weekday open status, curved arcs trace activity
between cities, and picking a beacon glides a detail card across the map with address, focus note, headcount and team
avatars.

- **An About or Careers page** showing where your teams work and which studios are currently open.
- **A Contact page** pairing global office locations with local working hours before someone reaches out.
- **A follow-the-sun support section** illustrating live regional coverage across time zones.

## When not to use

- **Street-level directions or turn-by-turn navigation**: this is an editorial dotted world map, not a zoomable tile map.
- **A single office with a contact form**: use `ContactSection`.
- **Dozens of tightly clustered retail pins in one city**: beacons are spaced for regional and global offices.

## Usage

`OfficesMap` lives in `TKCode.Arc.Blocks.Marketing` (`UseArcBlocksMarketing()`, also included in the umbrella
`TKCode.Arc.Blocks` package via `UseArcBlocks()`). With no properties set it displays six fictional global offices using
the live UTC clock, with the headquarters selected by default.

```xml
<arc:OfficesMap Heading="Six offices, one working day"
                Subtitle="Pick any city to see local hours, open status and team size." />
```

### Custom offices and fixed time

Assign `Offices` to a list of `OfficeLocation` items (ordered automatically west to east by `Longitude`). Each item takes
`Id`, `City`, `Country`, `Address`, `Latitude`, `Longitude`, `TimeZoneId` (with an optional `UtcOffset` fallback),
`Headcount`, `Members` (`OfficeTeamMember`), `Note`, `ActionLabel`, `IsHeadquarters`, `LabelSide`, `IsEnabled` and
`IsVisible`. Set `ReferenceTimeUtc` to pin a fixed UTC instant instead of tracking the live clock.

<Demo name="CustomOffices" />

```csharp
map.ReferenceTimeUtc = new DateTimeOffset(2026, 6, 17, 14, 30, 0, TimeSpan.Zero);
map.Offices =
[
    new OfficeLocation
    {
        Id = "montreal",
        City = "Montreal",
        Country = "Canada",
        Address = "400 Rue Saint-Paul Ouest",
        Latitude = 45.5017,
        Longitude = -73.5673,
        TimeZoneId = "America/Toronto",
        Headcount = 26,
        IsHeadquarters = true,
        ActionLabel = "View Montreal studio",
        Members = [new OfficeTeamMember("Camille Bouchard", "Principal Designer")]
    }
];
map.OfficeInvoked += (_, e) => OpenCareers(e.Office.Id);
```

### Controlling display and selection

- `ShowDaylight`, `ShowArcs` and `ShowLocalTime` toggle the solar terminator shading, connecting arcs and local clocks.
- `OpenHourStart` (default `9`) and `OpenHourEnd` (default `18`) define weekday open hours in each office's local time.
- `SelectedOfficeId` is two-way bindable; `SelectOffice(id)`, `NextOffice()`, `PreviousOffice()` and `ClearSelection()`
  drive selection from code. `SelectionChanged` reports selection updates and `OfficeInvoked` fires when the user presses
  the card action link, presses `Enter` or `Space` on a marker, or clicks the already selected beacon.
- `AutoCycle` advances through offices every five seconds while idle under full motion, pausing automatically while a
  pointer or keyboard focus is inside the block.

## API reference

<!-- api: OfficesMap -->

## Accessibility

- The section is named by `Heading` (exposed as a level 2 heading).
- The dotted map canvas and daylight legend are marked decorative (`AccessibilityView.Raw`); every visible office beacon
  is exposed as a focusable button named with its city, country, local time, open or after-hours status and headcount.
- A polite live region announces the newly selected city and open-office count changes as time crosses working-hour
  boundaries.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` / `Shift+Tab` | Enter the map at the selected beacon (roving tab stop) and move into the detail card's controls. |
| `Left` / `Right` | Select and focus the previous or next enabled office moving west to east. |
| `Home` / `End` | Jump to the westernmost or easternmost enabled office. |
| `Enter` / `Space` | Invoke `OfficeInvoked` for the focused office. |
| `Escape` | Close the detail card and return focus to its beacon. |

## Motion

| Change | Full | Reduced | Off |
|---|---|---|---|
| Open-office beacons and arcs | Pulsing rings and up to three ambient traveling arcs with arrival pings on a `LiveLoop` (pauses off-screen) | Still markers and static arcs | Still markers and static arcs |
| Detail card relocation | Glides across the map on a velocity-preserving `Smooth` spring with a fast blur-and-rise swap | Jumps in place without glide | Immediate |
| `AutoCycle` | Advances every 5 s while idle (pauses on hover or focus) | Disabled | Disabled |

## Responsive behavior

- Breakpoints follow the block's own width. Below 620 px (`:compact`), desktop map labels and the floating legend hide,
  the canvas switches to its compact dot density, beacons step down from 32 to 28 px, and the live open-office summary
  pill wraps beneath the heading.
- Below 620 px the floating overlay card turns into a horizontally scrollable city tab bar (`GlidingPillBar`) paired with
  a docked detail card underneath the map so no marker is covered on narrow screens.

## Related

- `ContactSection` for a contact form paired with a single address or support channels.
- `TeamShowcase` for highlighting individual people rather than studio locations.
- `StatsBand` for pairing global presence with headline company metrics.
