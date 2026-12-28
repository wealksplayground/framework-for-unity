# Samples

Each module of the framework has two scenes in `Samples/<Area>/<Module>/`:

- **Overview** shows everything that the module can do, with a button for each operation.
- **Demo** solves a real case with only the part of the module that it needs.

The `Samples.md` of each module, in `Documentation/<Area>/<Module>/Documentation/`, explains its two scenes.

---

## Requirements

| Requirement | What for |
|---|---|
| Universal Render Pipeline | The materials of the models |
| Input System | The controls. Without the package, the samples assembly is not compiled |
| TextMeshPro essential resources | The texts. Import them from **Window > TextMeshPro > Import TMP Essential Resources** |

The samples of SceneTransition also need their scenes in the Scene List (**File > Build Profiles**).

Where the samples are depends on how you installed the framework:

- **From the Package Manager:** select the framework in **Window > Package Management > Package Manager**, open its **Samples** tab and select **Import**. Unity copies them to `Assets/Samples`.
- **From the `.unitypackage`:** they are already in `Assets/Wealk's Playground/Framework/Samples`.

---

## Files that the samples create

Everything that the samples write can be deleted from the scenes themselves:

| Samples | Where they write | How the files are deleted |
|---|---|---|
| Dialogue, Localizer and Project (data) | `Assets/StreamingAssets/` | On their own, when the scene closes |
| EasyPersistentSystem and FileHandling | `Samples/`, inside `Application.persistentDataPath` | **Delete the sample files** |
| Logger | `Logger/`, inside `Application.persistentDataPath` | **Delete the sample files** |
| Project (choices of the user) | `Project/user.json`, inside `Application.persistentDataPath` | **Delete the sample files** |

- The files of `StreamingAssets` that already existed are never overwritten or deleted.
- The button is in both scenes of each module, because their files have to be there the next time that you play. It deletes what that scene wrote and the folders that end up empty. If you keep playing, the scene can write them again.
- Logger uses the same folder as your game, so the samples mark their sessions with their first message and only delete those.
- Project uses the same file as your game. If the game already uses the module, the sample changes its saved language and the button deletes it.

---

## Shared assets

`Samples/Environment/` has the models, the materials and the interface that the scenes use. Each asset is there only once, and the scenes reference it from there:

```
Samples/Environment/
├── Materials/
├── Meshes/
├── Prefabs/
└── UI/
    ├── Fonts/
    ├── Prefabs/
    └── Sprites/
```

The fonts are Bebas Neue and DM Sans, with the SIL Open Font License that is next to them.

The samples do not reference anything outside the framework, and the framework does not use them. You can delete the folder when you do not need it.
