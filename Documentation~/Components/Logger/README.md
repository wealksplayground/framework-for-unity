# Logger

A lightweight, in-memory logging module for Unity that buffers log messages and dumps them to per-session files under the app's persistent data path (`Application.persistentDataPath`). Logs are mirrored to the Unity console as they happen and persisted so they can be reviewed — or shipped for support — after the fact.

## Features

- **Log levels** — classify messages with the `LogLevelType` enum (`Trace`, `Debug`, `Information`, `Warning`, `Error`, `Critical`) and filter by a configurable minimum level.
- **In-memory buffer with automatic dumping** — messages accumulate in memory and are flushed to disk automatically once the buffer exceeds `maxLogMessages`.
- **Selectable file format** — choose readable JSON (`.json`) or compressed GZip JSON (`.jsonz`) per build via the `FileHandlingType` enum in the Inspector.
- **Per-session files** — each run is identified by a `sessionHash` (date plus a short GUID); all its messages are stored together and merged on every dump.
- **Session retrieval** — enumerate stored sessions with `GetSessionsAsync` and load any session's messages with `GetSessionAsync`.
- **Session deletion** — remove a stored session with `DeleteSessionAsync`, so the files of old runs do not pile up.
- **Simultaneous console output** — every logged message is also written to the Unity console with a level tag.
- **Plain C# logger** — `LoggerComponent` only holds the Inspector configuration and builds the `Logger`, which can then be exposed as a service through `ServiceFactory`.

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 or newer |
| Newtonsoft.Json (com.unity.nuget.newtonsoft-json) | 3.2.1 or newer |

## Installation

1. Install the framework as [its README](../../../README.md#installation) explains. It contains every module.
2. **Newtonsoft.Json** is a dependency of the framework, so Unity installs it with it.

## Quick Start

```csharp
// 1. Add a LoggerComponent to a GameObject in your scene and configure it in the Inspector
//    (set Max Log Messages and select the File Handling Type).
var logger = loggerComponent.Logger;

// 2. Set the minimum log level on game start:
logger.Initialize(LogLevelType.Information);

// 3. Log messages anywhere:
logger.Information("Player entered the main menu.");
logger.Error("Save file could not be written.");

// 4. Retrieve stored sessions later:
IReadOnlyList<string> sessions = await logger.GetSessionsAsync();
List<LogMessage> messages = await logger.GetSessionAsync(sessions[0]);

// 5. Persist pending messages before quitting:
await logger.FlushAsync();
```

## Documentation

- [Getting Started](Documentation/GettingStarted.md) — Inspector setup and usage examples.
- [API Reference](Documentation/API.md) — full public API documentation.
- [Architecture](Documentation/Architecture.md) — design overview and class diagram.
- [FAQ](Documentation/FAQ.md) — common questions and answers.
- [Samples](Documentation/Samples.md) — what the module's samples contain.

## License

[MIT](LICENSE.md)
