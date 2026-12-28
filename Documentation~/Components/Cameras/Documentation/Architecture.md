# Architecture

## Overview

The Cameras module is a catalog of self-contained follow cameras, all sharing a single abstract base. Each camera is a `MonoBehaviour` that lives **on the Camera GameObject**, tracks a target transform, and drives its own pose each frame:

```
Cameras
    ├── CameraComponent (base)       (target + render camera, LateUpdate, enabled-gated)
    │       ├── FirstPersonCamera    (owns yaw + pitch, head-bob + breathing)
    │       ├── TopDownCamera        (overhead arm, no player input)
    │       ├── ThirdPersonCamera    (orbit arm, collision + auto-recenter)
    │       └── ShoulderCamera       (off-center arm, shoulder swap, collision)
    └── Common                       (shared helpers)
            ├── CameraArm            (static arm geometry)
            └── CameraCollision      (per-instance SphereCast resolver)
```

Each camera is an independent MonoBehaviour that reads its own Inspector fields and drives the `Camera` it is attached to. There is no central manager — view switching is done by toggling which camera is `enabled`.

---

## Component model

Every camera extends `CameraComponent`, which establishes the shared contract:

- **Lives on the Camera GameObject** — `[RequireComponent(typeof(Camera))]` guarantees a sibling `Camera`, resolved once in `Awake` and exposed to subclasses as `RenderCamera` / `CameraTransform`.
- **Drives its own transform in `LateUpdate`** — the base calls `UpdateCamera(Time.deltaTime)` from `LateUpdate`, after all `Update` logic has moved the target for the frame, so the camera always reflects the target's final pose and never lags a frame behind.
- **Activated via `enabled`** — a disabled component's `LateUpdate` never runs, so it leaves the render camera untouched. Only the enabled camera controls the render camera; enabling one and disabling the rest swaps the view.
- **Follows a `Target` transform** — any transform, not just a character. The base owns the target reference and exposes `SetTarget` to swap it at runtime without resetting orientation or distance.
- **Tolerates a lost target** — when the target is null or has been destroyed, `LateUpdate` returns early without touching the transform, so the camera holds its last valid pose and never throws.

The base is deliberately minimal: it owns only the target reference and the render camera, and makes no assumption about an arm, a look-at focus, or smoothing. Each subclass processes its own geometry in `UpdateCamera` and may perform one-time setup in `OnAwake`.

---

## Camera organization

- **`FirstPersonCamera`** — snaps to the target plus a local-space offset (no positional lag) and owns both yaw and pitch, accumulated from pushed look input. An integrated head-bob and idle breathing are re-based on top of the clean pose every frame, so they stay zero-mean and never drift. It needs no arm and no collision.
- **`TopDownCamera`** — rides the end of an overhead arm swung around a pivot (the target position plus a focus offset). It takes no player orientation input: the arm angles come from the Inspector or the runtime setters. The smoothed state (pivot, arm length, both angles) is seeded on the first update so the camera never eases out from an uninitialized pose.
- **`ThirdPersonCamera`** — orbits a target-anchored pivot at a fixed arm length. Look input accumulates orientation instantly for responsive aiming, while the pivot follows the target through `Vector3.SmoothDamp`, keeping position tracking smooth and independent from the look response. An optional auto-recenter eases the yaw behind the target after an idle delay.
- **`ShoulderCamera`** — orbits a pivot pushed to the left or right of the subject, so the character sits off-center. The lateral shift is derived purely from the current yaw (pitch excluded) so the shoulder stays horizontal and view-stable, then baked into the pivot before the collision sweep so a correction never alters the configured offset.

Both `ThirdPersonCamera` and `ShoulderCamera` delegate their arm geometry to `CameraArm` and their clipping to a per-instance `CameraCollision`; `FirstPersonCamera` and `TopDownCamera` never need collision.

---

## Shared helpers

The `Common` folder separates the reusable *geometry* and *collision* math from the cameras that consume them.

### CameraArm

`CameraArm` is a stateless static helper that turns an angular configuration into a world pose:

- `CalculatePosition(pivot, horizontalAngle, verticalAngle, armLength)` places the camera at the end of an arm swung around the pivot; the result always sits exactly `armLength` from the pivot, so changing the angles rotates the arm without altering its reach.
- `CalculateRotation(horizontalAngle, verticalAngle)` returns the arm orientation for the given yaw and pitch.
- `LookAtRotation(from, focus, fallback)` builds a look-at rotation, returning `fallback` for a near-zero direction that cannot define an orientation. `ThirdPersonCamera` and `ShoulderCamera` pass the arm orientation. Without a fallback it returns `Quaternion.identity`.

Because it is side-effect-free, every arm-based camera reuses it without owning any geometry code.

### CameraCollision

`CameraCollision` owns the one piece of state the sweep needs — the effective (smoothed) distance — so each camera that uses collision holds its own instance for its lifetime.

- `Resolve(pivot, desiredPosition, radius, safetyMargin, retractionSmoothTime, recoverySmoothTime, blockingMask, ignoredTarget, deltaTime)` sweeps a sphere of `radius` from the pivot toward the desired position with `Physics.SphereCastNonAlloc` into a reusable buffer (no per-frame garbage), scans every hit to skip the ones belonging to the ignored target, and selects the closest remaining blocker. If something blocks the arm the target distance is `safetyMargin` short of the impact; otherwise it is the full distance.
- The effective distance eases toward that target distance with `Mathf.SmoothDamp`, using `retractionSmoothTime` inward and `recoverySmoothTime` outward. A time of `0` makes that direction instant.
- `Reset()` clears the smoothed distance so the next `Resolve` snaps instead of easing from a stale value — call it when re-seeding the camera, for example after a target change or a teleport.

---

## Input model

Orientation input is **pushed in, never polled**: no camera reads an input device or a rigidbody directly.

- `FirstPersonCamera`, `ThirdPersonCamera`, and `ShoulderCamera` expose a single `HandleInput(Vector2 input)` where `X` is the yaw delta and `Y` is the pitch delta. The value is a **raw per-frame delta** scaled internally by `lookSensitivity`; yaw wraps or clamps and pitch is clamped to its configured range.
- `TopDownCamera` receives **no player orientation input** — its `HandleInput` does nothing, and its framing is driven entirely by the Inspector or the `SetArmLength` / `SetHorizontalAngle` / `SetVerticalAngle` / `SetFocusOffset` runtime setters, so external systems own any re-framing.

Keeping input external means the module stays decoupled from any particular input stack: a controller, an AI director, or a cutscene system can all feed the same `HandleInput` without the camera knowing the source.

---

## Smoothing model

All smoothing uses **direct Unity primitives** driven by `deltaTime`, so it is framerate-independent, and the module does **not** depend on the `Interpolator` component:

| Primitive | Used for |
|---|---|
| `Mathf.SmoothDamp` | Pitch, arm length, head-bob offsets, lateral shoulder offset, collision distance. |
| `Mathf.SmoothDampAngle` | Yaw (so it eases across the `±180°` wrap correctly). |
| `Vector3.SmoothDamp` | Pivot / position follow. |

A smoothing time or transition duration of **`0` means an instant change** — every eased value collapses to its target in a single frame.

The parameters are distinct concepts and should not be conflated:

- **Follow / position smoothing** (`followSmoothTime`) — how quickly the pivot or camera position catches up to the target's translation.
- **Rotation sensitivity** (`lookSensitivity`, `orientationSmoothing`) — how raw look input scales into angular change, and (where present) how the orientation itself eases toward its target.
- **Transition duration** (`shoulderSwapDuration`) — how long a discrete state change, such as the shoulder swap, takes to ease from one configuration to the other.

---

## Collision prevention

`ThirdPersonCamera` and `ShoulderCamera` route their desired arm position through `CameraCollision` before committing it:

1. The arm computes the unobstructed desired position with `CameraArm.CalculatePosition`.
2. `CameraCollision.Resolve` sweeps a sphere from the pivot toward that position across the configured `blockingMask`, with a configurable sphere `radius`, `safetyMargin`, retraction time, and recovery time.
3. If a blocker is found, the camera is pulled in to the last clear spot (minus the safety margin); the retraction and the recovery are **smoothed** with separate times.

Because the resolver only slides the camera along the pivot-to-desired ray, a collision correction never alters the configured arm length or the shoulder's lateral offset. `FirstPersonCamera` (which sits at the target) and `TopDownCamera` (which looks down from above) never need collision and expose no collision fields.

---

## Class hierarchy

```mermaid
classDiagram
    class CameraComponent {
        <<abstract>>
        +Target Transform
        -Transform target
        #RenderCamera Camera
        #CameraTransform Transform
        +SetTarget(newTarget)
        +HandleInput(inputDelta)*
        #UpdateCamera(deltaTime)*
        #OnAwake()
        #OnTargetChanged()
    }

    class FirstPersonCamera {
        +Yaw float
        +Pitch float
        +HandleInput(input)
        +SetOrientation(yaw, pitch)
        +SetMotion(normalizedSpeed, canBob)
    }

    class TopDownCamera {
        +HandleInput(inputDelta)
        +SetArmLength(length)
        +SetHorizontalAngle(angle)
        +SetVerticalAngle(angle)
        +SetFocusOffset(offset)
    }

    class ThirdPersonCamera {
        +HandleInput(input)
        +SetOrientation(yaw, pitch)
    }

    class ShoulderCamera {
        +HandleInput(input)
        +SetOrientation(newYaw, newPitch)
        +SwapShoulder()
        +SetShoulder(rightShoulder)
        +SetFocusOffset(offset)
    }

    class CameraArm {
        <<static>>
        +CalculatePosition(pivot, h, v, length) Vector3
        +CalculateRotation(h, v) Quaternion
        +LookAtRotation(from, focus) Quaternion
        +LookAtRotation(from, focus, fallback) Quaternion
    }

    class CameraCollision {
        -float currentDistance
        +Reset()
        +Resolve(...) Vector3
    }

    CameraComponent <|-- FirstPersonCamera
    CameraComponent <|-- TopDownCamera
    CameraComponent <|-- ThirdPersonCamera
    CameraComponent <|-- ShoulderCamera

    TopDownCamera ..> CameraArm
    ThirdPersonCamera ..> CameraArm
    ThirdPersonCamera ..> CameraCollision
    ShoulderCamera ..> CameraArm
    ShoulderCamera ..> CameraCollision
```

---

## Lifecycle

All cameras share the base lifecycle owned by `CameraComponent`:

```
Awake()
    ├── resolve the sibling Camera (renderCamera = GetComponent<Camera>())
    └── OnAwake()                  ← subclass one-time setup (seed orientation, build collision, ...)

LateUpdate()
    ├── return early when the target is null or destroyed (holds the last pose)
    └── UpdateCamera(Time.deltaTime)   ← subclass positions and orients the render camera
```

Each subclass fills in `UpdateCamera`:

- **FirstPersonCamera** — eases the orientation, snaps to the target plus offset, then advances and layers the head-bob on top of that clean base.
- **TopDownCamera** — seeds the smoothed state on the first update, eases pivot / arm length / angles, then rebuilds the pose from the smoothed arm (preserving the distance invariant mid-transition).
- **ThirdPersonCamera** — advances the idle timer, optionally auto-recenters the yaw, resolves the smoothed pivot, builds the desired arm position, resolves collision, and looks at the pivot.
- **ShoulderCamera** — eases the lateral offset, builds the shoulder pivot, smooth-follows it, computes the desired arm position from the smoothed pivot, resolves collision, and looks at the pivot.

---

## Design decisions

### Why does the camera live on the Camera GameObject instead of a separate rig?

Putting the component on the `Camera` and driving `transform` directly keeps the setup trivial — there is no rig hierarchy to maintain and no indirection between the logic and the pose it produces. `[RequireComponent(typeof(Camera))]` makes the contract explicit, and `CameraTransform` is simply the camera's own transform.

### Why run in `LateUpdate`?

The target typically moves in `Update` (or `FixedUpdate` for physics bodies). Running the camera in `LateUpdate` guarantees it reads the target's **final** transform for the frame, so the view never trails a frame behind the subject it follows.

### Why gate activation with `enabled` instead of a manager?

A disabled MonoBehaviour's `LateUpdate` simply does not run, so a disabled camera leaves the render camera untouched for free. View switching therefore needs no central coordinator: enable the camera you want and disable the others.

### Why push input instead of reading a device?

Reading `UnityEngine.Input` (or any specific stack) inside the camera would couple it to one input source. Exposing `HandleInput(Vector2)` lets a controller, an AI director, or a cutscene feed the same raw delta, and keeps the camera testable and reusable. `TopDownCamera` takes no orientation input at all because its framing is a design decision, not a per-frame player action.

### Why direct Unity primitives instead of the Interpolator component?

The cameras smooth continuous, open-ended quantities (a moving pivot, an orbiting angle, a retracting arm) every frame, which maps cleanly onto `SmoothDamp` and its angle/vector variants driven by `deltaTime`. That keeps each camera self-contained and framerate-independent without taking on the `Interpolator` component or its tween lifecycle. A smoothing time of `0` degrades gracefully to an instant snap.

### Why do the collision retraction and recovery have separate times?

The two directions need different speeds. A short retraction time softens the jump inward, but the camera can stay behind the obstacle for a moment before it catches up; a time of `0` avoids that with an instant snap. A longer recovery time avoids a jarring pop when the obstruction clears. That is why the default retraction (`0.08`) is shorter than the default recovery (`0.2`).
