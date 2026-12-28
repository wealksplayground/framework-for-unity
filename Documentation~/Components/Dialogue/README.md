# Dialogue

A runtime dialogue module for Unity that turns a dialogue graph described in a file into a traversable conversation. Each file is a self-contained JSON (`.json`) or GZip-compressed JSON (`.jsonz`) that bundles the dialogue graph plus every entity it references (actors, events, functions) and its port relations, so a dialogue loads with everything it needs. Events and functions are bound to game code through a registry; subdialogues load their sibling files on demand.

## Features

- **Documented file format** — write the graph by hand or from your own tool, with nodes, ports, relations, conditional branches and embedded entities.
- **Selectable file format** — choose readable JSON (`.json`) or compressed GZip JSON (`.jsonz`) per build via the `FileHandlingType` enum, shared with the rest of the Framework.
- **Graph traversal** — walk the conversation with a small state machine: simple lines, choice lines, and jumps, with `OnDialogueStart`, `OnDialogue` and `OnDialogueEnd` events.
- **Event and function binding** — register game-side callbacks on a `DialogueRegistry`: events run side effects, functions return typed values the dialogue uses to decide its branches.
- **Full condition evaluation** — booleans, integers, floats and strings flow through literals, functions, comparators and logic operators, evaluated live every time a branch is reached.
- **Conditional routing** — bool branches pick a `true`/`false` destination; conditional branches route by an integer value with a default fallback.
- **Lazy subdialogues** — a subdialogue jumps into another dialogue and ends the current one, loading the target's sibling file by name only when it is entered.
- **Async I/O** — all file operations are non-blocking, keeping the main thread free.
- **Safe failures** — a missing binding, an unknown argument, or a broken file logs an error and degrades gracefully instead of throwing.

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 or newer |
| Newtonsoft.Json (com.unity.nuget.newtonsoft-json) | 3.2.1 or newer |

## Installation

1. Install the framework as [its README](../../../README.md#installation) explains. It contains every module.
2. **Newtonsoft.Json** is a dependency of the framework, so Unity installs it with it.
3. Place your dialogue files in `Assets/StreamingAssets/Dialogues/` — the fixed root the module reads from (see [Getting Started](Documentation/GettingStarted.md)).

## Quick Start

```csharp
// 1. Add a DialogueComponent to a GameObject and select its File Handling Type in the Inspector.
//    Bind your events and functions by overriding RegisterBindings (or via the Registry property).

// 2. Load a dialogue by name (no path, no extension) from StreamingAssets/Dialogues:
DialogueBase root = await dialogueComponent.LoadDialogueAsync("Intro");

// 3. Drive the conversation:
var dialogue = new Dialogue();
dialogue.OnDialogueStart += current => RenderLine(current); // the first line
dialogue.OnDialogue += current => RenderLine(current);      // the next ones
dialogue.OnDialogueEnd += () => CloseDialogueUI();
dialogue.StartDialogue(root);

// 4. Advance a simple line, or pick a choice:
dialogue.Continue();
dialogue.Continue(selectedChoice);
```

## Documentation

- [Getting Started](Documentation/GettingStarted.md) — dialogue files, folder layout, Inspector setup, and usage examples.
- [File Format](Documentation/FileFormat.md) — structure of the dialogue files, node by node.
- [API Reference](Documentation/API.md) — full public API documentation.
- [Architecture](Documentation/Architecture.md) — design overview, class diagram, and the load/traversal flow.
- [FAQ](Documentation/FAQ.md) — common questions and answers.
- [Samples](Documentation/Samples.md) — what the module's samples contain.

## License

[MIT](LICENSE.md)
