# API Reference

## Interpolator

```csharp
public class Interpolator
```

The main entry point. Manages all active interpolations.

### Constructor

| Signature | Description |
|---|---|
| `Interpolator()` | Initializes the internal collections. |

### Unity loop drivers

| Method | Description |
|---|---|
| `void Update(float deltaTime)` | Advances all `DeltaTime` interpolations; removes completed ones. |
| `void FixedUpdate(float fixedDeltaTime)` | Advances all `FixedDeltaTime` interpolations; removes completed ones. |

### TryAddLerp overloads

| Signature | Description |
|---|---|
| `bool TryAddLerp(InterpolationTimeType, float, float, InterpolationConfiguration<float>, TimeInterpolationConfiguration)` | Lerps a float using `Mathf.LerpUnclamped`. |
| `bool TryAddLerp(InterpolationTimeType, int, int, InterpolationConfiguration<int>, TimeInterpolationConfiguration)` | Lerps an int using `Mathf.LerpUnclamped`, rounded to the nearest int. |
| `bool TryAddLerp(InterpolationTimeType, Vector2, Vector2, InterpolationConfiguration<Vector2>, TimeInterpolationConfiguration)` | Lerps a Vector2 using `Vector2.LerpUnclamped`. |
| `bool TryAddLerp(InterpolationTimeType, Vector3, Vector3, InterpolationConfiguration<Vector3>, TimeInterpolationConfiguration)` | Lerps a Vector3 using `Vector3.LerpUnclamped`. |
| `bool TryAddLerp(InterpolationTimeType, Color, Color, InterpolationConfiguration<Color>, TimeInterpolationConfiguration)` | Lerps a Color using `Color.LerpUnclamped`. |

### TryAddLerpAngle

| Signature | Description |
|---|---|
| `bool TryAddLerpAngle(InterpolationTimeType, float, float, InterpolationConfiguration<float>, TimeInterpolationConfiguration)` | Lerps a float angle along the shortest arc (handles 360° wrap-around). |

### TryAddSlerp overloads

| Signature | Description |
|---|---|
| `bool TryAddSlerp(InterpolationTimeType, Vector3, Vector3, InterpolationConfiguration<Vector3>, TimeInterpolationConfiguration)` | Spherically interpolates a Vector3 using `Vector3.SlerpUnclamped`. |
| `bool TryAddSlerp(InterpolationTimeType, Quaternion, Quaternion, InterpolationConfiguration<Quaternion>, TimeInterpolationConfiguration)` | Spherically interpolates a Quaternion using `Quaternion.SlerpUnclamped`. |

### TryAddMoveTowards overloads

| Signature | Description |
|---|---|
| `bool TryAddMoveTowards(InterpolationTimeType, float, float, InterpolationConfiguration<float>, SpeedInterpolationConfiguration)` | Moves a float using `Mathf.MoveTowards`. |
| `bool TryAddMoveTowards(InterpolationTimeType, int, int, InterpolationConfiguration<int>, SpeedInterpolationConfiguration)` | Moves an int using `Mathf.MoveTowards`, rounded to the nearest int. |
| `bool TryAddMoveTowards(InterpolationTimeType, Vector2, Vector2, InterpolationConfiguration<Vector2>, SpeedInterpolationConfiguration)` | Moves a Vector2 using `Vector2.MoveTowards`. |
| `bool TryAddMoveTowards(InterpolationTimeType, Vector3, Vector3, InterpolationConfiguration<Vector3>, SpeedInterpolationConfiguration)` | Moves a Vector3 using `Vector3.MoveTowards`. |

### TryAddRotateTowards

| Signature | Description |
|---|---|
| `bool TryAddRotateTowards(InterpolationTimeType, Quaternion, Quaternion, InterpolationConfiguration<Quaternion>, SpeedInterpolationConfiguration)` | Rotates a Quaternion using `Quaternion.RotateTowards` (speed in degrees/second). |

### TryAddSmoothDamp overloads

| Signature | Description |
|---|---|
| `bool TryAddSmoothDamp(InterpolationTimeType, float, float, InterpolationConfiguration<float>, SmoothDampInterpolationConfiguration)` | Smoothly damps a float using `Mathf.SmoothDamp`. |
| `bool TryAddSmoothDamp(InterpolationTimeType, int, int, InterpolationConfiguration<int>, SmoothDampInterpolationConfiguration)` | Smoothly damps an int using `Mathf.SmoothDamp`, rounded to the nearest int. |
| `bool TryAddSmoothDamp(InterpolationTimeType, Vector2, Vector2, InterpolationConfiguration<Vector2>, SmoothDampInterpolationConfiguration)` | Smoothly damps a Vector2 using `Vector2.SmoothDamp`. |
| `bool TryAddSmoothDamp(InterpolationTimeType, Vector3, Vector3, InterpolationConfiguration<Vector3>, SmoothDampInterpolationConfiguration)` | Smoothly damps a Vector3 using `Vector3.SmoothDamp`. |

> All `TryAdd*` methods return `false` (and log an error) when:
> - `configuration.Key` is null or whitespace.
> - `time` is `InterpolationTimeType.None`.
> - An interpolation with the same key already exists.
>
> They throw `ArgumentNullException` when `configuration`, `timeConfig`, `speedConfig` or `smoothDampConfig` is `null`, and the time-based and speed-based ones throw `ArgumentException` when `Duration` or `Speed` is not greater than zero. A call that throws adds nothing.

### Lifecycle

| Method | Description |
|---|---|
| `bool TryPauseInterpolation(string key)` | Pauses the interpolation. Returns false if not found or already paused. |
| `bool TryResumeInterpolation(string key)` | Resumes the interpolation. Returns false if not found or not paused. |
| `bool TryRemoveInterpolation(string key)` | Removes the interpolation without invoking `OnComplete`. Returns false if not found. |

> The three methods also log an error when they return `false`.

---

## InterpolationConfiguration\<T\>

```csharp
public class InterpolationConfiguration<T>
```

Shared configuration for any interpolation.

| Property | Type | Description |
|---|---|---|
| `Key` | `string` | Unique identifier. Required. |
| `OnInterpolation` | `Action<T>` | Invoked every frame with the current interpolated value, and once more with the final value just before `OnComplete`. |
| `OnComplete` | `Action` | Invoked once when the interpolation completes. |

---

## TimeInterpolationConfiguration

```csharp
public class TimeInterpolationConfiguration
```

Configuration for time-based interpolations.

| Property | Type | Default | Description |
|---|---|---|---|
| `Duration` | `float` | — | Total duration in seconds. Must be > 0. |
| `Curve` | `AnimationCurve` | `null` | Optional curve remapping normalized time. Null = linear. |
| `ClampCurveResult` | `bool` | `false` | If true, clamps the curve output to [0, 1]. If false, a curve that overshoots carries the value past its limits. |

---

## SpeedInterpolationConfiguration

```csharp
public class SpeedInterpolationConfiguration
```

Configuration for speed-based interpolations.

| Property | Type | Default | Description |
|---|---|---|---|
| `Speed` | `float` | — | Units per second. Must be > 0. |
| `Threshold` | `float` | `0.001f` | Remaining distance at which the interpolation is considered complete. |

---

## SmoothDampInterpolationConfiguration

```csharp
public class SmoothDampInterpolationConfiguration
```

Configuration for SmoothDamp interpolations.

| Property | Type | Default | Description |
|---|---|---|---|
| `SmoothTime` | `float` | — | Approximate time in seconds to reach the target. |
| `MaxSpeed` | `float` | `float.PositiveInfinity` | Maximum speed cap. |
| `Threshold` | `float` | `0.001f` | Remaining distance/magnitude at which the interpolation is considered complete. |

---

## InterpolationTimeType

```csharp
public enum InterpolationTimeType
```

| Value | Description |
|---|---|
| `None` | Invalid — prevents the interpolation from being added. |
| `DeltaTime` | Driven by `Update` (frame time). |
| `FixedDeltaTime` | Driven by `FixedUpdate` (physics time). |

---

## Strategy × Type matrix

| Strategy | float | int | Vector2 | Vector3 | Quaternion | Color |
|---|:---:|:---:|:---:|:---:|:---:|:---:|
| Lerp | ✓ | ✓ | ✓ | ✓ | — | ✓ |
| LerpAngle | ✓ | — | — | — | — | — |
| Slerp | — | — | — | ✓ | ✓ | — |
| MoveTowards | ✓ | ✓ | ✓ | ✓ | — | — |
| RotateTowards | — | — | — | — | ✓ | — |
| SmoothDamp | ✓ | ✓ | ✓ | ✓ | — | — |
