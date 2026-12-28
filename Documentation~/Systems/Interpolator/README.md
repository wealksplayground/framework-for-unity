# Interpolator

A key-based interpolation system for Unity. Register, pause, resume, and remove interpolations dynamically — each identified by a unique string key and driven by Unity's `Update` or `FixedUpdate` loop.

---

## Features

- **Key-based management** — every interpolation is registered with a unique string key for safe lookup, pause, resume, and removal.
- **Auto-removal on completion** — completed interpolations are removed automatically from the active collections each frame.
- **Multiple value types** — `float`, `int`, `Vector2`, `Vector3`, `Quaternion`, `Color`.
- **Multiple strategies** — `Lerp`, `LerpAngle`, `Slerp`, `MoveTowards`, `RotateTowards`, `SmoothDamp`.
- **AnimationCurve support** — remap normalized time through any AnimationCurve with optional result clamping.
- **Update / FixedUpdate** — choose the correct loop per interpolation via `InterpolationTimeType`.
- **Pause / Resume** — suspend and resume any active interpolation without removing it.
- **Pure C# class** — no `MonoBehaviour` dependency; plug it into any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using WealksPlayground.Systems.Interpolator.Runtime;
using WealksPlayground.Systems.Interpolator.Runtime.Enums;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;
using UnityEngine;

public class ExampleBehaviour : MonoBehaviour {
    private Interpolator interpolator;

    private void Awake() {
        interpolator = new Interpolator();
    }

    private void Start() {
        // Lerp a float from 0 to 1 over 2 seconds
        var config = new InterpolationConfiguration<float> {
            Key = "my-lerp",
            OnInterpolation = value => Debug.Log($"Value: {value}"),
            OnComplete = () => Debug.Log("Done!")
        };

        var timeConfig = new TimeInterpolationConfiguration { Duration = 2f };

        interpolator.TryAddLerp(InterpolationTimeType.DeltaTime, 0f, 1f, config, timeConfig);
    }

    private void Update() {
        interpolator.Update(Time.deltaTime);
    }

    private void FixedUpdate() {
        interpolator.FixedUpdate(Time.fixedDeltaTime);
    }
}
```

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Class hierarchy, execution flow, and design decisions |
| [API Reference](Documentation/API.md) | Full public API with all overloads |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

---

## License

[MIT](LICENSE.md)
