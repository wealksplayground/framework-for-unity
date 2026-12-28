# ServiceFactory

A static service locator for Unity. Register, resolve, and remove services by their explicit type — a lightweight decoupling layer between service consumers and implementations, with no singletons and no dependency-injection container.

---

## Features

- **Type-keyed registration** — every service is stored under the explicit type argument you supply, typically the interface it is exposed through.
- **No singletons** — a single static registry replaces scattered `Instance` accessors and static managers.
- **Try semantics** — `TryRegister`, `TryUnregister`, and `TryGet` return a `bool` instead of throwing on the expected failure cases.
- **Non-overwriting registration** — `TryRegister` never replaces an existing entry, so accidental double registration is a no-op rather than a silent overwrite.
- **Interface-first lookup** — register and resolve against an `IService` interface to keep consumers decoupled from concrete implementations.
- **Pure static class** — no `MonoBehaviour`, no scene object, no lifecycle to manage; usable from any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using WealksPlayground.Architecture.ServiceFactory.Runtime;
using WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces;
using UnityEngine;

// 1. Define a service contract that extends IService.
public interface IAudioService : IService {
    void Play(string clipId);
}

// 2. Implement the service on a MonoBehaviour (or any class).
public class AudioService : MonoBehaviour, IAudioService {
    private void Awake() {
        ServiceFactory.TryRegister<IAudioService>(this);
    }

    private void OnDestroy() {
        ServiceFactory.TryUnregister<IAudioService>(this);
    }

    public void Play(string clipId) {
        // ...play the clip...
    }
}

// 3. Resolve the service on use — never cache the result.
public class PlayerFootsteps : MonoBehaviour {
    private void Step() {
        if (ServiceFactory.TryGet<IAudioService>(out var audio))
            audio.Play("footstep");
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
