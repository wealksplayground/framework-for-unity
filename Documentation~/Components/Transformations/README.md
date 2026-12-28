# Transformations

A catalog of ready-to-use transform behaviors for Unity, fully configurable from the Inspector. Add oscillating motion, target-directed movement, or dynamic effects to any GameObject — all without writing a single line of code.

---

## Features

- **Rich transform catalog** — ready-to-use components across four categories:
  - **Oscillating** — sine-wave motion applied to position, rotation, or scale:
    - `SinusoidalPosition` — oscillates the local position around its base value.
    - `SinusoidalRotation` — oscillates the local rotation around its base value.
    - `SinusoidalScale` — oscillates the local scale around its base value.
  - **Targeted (iterative)** — reach a target's transform, driven by `RepeatModeType` (Single / Loop / PingPong), with a duration-based (`*Time`, `AnimationCurve`) or a speed-based (`*Speed`, arrival threshold) variant:
    - `MoveToTargetTime` / `MoveToTargetSpeed` — move towards the target position.
    - `RotateToTargetTime` / `RotateToTargetSpeed` — rotate towards the target rotation.
    - `ScaleToTargetTime` / `ScaleToTargetSpeed` — scale towards the target scale.
  - **Targeted (continuous)** — run indefinitely, driven by speed / smoothing:
    - `FollowTarget` — smoothly follows the target position with a world-space offset.
    - `LookAt` — continuously rotates towards the target on the axes that are not frozen.
    - `OrbitAround` — orbits around the target at a constant radius and angular speed.
  - **Dynamic** — self-contained effects:
    - `Rotate` — rotates indefinitely around a configurable axis.
    - `Translate` — moves indefinitely along a configurable direction at a constant speed.
    - `Shake` — softly wanders around its original local position toward random nearby points; driven by the component's enabled state and restores the original position on disable.
  - **Path** — travel along an ordered set of world-space waypoints, sampled by arc length:
    - `FollowPathSpeed` — travels the path at a constant speed.
    - `FollowPathTime` — travels the whole path over a fixed duration.

- **Repeat modes** — iterative targeted transformations and path followers support `Single` (reach and stop), `Loop` (restore origin and repeat), and `PingPong` (bounce between origin and target).
- **Arc-length paths** — `Path` samples its waypoints by arc length, so a constant progress rate yields a constant travel speed, with optional Catmull-Rom smoothing blended over the straight polyline.
- **Path events** — path followers raise `WaypointReached` when a waypoint is crossed and `PathCompleted` at the end of a pass, and can be re-routed at runtime with `TrySetTargetPath` without overwriting the Inspector path.
- **Curve shaping** — duration-based targeted transformations accept an optional `AnimationCurve` to shape progress.
- **Axis restriction** — `AxisType` flags freeze the axes that a `LookAt` rotation, or a `Shake` offset, must not affect.
- **Completion event** — iterative targeted transformations raise `Completed` each time they arrive: once in `Single`, in every cycle of `Loop`, and at both ends in `PingPong`.

---

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 or later |

---

## Quick Start

### 1. Add a transformation component

Select a GameObject in the Hierarchy and add any component via **Add Component → Wealk's Playground → Transformations** (e.g. **Sinusoidal Position**, **Move To Target Time**, or **Shake**).

### 2. Configure it in the Inspector

Set the exposed fields — oscillation speed and direction, a target transform, a repeat mode, duration or speed, etc. Most components work out of the box with no code.

### 3. Drive components from code

Some components expose runtime hooks. `Shake` is controlled purely through the component's enabled state — enable it to start the wander effect and disable it to stop and restore the original local position:

```csharp
using WealksPlayground.Components.Transformations.Runtime;
using UnityEngine;

public class ShakeExample : MonoBehaviour {
    [SerializeField] private Shake shake;

    public void StartEffect() => shake.enabled = true;  // starts from the current position
    public void StopEffect()  => shake.enabled = false; // restores the original local position
}
```

### 4. React to a targeted transformation finishing

```csharp
using WealksPlayground.Components.Transformations.Runtime;
using UnityEngine;

public class ArrivalExample : MonoBehaviour {
    [SerializeField] private MoveToTargetTime move;

    private void OnEnable()  => move.Completed += HandleArrived;
    private void OnDisable() => move.Completed -= HandleArrived;

    private void HandleArrived() => Debug.Log("Reached the target.");
}
```

---

## Documentation

- [Getting Started](Documentation/GettingStarted.md) — add and configure components step by step.
- [API Reference](Documentation/API.md) — full public API documentation.
- [Architecture](Documentation/Architecture.md) — design overview and class diagram.
- [FAQ](Documentation/FAQ.md) — common questions and answers.
- [Samples](Documentation/Samples.md) — what the module's samples contain.

---

## License

MIT — see [LICENSE.md](LICENSE.md).
