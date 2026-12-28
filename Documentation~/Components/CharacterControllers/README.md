# CharacterControllers

A base for characters that move without a `Rigidbody` or Unity's `CharacterController`. `KinematicController` walks, jumps, crouches, climbs steps and slopes, and slides along the walls. You extend it with a class that tells it where to go, so the input, the camera and the animations are yours. The samples have four complete characters: first person, over the shoulder, third person and top-down.

---

## Features

- **Kinematic movement** — the controller moves the transform itself, so the acceleration, the gravity and the collisions are always under your control.
- **Input-agnostic** — the base does not read any device. Your class pushes a world-space direction, the speed, the jump and the crouch.
- **Camera-decoupled** — it never creates, moves or turns a camera, nor turns the character. It works with any view, and fits the cameras of the [Cameras](../Cameras/README.md) module.
- **Collide and slide** — the character slides along walls and corners, follows the slopes up to a maximum angle and climbs steps up to a maximum height.
- **Variable jump** — the longer the button is held, the higher it goes. A flat ceiling cuts it off.
- **Smooth crouch** — the collider changes its height over a time, and the character does not stand up while it has something over its head.
- **State and events** — `IsGrounded`, `IsNearGround`, `NormalizedSpeed`, `OnCrouching` and `OnJumped` drive the animations, the camera or the sounds.
- **Reusable pieces** — the gravity, the jump, the crouch and the checks of the ground and the ceiling are public classes that also work in a controller of your own.

---

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 or later |

The module has no dependencies. The example below and the samples read the controls with the **Input System** package.

---

## Quick Start

A character that walks, jumps and crouches, seen from above. It uses the actions that Unity creates for new projects, with keyboard and gamepad. If your project does not have them, create them in **Edit > Project Settings > Input System Package**.

### 1. Create the character

1. Create an empty GameObject called `Player` on the floor of your scene.
2. Add a **Capsule Collider** with **Center** `(0, 0.95, 0)`, **Radius** `0.35` and **Height** `1.9`. The position of the GameObject has to be at its feet, and its scale has to be `1`.
3. To see it, add a child with **3D Object > Capsule**, with **Position** `(0, 0.95, 0)` and **Scale** `(0.7, 0.95, 0.7)`, and remove its collider.

### 2. Tell it where to go

Create this script and add it to `Player`:

```csharp
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic;

public class Player : KinematicController {
    [SerializeField] private Transform view;

    private InputAction move;
    private InputAction jump;
    private InputAction crouch;

    protected override void OnAwake() {
        move = InputSystem.actions.FindAction("Move");
        jump = InputSystem.actions.FindAction("Jump");
        crouch = InputSystem.actions.FindAction("Crouch");
    }

    protected override void OnUpdate(float deltaTime) {
        // Up on the stick walks away from the camera
        var input = move.ReadValue<Vector2>();
        var direction = Quaternion.Euler(0f, view.eulerAngles.y, 0f) * new Vector3(input.x, 0f, input.y);

        SetMovementDirection(direction);
        SetJump(jump.IsPressed());
        SetCrouch(crouch.IsPressed());
    }
}
```

The default values are the ones of a person: it walks at 3 m/s, climbs steps of 0.35 m and slopes of 55°, and crouches to 0.95 m.

### 3. Add the camera

1. Drag the **Main Camera** to the **View** field of `Player`.
2. Add **Wealk's Playground > Cameras > TopDownCamera** to the **Main Camera** and drag `Player` to its **Target**.

Press Play: move with WASD or the left stick, jump with Space and crouch with C.

---

## Documentation

- [Getting Started](Documentation/GettingStarted.md) — run, look around, turn the body, crouch the camera and connect the animations.
- [API Reference](Documentation/API.md) — full public API documentation.
- [Architecture](Documentation/Architecture.md) — design overview and the steps of each frame.
- [FAQ](Documentation/FAQ.md) — common questions and answers.
- [Samples](Documentation/Samples.md) — what the module's samples contain.

---

## License

MIT — see [LICENSE.md](LICENSE.md).
