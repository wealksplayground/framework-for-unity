# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Systems/EasyPersistentSystem/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Systems/EasyPersistentSystem/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`EasyPersistentSystemOverview` calls every operation with a container that has two keys: the coins and the position of a crate. Change them, save them and load them again. `Compact` removes from the file the values that are no longer valid.

---

## Demo

A level with a save point. `SaveManager` saves the position of the player and the collected stars in `SavedGame` when they step on it, and loads them when the level restarts. Collect the stars with WASD.

---

## Saved files

The containers are `Overview.eps` and `Demo.eps`, in `Samples/EasyPersistentSystem/` inside `Application.persistentDataPath`. **Delete the save** calls `DeleteContainerAsync`, as a game would do. **Delete the sample files** also removes the folders if they are empty.
