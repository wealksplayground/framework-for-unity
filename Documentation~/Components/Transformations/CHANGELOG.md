# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

#### Enums
- `AxisType` flags enum — selects the axes that `LookAt` and `Shake` keep frozen (`None`, `X`, `Y`, `Z`, `All`).
- `RepeatModeType` enum — repeat mode of the iterative transformations (`None`, `Single`, `Loop`, `PingPong`).

#### Oscillating
- `SinusoidalTransform` — abstract base MonoBehaviour that computes a sine amplitude along a normalized direction each frame, exposing `NormalizedDirection` and `CalculateSinAmplitude()`.
- `SinusoidalPosition` — oscillates the local position around its base value.
- `SinusoidalRotation` — oscillates the local rotation around its base value.
- `SinusoidalScale` — oscillates the local scale around its base value.

#### Targeted (iterative)
- `TargetedTransformTime` — abstract base for iterative transformations that interpolate from a captured origin towards a target over a fixed duration, with optional `AnimationCurve` shaping, `CaptureOrigin()` / `ApplyTransformation(float)` / `SnapToOrigin()` hooks, and a `Completed` event.
- `TargetedTransformSpeed` — abstract base for iterative transformations that move from a captured origin towards a target at a constant speed, with arrival detected by a distance threshold, `CaptureOrigin()` / `MoveStep(bool, float)` / `SnapToOrigin()` hooks, and a `Completed` event.
- `MoveToTargetTime` — moves towards the target position over a fixed duration.
- `MoveToTargetSpeed` — moves towards the target position at a constant speed.
- `RotateToTargetTime` — rotates towards the target rotation over a fixed duration.
- `RotateToTargetSpeed` — rotates towards the target rotation at a constant angular speed.
- `ScaleToTargetTime` — scales towards the target scale over a fixed duration.
- `ScaleToTargetSpeed` — scales towards the target scale at a constant speed.

#### Targeted (continuous)
- `FollowTarget` — continuously follows the target position with smoothing and a world-space offset.
- `LookAt` — continuously rotates towards the target on the axes that are not frozen via `AxisType`.
- `OrbitAround` — continuously orbits around the target at a constant `radius` and angular speed about the configured `direction` axis, tracking the target's current position each frame, with an optional look-at.

#### Dynamic
- `Rotate` — rotates the transform indefinitely around a configurable axis.
- `Translate` — moves the transform indefinitely along a configurable direction at a constant speed.
- `Shake` — softly wanders the transform around its original local position by moving towards random nearby points; driven by the component's enabled state, with original-position restore on disable.

#### Path
- `Path` — holds the ordered waypoint list (`List<Vector3>`), optional Catmull-Rom smoothing blended over the straight polyline, optional closed-loop routing (`IsClosed`), and arc-length sampling (`EvaluatePosition`, `GetWaypointProgress`, `TotalLength`, `WaypointCount`, `Points`) with editor gizmos.
- `FollowPathBase` — abstract base for path followers, with `WaypointReached` / `PathCompleted` events, `RepeatModeType` repetition, optional `orientToPath`, and runtime re-routing via `TrySetTargetPath` without overwriting the Inspector path.
- `FollowPathSpeed` — travels the path at a constant speed.
- `FollowPathTime` — travels the whole path over a fixed duration.

#### Editor
- `PathEditor` — custom Inspector for `Path` that edits the waypoint list, adds waypoints, and lets the user drag them directly in the Scene view.
