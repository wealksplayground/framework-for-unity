# API Reference

## ObjectInspector

```csharp
public class ObjectInspector
```

The main entry point. Drives a single object inspection from an external `Update` loop.

### Constructor

| Signature | Description |
|---|---|
| `ObjectInspector(InspectorConfiguration configuration)` | Stores the configuration that drives the inspection: allowed navigation, ease-in/ease-out duration, per-channel smoothing factors, clamp ranges, and axis-inversion flags. |

> A `TransitionDuration` of `0` or less makes the ease-in and ease-out instant.

### Properties

| Property | Description |
|---|---|
| `InspectorState State` | Current lifecycle phase of the inspection. |

### Events

| Event | Description |
|---|---|
| `event Action OnInspectionStarted` | Raised at the start of `StartInspection`. |
| `event Action OnInspectionFinished` | Raised once the object has fully returned to its original pose, and also immediately when the inspected object is destroyed mid-inspection, so the consumer always gets a clean teardown signal (for example to unpossess the pawn). |

### Inspection control

| Method | Description |
|---|---|
| `void StartInspection(Transform inspectObject, Vector3 inspectPosition, Quaternion inspectRotation, Vector3 inspectScale)` | Captures the object's original pose and eases it toward the inspection anchor. Position and rotation are in world space, and the scale is local. Ignored when `inspectObject` is null or another inspection is in progress. |
| `void EndInspection()` | Eases the object from its current pose back to the original one. Does nothing when no inspection is in progress. If the inspected object was destroyed, it closes the inspection at once and fires `OnInspectionFinished`. |

### Navigation input

| Method | Description |
|---|---|
| `void SetRotationOffset(Vector2 rotationOffset)` | Accumulates a rotation input, clamped to the configured rotation ranges. Ignored unless `Rotate` is enabled. |
| `void SetZoomOffset(float zoomOffset)` | Accumulates a zoom (scale) input, clamped to the configured scale range. Ignored unless `Zoom` is enabled. |
| `void SetPanOffset(Vector2 panOffset)` | Accumulates a pan input, clamped to the configured pan ranges. Ignored unless `Pan` is enabled. |

> The setters accumulate input that `Update` applies while the state is `Inspecting`. An offset given during the ease-in is kept until that phase begins, and during the ease-out it has no effect. To discard the input of the ease-in, call the setters only while `State` is `Inspecting`.

### Update loop driver

| Method | Description |
|---|---|
| `void Update(float deltaTime)` | Advances the active transition by one step. Drive it from a `MonoBehaviour.Update` with the frame delta time. If the inspected object was destroyed, it closes the inspection cleanly and fires `OnInspectionFinished`. The interactive smoothing is framerate-independent and bounded, so the object never overshoots its target pose regardless of frame rate. |

---

## InspectorConfiguration

```csharp
[Serializable]
public class InspectorConfiguration
```

Settings that drive an `ObjectInspector`. Every member is serialized, so the configuration can be authored from the inspector.

| Member | Type | Description |
|---|---|---|
| `Navigation` | `InspectNavigation` | Bitmask of the interactions allowed while inspecting (rotate, zoom, pan). |
| `TransitionDuration` | `float` | Ease-in/ease-out duration in seconds; values ≤ 0 make the transition instant. |
| `RotationSmooth` | `float` | Smoothing rate applied when easing the object toward its target rotation while inspecting. Higher is snappier; the easing is framerate-independent and bounded, so it never overshoots. |
| `ZoomSmooth` | `float` | Smoothing rate applied when easing the object toward its target scale while inspecting. Higher is snappier; the easing is framerate-independent and bounded, so it never overshoots. |
| `PanSmooth` | `float` | Smoothing rate applied when easing the object toward its target position while inspecting. Higher is snappier; the easing is framerate-independent and bounded, so it never overshoots. |
| `RotationXRange` | `InspectorRange?` | Optional clamp for the accumulated rotation around the X axis. Null leaves it unbounded. In the inspector, enable **Limit Rotation X** and set **Rotation X Range**. |
| `RotationYRange` | `InspectorRange?` | Optional clamp for the accumulated rotation around the Y axis. Null leaves it unbounded. In the inspector, enable **Limit Rotation Y** and set **Rotation Y Range**. |
| `PanXRange` | `InspectorRange` | Clamp for the accumulated horizontal (X) pan offset. |
| `PanYRange` | `InspectorRange` | Clamp for the accumulated vertical (Y) pan offset. |
| `ScaleRange` | `InspectorRange` | Clamp for the accumulated zoom (scale) offset. |
| `InvertRotationYAxis` | `bool` | When true, inverts the vertical rotation input. |
| `InvertRotationXAxis` | `bool` | When true, inverts the horizontal rotation input. |

---

## InspectorRange

```csharp
[Serializable]
public struct InspectorRange
```

Inclusive minimum/maximum range used to clamp an inspection value such as a rotation, pan, or scale offset.

| Member | Description |
|---|---|
| `InspectorRange(float min, float max)` | Creates a range with the given bounds. |
| `float Min` | Lower bound of the range. |
| `float Max` | Upper bound of the range. |
| `float Clamp(float value)` | Clamps the given value to the `[Min, Max]` range. |

---

## InspectNavigation

```csharp
[Flags]
public enum InspectNavigation
```

Bitmask of the interactions allowed while inspecting. Combine values with the bitwise OR operator.

| Value | Description |
|---|---|
| `None` | No interaction; the object stays fixed at the anchor. |
| `Rotate` | The object can be rotated with the rotation input. |
| `Zoom` | The object can be zoomed (scaled) with the zoom input. |
| `Pan` | The object can be panned (repositioned) with the pan input. |

---

## InspectorState

```csharp
public enum InspectorState
```

Lifecycle phases of the inspector. Managed internally and not required by callers.

| Value | Description |
|---|---|
| `None` | Idle; no object is being inspected. |
| `StartInspection` | Easing the object from its original pose toward the anchor. |
| `Inspecting` | Holding at the anchor and consuming rotate, zoom, and pan input. |
| `FinishInspection` | Easing the object from its current pose back to the original one. |
