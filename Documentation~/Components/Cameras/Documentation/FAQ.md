# FAQ

## 1. Where do I put a camera component, and how do I switch between cameras?

Every camera is a `MonoBehaviour` with `[RequireComponent(typeof(Camera))]`, so it goes **on the Camera GameObject** and drives that camera's own transform. Active control is governed by `enabled`: only the enabled camera runs its `LateUpdate` and moves the render camera. To switch views, enable the camera you want and disable the others:

```csharp
thirdPerson.enabled = false;
firstPerson.enabled = true;
```

You can keep several camera components on the same GameObject (all sharing the one `Camera`) and toggle between them, or place each on its own camera.

---

## 2. How do I set or change the target?

Assign the **Target** in the Inspector, or call `SetTarget(Transform)` at runtime. The target is any transform — not just a character — and swapping it does **not** reset the camera's orientation, distance, or configuration:

```csharp
followCamera.SetTarget(newTarget);
```

Passing `null` is allowed and represents a lost target: the camera simply holds its last valid pose.

---

## 3. What happens if the target is lost or destroyed mid-game?

Nothing breaks. `CameraComponent` checks the target at the start of every `LateUpdate`; when it is null or has been destroyed, the update is skipped without touching the transform, so the camera keeps its last valid pose and never throws. Assign a new target with `SetTarget` whenever you are ready to resume following.

---

## 4. Why does the camera update in `LateUpdate`?

The target usually moves during `Update` (or `FixedUpdate` for physics bodies). Running the camera in `LateUpdate` guarantees it reads the target's **final** transform for the frame, so the view never trails a frame behind the subject it follows. This is handled by the base — subclasses only implement `UpdateCamera(deltaTime)`.

---

## 5. How do I feed look input to a camera?

`FirstPersonCamera`, `ThirdPersonCamera`, and `ShoulderCamera` expose a single `HandleInput(Vector2 input)` where `X` is the yaw delta and `Y` is the pitch delta. The value is a **raw per-frame delta** that the camera scales internally by its `lookSensitivity`, so pass the look value straight from your input system:

```csharp
// lookDelta comes from your input stack (e.g. a mouse/stick look action).
followCamera.HandleInput(lookDelta);
```

No camera reads an input device directly, so a player controller, an AI director, or a cutscene can all drive the same method.

---

## 6. Why does `HandleInput` do nothing on `TopDownCamera`?

`TopDownCamera` takes **no player orientation input** by design. It has `HandleInput` because `CameraComponent` declares it, so you can send the input to any camera without checking its type, but it ignores the value. Its framing — arm length, yaw, pitch, and focus offset — comes from the Inspector or from the runtime setters (`SetArmLength`, `SetHorizontalAngle`, `SetVerticalAngle`, `SetFocusOffset`), so external systems (a strategy controller, a camera director, etc.) own any re-framing. It still follows its target's position every frame.

---

## 7. What is the difference between follow smoothing, rotation sensitivity, and transition duration?

They are distinct concepts and should not be conflated:

- **Follow / position smoothing** (`followSmoothTime`) controls how quickly the pivot or camera position catches up to the target's translation.
- **Rotation sensitivity** (`lookSensitivity`, and `orientationSmoothing` on `FirstPersonCamera`) controls how raw look input scales into angular change, and how the orientation itself eases toward its target.
- **Transition duration** (`shoulderSwapDuration` on `ShoulderCamera`) controls how long a discrete state change — the shoulder swap — takes to ease from one configuration to the other.

Tuning one does not affect the others.

---

## 8. What does a smoothing time of `0` do?

A smoothing time or transition duration of `0` means an **instant** change: the eased value collapses to its target in a single frame. This applies to `followSmoothTime`, `orientationSmoothing`, `shoulderSwapDuration`, and the collision retraction and recovery times. Use small positive values for a soft follow and `0` when you want a hard snap.

---

## 9. Does the module use the `Interpolator` component for smoothing?

No. The cameras smooth continuous, open-ended quantities every frame using **direct Unity primitives** driven by `deltaTime`: `Mathf.SmoothDamp`, `Vector3.SmoothDamp`, and `Mathf.SmoothDampAngle`. All of it is framerate-independent, and none of it depends on the `Interpolator` component or its tween lifecycle.

---

## 10. How does camera collision avoidance work?

`ThirdPersonCamera` and `ShoulderCamera` route their desired arm position through `CameraCollision`, which sweeps a sphere (`Physics.SphereCastNonAlloc`) from the pivot toward the desired position. If it hits a collider on the configured **blocking layers**, the camera is pulled in to the last clear spot, kept a **safety margin** short of the surface. The sweep's sphere **radius**, **safety margin**, **retraction time**, **recovery time**, and **blocking mask** are all configurable in the Inspector.

The inward **retraction** and the outward **recovery** are smoothed with separate times (`0.08` and `0.2` seconds by default). With a retraction time greater than `0` the camera can stay behind an obstacle for a moment before it catches up; set it to `0` to pull the camera in instantly. The target and its children are ignored by the sweep, so the character never blocks its own camera.

---

## 11. Do `FirstPersonCamera` and `TopDownCamera` need collision settings?

No. `FirstPersonCamera` sits at the target (plus an offset) so there is no arm to be obstructed, and `TopDownCamera` looks down from above. Neither needs collision avoidance, so neither exposes collision fields. Collision is only relevant to the arm-based `ThirdPersonCamera` and `ShoulderCamera`.

---

## 12. How do I swap shoulders on the `ShoulderCamera`?

Call `SwapShoulder()` to toggle to the opposite side, or `SetShoulder(bool rightShoulder)` to request a specific side. The lateral offset eases over `shoulderSwapDuration` without resetting yaw, pitch, arm length, or the target:

```csharp
shoulderCamera.SwapShoulder();        // toggle left/right
shoulderCamera.SetShoulder(false);    // force left shoulder
```

The shoulder shift is derived purely from the current yaw (pitch excluded), so the shoulder stays horizontal and view-stable as the camera orbits, and a collision correction never alters the configured lateral offset.

---

## 13. What does the `FirstPersonCamera` head-bob do, and how do I drive it?

`FirstPersonCamera` integrates a head-bob (a zero-mean vertical bounce plus a lateral roll while moving) blended with idle breathing. It is re-based on top of the clean base pose every frame, so it never accumulates or drifts. Feed the locomotion state with `SetMotion`:

```csharp
// normalizedSpeed is the locomotion speed scaled to [0, 1]; canBob gates the effect.
firstPersonCamera.SetMotion(normalizedSpeed, isGrounded);
```

`normalizedSpeed` scales both the bob amplitude and frequency; when `canBob` is false the motion eases back to the base pose and its phases reset so it restarts from the center.

---

## 14. How do I align a camera to a specific orientation without a visible ease?

The input-driven cameras expose a `SetOrientation` method that assigns the orientation directly, bypassing smoothing so the camera assumes it immediately:

```csharp
firstPersonCamera.SetOrientation(yaw: 90f, pitch: 0f);
thirdPersonCamera.SetOrientation(yaw: 0f, pitch: 15f);
```

Use it to initialize or reconfigure the view — for example aligning to a spawn facing or restoring a saved orientation — without a visible ease from the previous pose. The same wrap/clamp rules as `HandleInput` are applied.

---

## 15. Does the `ThirdPersonCamera` recenter behind the target automatically?

Only if you enable it. With `enableAutoRecenter` on, after `recenterDelay` seconds of no look input the yaw eases behind the target over `recenterSmoothTime`. It engages **only** after the idle delay with no look input, so it never fights the player while they actively aim — any meaningful `HandleInput` resets the idle timer.
