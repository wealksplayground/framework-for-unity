# API Reference

## Pool

```csharp
public class Pool
```

The single entry point. Routes every operation to a type-specific pool keyed by the static type parameter `T` used at the call site (not the object's runtime type). The pool stores and provides instances only — it never creates or resets them.

### Constructor

| Signature | Description |
|---|---|
| `Pool(int? maxSizePerType = null)` | Creates an empty pool. `maxSizePerType` bounds the number of instances retained **per type**; when `null`, each type-specific pool grows unbounded. Throws `ArgumentOutOfRangeException` when it is negative. |

### TryGet

| Signature | Description |
|---|---|
| `bool TryGet<T>(out T entity) where T : class` | Retrieves a pooled instance of `T`. |

- **Type parameter** — `T`: reference type to retrieve. Instances are keyed by this static type parameter, not the object's runtime type.
- **Parameter** — `entity`: when the method returns `true`, the retrieved instance; otherwise `null`.
- **Returns** — `true` if an instance was available and returned; `false` when no pool exists for `T` or it is empty, in which case the caller is responsible for creating a new instance.

### TryReturn

| Signature | Description |
|---|---|
| `bool TryReturn<T>(T entity) where T : class` | Returns a single instance, lazily creating the type-specific pool on first use. |
| `bool TryReturn<T>(IEnumerable<T> entities, out int entitiesAdded) where T : class` | Returns a sequence of instances, stopping at the first one that cannot be stored. |

#### `TryReturn<T>(T entity)`

- **Type parameter** — `T`: reference type of the instance being returned. Determines the pool key.
- **Parameter** — `entity`: instance to return. Must not be `null`.
- **Returns** — `true` if the instance was stored; `false` when the type-specific pool is full (it has reached `maxSizePerType`) or already holds this same instance.
- **Exceptions** — `ArgumentNullException` when `entity` is `null`.

#### `TryReturn<T>(IEnumerable<T> entities, out int entitiesAdded)`

- **Type parameter** — `T`: reference type of the instances being returned.
- **Parameters**
  - `entities`: instances to return. Must not be `null`.
  - `entitiesAdded`: number of instances successfully stored before the method returned.
- **Returns** — `true` if every instance was stored; `false` as soon as one is rejected because its type-specific pool has reached `maxSizePerType` or already holds it.
- **Exceptions** — `ArgumentNullException` when `entities` is `null` or when it reaches a `null` element. The instances before that element stay in the pool.

> The bulk overload forwards each element to `TryReturn<T>(entity)` and **short-circuits on the first rejection**: `entitiesAdded` holds the count stored up to that point, and the remaining elements are not processed.

---

## Behavioural summary

| Situation | Result |
|---|---|
| `TryGet<T>` and a pooled instance exists | Returns `true`, `entity` is the instance (removed from the pool). |
| `TryGet<T>` and pooled Unity objects were destroyed (for example, by a scene unload) | Drops them and returns the next live instance, or `false` if none is left. |
| `TryGet<T>` and the pool is empty or absent | Returns `false`, `entity` is `null` — the caller creates a new instance. |
| `TryReturn<T>(entity)` and the pool has room | Returns `true`, the instance is stored. |
| `TryReturn<T>(entity)` and the pool is full | Returns `false`, the instance is discarded. |
| `TryReturn<T>(entity)` and that same instance is already pooled | Returns `false`; the instance stays pooled, so do not destroy it. |
| `TryReturn` with a `null` instance or sequence | Throws `ArgumentNullException`. |
