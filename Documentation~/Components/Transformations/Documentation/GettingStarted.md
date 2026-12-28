# Getting Started

This guide walks you through adding and configuring Transformations components on your GameObjects.

---

## 1. Add a Transformation to a GameObject

1. Select a GameObject in the **Hierarchy**.
2. In the **Inspector**, click **Add Component**.
3. Search for the transformation you want (e.g. **Sinusoidal Position**, **Move To Target Time**, **Follow Target**, or **Shake**) and select it.

Each component drives the `Transform` of the GameObject it is attached to. You can add several components to the same GameObject to combine effects.

---

## 2. Add an Oscillating Effect

Oscillating components apply sine-wave motion around the base value captured at startup.

1. Add **Sinusoidal Position** to a GameObject.
2. Configure it in the Inspector:
   - **Speed** — how fast the wave advances (degrees/second).
   - **Offset** — the amplitude of the oscillation.
   - **Direction** — the axis the motion travels along (normalized automatically).
   - **Additive Value** — enable to oscillate only in the positive range `[0, offset]`.
3. Enter Play mode — the object oscillates around its starting local position.

`Sinusoidal Rotation` and `Sinusoidal Scale` work the same way, applied to local rotation and local scale respectively.

---

## 3. Add an Iterative Targeted Transformation

Iterative transformations move the object towards a target's transform and repeat according to a repeat mode.

1. Add **Move To Target Time** to a GameObject.
2. Assign a **Target** transform.
3. Choose a **Repeat Mode**:
   - **Single** — move to the target once, then stop.
   - **Loop** — snap back to the origin and repeat.
   - **PingPong** — bounce back and forth between origin and target.
4. Set the **Duration** (must be greater than zero).
5. Optionally enable **Use Curve** and assign an **Animation Curve** to shape the progress.

For a constant-rate variant, use **Move To Target Speed** instead — it exposes a **Speed** and a **Threshold** (arrival tolerance) rather than a duration.

The same pattern applies to `Rotate To Target *` and `Scale To Target *`.

---

## 4. Add a Continuous Targeted Transformation

Continuous transformations run indefinitely.

- **Follow Target** — assign a **Target**, set an **Offset**, and a **Smooth Time** (larger values follow more slowly). Runs in `LateUpdate`.
- **Look At** — assign a **Target**, pick the **Freeze Axis** mask (the axes that stay fixed; the remaining axes rotate towards the target), and a **Rotation Speed**.
- **Orbit Around** — assign a **Target**, set a **Direction** (the orbit axis), a **Radius** (constant distance kept from the target), an **Angular Speed** (degrees/second), and optionally enable **Look At Target** to keep facing the target.

---

## 5. Add a Dynamic Effect

- **Rotate** — set **Speed**, **Direction**, and **Space** (`Self` or `World`) to spin the object indefinitely.
- **Translate** — set **Speed**, **Direction**, and **Space** (`Self` or `World`) to move the object indefinitely along a direction at a constant speed.
- **Shake** — set **Intensity** (random displacement radius), **Speed** (units/second), and a **Freezed Axis** mask (axes locked to zero offset). The wander effect starts automatically when the component is enabled and restores the original position when disabled.

---

## 6. Create and Follow a Path

Path components move an object along an ordered set of world-space waypoints.

1. Create an **empty GameObject** and add the **Path** component to it.
2. Fill the **Waypoints** list with at least two world-space positions. Use the **Add Waypoint** button to append a point next to the last one, then **drag the waypoints visually in the Scene view** with their move handles to shape the route (each handle is labelled with its index, and gray lines show the order).
3. Optionally enable **Smooth Path** and set **Smooth Amount** (`0` = straight lines, `1` = full Catmull-Rom curve) to round the corners.
4. Optionally enable **Closed Path** to connect the last waypoint back to the first, forming a seamless loop. When active the gray closing line and the cyan smooth preview both include the closing segment.
5. Check the route in the Scene view, where the Path always draws its gizmos: a sphere at each waypoint, gray lines showing the order, and (when smoothing is on) a cyan preview of the real route. The move handles appear only while the Path is selected.
6. On the GameObject you want to move, add a follower and assign the **Path**:
   - **Follow Path Speed** — set a **Speed** (units/second); arrival time depends on the path length.
   - **Follow Path Time** — set a **Duration** (seconds) to complete the whole path regardless of its length.
7. Choose a **Repeat Mode** (`Single`, `Loop`, `PingPong`) and optionally enable **Orient To Path** to face the direction of travel.
   - On a **Closed Path**, `Loop` repeats seamlessly without a visible seam and `PingPong` travels the full closed route forward before retracing it in reverse.

---

## 7. Drive Components from Code

Some components can be driven from code.

### Control a Shake

`Shake` is controlled by enabling or disabling the component:

```csharp
using WealksPlayground.Components.Transformations.Runtime;
using UnityEngine;

public class ShakeController : MonoBehaviour {
    [SerializeField] private Shake shake;

    public void Trigger() => shake.enabled = true;
    public void Cancel()  => shake.enabled = false;
}
```

### React to an iterative transformation completing

```csharp
using WealksPlayground.Components.Transformations.Runtime;
using UnityEngine;

public class ArrivalListener : MonoBehaviour {
    [SerializeField] private MoveToTargetTime move;

    private void OnEnable()  => move.Completed += HandleArrived;
    private void OnDisable() => move.Completed -= HandleArrived;

    private void HandleArrived() => Debug.Log("Reached the target.");
}
```

`Completed` is raised on each arrival: once in **Single**, in every cycle of **Loop**, and at both ends in **PingPong**.

### React to path events and re-route at runtime

```csharp
using WealksPlayground.Components.Transformations.Runtime;
using UnityEngine;

public class PathListener : MonoBehaviour {
    [SerializeField] private FollowPathSpeed follower;
    [SerializeField] private Path alternateRoute;

    private void OnEnable() {
        follower.WaypointReached += HandleWaypoint;
        follower.PathCompleted += HandleCompleted;
    }

    private void OnDisable() {
        follower.WaypointReached -= HandleWaypoint;
        follower.PathCompleted -= HandleCompleted;
    }

    public void SwitchRoute() => follower.TrySetTargetPath(alternateRoute);

    private void HandleWaypoint(int index) => Debug.Log($"Reached waypoint {index}.");
    private void HandleCompleted() => Debug.Log("Finished a pass.");
}
```

`TrySetTargetPath` swaps the route used at runtime without overwriting the path assigned in the Inspector.

---

## Tips

- Iterative targeted transformations capture their **origin at `Awake`** and validate the target and timing — check the Console for errors if a component does nothing.
- Both `duration` (for `*Time`) and `speed` (for `*Speed`) must be greater than zero, or the transformation stays inert.
- Use the `AxisType` mask on **Look At** and **Shake** to freeze the axes that must not move.
- Combine components freely — for example, a `Rotate` plus a `Sinusoidal Position` on the same object produces a spinning, bobbing motion.
