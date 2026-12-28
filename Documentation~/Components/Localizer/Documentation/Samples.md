# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/Localizer/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/Localizer/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

The translations are in `Samples/Components/Localizer/Localizations/`, with a folder for each language, and the scenes copy them to `Assets/StreamingAssets/Localizations/` and delete the copies when they close:

```
Samples/Components/Localizer/Localizations/
├── English/
├── Spanish/
└── Catalonian/
    ├── common.json     (common_yes, common_no, common_ok, …)
    ├── hud.json        (hud_health, hud_mana, hud_score, …)
    └── mainMenu.json   (menu_main, menu_play, menu_settings, …)
```

- Each file is a flat `key → value` JSON object, and its name is the **section** name used in code.
- They are readable JSON, so the scenes use `PlainJson` as the **File Handling Type**.
- Folder names match `LanguageType` values, and the component of each scene already stores the three as its available languages.

---

## Overview

`LocalizerOverview` initializes the module, changes the language and adds and removes the optional sections. Each screen shows the labels of one section: `common` is mandatory, and `hud` and `mainMenu` are optional. It also asks for a label that does not exist.

---

## Demo

A main menu in three languages. `LocalizedText` takes the content of a text from a label, and `MainMenu` changes the language of all of them without loading the scene again.
