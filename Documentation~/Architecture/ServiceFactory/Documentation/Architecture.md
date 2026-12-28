# Architecture

## Overview

`ServiceFactory` is a **static service locator** — no `MonoBehaviour`, no `ScriptableObject`, no instance to create. It owns a single `Dictionary<Type, IService>` initialized once in its static constructor and lives for the lifetime of the application domain. To stay correct when **Enter Play Mode without Domain Reload** is enabled, it also clears the registry on entering Play Mode through a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` hook, so stale services never survive from a previous play session (see [Play Mode reset](#why-clear-the-registry-when-entering-play-mode)).

Every service is stored under an **explicit type key** supplied as the generic argument to each call. That key is almost always an interface extending `IService`, so consumers depend on the contract rather than the concrete class. Lookups are O(1).

---

## Storage Model

```mermaid
classDiagram
    direction TB

    class IService {
        <<interface>>
    }

    class ServiceFactory {
        <<static>>
        -Dictionary~Type, IService~ services
        +TryRegister~T~(T service) bool
        +TryUnregister~T~() bool
        +TryUnregister~T~(T service) bool
        +TryGet~T~(out T service) bool
        +Clear() void
    }

    class IAudioService {
        <<interface>>
    }

    class AudioService

    IService <|-- IAudioService
    IAudioService <|.. AudioService
    ServiceFactory --> IService : stores by typeof(T)
```

The dictionary maps `typeof(T)` to the registered `IService` instance. `TryGet` looks the entry up and verifies it is assignable to the requested `T` before returning it through the `out` parameter.

---

## Design Decisions

### Why static and not a singleton?

A singleton couples every consumer to a concrete instance, needs a scene object or lazy initializer to exist, and complicates teardown between scenes and tests. A static locator has none of that ceremony: there is nothing to instantiate, nothing to find in the scene, and the registry is available from the first frame. Services still live wherever they naturally belong — the factory only holds references to them.

### Why key by type / interface?

Registering under an explicit type (typically an interface) is what keeps consumers decoupled from implementations. `ServiceFactory.TryGet<IAudioService>(...)` asks for a capability, not a class, so the concrete `AudioService` can be swapped, mocked, or relocated without touching a single call site. Using `typeof(T)` — the argument you pass — rather than `service.GetType()` guarantees the service is stored under the contract you intend to expose, never under its concrete type by accident.

### Why Try semantics?

The expected failure cases — a type already registered, a type not registered, a type not found, or a null service — are ordinary control flow, not exceptions. Returning a `bool` lets callers branch cleanly (`if (ServiceFactory.TryGet<IAudioService>(out var audio))`) without `try/catch`. Passing a null service to `TryRegister` is rejected the same way, through a `false` return rather than an exception.

### Why does TryRegister never overwrite?

`TryRegister` delegates to `Dictionary.TryAdd`, so a second registration for the same type is a no-op that returns `false` instead of silently replacing the live service other systems already resolved. Overwriting a registered service is almost always a bug — two owners fighting over the same contract — and surfacing it as a `false` return makes it visible. To replace a service deliberately, `TryUnregister<T>()` first, then `TryRegister<T>(...)`.

### Why resolve on use instead of caching?

Because a service's lifetime is independent of its consumers', a cached reference can outlive the registration — pointing at a destroyed object after a scene change or a `TryUnregister`. Calling `TryGet<T>` at the point of use always reflects the current registry, and the `bool` result lets the consumer react gracefully when the service is not (yet) available.

### Why clear the registry when entering Play Mode?

The registry is static, so its contents normally survive for the whole application domain. With Unity's **Enter Play Mode without Domain Reload** option enabled, static state is *not* reset between play sessions, which would leave services registered by a previous run — including references to objects destroyed when the previous session ended (fake-null `MonoBehaviour`s). A `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` method calls `Clear()` at the start of each play session, guaranteeing every run begins with an empty registry regardless of the Domain Reload setting. This is transparent when Domain Reload is on (the registry is already empty) and prevents leaked registrations when it is off.
