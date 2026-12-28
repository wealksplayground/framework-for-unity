# Getting Started

This guide walks through initializing EasyPersistentSystem and saving, loading, listing, deleting, and compacting data from a Unity script.

---

## Step 1 — Initialize Once

EPS is a static system. Call `Initialize` a single time before any other call — typically during application startup.

```csharp
using WealksPlayground.Systems.EasyPersistentSystem.Runtime;

// Defaults: JSON serializer, and persistentDataPath/EasyPersistent as the base directory.
EasyPersistentSystem.Initialize();
```

You can supply a custom serializer or base directory:

```csharp
using UnityEngine;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;

EasyPersistentSystem.Initialize(new JsonSerializeHandler(), $"{Application.persistentDataPath}/Saves");
```

Calling `Initialize` twice logs a warning and is ignored. Every operation guards against an uninitialized system and returns a safe default (`false`, `default(T)`, or an empty list) with an error logged.

---

## Step 2 — Save

A value is stored under a `key` inside a `container`. The container is the physical file; the key identifies a block within it.

```csharp
await EasyPersistentSystem.SaveAsync(new PlayerStats { Level = 7 }, "stats", "profile1");
```

Updating an existing key appends a new block and leaves the old one obsolete until compaction.

---

## Step 3 — Save a Batch

`SaveBatchAsync` publishes several keys as a single new generation. If any entry fails to serialize, the whole batch is aborted before any physical write.

```csharp
using WealksPlayground.Systems.EasyPersistentSystem.Runtime;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.POCOs;

await EasyPersistentSystem.SaveBatchAsync(new[] {
    new EpsEntry("gold", 120),
    new EpsEntry("level", 7),
    new EpsEntry("name", "Ada")
}, "profile1");
```

---

## Step 4 — Load

`LoadAsync<T>` reads only the block for the requested key, validates its checksum, and deserializes it into `T`. It returns `default(T)` when the key is missing or the block fails validation.

```csharp
var stats = await EasyPersistentSystem.LoadAsync<PlayerStats>("stats", "profile1");
if (stats != null) {
    // ...
}
```

---

## Step 5 — Query and Delete

```csharp
// Existence check — index-driven, no block is read.
var hasGold = await EasyPersistentSystem.ExistsAsync("gold", "profile1");

// All current keys, in insertion order.
var keys = await EasyPersistentSystem.GetKeysAsync("profile1");

// Delete returns true only if the key existed and was removed.
var removed = await EasyPersistentSystem.DeleteAsync("level", "profile1");

// Delete the container with all its keys and its file.
var deleted = await EasyPersistentSystem.DeleteContainerAsync("profile1");
```

A deleted key's block stays physically in the file but is dropped from the index; the space is reclaimed by compaction.

---

## Step 6 — Compact

Compaction is maintenance: it rebuilds a container keeping only current blocks and reclaims the space of obsolete blocks and stale indices. Run it when it suits you — typically at startup (for containers flagged during a previous session) or at shutdown.

```csharp
// Compact one container.
await EasyPersistentSystem.CompactAsync("profile1");

// Compact every container found in the base directory.
await EasyPersistentSystem.CompactAllAsync();
```

A container whose header does not request compaction is skipped (returns `true` without rewriting).

---

## Notes

- One container maps to one `{container}.eps` file; the container name must be a legal file name (no path separators).
- A missing container reads as empty: `LoadAsync` → `default`, `ExistsAsync` → `false`, `GetKeysAsync` → empty, `DeleteAsync` → `false`. The first `SaveAsync` creates it.
- An unexpected application exit is safe: obsolete blocks never corrupt the current index, so the container stays usable and can be compacted on the next run.
- Serialization is swappable and decoupled from the physical format — provide a different `SerializeHandler` to `Initialize` to change it.
