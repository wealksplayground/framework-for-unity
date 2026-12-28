# Architecture

## Overview

The system is built around two pure C# abstractions:

- **`ObjectDetector<T>`** — owns the *state*: which objects are currently detected, and the transitions in and out of that set.
- **`IDetectionStrategy`** — owns the *rule*: which objects should be considered detected right now.

This separation is the **Strategy pattern**. The detector never knows *how* objects are found; it only reconciles whatever the strategy returns against what it already tracked. Swapping detection behaviour is a matter of passing a different strategy — no change to the detector.

Both types are plain classes — no `MonoBehaviour`, no internal clock. A consuming `MonoBehaviour` drives the detector by calling `UpdateDetection()` from whatever loop is appropriate.

---

## Class Structure

```mermaid
classDiagram
    direction TB

    class ObjectDetector~T~ {
        -IDetectionStrategy detectionStrategy
        -HashSet~T~ detectedObjects
        -List~T~ detectedObjectsList
        -HashSet~T~ incomingObjects
        -List~T~ lostObjects
        +IReadOnlyList~T~ DetectedObjects
        +UpdateDetection()
        +SetDetectedObjects(IReadOnlyList~T~ forcedObjects)
        +ClearDetection()
    }

    class IDetectionStrategy {
        <<interface>>
        +DetectObjects~T~() IReadOnlyList~T~
    }

    class IDetectable {
        <<interface>>
        +bool CanBeDetected
        +OnDetected()
        +OnLostDetection()
    }

    class ObjectPositionStrategy
    class ObjectOrientationStrategy
    class CursorStrategy
    class CameraStrategy

    ObjectDetector~T~ o-- IDetectionStrategy : uses
    IDetectionStrategy <|.. ObjectPositionStrategy
    IDetectionStrategy <|.. ObjectOrientationStrategy
    IDetectionStrategy <|.. CursorStrategy
    IDetectionStrategy <|.. CameraStrategy
    ObjectDetector~T~ ..> IDetectable : tracks
```

---

## Set Reconciliation

Every update, the detector compares the strategy's result against its current set and derives two deltas:

- **Added** — objects in the incoming result that were not detected before → `OnDetected`.
- **Lost** — objects currently detected that are absent from the incoming result → `OnLostDetection`.

To do this without LINQ or per-frame allocations, the detector keeps several long-lived collections:

- **`detectedObjects`** — a `HashSet<T>` for O(1) membership tests.
- **`detectedObjectsList`** — a `List<T>` mirror of the set, exposed through a cached `ReadOnlyCollection<T>` as `DetectedObjects` so reads allocate nothing.
- **`incomingObjects`** — a reusable `HashSet<T>` filled from the strategy result each frame, giving O(1) "is this still detected?" checks.
- **`lostObjects`** — a reusable `List<T>` scratch buffer for objects leaving the set.

```csharp
private void IntersectDetectedObjects(IReadOnlyList<T> objects) {
    incomingObjects.Clear();
    for (var i = 0; i < objects.Count; i++)
        incomingObjects.Add(objects[i]);

    for (var i = 0; i < objects.Count; i++) {
        var detected = objects[i];
        if (!detectedObjects.Contains(detected))
            AddDetectedObject(detected);
    }

    lostObjects.Clear();
    foreach (var detected in detectedObjects)
        if (!incomingObjects.Contains(detected))
            lostObjects.Add(detected);

    for (var i = 0; i < lostObjects.Count; i++)
        RemoveDetectedObject(lostObjects[i]);
}
```

The lost objects are collected into `lostObjects` **before** any removal, because removing from `detectedObjects` while iterating it would corrupt the enumeration.

---

## Execution Flow (per update)

```
MonoBehaviour.Update()
  └── ObjectDetector.UpdateDetection()
        ├── strategy.DetectObjects<T>()             ← returns a reused buffer
        └── IntersectDetectedObjects(result)
              ├── fill incomingObjects from result
              ├── for each incoming not yet detected → AddDetectedObject → OnDetected
              ├── collect detected not in incoming   → lostObjects
              └── for each lost → RemoveDetectedObject → OnLostDetection
```

---

## The Strategies

Each strategy implements `DetectObjects<T>()` and shares the same shape:

1. Run a **non-allocating** physics query into a fixed-size buffer (`OverlapSphereNonAlloc` or `RaycastNonAlloc`). With `singleHit`, the ray strategies use `Physics.Raycast` and only check the first collider.
2. For each hit, `TryGetComponent<T>` and check `CanBeDetected`.
3. Apply the strategy-specific rule and collect the survivors into a **reused list buffer**.

Before running the query, each strategy checks the references its rule depends on (`Camera`, `Cursor`, or `Target`). If a required reference is missing, the strategy short-circuits and returns the empty reused buffer instead of throwing, so a detector keeps running and simply reports nothing detected that frame.

| Strategy | Rule |
|---|---|
| `ObjectPositionStrategy` | Within `Radius`, and within `MaxDistanceXZ` (horizontal) and `MaxDistanceY` (vertical). |
| `ObjectOrientationStrategy` | Same distance rule, plus the candidate must fall inside the target's horizontal field of view (`FOV`). |
| `CursorStrategy` | The colliders hit by a ray cast from the camera through the cursor position. |
| `CameraStrategy` | The colliders hit by a ray cast from the camera through the center of the viewport. |

### The reused buffer and the generic method

`IDetectionStrategy.DetectObjects<T>()` is a **generic method**, so the element type is only known per call — a strategy cannot declare a `List<T>` field. To stay allocation-free while preserving the public interface, each strategy stores the buffer as an `object` and lazily creates the typed `List<T>` on first use:

```csharp
private List<T> GetReusableBuffer<T>() where T : Component, IDetectable {
    if (detectedBuffer is List<T> buffer) {
        buffer.Clear();
        return buffer;
    }

    var newBuffer = new List<T>(MAX_HITS);
    detectedBuffer = newBuffer;
    return newBuffer;
}
```

In practice a strategy instance is always queried for the same `T`, so the list is allocated exactly once and reused every frame thereafter.

---

## Design Decisions

### Why the Strategy pattern?

Detection rules are the part most likely to change or multiply (position, cone of vision, cursor, sound radius, ...). Isolating each rule behind `IDetectionStrategy` keeps `ObjectDetector<T>` free of branching and lets new rules be added without touching it.

### Why a double index (set + list)?

The `HashSet<T>` gives O(1) membership for reconciliation, while the `List<T>` provides an ordered, indexable view for `DetectedObjects`. Keeping both in sync costs a little on add/remove but makes both the hot path and the public read allocation-free.

### Why callbacks on the detectable instead of events on the detector?

Routing enter/leave through `IDetectable.OnDetected` / `OnLostDetection` keeps each object responsible for its own reaction (highlight, sound, AI state) and avoids the detector holding a subscriber list. It mirrors the way the rest of the project favours direct, local communication over global event buses.

### Why not MonoBehaviour?

Keeping the detector and strategies as pure classes makes them testable, composable, and lifecycle-agnostic. Because the detector has no internal clock, the consuming project decides when detection runs — `Update`, `FixedUpdate`, a fixed tick, or on demand.
