# Getting Started

This guide walks you through setting up the Project module from scratch, from adding the component to changing the selected language.

---

## Step 1 — Add the component

1. Add a **GameObject** to your first scene (e.g., name it `Project`).
2. Attach the **Project** component (`ProjectComponent`) to it.
3. The component builds its `Project` instance lazily on first access, and in `Awake` at the latest.

---

## Step 2 — Configure the component

In the Inspector:

- **File Handling Type** — select the format used to store the project and user files: **Plain Json** (`.json`) for plain, human-readable files, or **Compressed Json** (`.jsonz`) for GZip-compressed files. `None` disables file handling (an error is logged when the `Project` is built).

---

## Step 3 — Provide the project definition

Ship the read-only project definition with your build under `StreamingAssets/Project/project.<ext>`, where `<ext>` matches the selected **File Handling Type** (`json` or `jsonz`). For the `PlainJson` format, the file looks like:

```json
{
    "Name": "My Game",
    "Version": "1.0.0",
    "DefaultLanguage": "English",
    "IncludedLanguages": [ "English", "Spanish" ],
    "MinimumLogLevel": "Information"
}
```

The matching `UserData` file under `persistentDataPath/Project/user.<ext>` is created automatically on first run, so you do not need to ship it.

---

## Step 4 — Initialize and use in code

Call `InitializeAsync` once to load the project definition and the user preferences. A good place to initialize is a loading screen or a bootstrap MonoBehaviour:

```csharp
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Components.Project.Runtime;

public class GameBootstrap : MonoBehaviour {
    [SerializeField]
    private ProjectComponent projectComponent;

    private async void Start() {
        Project project = projectComponent.Project;
        await project.InitializeAsync();

        Debug.Log($"Project: {project.ProjectData.Name} v{project.ProjectData.Version}");
        Debug.Log($"Selected language: {project.UserData.SelectedLanguage}");
    }
}
```

On first run, the user file is created with `SelectedLanguage` defaulting to the project's `DefaultLanguage`.

---

## Step 5 — Change the selected language

To change and persist the player's language, call `TryChangeLanguageAsync`:

```csharp
using UnityEngine;
using WealksPlayground.Components.Localizer.Runtime.Enums;

bool changed = await project.TryChangeLanguageAsync(LanguageType.Spanish);
if (changed)
    Debug.Log($"Language changed to {project.UserData.SelectedLanguage}.");
else
    Debug.LogWarning("Language change could not be persisted.");
```

The new language is written to the user file; if the write fails, the in-memory selection is rolled back to its previous value and `false` is returned.

---

## Notes

- The project definition is read from `StreamingAssets/Project/project.<ext>` and is never written back.
- The user preferences are read from and written to `persistentDataPath/Project/user.<ext>`, which is writable at runtime on every platform (unlike `StreamingAssets`).
- The file extension matches the selected **File Handling Type** (`.json` for **Plain Json**, `.jsonz` for **Compressed Json**).
- The project definition is read with regular file I/O, so the module does not support Android and WebGL, where `StreamingAssets` is not a regular folder.
- The module depends on the **Localizer** (`LanguageType`), **Logger** (`LogLevelType`), **FileHandling**, and **SerializeHandling** modules; make sure they are present in the project.
- `Project` is intended to be called from the Unity main thread only.
