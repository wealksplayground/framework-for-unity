# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `Blackboard` static class — key-value store that lets decoupled scripts share data through strongly-typed keys, backed by a `Dictionary<BlackboardKey, object>`.
- `BlackboardKey` abstract class — shared base type used as the store's dictionary key.
- `BlackboardKey<T>` sealed class — strongly-typed key that binds an entry to its value type `T`; each instance is a unique identity.
- `TryAdd<T>(BlackboardKey<T> key, T value)` — stores a value under the key; returns `false` when the key already holds a value.
- `TrySet<T>(BlackboardKey<T> key, T value)` — updates the value under an existing key; returns `false` when the key holds no value.
- `TryGet<T>(BlackboardKey<T> key, out T value)` — retrieves the value under the key; returns `false` when the key holds no value.
- `TryRemove<T>(BlackboardKey<T> key)` — removes the value under the key; returns `false` when the key holds no value.
- `Clear()` — removes every entry.
- Automatic cleanup of the static store when entering Play Mode, via a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` hook that calls `Clear()`. This prevents stale entries from leaking across play sessions when **Enter Play Mode without Domain Reload** is enabled.
