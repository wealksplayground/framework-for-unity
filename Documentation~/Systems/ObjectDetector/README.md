# Object Detector

A strategy-based object detection system for Unity. An `ObjectDetector<T>` tracks the set of detectable components resolved by a pluggable `IDetectionStrategy`, firing `OnDetected` when objects enter the set and `OnLostDetection` when they leave — allocation-free and driven by an external `Update` loop.

---

## Features

- **Pluggable strategies** — choose *how* objects are detected: position range, orientation (field of view), cursor ray, or camera ray. Add your own by implementing `IDetectionStrategy`.
- **Enter / leave callbacks** — detectable objects react through `IDetectable.OnDetected` and `IDetectable.OnLostDetection`, invoked exactly once per transition.
- **Generic and type-safe** — `ObjectDetector<T>` tracks any `Component` that implements `IDetectable`.
- **Detectability gate** — objects opt out at any time through `IDetectable.CanBeDetected`.
- **Allocation-free hot path** — reuses internal buffers, so per-frame detection produces no GC pressure and uses no LINQ.
- **Non-allocating physics queries** — strategies rely on `OverlapSphereNonAlloc` / `RaycastNonAlloc` with a fixed-size buffer.
- **Engine-agnostic clock** — the detector has no internal loop; you call `UpdateDetection` from wherever suits your architecture.
- **Pure C# classes** — no `MonoBehaviour` dependency; plug them into any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime;
using WealksPlayground.Systems.ObjectDetector.Runtime.Strategies;

public class EnemySensor : MonoBehaviour {
    [SerializeField] private LayerMask detectMask;
    [SerializeField] private float radius = 10f;

    private ObjectDetector<Enemy> detector;

    private void Awake() {
        var strategy = new ObjectPositionStrategy(transform, detectMask, radius, radius, radius);
        detector = new ObjectDetector<Enemy>(strategy);
    }

    private void Update() {
        detector.UpdateDetection();
    }
}
```

`Enemy` is any `Component` that implements `IDetectable`.

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Class structure, execution flow, and design decisions |
| [API Reference](Documentation/API.md) | Full public API with all types and members |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |

---

## License

[MIT](LICENSE.md)
