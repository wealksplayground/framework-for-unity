# API Reference

This document covers the public API of the Logger module: the `LoggerComponent` MonoBehaviour, which holds the Inspector configuration, and the `Logger` it builds. The file format is selected through the public `FileHandlingType` enum; the underlying file I/O is provided by the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`), whose `FileHandler`, its implementations `JsonFileHandler` and `CompressedJsonFileHandler`, and the `FileHandlerFactory` are public. The Logger wraps the resolved handler in its internal `LoggerStore`, which keeps the per-session domain logic.

---

## `LogLevelType` enum

**Namespace:** `WealksPlayground.Components.Logger.Runtime.Enums`

Identifies the severity of a log message. `Initialize` sets a minimum level; a message is recorded only when its level is greater than or equal to that minimum.

| Value | Console tag | Description |
|---|---|---|
| `None` | — | No level selected. Sentinel / uninitialized state. |
| `Trace` | `[TRACE]` | Fine-grained diagnostic detail, the most verbose level. |
| `Debug` | `[DEBUG]` | Developer-oriented debugging information. |
| `Information` | `[INFO]` | High-level informational messages about normal flow. |
| `Warning` | `[WARNING]` | Unexpected but recoverable situations. |
| `Error` | `[ERROR]` | Failures affecting the current operation. |
| `Critical` | `[CRITICAL]` | Severe failures that may compromise the application. |

---

## `FileHandlingType` enum

**Namespace:** `WealksPlayground.Systems.FileHandling.Runtime.Enums`

Selects the on-disk format used to store log session files. Assigned from the Inspector and used when the `Logger` is built to resolve the matching `FileHandler` from the shared **FileHandling** system via `FileHandlerFactory.TryCreate`.

| Value | Extension | Effect |
|---|---|---|
| `None` | — | No format selected. Sentinel / invalid state; the handler is not created and file dumping is disabled (a `LogError` is written when the `Logger` is built). |
| `CompressedJson` | `.jsonz` | Logs are stored as GZip-compressed JSON files, compressed and decompressed as UTF-8 in memory. |
| `PlainJson` | `.json` | Logs are stored as plain, human-readable JSON files. |

---

## `LoggerComponent` class

**Namespace:** `WealksPlayground.Components.Logger.Runtime`  
**Base class:** `MonoBehaviour`

Holds the Inspector configuration and builds the `Logger` it exposes, on first access and in `Awake` at the latest. It does not persist across scenes, reject duplicates or flush on quit: the code that owns the logger decides that.

### Inspector fields

| Field | Type | Description |
|---|---|---|
| `maxLogMessages` | `int` | Maximum number of messages held in memory. Once the buffer exceeds this count and a valid handler is present, its messages are dumped to the session file. `0` disables the automatic dump. |
| `fileHandlingType` | `FileHandlingType` | Storage format for the session files (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`). `None` disables file dumping. |

### Properties

#### `Logger`

```csharp
public Logger Logger { get; }
```

The logger built from this component's configuration.

---

## `Logger` class

**Namespace:** `WealksPlayground.Components.Logger.Runtime`

Plain C# class built by `LoggerComponent`. On construction it creates the in-memory buffer, generates a per-run session identifier (`sessionHash`) in the format `yyyyMMdd_HHmmss_{8-char-guid}` (e.g., `20261002_103045_a3f2c1d0`), and resolves the `FileHandler` for the selected `FileHandlingType`, wrapping it in a `LoggerStore`. Pending messages are not flushed on quit by themselves: call [`FlushAsync`](#flushasync).

---

### Methods

#### `Initialize`

```csharp
public void Initialize(LogLevelType minimumLogLevel)
```

Sets the minimum level at or above which messages are recorded. Until it is called, no message is recorded.

| Parameter | Type | Description |
|---|---|---|
| `minimumLogLevel` | `LogLevelType` | Lowest level that will be recorded. Messages below this level are not buffered. |

> **Note:** when `minimumLogLevel` is `LogLevelType.None`, or `Initialize` has not been called, no message is buffered or dumped to disk. Output to the Unity console is **unconditional** and ignores the minimum level.

---

#### Logging methods

```csharp
public void Trace(string message)
public void Debug(string message)
public void Information(string message)
public void Warning(string message)
public void Error(string message)
public void Critical(string message)
```

Each method records `message` at its corresponding `LogLevelType` and writes it to the Unity console with the matching tag (see the [`LogLevelType`](#logleveltype-enum) table). A message is buffered only if its level is greater than or equal to the minimum set by `Initialize`; the console output is always written.

| Parameter | Type | Description |
|---|---|---|
| `message` | `string` | The text to log. |

**Notes:**
- When the in-memory buffer exceeds `maxLogMessages` and a valid handler is present, its messages are dumped to the session file asynchronously and removed from memory.
- `Warning` uses `Debug.LogWarning`; `Error` and `Critical` use `Debug.LogError`; the remaining methods use `Debug.Log`.

---

#### `FlushAsync`

```csharp
public async Task FlushAsync()
```

Flushes all pending in-memory messages to the session file, waiting first for any dump already in progress. It never needs the calling thread to complete, so a shutdown path can block on the returned task. Does nothing if the buffer is empty or no valid file handler is available.

Useful before a critical scene transition, from a debug menu, or in any situation where the caller needs to guarantee that pending messages are persisted before proceeding.

---

#### `GetSessionsAsync`

```csharp
public async Task<IReadOnlyList<string>> GetSessionsAsync()
```

Returns the identifiers (hashes) of all sessions stored on disk — the session file names, without their extension.

**Returns:** The list of stored session identifiers.  
**Returns empty when:** no valid file handler is available (a `LogError` is written in that case).

---

#### `GetSessionAsync`

```csharp
public async Task<List<LogMessage>> GetSessionAsync(string sessionHash)
```

Loads the messages stored for a given session.

| Parameter | Type | Description |
|---|---|---|
| `sessionHash` | `string` | Identifier of the session to load, as returned by `GetSessionsAsync`. |

**Returns:** The list of `LogMessage` entries stored for the session.  
**Returns empty when:** no valid file handler is available, or the session file does not exist (a `LogError` is written in each case).

---

#### `DeleteSessionAsync`

```csharp
public async Task<bool> DeleteSessionAsync(string sessionHash)
```

Deletes the file of a stored session, waiting first for any dump already in progress.

| Parameter | Type | Description |
|---|---|---|
| `sessionHash` | `string` | Identifier of the session to delete, as returned by `GetSessionsAsync`. |

**Returns:** `true` when the session no longer exists, also if it had no file.  
**Returns `false` when:** no valid file handler is available, the identifier is empty or contains a path, or the file cannot be deleted (a `LogError` is written in each case).

> **Note:** deleting the current session also discards its messages in memory. The messages logged afterwards create its file again on the next dump.

---

## `LogMessage` POCO

**Namespace:** `WealksPlayground.Components.Logger.Runtime.POCOs`  
**Attribute:** `[Serializable]`

The serializable record persisted for each logged message.

| Member | Type | Description |
|---|---|---|
| `Message` | `string` | The logged text. |
| `LogLevel` | `LogLevelType` | The severity the message was logged at. |
| `RegisteredDate` | `DateTime` | The timestamp when the message was recorded. |

---

## File handling (`FileHandlingType`)

The storage format is selected exclusively through the `FileHandlingType` field on the component:

- `PlainJson` stores logs as plain `.json` files.
- `CompressedJson` stores logs as GZip-compressed `.jsonz` files, compressing and decompressing their UTF-8 JSON content in memory.

The underlying file I/O is provided by the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`) — the public `FileHandler`, its implementations (`JsonFileHandler`, `CompressedJsonFileHandler`), and the `FileHandlerFactory` that creates them. When built, the `Logger` resolves the matching handler from the selected `FileHandlingType` via `FileHandlerFactory.TryCreate` and wraps it in its internal `LoggerStore`, which keeps the per-session domain logic. Session files are stored under `persistentDataPath/Logger/`, one file per session named `{sessionHash}.{json|jsonz}`.
