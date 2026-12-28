# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/CharacterControllers/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/CharacterControllers/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Controls

| Action | Keyboard and mouse | Gamepad |
|---|---|---|
| Move | WASD | Left stick or d-pad |
| Look around | Mouse, with the right button held | Right stick |
| Run | Left Shift | Right trigger |
| Crouch | Left Ctrl or C | Left trigger |
| Jump. Hold it to go higher | Space | Right shoulder |

They are in `Input/IA_Character.inputactions`.

---

## The four characters

They are in `Prefabs/`, and each one brings its camera, which is only active while someone controls it. `CharacterBase` has what they share: the input, the speeds, the crouch, the jump and the optional animations. Each character adds its camera and where its body looks.

| Prefab | Script | Camera | The body looks |
|---|---|---|---|
| `FirstPersonCharacter` | `FirstPersonController` | `FirstPersonCamera` | Where the camera looks |
| `ShoulderCharacter` | `ShoulderController` | `ShoulderCamera` | Where the camera looks |
| `ThirdPersonCharacter` | `ThirdPersonController` | `ThirdPersonCamera` | Where it walks |
| `TopDownCharacter` | `TopDownController` | `TopDownCamera` | Where it walks |

They are pawns of the [Possession](../../../Architecture/Possession/README.md) module: they stand still until a controller possesses them. `PlayerController` possesses its character when the scene starts.

To use your own model, replace the content of `Body`. If it has an `Animator`, assign it to the character and give its controller these parameters:

| Parameter | Type | Value |
|---|---|---|
| `Speed` | Float | From `0` to `0.66` between idle and walking, and up to `1` when running. While crouched, from `0` to `1` |
| `IsCrouching` | Bool | The crouch is held |
| `IsInAir` | Bool | There is no ground near the feet |
| `Jump` | Trigger | A jump starts |

A model with animations does not need to get shorter to crouch: set **Crouched Body Scale** to `1`, and put **Camera Target** under its head.

---

## Overview

`CharacterControllersOverview` possesses one of the four characters at a time, and the active one has the red button. The other buttons hold the inputs without a device: run, crouch, and a short and a long jump. The scene has steps under and over the step height, a slope that can be climbed and another one that is too steep, a passage that can only be crossed crouched, and two blocks for each jump.

---

## Demo

A maze with a treasure, with the third person character. A low wall has to be jumped, an opening has to be crossed crouched, and the treasure is at the top of some stairs.
