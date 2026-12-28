# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

#### Kinematic
- `KinematicController` — abstract MonoBehaviour that moves a character without a `Rigidbody`. A subclass pushes the direction, the speed, the jump and the crouch through `SetMovementDirection`, `SetMovementSpeed`, `SetJump` and `SetCrouch`, reads `IsGrounded`, `IsNearGround`, `NormalizedSpeed` and `MovementMaxSpeed`, listens to `OnJumped` and `OnCrouching`, and overrides `OnAwake`, `OnStart` and `OnUpdate`.
- Collide and slide with steps, slopes, walls, ceilings and the corners between them.
- `KinematicForce`, `KinematicForceType` and `KinematicForces` — forces that are added into the displacement of each frame.
- `KinematicGravity` — fall that accelerates up to a terminal velocity.
- `KinematicJump` — jump whose height depends on how long it is held.

#### Common
- `Crouch` — smooth change of the height of the collider, which reports its progress.
- `PhysicsCheck`, `PhysicsChecks` and `PhysicsCheckResult` — the ground, ceiling and stand-up sweeps of a frame, in a single call.
- `GroundCheck` and `HeadCheck` — read those sweeps to know whether the character is on walkable ground or has its head blocked.
- `PlayerInput` and `InputNormalizationType` — dead zone and normalization of a 2D input.

#### Samples
- Four characters with keyboard, mouse and gamepad: `FirstPersonController`, `ShoulderController`, `ThirdPersonController` and `TopDownController`.
