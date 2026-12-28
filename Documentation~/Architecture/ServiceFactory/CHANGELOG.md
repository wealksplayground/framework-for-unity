# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `ServiceFactory` static class — service locator that stores services in a `Dictionary<Type, IService>` keyed by explicit type.
- `IService` marker interface — constrains the factory's generic type argument to valid service types.
- `TryRegister<T>(T service)` — registers a service under type `T`; returns `false` when the service is null or one already exists.
- `TryUnregister<T>()` — removes the service registered under type `T`; returns `false` when none was registered.
- `TryUnregister<T>(T service)` — removes the service only when it is the registered instance.
- `TryGet<T>(out T service)` — resolves the service registered under type `T`; returns `false` when none matches.
- `Clear()` — removes every registered service.
- Automatic cleanup of the static registry when entering Play Mode, via a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` hook that calls `Clear()`. This prevents stale services and fake-null references from leaking across play sessions when **Enter Play Mode without Domain Reload** is enabled.
