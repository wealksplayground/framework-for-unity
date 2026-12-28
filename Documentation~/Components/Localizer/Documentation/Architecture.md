# Architecture

## Overview

The Localizer module follows a layered design with a clear separation between the public Unity-facing API, the in-memory translation store, and the file-system I/O layer. The concrete classes have distinct, non-overlapping responsibilities and are decoupled from each other through constructor injection and static helper calls.

```
┌─────────────────────────────────────────┐
│         Scene / Game Code               │
│         (consumer)                      │
└────────────────┬────────────────────────┘
                 │ .Localizer
┌────────────────▼────────────────────────┐
│          LocalizerComponent             │  MonoBehaviour  (Runtime/)
│  - Inspector configuration              │
│  - Builds and exposes the Localizer     │
└────────────────┬────────────────────────┘
                 │ builds
┌────────────────▼────────────────────────┐
│             Localizer                   │  (Runtime/)
│  - Initialization                       │
│  - Public label retrieval               │
│  - Section management orchestration     │
│  - Language switching orchestration     │
└──────────┬──────────────────────────────┘
           │ owns                │ owns
┌──────────▼──────────┐  ┌──────▼──────────────────┐
│      Translator     │  │      LocalizerStore      │
│  (Runtime/Helpers/) │  │  (Runtime/Files/)        │
│  In-memory store    │  │  StreamingAssets I/O     │
│                     │  │  wraps a FileHandler     │
│                     │  │  (FileHandling system)   │
└─────────────────────┘  └──────────────────────────┘
```

## Class Diagram

```mermaid
classDiagram
    class LocalizerComponent {
        -List~string~ mandatorySections
        -FileHandlingType fileHandlingType
        -LanguageType[] availableLanguages
        +Localizer Localizer
    }

    class Localizer {
        +LanguageType[] AvailableLanguages
        +LanguageType Language
        -List~string~ mandatorySections
        -List~string~ optionalSections
        -LanguageType[] availableLanguages
        -LocalizerStore sectionLoader
        -LanguageType language
        -Translator translator
        +InitializeAsync(LanguageType) Task
        +GetLabel(string, string) string
        +TryAddSectionAsync(string) Task~bool~
        +TryRemoveSection(string) bool
        +TryChangeLanguageAsync(LanguageType) Task~bool~
        -GetTranslationsAsync(LanguageType, IReadOnlyCollection~string~) Task~Dictionary~
        -HasMandatorySections(Dictionary, LanguageType) bool
    }

    class Translator {
        +IReadOnlyCollection~string~ Sections
        -Dictionary translations
        +Translator(Dictionary)
        +SetTranslations(Dictionary) void
        +GetLabel(string, string) string
        +TryAddSection(string, Dictionary) bool
        +TryRemoveSection(string) bool
    }

    class LocalizerStore {
        <<internal>>
        -FileHandler fileHandler
        -SerializeHandler serializeHandler
        +LoadSectionLabelsAsync(LanguageType, string) Task~Dictionary~
        -GetSectionPath(LanguageType, string) string
        -GetLanguageDirectory(LanguageType) string
        -GetRootPath() string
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

    class LanguageType {
        <<enumeration>>
        None
        Spanish
        English
        French
        German
        Italian
        Russian
        Portuguese
        Japanese
        ChineseSimplified
        ChineseTraditional
        Korean
        Polish
        Arabic
        Catalonian
    }

    class FileHandlingType {
        <<enumeration>>
        None
        CompressedJson
        PlainJson
    }

    LocalizerComponent --> Localizer : builds
    LocalizerComponent ..> FileHandlingType : uses
    Localizer --> Translator : owns
    Localizer --> LocalizerStore : owns
    Localizer ..> LanguageType : uses
    Localizer ..> FileHandlingType : uses
    LocalizerStore --> FileHandler : wraps
    LocalizerStore ..> LanguageType : uses
    FileHandler <|-- JsonFileHandler
    FileHandler <|-- CompressedJsonFileHandler
    FileHandlerFactory ..> FileHandler : creates
    FileHandlerFactory ..> FileHandlingType : uses
```

## Class Responsibilities

| Class | Responsibility |
|---|---|
| `LocalizerComponent` | Unity entry point. Holds the Inspector configuration and builds the `Localizer` it exposes. |
| `Localizer` | Plain C# class. Orchestrates initialization and language changes, validates inputs, and exposes the public API. |
| `Translator` | Pure in-memory store. Holds the current translation table and performs label lookups. No I/O. |
| `LocalizerStore` | Internal domain wrapper (`Runtime/Files/`). Resolves section file paths under `StreamingAssets/Localizations`, reads them through the wrapped `FileHandler`, and deserializes each section into a `Dictionary<string, string>`. |
| `FileHandler` | Abstract storage back-end from the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`): file read/write, existence checks, and error logging. Concrete handlers supply the extension and format-specific read strategy: `JsonFileHandler` reads `.json`, `CompressedJsonFileHandler` reads GZip `.jsonz`. |
| `FileHandlerFactory` | Static factory from the FileHandling system. Creates the matching `FileHandler` for a given `FileHandlingType` via `TryCreate`. |
| `FileHandlingType` | Value type from the FileHandling system. Selects the on-disk format (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`); `None` disables file reading. |
| `LanguageType` | Value type. Enumerates supported languages; doubles as the folder name token used to build file paths. |

## Initialization Flow

```
caller
  │
  ├─ (Awake / first access) LocalizerComponent builds the Localizer: resolve FileHandler and wrap it in a LocalizerStore
  │
  ├─ await localizer.InitializeAsync(English)
  │       │
  │       ├─ guard: if sectionLoader is null (FileHandlingType None/invalid) → abort
  │       │
  │       ├─ guard: if English is None or not in AvailableLanguages → abort
  │       │
  │       ├─ foreach mandatorySection
  │       │       └─ await sectionLoader.LoadSectionLabelsAsync(English, section)
  │       │               └─ Read StreamingAssets/Localizations/English/section.{json|jsonz}
  │       │               └─ Deserialize → Dictionary<string, string>
  │       │
  │       ├─ guard: if ANY mandatory section is missing → abort
  │       │
  │       └─ translator.SetTranslations(translations)
  │
  └─ Localizer ready
```

Each section is loaded inside a `try/catch`, so an unexpected I/O or deserialization error is logged instead of propagating. Duplicate mandatory section names are tolerated: sections are assigned through the dictionary indexer, so a repeated name overwrites its own entry rather than throwing.

## Language-Switch Flow

```
caller
  │
  ├─ await localizer.TryChangeLanguageAsync(Spanish)
  │       │
  │       ├─ Validate: not None, not current language
  │       │
  │       ├─ Load mandatory sections for Spanish (on their own)
  │       │       └─ foreach mandatorySection
  │       │               └─ await sectionLoader.LoadSectionLabelsAsync(Spanish, section)
  │       │       └─ if ANY mandatory section is missing → return false (language unchanged)
  │       │
  │       ├─ Reload optional sections from the optional set
  │       │       └─ foreach optional section (snapshot copy)
  │       │               └─ await sectionLoader.LoadSectionLabelsAsync(Spanish, section)
  │       │               └─ missing in Spanish → skipped, but kept in the optional set
  │       │
  │       ├─ Guard: if no translations loaded at all → return false (no partial state)
  │       │
  │       ├─ language = Spanish
  │       └─ translator.SetTranslations(translations)
  │
  └─ Language changed atomically (or aborted, leaving the previous language intact)
```

The `Localizer` keeps an **optional-sections set** — only the optional sections added through `TryAddSectionAsync` (and not yet removed); mandatory sections are tracked separately and are never stored here. A language switch always reloads the mandatory list plus this set rather than over whatever happens to be in the `Translator` at that moment, which has two consequences:

- **Mandatory sections gate the switch.** They are loaded on their own first; if any one is unavailable in the target language, the method aborts and returns `false` without touching the active language or translation table.
- **Optional sections are never silently dropped.** An optional section that has no file in the target language is skipped for that language but stays in the optional set, so it reappears automatically when switching back to a language that provides it. The optional set is copied before iteration, so the live collection is never enumerated during the async loads.

## Design Decisions

### `Translator` is `internal`; file I/O is delegated to the shared **FileHandling** system

The in-memory `Translator` is an implementation detail of `Localizer`. Exposing it publicly would allow callers to bypass validation (e.g., removing mandatory sections or loading files for an untracked language), so it is kept `internal` behind a single, safe entry point.

The raw file I/O lives in the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`), not in the Localizer. The module selects the file format through the public `FileHandlingType` enum: `PlainJson` reads `.json` files directly, while `CompressedJson` reads GZip-compressed `.jsonz` files. When built, the `Localizer` resolves the matching `FileHandler` with `FileHandlerFactory.TryCreate` from the selected `FileHandlingType` and wraps it in a single internal `LocalizerStore`; if the type is `None` or invalid, no handler is created and file reading is disabled with a `LogError`.

### Runtime and editor share the central FileHandling system

Both the runtime and the editor read translation files through the same shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`); there is no duplicated I/O layer and no `InternalsVisibleTo` trick. Each side keeps only a thin domain wrapper around a `FileHandler`: the runtime uses `LocalizerStore` (`Runtime/Files/`) and the editor uses `LocalizerEditorStore` (`Editor/Files/`). Both resolve their handler from the same public `FileHandlingType` (`.json` or `.jsonz`), so the catalog reloads translations with exactly the same format logic as the runtime.

### Async I/O

`StreamingAssets` on Android and WebGL is not a regular file system — files must be read via `UnityWebRequest` or an equivalent async API. The module reads with regular file I/O, so it does not support those two platforms; its `async Task` API leaves room to add them without a breaking change.

### Mandatory vs. optional sections

Mandatory sections are always loaded during `InitializeAsync` and cannot be removed. This guarantees that core UI strings (e.g., menus, error messages) are always available. Optional sections are loaded on demand to avoid loading the entire translation dataset into memory at startup.

On a language switch both groups are handled together (see **Language-Switch Flow**): mandatory sections (from the mandatory list) must resolve in the target language or the switch is aborted, while optional sections (from the optional set) that are missing are skipped yet retained, so they come back when a language that ships them is selected again.

### Fallback string `[section.label]`

Rather than throwing an exception or returning an empty string, missing keys return `[section.label]`. This makes untranslated or mistyped keys immediately visible in the UI during development without crashing the game.
