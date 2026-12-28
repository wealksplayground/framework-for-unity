# API Reference

## ObjectDetector&lt;T&gt;

```csharp
public class ObjectDetector<T> where T : Component, IDetectable
```

The main entry point. Tracks the detectable components resolved by an `IDetectionStrategy` and reconciles the set on every update.

### Constructor

| Signature | Description |
|---|---|
| `ObjectDetector(IDetectionStrategy detectionStrategy)` | Creates a detector driven by the given strategy. |

### Properties

| Member | Type | Description |
|---|---|---|
| `DetectedObjects` | `IReadOnlyList<T>` | Allocation-free read-only view of the currently detected objects. |

### Methods

| Signature | Description |
|---|---|
| `void UpdateDetection()` | Queries the strategy and reconciles its result with the current set, firing `OnDetected` / `OnLostDetection`. |
| `void SetDetectedObjects(IReadOnlyList<T> forcedObjects)` | Reconciles the detected set against an externally supplied collection instead of the strategy result. |
| `void ClearDetection()` | Clears every detected object, firing `OnLostDetection` on each one that has not been destroyed. |

---

## IDetectionStrategy

```csharp
public interface IDetectionStrategy
```

Strategy that resolves which detectable components are currently visible to a detector.

| Signature | Description |
|---|---|
| `IReadOnlyList<T> DetectObjects<T>() where T : Component, IDetectable` | Evaluates the detection rule and returns the currently detected components. The returned list may be a reused buffer and must be consumed immediately. Strategies are null-safe: when a required reference (camera, cursor, or target) is missing, the method returns an empty collection instead of throwing. |

---

## IDetectable

```csharp
public interface IDetectable
```

Contract for components that can be tracked by a detector.

| Member | Type | Description |
|---|---|---|
| `CanBeDetected` | `bool` | True when the object is currently eligible to be detected. |
| `OnDetected()` | `void` | Invoked once when the object enters the detected set. |
| `OnLostDetection()` | `void` | Invoked once when the object leaves the detected set. |

---

## ICursor

```csharp
public interface ICursor
```

Abstraction over a screen-space pointer used by `CursorStrategy`.

| Member | Type | Description |
|---|---|---|
| `Position` | `Vector2` | Current cursor position in screen-space pixels. |

---

## Strategies

### ObjectPositionStrategy

```csharp
public class ObjectPositionStrategy : IDetectionStrategy
```

Detects objects within a spherical range of a target, filtered by a maximum horizontal (XZ) and vertical (Y) distance. Returns an empty collection when `Target` is null.

| Signature | Description |
|---|---|
| `ObjectPositionStrategy(Transform target, LayerMask detectMask, float radius, float maxDistanceXZ, float maxDistanceY)` | Creates the strategy with its query settings. |

| Property | Type | Description |
|---|---|---|
| `Target` | `Transform` | Transform the detection sphere is centered on. |
| `Radius` | `float` | Radius of the overlap sphere used to gather candidates. |
| `MaxDistanceXZ` | `float` | Maximum horizontal (XZ) distance a candidate may be from the target. |
| `MaxDistanceY` | `float` | Maximum vertical (Y) distance a candidate may be from the target. |

### ObjectOrientationStrategy

```csharp
public class ObjectOrientationStrategy : IDetectionStrategy
```

Detects objects within range that also fall inside the target's horizontal field of view. Returns an empty collection when `Target` is null.

| Signature | Description |
|---|---|
| `ObjectOrientationStrategy(Transform target, LayerMask detectMask, float radius, float fov, float maxDistanceXZ, float maxDistanceY)` | Creates the strategy with its query settings. |

| Property | Type | Description |
|---|---|---|
| `Target` | `Transform` | Transform whose position and forward direction define the detection cone. |
| `Radius` | `float` | Radius of the overlap sphere used to gather candidates. |
| `FOV` | `float` | Field of view angle in degrees. Setting it recomputes the cached cosine threshold. |
| `MaxDistanceXZ` | `float` | Maximum horizontal (XZ) distance a candidate may be from the target. |
| `MaxDistanceY` | `float` | Maximum vertical (Y) distance a candidate may be from the target. |

### CursorStrategy

```csharp
public class CursorStrategy : IDetectionStrategy
```

Detects the object under the cursor by casting a ray from the camera through the cursor position. Returns an empty collection when the camera or cursor is null.

| Signature | Description |
|---|---|
| `CursorStrategy(ICursor cursor, Camera camera, LayerMask detectMask, bool singleHit = true)` | Creates the strategy with its cursor, camera, and layer mask. Set `singleHit` to `false` to report every collider along the ray. |

| Property | Type | Description |
|---|---|---|
| `Cursor` | `ICursor` | Cursor providing the screen-space position the ray is cast through. |
| `Camera` | `Camera` | Camera used to convert the cursor position into a world-space ray. |

### CameraStrategy

```csharp
public class CameraStrategy : IDetectionStrategy
```

Detects the objects hit by a ray cast from the camera through the center of the viewport, optionally stopping at the first hit. Returns an empty collection when the camera is null.

| Signature | Description |
|---|---|
| `CameraStrategy(Camera camera, LayerMask detectMask, float distance = Mathf.Infinity, bool singleHit = true)` | Creates the strategy with its camera, layer mask, maximum ray distance, and single-hit mode. Set `singleHit` to `false` to report every collider along the ray. |

---

## DetectionStrategyType

```csharp
public enum DetectionStrategyType
```

Names a detection strategy, for example to choose it from the Inspector. The module does not read it: your code creates the strategy of each value.

| Value | Description |
|---|---|
| `None` | No strategy assigned. |
| `ObjectOrientation` | Detects objects within range that fall inside the detector's field of view. |
| `ObjectPosition` | Detects objects within a spherical range, filtered by horizontal and vertical distance. |
| `Cursor` | Detects the object under the cursor by casting a ray from the camera. |
| `Camera` | Detects the object in front of the camera by casting a ray from its center. |
