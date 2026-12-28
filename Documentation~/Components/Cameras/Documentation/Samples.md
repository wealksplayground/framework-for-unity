# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/Cameras/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/Cameras/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`CamerasOverview` follows the same target with `FirstPersonCamera`, `ShoulderCamera`, `ThirdPersonCamera` and `TopDownCamera`, which share one `Camera`. The buttons change the target, the orientation, the shoulder, the focus offset and the arm and angles of the top-down camera. The active camera has the red button, and the options that it does not have are disabled. Move with WASD, look around with the right button and get close to a wall to see the collision.

---

## Demo

A maze with a treasure. `Explorer` walks where the `ThirdPersonCamera` looks, and the camera gets closer when a wall is in the way. Walk with WASD and look around with the right button.
