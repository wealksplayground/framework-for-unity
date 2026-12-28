# Wealk's Playground Framework for Unity

The framework that Wealk's Playground uses to make its own games in Unity: 24 modules for what almost every game needs, from cameras and characters to dialogue, translations, saved games and timers.

Each module does one thing, and you use only the ones that you need. Some are components that you configure in the Inspector, and others are plain C# classes that you use from your code. It is meant for people who already program in Unity.

It is free and open source.

<!-- Only in the repository -->
![Wealk's Playground Framework for Unity](Documentation~/Images/Cover.png)
<!-- End of only in the repository -->

---

## Requirements

| Requirement | Version | Notes |
|---|---|---|
| Unity | 6000.3 or later | Tested in the Windows editor with 6000.3 and 6000.7 |
| `com.unity.ugui` | 2.0.0 or later | It includes TextMesh Pro. Unity installs it with the framework |
| `com.unity.nuget.newtonsoft-json` | 3.2.1 or later | Unity installs it with the framework |

- The framework works with any render pipeline. The samples need a few more things: see [Samples](#samples).
- Dialogue, Localizer and Project read their files from `StreamingAssets` with regular file access, so they do not work on Android and WebGL.

---

## Installation

Choose one of these two ways. With both, the framework would be in the project twice.

### From the Package Manager

Unity downloads the framework from this repository and keeps it apart from your assets. Your computer needs [Git](https://git-scm.com/downloads).

1. Open **Window > Package Management > Package Manager**.
2. Select **+ > Install package from git URL...**, paste this address and select **Install**:

   ```text
   https://github.com/wealksplayground/framework-for-unity.git
   ```

3. To get the samples, select **Wealk's Playground Framework** in the list, open its **Samples** tab and select **Import**. Unity copies them to `Assets/Samples`.

To stay on one version, add its tag to the address: `https://github.com/wealksplayground/framework-for-unity.git#v1.0.0`.

### From a .unitypackage

The framework and its samples are copied to your `Assets` folder, where you can change them.

1. Download [WealksPlaygroundFramework.unitypackage](https://github.com/wealksplayground/framework-for-unity/releases/latest/download/WealksPlaygroundFramework.unitypackage).
2. In your project, select **Assets > Import Package > Custom Package...** (**Assets > Import Asset Package...** in the newest versions of Unity) and choose the file.
3. If Unity says that the package has dependencies, select **Install/Upgrade**. Then select **Import**.

Everything goes to `Assets/Wealk's Playground/Framework`.

---

## Quick Start

A cube that floats and disappears after three seconds. It uses a module of each kind.

### 1. A component

1. Create a cube with **GameObject > 3D Object > Cube**.
2. Add **Wealk's Playground > Transformations > Oscillating > SinusoidalPosition** to it.
3. Set **Speed** to `90`, **Offset** to `0.5` and **Direction** to `(0, 1, 0)`.

Press Play: the cube goes up and down.

### 2. A plain C# class

Create this script and add it to the cube:

```csharp
using UnityEngine;
using WealksPlayground.Systems.Scheduler.Runtime;

public class HideLater : MonoBehaviour {
    [SerializeField] private float seconds = 3f;

    private Scheduler scheduler;

    private void Awake() {
        scheduler = new Scheduler();
        scheduler.TryAddTask("hide", seconds, () => gameObject.SetActive(false));
    }

    private void Update() {
        scheduler.Update(Time.deltaTime);
    }
}
```

Press Play again: the cube disappears after three seconds.

If your code has its own assembly definitions, add a reference to `WealksPlayground.Framework.Runtime`.

For something bigger, the [CharacterControllers](Documentation~/Components/CharacterControllers/README.md#quick-start) module creates a character that you can play in three steps.

---

## Modules

### Architecture

How the parts of the game find each other and talk without direct references.

| Module | What it does |
|---|---|
| [Blackboard](Documentation~/Architecture/Blackboard/README.md) | Shares values between scripts through typed keys |
| [Possession](Documentation~/Architecture/Possession/README.md) | Gives a controller the control of one pawn at a time, as Unreal does |
| [ServiceFactory](Documentation~/Architecture/ServiceFactory/README.md) | Registers services and finds them by their type |
| [SignalHub](Documentation~/Architecture/SignalHub/README.md) | Sends named signals, also to those who subscribe late |

### Components

Unity components that are configured in the Inspector.

| Module | What it does |
|---|---|
| [Cameras](Documentation~/Components/Cameras/README.md) | First person, third person, over the shoulder and top-down |
| [CharacterControllers](Documentation~/Components/CharacterControllers/README.md) | A base for characters that walk, jump, crouch and climb steps without a `Rigidbody`, with four complete characters in the samples |
| [Dialogue](Documentation~/Components/Dialogue/README.md) | Conversations with choices, conditions and events, read from files |
| [Flocking](Documentation~/Components/Flocking/README.md) | Groups of agents that move together, with or without a leader |
| [Localizer](Documentation~/Components/Localizer/README.md) | Translated texts, loaded by language and section |
| [Logger](Documentation~/Components/Logger/README.md) | A log file for each session, with levels |
| [Project](Documentation~/Components/Project/README.md) | The data of the game and the choices of the player |
| [SceneTransition](Documentation~/Components/SceneTransition/README.md) | Loads scenes behind the transition that you want |
| [TextEffects](Documentation~/Components/TextEffects/README.md) | Animates TextMesh Pro texts letter by letter, with tags in the text |
| [Transformations](Documentation~/Components/Transformations/README.md) | Moves, turns and scales objects: oscillate, follow, orbit, shake or follow a path |

### Systems

Plain C# classes that you use from your code.

| Module | What it does |
|---|---|
| [AnimatorObserver](Documentation~/Systems/AnimatorObserver/README.md) | Tells you when an animation state changes or starts another loop |
| [EasyPersistentSystem](Documentation~/Systems/EasyPersistentSystem/README.md) | Saves and loads data by key, without writing the whole file again |
| [FileHandling](Documentation~/Systems/FileHandling/README.md) | Reads and writes files, as plain or compressed JSON |
| [Interpolator](Documentation~/Systems/Interpolator/README.md) | Moves values from one to another over time, with curves and pause |
| [ObjectDetector](Documentation~/Systems/ObjectDetector/README.md) | Finds the objects around, in front of, or under the camera or the cursor |
| [ObjectInspector](Documentation~/Systems/ObjectInspector/README.md) | Brings an object to the camera to turn it, zoom it and move it |
| [Pooling](Documentation~/Systems/Pooling/README.md) | Keeps objects to use them again instead of creating new ones |
| [Scheduler](Documentation~/Systems/Scheduler/README.md) | Timers with a name, which can be paused |
| [SerializeHandling](Documentation~/Systems/SerializeHandling/README.md) | Turns objects into JSON and back |
| [StateMachine](Documentation~/Systems/StateMachine/README.md) | States, transitions with conditions, and machines inside machines |

The README of each module has its own quick start, and links to a guide, its full API, how it works inside and its frequent questions.

---

## Samples

Each module has two scenes in `Samples/<Area>/<Module>/`:

- **Overview** shows everything that the module can do, with a button for each operation.
- **Demo** solves a real case with only the part that it needs.

They need this in the project:

| Requirement | What for |
|---|---|
| Input System (`com.unity.inputsystem`) | The controls |
| Universal Render Pipeline | The materials of the models |
| TextMesh Pro essential resources | The texts. Import them from **Window > TextMeshPro > Import TMP Essential Resources** |

The [README of the samples](Samples~/README.md) explains the files that they create and how to delete them.

---

## License

| What | License |
|---|---|
| The code and the documentation | [MIT](LICENSE.md): use it, change it and share it, also in commercial games. You only have to keep the license notice: in a game, the credits or a text file are enough |
| The models and the interface images of the samples | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). They come from [Prototype Environment](https://github.com/wealksplayground/prototype-environment) and [Prototype UI](https://github.com/wealksplayground/prototype-ui), also by Wealk's Playground. If your game includes them, name the author: the text is in the notices |
| The fonts of the samples | SIL Open Font License 1.1 |

The notices are in [Third Party Notices](Third%20Party%20Notices.md).

Questions and bugs: [issues](https://github.com/wealksplayground/framework-for-unity/issues). Made by [Wealk's Playground](https://wealksplayground.com).

Wealk's Playground Framework is not sponsored by or affiliated with Unity Technologies, Epic Games, Inc. or their affiliates. Unity is a trademark or registered trademark of Unity Technologies or its affiliates in the U.S. and elsewhere. Unreal is a trademark or registered trademark of Epic Games, Inc. in the United States of America and elsewhere.
