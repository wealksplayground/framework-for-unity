# Object Inspector

An externally-driven object inspector for Unity. Eases a target transform from its original pose to a fixed inspection anchor and — based on the enabled navigation flags — lets the player rotate the object, zoom it, and pan its position, returning it to its original pose when the inspection ends. Driven by an external `Update` loop.

---

## Features

- **Smooth transitions** — the object eases in to the inspection anchor and eases back out to its original pose, capturing the starting pose so no visual snap occurs.
- **Flag-based navigation** — enable any mix of `Rotate`, `Zoom`, and `Pan` through a single `[Flags]` bitmask.
- **Clamp ranges** — optional per-axis clamps for rotation and required clamps for pan and zoom through `InspectorRange`.
- **Axis inversion** — invert the horizontal and vertical rotation input independently.
- **Return without snapping** — the exit transition eases from the object's current (manipulated) pose, not from the anchor, so it never jumps.
- **Framerate-independent navigation** — the interactive rotate/zoom/pan easing is framerate-independent and bounded, so the object converges on its target pose without overshoot at any frame rate.
- **Start / Finish events** — `OnInspectionStarted` and `OnInspectionFinished` mark the boundaries of an inspection; `OnInspectionFinished` also fires if the inspected object is destroyed mid-inspection, so cleanup always runs.
- **Engine-agnostic clock** — the inspector has no internal timer; you feed it a delta time via `Update`, so it works with any loop.
- **Coroutine-free** — no `MonoBehaviour`, no `IEnumerator`, no `WaitForSeconds` allocations.
- **Pure C# class** — no `MonoBehaviour` dependency; plug it into any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using WealksPlayground.Systems.ObjectInspector.Runtime;
using WealksPlayground.Systems.ObjectInspector.Runtime.POCOs;
using UnityEngine;

public class ExampleBehaviour : MonoBehaviour {
    [SerializeField] private InspectorConfiguration configuration;
    [SerializeField] private Transform anchor;
    [SerializeField] private Transform target;

    private ObjectInspector inspector;

    private void Awake() {
        inspector = new ObjectInspector(configuration);
    }

    private void Start() {
        inspector.StartInspection(target, anchor.position, anchor.rotation, anchor.localScale);
    }

    private void Update() {
        inspector.SetRotationOffset(Vector2.zero);
        inspector.SetZoomOffset(0f);
        inspector.SetPanOffset(Vector2.zero);
        inspector.Update(Time.deltaTime);
    }
}
```

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Class structure, state flow, and design decisions |
| [API Reference](Documentation/API.md) | Full public API with all methods |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |

---

## License

[MIT](LICENSE.md)
