# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `ObjectDetector<T>` — tracks the detectable components resolved by an `IDetectionStrategy`, reconciling the set every update.
- `UpdateDetection` — queries the strategy and fires `OnDetected` / `OnLostDetection` on objects that enter or leave the set.
- `SetDetectedObjects` — reconciles the detected set against an externally supplied collection.
- `ClearDetection` — clears every detected object, firing `OnLostDetection` on each one.
- `DetectedObjects` — allocation-free read-only view of the currently detected objects.
- `IDetectionStrategy` — strategy contract resolving which detectable components are currently visible.
- `IDetectable` — contract for components that can be detected, with a `CanBeDetected` gate and enter/leave callbacks.
- `ICursor` — abstraction over a screen-space pointer used by the cursor strategy.
- `ObjectPositionStrategy` — detects objects within a spherical range, filtered by horizontal and vertical distance.
- `ObjectOrientationStrategy` — detects objects within range that fall inside the detector's field of view.
- `CursorStrategy` — detects the object under the cursor by casting a ray from the camera.
- `CameraStrategy` — detects the objects hit by a ray cast from the camera through the center of the viewport.
- `DetectionStrategyType` — enum with a value for each strategy.
- Null-safe detection strategies: when a required reference (camera, cursor, or target) is missing, `DetectObjects<T>` returns an empty collection.
