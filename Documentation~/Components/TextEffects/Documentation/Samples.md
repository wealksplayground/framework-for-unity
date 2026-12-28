# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/TextEffects/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/TextEffects/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

Both use the library in `Samples/Components/TextEffects/Effects/`, which has one asset for each effect.

---

## Overview

`TextEffectsOverview` plays the same text in the interface and in the scene. The buttons choose between eight texts that use all the effects, presets, `<pause>` and `<speed>`, and the panel below shows the source of each one. The other buttons call `Show`, `Hide`, `Skip`, `Pause` and `Resume`, and change `PlaybackSpeed` and `ReducedMotion`.

---

## Demo

Chests with an item. `LootBanner` announces it with a text that enters, moves and leaves on its own, and the rarer the item, the more its text stands out. The code only assigns the text and calls `Show`. Click the chests.
