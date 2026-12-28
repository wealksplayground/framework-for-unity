# Architecture

## Overview

`KinematicController` is an abstract `MonoBehaviour` that joins small classes, each one with a single job. A subclass gives it the input, and everything else is private.

```
CharacterControllers
    ├── Common                              (any controller)
    │       ├── PlayerInput                 (dead zone and normalization of the input)
    │       ├── PhysicsCheck                (sweeps for the ground, the ceiling and the room to stand up)
    │       ├── GroundCheck, HeadCheck      (what those sweeps mean)
    │       └── Crouch                      (height of the collider)
    └── Kinematic                           (controllers that move the transform)
            ├── KinematicController (base)  (order of each frame)
            ├── KinematicForces             (sum of the forces)
            ├── KinematicMovement           (acceleration of the walk, internal)
            ├── KinematicGravity            (fall)
            ├── KinematicJump               (jump)
            └── KinematicCollisionResolver  (collide and slide, internal)
```

---

## Steps of a frame

```
Update()
    ├── OnUpdate(deltaTime)                 ← the subclass pushes the input
    ├── PhysicsCheck.CheckHits()            ← ground, ceiling and room to stand up, in one pass
    ├── GroundCheck                         → IsGrounded, IsNearGround, normal and angle of the ground
    ├── KinematicGravity                    ← stops on the ground, accelerates in the air
    ├── KinematicMovement                   ← speeds up or slows down towards the direction
    ├── KinematicJump                       ← starts, grows or runs out. HeadCheck cuts it off under a ceiling
    ├── Crouch                              ← changes the height of the collider
    ├── KinematicForces.Resolve()           → displacement of the frame
    ├── KinematicCollisionResolver.Resolve()  → position without collisions
    └── NormalizedSpeed
```

While the game is paused, with `Time.timeScale` at `0`, all of it is skipped.

---

## Forces

The walk, the jump and the gravity each have a `KinematicForce`, with a direction and a speed. `KinematicForces` adds them and multiplies them by the time, and the result is what the character moves in the frame if nothing stops it. Each class only knows its own force, so changing the jump does not touch the gravity.

- **Walk** — the speed goes towards the direction multiplied by the maximum speed, with `acceleration` when it grows and `deceleration` when it stops or turns back.
- **Gravity** — the speed grows with `gravityStrength` up to `gravityTerminalVelocity`. On the ground, or on a step, it is `0`.
- **Jump** — it starts at `jumpStrength`, grows while it is held, up to `jumpTime`, and then goes down with `jumpDecay`. The height comes from the difference with the gravity. Landing ends it, so the next one can start in the same frame.

---

## Collisions

`KinematicCollisionResolver` moves the collider along the displacement up to three times per frame. On the ground, the displacement first takes the slope of the floor, so the character does not jump when it goes down. Then, each time that it hits something:

1. It moves up to the contact, minus `skinWidth`.
2. The angle of the surface says what to do with the rest of the displacement:

| Surface | Angle with the floor | What happens |
|---|---|---|
| Ground | Up to `groundCheckMaxSlopeAngle` | The character follows it. |
| Wall | Between both | If it is a step, the character goes up. If not, it slides along the foot of the wall, or along the wall itself in the air. |
| Ceiling | From `125`° | The character stops going up. |

3. If the new direction goes against the previous surface, the character slides along the line where the two of them meet. It is what happens in the corners.

A wall is a step when the character is on the ground, the collider fits over it `stepHeight` higher, there is ground on its top, and there is room for the head. Going up takes several frames, during which the gravity is off. After a jump or a fall, no wall is a step until the character lands.

---

## Class hierarchy

```mermaid
classDiagram
    class KinematicController {
        <<abstract>>
        #IsGrounded bool
        #IsNearGround bool
        #NormalizedSpeed float
        #MovementMaxSpeed float
        #OnJumped event
        #OnCrouching event
        #SetMovementDirection(direction)
        #SetMovementSpeed(speed)
        #SetJump(held)
        #SetCrouch(held)
        #OnAwake()
        #OnStart()
        #OnUpdate(deltaTime)
    }

    class KinematicForces {
        +AddForce(force)
        +RemoveForce(force)
        +Resolve(type, deltaTime) Vector3
    }

    class KinematicForce {
        +Type KinematicForceType
        +Axis Vector3
        +Strength float
    }

    class KinematicMovement {
        <<internal>>
    }

    class KinematicCollisionResolver {
        <<internal>>
    }

    KinematicController --> PhysicsCheck
    KinematicController --> GroundCheck
    KinematicController --> HeadCheck
    KinematicController --> Crouch
    KinematicController --> KinematicForces
    KinematicController --> KinematicMovement
    KinematicController --> KinematicGravity
    KinematicController --> KinematicJump
    KinematicController --> KinematicCollisionResolver
    KinematicMovement --> KinematicForce
    KinematicGravity --> KinematicForce
    KinematicJump --> KinematicForce
    KinematicForces o-- KinematicForce
```

---

## Design decisions

### Why not a Rigidbody or a CharacterController?

A `Rigidbody` moves with the physics engine, so an exact jump or a stop without sliding means fighting against it. Unity's `CharacterController` solves the collisions, but its rules are closed. Here the acceleration, the jump, the steps and the slopes are code that you can read and change.

### Why is it abstract?

It does not know who controls the character. The same base works for a player with a keyboard, for an enemy or for a replay, because all of them push a direction, a jump and a crouch. The module does not depend on the Input System either.

### Why does it take the direction in world space?

Because each view needs a different one: a first person character walks to where it looks, and a top-down one to a side of the screen. The subclass does that change in one line, and the controller does not need to know the camera.

### Why are the members protected?

What the rest of the game can see is a decision of each game. The characters of the samples publish the state that their scenes show, and an enemy could publish nothing.

### Why does it check the physics once per frame?

The ground, the ceiling and the room to stand up are searched together, before anything moves. All the classes work with the same picture of the scene, without repeating sweeps or creating garbage.
