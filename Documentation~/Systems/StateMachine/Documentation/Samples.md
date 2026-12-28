# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Systems/StateMachine/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Systems/StateMachine/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`StateMachineOverview` controls a drone with a machine for its power and another one, nested in it, for its flight. It shows the transitions with a condition, the ones that start from any state with their priority, and the reset.

---

## Demo

A warehouse. `ForkliftWorker` stores the crates on its own, and each step of its work is a state: `Waiting`, `Fetching`, `Loading`, `Delivering` and `Unloading`. Order crates with the button.
