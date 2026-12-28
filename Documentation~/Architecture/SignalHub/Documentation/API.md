# API Reference

## SignalHub

```csharp
public static class SignalHub
```

The single entry point. A static hub that stores every signal's state and dispatches notifications. All methods are keyed by a `Signal` identity.

### Registration

| Method | Description |
|---|---|
| `bool TryRegister(Signal signal)` | Registers the signal so it can be notified. When `signal.NotifyImmediate` is set and the signal already has subscribers, they are notified immediately. |
| `bool TryUnregister(Signal signal)` | Marks the signal as unregistered. Subscribers are kept, but `TryNotify` does not invoke them until it is registered again. |
| `void Clear()` | Removes every signal together with its subscribers. |

### Subscription

| Method | Description |
|---|---|
| `bool TrySubscribe(Signal signal, Action callback)` | Subscribes a parameterless callback. When `signal.NotifyImmediate` is set and the signal is already registered, the callback is invoked once immediately. |
| `bool TryUnsubscribe(Signal signal, Action callback)` | Removes a previously subscribed callback. |

### Notification

| Method | Description |
|---|---|
| `bool TryNotify(Signal signal)` | Invokes every callback subscribed to the signal. |

> `TryNotify` returns `false`, without invoking any callback, when the signal is unknown or not registered. It returns `true` for a registered signal, also when it has no subscribers.
>
> `TryRegister` returns `false` when:
> - `signal.Source` is `null`.
> - `signal.Event` is null or whitespace.
> - The signal is already registered.
>
> `TryUnregister` returns `false` when the signal is not registered.
> `TrySubscribe` / `TryUnsubscribe` return `false` when `callback` is `null`, or when the callback is already subscribed / not subscribed respectively.

---

## Signal

```csharp
public readonly struct Signal : IEquatable<Signal>
```

Immutable identity of a signal. Two signals are equal when their `Source` and `Event` match — `NotifyImmediate` is a per-call option and does not participate in equality or hashing.

### Constructor

| Signature | Description |
|---|---|
| `Signal(Type source, string @event, bool notifyImmediate)` | Creates a signal identity from a source type and event name, with an immediate-notify option. |

### Properties

| Property | Type | Description |
|---|---|---|
| `Source` | `Type` | Type that owns the event. First half of the identity. |
| `Event` | `string` | Event name. Second half of the identity. |
| `NotifyImmediate` | `bool` | When true, requests replay/sticky notification on register or subscribe. Not part of the identity. |

### Equality

| Method | Description |
|---|---|
| `bool Equals(Signal other)` | True when both signals share the same `Source` and `Event`. |
| `bool Equals(object obj)` | True when `obj` is a `Signal` with the same identity. |
| `int GetHashCode()` | Hash combining `Source` and `Event`, consistent with equality. |

---

## Identity semantics

Because equality and hashing ignore `NotifyImmediate`, these two values address the **same** entry in the hub:

```csharp
var a = new Signal(typeof(DoorController), "Opened", notifyImmediate: false);
var b = new Signal(typeof(DoorController), "Opened", notifyImmediate: true);
// a.Equals(b) == true  →  same signal, different per-call replay behaviour
```

Pass a value with `NotifyImmediate = true` to `TryRegister` or `TrySubscribe` to opt into replay for that specific call, and a value with `NotifyImmediate = false` to opt out — all while targeting the same underlying signal.
