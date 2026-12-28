# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/Logger/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/Logger/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`LoggerOverview` writes messages of the six levels, changes the minimum level, saves the pending messages, and reads and deletes the saved sessions. Each stack grows with the registered messages of its level, so the ones below the minimum do not add anything.

---

## Demo

A generator that overheats. `OverheatingGenerator` writes down what happens to it with the level that corresponds to each thing, and `LogViewer` reads the log of any session inside the game, also the ones of other days.

---

## Saved files

The sessions are written in the `Logger/` folder of `Application.persistentDataPath`, the same one that your game uses. **Delete the sample files** calls `DeleteSessionAsync` only for the ones that begin with the message that `SavedFiles` writes, and then removes the folder if it is empty. Each scene deletes its own: the Overview uses `PlainJson` and the Demo `CompressedJson`.
