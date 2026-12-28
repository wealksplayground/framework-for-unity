# Signal Hub

A static signal hub for Unity. Register, subscribe, notify, and unsubscribe from named signals — each identified by a source type and an event name, with optional immediate replay for late or early subscribers. Engine-agnostic and free of any `MonoBehaviour` dependency.

---

## Features

- **Identity by Source + Event** — every signal is a lightweight `Signal` struct keyed by its owning `Type` and an event name; `NotifyImmediate` is a per-call option and never affects identity.
- **Try-pattern API** — `TryRegister`, `TryUnregister`, `TrySubscribe`, `TryUnsubscribe`, and `TryNotify` return `false` when they fail. They do not throw or write to the console, so the caller decides what to do.
- **Register / Notify lifecycle** — a signal only fires while registered; unregistering keeps its subscribers but silences notifications.
- **Immediate replay / sticky** — set `NotifyImmediate` to notify current subscribers on registration, and to invoke a callback the moment it subscribes to an already-registered signal.
- **Duplicate-safe subscriptions** — subscribers are stored in a `HashSet`, so the same callback cannot be added twice.
- **Snapshot notification** — `TryNotify` iterates over a copy of the subscriber set, so callbacks may subscribe or unsubscribe safely during dispatch.
- **Parameterless callbacks** — subscribers register a plain `Action`, keeping the contract minimal and allocation-friendly.
- **Pure static class** — no `MonoBehaviour`, no instances to wire; plug it into any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using UnityEngine;
using WealksPlayground.Architecture.SignalHub.Runtime;
using WealksPlayground.Architecture.SignalHub.Runtime.Entities;

public class DoorController : MonoBehaviour {
    // Signal identity: this type + a stable event name
    public static readonly Signal Opened = new Signal(typeof(DoorController), "Opened", notifyImmediate: false);

    private void OnEnable() {
        SignalHub.TryRegister(Opened);
    }

    private void OnDisable() {
        SignalHub.TryUnregister(Opened);
    }

    public void Open() {
        // ... open logic ...
        SignalHub.TryNotify(Opened);
    }
}

public class DoorListener : MonoBehaviour {
    private void OnEnable() {
        SignalHub.TrySubscribe(DoorController.Opened, HandleDoorOpened);
    }

    private void OnDisable() {
        SignalHub.TryUnsubscribe(DoorController.Opened, HandleDoorOpened);
    }

    private void HandleDoorOpened() {
        Debug.Log("The door opened!");
    }
}
```

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Type layout, notification flow, and design decisions |
| [API Reference](Documentation/API.md) | Full public API for every type and member |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

---

## License

[MIT](LICENSE.md)
