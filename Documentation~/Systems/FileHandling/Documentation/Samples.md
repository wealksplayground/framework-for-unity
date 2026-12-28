# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Systems/FileHandling/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Systems/FileHandling/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`FileHandlingOverview` creates, writes, appends, reads, lists and deletes three files with `PlainJson` and `CompressedJson`. The desk shows the files that exist and the state shows their size.

---

## Demo

A travel journal. `Journal` saves each day in a file, and the pages are still there the next time.

---

## Saved files

The Overview writes in `Samples/FileHandling/` and the Demo in `Samples/Journal/`, inside `Application.persistentDataPath`. **Delete the sample files** deletes the folder of the scene.
