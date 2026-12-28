# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

#### Base
- `CameraComponent` — abstract base MonoBehaviour that lives on the `Camera` GameObject (`[RequireComponent(typeof(Camera))]`), owns the tracked `Target` and the render camera, drives its own transform in `LateUpdate`, and is governed by `enabled`. Exposes `Target`, `SetTarget(Transform)`, the abstract `HandleInput(Vector2)`, the protected `RenderCamera` / `CameraTransform`, and the `UpdateCamera(float)` / `OnAwake()` / `OnTargetChanged()` hooks. Skips the update when the target is null or destroyed, holding the last valid pose.

#### Cameras
- `FirstPersonCamera` — first-person view that snaps to the target plus an offset and owns both yaw and pitch, with pitch/yaw limits, optional orientation smoothing, and an integrated, zero-mean head-bob plus idle breathing. Driven by `HandleInput(Vector2)`, `SetOrientation(float, float)`, and `SetMotion(float, bool)`.
- `TopDownCamera` — overhead arm camera covering top-down and angled isometric setups; takes no player orientation input and is configured through the Inspector or the `SetArmLength` / `SetHorizontalAngle` / `SetVerticalAngle` / `SetFocusOffset` runtime setters, with framerate-independent follow and framing smoothing.
- `ThirdPersonCamera` — classic orbit camera that swings around a target-anchored pivot at a fixed arm length, with yaw/pitch limits, smoothed position follow, collision avoidance, and optional idle auto-recenter. Driven by `HandleInput(Vector2)` and `SetOrientation(float, float)`.
- `ShoulderCamera` — over-the-shoulder action camera whose pivot is pushed to the left or right of the subject, with a runtime shoulder swap (`SwapShoulder` / `SetShoulder`), a runtime focus offset (`SetFocusOffset`), smoothed follow, and collision avoidance. Driven by `HandleInput(Vector2)` and `SetOrientation(float, float)`.

#### Common
- `CameraArm` — stateless geometry helper that computes the arm position (`CalculatePosition`) and orientation (`CalculateRotation`), plus a degenerate-safe `LookAtRotation`, keeping the pivot-to-camera distance equal to the arm length.
- `CameraCollision` — per-instance collision resolver that sweeps a `Physics.SphereCastNonAlloc` sphere along the pivot-to-desired arm, pulls in to the last clear spot, and eases back out, with `Resolve(...)` and `Reset()` and configurable blocking layers, radius, safety margin, and separate retraction and recovery times.
