# Architecture

## Overview

`SignalHub` is a **static, pure C# class** — no `MonoBehaviour`, no `ScriptableObject`, no instances. It owns a single `Dictionary<Signal, SignalData>` that maps each signal identity to its runtime state. Scripts interact with it only through static Try-pattern methods, so it can be called from anywhere without wiring or dependency injection. Like the other static architecture modules, it clears its state on entering Play Mode through a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` hook, so leftover signals and subscribers never survive from a previous session when **Enter Play Mode without Domain Reload** is enabled.

Every signal is identified by a **`Signal`** value — a `readonly struct` combining a `Source` type and an `Event` name. That struct is the dictionary key, so lookup is O(1) and completely decoupled from the object that raised the signal.

---

## Type Layout

```mermaid
classDiagram
    direction LR

    class SignalHub {
        <<static>>
        -Dictionary~Signal, SignalData~ signals
        +TryRegister(Signal) bool
        +TryUnregister(Signal) bool
        +TrySubscribe(Signal, Action) bool
        +TryUnsubscribe(Signal, Action) bool
        +TryNotify(Signal) bool
        +Clear() void
    }

    class Signal {
        <<readonly struct>>
        +Type Source
        +string Event
        +bool NotifyImmediate
        +Equals(Signal) bool
        +GetHashCode() int
    }

    class SignalData {
        <<internal>>
        -bool isRegistered
        -HashSet~Action~ callbacks
        -Action[] notifyCache
        -bool cacheDirty
        +bool IsRegistered
        +bool IsEmpty
        +SetRegistered(bool) void
        +TryAddCallback(Action) bool
        +TryRemoveCallback(Action) bool
        +Notify() void
        +Clear() void
    }

    class IEquatable~Signal~ {
        <<interface>>
        +Equals(Signal) bool
    }

    IEquatable~Signal~ <|.. Signal
    SignalHub --> "1" Signal : keyed by
    SignalHub --> "*" SignalData : owns
    Signal "1" --> "1" SignalData : maps to
```

---

## The Three Collaborators

### 1. Signal (identity)

A `readonly struct` implementing `IEquatable<Signal>`. Equality and `GetHashCode` are built from `Source` and `Event` only, so the struct is a stable, allocation-free dictionary key. `NotifyImmediate` rides along as a **per-call option**: it tells the hub whether *this particular* register or subscribe call should replay, without changing which entry the signal points to.

### 2. SignalData (state)

An `internal sealed` class holding two pieces of state: an `isRegistered` flag and a `HashSet<Action>` of subscribers (`callbacks`). The `HashSet` guarantees a callback cannot be subscribed twice and makes unsubscription O(1). `Notify` walks a **cached snapshot** — an `Action[]` (`notifyCache`) rebuilt from `callbacks` only when the subscriber set changed (tracked by `cacheDirty`) — so a callback may subscribe or unsubscribe during dispatch without invalidating the iteration. It also exposes `IsEmpty` (`true` when the signal is both unregistered and has no subscribers), which the hub uses to decide when an entry can be pruned.

### 3. SignalHub (coordinator)

The static facade. It validates inputs, lazily creates a `SignalData` the first time a signal is registered or subscribed to, and enforces the registered/unregistered rules before delegating to `SignalData`. It also keeps the dictionary tidy: `TryUnregister` and `TryUnsubscribe` remove a signal's entry entirely once it becomes empty (`SignalData.IsEmpty` — unregistered with no remaining subscribers), so entries that are no longer in use do not accumulate.

---

## Notification Flow (TryNotify)

```
Caller
  └── SignalHub.TryNotify(signal)
        ├── signals.TryGetValue(signal, out data)   ← unknown signal → return false
        ├── if !data.IsRegistered                    ← not registered → return false
        └── data.Notify(), then return true
              └── if IsRegistered && subscribers > 0:
                    └── foreach callback in notifyCache (cached snapshot of subscribed):
                          └── callback.Invoke()
```

---

## Immediate Replay (sticky) Flow

`NotifyImmediate` produces sticky-like behaviour on the two entry points where ordering between publisher and subscriber is uncertain:

- **Register with `NotifyImmediate`** — if the signal entry already exists (created earlier by a subscriber), `TryRegister` calls `data.Notify()` so every waiting subscriber fires the moment the signal becomes available.
- **Subscribe with `NotifyImmediate`** — if the signal is already registered, `TrySubscribe` invokes the new callback once immediately, so a late subscriber is not left waiting for the next `TryNotify`.

This resolves the classic race between a publisher that registers first and a subscriber that arrives first — either order ends with the subscriber notified.

---

## Design Decisions

### Why identity by Source + Event?

Keying on a `Type` plus a string makes signals self-describing and collision-resistant: two systems can each define an `"Opened"` event without clashing, because the owning type disambiguates them. Exposing the `Signal` as a `static readonly` field on the publisher gives subscribers a compile-time-checked handle instead of a loose magic string.

### Why is NotifyImmediate not part of identity?

Replay is a property of a *call*, not of a *signal*. A subscriber may want immediate replay while a publisher registering the same signal does not. Excluding `NotifyImmediate` from equality lets both address the same hub entry while independently choosing their replay behaviour.

### Why lazy SignalData creation?

Subscribers and publishers can appear in any order. Creating the `SignalData` entry on first contact — whether that is a `TryRegister` or a `TrySubscribe` — means neither side has to exist before the other, which is what enables the replay flow above.

### Why is SignalData internal?

`SignalData` is pure bookkeeping for the hub. Callers never hold or mutate it directly — they operate through `Signal` keys and the static API — so keeping it internal shrinks the public surface to exactly the two types consumers need: `SignalHub` and `Signal`.

### Why does the hub not log its failures?

Each game handles a failure in its own way, and most wrap the hub in their own code. Every call that can fail returns `bool`, so the caller decides whether to log, throw, or ignore it, and the hub does not depend on the console of the engine.

### Why a static class instead of ServiceFactory?

The hub holds no engine references and no per-scene state that needs a lifecycle owner; it is a globally shared routing table. A static class keeps call sites terse (`SignalHub.TryNotify(...)`) while remaining fully engine-agnostic. Consumers that need scoping simply namespace their signals through distinct `Source` types.

### Why prune empty signal entries?

A signal's `SignalData` only exists to hold a registration flag and subscribers. Once a signal is both unregistered and has no subscribers left (`IsEmpty`), its entry carries no information, so `TryUnregister` and `TryUnsubscribe` remove it from the dictionary instead of leaving an empty husk behind. This keeps the dictionary proportional to the signals actually in use and avoids unbounded growth from signals that are repeatedly created and torn down. Lazy creation then re-adds the entry transparently if the same signal is registered or subscribed to again later.

### Why clear state on entering Play Mode?

The hub's dictionary is static, so it normally survives for the whole application domain. With Unity's **Enter Play Mode without Domain Reload** option enabled, static state is *not* reset between play sessions, which would leave signals registered and callbacks subscribed from a previous run — including delegates that capture now-destroyed objects. A `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` method calls `Clear()` at the start of each play session, so every run begins with an empty hub regardless of the Domain Reload setting.
