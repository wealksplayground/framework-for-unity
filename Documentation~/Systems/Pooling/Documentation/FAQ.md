# FAQ

## Q: Does the pool create objects for me?

No. The pool is object-agnostic — it only stores and provides instances. When `TryGet<T>` returns `false`, no instance was available and it is the caller's job to create one (typically with `new`). The pool has no factory and never calls a constructor.

---

## Q: What happens when a type-specific pool is full?

Returns beyond `maxSizePerType` are discarded: `TryReturn` returns `false` and the instance is not retained, leaving it for the garbage collector. A `GameObject` or a component is not collected while it is in the scene, so destroy it yourself when `TryReturn` returns `false`. The cap is a hard ceiling on retained memory per type — the pool never grows past it. When constructed without a limit (`maxSizePerType` is `null`), a type-specific pool grows unbounded and `TryReturn` never rejects for capacity.

---

## Q: Is the pool thread-safe?

No. `Pool` and its backing `TypedPool<T>` use a plain `Dictionary` and `Stack` with no synchronization. Call it from a single thread (for example, Unity's main thread). Concurrent access requires external locking.

---

## Q: Why does the pool key by the static type parameter `T`?

Keying on `typeof(T)` keeps each pool homogeneous and lookups O(1), with no inheritance ambiguity. An instance stored as `T` is always retrieved as `T`. Because the key is the *static* type argument `T` you use (resolved at compile time, not the object's runtime type), a derived instance returned through `TryReturn<Base>` is pooled under `Base` and can only be retrieved with `TryGet<Base>` — the pool never inspects the most-derived runtime type to choose a key.

---

## Q: Does the pool reset or clean up the objects it stores?

No. It stores references exactly as given. Resetting state before reuse, or disposing an instance the pool discarded, is the caller's responsibility. This is what makes the pool usable for any type without assumptions about its lifecycle.

---

## Q: What happens if a pooled GameObject is destroyed, for example when its scene unloads?

`TryGet` drops it and returns the next live instance, or `false` if none is left. Until then it still counts towards `maxSizePerType`.

---

## Q: The bulk `TryReturn` returned `false` — what does `entitiesAdded` tell me?

The bulk overload stops at the first instance that cannot be stored, because the pool is full or already holds it. `entitiesAdded` is the number of instances retained before that point; the remaining elements in the sequence were not processed. A `true` result means every element was stored and `entitiesAdded` equals the sequence length.

---

## Q: When do the `Try` methods throw?

Only on `null`: `TryReturn<T>(T)` and `TryReturn<T>(IEnumerable<T>, out int)` throw `ArgumentNullException` when the instance, the sequence or one of its elements is `null`. The empty (`TryGet` miss) and full (`TryReturn` reject) paths never throw — they return `false`.
