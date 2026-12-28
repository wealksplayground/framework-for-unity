# Getting Started

This guide walks through every step needed to use the Object Detector system in a Unity project.

---

## Step 1 — Make your objects detectable

Any `Component` that should be detected implements `IDetectable`. It must be on the same GameObject as a collider, in one of the layers of the strategy mask. The `CanBeDetected` gate lets an object opt out at runtime (dead, hidden, invulnerable, ...).

```csharp
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

public class Enemy : MonoBehaviour, IDetectable {
    private bool isAlive = true;

    public bool CanBeDetected => isAlive;

    public void OnDetected() {
        // e.g. enable an outline, start reacting to the player...
    }

    public void OnLostDetection() {
        // e.g. disable the outline, go back to idle...
    }
}
```

---

## Step 2 — Choose a strategy

The strategy decides *how* objects are detected. Four are provided; pick the one that matches your use case.

```csharp
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Strategies;

// Everything within range, filtered by horizontal and vertical distance.
var positionStrategy = new ObjectPositionStrategy(transform, detectMask, radius, maxDistanceXZ, maxDistanceY);

// Same, but only inside a horizontal field of view.
var orientationStrategy = new ObjectOrientationStrategy(transform, detectMask, radius, fov, maxDistanceXZ, maxDistanceY);

// The object under the cursor.
var cursorStrategy = new CursorStrategy(cursor, Camera.main, detectMask);

// The objects hit by a ray cast through the center of the camera's viewport.
var cameraStrategy = new CameraStrategy(Camera.main, detectMask);
```

---

## Step 3 — Create the detector

`ObjectDetector<T>` is a plain C# class. Create one instance, typed to your detectable component, wherever it makes sense — typically in `Awake`.

```csharp
private ObjectDetector<Enemy> detector;

private void Awake() {
    var strategy = new ObjectPositionStrategy(transform, detectMask, radius, maxDistanceXZ, maxDistanceY);
    detector = new ObjectDetector<Enemy>(strategy);
}
```

---

## Step 4 — Drive it from Update

The detector has no internal clock. Call `UpdateDetection()` each frame (or on whatever cadence you need). It fires `OnDetected` / `OnLostDetection` on the objects that enter and leave the set.

```csharp
private void Update() {
    detector.UpdateDetection();
}
```

---

## Step 5 — Read the detected objects

`DetectedObjects` is a read-only view of the current set. Reading it allocates nothing. In code that runs every frame, iterate it with a `for` loop, because a `foreach` over an `IReadOnlyList<T>` allocates its enumerator.

```csharp
for (var i = 0; i < detector.DetectedObjects.Count; i++)
    Debug.DrawLine(transform.position, detector.DetectedObjects[i].transform.position, Color.red);
```

---

## Step 6 — Forcing or clearing the set

You can bypass the strategy and reconcile against your own list — useful for scripted sequences or tests. `SetDetectedObjects` fires the same enter/leave callbacks as a normal update. The next `UpdateDetection` replaces the forced set with the result of the strategy, so stop calling it while you force the set.

```csharp
detector.SetDetectedObjects(scriptedTargets);
```

To drop everything and fire `OnLostDetection` on every current object:

```csharp
detector.ClearDetection();
```

---

## Step 7 — Using the cursor strategy

`CursorStrategy` needs an `ICursor` so it stays decoupled from any specific input source. Implement it over whatever provides a screen position — the New Input System, a UI pointer, a virtual joystick, ...

```csharp
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

public class MouseCursor : MonoBehaviour, ICursor {
    public Vector2 Position => Mouse.current.position.ReadValue();
}
```

Then feed it to the strategy:

```csharp
var strategy = new CursorStrategy(mouseCursor, Camera.main, detectMask);
detector = new ObjectDetector<Selectable>(strategy);
```
