# FAQ

## Q: Can I register two interpolations with the same key?

No. `TryAdd*` returns `false` and logs an error if a key already exists in the active collections. Remove or wait for the first interpolation to complete before re-registering the same key.

---

## Q: What happens if I forget to call Update or FixedUpdate?

The interpolations will not advance. They remain in the active collections indefinitely, consuming memory, and their `OnComplete` callback will never fire. Always wire up both loop methods in your driving `MonoBehaviour`.

---

## Q: Can I change the target value of a running interpolation?

No. The start and target values are captured at registration time. To target a new value, remove the old interpolation with `TryRemoveInterpolation` and register a fresh one from the current value.

The configuration objects are not copied, so do not modify them while an interpolation that uses them is running.

---

## Q: SmoothDamp never seems to complete. Why?

`SmoothDamp` asymptotically approaches the target — it gets arbitrarily close but mathematically never reaches it. Completion is triggered when the remaining distance/magnitude drops below `Threshold`. The default threshold is `0.001`. If your value range is large (e.g., world-space positions in the hundreds), consider raising `Threshold` to match the scale of your scene.

---

## Q: When should I use FixedDeltaTime instead of DeltaTime?

Use `InterpolationTimeType.FixedDeltaTime` when the interpolated value directly drives physics (e.g., a `Rigidbody` position or velocity). This ensures the interpolation steps align with `FixedUpdate` and does not drift relative to the physics simulation. Use `DeltaTime` for everything else (UI, visuals, audio parameters).

---

## Q: Can I add a Slerp for float or a MoveTowards for Color?

No. Only the combinations listed in the [API strategy matrix](API.md) are supported. Slerp requires a direction vector or rotation type; MoveTowards for Color is not provided because a timed `Lerp` is sufficient for most use cases.

---

## Q: Is it safe to call TryRemoveInterpolation from inside an OnComplete callback?

`OnComplete` is fired by the interpolation's `Complete()` method, which `ProcessInterpolations` calls **after** it has already removed the interpolation via `RemoveInterpolation` — it is never invoked from inside `Interpolate` (that only fires `OnInterpolation`). So by the time your `OnComplete` callback runs, the interpolation is no longer in the active collections. Calling `TryRemoveInterpolation` again from `OnComplete` will attempt a second removal, log a "does not exist" error, and return `false` — it is harmless but unnecessary.
