# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `Interpolator` class — key-based manager driving interpolations from `Update` and `FixedUpdate`.
- `InterpolationTimeType` enum — `DeltaTime` and `FixedDeltaTime` selectors.
- `InterpolationConfiguration<T>` — shared POCO with `Key`, `OnInterpolation`, and `OnComplete`.
- `TimeInterpolationConfiguration` — `Duration`, optional `AnimationCurve`, and `ClampCurveResult`.
- `SpeedInterpolationConfiguration` — `Speed` and `Threshold`.
- `SmoothDampInterpolationConfiguration` — `SmoothTime`, `MaxSpeed`, and `Threshold`.
- `FloatLerpInterpolation` — `Mathf.LerpUnclamped` over a fixed duration.
- `FloatLerpAngleInterpolation` — angle Lerp along the shortest arc, with 360° wrap-around support.
- `FloatMoveTowardsInterpolation` — `Mathf.MoveTowards` at constant speed.
- `FloatSmoothDampInterpolation` — `Mathf.SmoothDamp` with velocity tracking.
- `IntLerpInterpolation` — `Mathf.LerpUnclamped` over a fixed duration, rounded to the nearest int.
- `IntMoveTowardsInterpolation` — `Mathf.MoveTowards` at constant speed, rounded to the nearest int.
- `IntSmoothDampInterpolation` — `Mathf.SmoothDamp` with velocity tracking, rounded to the nearest int.
- `Vector2LerpInterpolation` — `Vector2.LerpUnclamped` over a fixed duration.
- `Vector2MoveTowardsInterpolation` — `Vector2.MoveTowards` at constant speed.
- `Vector2SmoothDampInterpolation` — `Vector2.SmoothDamp` with velocity tracking.
- `Vector3LerpInterpolation` — `Vector3.LerpUnclamped` over a fixed duration.
- `Vector3SlerpInterpolation` — `Vector3.SlerpUnclamped` over a fixed duration.
- `Vector3MoveTowardsInterpolation` — `Vector3.MoveTowards` at constant speed.
- `Vector3SmoothDampInterpolation` — `Vector3.SmoothDamp` with velocity tracking.
- `QuaternionSlerpInterpolation` — `Quaternion.SlerpUnclamped` over a fixed duration.
- `QuaternionRotateTowardsInterpolation` — `Quaternion.RotateTowards` at constant angular speed.
- `ColorLerpInterpolation` — `Color.LerpUnclamped` over a fixed duration.
- `TryPauseInterpolation` / `TryResumeInterpolation` / `TryRemoveInterpolation` lifecycle methods.
