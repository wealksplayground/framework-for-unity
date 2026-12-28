# Architecture

## Overview

The Logger module follows a layered design with a clear separation between the public Unity-facing API, the in-memory message buffer, and the file-system I/O layer. `LoggerComponent` holds the Inspector configuration and builds the `Logger`; the `Logger` orchestrates logging, the buffer holds pending messages, and an internal `LoggerStore` persists them per session by wrapping a `FileHandler` from the shared **FileHandling** system.

```
┌─────────────────────────────────────────┐
│         Scene / Game Code               │
│         (consumer)                      │
└────────────────┬────────────────────────┘
                 │ .Logger
┌────────────────▼────────────────────────┐
│           LoggerComponent               │  MonoBehaviour  (Runtime/)
│  - Inspector configuration              │
│  - Builds and exposes the Logger        │
└────────────────┬────────────────────────┘
                 │ builds
┌────────────────▼────────────────────────┐
│               Logger                    │  (Runtime/)
│  - Level filtering + console output     │
│  - Buffer + dump orchestration          │
│  - Session retrieval                    │
└──────────┬──────────────────────────────┘
           │ holds               │ owns
┌──────────▼──────────┐  ┌──────▼──────────────────┐
│  List<LogMessage>   │  │       LoggerStore        │
│  In-memory buffer   │  │  (Runtime/Files/)        │
│  (pending messages) │  │  persistentDataPath I/O  │
│                     │  │  wraps a FileHandler     │
│                     │  │  (FileHandling system)   │
└─────────────────────┘  └──────────────────────────┘
```

## Class Diagram

```mermaid
classDiagram
    class LoggerComponent {
        -int maxLogMessages
        -FileHandlingType fileHandlingType
        +Logger Logger
    }

    class Logger {
        -int maxLogMessages
        -LoggerStore store
        -List~LogMessage~ logMessages
        -object bufferLock
        -SemaphoreSlim dumpLock
        -LogLevelType minimumLogLevel
        -string sessionHash
        +Initialize(LogLevelType) void
        +Trace(string) void
        +Debug(string) void
        +Information(string) void
        +Warning(string) void
        +Error(string) void
        +Critical(string) void
        +FlushAsync() Task
        +GetSessionsAsync() Task~IReadOnlyList~string~~
        +GetSessionAsync(string) Task~List~LogMessage~~
        +DeleteSessionAsync(string) Task~bool~
        -RegisterLogMessage(string, LogLevelType) void
        -TryDumpLogsToFileAsync() Task~bool~
    }

    class LogMessage {
        +string Message
        +LogLevelType LogLevel
        +DateTime RegisteredDate
    }

    class LoggerStore {
        <<internal>>
        -FileHandler fileHandler
        -SerializeHandler serializeHandler
        -string rootPath
        +TryDumpLogMessagesAsync(string, List~LogMessage~) Task~bool~
        +ListSessionsAsync() Task~IReadOnlyList~string~~
        +LoadSessionAsync(string) Task~List~LogMessage~~
        +DeleteSessionAsync(string) Task~bool~
    }

    class FileHandler {
        <<abstract>>
        +FileExists(string) bool
        +ReadFileAsync(string) Task~string~
        +WriteFileAsync(string, string) Task~bool~
        +DeleteFile(string) bool
    }

    class JsonFileHandler {
        #GetFileExtension() string
    }

    class CompressedJsonFileHandler {
        #GetFileExtension() string
    }

    class FileHandlerFactory {
        <<static>>
        +TryCreate(FileHandlingType, out FileHandler) bool
    }

    class LogLevelType {
        <<enumeration>>
        None
        Trace
        Debug
        Information
        Warning
        Error
        Critical
    }

    class FileHandlingType {
        <<enumeration>>
        None
        CompressedJson
        PlainJson
    }

    LoggerComponent --> Logger : builds
    LoggerComponent ..> FileHandlingType : uses
    Logger --> LogMessage : buffers
    Logger --> LoggerStore : owns
    Logger ..> LogLevelType : uses
    Logger ..> FileHandlingType : uses
    LogMessage ..> LogLevelType : uses
    LoggerStore --> FileHandler : wraps
    LoggerStore ..> LogMessage : persists
    FileHandler <|-- JsonFileHandler
    FileHandler <|-- CompressedJsonFileHandler
    FileHandlerFactory ..> FileHandler : creates
    FileHandlerFactory ..> FileHandlingType : uses
```

## Class Responsibilities

| Class | Responsibility |
|---|---|
| `LoggerComponent` | Unity entry point. Holds the Inspector configuration and builds the `Logger` it exposes. |
| `Logger` | Plain C# class. Filters by minimum level, mirrors messages to the console, buffers them, orchestrates dumping (on buffer overflow and via `FlushAsync`), and exposes session retrieval and deletion. |
| `LogMessage` | Serializable record. Carries the message text, its level, and the timestamp it was recorded at. |
| `LoggerStore` | Internal domain wrapper (`Runtime/Files/`). Owns the per-session logic: resolves session file paths under `persistentDataPath/Logger`, dumps messages (merging with those already stored), lists sessions, and loads or deletes a session. Delegates the raw read/write to the wrapped `FileHandler`. |
| `FileHandler` | Abstract storage back-end from the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`): file read/write, existence checks, and error logging. Concrete handlers supply the extension and format-specific strategy. |
| `JsonFileHandler` / `CompressedJsonFileHandler` | Handlers from the FileHandling system. Store sessions as `.json` (plain) or `.jsonz` (GZip-compressed) respectively. |
| `FileHandlerFactory` | Static factory from the FileHandling system. Creates the matching `FileHandler` for a given `FileHandlingType` via `TryCreate`. |
| `LogLevelType` | Value type. Enumerates severities; used to filter and tag messages. |
| `FileHandlingType` | Value type from the FileHandling system. Selects the on-disk format (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`); `None` disables file dumping. |

## Logging and Dump Flow

```
caller
  │
  ├─ (Awake / first access) LoggerComponent builds the Logger: generate sessionHash, resolve FileHandler and wrap it in a LoggerStore
  │
  ├─ logger.Information("...")
  │       │
  │       ├─ RegisterLogMessage(message, Information)
  │       │       ├─ if level >= minimumLogLevel → add LogMessage to buffer
  │       │       └─ if maxLogMessages > 0 && buffer.Count > maxLogMessages && no dump in progress
  │       │               └─ _ = TryDumpLogsToFileAsync()
  │       │                       ├─ await store.TryDumpLogMessagesAsync(sessionHash, snapshot)
  │       │                       │       └─ read existing session file → merge → write
  │       │                       └─ on success → remove the dumped messages from the buffer
  │       │
  │       └─ Debug.Log("[INFO] ...")   // mirrored to the Unity console
  │
  └─ message logged
```

## Session-Retrieval Flow

```
caller
  │
  ├─ IReadOnlyList<string> sessions = await logger.GetSessionsAsync()
  │       └─ await store.ListSessionsAsync() → file names (without extension) in the Logger root
  │
  ├─ List<LogMessage> messages = await logger.GetSessionAsync(hash)
  │       └─ await store.LoadSessionAsync(hash) → read + deserialize session file
  │
  └─ (empty lists returned when no valid handler is available)
```

## Session-Deletion Flow

```
caller
  │
  └─ bool isDeleted = await logger.DeleteSessionAsync(hash)
          ├─ wait for the dump in progress (dumpLock)
          ├─ await store.DeleteSessionAsync(hash) → check the identifier → delete the session file
          └─ if it is the current session → clear the buffer, so the next dump does not bring it back
```

## Design Decisions

### File I/O is delegated to the shared **FileHandling** system; the format is chosen via `FileHandlingType`

The raw file I/O lives in the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`), not in the Logger. The module selects the file format through the public `FileHandlingType` enum: `PlainJson` stores `.json` files, while `CompressedJson` stores GZip-compressed `.jsonz` files. When built, the `Logger` resolves the matching `FileHandler` with `FileHandlerFactory.TryCreate` from the selected `FileHandlingType` and wraps it in a single internal `LoggerStore`, which keeps the Logger's per-session domain logic (path resolution, merge, listing, loading, and deletion). If the type is `None` or invalid, no handler is created and file dumping is disabled with a `LogError`.

### Merge on every dump

Each dump reads the messages already stored for the session, concatenates the new buffered messages, and rewrites the whole file. This keeps a single file per session as the authoritative record while allowing the dumped messages to leave memory after every flush, bounding memory use.

### Per-run `sessionHash`

A fresh identifier (date plus a short GUID) is generated when the `Logger` is built, so every execution writes to its own file (`{sessionHash}.{ext}`). This keeps sessions isolated and makes it straightforward to enumerate and retrieve the logs of any individual run.

### Asynchronous dumping

Dumping runs as an awaited task (`TryDumpLogsToFileAsync`) triggered from the logging path, with a `dumpLock` semaphore that prevents overlapping writes. Every `await` of the dump uses `ConfigureAwait(false)`, so blocking the main thread on a flush while quitting cannot deadlock; the buffer is guarded by a lock because the dump finishes on another thread. The asynchronous dump keeps file I/O off the calling thread, while the files are written to `persistentDataPath` — a location that is writable at runtime on every platform, unlike `StreamingAssets`, which is read-only on Android, iOS, and WebGL.

A snapshot (`new List<LogMessage>(logMessages)`) is taken before the `await` to avoid losing messages that arrive during the asynchronous write; only the messages that were actually dumped are removed from the buffer (`RemoveRange`) after a successful flush.

### `None` as "logging disabled"

When `minimumLogLevel` is `LogLevelType.None` — either because `Initialize` was never called or was explicitly called with `None` — no message is stored in memory and no dump is triggered. Console output (via `Debug.Log`/`LogWarning`/`LogError`) remains unconditional in the public logging methods, regardless of the minimum level.
