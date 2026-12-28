# Getting Started

This guide walks you through adding and configuring Cameras components on your Camera GameObject.

---

## 1. Add a Camera to the Camera GameObject

1. Select the **Camera** GameObject in the **Hierarchy** (the one with the `Camera` component).
2. In the **Inspector**, click **Add Component**.
3. Search for the camera you want (e.g. **Third Person Camera**, **First Person Camera**, **Top Down Camera**, or **Shoulder Camera**) and select it.

Each camera requires a `Camera` on the same GameObject and drives that camera's transform. You can keep several camera components on the GameObject and enable one at a time, or place each on its own camera.

---

## 2. Assign a Target

Every camera follows a single **Target** transform:

1. With the camera component selected, drag a transform into the **Target** field — any transform works, not just a character.
2. Enter Play mode — the camera tracks the target every frame.

You can also assign or swap the target from code at runtime (see step 7). When no target is assigned, or the target is lost, the camera simply holds its last pose.

---

## 3. Add a First Person Camera

`FirstPersonCamera` snaps to the target plus an offset and owns both yaw and pitch, with an integrated head-bob.

1. Add **First Person Camera** to the camera and assign the **Target**.
2. Configure it in the Inspector:
   - **Orientation settings** — **Free Yaw** (wrap vs clamp), **Min/Max Yaw**, **Min/Max Pitch**, **Look Sensitivity**, **Orientation Smoothing** (`0` snaps), and **Invert Y**.
   - **Position settings** — **Position Offset** added to the target in its local space (e.g. eye height).
   - **Headbob settings** — **Headbob Max Vertical Intensity**, **Headbob Max Roll**, **Headbob Max Speed**, **Headbob Randomness**, and **Headbob Smoothing**. All of them are `0` by default, so there is no head-bob until you set them.
   - **Breathing settings** — **Breathing Intensity** and **Breathing Speed** of the idle breathing, also `0` by default.
3. Feed look input with `HandleInput` and locomotion with `SetMotion` (see step 7).

---

## 4. Add a Top Down Camera

`TopDownCamera` frames the target from a fixed overhead arm and takes **no player orientation input**.

1. Add **Top Down Camera** to the camera and assign the **Target**.
2. Configure it in the Inspector:
   - **Arm settings** — **Arm Length** (pivot-to-camera distance), **Horizontal Angle** (yaw), and **Vertical Angle** (downward pitch).
   - **Focus settings** — **Focus Offset** (added to the target to form the pivot, which the camera always looks at).
   - **Smoothing settings** — **Follow Smooth Time** (`0` snaps).
3. Re-frame at runtime through the setters (`SetArmLength`, `SetHorizontalAngle`, `SetVerticalAngle`, `SetFocusOffset`) — there is no look input to feed.

---

## 5. Add a Third Person Camera

`ThirdPersonCamera` orbits a target-anchored pivot with collision avoidance and optional auto-recenter.

1. Add **Third Person Camera** to the camera and assign the **Target**.
2. Configure it in the Inspector:
   - **Arm settings** — **Arm Length**.
   - **Orbit settings** — **Limit Yaw** with **Min/Max Yaw**, **Min/Max Pitch**, **Look Sensitivity**, and **Invert Y**.
   - **Focus settings** — **Focus Offset** to form the pivot (e.g. chest height).
   - **Follow settings** — **Follow Smooth Time** for the pivot ease.
   - **Auto-recenter settings** — **Enable Auto Recenter**, **Recenter Delay**, and **Recenter Smooth Time**.
   - **Collision settings** — **Enable Collision**, **Blocking Mask**, **Sphere Radius**, **Safety Margin**, **Retraction Smooth Time**, and **Recovery Smooth Time**.
3. Feed look input with `HandleInput` (see step 7).

---

## 6. Add a Shoulder Camera

`ShoulderCamera` orbits a pivot pushed to the left or right of the subject, with a runtime shoulder swap.

1. Add **Shoulder Camera** to the camera and assign the **Target**.
2. Configure it in the Inspector:
   - **Arm** — **Arm Length**.
   - **Yaw** — **Limit Yaw** with **Min/Max Yaw**.
   - **Pitch** — **Min/Max Pitch**.
   - **Look** — **Look Sensitivity** and **Invert Y**.
   - **Focus** — **Focus Offset** (head or chest height).
   - **Shoulder** — **Start Right Shoulder**, **Lateral Offset Magnitude**, and **Shoulder Swap Duration** (`0` swaps instantly).
   - **Follow** — **Follow Smooth Time**.
   - **Collision** — **Use Collision**, **Blocking Mask**, **Collision Radius**, **Collision Safety Margin**, **Collision Retraction Time**, and **Collision Recovery Time**.
3. Feed look input with `HandleInput` and swap shoulders with `SwapShoulder` / `SetShoulder` (see step 7).

---

## 7. Drive Cameras from Code

Cameras are controlled by pushing data in — they never read an input device.

### Set or swap the target

```csharp
using WealksPlayground.Components.Cameras.Runtime;
using UnityEngine;

public class TargetBinder : MonoBehaviour {
    [SerializeField] private ThirdPersonCamera followCamera;
    [SerializeField] private Transform player;

    private void Start() => followCamera.SetTarget(player); // null is allowed: holds the last pose
}
```

### Feed look input

```csharp
using WealksPlayground.Components.Cameras.Runtime;
using UnityEngine;

public class CameraInput : MonoBehaviour {
    [SerializeField] private ThirdPersonCamera followCamera;

    // lookDelta is the raw per-frame look value from your input system (X = yaw, Y = pitch).
    public void Feed(Vector2 lookDelta) => followCamera.HandleInput(lookDelta);
}
```

### Drive the First Person head-bob

```csharp
using WealksPlayground.Components.Cameras.Runtime;
using UnityEngine;

public class HeadbobDriver : MonoBehaviour {
    [SerializeField] private FirstPersonCamera firstPersonCamera;

    // normalizedSpeed is the locomotion speed scaled to [0, 1]; canBob gates the effect.
    public void Report(float normalizedSpeed, bool isGrounded) {
        firstPersonCamera.SetMotion(normalizedSpeed, isGrounded);
    }
}
```

### Swap shoulders

```csharp
using WealksPlayground.Components.Cameras.Runtime;
using UnityEngine;

public class ShoulderToggle : MonoBehaviour {
    [SerializeField] private ShoulderCamera shoulderCamera;

    public void Toggle() => shoulderCamera.SwapShoulder();
    public void AimLeft() => shoulderCamera.SetShoulder(false);
}
```

### Switch between cameras

```csharp
[SerializeField] private FirstPersonCamera firstPerson;
[SerializeField] private ThirdPersonCamera thirdPerson;

public void GoFirstPerson() {
    thirdPerson.enabled = false;
    firstPerson.enabled = true;
}
```

---

## Tips

- Only the **enabled** camera controls the render camera — switch views by toggling `enabled`, not by creating or destroying cameras.
- A smoothing time or transition duration of **`0`** means an instant change; use small positive values for a soft follow.
- **Follow smoothing**, **rotation sensitivity**, and **transition duration** are different parameters — tune them independently.
- Collision avoidance is only relevant to **Third Person** and **Shoulder** cameras; **First Person** and **Top Down** never need it.
- `TopDownCamera` takes **no look input** — re-frame it through its runtime setters instead of `HandleInput`.
- Use `SetOrientation` (on the input-driven cameras) to align to a specific yaw/pitch without a visible ease from the previous pose.
