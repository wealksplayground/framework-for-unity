# FAQ

## Q: Why a static class instead of a singleton?

A singleton couples every consumer to a concrete instance and needs a scene object or lazy initializer to exist. `Blackboard` is a plain static class: there is nothing to instantiate, nothing to find in the scene, and the registry is available from the first frame. Scripts keep living wherever they naturally belong — the store only holds the data they choose to share.

---

## Q: How do two scripts agree on the same entry?

They share the same key *instance*. The store keys on the `BlackboardKey<T>` reference, not on a name or an enum, so the only way to reach an entry is to hold the key that created it. Expose each key as a `static readonly` field (for example on a shared `GameKeys` class) and have every script reference that field.

---

## Q: Are two keys of the same type interchangeable?

No. Two separate `BlackboardKey<int>` instances are two different identities and address two different entries, even though they share the value type. This is intentional — it prevents unrelated systems from colliding on the same slot. If two scripts need the same entry, they must use the same key instance.

---

## Q: What is the difference between TryAdd and TrySet?

`TryAdd` creates an entry only when the key holds no value, and returns `false` if one already exists — it never overwrites. `TrySet` updates an entry only when the key already holds a value, and returns `false` if it does not — it never creates one. Use `TryAdd` to introduce a value and `TrySet` to change it.

---

## Q: What happens if I TryAdd the same key twice?

The second `TryAdd` is a no-op: it leaves the existing value untouched and returns `false`. Silently overwriting a value other systems already read is almost always a bug, so to change a value deliberately call `TrySet` instead.

---

## Q: What does TryGet return when the key has no value?

It returns `false` and sets the `out` value to `default(T)`. Branch on the `bool` (`if (Blackboard.TryGet(key, out var value))`) so you only use the value when it is actually present.

---

## Q: Do I need to remove entries?

The store is static and lives for the whole application session, so entries persist across scene loads until you remove them. Call `TryRemove` for data that should not outlive its context, so stale values do not leak into the next scene or a play-mode test. Entering Play Mode is handled automatically: a `[RuntimeInitializeOnLoadMethod]` hook calls `Clear()` at the start of each session, so the store always begins empty even with **Enter Play Mode without Domain Reload** enabled.
