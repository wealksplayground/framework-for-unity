# Architecture

## Overview

`Pool` is a **pure C# class** — no `MonoBehaviour`, no `ScriptableObject`, no static state. It is a *facade* over a set of single-type pools: it routes every operation to the pool that matches the static type parameter `T` used at the call site — the compile-time type argument, not the instance's runtime type.

Internally it holds a `Dictionary<Type, IPool>`. Each entry maps a type to a `TypedPool<T>` that stores instances of that type on a LIFO `Stack<T>`. A `HashSet<object>` that compares by reference tracks which instances are in the stack, so the same one cannot be stored twice.

The pool is **object-agnostic**: it never creates, resets, activates, or destroys the instances it holds. It only stores what it is given and hands back what it stored. Instantiation and cleanup remain the caller's responsibility.

---

## Structure

```mermaid
classDiagram
    direction TB

    class Pool {
        -Dictionary~Type, IPool~ pools
        -int? maxSizePerType
        +Pool(int? maxSizePerType)
        +TryGet~T~(out T entity) bool
        +TryReturn~T~(T entity) bool
        +TryReturn~T~(IEnumerable~T~ entities, out int entitiesAdded) bool
    }

    class IPool {
        <<interface>>
        +TryGet(out object entity) bool
        +TryReturn(object entity) bool
    }

    class TypedPool~T~ {
        -Stack~T~ entities
        -HashSet~object~ pooledEntities
        -int? maxSize
        +TryGet(out object entity) bool
        +TryReturn(object entity) bool
    }

    Pool o-- IPool : Dictionary~Type, IPool~
    IPool <|.. TypedPool~T~
```

---

## Data Flow

### Returning an instance — `TryReturn<T>(entity)`

```
Pool.TryReturn<T>(entity)
  ├── entity == null → throw ArgumentNullException
  ├── pools does not contain typeof(T)?
  │     └── create TypedPool<T>(maxSizePerType) and register it  ← lazy allocation
  └── pool.TryReturn(entity)
        ├── entity is not T → throw ArgumentException
        ├── maxSize reached → return false                       ← discard when full
        ├── instance already pooled → return false               ← stays pooled once
        └── push onto stack → return true
```

### Retrieving an instance — `TryGet<T>(out entity)`

```
Pool.TryGet<T>(out entity)
  ├── pools does not contain typeof(T) → entity = default, return false
  └── pool.TryGet(out obj)
        ├── pop from stack, skipping destroyed Unity objects
        ├── stack empty → entity = default, return false          ← caller creates a new instance
        └── live instance, cast to T → entity = obj, return true
```

The bulk overload `TryReturn<T>(IEnumerable<T>, out int)` iterates the sequence and forwards each element to `TryReturn<T>(entity)`, counting successes in `entitiesAdded` and **stopping at the first rejection** (a full pool or an instance that is already pooled).

---

## Design Decisions

### Why key by the static type parameter?

Keying on `typeof(T)` keeps each pool homogeneous and lookup O(1), with no inheritance ambiguity: an instance stored as `T` is always retrieved as `T`. Because the key is the static type argument `T` — resolved at compile time, not from the instance's runtime type — a derived instance returned as its base type is pooled under the base type — the pool never guesses the most-derived type, which keeps routing predictable.

### Why lazy creation?

A `TypedPool<T>` is allocated only the first time an instance of that type is returned. A `Pool` can therefore be shared across many systems without pre-declaring the types it will hold, and it pays no memory cost for types that are never pooled.

### Why is `IPool` internal?

`IPool` and `TypedPool<T>` are implementation details of `Pool`'s routing. The non-generic `IPool` (with `object` parameters) exists purely so the `Dictionary<Type, IPool>` can hold heterogeneous typed pools behind one reference. Callers never touch it — they work only through `Pool`'s generic, type-safe surface — so exposing it would widen the API without benefit.

### Why doesn't the pool create objects?

The pool is deliberately agnostic of the objects it manages: the only engine rule it knows is that a destroyed Unity object cannot be reused. It has no factory, no reset hook, and no knowledge of how an instance is constructed or torn down. This keeps it usable for any type — plain C# objects, structs boxed as references, engine objects — and leaves lifecycle policy where it belongs: with the caller. When `TryGet` returns `false`, the caller creates the instance; when an instance is spent, the caller returns it.

### Why `Try` semantics and discard-when-full?

Every operation returns a `bool` and avoids throwing on the expected empty/full paths. Taking an instance never allocates, and returning one only allocates while the internal collections grow. When a type-specific pool reaches `maxSizePerType`, further returns are simply discarded (`TryReturn` returns `false`) rather than growing unbounded — the cap is a hard ceiling on retained memory, and the discarded instance is left for the garbage collector.
