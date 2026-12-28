# Scheduler

A key-based timer system for Unity. Register, pause, resume, and remove tasks dynamically — each identified by a unique string key, invoking a callback when its duration elapses and driven by an external `Update` loop.

---

## Features

- **Key-based management** — every task is registered with a unique string key for safe lookup, pause, resume, and removal.
- **Callback on completion** — each task fires a single `Action` when its duration elapses.
- **Auto-removal on completion** — completed tasks are removed automatically from the active collections each frame.
- **Pause / Resume** — suspend and resume any active task without removing it or losing its progress.
- **Engine-agnostic clock** — the scheduler has no internal timer; you feed it a delta time via `Update`, so it works with any loop.
- **Coroutine-free** — no `MonoBehaviour`, no `IEnumerator`, no `WaitForSeconds` allocations.
- **Pure C# class** — no `MonoBehaviour` dependency; plug it into any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using WealksPlayground.Systems.Scheduler.Runtime;
using UnityEngine;

public class ExampleBehaviour : MonoBehaviour {
    private Scheduler scheduler;

    private void Awake() {
        scheduler = new Scheduler();
    }

    private void Start() {
        // Fire a callback after 2 seconds
        scheduler.TryAddTask("spawn-enemy", 2f, () => Debug.Log("Spawn!"));
    }

    private void Update() {
        scheduler.Update(Time.deltaTime);
    }
}
```

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Class structure, execution flow, and design decisions |
| [API Reference](Documentation/API.md) | Full public API with all methods |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |

---

## License

[MIT](LICENSE.md)
