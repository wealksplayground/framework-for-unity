# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/Transformations/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/Transformations/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

A gallery with the 17 transformations, each one on its stand and with its name. Only the first family is there at the start; each button shows or hides the exhibits of its own family and is red while they are there. Showing a family starts its movements from the beginning. `TransformationsOverview` also shows the `Completed`, `PathCompleted` and `WaypointReached` events. The components that go towards a target show the three repeat modes.

---

## Demo

An obstacle course. The pendulum uses `SinusoidalRotation`; the saw, `Rotate` and `MoveToTargetTime`; the crusher, `MoveToTargetTime` with a curve; the drone, `FollowPathTime`; and the coins, `Rotate`. `Runner` only moves the player and reacts to the colliders they touch: the traps send them back to the start and the coins are collected. The player is a kinematic trigger, so each trap keeps the collider of its model. Cross with A and D.
