# API Reference

## Blackboard

```csharp
public static class Blackboard
```

Static key-value store. Adds, updates, retrieves, and removes values addressed by a strongly-typed `BlackboardKey<T>`, keyed internally by the key instance. All members are static; there is no instance to create.

### Methods

| Signature | Description |
|---|---|
| `bool TryAdd<T>(BlackboardKey<T> key, T value)` | Stores `value` under `key`. Does not overwrite an existing entry. |
| `bool TrySet<T>(BlackboardKey<T> key, T value)` | Updates the value stored under an existing `key`. |
| `bool TryGet<T>(BlackboardKey<T> key, out T value)` | Retrieves the value stored under `key`. |
| `bool TryRemove<T>(BlackboardKey<T> key)` | Removes the value stored under `key`. |
| `void Clear()` | Removes every entry. |

---

### TryAdd\<T\>

```csharp
public static bool TryAdd<T>(BlackboardKey<T> key, T value)
```

Stores a value under the given key. The call never overwrites an existing entry: if the key already holds a value, the store is left untouched and the method returns `false`.

| Parameter / Type | Description |
|---|---|
| `T` (type parameter) | Value type the key is bound to. |
| `key` | Typed key that addresses the entry. |
| `value` | Value to store. |

**Returns:** `true` if the value was stored; `false` if the key already holds a value.

---

### TrySet\<T\>

```csharp
public static bool TrySet<T>(BlackboardKey<T> key, T value)
```

Updates the value stored under an existing key. If the key holds no value, the store is left untouched and the method returns `false`.

| Parameter / Type | Description |
|---|---|
| `T` (type parameter) | Value type the key is bound to. |
| `key` | Typed key that addresses the entry. |
| `value` | New value to store. |

**Returns:** `true` if the value was updated; `false` if the key holds no value.

---

### TryGet\<T\>

```csharp
public static bool TryGet<T>(BlackboardKey<T> key, out T value)
```

Retrieves the value stored under the given key.

| Parameter / Type | Description |
|---|---|
| `T` (type parameter) | Value type the key is bound to. |
| `key` | Typed key that addresses the entry. |
| `value` (out) | When the method returns `true`, holds the stored value; otherwise its default value. |

**Returns:** `true` if the key holds a value; otherwise `false`.

---

### TryRemove\<T\>

```csharp
public static bool TryRemove<T>(BlackboardKey<T> key)
```

Removes the value stored under the given key.

| Parameter / Type | Description |
|---|---|
| `T` (type parameter) | Value type the key is bound to. |
| `key` | Typed key that addresses the entry. |

**Returns:** `true` if a value was removed; `false` if the key holds no value.

---

## BlackboardKey

```csharp
public abstract class BlackboardKey
```

Base type for blackboard keys. Used only as the shared dictionary key type; create keys through `BlackboardKey<T>` rather than this type directly.

---

## BlackboardKey\<T\>

```csharp
public sealed class BlackboardKey<T> : BlackboardKey
```

Strongly-typed key that binds an entry to its value type `T`, letting the store enforce the value type at compile time. Each instance is a unique identity, so distinct instances address distinct entries.

Declare keys once and share them by reference:

```csharp
using WealksPlayground.Architecture.Blackboard.Runtime.POCOs;

public static class GameKeys {
    public static readonly BlackboardKey<int> Score = new();
    public static readonly BlackboardKey<string> PlayerName = new();
}
```
