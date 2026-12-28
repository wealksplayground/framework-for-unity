# Blackboard

A static, strongly-typed key-value store for Unity. Decoupled scripts share data through typed keys — no direct references between them, no singletons, and no dependency-injection container.

---

## Features

- **Strongly-typed keys** — every entry is addressed by a `BlackboardKey<T>` that binds it to its value type, so the compiler enforces the value type at every call.
- **Identity-based keys** — each key instance is a unique identity; distinct instances address distinct entries. Share a key by reference to share the entry.
- **Try semantics** — `TryAdd`, `TrySet`, `TryGet`, and `TryRemove` return a `bool` instead of throwing on the expected failure cases.
- **Non-overwriting add** — `TryAdd` never replaces an existing entry, so an accidental double add is a no-op rather than a silent overwrite.
- **Decoupled data sharing** — producers and consumers exchange data through the store without holding references to each other.
- **Pure static class** — no `MonoBehaviour`, no scene object, no lifecycle to manage; usable from any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using WealksPlayground.Architecture.Blackboard.Runtime;
using WealksPlayground.Architecture.Blackboard.Runtime.POCOs;
using UnityEngine;

// 1. Declare the keys once and share them by reference.
public static class GameKeys {
    public static readonly BlackboardKey<int> Score = new();
}

// 2. Producer: create the entry and update it over time.
public class ScoreCounter : MonoBehaviour {
    private void Awake() {
        Blackboard.TryAdd(GameKeys.Score, 0);
    }

    public void AddPoint() {
        if (Blackboard.TryGet(GameKeys.Score, out var score))
            Blackboard.TrySet(GameKeys.Score, score + 1);
    }
}

// 3. Consumer: read the entry on use, never caching the value.
public class ScoreLabel : MonoBehaviour {
    private void Refresh() {
        if (Blackboard.TryGet(GameKeys.Score, out var score)) {
            // ...display score...
        }
    }
}
```

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Design overview, storage model, and design decisions |
| [API Reference](Documentation/API.md) | Full public API with signatures, type parameters, and return values |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

---

## License

[MIT](LICENSE.md)
