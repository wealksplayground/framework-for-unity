# Possession

An Unreal-style pawn possession system for Unity. A controller possesses a single pawn at a time through two small interfaces — `IController` and `IPawn` — releasing the previously possessed pawn automatically and notifying each pawn when it is possessed or released.

---

## Features

- **Single-pawn possession** — a controller holds exactly one pawn at a time; possessing a new one releases the previous pawn first.
- **Balanced notifications** — every pawn receives `OnPossessed` and `OnUnpossessed` in balanced pairs, always with the controller that owns the change.
- **Idempotent** — re-possessing the pawn already under control is a no-op that fires no callbacks.
- **Reentrancy-safe** — possession changes requested from inside a callback are rejected, so the controller never ends up in an inconsistent state or leaks a pawn.
- **Interface-driven** — depend on `IController` / `IPawn`, never on the concrete controller.
- **Pure C# classes** — no `MonoBehaviour` dependency; plug it into any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using WealksPlayground.Architecture.Possession.Runtime;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;
using UnityEngine;

public class Pawn : MonoBehaviour, IPawn {
    public void OnPossessed(IController controller) => Debug.Log($"{name} possessed");
    public void OnUnpossessed(IController controller) => Debug.Log($"{name} released");
}

public class ExampleBehaviour : MonoBehaviour {
    [SerializeField] private Pawn firstPawn;
    [SerializeField] private Pawn secondPawn;

    private PossessionController controller;

    private void Awake() {
        controller = new PossessionController();
    }

    private void Start() {
        controller.Possess(firstPawn);   // firstPawn possessed
        controller.Possess(secondPawn);  // firstPawn released, secondPawn possessed
        controller.Unpossess();          // secondPawn released
    }
}
```

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Class structure, possession flow, and design decisions |
| [API Reference](Documentation/API.md) | Full public API with all members |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |

---

## License

[MIT](LICENSE.md)
