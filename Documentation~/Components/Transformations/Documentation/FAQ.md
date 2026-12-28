# FAQ

## 1. What is the difference between the `*Time` and `*Speed` targeted variants?

The `*Time` variants (`MoveToTargetTime`, `RotateToTargetTime`, `ScaleToTargetTime`) interpolate from the captured origin to the target over a fixed **duration** in seconds, regardless of the distance. Progress is normalized to `[0, 1]` and can be shaped with an optional `AnimationCurve`.

The `*Speed` variants (`MoveToTargetSpeed`, `RotateToTargetSpeed`, `ScaleToTargetSpeed`) move at a constant **speed**, so the time to arrive depends on the distance. Arrival is detected once the remaining distance (or angle) falls within `threshold`.

Use `*Time` when you need predictable timing; use `*Speed` when you need a constant rate of change.

---

## 2. What does each `RepeatModeType` do?

`RepeatModeType` governs what happens when an iterative targeted transformation reaches its target:

- **None** — the transformation does nothing (the `Update` loop returns early).
- **Single** — advances to the target once and disables the component.
- **Loop** — on reaching the target, restores the original value and starts again from the origin.
- **PingPong** — on reaching the target, reverses direction and travels back towards the origin, bouncing indefinitely.

The three modes that move raise the `Completed` event on each arrival.

---

## 3. Why don't the continuous transformations have a duration or repeat mode?

`FollowTarget`, `LookAt`, and `OrbitAround` are designed to run indefinitely — they continuously steer the transform towards (or around) a target every frame and never "finish". Because there is no defined end state, they expose no `duration`, no `RepeatModeType`, and no `Completed` event. To stop them, disable or remove the component.

---

## 4. How do I restrict which axes are affected?

Both `LookAt` and `Shake` accept an `AxisType` flags field in the Inspector, shown as a multi-select mask:

- `LookAt.freezeAxis` selects which axes are **frozen** at their current angle. The remaining (unselected) axes rotate towards the target.
- `Shake.frozenAxis` selects which axes are **locked to zero** offset during the shake. Selected axes receive no displacement.

Combine axes with the mask dropdown (e.g. `X | Z`). Selecting `All` on `LookAt` freezes every axis and disables its rotation entirely (an error is logged at `Awake`); leaving it at `None` keeps all axes free.

---

## 5. How do I trigger a Shake from code?

`Shake` is controlled purely by the component's enabled state — there are no `StartShake`/`StopShake` methods. Enable the component to start the wander effect and disable it to stop and restore the original local position:

```csharp
[SerializeField] private Shake shake;

shake.enabled = true;  // starts the wander from the current position
shake.enabled = false; // stops and restores the original local position
```

If you want the effect to stay off until triggered, disable the component in the Inspector and set `shake.enabled = true` when needed.

---

## 6. How do I react to a targeted transformation finishing?

`TargetedTransformTime` and `TargetedTransformSpeed` (and therefore all `MoveTo` / `RotateTo` / `ScaleTo` components) raise a `Completed` event when they arrive:

```csharp
[SerializeField] private MoveToTargetTime move;

private void OnEnable()  => move.Completed += HandleArrived;
private void OnDisable() => move.Completed -= HandleArrived;

private void HandleArrived() => Debug.Log("Reached the target.");
```

With `RepeatModeType.Single` it is raised once. `Loop` raises it in every cycle, and `PingPong` each time it reaches the target or the origin.

---

## 7. What happens if the target moves while a targeted transformation is running?

The origin is captured once at `Awake`, but the target is read live every frame. For the iterative transformations, this means a moving target changes the destination continuously — `*Time` variants keep interpolating towards the target's current transform, and `*Speed` variants keep chasing it until they arrive within `threshold`. The continuous transformations (`FollowTarget`, `LookAt`, `OrbitAround`) are built specifically to track moving targets.

---

## 8. Why must `duration` and `speed` be greater than zero?

Both iterative bases validate their timing field at `Awake` and log an error if it is invalid (`duration <= 0` or `speed <= 0`), if the `target` is unassigned or if the repeat mode is `None`. A zero duration would divide by zero when normalizing progress, and a zero speed would never advance towards the target, so the origin is not captured and the transformation stays inert. The check runs only in `Awake`: correcting the value while the object is alive does not start the transformation.

---

## 9. What is the `additiveValue` option on the oscillating components?

By default `SinusoidalTransform` produces a sine value in the `[-offset, offset]` range, so the oscillation swings symmetrically around the base value. When `additiveValue` is enabled, the output is remapped to `[0, offset]`, so the oscillation only ever adds to the base value (useful, for example, for a pulsing scale that never shrinks below its base).

---

## 10. How do I build a Path?

Create an empty GameObject and add the **Path** component to it. Then populate its **Waypoints** list with at least two world-space positions. Order matters: the follower travels through the waypoints in list order. In the Scene view, gizmos draw a sphere at each waypoint and gray lines between them so you can verify the order; enabling **Smooth Path** additionally previews the real curved route.

A path needs **at least two** waypoints to have any length — with fewer, `TotalLength` is `0` and followers stay put.

---

## 10b. How do I edit a Path's route visually?

Besides typing coordinates into the **Waypoints** list in the Inspector, you can edit the route directly in the Scene. With the Path selected, each waypoint shows a move handle (labelled with its index) that you can **drag in the Scene view** to reposition it; gray lines connect consecutive waypoints so you can follow the order while editing. The Inspector also offers an **Add Waypoint** button that appends a new point next to the last one. All edits are undo-able and automatically rebuild the path's internal sampling.

---

## 11. What does `smoothAmount` do?

`smoothAmount` (range `[0, 1]`) only matters when **Smooth Path** is enabled. It blends between the straight polyline and a Catmull-Rom spline through the waypoints:

- `0` — the route stays exactly on the straight lines between waypoints.
- `1` — the route follows the full Catmull-Rom spline, rounding every corner.
- values in between mix the two proportionally.

With **Smooth Path** disabled the value is ignored and the route is always straight.

---

## 12. What is the difference between `FollowPathSpeed` and `FollowPathTime`?

Both travel along the same `Path`, but they measure progress differently:

- `FollowPathSpeed` moves at a constant **speed** (units/second), so the time to finish depends on the path's `TotalLength`. Because the path is sampled by arc length, the speed stays constant regardless of curvature or waypoint spacing.
- `FollowPathTime` completes the **whole path over a fixed duration** (seconds), so a longer path is traversed faster to still finish on time.

Use `FollowPathSpeed` for a constant pace; use `FollowPathTime` for predictable timing.

---

## 13. How do I change a follower's path at runtime without losing the one set in the Inspector?

Call `TrySetTargetPath(newPath)`. It swaps the **active** path used at runtime and restarts the traversal from the beginning, but it never overwrites the serialized `path` field assigned in the Inspector:

```csharp
[SerializeField] private FollowPathSpeed follower;
[SerializeField] private Path alternateRoute;

follower.TrySetTargetPath(alternateRoute); // re-routes without touching the editor path
```

Passing `null` (or a path with fewer than two waypoints) is ignored: the method returns `false` and logs an error. It does the same when the follower has invalid settings, such as the repeat mode `None` or a speed of zero. A follower that finished in `Single` mode is re-enabled and moves along the new path. One you disabled yourself stays disabled until you enable it.

---

## 14. How do I react to waypoints and path completion?

`FollowPathBase` (and therefore `FollowPathSpeed` / `FollowPathTime`) exposes two events:

```csharp
[SerializeField] private FollowPathTime follower;

private void OnEnable() {
    follower.WaypointReached += HandleWaypoint;
    follower.PathCompleted += HandleCompleted;
}

private void OnDisable() {
    follower.WaypointReached -= HandleWaypoint;
    follower.PathCompleted -= HandleCompleted;
}

private void HandleWaypoint(int index) => Debug.Log($"Reached waypoint {index}.");
private void HandleCompleted() => Debug.Log("Finished a pass.");
```

`WaypointReached` fires with the waypoint index each time one is crossed in the travel direction. A forward pass starts on waypoint `0`, so it does not report it; only the return of a `PingPong` does. `PathCompleted` fires whenever a forward pass reaches the end of the path: every pass in `Loop`, once (as the component disables) in `Single`, and once each time a `PingPong` follower reaches the far end and starts reversing — it does **not** fire when a `PingPong` follower returns to the origin.

---

## 15. What does `orientToPath` do?

When enabled, the follower rotates to face its direction of travel each frame using `Quaternion.LookRotation` on the frame-to-frame displacement. Leave it disabled if you want the object to keep its own orientation while sliding along the path (for example, a UI marker or an already-oriented prop).
