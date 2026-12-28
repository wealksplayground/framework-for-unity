# Changelog

All notable changes to the **Logger** module will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `LoggerComponent` MonoBehaviour — holds the Inspector configuration (`maxLogMessages` and `fileHandlingType`) and builds the `Logger` that it exposes, on first access and in `Awake` at the latest.
- `Logger` class — plain C# logger that buffers the messages in memory and dumps them to one file per session. Each run has its own `sessionHash` (date plus a short GUID).
- `Initialize(LogLevelType)` — sets the minimum level at or above which messages are recorded.
- Logging methods `Trace`, `Debug`, `Information`, `Warning`, `Error`, and `Critical` (`(string message)`) — record the message when its level meets the minimum and always mirror it to the Unity console with a level tag (`[TRACE]`, `[DEBUG]`, `[INFO]`, `[WARNING]`, `[ERROR]`, `[CRITICAL]`).
- `FlushAsync()` — persists the pending messages, waiting first for any dump already in progress. A shutdown path can block on it.
- `GetSessionsAsync()` — returns the identifiers of the sessions stored on disk; empty when no valid handler is available.
- `GetSessionAsync(string)` — returns the stored messages of a session; empty when the session does not exist or no valid handler is available.
- `DeleteSessionAsync(string)` — deletes a stored session. For the current one it also discards the messages in memory.
- Automatic dump — when the buffer exceeds `maxLogMessages` and a valid handler is present, the messages are written asynchronously to `persistentDataPath/Logger/{sessionHash}.{json|jsonz}`, merged with the ones already stored for the session, and removed from memory. `0` disables it.
- `LogLevelType` enum (`None`, `Trace`, `Debug`, `Information`, `Warning`, `Error`, `Critical`).
- `LogMessage` POCO (`[Serializable]`) — carries `Message`, `LogLevel`, and `RegisteredDate`.
- `LoggerStore` (`Runtime/Files/`) — internal class with the per-session logic: file paths, merge, listing, loading, and deletion.
- File I/O through the shared **FileHandling** system: `FileHandlingType` selects plain JSON (`PlainJson`, `.json`) or GZip-compressed JSON (`CompressedJson`, `.jsonz`). With `None` or an invalid type, the file dumping is disabled with a `LogError`.
- Serialization through the shared **SerializeHandling** system, with a `JsonSerializeHandler`.
