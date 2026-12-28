# API Reference

## Oscillating

### SinusoidalTransform

```csharp
public abstract class SinusoidalTransform : MonoBehaviour
```

Base MonoBehaviour for sinusoidal oscillations. Computes a sine amplitude along a normalized direction every frame; concrete components apply it to position, rotation, or scale.

| Inspector Field | Type | Description |
|---|---|---|
| `speed` | `float` | Phase advance per second (degrees/second) of the sine wave. |
| `offset` | `float` | Amplitude the sine value is scaled by. |
| `direction` | `Vector3` | Oscillation direction; normalized and cached at `Awake`. |
| `additiveValue` | `bool` | When enabled, remaps the sine output to the `[0, offset]` range instead of `[-offset, offset]`. |

| Protected Member | Description |
|---|---|
| `NormalizedDirection` | `Vector3` — normalized oscillation direction, cached at `Awake`. |
| `CalculateSinAmplitude()` | `float` — advances the internal phase and returns the current sine amplitude scaled by `offset`. |

---

### SinusoidalPosition

```csharp
public sealed class SinusoidalPosition : SinusoidalTransform
```

Oscillates the local position around its base value following a sine wave. Captures `transform.localPosition` at `Awake` and offsets it each frame by `CalculateSinAmplitude() * NormalizedDirection`.

---

### SinusoidalRotation

```csharp
public sealed class SinusoidalRotation : SinusoidalTransform
```

Oscillates the local rotation around its base value following a sine wave. Captures `transform.localRotation` at `Awake` and applies an Euler offset along `NormalizedDirection` each frame.

---

### SinusoidalScale

```csharp
public sealed class SinusoidalScale : SinusoidalTransform
```

Oscillates the local scale around its base value following a sine wave. Captures `transform.localScale` at `Awake` and offsets it each frame by `CalculateSinAmplitude() * NormalizedDirection`.

---

## Targeted (iterative)

### TargetedTransformTime

```csharp
public abstract class TargetedTransformTime : MonoBehaviour
```

Base for iterative transformations that interpolate from a captured origin towards a target over a fixed duration. Repetition is governed by `RepeatModeType`, and progress can be shaped through an optional `AnimationCurve`.

| Member | Type | Description |
|---|---|---|
| `Completed` | `event Action` | Raised on each arrival: once in `Single`, in every cycle of `Loop`, and at both ends in `PingPong`. |

| Inspector Field | Type | Description |
|---|---|---|
| `target` | `Transform` | The transform the transformation is directed towards. |
| `repeatMode` | `RepeatModeType` | Repeat behaviour (`None`, `Single`, `Loop`, `PingPong`). |
| `duration` | `float` | Time in seconds to interpolate from origin to target. Must be greater than zero. |
| `useCurve` | `bool` | When enabled, remaps normalized progress through `curve`. |
| `curve` | `AnimationCurve` | Optional curve used to shape progress when `useCurve` is enabled. |

| Protected Member | Description |
|---|---|
| `Target` | `Transform` — the target the transformation is directed towards. |
| `CaptureOrigin()` | Abstract. Captures the origin value from which the interpolation starts. |
| `ApplyTransformation(float t)` | Abstract. Applies the interpolation between origin and target at normalized progress `t`. |
| `SnapToOrigin()` | Abstract. Snaps the transform back to the captured origin. |

---

### TargetedTransformSpeed

```csharp
public abstract class TargetedTransformSpeed : MonoBehaviour
```

Base for iterative transformations that move from a captured origin towards a target at a constant speed. Repetition is governed by `RepeatModeType`, and arrival is detected once the remaining distance falls within `threshold`.

| Member | Type | Description |
|---|---|---|
| `Completed` | `event Action` | Raised on each arrival: once in `Single`, in every cycle of `Loop`, and at both ends in `PingPong`. |

| Inspector Field | Type | Description |
|---|---|---|
| `target` | `Transform` | The transform the transformation is directed towards. |
| `repeatMode` | `RepeatModeType` | Repeat behaviour (`None`, `Single`, `Loop`, `PingPong`). |
| `speed` | `float` | Constant speed of the movement. Must be greater than zero. |
| `threshold` | `float` | Distance tolerance used to consider the target reached. |

| Protected Member | Description |
|---|---|
| `Target` | `Transform` — the target the transformation is directed towards. |
| `Threshold` | `float` — distance tolerance used to consider the target reached. |
| `CaptureOrigin()` | Abstract. Captures the origin value from which the movement starts. |
| `MoveStep(bool towardOrigin, float maxDelta)` | Abstract. Moves a single step towards the destination; returns `true` when the destination is reached within `Threshold`. |
| `SnapToOrigin()` | Abstract. Snaps the transform back to the captured origin. |

---

| Component | Base | Description |
|---|---|---|
| `MoveToTargetTime` | `TargetedTransformTime` | Moves towards the target position over a fixed duration (`Vector3.Lerp`). |
| `MoveToTargetSpeed` | `TargetedTransformSpeed` | Moves towards the target position at a constant speed (`Vector3.MoveTowards`). |
| `RotateToTargetTime` | `TargetedTransformTime` | Rotates towards the target rotation over a fixed duration (`Quaternion.Slerp`). |
| `RotateToTargetSpeed` | `TargetedTransformSpeed` | Rotates towards the target rotation at a constant angular speed (`Quaternion.RotateTowards`). |
| `ScaleToTargetTime` | `TargetedTransformTime` | Scales towards the target local scale over a fixed duration (`Vector3.Lerp`). |
| `ScaleToTargetSpeed` | `TargetedTransformSpeed` | Scales towards the target local scale at a constant speed (`Vector3.MoveTowards`). |

---

## Targeted (continuous)

### FollowTarget

```csharp
public sealed class FollowTarget : MonoBehaviour
```

Continuously follows the target position with smoothing, keeping a configurable world-space offset. Runs in `LateUpdate` using `Vector3.SmoothDamp`.

| Inspector Field | Type | Description |
|---|---|---|
| `target` | `Transform` | The transform to follow. |
| `offset` | `Vector3` | World-space offset kept from the target position. |
| `smoothTime` | `float` | Approximate time to reach the target; larger values follow more slowly. |

---

### LookAt

```csharp
public sealed class LookAt : MonoBehaviour
```

Continuously rotates the transform towards the target at a constant angular speed, restricted by the axes frozen via `AxisType`.

| Inspector Field | Type | Description |
|---|---|---|
| `target` | `Transform` | The transform to look at. |
| `freezeAxis` | `AxisType` | Axes (`X`, `Y`, `Z`) frozen at their current angle; the remaining axes rotate towards the target. |
| `rotationSpeed` | `float` | Maximum rotation speed in degrees/second. |

---

### OrbitAround

```csharp
public sealed class OrbitAround : MonoBehaviour
```

Continuously orbits the transform around the target at a constant radius and angular speed, tracking the target's current position.

| Inspector Field | Type | Description |
|---|---|---|
| `target` | `Transform` | The transform to orbit around. |
| `direction` | `Vector3` | Orbit axis; normalized before use. |
| `radius` | `float` | Distance from the target kept constant throughout the orbit. |
| `angularSpeed` | `float` | Orbit speed in degrees/second. |
| `lookAtTarget` | `bool` | When enabled, keeps the transform facing the target while orbiting. |

---

## Dynamic

### Rotate

```csharp
public sealed class Rotate : MonoBehaviour
```

Rotates the transform indefinitely around a configurable axis at a constant angular speed, in the selected `Space`.

| Inspector Field | Type | Description |
|---|---|---|
| `speed` | `float` | Rotation speed in degrees/second. |
| `direction` | `Vector3` | Rotation axis; normalized before use. |
| `space` | `Space` | `UnityEngine.Space` in which the rotation is applied (`Self` or `World`). |

---

### Translate

```csharp
public sealed class Translate : MonoBehaviour
```

Translates the transform indefinitely along a configurable direction at a constant linear speed, in the selected `Space`.

| Inspector Field | Type | Description |
|---|---|---|
| `speed` | `float` | Translation speed in units/second. |
| `direction` | `Vector3` | Translation direction; normalized before use. |
| `space` | `Space` | `UnityEngine.Space` in which the translation is applied (`Self` or `World`). |

---

### Shake

```csharp
public sealed class Shake : MonoBehaviour
```

Softly wanders the transform around its original local position by picking random nearby target points and moving smoothly towards them. The effect is controlled by the component's enabled state: it starts on enable and restores the original local position on disable.

| Inspector Field | Type | Description |
|---|---|---|
| `intensity` | `float` | Maximum displacement radius of the random target points relative to the origin. |
| `speed` | `float` | Displacement speed in units/second towards the current target point. |
| `frozenAxis` | `AxisType` | Axes (`X`, `Y`, `Z`) locked to zero offset during the wander. |

Enable or disable the component to start or stop the effect (`shake.enabled = true/false`).

---

## Path

### Path

```csharp
public sealed class Path : MonoBehaviour
```

Defines an ordered set of world-space waypoints and samples them as a continuous curve parameterized by arc length, so a constant increment of `t` maps to a constant travelled distance. Optionally blends the straight polyline with a Catmull-Rom spline for a smooth route. When `IsClosed` is enabled the last waypoint connects back to the first, producing a seamless loop. Draws editor gizmos.

| Inspector Field | Type | Description |
|---|---|---|
| `points` | `List<Vector3>` | Ordered list of world-space waypoints. |
| `smoothPath` | `bool` | When enabled, blends the straight polyline with a Catmull-Rom spline. |
| `smoothAmount` | `float` | `[0, 1]` blend factor between the straight polyline (`0`) and the Catmull-Rom spline (`1`). |
| `closedPath` | `bool` | When enabled, connects the last waypoint back to the first, forming a closed loop. |

| Public Member | Type | Description |
|---|---|---|
| `WaypointCount` | `int` | Number of waypoints that make up the path (`0` when unassigned). |
| `Points` | `IReadOnlyList<Vector3>` | The read-only list of waypoints, in order. |
| `TotalLength` | `float` | Total arc length of the sampled curve, in world units; `0` when fewer than two waypoints exist. |
| `IsClosed` | `bool` | `true` when the last waypoint connects back to the first, forming a closed loop. |
| `EvaluatePosition(float t)` | `Vector3` | Evaluates the world-space position at the arc-length parameter `t` in `[0, 1]`. Returns the single waypoint or `transform.position` when fewer than two exist. |
| `GetWaypointProgress(int index)` | `float` | Returns the arc-length `t` in `[0, 1]` that corresponds to the original waypoint at `index`, for waypoint-crossing detection. |

Sampling builds a cached arc-length lookup table (`16` samples per segment) from the raw curve; when `smoothPath` is enabled each sample blends `Vector3.Lerp` (linear) with a Catmull-Rom evaluation (wrapping indices for closed paths, clamped at the ends for open paths) by `smoothAmount`. When `closedPath` is enabled the LUT includes an extra closing segment from the last waypoint back to the first. The table lives in serialized, hidden fields and is rebuilt by `OnValidate` whenever the path is edited in the editor; at runtime `Awake` rebuilds it only when it is empty.

Gizmos (`OnDrawGizmos`): draws a sphere at each waypoint, gray lines between consecutive waypoints (plus a closing line when `IsClosed` is enabled) to show their order, and — when `smoothPath` is enabled — a cyan polyline sampled from `EvaluatePosition` to preview the actual smoothed route (including the closing segment when applicable).

---

### FollowPathBase

```csharp
public abstract class FollowPathBase : MonoBehaviour
```

Base for followers that travel along a `Path` by advancing an arc-length parameter every frame. Repetition is governed by `RepeatModeType`, waypoint crossings raise `WaypointReached`, and a finished pass raises `PathCompleted`. Closed paths (see `Path.IsClosed`) are fully supported: `RepeatModeType.Loop` produces a seamless loop and `RepeatModeType.PingPong` traverses the closed route forward then retraces it in reverse.

| Member | Type | Description |
|---|---|---|
| `WaypointReached` | `event Action<int>` | Raised with the waypoint index each time a waypoint is crossed in the travel direction. |
| `PathCompleted` | `event Action` | Raised when the follower reaches the end of the path in a forward pass. The return of a `PingPong` does not raise it. |

| Inspector Field | Type | Description |
|---|---|---|
| `path` | `Path` | The path assigned in the Inspector. Never overwritten by `TrySetTargetPath`. |
| `repeatMode` | `RepeatModeType` | Repeat behaviour (`None`, `Single`, `Loop`, `PingPong`). |
| `orientToPath` | `bool` | When enabled, orients the transform towards the direction of travel via `Quaternion.LookRotation`. |
| `rotationSpeed` | `float` | Maximum orientation speed in degrees/second. Must be greater than zero when `orientToPath` is enabled. |

| Member | Description |
|---|---|
| `ActivePath` | `Path` — the path currently being traversed (protected). |
| `GetProgressDelta()` | Abstract. Amount the arc-length parameter advances this frame, in the `[0, 1]` space (protected). |
| `TrySetTargetPath(Path newPath)` | `bool` — overrides the traversed path at runtime **without** modifying the Inspector `path`, and restarts from the beginning. Returns `false` and logs an error when `newPath` is `null` or has fewer than two waypoints, or when `HasValidConfiguration()` returns `false`. |
| `HasValidConfiguration()` | Virtual. Whether the Inspector settings let the follower move; logs an error for the first invalid one (protected). `FollowPathBase` checks `repeatMode` and `rotationSpeed`, `FollowPathSpeed` adds `speed` and `FollowPathTime` adds `duration`. |

---

| Component | Base | Description |
|---|---|---|
| `FollowPathSpeed` | `FollowPathBase` | Travels the path at a constant `speed` (units/second); arrival time depends on the path length. |
| `FollowPathTime` | `FollowPathBase` | Travels the whole path over a fixed `duration` (seconds), regardless of its length. |

### FollowPathSpeed

```csharp
public sealed class FollowPathSpeed : FollowPathBase
```

| Inspector Field | Type | Description |
|---|---|---|
| `speed` | `float` | Constant travel speed in units/second. Must be greater than zero. |

### FollowPathTime

```csharp
public sealed class FollowPathTime : FollowPathBase
```

| Inspector Field | Type | Description |
|---|---|---|
| `duration` | `float` | Time in seconds to complete the whole path. Must be greater than zero. |

---

## Enums

### AxisType

```csharp
[Flags]
public enum AxisType
```

Bit-flag enum used to select the axes that a component keeps frozen (`LookAt.freezeAxis` and `Shake.frozenAxis`). Multiple axes can be combined using the bitwise OR operator.

| Value | Description |
|---|---|
| `None` | No axis selected; all the axes stay free. |
| `X` | The X axis. |
| `Y` | The Y axis. |
| `Z` | The Z axis. |
| `All` | All axes selected (`X | Y | Z`); every axis is frozen, so there is no motion. |

---

### RepeatModeType

```csharp
public enum RepeatModeType
```

Repeat mode of the iterative transformations that are directed towards a target.

| Value | Description |
|---|---|
| `None` | The transformation is not executed. |
| `Single` | Advances up to the target and then stops. |
| `Loop` | On reaching the target, restores the original value and repeats. |
| `PingPong` | On reaching the target, returns to the origin and repeats. |
