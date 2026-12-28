# API Reference

## Base

### CameraComponent

```csharp
[RequireComponent(typeof(Camera))]
public abstract class CameraComponent : MonoBehaviour
```

Base MonoBehaviour for cameras that live on the `Camera` GameObject and drive their own transform to track a target. Concrete cameras implement `UpdateCamera`, which runs in `LateUpdate` so the camera reflects the target's final transform for the frame. Active control is governed by `enabled`: a disabled component's `LateUpdate` never runs, so it leaves the render camera untouched. When the target is null or destroyed the update is skipped without touching the transform, so the camera keeps its last valid pose and never throws.

| Member | Type | Description |
|---|---|---|
| `Target` | `Transform` | The transform the camera tracks; may be null when no target is assigned or it was lost. |
| `SetTarget(Transform newTarget)` | `void` | Replaces the tracked target at runtime without resetting orientation, distance, or configuration. A null value is allowed and represents a lost target. |
| `HandleInput(Vector2 inputDelta)` | `void` | Abstract. Receives the raw per-frame look delta (X = yaw, Y = pitch). `TopDownCamera` implements it but ignores the value. |

| Inspector Field | Type | Description |
|---|---|---|
| `target` | `Transform` | The transform the camera tracks. |

| Protected Member | Description |
|---|---|
| `RenderCamera` | `Camera` — render camera on this GameObject, resolved in `Awake`. |
| `CameraTransform` | `Transform` — transform of the render camera this component drives. |
| `UpdateCamera(float deltaTime)` | Abstract. Positions and orients the render camera relative to the current target. Called once per frame from `LateUpdate` only while a target is assigned. |
| `OnAwake()` | Virtual. Called at the end of `Awake`, after the render camera is resolved; perform setup here. |
| `OnTargetChanged()` | Virtual. Called after `SetTarget` assigns a new target; override to re-seed per-target transient state. |

---

## Cameras

### FirstPersonCamera

```csharp
[AddComponentMenu("Wealk's Playground/Cameras/FirstPersonCamera")]
public sealed class FirstPersonCamera : CameraComponent
```

First-person camera that owns both yaw and pitch. Each frame it snaps to the target plus a configurable offset (no positional lag), applies the yaw/pitch orientation, and layers an integrated head-bob on top of that clean base so the bob never accumulates or drifts. Input is pushed in through `HandleInput`, never polled.

| Member | Type | Description |
|---|---|---|
| `Yaw` | `float` | Current smoothed yaw in degrees; use it to drive an external body-follows-yaw coupling. |
| `Pitch` | `float` | Current smoothed pitch in degrees. |
| `HandleInput(Vector2 input)` | `void` | Accumulates the desired orientation from a raw per-frame look delta (X = yaw, Y = pitch), scaled by `lookSensitivity`. Yaw wraps when free, otherwise clamps; pitch is clamped and honours `invertY`. |
| `SetOrientation(float yaw, float pitch)` | `void` | Sets the desired orientation directly, bypassing smoothing so the camera assumes it immediately. |
| `SetMotion(float normalizedSpeed, bool canBob)` | `void` | Feeds the locomotion state that gates the head-bob: `normalizedSpeed` ([0, 1]) scales amplitude and frequency; `canBob` allows or suppresses the bob and breathing. Until it is called with `canBob` set to `true`, there is no bob and no breathing. |

| Inspector Field | Type | Description |
|---|---|---|
| `freeYaw` | `bool` | When enabled, yaw wraps freely; otherwise it is clamped to `[minYaw, maxYaw]` (default `true`). |
| `minYaw` / `maxYaw` | `float` | Yaw limits in degrees, used only when `freeYaw` is disabled (defaults `-180` / `180`). |
| `minPitch` / `maxPitch` | `float` | Pitch limits in degrees; the accumulated pitch is always clamped to this range (defaults `-80` / `80`). |
| `lookSensitivity` | `float` | Multiplier applied to the raw look delta before it accumulates into yaw and pitch (default `1`). |
| `orientationSmoothing` | `float` | SmoothDamp time for easing the orientation toward its target; `0` snaps instantly (default `0`). |
| `invertY` | `bool` | When enabled, upward input tilts the view down instead of up (default `false`). |
| `positionOffset` | `Vector3` | Local-space offset added to the target position for the base pose. |
| `headbobMaxVerticalIntensity` | `float` | Maximum vertical bounce amplitude of the head-bob. |
| `headbobMaxRoll` | `float` | Maximum lateral roll of the head-bob, in degrees. |
| `headbobMaxSpeed` | `float` | Stride frequency scale of the head-bob. |
| `headbobRandomness` | `float` | Amount of Perlin jitter mixed into the vertical bounce. |
| `headbobSmoothing` | `float` | SmoothDamp time for easing the bob offsets toward their targets; `0` snaps instantly. |
| `breathingIntensity` | `float` | Amplitude of the idle breathing that fades out as speed rises. |
| `breathingSpeed` | `float` | Frequency of the idle breathing cycle. |

---

### TopDownCamera

```csharp
[AddComponentMenu("Wealk's Playground/Cameras/TopDownCamera")]
public sealed class TopDownCamera : CameraComponent
```

Frames the target from a fixed overhead arm, covering both near-vertical top-down and angled isometric setups. The camera rides the end of an arm swung around a pivot (the target position plus a focus offset); the pivot-to-camera distance always equals the arm length regardless of the angles, and the camera always looks straight at the pivot. This camera takes **no player orientation input** — the arm angles come solely from the Inspector or the runtime setters, so external systems drive any re-framing. Every framing change and the target following ease with framerate-independent smoothing.

| Member | Type | Description |
|---|---|---|
| `SetArmLength(float length)` | `void` | Sets the arm length (pivot-to-camera distance) the camera eases toward; negative values are clamped to zero. |
| `SetHorizontalAngle(float angle)` | `void` | Sets the arm yaw the camera eases toward; any value is valid since yaw wraps around the vertical axis. |
| `SetVerticalAngle(float angle)` | `void` | Sets the arm pitch the camera eases toward, clamped to a downward-looking range. |
| `SetFocusOffset(Vector3 offset)` | `void` | Sets the pivot offset relative to the target, shifting the point the arm swings around and looks at. |
| `HandleInput(Vector2 inputDelta)` | `void` | Does nothing: this camera ignores look input. |

| Inspector Field | Type | Description |
|---|---|---|
| `armLength` | `float` | Distance from the pivot to the camera, in world units (default `12`). |
| `horizontalAngle` | `float` | Arm yaw in degrees around the vertical axis (default `45`). |
| `verticalAngle` | `float` | Arm pitch in degrees, clamped to a downward-looking range (default `50`). |
| `focusOffset` | `Vector3` | World-space offset added to the target position to form the pivot. |
| `followSmoothTime` | `float` | SmoothDamp time for easing the pivot, arm length, and angles; `0` snaps instantly (default `0.2`). |

---

### ThirdPersonCamera

```csharp
[AddComponentMenu("Wealk's Playground/Cameras/ThirdPersonCamera")]
public sealed class ThirdPersonCamera : CameraComponent
```

Classic third-person orbit camera: it swings around a pivot anchored to the target at a fixed arm length, with yaw orbiting horizontally and pitch tilting within configurable limits. Look input accumulates orientation instantly so aiming stays responsive, while the pivot follows the target through `Vector3.SmoothDamp`. Geometry is delegated to `CameraArm` and clipping is resolved by a per-instance `CameraCollision`. Auto-recenter only engages after an idle delay with no look input.

| Member | Type | Description |
|---|---|---|
| `HandleInput(Vector2 input)` | `void` | Applies a raw per-frame look delta (X = yaw, Y = pitch) scaled by `lookSensitivity`; meaningful input also resets the auto-recenter idle timer. |
| `SetOrientation(float yaw, float pitch)` | `void` | Sets the orbit orientation directly, applying the same yaw constraint and pitch clamp as look input. |

| Inspector Field | Type | Description |
|---|---|---|
| `armLength` | `float` | Distance from the pivot to the camera, in world units (default `4`). |
| `limitYaw` | `bool` | When enabled, yaw is clamped to `[minYaw, maxYaw]`; otherwise it wraps to `[-180, 180]` (default `false`). |
| `minYaw` / `maxYaw` | `float` | Yaw limits in degrees, used only when `limitYaw` is enabled (defaults `-180` / `180`). |
| `minPitch` / `maxPitch` | `float` | Pitch limits in degrees; the accumulated pitch is always clamped to this range (defaults `-20` / `60`). |
| `lookSensitivity` | `float` | Multiplier applied to the raw look delta before it accumulates into yaw and pitch (default `1`). |
| `invertY` | `bool` | When enabled, upward input tilts the view down instead of up (default `false`). |
| `focusOffset` | `Vector3` | World-space offset added to the target position to form the pivot (default `(0, 1.5, 0)`). |
| `followSmoothTime` | `float` | SmoothDamp time for the pivot follow; `0` snaps instantly (default `0.12`). |
| `enableAutoRecenter` | `bool` | When enabled, the yaw eases behind the target after an idle delay (default `false`). |
| `recenterDelay` | `float` | Seconds of no look input before auto-recenter engages (default `3`). |
| `recenterSmoothTime` | `float` | SmoothDamp time for the auto-recenter yaw ease (default `0.5`). |
| `enableCollision` | `bool` | When enabled, the camera is pulled in to avoid geometry between the pivot and the desired position (default `true`). |
| `blockingMask` | `LayerMask` | Layers treated as camera obstructions during the collision sweep (default everything). |
| `sphereRadius` | `float` | Radius of the collision sphere sweep, matching the camera's near clearance (default `0.25`). |
| `safetyMargin` | `float` | Gap kept between the camera and a blocking surface, in world units (default `0.1`). |
| `retractionSmoothTime` | `float` | SmoothDamp time for easing in toward an obstacle; `0` retracts instantly (default `0.08`). |
| `recoverySmoothTime` | `float` | SmoothDamp time for easing back out after an obstruction clears; `0` recovers instantly (default `0.2`). |

---

### ShoulderCamera

```csharp
[AddComponentMenu("Wealk's Playground/Cameras/ShoulderCamera")]
public sealed class ShoulderCamera : CameraComponent
```

Over-the-shoulder action camera: an orbital arm swung around a pivot that is pushed to the left or right of the subject, so the character sits off-center while the camera looks past its shoulder. Yaw and pitch come from `HandleInput`, the arm geometry is delegated to `CameraArm`, and obstructions are pulled in by a per-instance `CameraCollision`. The shoulder side can be swapped at any time by any external system, independently of player input.

| Member | Type | Description |
|---|---|---|
| `HandleInput(Vector2 input)` | `void` | Applies a raw per-frame look delta (X = yaw, Y = pitch) scaled by `lookSensitivity`; yaw clamps or wraps and pitch is clamped. |
| `SetOrientation(float newYaw, float newPitch)` | `void` | Re-seeds the orbit to an absolute yaw and pitch, applying the same wrap/clamp rules as accumulated input. |
| `SwapShoulder()` | `void` | Requests a swap to the opposite shoulder; the lateral offset eases over `shoulderSwapDuration` without resetting yaw, pitch, arm length, or the target. |
| `SetShoulder(bool rightShoulder)` | `void` | Requests a specific shoulder (`true` = right, `false` = left); the lateral offset eases toward the chosen side. |
| `SetFocusOffset(Vector3 offset)` | `void` | Sets the world-space offset from the target to the focus point, for example to lower the framing while crouching. |

| Inspector Field | Type | Description |
|---|---|---|
| `armLength` | `float` | Distance from the shoulder pivot to the camera, in world units (default `3.5`). |
| `limitYaw` | `bool` | When enabled, yaw is clamped to `[minYaw, maxYaw]`; otherwise it wraps freely (default `false`). |
| `minYaw` / `maxYaw` | `float` | Yaw limits in degrees, used only when `limitYaw` is enabled (defaults `-180` / `180`). |
| `minPitch` / `maxPitch` | `float` | Pitch limits in degrees; the accumulated pitch is always clamped to this range (defaults `-30` / `60`). |
| `lookSensitivity` | `float` | Multiplier applied to raw per-frame look deltas before they accumulate into yaw and pitch (default `1`). |
| `invertY` | `bool` | When enabled, upward input tilts the view down instead of up (default `false`). |
| `focusOffset` | `Vector3` | World-space offset from the target's position to the focus point, typically head or chest height; the lateral shift is added to it to form the pivot that the camera looks at (default `(0, 1.6, 0)`). |
| `startRightShoulder` | `bool` | Shoulder the camera starts on: `true` places the pivot to the right, `false` to the left (default `true`). |
| `lateralOffsetMagnitude` | `float` | Magnitude of the lateral shoulder shift from the focus point, in world units (default `0.75`). |
| `shoulderSwapDuration` | `float` | Seconds to ease the lateral offset from one shoulder to the other; `0` swaps instantly (default `0.25`). |
| `followSmoothTime` | `float` | SmoothDamp time for the position follow; `0` snaps the camera each frame (default `0.12`). |
| `useCollision` | `bool` | When enabled, the camera is pulled in to avoid geometry between the pivot and the desired position (default `true`). |
| `blockingMask` | `LayerMask` | Layers treated as camera obstructions during the collision sweep (default everything). |
| `collisionRadius` | `float` | Radius of the collision sphere sweep, matching the camera's near clearance (default `0.25`). |
| `collisionSafetyMargin` | `float` | Gap kept between the camera and a blocking surface, in world units (default `0.1`). |
| `collisionRetractionTime` | `float` | SmoothDamp time for easing in toward an obstacle; `0` retracts instantly (default `0.08`). |
| `collisionRecoveryTime` | `float` | SmoothDamp time for easing back out after an obstruction clears; `0` recovers instantly (default `0.2`). |

---

## Common

### CameraArm

```csharp
public static class CameraArm
```

Pure geometry helper for an orbital camera arm: given a pivot, a yaw and pitch, and an arm length, it computes the desired camera position and orientation. The distance from the pivot to the computed position always equals the configured length, so changing the angles rotates the arm without altering its reach. Stateless and side-effect-free, so every arm-based camera can reuse it.

| Method | Returns | Description |
|---|---|---|
| `CalculatePosition(Vector3 pivot, float horizontalAngle, float verticalAngle, float armLength)` | `Vector3` | The world-space camera position at the end of an arm of `armLength` swung around the pivot by the given yaw and pitch. The result always sits exactly `armLength` from the pivot. |
| `CalculateRotation(float horizontalAngle, float verticalAngle)` | `Quaternion` | The arm orientation for the given yaw and pitch. |
| `LookAtRotation(Vector3 from, Vector3 focus)` | `Quaternion` | A rotation that looks from `from` toward `focus`; returns `Quaternion.identity` when the points nearly coincide. |
| `LookAtRotation(Vector3 from, Vector3 focus, Quaternion fallback)` | `Quaternion` | The same rotation, but returns `fallback` when the points nearly coincide. `ThirdPersonCamera` and `ShoulderCamera` pass the arm orientation, so they keep looking the same way when a wall pushes them onto the pivot. |

---

### CameraCollision

```csharp
public class CameraCollision
```

Keeps an arm-mounted camera from clipping scene geometry between its pivot and the desired position. A `Physics.SphereCastNonAlloc` sweep along the arm detects blocking colliders and pulls the camera in to the last clear spot; once the obstruction clears, the camera eases back out to its full reach. Retraction and recovery are smoothed with independent times, and a time of `0` makes that direction instant. A retraction time greater than `0` can leave the camera briefly behind the obstacle before it catches up. This helper keeps the smoothed distance between calls, so it must live for the lifetime of the camera that uses it.

| Member | Returns | Description |
|---|---|---|
| `Reset()` | `void` | Clears the smoothed distance so the next `Resolve` snaps to the computed distance instead of easing from a stale value. Call when re-seeding, for example after a target change or a teleport. |
| `Resolve(Vector3 pivot, Vector3 desiredPosition, float radius, float safetyMargin, float retractionSmoothTime, float recoverySmoothTime, LayerMask blockingMask, Transform ignoredTarget, float deltaTime)` | `Vector3` | A world-space position between the pivot and the desired position. Sweeps a sphere of `radius` toward `desiredPosition`; if it hits a non-ignored collider, the camera goes to `safetyMargin` short of the impact. The effective distance retracts over `retractionSmoothTime` and recovers over `recoverySmoothTime`. `desiredPosition` is left unmodified. |
