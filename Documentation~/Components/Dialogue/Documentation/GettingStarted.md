# Getting Started

This guide walks you through using the Dialogue module from scratch: creating a dialogue file, placing it in the project, configuring the component, and driving a conversation at runtime.

---

## Step 1 — Create the dialogue files

1. Write each dialogue as a self-contained file named after the dialogue (for example `Intro.json`), with its graph, the actors/events/functions it references, its conditional branches and the port relations. [File Format](FileFormat.md) describes it node by node, and the [samples](Samples.md) include four files to start from.
2. Choose the format that matches the component's **File Handling Type**:
   - **Readable JSON** → `.json` (select `PlainJson` in Unity).
   - **Compressed JSON** → `.jsonz` (select `CompressedJson` in Unity).

> Subdialogues are resolved by name. The node holds the target dialogue's **name**, and the runtime loads `{TargetDialogueName}.{json|jsonz}` from the same fixed Dialogues root — so keep every dialogue that references another under that root.

---

## Step 2 — Place the dialogue files

Copy the files into the fixed root the module reads from, `Assets/StreamingAssets/Dialogues/`:

```
Assets/
└── StreamingAssets/
    └── Dialogues/
        ├── Intro.json
        ├── Shopkeeper.json
        └── Ending.json
```

- The file **extension must match** the selected `File Handling Type` (`.json` or `.jsonz`).
- All dialogues live in this single root; a subdialogue jump loads its target by name from the same root.
- You pass only the dialogue **name** (without extension) when loading; the module resolves the root and the handler appends the extension.

---

## Step 3 — Configure the component

1. Add a GameObject to your scene and attach the **Dialogue** component (`Wealk's Playground/Components/Dialogue`).
2. In the Inspector, set **File Handling Type** to the format your files use: **Plain Json** (`.json`) or **Compressed Json** (`.jsonz`).
3. Bind your events and functions. Either override `RegisterBindings` in a derived component, or register them from any script through the exposed `Registry`.

```csharp
using WealksPlayground.Components.Dialogue.Runtime;
using UnityEngine;

public class GameDialogue : DialogueComponent {
    [SerializeField]
    private Inventory inventory;

    protected override void RegisterBindings() {
        // Events run side effects.
        Registry.RegisterEvent("PlaySound", arguments => AudioManager.Play(arguments.Get<string>("clip")));

        // Functions return a typed value the dialogue uses to evaluate its branches.
        Registry.RegisterFunction<bool>("HasKey", arguments => inventory.HasKey());
        Registry.RegisterFunction<int>("Gold", arguments => inventory.Gold);
    }
}
```

---

## Step 4 — Load and drive a dialogue

Load the root node, then walk the conversation with a `Dialogue` instance:

```csharp
using UnityEngine;
using WealksPlayground.Components.Dialogue.Runtime;
using WealksPlayground.Components.Dialogue.Runtime.Conversation;

public class DialoguePlayer : MonoBehaviour {
    [SerializeField]
    private GameDialogue dialogueComponent;

    private readonly Dialogue dialogue = new Dialogue();

    private void Awake() {
        dialogue.OnDialogueStart += Render;
        dialogue.OnDialogue += Render;
        dialogue.OnDialogueEnd += Close;
    }

    public async void Play(string dialogueName) {
        // Pass just the name; the module reads it from StreamingAssets/Dialogues.
        var root = await dialogueComponent.LoadDialogueAsync(dialogueName);
        if (root != null) dialogue.StartDialogue(root);
    }

    // Advance a simple line.
    public void Next() => dialogue.Continue();

    // Select an option on a choice line.
    public void Choose(Choice choice) => dialogue.Continue(choice);

    private void Render(DialogueBase current) {
        // Resolve current.Section/current.Label with your localization, or use current.FreeText.
        // If current is a DialogueChoice, read current.Choices to show the options.
    }

    private void Close() { /* hide the dialogue UI */ }
}
```

### Rendering a line

- Read `current.Actor?.Name` for the speaker and `current.Mood` for the delivery.
- For **localized** nodes, resolve `current.Section` + `current.Label` through your localization (e.g. the Localizer module). For **free-text** nodes, use `current.FreeText` directly.
- If `current is DialogueChoice choice`, show `choice.Choices` and call `Continue(selected)` with the chosen option. Otherwise show a continue prompt that calls `Continue()`.

---

## Step 5 — Conditions, events and subdialogues

- **Branches** are evaluated live. A bool branch picks its `true`/`false` path from a registered function (or a comparison of literals/functions); a conditional branch routes by an integer value, falling back to its default output when no case matches. The condition runs **each time** the branch is reached, so it reflects the current game state.
- **Events** fire automatically on enter, on exit, and on choice selection, calling the callbacks you registered. Their arguments come from the connected data or from the literal values authored in the graph.
- **Subdialogues** jump into another dialogue and end the current one with no return. The target file loads on demand the first time the jump is entered.

---

## Notes

- Dialogues are passed **by name without extension**; the module reads them from the fixed `StreamingAssets/Dialogues` root and the file handler appends `.json` or `.jsonz` based on the selected format.
- `LoadDialogueAsync` returns `null` on any failure (missing file, bad format, empty document) and logs the reason — handle the `null` before calling `StartDialogue`.
- One `Dialogue` instance drives one conversation at a time. Start a new conversation by calling `StartDialogue` again (a subdialogue jump does this for you).
- Keep every dialogue under the `StreamingAssets/Dialogues` root so subdialogue-by-name resolution works.
- The files are read with regular file I/O, so the module does not support Android and WebGL, where `StreamingAssets` is not a regular folder.
