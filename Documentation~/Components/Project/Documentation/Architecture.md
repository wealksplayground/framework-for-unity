# Architecture

## Overview

The Project module follows a layered design with a clear separation between the Unity-facing component, the session-scoped configuration object, and the file-system I/O layer. `ProjectComponent` holds the Inspector configuration and builds a `Project`; the `Project` orchestrates loading and language changes; and an internal `ProjectStore` reads the project definition and persists the user preferences by wrapping a `FileHandler` from the shared **FileHandling** system.

```
┌─────────────────────────────────────────┐
│         Scene / Game Code               │
│         (consumer)                      │
└────────────────┬────────────────────────┘
                 │ .Project
┌────────────────▼────────────────────────┐
│          ProjectComponent               │  MonoBehaviour  (Runtime/)
│  - Inspector configuration              │
│  - Builds and exposes the Project       │
└────────────────┬────────────────────────┘
                 │ builds
┌────────────────▼────────────────────────┐
│               Project                   │  (Runtime/)
│  - InitializeAsync (load/bootstrap)     │
│  - TryChangeLanguageAsync (rollback)    │
│  - Exposes ProjectData / UserData       │
└────────────────┬────────────────────────┘
                 │ owns
┌────────────────▼────────────────────────┐
│             ProjectStore                │  (Runtime/Files/)
│  - StreamingAssets/Project read         │
│  - persistentDataPath/Project I/O       │
│  - wraps a FileHandler                  │
│  - (FileHandling system)                │
└─────────────────────────────────────────┘
```

## Class Diagram

```mermaid
classDiagram
    class ProjectComponent {
        -FileHandlingType fileHandlingType
        -Project project
        +Project Project
        -CreateProject() Project
    }

    class Project {
        -ProjectStore store
        -ProjectData projectData
        -UserData userData
        +ProjectData ProjectData
        +UserData UserData
        +InitializeAsync() Task
        +TryChangeLanguageAsync(LanguageType) Task~bool~
    }

    class ProjectStore {
        <<internal>>
        -FileHandler fileHandler
        -SerializeHandler serializeHandler
        +LoadProjectAsync() Task~ProjectData?~
        +LoadUserAsync() Task~UserData?~
        +TryWriteUserDataAsync(UserData) Task~bool~
        -GetProjectPath() string
        -GetUserPath() string
    }

    class ProjectData {
        <<struct>>
        +string Name
        +string Version
        +LanguageType DefaultLanguage
        +LanguageType[] IncludedLanguages
        +LogLevelType MinimumLogLevel
    }

    class UserData {
        <<struct>>
        +LanguageType SelectedLanguage
    }

    class FileHandler {
        <<abstract>>
        +FileExists(string) bool
        +ReadFileAsync(string) Task~string~
        +WriteFileAsync(string, string) Task~bool~
    }

    class SerializeHandler {
        <<abstract>>
        +TrySerialize(T, out string) bool
        +TryDeserialize(string, out T) bool
    }

    class FileHandlerFactory {
        <<static>>
        +TryCreate(FileHandlingType, out FileHandler) bool
    }

    class FileHandlingType {
        <<enumeration>>
        None
        CompressedJson
        PlainJson
    }

    ProjectComponent --> Project : builds
    ProjectComponent ..> FileHandlingType : uses
    Project --> ProjectStore : owns
    Project --> ProjectData : exposes
    Project --> UserData : exposes
    ProjectStore --> FileHandler : wraps
    ProjectStore --> SerializeHandler : serializes with
    ProjectStore ..> ProjectData : reads
    ProjectStore ..> UserData : persists
    FileHandlerFactory ..> FileHandler : creates
    FileHandlerFactory ..> FileHandlingType : uses
```

## Class Responsibilities

| Class | Responsibility |
|---|---|
| `ProjectComponent` | Unity entry point. Holds the Inspector configuration (`fileHandlingType`) and builds the `Project` it exposes. It keeps no singleton and does not reject duplicates. |
| `Project` | Session-scoped configuration object. Loads the project definition and the user preferences, bootstraps the user file on first run, exposes `ProjectData` and `UserData`, and changes the selected language with rollback. |
| `ProjectStore` | Internal domain wrapper (`Runtime/Files/`). Owns the storage logic: resolves the project path under `StreamingAssets/Project`, the user path under `persistentDataPath/Project`, and serializes/deserializes each data block. Delegates the raw read/write to the wrapped `FileHandler`. |
| `ProjectData` | Serializable value type. The read-only project definition (`Name`, `Version`, `DefaultLanguage`, `IncludedLanguages`, `MinimumLogLevel`). |
| `UserData` | Serializable value type. The per-user preferences (`SelectedLanguage`). |
| `FileHandler` | Abstract storage back-end from the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`): file read/write, existence checks, and error logging. Concrete handlers supply the extension and format-specific strategy. |
| `SerializeHandler` | Abstract serializer from the shared **SerializeHandling** system. The `Project` always passes a `JsonSerializeHandler`. |
| `FileHandlerFactory` | Static factory from the FileHandling system. Creates the matching `FileHandler` for a given `FileHandlingType` via `TryCreate`. |
| `FileHandlingType` | Value type from the FileHandling system. Selects the on-disk format (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`); `None` disables file handling. |

## Initialization Flow

```
caller
  │
  ├─ (Awake / first access) ProjectComponent builds Project
  │       └─ FileHandlerFactory.TryCreate(fileHandlingType) → FileHandler → new ProjectStore(handler, new JsonSerializeHandler())
  │
  ├─ await project.InitializeAsync()
  │       ├─ await store.LoadProjectAsync()        // StreamingAssets/Project/project.<ext>
  │       │       └─ missing/empty/invalid → LogError, abort
  │       ├─ await store.LoadUserAsync()           // persistentDataPath/Project/user.<ext>
  │       │       └─ missing/empty/invalid → new UserData { SelectedLanguage = DefaultLanguage }
  │       │                         └─ await store.TryWriteUserDataAsync(user)
  │       └─ on success → projectData / userData populated
  │
  └─ project ready
```

## Language-Change Flow

```
caller
  │
  ├─ await project.TryChangeLanguageAsync(language)
  │       ├─ oldLanguage = userData.SelectedLanguage
  │       ├─ userData.SelectedLanguage = language
  │       ├─ await store.TryWriteUserDataAsync(userData)
  │       │       ├─ success → return true
  │       │       └─ failure → userData.SelectedLanguage = oldLanguage; return false
  │
  └─ (false returned when no valid handler is available)
```

## Design Decisions

### File I/O is delegated to the shared **FileHandling** system; the format is chosen via `FileHandlingType`

The raw file I/O lives in the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`), not in the Project module. The module selects the file format through the `FileHandlingType` enum: `PlainJson` stores `.json` files, while `CompressedJson` stores GZip-compressed `.jsonz` files. The `Project` resolves the matching `FileHandler` with `FileHandlerFactory.TryCreate` from the selected `FileHandlingType` and wraps it in a single internal `ProjectStore`, which keeps the Project's storage domain logic (path resolution and serialization). If the type is `None` or invalid, no handler is created and file handling is disabled with a `LogError`.

### Read-only definition vs. writable preferences

The project definition is immutable configuration shipped with the build, so it is read from `StreamingAssets/Project` and never written back. The user preferences change at runtime and must persist across sessions, so they live under `persistentDataPath/Project` — a location that is writable at runtime on every platform, unlike `StreamingAssets`, which is read-only on Android, iOS, and WebGL. The definition is read with regular file I/O, so the module does not support Android and WebGL, where `StreamingAssets` is not a regular folder.

### First-run bootstrap

When no user file exists, or it is empty or not valid, `InitializeAsync` writes a new one with `SelectedLanguage` defaulting to the project's `DefaultLanguage`, guaranteeing a valid `UserData` for the rest of the session and a persisted file for subsequent runs.

### Language change with rollback

`TryChangeLanguageAsync` applies the new language to the in-memory `UserData` before writing, then rolls the selection back if the write fails. This keeps the in-memory state and the persisted file consistent: the selection only sticks when it was actually saved.

### No singleton

`ProjectComponent` keeps no static instance. Uniqueness is expected to be guaranteed by the service registration that exposes the `Project`, consistent with the framework's `ServiceFactory`-based architecture.
