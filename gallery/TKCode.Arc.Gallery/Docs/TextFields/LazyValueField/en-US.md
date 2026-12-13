---
title: Lazy value field
summary: A zero-editor-at-rest value field that renders lightweight text while idle and lazily mounts its editor only while editing, built for dense live-polled grids.
---

<Demo name="Preview" />

## When to use

Use `LazyValueField` in high-density parameter grids, industrial HMI/SCADA dashboards, or live diagnostics screens where dozens or hundreds of values are displayed at once, many are refreshed by 1 Hz telemetry polling, and operators edit one value at a time or commit changes in batches.

- **Zero editor at rest**: idle fields contain no `TextBox`, `ScrollViewer`, `FieldMessage`, or swap animation containers; optional `Label` and `Unit` elements are created only when non-empty.
- **Lazy editor mounting**: clicking, pressing Enter/F2/Space, or calling `BeginEdit()` mounts the editor on demand and removes it again on commit, cancel, or container recycling.
- **Batch-save and live-polling safe**: supports `CommitMode="Deferred"` with `IsDirty` / `:dirty`, `Commit()`, and `Revert()`, keeps `AnimateExternalUpdates="False"` by default, and protects active edits or dirty drafts from being overwritten by external telemetry updates.

## When not to use

- **Standard form inputs with validation messages and always-visible text carets**: use `Input` or `NumberField`.
- **Single-field immediate heading/description rename with optimistic async save feedback**: use `InlineEdit`.

## Usage

Bind `Value` (two-way) and optionally set `OriginalValue`, `CommitMode`, `Label`, `Unit`, or `IsReadOnly`. Provide `EditorTemplate` when editing needs a custom control such as `NumberField` or `Switch`.

```xml
<arc:LazyValueField Label="Temperature setpoint"
                    Unit="°C"
                    Value="{Binding Setpoint}"
                    OriginalValue="{Binding SavedSetpoint}"
                    CommitMode="Deferred" />
```

## API reference

<!-- api: LazyValueField -->

## Accessibility

- Uses `LazyFocusRing` for keyboard focus visibility without allocating a focus border while idle.
- Supports `Enter`, `F2`, and `Space` to enter edit mode, `Enter` to commit, and `Escape` to cancel and return focus to the field.
- Reports `AutomationProperties.Name` from `Label` and respects `IsReadOnly`.

## Motion

- `AnimateExternalUpdates` defaults to `False` so 1 Hz polling updates do not trigger blur or slide transitions.
- Subtle frame tint and focus transitions follow `ArcMotionLevel`.

## Responsive behavior

- Designed to stretch cleanly inside `VirtualizingUniformWrapPanel` cells and compact card grids across `Small`, `Medium`, and `Large` `Size` variants.
- Clears transient edit state safely when recycled to a different `DataContext`.

## Related

- `VirtualizingUniformWrapPanel` for responsive virtualized multi-column parameter grids.
- `InlineEdit` for single-field immediate rename with async save-cycle feedback.
- `Input` for general-purpose single-line form fields.
