# Getting Started

This guide walks through every step needed to use the Signal Hub system in a Unity project.

---

## Step 1 — Define a signal identity

A `Signal` combines the **type that owns the event** with an **event name**. Declare it once as a `static readonly` field on the publisher so subscribers can reference it without magic strings.

```csharp
using UnityEngine;
using WealksPlayground.Architecture.SignalHub.Runtime.Entities;

public class DoorController : MonoBehaviour {
    public static readonly Signal Opened = new Signal(typeof(DoorController), "Opened", notifyImmediate: false);
}
```

The third argument, `notifyImmediate`, controls replay for calls made with *this* value — it does not change the signal's identity (see Step 5).

---

## Step 2 — Register the signal on the publisher

A signal only fires while it is registered. Register it when the publisher becomes active and unregister it when it goes away.

```csharp
private void OnEnable() {
    SignalHub.TryRegister(Opened);
}

private void OnDisable() {
    SignalHub.TryUnregister(Opened);
}
```

`TryRegister` returns `false` if the source is null, the event name is blank, or the signal is already registered.

---

## Step 3 — Notify subscribers

Call `TryNotify` whenever the event happens. Every subscribed callback is invoked.

```csharp
public void Open() {
    // ... open logic ...
    SignalHub.TryNotify(Opened);
}
```

`TryNotify` returns `false`, without invoking any callback, if the signal is unknown or currently unregistered.

---

## Step 4 — Subscribe from a listener

Subscribers register a parameterless `Action`. Subscribe when the listener activates and unsubscribe when it deactivates.

```csharp
using UnityEngine;
using WealksPlayground.Architecture.SignalHub.Runtime;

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

The same callback cannot be subscribed twice — a duplicate `TrySubscribe` returns `false`.

---

## Step 5 — Immediate replay (sticky)

Set `notifyImmediate: true` on the `Signal` value you pass to opt into replay for that call. This solves ordering problems between publishers and subscribers:

```csharp
// Late subscriber: fire the callback now if the signal is already registered.
private static readonly Signal StickyOpened =
    new Signal(typeof(DoorController), "Opened", notifyImmediate: true);

private void OnEnable() {
    SignalHub.TrySubscribe(StickyOpened, HandleDoorOpened);
}
```

- **Subscribe with `notifyImmediate: true`** — if the signal is already registered, the callback is invoked once immediately.
- **Register with `notifyImmediate: true`** — if subscribers are already waiting, they are all notified the moment the signal registers.

Because identity ignores `NotifyImmediate`, `StickyOpened` and `DoorController.Opened` address the same signal — you can mix replay and non-replay calls freely.

---

## Step 6 — Order-independent wiring

Thanks to lazy state creation, publishers and subscribers can appear in any order:

```csharp
// Subscriber activates first — its callback is queued against the signal.
SignalHub.TrySubscribe(DoorController.Opened, HandleDoorOpened);

// Publisher registers later with replay — the waiting subscriber fires immediately.
var opened = new Signal(typeof(DoorController), "Opened", notifyImmediate: true);
SignalHub.TryRegister(opened);
```

Whether the publisher or the subscriber comes first, enabling replay on the later call ensures the subscriber is notified.

---

## Step 7 — Clean up

Always mirror each `TryRegister` with a `TryUnregister`, and each `TrySubscribe` with a `TryUnsubscribe`, in the paired lifecycle method (`OnDisable`/`OnDestroy`). Unregistering silences the signal while keeping subscribers; unsubscribing removes the callback entirely.
