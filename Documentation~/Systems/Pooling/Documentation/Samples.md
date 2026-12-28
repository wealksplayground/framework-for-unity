# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Systems/Pooling/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Systems/Pooling/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`PoolingOverview` takes and returns objects of two types, since each type has its own pool. The floor shows which ones are in use and which ones wait in the pool. It also shows the maximum size and that the pool discards the objects that were destroyed.

---

## Demo

A shooting range. `Cannon` only creates a `Projectile` when the pool has none, and gets each one back when it raises `Finished`. The HUD shows how many it has created. Hold the space bar to fire and aim with A and D.
