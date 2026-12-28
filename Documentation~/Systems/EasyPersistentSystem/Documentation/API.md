# API Reference

## `EasyPersistentSystem`

**Namespace:** `WealksPlayground.Systems.EasyPersistentSystem.Runtime`
**Type:** *static*

Autonomous persistence facade. Reads and writes only the blocks for the requested keys inside a per-container `.eps` file. Call `Initialize` once before any operation; every operation guards against an uninitialized system and returns a safe default when misused.

### Public properties

#### `IsInitialized`

```csharp
public static bool IsInitialized { get; }
```

Whether `Initialize` has been called successfully.

### Public methods

#### `Initialize`

```csharp
public static void Initialize(SerializeHandler serializeHandler = null, string baseDirectory = null)
```

Initializes the system. The serializer defaults to `new JsonSerializeHandler()`; the base directory defaults to `persistentDataPath/EasyPersistent`. Logs a warning and no-ops if already initialized.

#### `SaveAsync`

```csharp
public static Task<bool> SaveAsync<T>(T data, string key, string container)
```

Serializes and stores `data` under `key` in `container`. Returns `false` if the system is not initialized, the key is invalid, the container name is invalid, serialization fails, or the write fails.

#### `SaveBatchAsync`

```csharp
public static Task<bool> SaveBatchAsync(IEnumerable<EpsEntry> entries, string container)
```

Serializes and stores every entry as a single published generation. If any entry is `null`, has no key or fails to serialize, the batch is aborted before any physical write. Returns `false` on failure, and `true` without writing anything when there are no entries.

#### `LoadAsync`

```csharp
public static Task<T> LoadAsync<T>(string key, string container)
```

Loads and deserializes the value stored under `key`. Returns `default(T)` when the key is missing or the block fails validation.

#### `ExistsAsync`

```csharp
public static Task<bool> ExistsAsync(string key, string container)
```

Returns whether `key` exists in the container's current state.

#### `DeleteAsync`

```csharp
public static Task<bool> DeleteAsync(string key, string container)
```

Removes `key` from `container`. Returns `true` **only** if the key existed and was removed; `false` otherwise.

#### `DeleteContainerAsync`

```csharp
public static Task<bool> DeleteContainerAsync(string container)
```

Deletes the file of `container` with all its keys, waiting first for the writes in progress. Returns `true` **only** if the container existed and was deleted; `false` otherwise. A corrupt container can be deleted too. The next save creates the file again.

#### `GetKeysAsync`

```csharp
public static Task<IReadOnlyList<string>> GetKeysAsync(string container)
```

Returns the current keys in insertion order, or an empty list when the container is missing or empty.

#### `CompactAsync`

```csharp
public static Task<bool> CompactAsync(string container)
```

Rebuilds `container` keeping only current blocks, reclaiming the space of obsolete blocks and stale indices. No-ops and returns `true` when the container does not exist or its header does not request compaction, which only happens after replacing or deleting a key.

#### `CompactAllAsync`

```csharp
public static Task<bool> CompactAllAsync()
```

Compacts every `.eps` file found in the base directory. Returns `true` only when all succeed.

---

## `EpsEntry`

**Namespace:** `WealksPlayground.Systems.EasyPersistentSystem.Runtime.POCOs`

A single key-data pair for a batch write. The data is kept as `object` because each value is deserialized into its concrete type on load, so a batch can mix heterogeneous payloads.

```csharp
public EpsEntry(string key, object data)

public string Key { get; }
public object Data { get; }
```

---

## File Format (internal)

The physical format is internal to the system; it is documented here for reference. See [Architecture](Architecture.md) for the full description.

| Region | Contents |
|---|---|
| `HEADER` (fixed 64 bytes) | magic `WPEP`, format version, generation, index offset, index length, index checksum, should-compact flag, header checksum |
| `DATA BLOCKS` | append-only, immutable serialized payloads; one block per written value |
| `INDEX` | current entries only: per key the start offset, length, and CRC32 of its block |

Supporting internal types: `EpsHeader`, `EpsIndex`, `EpsIndexEntry`, `EpsConstants`, `Crc32` (`Format/`); `EpsFileReader`, `EpsFileWriter` (`IO/`); and `EpsContainerStore`, which owns one container file.
