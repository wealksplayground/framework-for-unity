# FAQ

## 1. Which collider should I use?

A `CapsuleCollider`. The other two work with limits:

- A `SphereCollider` takes itself for the ground. Put it on a layer that is not in its **Ground Check Layer Mask**.
- A `BoxCollider` cannot climb slopes, because the ground is searched with a sphere and a box only rests on one of its edges there. Its jumps also stop a little before the ceiling.

---

## 2. Why does the character fall through the floor, or not move?

- The floor needs a collider that is not a trigger, on a layer of **Ground Check Layer Mask**.
- The position of the GameObject has to be at the feet, and its scale has to be `1`.
- If your class declares `Awake`, `Start` or `Update`, Unity does not call the ones of the base. Override `OnAwake`, `OnStart` or `OnUpdate`.
- The controller only moves with what your class pushes with `SetMovementDirection`, every frame or once.

---

## 3. How do I make it run?

Change its maximum speed. It accelerates up to it, and slows down when it is lower:

```csharp
SetMovementSpeed(run.IsPressed() ? 6f : 3f);
```

---

## 4. Why does it jump again while I hold the button?

Because the button is still held when it lands. For one jump per press, count the button only for a moment:

```csharp
private float pressTime;

// In OnUpdate
if (jump.WasPressedThisFrame()) pressTime = Time.time;
SetJump(jump.IsPressed() && Time.time - pressTime < 0.4f);
```

If the button is pressed right before landing and it is still held, the character jumps as soon as it touches the ground.

---

## 5. How do I change the height of the jump?

- **Jump Strength** makes every jump faster and higher.
- **Jump Time** only changes the jumps that are held, so it sets the difference between a tap and a full jump.
- **Jump Decay** and **Gravity Strength** make them shorter when they are higher.

With the default values, a tap goes up about 0.8 m and a full jump about 1.75 m.

---

## 6. Do two characters stop each other?

Yes, if the layer of each one is in the **Ground Check Layer Mask** of the other. They stop like in front of a wall, and none of them pushes the other. To let them go through each other, use a layer that is not in the mask. A character with a capsule does not find itself, so its own layer can be there.

---

## 7. Can it push objects?

Not on its own. An object with a `Rigidbody` stops it like a wall. To push it, add a force to the object from your class.

---

## 8. Do the moving platforms carry it?

No. The controller only moves with its own forces, so a platform leaves it behind, and one that goes up passes through it. Add the displacement of the platform to `transform.position` from your class.

---

## 9. Why do my triggers not detect it?

Unity only calls `OnTriggerEnter` if one of the two has a `Rigidbody`. Add one to the character with **Is Kinematic** on. The controller still moves it.

---

## 10. How do I move it to another place?

```csharp
transform.position = checkpoint.position;
```

The controller reads the position every frame. It keeps its speed, so a character that was falling goes on falling at the same speed.

---

## 11. Can I use it for an enemy?

Yes, anything can push the direction. This one follows a target:

```csharp
public class Follower : KinematicController {
    [SerializeField] private Transform target;

    protected override void OnUpdate(float deltaTime) {
        var path = Vector3.ProjectOnPlane(target.position - transform.position, Vector3.up);
        SetMovementDirection(path.magnitude > 1.5f ? path.normalized : Vector3.zero);
    }
}
```

---

## 12. Can it walk on the walls with another gravity?

No. **Gravity Direction** only changes the direction of the fall. The ground, the steps and the ceiling are always searched in vertical.

---

## 13. Does the frame rate change the movement?

It walks the same distance at any frame rate. The jumps are about 10 centimetres higher at 30 frames per second than at 144.

---

## 14. Why is `PlayerInput` ambiguous?

The Input System has another class with the same name. Choose the one of this module at the top of the file:

```csharp
using PlayerInput = WealksPlayground.Components.CharacterControllers.Runtime.Common.Components.PlayerInput;
```
