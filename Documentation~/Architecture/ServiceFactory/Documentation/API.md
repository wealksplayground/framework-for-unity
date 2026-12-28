# API Reference

## ServiceFactory

```csharp
public static class ServiceFactory
```

Static service locator. Registers, resolves, and removes services by their explicit type, keyed internally by `typeof(T)`. All members are static; there is no instance to create.

### Methods

| Signature | Description |
|---|---|
| `bool TryRegister<T>(T service)` | Registers `service` under type `T`. Does not overwrite an existing entry. |
| `bool TryUnregister<T>()` | Removes the service registered under type `T`. |
| `bool TryUnregister<T>(T service)` | Removes the service only when it is the instance registered under type `T`. |
| `bool TryGet<T>(out T service)` | Resolves the service registered under type `T`. |
| `void Clear()` | Removes every registered service. |

In every generic method `T` is constrained to `class, IService`.

---

### TryRegister\<T\>

```csharp
public static bool TryRegister<T>(T service) where T : class, IService
```

Registers a service instance under the explicit type `T`. The call never overwrites an existing entry: if a service is already registered for `T`, the registry is left untouched and the method returns `false`.

| Parameter / Type | Description |
|---|---|
| `T` (type parameter) | Type the service is registered and later resolved under; typically an interface extending `IService`. |
| `service` | Service instance to register. A null service is rejected. |

**Returns:** `true` if the service was registered; `false` if it is null or one already exists for `T`.

---

### TryUnregister\<T\>

```csharp
public static bool TryUnregister<T>() where T : class, IService
```

Removes the service registered under the explicit type `T`.

| Type parameter | Description |
|---|---|
| `T` | Type the service was registered under. |

**Returns:** `true` if a service was removed; `false` if none was registered for `T`.

```csharp
public static bool TryUnregister<T>(T service) where T : class, IService
```

Removes the service only when `service` is the instance registered under `T`. Prefer it when tearing down a provider: a duplicate whose registration was rejected cannot remove the original.

**Returns:** `true` if the service was removed; `false` if `service` is null or is not the registered instance.

---

### TryGet\<T\>

```csharp
public static bool TryGet<T>(out T service) where T : class, IService
```

Resolves the service registered under the explicit type `T`.

| Parameter / Type | Description |
|---|---|
| `T` (type parameter) | Type the service was registered under. |
| `service` (out) | When the method returns `true`, holds the resolved service; otherwise its default value. |

**Returns:** `true` if a matching service was found; otherwise `false`.

---

### Clear

```csharp
public static void Clear()
```

Removes every registered service, leaving the factory empty.

---

## IService

```csharp
public interface IService
```

Marker interface implemented by every service that can be registered in, resolved from, and removed by the `ServiceFactory`. It carries no members; it exists only to constrain the factory's generic type argument to valid service types.

Define your service contracts by extending `IService`:

```csharp
using WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces;

public interface IAudioService : IService {
    void Play(string clipId);
}
```
