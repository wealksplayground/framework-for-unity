# Architecture

## Overview

The Transformations module is a catalog of self-contained MonoBehaviour components, organized into four conceptual categories by how they drive a transform:

```
Transformations
    ├── Oscillating   (sine-wave motion)
    │       └── SinusoidalTransform (base)
    │               ├── SinusoidalPosition
    │               ├── SinusoidalRotation
    │               └── SinusoidalScale
    ├── Targeted      (directed towards a target Transform)
    │       ├── Iterative
    │       │       ├── TargetedTransformTime  (duration-based)
    │       │       │       ├── MoveToTargetTime
    │       │       │       ├── RotateToTargetTime
    │       │       │       └── ScaleToTargetTime
    │       │       └── TargetedTransformSpeed (speed-based)
    │       │               ├── MoveToTargetSpeed
    │       │               ├── RotateToTargetSpeed
    │       │               └── ScaleToTargetSpeed
    │       └── Continuous
    │               ├── FollowTarget
    │               ├── LookAt
    │               └── OrbitAround
    ├── Dynamic       (self-contained effects)
    │       ├── Rotate
    │       ├── Translate
    │       └── Shake
    └── Path          (travel along world-space waypoints)
            ├── Path                 (waypoints + arc-length sampling)
            └── FollowPathBase (base)
                    ├── FollowPathSpeed
                    └── FollowPathTime
```

Each component is an independent MonoBehaviour that reads its own Inspector fields and drives the `transform` it is attached to. There is no central manager — components can be freely combined on the same GameObject.

---

## Category organization

- **Oscillating** — periodic motion driven by a sine wave. All three components share the `SinusoidalTransform` base, which owns the wave parameters (`speed`, `offset`, `direction`, `additiveValue`) and exposes `CalculateSinAmplitude()`. Each subclass captures its base value at `Awake` and applies the amplitude to a different transform channel (position, rotation, or scale).
- **Targeted (iterative)** — reach a target's transform and repeat according to a `RepeatModeType`. Two abstract bases capture the shared lifecycle: `TargetedTransformTime` (interpolation over a fixed duration) and `TargetedTransformSpeed` (constant-speed movement with an arrival threshold). Concrete components override the transform-channel hooks.
- **Targeted (continuous)** — run indefinitely with no duration or repeat mode. `FollowTarget`, `LookAt`, and `OrbitAround` each drive the transform every frame towards the target and never "complete".
- **Dynamic** — self-contained effects that need no target. `Rotate` spins indefinitely; `Translate` moves indefinitely along a direction at a constant speed; `Shake` softly wanders towards random nearby points and restores the original position.
- **Path** — travel along an ordered set of world-space waypoints. `Path` owns the waypoint list (`List<Vector3>`) and samples it by arc length; `FollowPathBase` and its `FollowPathSpeed` / `FollowPathTime` subclasses advance a normalized parameter along that curve.

---

## Iterative base classes

The two iterative bases follow the **template method** pattern: the base owns the Unity lifecycle and repeat logic, while subclasses supply the transform-specific steps.

### TargetedTransformTime

| Hook | Responsibility |
|---|---|
| `CaptureOrigin()` | Capture the starting value (position / rotation / scale). |
| `ApplyTransformation(float t)` | Interpolate between the captured origin and the target at normalized progress `t`. |
| `SnapToOrigin()` | Reset the transform to the captured origin (used by `Loop`). |

The base advances `elapsedTime`, computes `t = elapsedTime / duration` (optionally remapped by `curve`), inverts it while `reversing`, and calls `ApplyTransformation`.

### TargetedTransformSpeed

| Hook | Responsibility |
|---|---|
| `CaptureOrigin()` | Capture the starting value. |
| `MoveStep(bool towardOrigin, float maxDelta)` | Move one step towards the destination; return `true` when within `Threshold`. |
| `SnapToOrigin()` | Reset the transform to the captured origin (used by `Loop`). |

The base computes `maxDelta = speed * Time.deltaTime` each frame and delegates the actual movement to `MoveStep`.

---

## Path sampling and followers

The `Path` category separates the *route* from the *follower*.

### Path

`Path` stores an ordered `List<Vector3>` (world-space positions) and turns it into a curve that can be sampled by **arc length**:

- **Raw curve** — for a segment between `P[i]` and `P[i+1]` with local parameter `u`, the raw point is `Vector3.Lerp(P[i], P[i+1], u)` (linear). When `smoothPath` is enabled it is blended with a Catmull-Rom evaluation of `P[i-1]..P[i+2]` (indices wrap for closed paths and are clamped at the ends for open paths) by `smoothAmount`, so `smoothAmount = 0` stays on the straight polyline and `smoothAmount = 1` follows the full spline.
- **Arc-length LUT** — the raw curve is sampled at a fixed `SAMPLES_PER_SEGMENT` (16) per segment into a cached lookup table of positions and accumulated distances. `TotalLength` is the last accumulated distance, and `EvaluatePosition(t)` finds the LUT interval where `t * TotalLength` falls and interpolates linearly. Because the parameter is arc length, a constant progress rate produces a constant travel speed regardless of waypoint spacing or curvature.
- **Waypoint mapping** — each original waypoint `i` lands on LUT sample `i * SAMPLES_PER_SEGMENT`, so `GetWaypointProgress(i)` returns its normalized arc-length `t`, which the followers use to detect waypoint crossings.
- The LUT lives in serialized, hidden fields, so it persists with the component. `OnValidate` rebuilds it immediately whenever the path is edited in the editor, and `Awake` rebuilds it at runtime only when it is empty; the getters never rebuild it and fall back to `transform.position` while the LUT is empty. Fewer than two waypoints yields `TotalLength = 0` and a degenerate evaluation.

### FollowPathBase

`FollowPathBase` follows the **template method** pattern like the iterative bases: it owns the lifecycle, waypoint-event detection, orientation, and repeat logic, while subclasses only supply `GetProgressDelta()`.

| Hook | Responsibility |
|---|---|
| `GetProgressDelta()` | How much the normalized arc-length `progress` advances this frame. |
| `HasValidConfiguration()` | Whether the Inspector settings let the follower move. Optional: the base checks its own. |

Each frame it advances `progress` (negated while `reversing` for `PingPong`), fires `WaypointReached` for every waypoint whose `GetWaypointProgress` was crossed in the travel direction, samples `EvaluatePosition(Mathf.Clamp01(progress))`, optionally orients the transform with `Quaternion.LookRotation` towards the displacement, and applies the boundary rules for the active `RepeatModeType`. `FollowPathSpeed` divides `speed * Time.deltaTime` by `ActivePath.TotalLength`; `FollowPathTime` divides `Time.deltaTime` by `duration`.

`activePath` starts as the Inspector `path`, but `TrySetTargetPath` swaps it at runtime **without** touching the serialized field, so the editor route is preserved. Both `Awake` and `TrySetTargetPath` check `HasValidConfiguration` first, so a follower with invalid settings never moves. One without an Inspector path starts with the first path that it receives.

---

## Class hierarchy

```mermaid
classDiagram
    class SinusoidalTransform {
        <<abstract>>
        -float speed
        -float offset
        -Vector3 direction
        -bool additiveValue
        #NormalizedDirection Vector3
        #CalculateSinAmplitude() float
    }

    class SinusoidalPosition
    class SinusoidalRotation
    class SinusoidalScale

    class TargetedTransformTime {
        <<abstract>>
        +Completed Action
        -Transform target
        -RepeatModeType repeatMode
        -float duration
        -bool useCurve
        -AnimationCurve curve
        #Target Transform
        #CaptureOrigin()*
        #ApplyTransformation(t)*
        #SnapToOrigin()*
    }

    class TargetedTransformSpeed {
        <<abstract>>
        +Completed Action
        -Transform target
        -RepeatModeType repeatMode
        -float speed
        -float threshold
        #Target Transform
        #Threshold float
        #CaptureOrigin()*
        #MoveStep(towardOrigin, maxDelta)* bool
        #SnapToOrigin()*
    }

    class MoveToTargetTime
    class RotateToTargetTime
    class ScaleToTargetTime
    class MoveToTargetSpeed
    class RotateToTargetSpeed
    class ScaleToTargetSpeed

    class FollowTarget {
        <<MonoBehaviour>>
    }
    class LookAt {
        <<MonoBehaviour>>
    }
    class OrbitAround {
        <<MonoBehaviour>>
    }
    class Rotate {
        <<MonoBehaviour>>
    }
    class Translate {
        <<MonoBehaviour>>
    }
    class Shake {
        <<MonoBehaviour>>
    }

    class Path {
        <<MonoBehaviour>>
        -List~Vector3~ points
        -bool smoothPath
        -float smoothAmount
        -bool closedPath
        +WaypointCount int
        +Points IReadOnlyList~Vector3~
        +TotalLength float
        +IsClosed bool
        +EvaluatePosition(t) Vector3
        +GetWaypointProgress(index) float
    }

    class FollowPathBase {
        <<abstract>>
        +WaypointReached Action~int~
        +PathCompleted Action
        -Path path
        -RepeatModeType repeatMode
        -bool orientToPath
        -float rotationSpeed
        #ActivePath Path
        #GetProgressDelta()* float
        #HasValidConfiguration() bool
        +TrySetTargetPath(newPath) bool
    }

    class FollowPathSpeed
    class FollowPathTime

    SinusoidalTransform <|-- SinusoidalPosition
    SinusoidalTransform <|-- SinusoidalRotation
    SinusoidalTransform <|-- SinusoidalScale

    TargetedTransformTime <|-- MoveToTargetTime
    TargetedTransformTime <|-- RotateToTargetTime
    TargetedTransformTime <|-- ScaleToTargetTime
    TargetedTransformSpeed <|-- MoveToTargetSpeed
    TargetedTransformSpeed <|-- RotateToTargetSpeed
    TargetedTransformSpeed <|-- ScaleToTargetSpeed

    FollowPathBase <|-- FollowPathSpeed
    FollowPathBase <|-- FollowPathTime
    FollowPathBase ..> Path
```

---

## Lifecycle

The iterative targeted transformations share a common lifecycle:

```
Awake()
    ├── validate target, duration/speed and repeat mode
    ├── CaptureOrigin()           ← records the starting value (only if valid)
    └── reset transient state      ← elapsedTime = 0, reversing = false

Update()
    ├── return early until initialized (invalid setup leaves the component inert)
    ├── advance progress (time or distance)
    ├── ApplyTransformation(t)  /  MoveStep(...)
    └── on cycle/arrival end → HandleArrival()
```

`HandleArrival` branches on the repeat mode and then raises `Completed`:

- **Single** — disable the component (`enabled = false`).
- **Loop** — restart from the origin (`elapsedTime = 0` / `SnapToOrigin`) and continue.
- **PingPong** — toggle the `reversing` flag so the next cycle runs in the opposite direction.

The `Dynamic` components follow the same Unity-lifecycle discipline: `Shake` captures its original position and picks its first target point each time `OnEnable` runs, moves towards the current target in `Update`, and restores the original position in `OnDisable`.

---

## Design decisions

### Why two iterative bases instead of one?

Duration-based and speed-based iteration measure progress differently — one advances a normalized `[0, 1]` clock, the other closes a physical distance until within a threshold. Splitting them into `TargetedTransformTime` and `TargetedTransformSpeed` keeps each `Update` loop small and lets the concrete `MoveTo` / `RotateTo` / `ScaleTo` components override only the three hooks that actually differ per transform channel.

### Why capture the origin at Awake?

Iterative targeted transformations interpolate *from* a fixed origin. Capturing it once at `Awake` (after validating the target and timing) guarantees a stable start point across `Loop` and `PingPong` cycles, and lets `SnapToOrigin` restore it deterministically.

### Why is Shake's original position restored in OnDisable?

`Shake` continuously overwrites `transform.localPosition`. Restoring the captured `originalPosition` in `OnDisable` ensures the transform never gets left at an arbitrary wander offset when the component is disabled.

### Why sample paths by arc length instead of raw parameter?

A raw per-segment parameter would make a follower speed up over long segments and slow down over short ones, and curvature would distort it further. Sampling the curve into an arc-length lookup table decouples the parameter `t` from segment spacing, so `FollowPathSpeed` moves at a genuinely constant speed and `FollowPathTime` spends time proportional to distance across the whole route.

### Why does TrySetTargetPath not overwrite the Inspector path?

The serialized `path` is the designer's authored route. Runtime code often needs to redirect a follower onto another path. Keeping `activePath` separate from the serialized `path` lets `TrySetTargetPath` re-route without destroying the Inspector reference. To go back to the original route, call `TrySetTargetPath` again with it.
