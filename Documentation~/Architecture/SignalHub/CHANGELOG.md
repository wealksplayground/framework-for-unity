# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `SignalHub` static class — engine-agnostic hub that decouples scripts through named signals.
- `SignalHub.TryRegister` — registers a signal so it can be notified; replays to current subscribers when `NotifyImmediate` is set.
- `SignalHub.TryUnregister` — marks a signal as unregistered; subscribers are kept but `TryNotify` does not invoke them.
- `SignalHub.TrySubscribe` — subscribes a callback; invokes it once immediately when the signal is registered and `NotifyImmediate` is set.
- `SignalHub.TryUnsubscribe` — removes a previously subscribed callback.
- `SignalHub.TryNotify` — invokes every callback subscribed to a registered signal; returns `false` when the signal is not registered.
- `Signal` — `readonly struct` identity formed by `Source` type and `Event` name, with a per-call `NotifyImmediate` option; implements `IEquatable<Signal>`.
- `SignalData` — internal per-signal state holding the registration flag and the subscriber set.
- Try-pattern across the whole public API — every call that can fail returns `bool` and leaves the handling of the failure to the caller.
- Immediate replay/sticky semantics driven by `Signal.NotifyImmediate` on both register and subscribe.
- `TryUnsubscribe` and `TryUnregister` remove a signal's entry from the internal dictionary once it is empty (unregistered with no remaining subscribers), so unused signals do not accumulate.
- Automatic cleanup of the static hub when entering Play Mode, via a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` hook that calls `Clear()`. This prevents leaked subscribers and stale signal data from surviving across play sessions when **Enter Play Mode without Domain Reload** is enabled.
