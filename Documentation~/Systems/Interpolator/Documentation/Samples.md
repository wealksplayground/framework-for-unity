# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Systems/Interpolator/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Systems/Interpolator/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`InterpolatorOverview` plays every interpolation of the module: a row for each method (`Lerp`, rotations, `MoveTowards` and `SmoothDamp`) with an object for each type. The buttons pause, resume and remove them, change the curve, `ClampCurveResult` and the time that they receive.

---

## Demo

A treasure chest. `TreasureChest` interpolates the angle of the lid with a bounce, the position of the gem and the intensity of the light, each one with its own key. Click the chest.
