# FAQ

## Q: What makes two signals equal?

A signal's identity is its `Source` type plus its `Event` name. Two `Signal` values with the same source and event are equal and address the same entry in the hub, even if their `NotifyImmediate` flags differ. `NotifyImmediate` is a per-call option and is deliberately excluded from equality and hashing.

---

## Q: Do I have to register a signal before subscribing to it?

No. Subscribers and publishers can appear in any order. The hub lazily creates the signal's state on first contact — whether that is a `TryRegister` or a `TrySubscribe`. A subscriber that arrives before the publisher simply waits until the signal is registered and notified.

---

## Q: A subscriber missed a notification that fired before it subscribed. How do I fix it?

Use immediate replay. Subscribe with a `Signal` whose `NotifyImmediate` is `true`: if the signal is already registered, the callback fires once immediately. Conversely, register the signal with `NotifyImmediate = true` so that any subscribers already waiting are notified the moment it registers.

---

## Q: What is the difference between unregistering and unsubscribing?

`TryUnregister` marks the signal as inactive — its subscribers are **kept**, but `TryNotify` does not invoke them until the signal is registered again. `TryUnsubscribe` removes a **single callback** from the signal. Use unregister to temporarily silence a signal (e.g., when the publisher is disabled) and unsubscribe to permanently detach a listener. In both cases, if the operation leaves the signal entry empty — unregistered *and* with no subscribers left — the hub prunes the entry from its dictionary so unused signals do not accumulate; it is recreated transparently if the signal is registered or subscribed to again.

---

## Q: Does the hub keep stale signals or subscribers across play sessions?

No. Besides pruning empty entries during `TryUnregister`/`TryUnsubscribe`, the hub clears all of its state when entering Play Mode through a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` hook that calls `Clear()`. This keeps the static dictionary correct even with **Enter Play Mode without Domain Reload** enabled, where static state would otherwise persist — so every play session starts with no registered signals and no subscribed callbacks.

---

## Q: Can I subscribe the same callback twice?

No. Subscribers are stored in a `HashSet<Action>`, so a duplicate `TrySubscribe` with the same callback returns `false`. Each callback is invoked at most once per `TryNotify`.

---

## Q: Is it safe to subscribe or unsubscribe from inside a callback?

Yes. `TryNotify` iterates over a cached snapshot of the subscriber set — an `Action[]` rebuilt only when subscribers change — so adding or removing callbacks during dispatch does not disturb the current notification. Changes take effect on the next `TryNotify`.

---

## Q: My signal never notifies. What should I check?

`TryNotify` requires the signal to be **registered**. If you only subscribed callbacks but never called `TryRegister`, it returns `false` and does nothing, so check its result first. Confirm that the publisher calls `TryRegister` (typically in `OnEnable`) and has not since called `TryUnregister`.

---

## Q: Do callbacks receive any data?

No. Subscribers register a parameterless `Action`. The hub signals *that* an event happened, not a payload. If a listener needs data, expose it on the publisher and have the callback read it, or model the payload as part of the event name granularity.

---

## Q: Why is SignalHub a static class instead of a service?

The hub is a globally shared routing table with no engine references and no per-scene lifecycle to own. A static class keeps call sites terse and fully engine-agnostic. Scope your signals by using distinct `Source` types rather than multiple hub instances.
