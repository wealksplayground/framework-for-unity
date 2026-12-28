# Architecture

## Overview

`Blackboard` is a **static key-value store** — no `MonoBehaviour`, no `ScriptableObject`, no instance to create. It owns a single `Dictionary<BlackboardKey, object>` and lives for the lifetime of the application domain. To stay correct when **Enter Play Mode without Domain Reload** is enabled, it also clears the registry on entering Play Mode through a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` hook, so stale entries never survive from a previous play session (see [Play Mode reset](#why-clear-the-store-when-entering-play-mode)).

Every entry is addressed by a **`BlackboardKey<T>`**, whose type argument binds the entry to its value type. Because the dictionary stores values as `object`, the typed key is what preserves the value type across the boundary: the compiler enforces the type at every call, and `TryGet` verifies it again before handing the value back. Lookups are O(1).

---

## Storage Model

```mermaid
classDiagram
    direction TB

    class BlackboardKey {
        <<abstract>>
    }

    class BlackboardKey~T~ {
        <<sealed>>
    }

    class Blackboard {
        <<static>>
        -Dictionary~BlackboardKey, object~ registry
        +TryAdd~T~(BlackboardKey~T~ key, T value) bool
        +TrySet~T~(BlackboardKey~T~ key, T value) bool
        +TryGet~T~(BlackboardKey~T~ key, out T value) bool
        +TryRemove~T~(BlackboardKey~T~ key) bool
        +Clear() void
    }

    BlackboardKey <|-- BlackboardKey~T~
    Blackboard --> BlackboardKey : keyed by instance
```

The dictionary maps a `BlackboardKey` instance to its stored value boxed as `object`. `TryGet` looks the entry up and verifies it is assignable to the requested `T` before returning it through the `out` parameter, so a caller can never receive a value of the wrong type.

---

## Design Decisions

### Why static and not a singleton?

A singleton couples every consumer to a concrete instance, needs a scene object or lazy initializer to exist, and complicates teardown between scenes and tests. A static store has none of that ceremony: there is nothing to instantiate, nothing to find in the scene, and the registry is available from the first frame. Scripts still live wherever they naturally belong — the store only holds the data they choose to share.

### Why identity-based keys?

Each `BlackboardKey<T>` instance is its own identity — the store keys on the reference, not on a name or an enum value. Two different keys with the same `T` are still two different entries, which removes the whole class of string-key collisions where unrelated systems accidentally share a slot. The trade-off is deliberate: to reach the same entry, consumers must share the *same key instance* — typically exposed as a `static readonly` field they all reference.

### Why strongly-typed keys?

Binding the value type to the key (`BlackboardKey<T>`) lets the compiler guarantee that `TryAdd` and `TrySet` store a `T` and that `TryGet` returns a `T`. The backing dictionary stores `object`, but no consumer ever sees an untyped value or writes a manual cast — the type flows from the key.

### Why Try semantics?

The expected failure cases — adding over an existing key, or setting, getting, and removing a key that holds no value — are ordinary control flow, not exceptions. Returning a `bool` lets callers branch cleanly (`if (Blackboard.TryGet(key, out var value))`) without `try/catch`.

### Why does TryAdd never overwrite?

`TryAdd` delegates to `Dictionary.TryAdd`, so a second add for the same key is a no-op that returns `false` instead of silently replacing a value other systems already read. Overwriting an existing entry by accident is almost always a bug, and surfacing it as a `false` return makes it visible. To change a value deliberately, use `TrySet`.

### Why separate TryAdd and TrySet?

`TryAdd` creates an entry only when it is absent; `TrySet` updates it only when it is present. Splitting create from update makes the intent explicit at the call site and turns an "I expected this to already exist / not exist yet" mistake into a `false` return rather than a silent overwrite or an accidental insert.

### Why clear the store when entering Play Mode?

The registry is static, so its contents normally survive for the whole application domain. With Unity's **Enter Play Mode without Domain Reload** option enabled, static state is *not* reset between play sessions, which would leave entries written by a previous run visible to the next one. A `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` method calls `Clear()` at the start of each play session, guaranteeing every run begins with an empty store regardless of the Domain Reload setting. This is transparent when Domain Reload is on (the store is already empty) and prevents stale values from leaking when it is off.
