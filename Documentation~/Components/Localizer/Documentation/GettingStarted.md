# Getting Started

This guide walks you through setting up the Localizer module from scratch, from preparing translation files to switching languages at runtime.

---

## Step 1 — Prepare translation files

### Folder structure

Translation files live under `StreamingAssets` and must follow this exact layout:

```
Assets/
└── StreamingAssets/
    └── Localizations/
        ├── English/
        │   ├── MainMenu.json
        │   ├── GameHUD.json
        │   └── Settings.json
        └── Spanish/
            ├── MainMenu.json
            ├── GameHUD.json
            └── Settings.json
```

- Each **language folder** must be named exactly as the corresponding `LanguageType` enum value (e.g., `English`, `Spanish`, `ChineseSimplified`).
- Each **section file** is a flat JSON object. The file name becomes the section name used in code.
- The file **extension must match** the selected `File Handling Type`: `.json` for readable JSON (`PlainJson`) or `.jsonz` for GZip-compressed JSON (`CompressedJson`). The example above uses readable `.json` files.

### JSON format

Each file must contain a single JSON object where every key is a label name and every value is the translated string:

```json
{
    "Title": "Main Menu",
    "PlayButton": "Play",
    "QuitButton": "Quit",
    "SettingsButton": "Settings"
}
```

Keys are case-sensitive and must be consistent across all language files for the same section.

The Inspector catalog loads every language folder and logs a warning when one has different sections or keys than the others, so you can find what is left to translate. At runtime a language can lack an optional section, but not a mandatory one.

---

## Step 2 — Configure the component

1. Add an empty **GameObject** to your first scene (e.g., name it `Localizer`).
2. Attach the **Localizer** component (`LocalizerComponent`, under **Wealk's Playground → Services**) to it.
3. In the Inspector:
   - **File Handling Type** — select the format your translation files are stored in: **Plain Json** (`.json`) for plain, human-readable files, or **Compressed Json** (`.jsonz`) for GZip-compressed files. The runtime reads the matching extension; `None` disables file reading (an error is logged when the `Localizer` is built).
   - **Mandatory Sections** — open the dropdown and select the section names that must always be loaded (e.g., `MainMenu`, `Settings`). These cannot be unloaded at runtime.
   - **Localization Catalog** — click **Reload** to rescan `StreamingAssets/Localizations/` using the selected File Handling Type. The editor detects the available languages from the folders it finds and keeps the component's available languages in sync automatically. Open the foldout of a language to browse its translations. **Preview Language** is the language that `LocalizationCatalog.GetPreviewText` uses in your own editor code.
4. The component does not persist across scenes on its own: keep its GameObject in a persistent bootstrap, or call `DontDestroyOnLoad` yourself.

---

## Step 3 — Initialize and use in code

Call `InitializeAsync` once before using any labels. A good place is a loading screen or a bootstrap MonoBehaviour:

```csharp
using WealksPlayground.Components.Localizer.Runtime;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using UnityEngine;

public class GameBootstrap : MonoBehaviour {
    [SerializeField]
    private LocalizerComponent localizerComponent;

    private async void Start() {
        Localizer localizer = localizerComponent.Localizer;
        await localizer.InitializeAsync(LanguageType.English);

        // Now safe to retrieve labels
        string title = localizer.GetLabel("MainMenu", "Title");
        Debug.Log(title); // "Main Menu"
    }
}
```

### Loading an optional section

Load a section when entering a scene that needs it, and unload it when leaving:

```csharp
// On scene load
bool added = await localizer.TryAddSectionAsync("GameHUD");

// On scene unload
localizer.TryRemoveSection("GameHUD");
```

---

## Step 4 — Change language at runtime

```csharp
bool changed = await localizer.TryChangeLanguageAsync(LanguageType.Spanish);
if (changed) {
    // Refresh all on-screen text
    RefreshUI();
}
```

`TryChangeLanguageAsync` reloads the requested sections — the mandatory sections plus every optional section you added with `TryAddSectionAsync` — for the new language. Mandatory sections must resolve in the target language or the switch is aborted and the current language is kept unchanged. An optional section that has no file in the target language is skipped but not dropped: it reappears when you switch to a language that provides it. You do not need to re-add optional sections after switching.

---

## Notes

- `GetLabel` never throws. If a key is missing or the texts are not loaded, it returns `[section.label]` and logs a warning — useful for catching typos during development.
- To reach the localizer from anywhere, wrap it in an `IService` and register it in `ServiceFactory`.
- Section and language folder names are **case-sensitive** on Linux. Keep them consistent with the `LanguageType` enum spelling.
- The files are read with regular file I/O, so the module does not support Android and WebGL, where `StreamingAssets` is not a regular folder.
