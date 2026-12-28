# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Architecture/SignalHub/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Architecture/SignalHub/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`SignalHubOverview` registers, subscribes, notifies and unsubscribes with two signals: a normal one and one that also notifies the new subscribers at once. Each `SignalLamp` flashes when a signal reaches it.

---

## Demo

An alarm. `AlarmLever` notifies the signals of `AlarmSignals`, and the gate, the beacons, the turret and the HUD react on their own because they derive from `AlarmListener`. The lever does not have a reference to any of them. Click the lever.
