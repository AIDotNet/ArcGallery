---
title: Gesture onboarding
summary: An interactive onboarding carousel teaching swipe, press and hold, double tap and pull to refresh over live mini-interfaces with an animated hand coach.
---

<Demo name="Preview" />

## When to use

`GestureOnboarding` teaches hidden touch and pointer gestures by letting people practice them right inside an onboarding
card. Each slide pairs a live 10:9 mini-interface (an inbox row to swipe, a photo tile to press and hold, a media post to
double tap, and an activity feed to pull to refresh) with a translucent animated hand coach that demonstrates the motion in
a seamless loop. Touching or clicking the stage clears the coach out of the way immediately; completing the gesture checks
off the step, rings the progress indicator and optionally glides on to the next slide until a celebratory completion summary
wraps up the tour.

- **First-run tours for touch, tablet or trackpad-heavy apps** that rely on non-obvious gestures like swipe-to-archive or
  long-press previews.
- **Feature discovery cards and release walkthroughs** introducing new gesture shortcuts with hands-on feedback instead of
  static illustrations.
- **Settings help dialogs** where people can replay and practice gestures at their own pace.

## When not to use

- **Text-only feature announcements or marketing slides**: use a standard carousel or modal sheet.
- **Multi-field setup forms (account creation, permissions, team invites)**: use a step wizard or form flow instead.
- **Apps whose actions are all obvious visible buttons**: do not gate launch behind a gesture tour when nothing is hidden.

## Usage

Drop `GestureOnboarding` into a page with no properties set to get all four curated gesture slides out of the box.

```xml
<arc:GestureOnboarding x:Name="Onboarding"
                       Label="Workspace gesture tour"
                       AutoAdvance="True"
                       ShowSkip="True" />
```

```csharp
Onboarding.StepCompleted += (_, e) =>
{
    analytics.Track("gesture_learned", e.Step.Id);
};
Onboarding.Completed += (_, _) =>
{
    preferences.MarkOnboardingSeen();
};
```

`GestureOnboarding` lives in the `TKCode.Arc.Special` package: register it with `UseArcSpecial()` next to
`UseArcControls()`. Drive navigation programmatically with `Next()`, `Previous()`, `GoTo(index)`, `CompleteCurrentStep()`,
`Reset()`, or bind two-way to `CurrentIndex` and `IsCompleted`.

### Built-in gestures and custom steps

When `Steps` is `null` or empty, the control calls `GestureOnboarding.CreateDefaultSteps()`. Pass your own list of
`GestureOnboardingStep` items in code to keep only the gestures your app uses, reorder them, or localize every title,
description, hint and completion badge.

```csharp
Onboarding.Steps =
[
    new GestureOnboardingStep(
        id: "archive",
        gesture: GestureKind.Swipe,
        title: "Swipe to archive",
        description: "Drag a thread left past the mark to file it out of your inbox.",
        hint: "Swipe the message left",
        completedLabel: "Archived",
        label: "Swipe"),
    new GestureOnboardingStep(
        id: "refresh",
        gesture: GestureKind.PullToRefresh,
        title: "Pull to refresh",
        description: "Pull the feed downward until the ring arms, then release.",
        hint: "Pull the feed down",
        completedLabel: "Updated",
        label: "Refresh")
];
```

| Gesture (`GestureKind`) | Live mini-interface | How to complete |
|---|---|---|
| `Swipe` | Inbox message list | Drag the unread message left past the threshold (or flick left) |
| `PressAndHold` | Photo album grid | Press and hold the highlighted photo tile for 600 ms until the ring fills |
| `DoubleTap` | Social photo card | Tap twice within 450 ms anywhere on the photo |
| `PullToRefresh` | Activity feed | Pull the feed down with rubber-band resistance past the mark, then release |

### Tuning the coach and flow

- `AutoAdvance` (`true` by default) advances to the next slide 1.3 seconds after a gesture succeeds; set it to `false` to
  let users stay on the completed stage and advance manually.
- `CoachDelay` (2.4 s default) sets how long the animated hand waits before reappearing after an incomplete attempt.
- `Speed` (`1.0` default) scales the coach playback rate; `Speed="0"` or `IsPaused="True"` holds the hand in each gesture's
  canonical key pose while keeping every live gesture interactive.
- `ShowSkip` and `ShowProgress` toggle the Skip action and the step tabs / completion ring; `AccentBrush` recolors ripples,
  trails, rings, heart bursts and completion marks.

### Best practices

- Include only the gestures your product actually supports—two or three focused slides teach better than a long tour.
- Keep `ShowSkip="True"` so returning users are never trapped in onboarding.
- Listen to `Skipped` as well as `Completed` to persist dismissal cleanly.

## API reference

<!-- api: GestureOnboarding -->

<!-- api: GestureOnboardingStep -->

Enum and event arguments:

| Type | Values / Properties |
|---|---|
| `GestureKind` | `Swipe`, `PressAndHold`, `DoubleTap`, `PullToRefresh` |
| `GestureOnboardingStepCompletedEventArgs` | `Step` (`GestureOnboardingStep`), `Index` (`int`) |
| `GestureOnboardingSelectionChangedEventArgs` | `OldIndex` (`int`), `NewIndex` (`int`), `OldStep` (`GestureOnboardingStep?`), `NewStep` (`GestureOnboardingStep?`) |

## Accessibility

- The carousel is a group named by `Label`; the 10:9 stage surface is a focusable button (`IInvokeProvider`) whose accessible
  name identifies the slide and target, and whose help text describes both the gesture and its keyboard equivalent.
- The wide step list and compact dot strip act as a tab strip (`Tab` / `TabItem` with `ISelectionItemProvider`), announcing
  each step's index, label and `"done"` status.
- Slide changes, step completions and tour completion are announced in a hidden polite live region (`PART_Status`).
- Focusable stage, step tabs and action buttons each render a crisp focus ring on keyboard navigation.

### Keyboard

| Keys | Action |
|---|---|
| `Tab` | Move between the live stage, step list/dots and Previous / Skip / Next / Replay buttons |
| `←` / `Delete` / `Backspace` on Swipe stage | Archive the unread message |
| Hold `Space` / `Enter` on Press & hold stage (`Escape` closes) | Fill the hold ring to open the peek preview |
| Press `Enter` / `Space` twice on Double tap stage | Trigger the heart burst and like the post |
| `↓` / `Enter` / `Space` on Pull to refresh stage | Trigger the refresh and slide in the new feed row |
| Arrow keys / `Home` / `End` on step list or dots | Move between enabled slides |
| `←` / `→` anywhere else in the carousel | Previous or next slide |
| `Escape` | Close an open peek preview, or skip the current slide when `ShowSkip` is true |

## Motion

- One shared `LiveLoop` (with viewport tracking so it pauses off screen) drives every slide's physics with zero per-frame
  allocations: smooth spring carousel glide, velocity-preserving swipe throw and row-gap collapse, radial hold fill and
  underdamped peek lift, tap-anchored heart burst, rubber-band feed pull with spinning refresh arc, and the glassy coach
  hand with segmented motion trails and concentric touch ripples.
- The coach fades out on a crisp spring the moment interaction begins and fades back in after `CoachDelay` if the step was
  not finished.
- Completing the tour animates the summary checkmark stroke draw over 420 ms.

| Change | Full | Reduced or paused | Off |
|---|---|---|---|
| Animated hand coach | Seamless looping gesture with trails and touch ripples | Held statically in each gesture's key pose | Held in key pose |
| Carousel slide and stage physics | Springs, velocity throw, rubber-band pull, heart burst | Transitions snap cleanly; gestures still complete | Transitions snap immediately |
| Summary checkmark and prompt badge | Animated stroke draw and brush transition | Instant completion mark | Instant |

## Responsive behavior

- The stage keeps a 10:9 aspect ratio in its own 400 × 360 design space, scaling crisply to any card width.
- At 600 px and wider, the stage sits on the left (`1.12*`) beside copy, the labelled vertical step list and footer actions
  (`0.88*`).
- Below 600 px (`:compact`), the card switches to a stacked layout with the stage on top, compact padding and title size, and
  an expanding horizontal dot strip replacing the vertical step list.
- Horizontal swipe and vertical pull drags reject cross-axis motion so surrounding scroll containers stay responsive on touch.

## Related

- `StretchRefresh` for a production pull-to-refresh feed container.
- `CursorTrailDraw` for an interactive pointer whiteboard with shape snapping.
- `SlideToConfirm` for a single horizontal swipe confirmation control.

| Component | Choose it when |
|---|---|
| `GestureOnboarding` | First-time users need a guided, interactive carousel to practice core app gestures |
| `StretchRefresh` | You want the live pull-to-refresh behavior inside an actual feed |
| `SlideToConfirm` | You need a deliberate swipe action rather than an onboarding tutorial |
