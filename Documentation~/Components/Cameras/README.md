# Cameras

A catalog of ready-to-use follow cameras for Unity, fully configurable from the Inspector. Each camera lives on the Camera GameObject, tracks a target transform, and drives its own pose every frame — switch between first-person, top-down, third-person, and over-the-shoulder views without writing a single line of code.

---

## Features

- **Rich camera catalog** — four ready-to-use cameras, all sharing a common base:
  - **`FirstPersonCamera`** — snaps to the target plus an offset and owns both yaw and pitch, with an integrated, drift-free head-bob and idle breathing.
  - **`TopDownCamera`** — frames the target from a fixed overhead arm, covering both near-vertical top-down and angled isometric setups; takes no player orientation input.
  - **`ThirdPersonCamera`** — classic orbit camera that swings around a pivot anchored to the target, with collision avoidance and optional auto-recenter.
  - **`ShoulderCamera`** — over-the-shoulder action camera whose pivot is pushed to the left or right of the subject, with a runtime shoulder swap and collision avoidance.

- **Component model** — every camera is a `MonoBehaviour` that sits **on the Camera GameObject** (`[RequireComponent(typeof(Camera))]`), drives its own transform in `LateUpdate`, and is activated or deactivated through `enabled`. Only the enabled camera controls the render camera, so swapping views is a matter of toggling components.
- **Target following** — each camera follows a single `Target` transform (any transform, not just a character) and tolerates losing or replacing it with no errors: when the target is null or destroyed the update is skipped and the camera holds its last valid pose. Swap the target at runtime with `SetTarget`.
- **Pushed input** — `FirstPersonCamera`, `ThirdPersonCamera`, and `ShoulderCamera` receive orientation through a single `HandleInput(Vector2)` call (X = yaw, Y = pitch). `TopDownCamera` takes no player orientation input (its `HandleInput` does nothing) and is configured from external systems. No camera reads an input device directly.
- **Framerate-independent smoothing** — position and rotation easing is built on direct Unity primitives (`Mathf.SmoothDamp`, `Vector3.SmoothDamp`, `Mathf.SmoothDampAngle`) driven by `deltaTime`. A smoothing time or transition duration of `0` means an instant change.
- **Collision avoidance** — `ThirdPersonCamera` and `ShoulderCamera` sweep a `SphereCast` between the pivot and the desired position, pull in to the last clear spot, and ease back out once the obstruction clears, with configurable blocking layers, radius, safety margin, and separate retraction and recovery times.
- **Shared geometry helpers** — a stateless `CameraArm` computes the arm position and orientation, and a per-instance `CameraCollision` owns the collision sweep, so every arm-based camera reuses the same proven math.

---

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 or later |

---

## Quick Start

### 1. Add a camera component

Select the **Camera** GameObject in the Hierarchy and add any camera via **Add Component → Wealk's Playground → Cameras** (e.g. **Third Person Camera**, **First Person Camera**, **Top Down Camera**, or **Shoulder Camera**). The component requires a `Camera` and attaches to the one on the same GameObject.

### 2. Configure it in the Inspector

Assign the **Target** transform to follow and set the exposed fields — arm length, orbit limits, follow smoothing, focus offset, collision layers, etc. Most cameras work out of the box with no code.

### 3. Set or replace the target from code

The target can be assigned in the Inspector or swapped at runtime without resetting the camera's orientation or distance:

```csharp
using WealksPlayground.Components.Cameras.Runtime;
using UnityEngine;

public class CameraTargetExample : MonoBehaviour {
    [SerializeField] private ThirdPersonCamera followCamera;
    [SerializeField] private Transform player;

    private void Start() => followCamera.SetTarget(player); // null is allowed: the camera holds its last pose
}
```

### 4. Feed orientation input

`FirstPersonCamera`, `ThirdPersonCamera`, and `ShoulderCamera` are steered by pushing a raw per-frame look delta (scaled internally by sensitivity). The camera never reads a device — a caller provides the delta:

```csharp
using WealksPlayground.Components.Cameras.Runtime;
using UnityEngine;

public class CameraInputExample : MonoBehaviour {
    [SerializeField] private ThirdPersonCamera followCamera;

    // lookDelta is the raw per-frame look value from your input system (X = yaw, Y = pitch).
    public void Feed(Vector2 lookDelta) => followCamera.HandleInput(lookDelta);
}
```

### 5. Switch between cameras

Only the enabled camera drives the render camera. Enable the one you want and disable the rest:

```csharp
[SerializeField] private FirstPersonCamera firstPerson;
[SerializeField] private ThirdPersonCamera thirdPerson;

public void GoFirstPerson() {
    thirdPerson.enabled = false;
    firstPerson.enabled = true;
}
```

---

## Documentation

- [Getting Started](Documentation/GettingStarted.md) — add and configure cameras step by step.
- [API Reference](Documentation/API.md) — full public API documentation.
- [Architecture](Documentation/Architecture.md) — design overview and class diagram.
- [FAQ](Documentation/FAQ.md) — common questions and answers.
- [Samples](Documentation/Samples.md) — what the module's samples contain.

---

## License

MIT — see [LICENSE.md](LICENSE.md).
