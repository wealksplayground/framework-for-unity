# API Reference

This document covers the public API of the `Project` module. The primary entry point is the `ProjectComponent` MonoBehaviour, which builds and exposes a `Project` instance. The file format is selected through the `FileHandlingType` enum; the underlying file I/O is provided by the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`), whose `FileHandler`, its implementations, and the `FileHandlerFactory` are public. The `Project` wraps the resolved handler in its internal `ProjectStore`, which keeps the storage domain logic.

---

## `ProjectComponent` class

**Namespace:** `WealksPlayground.Components.Project.Runtime`
**Base class:** `MonoBehaviour`

Attach one instance to a GameObject. It holds the Inspector configuration and builds the `Project` instance it exposes. The `Project` is created lazily the first time it is requested, and in `Awake` at the latest.

### Inspector fields

| Field | Type | Description |
|---|---|---|
| `fileHandlingType` | `FileHandlingType` | Storage format for the project and user files (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`). `None` disables file handling. |

### Properties

#### `Project`

```csharp
public Project Project { get; }
```

Returns the `Project` built from this component's configuration, creating it on first access if needed.

---

## `Project` class

**Namespace:** `WealksPlayground.Components.Project.Runtime`

Loads the project definition and the per-user preferences through the configured file handler and exposes the current selection for the session. Built by `ProjectComponent`; the `FileHandler` is resolved from the component's `FileHandlingType` via `FileHandlerFactory.TryCreate`. When the type is `None` or invalid, no handler is created and file handling is disabled (a `LogError` is written).

### Properties

#### `ProjectData`

```csharp
public ProjectData ProjectData { get; }
```

The loaded project definition. Populated by `InitializeAsync`; carries default values until the project has been loaded successfully.

#### `UserData`

```csharp
public UserData UserData { get; }
```

The loaded user preferences. Populated by `InitializeAsync`; carries default values until the user file has been loaded or created successfully.

### Methods

#### `InitializeAsync`

```csharp
public async Task InitializeAsync()
```

Loads the project definition from `StreamingAssets/Project/project.<ext>`. Then loads the user preferences from `persistentDataPath/Project/user.<ext>`, or, when the user file is missing, empty or not valid, writes a new one with `SelectedLanguage` defaulting to the project's `DefaultLanguage`. On success, `ProjectData` and `UserData` are populated.

**Does nothing (writes a `LogError`) when:** no valid file handler is available, the project definition fails to load, or the newly created user file fails to write.

---

#### `TryChangeLanguageAsync`

```csharp
public async Task<bool> TryChangeLanguageAsync(LanguageType language)
```

Persists the new selected language to the user file. On a successful write the in-memory `UserData.SelectedLanguage` keeps the new value; on failure it is rolled back to the previous value.

| Parameter | Type | Description |
|---|---|---|
| `language` | `LanguageType` | The language to select and persist. |

**Returns:** `true` when the new language was persisted; `false` when no valid file handler is available or the write failed (the selection is rolled back in that case).

---

## `ProjectData` POCO

**Namespace:** `WealksPlayground.Components.Project.Runtime.POCOs`
**Kind:** `struct`

The read-only definition of the project, loaded from `StreamingAssets/Project/project.<ext>`.

| Member | Type | Description |
|---|---|---|
| `Name` | `string` | The project's display name. |
| `Version` | `string` | The project's version string. |
| `DefaultLanguage` | `LanguageType` | The language selected by default on first run. |
| `IncludedLanguages` | `LanguageType[]` | The languages shipped with the project. |
| `MinimumLogLevel` | `LogLevelType` | The minimum log level configured for the project. |

---

## `UserData` POCO

**Namespace:** `WealksPlayground.Components.Project.Runtime.POCOs`
**Kind:** `struct`

The per-user preferences, persisted to `persistentDataPath/Project/user.<ext>`.

| Member | Type | Description |
|---|---|---|
| `SelectedLanguage` | `LanguageType` | The language currently selected by the user. |

---

## File handling (`FileHandlingType`)

The storage format is selected exclusively through the `fileHandlingType` field on the component:

- `PlainJson` stores the project and user files as plain `.json` files.
- `CompressedJson` stores them as GZip-compressed `.jsonz` files, compressing and decompressing their UTF-8 JSON content in memory.

The underlying file I/O is provided by the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`) — the public `FileHandler`, its implementations, and the `FileHandlerFactory` that creates them. The `Project` resolves the matching handler from the selected `FileHandlingType` via `FileHandlerFactory.TryCreate` and wraps it in its internal `ProjectStore`, which keeps the storage domain logic. The project definition is read from `StreamingAssets/Project/project.<ext>`, and the user preferences are read from and written to `persistentDataPath/Project/user.<ext>`.
