# Getting Started

This guide builds a third person character that runs, crouches and turns to where it walks. It starts from the `Player` of the [Quick Start](../README.md#quick-start).

---

## 1. Check the collider and the layer

- Use a **Capsule Collider** on the same GameObject as the controller, with the feet at the position of the GameObject.
- Keep the scale of that GameObject at `1`. To make the character bigger, change its collider and scale the model.
- The controller moves the `Transform`. Do not add a non-kinematic `Rigidbody` or a `CharacterController`.
- Everything with a collider on a layer of **Ground Check Layer Mask** stops the character, also the other characters. By default they are all the layers except **Ignore Raycast**.

---

## 2. Configure the movement

| Group | Fields | What they change |
|---|---|---|
| Movement | **Default Speed**, **Acceleration**, **Deceleration** | How fast it walks, and how long it takes to start and to stop |
| Jump | **Jump Strength**, **Jump Time**, **Jump Decay** | The start of the jump, how long holding the button makes it higher, and how soon the impulse runs out |
| Crouch | **Crouch Height**, **Crouch Time** | The height of the crouched collider, and how long it takes to change |
| Gravity | **Gravity Direction**, **Gravity Strength**, **Gravity Terminal Velocity** | How it falls, and its maximum speed |
| Collisions | **Skin Width**, **Step Height**, **Ground Check Max Slope Angle**, **Ceiling Max Slope Angle** | The gap that it keeps with the surfaces, and what it can climb |

With the default values, a tap of the jump goes up about 0.8 m, and a full jump about 1.75 m. The [API Reference](API.md#kinematiccontroller) has the default value of each field.

---

## 3. Run, look around and turn

Replace the script of `Player` with this one:

```csharp
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Components.Cameras.Runtime;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic;

public class Player : KinematicController {
    [SerializeField] private ThirdPersonCamera view;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float turnSpeed = 720f;
    [SerializeField] private float stickSpeed = 900f;

    private InputAction move;
    private InputAction look;
    private InputAction run;
    private InputAction jump;
    private InputAction crouch;

    protected override void OnAwake() {
        move = InputSystem.actions.FindAction("Move");
        look = InputSystem.actions.FindAction("Look");
        run = InputSystem.actions.FindAction("Sprint");
        jump = InputSystem.actions.FindAction("Jump");
        crouch = InputSystem.actions.FindAction("Crouch");
    }

    protected override void OnStart() {
        Cursor.lockState = CursorLockMode.Locked;
    }

    protected override void OnUpdate(float deltaTime) {
        var input = move.ReadValue<Vector2>();
        var direction = Quaternion.Euler(0f, view.transform.eulerAngles.y, 0f) * new Vector3(input.x, 0f, input.y);

        SetMovementDirection(direction);
        SetMovementSpeed(run.IsPressed() ? runSpeed : walkSpeed);
        SetJump(jump.IsPressed());
        SetCrouch(crouch.IsPressed());

        // The mouse gives how much it has moved, and the stick how far it is pushed
        var delta = look.ReadValue<Vector2>();
        view.HandleInput(look.activeControl?.device is Gamepad ? stickSpeed * deltaTime * delta : delta);

        // The controller never turns the character
        if (direction != Vector3.zero)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * deltaTime);
    }
}
```

Then change the camera:

1. Remove **TopDownCamera** from the **Main Camera** and add **Wealk's Playground > Cameras > ThirdPersonCamera**.
2. Drag `Player` to its **Target**, and set its **Look Sensitivity** to `0.15`.
3. Drag the **Main Camera** to the **View** field of `Player`.

---

## 4. Lower the camera while crouching

`OnCrouching` gives the progress of the crouch, from `0` standing to `1` crouched. Use it to lower what the camera follows:

1. Create a child of `Player` called `Head`, at the height of the eyes.
2. Make it the **Target** of the camera, with a **Focus Offset** of `(0, 0, 0)`.
3. Put `Player` on the **Ignore Raycast** layer and remove that layer from the **Blocking Mask** of the camera. The camera only ignores its target, and now the collider is out of it.
4. Move `Head` from the script:

```csharp
[SerializeField] private Transform head;
[SerializeField] private float standingHeight = 1.6f;
[SerializeField] private float crouchedHeight = 0.8f;

// In OnAwake
OnCrouching += progress => head.localPosition = Vector3.up * Mathf.Lerp(standingHeight, crouchedHeight, progress);
```

The collider changes on its own, but the model does not: play its crouch animation, or change its scale in the same event.

---

## 5. Connect the animations

Turn off **Apply Root Motion** in the `Animator`, because the controller already moves the character, and give it the state in `OnUpdate`:

```csharp
[SerializeField] private Animator animator;

// In OnAwake
OnJumped += () => animator.SetTrigger("Jump");

// In OnUpdate
animator.SetFloat("Speed", NormalizedSpeed * MovementMaxSpeed);
animator.SetBool("IsCrouching", crouch.IsPressed());
animator.SetBool("IsInAir", !IsNearGround);
```

Use `IsNearGround` for the animations and not `IsGrounded`, which is `false` for a moment on each step of a stair.

---

## 6. Change it to first person

`FirstPersonCamera` moves inside the head, so the body turns with it, and it needs the speed for its head-bob. Change the script first:

```csharp
[SerializeField] private FirstPersonCamera view;

// In OnStart
view.SetOrientation(transform.eulerAngles.y, 0f);

// In OnUpdate, instead of turning towards the direction
transform.rotation = Quaternion.Euler(0f, view.Yaw, 0f);
view.SetMotion(NormalizedSpeed, IsNearGround);
```

Then change the camera:

1. Remove **ThirdPersonCamera** from the **Main Camera** and add **Wealk's Playground > Cameras > FirstPersonCamera**.
2. Drag the `Head` from step 4 to its **Target**, and set its **Look Sensitivity** to `0.15`.
3. Drag the **Main Camera** to the **View** field of `Player` again, because the field has another type.

Hide the model from its own camera, for example with its renderers in **Cast Shadows > Shadows Only**.

---

## Tips

- Push the input in every frame from `OnUpdate`. It runs before the character moves, so there is no delay.
- The length of the direction counts: half a stick walks at half the speed. `PlayerInput` adds a dead zone and limits the diagonals of a keyboard that does not do it.
- Subscribe to `OnJumped` and `OnCrouching` from `OnAwake`. Before it, the pieces that raise them do not exist.
- If your class needs `Awake`, `Start` or `Update`, override `OnAwake`, `OnStart` or `OnUpdate` instead. Declaring them would hide the ones of the base, and the character would not move.
- The samples have the four views finished, with their prefabs. See [Samples](Samples.md).
