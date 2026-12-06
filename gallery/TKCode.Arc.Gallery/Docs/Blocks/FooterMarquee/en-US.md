---
title: Footer marquee
summary: An editorial site footer combining a brand intro, live headquarters clock, responsive link columns, Pause and Back to top controls, and a full-bleed kinetic wordmark marquee that reacts to scroll and drag flings.
---

<Demo name="Preview" />

## When to use

`FooterMarquee` closes a marketing or studio site with clear site navigation above a bold, full-bleed kinetic wordmark
band. The oversized wordmark drifts continuously across the footer, accelerates and leans with vertical page scroll,
slows smoothly to a crawl on hover, and can be grabbed, scrubbed and flung horizontally by pointer drag. A bottom utility
row carries the copyright, legal links, a Pause/Play motion toggle and a smooth Back to top button.

- **A flagship landing page or creative studio site** that wants a memorable typographic sign-off.
- **A product website** pairing four-column navigation and a headquarters live clock with a kinetic brand band.
- **Pages inside a `ScrollViewer`** where vertical scroll momentum naturally energizes the closing wordmark.

## When not to use

- **A minimal docs footer or a footer with an inline newsletter signup**: use `SiteFooter`, which provides `Columns`
  (with email signup), `Minimal` and `Logo` variants.
- **An in-app status bar or dense workspace footer**: `FooterMarquee` is a page-level marketing footer.
- **A closing call-to-action banner**: place `CtaSection` above the footer and keep the footer focused on navigation and
  brand identity.

## Usage

`FooterMarquee` lives in `TKCode.Arc.Blocks.Marketing` (`UseArcBlocksMarketing()`, also included in the umbrella
`TKCode.Arc.Blocks` package via `UseArcBlocks()`). With no properties set it renders the sample `Northwind` brand, a live
Zurich clock, four navigation columns, legal links and the rotating `✦` star marquee strip.

```xml
<arc:FooterMarquee Wordmark="Northwind"
                   Tagline="Operations software for teams that move physical things."
                   Company="Northwind Labs" />
```

### Custom brand, columns and links

Customize `Wordmark`, `Tagline`, `Company`, `Year` (or explicit `Copyright`), `Location` (`FooterMarqueeLocation`, or
`null` to hide the live clock) and `SeparatorText` (the default `"✦"` draws a rotating 4-point geometric star; any other
string renders as a cached typographic separator). Supply `Columns` (`FooterMarqueeColumn`) and `LegalLinks`
(`FooterMarqueeLink`), and handle `LinkInvoked` (`FooterMarqueeLinkInvokedEventArgs`) or bind `LinkCommand`. When
`LinkInvoked` is not marked handled, absolute `http`, `https` and `mailto` addresses open through the platform launcher.

<Demo name="CustomBrand" />

```csharp
footer.Columns =
[
    new FooterMarqueeColumn(
        "Platform",
        new FooterMarqueeLink("Components", "/components"),
        new FooterMarqueeLink("Tokens", "/tokens", badge: "New")),
    new FooterMarqueeColumn(
        "Studio",
        new FooterMarqueeLink("Careers", "/careers", badge: "Hiring"),
        new FooterMarqueeLink("Status", "https://status.solstice.example", isExternal: true))
];
footer.LinkInvoked += (_, e) =>
{
    e.Handled = true;
    NavigateTo(e.Link.Href);
};
```

### Tuning kinetic motion and scroll coupling

- `BaseSpeed` (default `68` px/s) sets the resting drift speed; `HoverSpeedFactor` (default `0.18`) controls how slowly
  the strip glides under a fine pointer.
- `ScrollBoost` (default `1.8`; set to `0` to disable) couples vertical scroll velocity from `ScrollContainer` (or the
  nearest ancestor `ScrollViewer`) into marquee acceleration and skew up to `MaxSkewDegrees` (default `12°`).
- `IsDraggable` (`true` by default) enables horizontal pointer scrubbing and momentum fling; `IsPaused` is two-way
  bindable and can also be toggled via `TogglePause()`. Use `ApplyScrollImpulse(deltaY)` and `Fling(velocityX)` to drive
  the strip from custom scrollers or code.
- Handle `BackToTopRequested` and set `e.Handled = true` to override the built-in smooth scroll-to-top behavior, or hide
  the button with `IsBackToTopVisible="False"`.

## API reference

<!-- api: FooterMarquee -->

## Accessibility

- The footer is exposed as a `ContentInfo` landmark named by `Label`; the intro wordmark is a level 2 heading.
- Navigation columns are grouped under `NavigationLabel` with each column's link stack exposed as a `List` named by the
  column title; legal links sit in a group named by `LegalLabel`.
- Links with `Href` are exposed as `Hyperlink`, while links without `Href` are exposed as `Button`; inline badges are
  included in the link's accessible name.
- The oversized marquee strip is decorative (`AccessibilityView.Raw`) so screen readers read the brand heading once
  instead of repeated copies.
- The Pause/Play toggle implements `IToggleProvider`, updates its accessible name (`PauseActionName` / `PlayActionName`),
  and announces `PausedAnnouncement` or `ResumedAnnouncement` through a polite live region.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` / `Shift+Tab` | Move through column links, legal links, the Pause/Play toggle and the Back to top button. |
| `Enter` / `Space` | Activate the focused link, toggle marquee motion or scroll back to the top. |

## Motion

| Change | Full | Reduced | Off |
|---|---|---|---|
| Wordmark marquee | Continuous drift on a `LiveLoop`, spring-coupled scroll boost and skew, 0.18× hover crawl, horizontal drag scrub/fling and rotating star separators | Single centered upright wordmark fitted to width; loop stopped, drag disabled and Pause button hidden (`:static`) | Same as Reduced |
| Link and utility hover | Fast foreground/background transitions; external arrow nudges `(1, -1)` px and Back to top arrow nudges `-2` px vertically | Instant state change | Instant state change |
| Back to top scroll | Smooth `Considered` InOut scroll animation on `MotionValue<double>` (cancels if the user scrolls manually) | Jumps immediately to top | Jumps immediately to top |

## Responsive behavior

- Breakpoints follow the footer's own width, not the window's.
- At 880 px or narrower (`:stacked`), the brand intro stacks above the link columns with a 36 px vertical gap.
- At 560 px or narrower (`:narrow`), outer paddings tighten, the link grid switches from up to 4 columns to 2 columns,
  and the bottom legal and utility bar stacks vertically.
- The oversized wordmark scales fluidly with viewport width (`56` to `210` px while drifting, or `36` to `210` px fitted
  in static mode).

## Related

- `SiteFooter` for classic Columns (with newsletter), Minimal or fading-Logo footer layouts.
- `CtaSection` for a closing call-to-action section placed directly above the footer.
- `LogoMarquee` for a scrolling strip of customer marks rather than a closing site footer.
