# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Architecture/Possession/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Architecture/Possession/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`PossessionOverview` possesses one of several vehicles, releases the current one and shows that `Possess(null)` returns `false`. Each `VehiclePawn` notifies when it is possessed and released, and only the possessed one moves with WASD.

---

## Demo

A character that gets in and out of a car. `PlayerComponent` reads the input once and sends it to the possessed pawn through `IMovablePawn`, without knowing whether it is `WalkerPawn` or `CarPawn`. Move with WASD and press E next to the car.
