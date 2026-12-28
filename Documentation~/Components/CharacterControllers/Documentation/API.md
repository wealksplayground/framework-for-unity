# API Reference

The types are in `WealksPlayground.Components.CharacterControllers.Runtime`: the ones that any controller can use in `Common`, and the ones of the kinematic controller in `Kinematic`.

---

## Kinematic

### KinematicController

```csharp
[RequireComponent(typeof(Collider))]
public abstract class KinematicController : MonoBehaviour
```

Moves a character with its own forces and collisions, without a `Rigidbody`. It does not read the input, move a camera or turn the character: a subclass does it, with the protected members below. They are only for the subclass, which decides what the rest of the game can see.

| Protected Method | Description |
|---|---|
| `SetMovementDirection(Vector3 direction)` | Direction of the movement in world space. Its length, from `0` to `1`, is the part of the maximum speed that it uses. |
| `SetMovementSpeed(float speed)` | Maximum horizontal speed, to run or to walk slowly while crouched. From `OnAwake`, it replaces `defaultSpeed`. |
| `SetJump(bool held)` | Whether the jump is held. It starts a jump on the ground, and makes it higher during `jumpTime`. If it is still held on landing, the character jumps again. |
| `SetCrouch(bool held)` | Whether the crouch is held. When it is released, the character stands up as soon as it has room. |
| `OnAwake()` | Virtual. Called at the end of `Awake`. Read the input actions and subscribe to the events here. |
| `OnStart()` | Virtual. Called at the end of `Start`. |
| `OnUpdate(float deltaTime)` | Virtual. Called every frame, before the character moves. Push the input here. While the game is paused, with `Time.timeScale` at `0`, it is not called. |

Each value stays until it is changed, so a character that nobody updates keeps the last one.

| Protected Property | Type | Description |
|---|---|---|
| `IsGrounded` | `bool` | The character is on ground that it can walk on. It is `false` for a moment on each step of a stair. |
| `IsNearGround` | `bool` | There is ground under the feet, up to the height of a step. Use it for the animations and the sounds. |
| `NormalizedSpeed` | `float` | Horizontal speed, from `0` to `1`, over the current maximum. It does not count what stops the character: pushing against a wall it is still `1`. |
| `MovementMaxSpeed` | `float` | Current maximum horizontal speed. |

They have the values of the last frame that was moved.

| Protected Event | Description |
|---|---|
| `OnJumped` | A jump starts. |
| `OnCrouching` (`float`) | The crouch advances, with its progress from `0` standing to `1` crouched. It always ends exactly in one of them. If it is released halfway, it goes back to `0` without reaching `1`. |

| Inspector Field | Type | Description |
|---|---|---|
| `defaultSpeed` | `float` | Maximum horizontal speed at the start, in metres per second (default `3`). |
| `acceleration` / `deceleration` | `float` | Change of the speed per second when it goes faster, and when it stops or turns back (defaults `15` / `25`). |
| `jumpStrength` | `float` | Speed at the start of the jump, and how much it grows per second while the jump is held (default `5`). |
| `jumpTime` | `float` | Seconds during which holding the jump makes it higher (default `0.33`). |
| `jumpDecay` | `float` | How much the speed of the jump falls per second when the jump is released or `jumpTime` ends (default `10`). |
| `crouchHeight` | `float` | Height of the collider while crouched. It cannot be over its original height (default `0.95`). |
| `crouchTime` | `float` | Seconds to crouch and to stand up. It has to be over `0` (default `0.33`). |
| `gravityDirection` | `Vector3` | Direction of the fall. The ground is always searched downwards (default `(0, -1, 0)`). |
| `gravityStrength` | `float` | Acceleration of the fall, in metres per second squared (default `9.8`). |
| `gravityTerminalVelocity` | `float` | Maximum speed of the fall (default `29.4`). |
| `skinWidth` | `float` | Gap that the collider keeps with the surfaces. The character rests up to three times this distance over the floor (default `0.01`). |
| `stepHeight` | `float` | Maximum height of a step (default `0.35`). |
| `groundCheckLayerMask` | `LayerMask` | Layers that stop the character, also other characters. Triggers never do (default: all but **Ignore Raycast**). |
| `groundCheckMaxSlopeAngle` | `float` | Maximum angle of a slope that it can walk on, in degrees (default `55`). |
| `ceilingMaxSlopeAngle` | `float` | Maximum angle of a ceiling that cuts off a jump, in degrees. Under a steeper one, the character slides along it (default `35`). |

---

### KinematicForce

```csharp
public class KinematicForce
```

A speed with its direction.

| Member | Type | Description |
|---|---|---|
| `KinematicForce(KinematicForceType type)` | — | Creates a force of a type, which does not change. |
| `Type` | `KinematicForceType` | Type of the force. |
| `Axis` | `Vector3` | Direction, of length `1`. |
| `Strength` | `float` | Speed in metres per second. |

---

### KinematicForceType

```csharp
public enum KinematicForceType
```

| Value | Description |
|---|---|
| `None` | Not set. |
| `Translation` | Moves the character. |
| `Rotation` | Turns the character. `KinematicController` does not use it. |

---

### KinematicForces

```csharp
public class KinematicForces
```

Adds the forces of each type. The forces are registered once, and their owners change them every frame.

| Member | Returns | Description |
|---|---|---|
| `AddForce(KinematicForce force)` | `void` | Registers a force. |
| `RemoveForce(KinematicForce force)` | `void` | Removes a force. |
| `Resolve(KinematicForceType type, float deltaTime)` | `Vector3` | Displacement of the frame: the sum of the forces of that type, multiplied by the time. |

---

### KinematicGravity

```csharp
public class KinematicGravity
```

Fall that accelerates up to a terminal velocity.

| Member | Returns | Description |
|---|---|---|
| `KinematicGravity(Vector3 direction, float gravityStrength, float terminalVelocity)` | — | Creates the gravity, without speed. A direction of length `0` turns it off. |
| `GravityForce` | `KinematicForce` | Its force, to register it in `KinematicForces`. |
| `SetGravityParameters(Vector3 direction, float gravityStrength)` | `void` | Changes the direction and the acceleration, and stops the fall. |
| `SetGravity(float gravityStrength)` | `void` | Changes the current speed of the fall. `KinematicController` sets it to `0` on the ground. |
| `Update(float deltaTime)` | `void` | Advances the fall. |

---

### KinematicJump

```csharp
public class KinematicJump
```

Jump whose height depends on how long it is held.

| Member | Returns | Description |
|---|---|---|
| `KinematicJump(float jumpStrength, float jumpTime, float jumpDecay)` | — | Creates the jump. |
| `OnJumped` | event `Action` | A jump starts. |
| `JumpForce` | `KinematicForce` | Its force, to register it in `KinematicForces`. |
| `SetCanJump(bool canJump)` | `void` | Whether a jump can start. It is ignored during a jump. |
| `SetShouldJump(bool shouldJump)` | `void` | Whether the jump is held. |
| `StopForce()` | `void` | Cuts off the jump, for example under a ceiling. |
| `Update(float deltaTime)` | `void` | Advances the jump. |

---

## Common

### Crouch

```csharp
public class Crouch
```

Changes the height of a `CapsuleCollider`, a `BoxCollider` or a `SphereCollider` without moving its feet.

| Member | Returns | Description |
|---|---|---|
| `Crouch(Collider collider, float crouchHeight, float crouchTime)` | — | Saves the original height. It throws `ArgumentOutOfRangeException` if the height or the time are not over `0`, and `ArgumentException` for another collider or if the height is over the original one. |
| `OnCrouching` | event `Action<float>` | The crouch advances, with its progress from `0` standing to `1` crouched. |
| `IsCrouching` | `bool` | It is crouched, or on its way. |
| `SetCanCrouch(bool canCrouch)` | `void` | Whether it can crouch. |
| `SetShouldCrouch(bool shouldCrouch)` | `void` | Whether the crouch is held. |
| `Update(RaycastHit? hit, float deltaTime)` | `void` | Advances the crouch. With a `hit` over the head, it does not stand up. |

---

### PhysicsCheck

```csharp
public class PhysicsCheck
```

Searches the ground, the ceiling and the room to stand up, with sweeps of the size of the collider.

| Member | Returns | Description |
|---|---|---|
| `PhysicsCheck(Collider collider, LayerMask checkLayers, PhysicsChecks checks, float skinWidth, float groundProbeDistance)` | — | Chooses the sweeps. `groundProbeDistance` is how far below the feet the ground is searched. |
| `CheckHits()` | `PhysicsCheckResult` | Runs the sweeps. |

---

### PhysicsChecks

```csharp
[Flags]
public enum PhysicsChecks
```

| Value | Description |
|---|---|
| `None` | No sweep. |
| `GroundCheck` | Ground below the feet. |
| `CeilingCheck` | Ceiling right over the head. |
| `StandCheck` | Room to stand up. |

---

### PhysicsCheckResult

```csharp
public readonly struct PhysicsCheckResult
```

| Member | Type | Description |
|---|---|---|
| `Ground` | `RaycastHit?` | What is below the feet, or `null`. |
| `Ceiling` | `RaycastHit?` | What is right over the head, or `null`. |
| `Stand` | `RaycastHit?` | What does not let the character stand up, or `null`. |

---

### GroundCheck

```csharp
public class GroundCheck
```

Reads the ground of a `PhysicsCheckResult`.

| Member | Returns | Description |
|---|---|---|
| `GroundCheck(Collider collider, float maxSlopeAngle, float groundDistance, float nearGroundDistance)` | — | Creates the check with the maximum angle, and the maximum distances below the feet to be on the ground and near it. |
| `CheckIsGround(RaycastHit? hit, out Vector3 groundNormal, out float groundAngle)` | `bool` | Whether it is on ground that it can walk on, with its normal and its angle. |
| `CheckIsNearGround(RaycastHit? hit)` | `bool` | Whether it is near any ground, whatever its angle. |

---

### HeadCheck

```csharp
public class HeadCheck
```

Reads the ceiling of a `PhysicsCheckResult`.

| Member | Returns | Description |
|---|---|---|
| `HeadCheck(float maxSlopeAngle)` | — | Creates the check with the maximum angle of a ceiling that blocks the head. |
| `CheckIsBlocked(RaycastHit? hit)` | `bool` | Whether the head is blocked. |

---

### PlayerInput

```csharp
public class PlayerInput
```

Cleans a 2D input. The Input System has another class with the same name: if you use both in a file, write `using PlayerInput = WealksPlayground.Components.CharacterControllers.Runtime.Common.Components.PlayerInput;`.

| Member | Returns | Description |
|---|---|---|
| `PlayerInput(float inputThreshold, InputNormalizationType normalization)` | — | Creates the filter. An input shorter than the threshold counts as `0`. |
| `SetInput(Vector2 input)` | `void` | Saves an input, already filtered. |
| `GetInput()` | `Vector2` | Last input. |

---

### InputNormalizationType

```csharp
public enum InputNormalizationType
```

| Value | Description |
|---|---|
| `None` | The input does not change. |
| `Linear` | Each axis goes from `-1` to `1`, so a diagonal is longer. |
| `Radial` | The length goes up to `1`, the same in every direction. |
