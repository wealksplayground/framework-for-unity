# Getting Started

This guide walks through every step needed to use the Blackboard system in a Unity project.

---

## Step 1 — Declare the keys

A `BlackboardKey<T>` is an identity: the store addresses entries by the key *instance*, not by a name. Declare each key once as a `static readonly` field so every script that needs the entry references the same instance.

```csharp
using WealksPlayground.Architecture.Blackboard.Runtime.POCOs;

public static class GameKeys {
    public static readonly BlackboardKey<int> Score = new();
    public static readonly BlackboardKey<string> PlayerName = new();
}
```

The type argument (`int`, `string`, …) binds the key to its value type, so the compiler enforces it at every call.

---

## Step 2 — Add a value

Create the entry with `TryAdd`. It returns `false` when the key already holds a value, so it never overwrites a live entry.

```csharp
using WealksPlayground.Architecture.Blackboard.Runtime;
using UnityEngine;

public class ScoreCounter : MonoBehaviour {
    private void Awake() {
        Blackboard.TryAdd(GameKeys.Score, 0);
    }
}
```

---

## Step 3 — Read a value

Retrieve the value at the point of use with `TryGet`. It returns `false` when the key holds no value, letting the caller react gracefully instead of dereferencing a default.

```csharp
if (Blackboard.TryGet(GameKeys.Score, out var score)) {
    // ...use score...
}
```

---

## Step 4 — Update a value

Change an existing value with `TrySet`. It returns `false` when the key holds no value — unlike `TryAdd`, it never creates a new entry.

```csharp
public void AddPoint() {
    if (Blackboard.TryGet(GameKeys.Score, out var score))
        Blackboard.TrySet(GameKeys.Score, score + 1);
}
```

Use `TryAdd` to create an entry and `TrySet` to update it: the split keeps "create" and "update" intents explicit at each call site.

---

## Step 5 — Remove a value

Remove an entry with `TryRemove` when the data is no longer relevant. It returns `false` when the key holds no value.

```csharp
Blackboard.TryRemove(GameKeys.Score);
```

Because the store is static and lives for the whole session, remove entries you no longer need so stale data does not leak across scenes.
