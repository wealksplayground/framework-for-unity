# Getting Started

This guide walks through every step needed to use the ServiceFactory system in a Unity project.

---

## Step 1 — Define a service contract

Declare an interface for the capability you want to expose and make it extend `IService`. Consumers will depend on this interface, never on the concrete class.

```csharp
using WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces;

public interface IAudioService : IService {
    void Play(string clipId);
}
```

---

## Step 2 — Register the service

Implement the contract and register the instance under its interface type in `Awake`. `TryRegister` returns `false` when a service is already registered for that type, so it never overwrites a live service.

```csharp
using WealksPlayground.Architecture.ServiceFactory.Runtime;
using UnityEngine;

public class AudioService : MonoBehaviour, IAudioService {
    private void Awake() {
        ServiceFactory.TryRegister<IAudioService>(this);
    }

    public void Play(string clipId) {
        // ...play the clip...
    }
}
```

Register under the **interface** (`<IAudioService>`), not the concrete class, so consumers stay decoupled from the implementation.

---

## Step 3 — Resolve the service

Retrieve the service at the point of use with `TryGet`. Do **not** cache the returned reference — always resolve on use so you reflect the current registry.

```csharp
using WealksPlayground.Architecture.ServiceFactory.Runtime;
using UnityEngine;

public class PlayerFootsteps : MonoBehaviour {
    private void Step() {
        if (ServiceFactory.TryGet<IAudioService>(out var audio))
            audio.Play("footstep");
    }
}
```

`TryGet` returns `false` when no service is registered for the requested type, letting the caller react gracefully instead of dereferencing a null.

---

## Step 4 — Unregister the service

Remove the registration in `OnDestroy` so the factory never hands out a reference to a destroyed object.

```csharp
private void OnDestroy() {
    ServiceFactory.TryUnregister<IAudioService>(this);
}
```

Registering in `Awake` and unregistering in `OnDestroy` keeps the registry in sync with the service's Unity lifecycle. Pass the instance (`this`): the service is only removed when it is the registered one, so a duplicate whose registration was rejected cannot remove the original. `TryUnregister<IAudioService>()` removes whichever service is registered.

---

## Step 5 — Clear the registry (optional)

When tearing down a whole context — for example between play-mode tests or a full session reset — remove every registration in a single call:

```csharp
ServiceFactory.Clear();
```
