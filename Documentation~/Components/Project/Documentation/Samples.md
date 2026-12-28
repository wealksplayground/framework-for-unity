# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/Project/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/Project/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

The scenes copy `Samples/Components/Project/Project/project.json` to `Assets/StreamingAssets/Project/` and delete the copy when they close. If the project already has a `project.json`, they show that one.

---

## Overview

`ProjectOverview` initializes the module and changes the language. One screen shows the data of the project, which never changes, and the other one the data of the user, which is saved.

---

## Demo

A title screen. `TitleScreen` takes the name, the version and the languages from `project.json`, so none of them is written in the scene. The chosen language is still there the next time.

---

## Saved files

The language is saved in `Project/user.json`, inside `Application.persistentDataPath`. The path is fixed, so a game that already uses the module shares the file with the samples. **Delete the sample files** deletes it.
