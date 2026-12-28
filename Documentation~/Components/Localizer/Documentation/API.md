# API Reference

This document covers the public API of the Localizer module: the `LocalizerComponent` MonoBehaviour, which holds the Inspector configuration, the `Localizer` it builds, and the editor-only `LocalizationCatalog`. The file format is selected through the public `FileHandlingType` enum; the underlying file I/O is provided by the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`), whose `FileHandler`, its implementations `JsonFileHandler` and `CompressedJsonFileHandler`, and the `FileHandlerFactory` are public. The runtime wraps the resolved handler in an internal `LocalizerStore`, while the in-memory `Translator` remains `internal` and not part of the public contract.

---

## `LanguageType` enum

**Namespace:** `WealksPlayground.Components.Localizer.Runtime.Enums`

Identifies a supported localization language. The enum value name is also used as the folder name under `StreamingAssets`.

| Value | Description |
|---|---|
| `None` | No language selected. Sentinel / uninitialized state. |
| `Spanish` | Spanish (Español) |
| `English` | English |
| `French` | French (Français) |
| `German` | German (Deutsch) |
| `Italian` | Italian (Italiano) |
| `Russian` | Russian (Русский) |
| `Portuguese` | Portuguese (Português) |
| `Japanese` | Japanese (日本語) |
| `ChineseSimplified` | Simplified Chinese (简体中文) |
| `ChineseTraditional` | Traditional Chinese (繁體中文) |
| `Korean` | Korean (한국어) |
| `Polish` | Polish (Polski) |
| `Arabic` | Arabic (العربية) |
| `Catalonian` | Catalonian (Català) |

---

## `FileHandlingType` enum

**Namespace:** `WealksPlayground.Systems.FileHandling.Runtime.Enums`

Selects the on-disk format used to read translation files. Assigned from the custom Inspector and used when the `Localizer` is built to resolve the matching `FileHandler` from the shared **FileHandling** system via `FileHandlerFactory.TryCreate`.

| Value | Extension | Effect |
|---|---|---|
| `None` | — | No format selected. Sentinel / invalid state; the handler is not created and file reading is disabled (a `LogError` is written when the `Localizer` is built). |
| `CompressedJson` | `.jsonz` | Translations are read from GZip-compressed JSON files, decompressed to UTF-8 in memory. |
| `PlainJson` | `.json` | Translations are read from plain, human-readable JSON files directly from disk. |

---

## `LocalizerComponent` class

**Namespace:** `WealksPlayground.Components.Localizer.Runtime`  
**Base class:** `MonoBehaviour`

Holds the Inspector configuration (mandatory sections, file format and available languages) and builds the `Localizer` it exposes, on first access and in `Awake` at the latest. It does not persist across scenes or reject duplicates.

| Property | Type | Description |
|---|---|---|
| `Localizer` | `Localizer` | The localizer built from this component's configuration. |

---

## `Localizer` class

**Namespace:** `WealksPlayground.Components.Localizer.Runtime`

Plain C# class built by `LocalizerComponent`.

---

### Properties

#### `AvailableLanguages`

```csharp
public LanguageType[] AvailableLanguages { get; }
```

Languages configured as available for this build, assigned from the custom Inspector. Reflects whatever was set in the Editor; does not change at runtime.

---

#### `Language`

```csharp
public LanguageType Language { get; }
```

The language that is currently active. Updated by `InitializeAsync` and `TryChangeLanguageAsync`.

---

### Methods

#### `InitializeAsync`

```csharp
public async Task InitializeAsync(LanguageType initialLanguage)
```

Loads the mandatory sections for `initialLanguage` and activates it. Must be awaited before any other method is called.

| Parameter | Type | Description |
|---|---|---|
| `initialLanguage` | `LanguageType` | Language to activate. Must be one of `AvailableLanguages`. |

**Notes:**
- If the language is not available or any mandatory section cannot be loaded, a `LogError` is written and neither the language nor the loaded texts change.
- Duplicate mandatory section names are tolerated, and read or deserialization errors are logged instead of thrown.
- Calling this method a second time replaces the loaded texts and forgets the optional sections.
- The file handler used to read files is resolved once, when the `Localizer` is built, from the `File Handling Type` selected in the Inspector (via the shared **FileHandling** system) and wrapped in an internal `LocalizerStore`. If that type is `None` or invalid, no handler is created and a `LogError` is written. `InitializeAsync` then loads nothing, and `TryAddSectionAsync` and `TryChangeLanguageAsync` return `false`; the three log an error.

---

#### File handling (`FileHandlingType`)

The file format is selected exclusively through the `FileHandlingType` field on the component:

- `PlainJson` reads plain `.json` files directly from disk.
- `CompressedJson` reads GZip-compressed `.jsonz` files, decompressing their UTF-8 JSON content in memory.

The underlying file I/O is provided by the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`) — the public `FileHandler`, its implementations (`JsonFileHandler`, `CompressedJsonFileHandler`), and the `FileHandlerFactory` that creates them. When built, the `Localizer` resolves the matching handler from the selected `FileHandlingType` via `FileHandlerFactory.TryCreate` and wraps it in an internal `LocalizerStore`. Translation files are read from `StreamingAssets/Localizations/`.

---

#### `GetLabel`

```csharp
public string GetLabel(string section, string label)
```

Returns the localized text for the given key.

| Parameter | Type | Description |
|---|---|---|
| `section` | `string` | Name of the translation section (matches the JSON file name without extension). |
| `label` | `string` | Key within the section. |

**Returns:** Localized text string.  
**Fallback:** Returns `[section.label]` if the section is not loaded (including before `InitializeAsync`) or the label key does not exist. A `LogWarning` is written in both cases.

---

#### `TryAddSectionAsync`

```csharp
public async Task<bool> TryAddSectionAsync(string section)
```

Loads and registers an optional translation section for the current language.

| Parameter | Type | Description |
|---|---|---|
| `section` | `string` | Section name, matching a JSON file name (without extension) inside the current language folder. |

**Returns:** `true` if the section was loaded and added successfully; `false` otherwise.

**Returns `false` when:**
- The JSON file does not exist or cannot be deserialized.
- The section is already loaded.
- There is no file handler, because the `File Handling Type` is `None` or invalid.

**Note:** A successfully added section is tracked as an optional section, so it is reloaded automatically on subsequent `TryChangeLanguageAsync` calls — skipped only for languages that do not provide it, without being dropped.

---

#### `TryRemoveSection`

```csharp
public bool TryRemoveSection(string section)
```

Unloads a previously added optional section from memory, freeing its labels.

| Parameter | Type | Description |
|---|---|---|
| `section` | `string` | Name of the section to unload. |

**Returns:** `true` if the section was removed; `false` otherwise.

**Returns `false` when:**
- The section is listed as a mandatory section.
- The section is not currently loaded.

---

#### `TryChangeLanguageAsync`

```csharp
public async Task<bool> TryChangeLanguageAsync(LanguageType newLanguage)
```

Switches the active language by reloading the **requested sections** for `newLanguage` — the mandatory sections plus every optional section previously added with `TryAddSectionAsync`. Mandatory sections are loaded first and gate the switch: if any mandatory section is missing in the target language, the method aborts and the active language is left unchanged. Optional sections missing in the target language are skipped but stay tracked, so they reappear when switching to a language that provides them. The language state is updated atomically: it only changes once the reload succeeds.

| Parameter | Type | Description |
|---|---|---|
| `newLanguage` | `LanguageType` | Language to switch to. |

**Returns:** `true` if the language was changed; `false` otherwise.

**Returns `false` when:**
- `newLanguage` is `LanguageType.None`.
- `newLanguage` equals the current language.
- A mandatory section is missing for `newLanguage` (the switch is aborted before any state changes).
- No translation files are found at all for `newLanguage` (no partial state is applied).
- There is no file handler, because the `File Handling Type` is `None` or invalid.

---

## `ILocalizerProvider` interface

**Namespace:** `WealksPlayground.Components.Localizer.Runtime`

Abstraction for components that supply localized text, so UI elements can bind to a source without depending on a concrete one. `Localizer` does not implement it: implement it in the game, usually in the component or service that wraps the localizer.

| Member | Description |
|---|---|
| `event Action OnRefreshTranslation` | Raised when the active translations change and bound text should be refreshed. |
| `bool IsInitialized` | `true` once the provider has loaded its translations. |
| `string GetLocalizedText(string section, string label)` | Returns the localized text for the given section and label. |

---

## `LocalizationCatalog` class (editor only)

**Namespace:** `WealksPlayground.Components.Localizer.Editor`  
**Base class:** `ScriptableSingleton<LocalizationCatalog>`

Loads every language and section under `StreamingAssets/Localizations/` for the custom Inspector. Use it from your own editor code through `LocalizationCatalog.instance`. It is empty until `ReloadData` is called, which the Inspector of `LocalizerComponent` does when it opens.

| Member | Description |
|---|---|
| `IReadOnlyCollection<LanguageType> Languages` | The languages found, ordered by their enum value. |
| `IReadOnlyCollection<string> Sections` | The section names found in any of the languages. |
| `Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>> Translations` | All the texts, by language, section and label. |
| `LanguageType PreviewLanguage` | The language that `GetPreviewText` uses. Saved in `UserSettings/LocalizationCatalog.asset` when it is changed. |
| `IReadOnlyCollection<string> GetLabels(string section)` | The labels of a section in any of the languages, or an empty collection when the section is unknown. |
| `string GetPreviewText(string section, string label)` | The text in the preview language, or `[section.label]` when it is not found. |
| `void ReloadData(FileHandlingType fileHandlingType)` | Reads the files again. It logs a warning for each language with different sections or labels than the first one, and loads it anyway. Without any language folder, or with `None`, it logs a warning and the catalog is left empty. |
