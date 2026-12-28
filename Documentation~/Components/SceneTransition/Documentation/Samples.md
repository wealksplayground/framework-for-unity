# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Components/SceneTransition/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Components/SceneTransition/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

Unity can only load the scenes of the Scene List. Add the ones in `Overview/Scenes` and `Demo/Scenes` from **File > Build Profiles**; until then, the samples show a notice.

---

## Overview

`SceneTransitionOverview` loads two rooms without a transition, with `FadeOverlay` and with `SlideOverlay`, loads and unloads an additive scene, and tries to load one that does not exist. The messages show the event that each step raises.

---

## Demo

A house with a street and an interior. `Door` goes to the other scene and `DoorFade` covers the change: it goes to the next scene with `DontDestroyOnLoad` and disappears when the scene is visible. Click the door.
