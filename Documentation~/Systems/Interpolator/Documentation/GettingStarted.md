# Getting Started

This guide walks through every step needed to use the Interpolator system in a Unity project.

---

## Step 1 — Create the Interpolator

`Interpolator` is a plain C# class. Create one instance wherever it makes sense for your architecture — typically in the `Awake` method of a controlling `MonoBehaviour`.

```csharp
private Interpolator interpolator;

private void Awake() {
    interpolator = new Interpolator();
}
```

---

## Step 2 — Drive it from Update and FixedUpdate

The `Interpolator` has no internal clock. You must forward Unity's delta time each frame.

```csharp
private void Update() {
    interpolator.Update(Time.deltaTime);
}

private void FixedUpdate() {
    interpolator.FixedUpdate(Time.fixedDeltaTime);
}
```

Use `InterpolationTimeType.DeltaTime` for visual/UI interpolations and `InterpolationTimeType.FixedDeltaTime` for physics-related ones.

---

## Step 3 — Register an interpolation

### Example: Lerp a float over time

```csharp
var config = new InterpolationConfiguration<float> {
    Key = "fade-out",
    OnInterpolation = alpha => canvasGroup.alpha = alpha,
    OnComplete = () => gameObject.SetActive(false)
};

var timeConfig = new TimeInterpolationConfiguration {
    Duration = 1.5f
};

bool added = interpolator.TryAddLerp(
    InterpolationTimeType.DeltaTime,
    from: 1f,
    to: 0f,
    config,
    timeConfig
);
```

### Example: SmoothDamp a Vector3

```csharp
var config = new InterpolationConfiguration<Vector3> {
    Key = "camera-follow",
    OnInterpolation = pos => transform.position = pos
};

var smoothConfig = new SmoothDampInterpolationConfiguration {
    SmoothTime = 0.3f,
    Threshold = 0.01f
};

interpolator.TryAddSmoothDamp(
    InterpolationTimeType.DeltaTime,
    from: transform.position,
    to: targetPosition,
    config,
    smoothConfig
);
```

---

## Step 4 — Pause and Resume

Pausing suspends evaluation without removing the interpolation from the active collections.

```csharp
interpolator.TryPauseInterpolation("fade-out");

// ... later ...

interpolator.TryResumeInterpolation("fade-out");
```

Both methods return `false` and log an error if the key is not found or the state is already as requested.

---

## Step 5 — Remove manually

Completed interpolations are removed automatically. To cancel an interpolation early:

```csharp
interpolator.TryRemoveInterpolation("camera-follow");
```

---

## Step 6 — AnimationCurve remapping

Supply an `AnimationCurve` in `TimeInterpolationConfiguration` to remap the normalized time before it is passed to the underlying Unity API.

```csharp
var timeConfig = new TimeInterpolationConfiguration {
    Duration = 0.5f,
    Curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f),
    ClampCurveResult = false
};
```

A curve that leaves [0, 1] (e.g., back or elastic easing) carries the value past `from` or `to`. Set `ClampCurveResult = true` to keep it between them.

The last value reported is the one at the end of the curve: a curve that ends at 1 finishes exactly on `to`, and one that ends at 0 finishes on `from`.
