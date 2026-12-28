# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Architecture/Blackboard/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Architecture/Blackboard/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`BlackboardOverview` calls every operation of the blackboard with three keys of different types: an `int`, a `string` and a `Vector3`. Each object on the floor shows only the value of its own key, and the messages show what each `TryAdd`, `TrySet`, `TryGet` and `TryRemove` returns.

---

## Demo

A security room. `SecurityCamera` writes the last known position of the intruder and removes it some time after losing them; `GuardDrone` and `AlertDisplay` read it. They only share the key in `AlertKeys`, so a new device can be added without changing the others. Move the intruder with WASD.
