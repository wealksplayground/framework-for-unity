# Project

A centralized configuration module for Unity that loads a game's read-only **project definition** and manages the **per-user preferences** for the current run. The project definition is shipped with the build under `StreamingAssets`, while the user preferences are stored in the app's persistent data path (`Application.persistentDataPath`) so they survive across sessions.

## Features

- **Read-only project definition** — loads a `ProjectData` record from `StreamingAssets/Project/project.<ext>` with the game's `Name`, `Version`, `DefaultLanguage`, `IncludedLanguages`, and `MinimumLogLevel`.
- **Per-user preferences** — loads and persists a `UserData` record at `persistentDataPath/Project/user.<ext>` holding the player's `SelectedLanguage`.
- **First-run bootstrap** — when no user file exists, one is created automatically with `SelectedLanguage` defaulting to the project's `DefaultLanguage`.
- **Language switching with rollback** — `TryChangeLanguageAsync` persists the new language and rolls the in-memory selection back if the write fails.
- **Selectable file format** — choose readable JSON (`.json`) or compressed GZip JSON (`.jsonz`) per build via the `FileHandlingType` enum in the Inspector.
- **Shared file I/O** — all reads and writes are delegated to the shared **FileHandling** system; the module owns only the Project-specific domain logic.

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 or newer |
| Newtonsoft.Json (com.unity.nuget.newtonsoft-json) | 3.2.1 or newer |

## Dependencies

This module depends on other modules of the framework:

- **Localizer** — provides `LanguageType` (used by `DefaultLanguage`, `IncludedLanguages`, and `SelectedLanguage`).
- **Logger** — provides `LogLevelType` (used by `MinimumLogLevel`).
- **FileHandling** — provides the `FileHandler` back-end, the `FileHandlerFactory`, and the `FileHandlingType` enum that drive all file I/O.
- **SerializeHandling** — provides the `JsonSerializeHandler` that converts the data to and from JSON.

## Installation

1. Install the framework as [its README](../../../README.md#installation) explains. It contains every module.
2. **Newtonsoft.Json** is a dependency of the framework, so Unity installs it with it.

## Quick Start

```csharp
using WealksPlayground.Components.Localizer.Runtime.Enums;

// 1. Add a ProjectComponent to a GameObject in your scene and configure it in the Inspector
//    (select the File Handling Type).
var project = projectComponent.Project;

// 2. Load the project definition and user preferences on game start:
await project.InitializeAsync();

// 3. Read the project definition:
string gameName = project.ProjectData.Name;
LanguageType language = project.UserData.SelectedLanguage;

// 4. Change and persist the selected language:
await project.TryChangeLanguageAsync(LanguageType.Spanish);
```

## Documentation

- [Getting Started](Documentation/GettingStarted.md) — Inspector setup and usage examples.
- [API Reference](Documentation/API.md) — full public API documentation.
- [Architecture](Documentation/Architecture.md) — design overview and class diagram.
- [FAQ](Documentation/FAQ.md) — common questions and answers.
- [Samples](Documentation/Samples.md) — what the module's samples contain.

## License

[MIT](LICENSE.md)
