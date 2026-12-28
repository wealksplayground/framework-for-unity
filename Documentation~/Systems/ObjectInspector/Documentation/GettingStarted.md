# Getting Started

This guide walks through every step needed to use the Object Inspector system in a Unity project.

---

## Step 1 — Create the inspector

`ObjectInspector` is a plain C# class. Create one instance wherever it makes sense for your architecture — typically in the `Awake` method of a controlling `MonoBehaviour`. The constructor takes a single `InspectorConfiguration`, a `[Serializable]` POCO that holds the allowed navigation, the transition duration, the per-channel smoothing factors, the clamp ranges, and the axis-inversion flags.

Because `InspectorConfiguration` is serializable, the simplest approach is to expose it as a `[SerializeField]` field and author its values — including the `InspectorRange` clamps — from the inspector:

```csharp
[SerializeField] private InspectorConfiguration configuration;

private ObjectInspector inspector;

private void Awake() {
    inspector = new ObjectInspector(configuration);
}
```

The rotation clamps are optional: enable **Limit Rotation X** or **Limit Rotation Y** to apply their range. Without them the object rotates freely.

You can also build the configuration in code. Pan and zoom need their ranges, because an unset range keeps the value at 0:

```csharp
var configuration = new InspectorConfiguration {
    Navigation = InspectNavigation.Rotate | InspectNavigation.Zoom | InspectNavigation.Pan,
    TransitionDuration = 0.5f,
    RotationSmooth = 10f,
    ZoomSmooth = 10f,
    PanSmooth = 10f,
    RotationXRange = new InspectorRange(-80f, 80f),
    PanXRange = new InspectorRange(-1f, 1f),
    PanYRange = new InspectorRange(-1f, 1f),
    ScaleRange = new InspectorRange(-0.5f, 0.5f)
};

inspector = new ObjectInspector(configuration);
```

---

## Step 2 — Drive it from Update

The inspector has no internal clock. Feed the navigation offsets through `SetRotationOffset`, `SetZoomOffset`, and `SetPanOffset`, then advance the inspector with a delta time by calling `Update`. It is safe to pass live input every frame: an offset given during the ease-in is applied when the object reaches the `Inspecting` phase, and during the ease-out it has no effect.

```csharp
private void Update() {
    inspector.SetRotationOffset(rotationInput);
    inspector.SetZoomOffset(zoomInput);
    inspector.SetPanOffset(panInput);
    inspector.Update(Time.deltaTime);
}
```

`SetRotationOffset` and `SetPanOffset` take a `Vector2`; `SetZoomOffset` takes a single `float`.

---

## Step 3 — Start an inspection

Call `StartInspection` with the object to inspect and the pose of the inspection anchor: position and rotation in world space, and local scale. The object's original pose is captured automatically so it can be restored later.

```csharp
inspector.StartInspection(
    inspectObject: target,
    inspectPosition: anchor.position,
    inspectRotation: anchor.rotation,
    inspectScale: anchor.localScale);
```

Passing a null object is a no-op, so you do not need to null-check the target yourself. The call is also ignored while another inspection is in progress.

---

## Step 4 — Choose the navigation

The `InspectNavigation` flags decide which interactions are live while inspecting. Set them on the configuration, combining them with the bitwise OR operator:

```csharp
// Rotate only
var rotateOnly = new InspectorConfiguration { Navigation = InspectNavigation.Rotate, RotationSmooth = 10f };

// Rotate and zoom, no panning
var rotateAndZoom = new InspectorConfiguration {
    Navigation = InspectNavigation.Rotate | InspectNavigation.Zoom,
    RotationSmooth = 10f,
    ZoomSmooth = 10f,
    ScaleRange = new InspectorRange(-0.5f, 0.5f)
};
```

Any offset whose flag is not enabled is ignored, even if you keep feeding it through the setters.

---

## Step 5 — End the inspection

Call `EndInspection` to send the object back to its original pose. The return eases from the object's current, manipulated pose, so it never snaps back to the anchor.

```csharp
inspector.EndInspection();
```

Calling it while nothing is being inspected does nothing.

---

## Step 6 — React to the events

Subscribe to `OnInspectionStarted` and `OnInspectionFinished` to drive UI, audio, or camera changes around the inspection.

```csharp
private void OnEnable() {
    inspector.OnInspectionStarted += HandleInspectionStarted;
    inspector.OnInspectionFinished += HandleInspectionFinished;
}

private void OnDisable() {
    inspector.OnInspectionStarted -= HandleInspectionStarted;
    inspector.OnInspectionFinished -= HandleInspectionFinished;
}
```

`OnInspectionFinished` fires once the object has fully returned to its original pose, making it a natural place to re-enable gameplay input. It also fires if the inspected object is destroyed mid-inspection, so cleanup tied to the end of an inspection always runs.
