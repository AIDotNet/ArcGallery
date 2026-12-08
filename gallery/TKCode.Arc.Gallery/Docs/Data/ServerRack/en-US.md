---
title: Server rack
summary: An infrastructure status view drawn as a rack of brushed metal 1U and 2U units whose activity lights blink with live load. Click or drag a unit and it slides out on telescopic rails, revealing live CPU, memory and network sparklines on its lid.
---

<Demo name="Preview" />

## When to use

`ServerRack` presents a physical rack of servers, switches and storage shelves where operators think in slots and U heights and need to spot a failing host at a glance. Every activity light blinks at a rate that follows its unit's live load, 2U servers spin fans behind hex grilles, and faulty units pulse amber.

- **Infrastructure dashboards**: data center, homelab, edge site or on-premise racks where physical layout matters.
- **Incident triage**: pull a host out like a drawer to inspect live CPU, memory and network sparklines and power cycle it in place.
- **Product showcases**: monitoring, hosting or bare-metal landing pages that benefit from tactile hardware feedback.

## When not to use

- **Large fleets**: use a data grid or table for dozens or hundreds of hosts; a rack reads best with about four to twelve units.
- **Single metrics**: use `MetricCard` or `Sparkline` when you do not need physical rack layout.
- **Abstract cloud instances**: use a plain list with status badges when instances have no physical slot.

## Usage

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:arc="https://github.com/AIDotNet/TKCode.Arc">
    <arc:ServerRack Title="Rack A2" Location="Amsterdam, hall 1">
        <arc:ServerRackUnit Id="edge-sw" Name="edge-sw" Role="Top of rack switch" Kind="Switch" Load="0.30" Network="22" />
        <arc:ServerRackUnit Id="app-1" Name="app-1" Role="Checkout API" Load="0.52" Memory="0.61" Network="1.8" UptimeDays="12" />
        <arc:ServerRackUnit Id="app-2" Name="app-2" Role="Checkout API" Load="0.49" Memory="0.58" Network="1.7" Status="Error" Issue="Health check failing, 5xx rate at 22%" />
        <arc:ServerRackUnit Id="pg-1" Name="pg-1" Role="Postgres primary" Size="2" Load="0.66" Memory="0.80" Network="3.2" />
        <arc:ServerRackUnit Id="backup" Name="backup" Role="Backup storage" Kind="Storage" Size="2" Load="0.12" />
    </arc:ServerRack>
</UserControl>
```

`ServerRack` is in the Special package; register it with `UseArcSpecial()` (or `UseArcSpecial(s => s.UseServerRack())`) next to `UseArcControls()`. Without any units supplied, it displays an eight-unit sample rack with `api-03` in error.

### Custom rack layout

Combine 1U and 2U units (`Size`), set `Kind` to `Server`, `Switch` or `Storage`, and wire `PowerCycleRequested` and `UnitStatusChanged` to your restart and incident APIs.

<Demo name="CustomRack" />

### Best practices

**Do**

- Keep hostnames short (around ten characters) and put the workload description in `Role`.
- Put the specific failure mode in `Issue`: it appears on the lid display while `Status` is `Error`.
- Wire `PowerCycleRequested` to your real restart endpoint and clear faults when `UnitStatusChanged` reports `Healthy`.

**Avoid**

- Putting dozens of units in one rack: keep each rack around four to twelve units so every faceplate stays legible.
- Relying on color alone: pair `Status="Error"` with a clear `Issue` message.

## API reference

<!-- api: ServerRack -->

<!-- api: ServerRackUnit -->

<!-- api: ServerRackUnitKind -->

<!-- api: ServerRackUnitStatus -->

## Accessibility

- The rack is a labelled group (`Label`, defaulting to `Title`). Each unit, its faceplate power button and—when open—its lid Power cycle button participate in Tab order.
- Arrow up / Arrow down move between units, Home / End jump to the top or bottom unit, Enter / Space slide a unit out or trigger a power button, and Escape slides the open unit back in and returns focus to it.
- Keyboard focus draws Arc's shared focus ring and lifts the focused unit slightly out of the rack; pointer clicks draw no focus ring.
- Faults, restarts and recoveries are announced through a polite live region, including the updated healthy count.

## Motion

- One frame loop drives every spring, specular sheen, LED blink, spinning fan and scrolling sparkline.
- Drawers use hard-stop springs that aim slightly past the latch, bounce off the stop, flash the telescopic rail latches and impart a subtle sway and bump to the whole rack.
- Dragging tracks the pointer 1:1 with rubber-band resistance beyond the stops and hands off release velocity to the spring.
- Power cycling fades lights, coasts fans down, runs a staggered lamp test across every LED, blinks through boot and celebrates recovery with a health-LED bloom, a faceplate light sweep, a green wave across the rack and a header status pop.

| Change | Full | Reduced | Off |
|---|---|---|---|
| Drawer open / close | Hard-stop spring, rails, thumbscrews & rack sway | Short opacity fade | Snaps immediately |
| LEDs & fans | Live Poisson blinks & load-driven fan spin | Steady lights, fans stopped | Steady lights, fans stopped |
| Sparklines | Smooth scrolling & staggered draw-in | Appear drawn; values still update | Appear drawn |
| Power cycle | Full sequence with bloom, glint & rack wave | Sequence runs without decorative travel | Completes cleanly |

## Responsive behavior

- Unit height, ear width, lid depth, frame thickness and thumbscrew size scale smoothly with the rack width up to 640 px.
- Below 480 px the role subtitle on 1U units drops, padding tightens, readouts narrow and switch ports clip cleanly to two rows; below 380 px 1U vent slots give way to labels.
- The stage clips and fades its top and bottom edges so camera framing of lower drawers never shifts surrounding page layout.

## Related

- `MetricCard` and `Sparkline` show a single KPI or trend without physical rack layout.
