# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `ObjectInspector` class — externally-driven inspector that eases an object to an inspection anchor and back to its original pose.
- `ObjectInspector(InspectorConfiguration configuration)` — constructor taking a single configuration object that holds all inspection settings.
- `StartInspection(Transform, Vector3, Quaternion, Vector3)` — captures the object's original pose and begins easing it toward the inspection anchor.
- `EndInspection` — eases the object from its current pose back to the original one, without snapping to the anchor.
- `SetRotationOffset(Vector2)` / `SetZoomOffset(float)` / `SetPanOffset(Vector2)` — accumulate navigation input for the enabled flags, clamped to the configured ranges.
- `Update(float deltaTime)` — advances the active transition by one step.
- `State` property — exposes the current `InspectorState`.
- `OnInspectionStarted` / `OnInspectionFinished` — events marking the start and end of an inspection.
- `InspectorConfiguration` — `[Serializable]` POCO holding navigation flags, transition duration, per-channel smoothing, clamp ranges, and axis-inversion flags.
- `InspectorRange` — `[Serializable]` struct clamping a value to an inclusive `[Min, Max]` range.
- `InspectNavigation` — `[Flags]` enum enabling any mix of `Rotate`, `Zoom`, and `Pan`.
- `InspectorState` — enum describing the inspector lifecycle (`None`, `StartInspection`, `Inspecting`, `FinishInspection`).
- If the inspected object is destroyed mid-inspection, the inspector closes cleanly by firing `OnInspectionFinished`, so consumers such as a possession manager can unpossess the pawn and run their teardown.
- The interactive rotate/zoom/pan smoothing is framerate-independent and bounded (`1 - exp(-smooth * deltaTime)`), so the object does not overshoot its target pose at low or variable frame rates.
