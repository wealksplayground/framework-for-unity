# Localizer

A lightweight, section-based runtime localization module for Unity. Translations are stored as either human-readable JSON (`.json`) or GZip-compressed JSON (`.jsonz`) files under `StreamingAssets` — depending on the `FileHandlingType` selected in the Inspector — and loaded on demand, keeping memory usage low and build times fast.

## Features

- **Section-based loading** — split translations into independent JSON files and load only what the current screen needs.
- **Selectable file format** — choose readable JSON (`.json`) or compressed GZip JSON (`.jsonz`) per build via the `FileHandlingType` enum in the Inspector.
- **Mandatory sections** — define sections that are always available from initialization.
- **On-demand sections** — add or remove optional sections at runtime without restarting.
- **Async I/O** — all file operations are non-blocking, keeping the main thread free.
- **Safe fallback** — missing keys return a readable `[section.label]` placeholder instead of throwing.
- **Language switching at runtime** — reload the requested sections (mandatory plus optional) for a new language in a single awaited call; the switch aborts if a mandatory section is missing, while optional sections are retained across languages.
- **Editor integration** — available languages are detected automatically from the `StreamingAssets` folder structure via a custom Inspector.

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 or newer |
| Newtonsoft.Json (com.unity.nuget.newtonsoft-json) | 3.2.1 or newer |

## Installation

1. Install the framework as [its README](../../../README.md#installation) explains. It contains every module.
2. **Newtonsoft.Json** is a dependency of the framework, so Unity installs it with it.
3. Create the translation folder structure under `StreamingAssets` (see [Getting Started](Documentation/GettingStarted.md)).

## Quick Start

```csharp
// 1. Add a LocalizerComponent to a GameObject in your scene and configure it in the Inspector
//    (select the File Handling Type that matches your translation files).
Localizer localizer = localizerComponent.Localizer;

// 2. Initialize on game start:
await localizer.InitializeAsync(LanguageType.English);

// 3. Retrieve a label:
string title = localizer.GetLabel("MainMenu", "Title");

// 4. Load an optional section when entering a scene:
await localizer.TryAddSectionAsync("GameHUD");

// 5. Switch language at runtime:
bool changed = await localizer.TryChangeLanguageAsync(LanguageType.Spanish);
```

## Documentation

- [Getting Started](Documentation/GettingStarted.md) — folder structure, Inspector setup, and usage examples.
- [API Reference](Documentation/API.md) — full public API documentation.
- [Architecture](Documentation/Architecture.md) — design overview and class diagram.
- [FAQ](Documentation/FAQ.md) — common questions and answers.
- [Samples](Documentation/Samples.md) — what the module's samples contain.

## License

[MIT](LICENSE.md)
