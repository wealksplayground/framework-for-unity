# Architecture

## Overview

`ObjectInspector` is a **pure C# class** — no `MonoBehaviour`, no `ScriptableObject`. It owns no clock and must be driven manually from a `MonoBehaviour` by calling `Update(Time.deltaTime)` each frame, after feeding it navigation input through `SetRotationOffset`, `SetZoomOffset`, and `SetPanOffset`.

The inspector moves a single `Transform` through three phases: it eases the object **in** from its original pose to a fixed inspection anchor, **holds** it there while consuming rotate/zoom/pan input, and eases it **out** back to the original pose. A small `InspectorState` enum drives which phase runs each frame. All tunables — allowed navigation, transition duration, smoothing factors, clamp ranges, and axis inversion — live in the injected `InspectorConfiguration`.

---

## Class Structure

```mermaid
classDiagram
    direction TB

    class ObjectInspector {
        +event Action OnInspectionStarted
        +event Action OnInspectionFinished
        +InspectorState State
        -InspectorConfiguration configuration
        -InspectorState state
        -float transition
        +SetRotationOffset(Vector2)
        +SetZoomOffset(float)
        +SetPanOffset(Vector2)
        +StartInspection(Transform, Vector3, Quaternion, Vector3)
        +EndInspection()
        +Update(float)
    }

    class InspectorConfiguration {
        <<Serializable>>
        +InspectNavigation Navigation
        +float TransitionDuration
        +float RotationSmooth
        +float ZoomSmooth
        +float PanSmooth
        +InspectorRange? RotationXRange
        +InspectorRange? RotationYRange
        +InspectorRange PanXRange
        +InspectorRange PanYRange
        +InspectorRange ScaleRange
        +bool InvertRotationYAxis
        +bool InvertRotationXAxis
    }

    class InspectorRange {
        <<Serializable>>
        +InspectorRange(float min, float max)
        +float Min
        +float Max
        +Clamp(float) float
    }

    class InspectNavigation {
        <<Flags>>
        None
        Rotate
        Zoom
        Pan
    }

    class InspectorState {
        <<enum>>
        None
        StartInspection
        Inspecting
        FinishInspection
    }

    ObjectInspector --> InspectorConfiguration : configured by
    ObjectInspector --> InspectorState : runs
    InspectorConfiguration --> InspectNavigation : allows
    InspectorConfiguration --> InspectorRange : clamps with
```

---

## The Three Pose Sets

The inspector tracks three groups of pose fields over the same object:

- **`object*`** (`objectPosition`, `objectRotation`, `objectScale`) — the object's **original** pose (world position and rotation, local scale), captured in `StartInspection`. This is where the object returns to when the inspection ends.
- **`inspect*`** (`inspectPosition`, `inspectRotation`, `inspectScale`) — the **inspection anchor** during ease-in, then reused at `EndInspection` to store the object's **current pose** as the ease-out origin.
- **`target*`** (`targetPosition`, `targetRotation`, `targetScale`) — the **desired** interactive pose accumulated from navigation input while inspecting; the object smooth-follows it each frame.

---

## State Flow

```
None ──StartInspection()──> StartInspection ──(transition complete)──> Inspecting
                                                                          │
                                                            EndInspection()│
                                                                          ▼
None <──(transition complete)── FinishInspection
```

`EndInspection()` can also be called during `StartInspection`: the object returns from the pose that it has at that moment.

Any phase other than `None` also has an **abort** path: if `Update` or `EndInspection` finds the inspected object has been destroyed, it returns straight to `None` and raises `OnInspectionFinished`, so a half-finished inspection never leaves the consumer waiting on an event that would otherwise never fire.

- **StartInspection** — `transition` climbs from `0` to `configuration.TransitionDuration`; the pose is `Lerp(original, anchor, t)`.
- **Inspecting** — the offsets fed through `SetRotationOffset`, `SetZoomOffset`, and `SetPanOffset` accumulate into the `target*` pose (only for enabled flags, clamped by the configured ranges), and the object eases toward it using the per-channel smoothing rates. The easing is framerate-independent exponential smoothing (`1 - exp(-smooth * deltaTime)`), so the interpolation factor stays bounded in `[0, 1]` and the object converges on the target without overshoot regardless of frame rate.
- **FinishInspection** — `transition` falls back to `0`; the pose is `Lerp(original, currentPose, t)`, so at `t = 1` it sits exactly on the current pose and at `t = 0` it lands on the original.

---

## Design Decisions

### Why capture the current pose on exit?

During inspection the object drifts away from the anchor as the player rotates, zooms, or pans it. If the ease-out interpolated from the anchor, the first frame would snap the object back to the anchor before easing home. Capturing the object's **current** pose at `EndInspection` and easing from there keeps the return continuous.

### Why guard the transition duration?

`transition / configuration.TransitionDuration` divides by a caller-supplied value. When the duration is `0` or less the division is skipped and the phase resolves instantly — ease-in lands on the anchor, ease-out lands on the original pose — instead of producing `NaN`.

### Why fire `OnInspectionFinished` when the object is destroyed?

If the inspected object is destroyed mid-inspection, continuing would dereference a destroyed transform. Rather than cancel silently, `Update` and `EndInspection` abort to `None` and raise `OnInspectionFinished`. A silent cancellation would leave a possession manager (or any consumer that stows state at `StartInspection` and restores it at `OnInspectionFinished`) stuck — for example owning a pawn it never unpossesses. Firing the finished event guarantees the inspection's lifecycle always closes symmetrically.

### Why framerate-independent, bounded smoothing?

The interactive ease toward the `target*` pose uses `1 - exp(-smooth * deltaTime)` instead of a raw `smooth * deltaTime` factor. The exponential form keeps the perceived smoothing constant across frame rates and keeps the interpolation factor inside `[0, 1]`, so a large `deltaTime` (a hitch, or a low frame rate) can never produce a factor above `1` and overshoot the target.

### Why bitwise flag checks instead of `Enum.HasFlag`?

`Enum.HasFlag` boxes its operands on Unity's Mono/IL2CPP runtime, allocating every call. Because the flags are tested every frame while inspecting, the checks use `(configuration.Navigation & flag) != 0` to stay allocation-free in the hot path.

### Why not MonoBehaviour?

Keeping the inspector a pure class makes it testable, composable, and lifecycle-agnostic. Because it has no internal clock, a single `MonoBehaviour` wrapper in the consuming project can drive it from whatever loop and input source are appropriate for that context.
