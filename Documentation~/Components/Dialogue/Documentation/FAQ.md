# FAQ

---

## Where do dialogue files come from?

You write them, by hand or from your own tool, following the [File Format](FileFormat.md). Each dialogue is a self-contained JSON file that bundles the graph plus every actor, event and function it references, its conditional branches, and the port relations. The Dialogue module only reads those files — it does not include a graph editor.

---

## What is the difference between the `.json` and `.jsonz` formats?

Both store the same data; the difference is only how the file is written on disk, controlled by the `File Handling Type` on the component:

- **Readable JSON (`.json`)** — plain, human-readable UTF-8 JSON. Easy to inspect and diff. Select `PlainJson`.
- **Compressed JSON (`.jsonz`)** — the same JSON content compressed with GZip. Smaller on disk; decompressed to UTF-8 in memory when loading. Select `CompressedJson`.

The file extension must match the selected format. You pass the dialogue **name** without extension; the module reads it from the fixed `StreamingAssets/Dialogues` root and the handler appends the right extension.

---

## Does the module translate the dialogue text?

No. An imported `DialogueBase` carries only the localization keys (`Section`/`Label`) for localized nodes, or the raw `FreeText` for free-text nodes, plus the actor's `Name`. Resolving the keys to on-screen text is the game's responsibility — for example through the **Localizer** module. This keeps the Dialogue module focused on graph traversal and lets you localize however you like.

---

## How are events and functions connected to my game?

Through the `DialogueRegistry` on the `DialogueComponent`. The dialogue only knows their **names**; you bind each name to a callback:

- `RegisterEvent(name, callback)` — the callback runs a side effect when the dialogue raises the event (on enter, on exit, or on choice selection).
- `RegisterFunction<T>(name, function)` — the function returns a typed value (`bool`, `int`, `string`, or `float`) the dialogue uses to evaluate its branches.

Both receive a `DialogueArguments` bag; read parameters with `arguments.Get<T>("paramName")`. If a name is not registered, the call logs an error and the dialogue degrades gracefully instead of crashing.

---

## When are branch conditions evaluated?

Every time the branch is reached. The data subgraph (literals, functions, comparators, logic operators) is compiled into delegates once when the dialogue loads, but those delegates read their inputs **live** on each evaluation. So a function is re-queried through the registry, and its arguments re-read, every time a bool or conditional branch is traversed — the routing always reflects the current game state.

---

## What happens when a conditional branch value matches no case?

It routes to the branch's **default output**. The conditional branch node has a default output plus its user-defined cases; the `SwitchBranch` resolves to the case matching the evaluated integer, or to the default entry when none matches. If there is no default link either, the branch resolves to `null`, which ends the chain.

---

## How do subdialogues work? Do they return?

A subdialogue is a **jump-and-end**: when the traversal reaches it, the current dialogue ends (`OnDialogueEnd`) and the target dialogue starts fresh in its place, with **no return**. The target is loaded on demand the first time the jump is entered, resolved by the `TargetDialogueName` of its node, read by name from the fixed `StreamingAssets/Dialogues` root, using the same registry and file format. Keep every dialogue under that root so the by-name lookup succeeds.

---

## Why does loading take a dialogue name instead of a path?

Dialogues are read from a **fixed root** — `StreamingAssets/Dialogues` — resolved inside `DialogueStore` (the same pattern the Localizer uses for `StreamingAssets/Localizations`). You pass only the dialogue **name** without extension; the module builds the path and the shared **FileHandling** handler appends the extension that matches the selected format (`.json` or `.jsonz`). This keeps call sites free of path building and lets the same code load either format just by switching the `File Handling Type`.

---

## Can a dialogue graph contain loops?

Yes. The builder memoizes each node by id and wraps forward links in lazy entries, so a line that returns to an earlier one resolves to the same instance instead of rebuilding it forever. Construction never recurses into an unfinished node, so cyclic graphs load safely.

---

## Is the module thread-safe?

No. The `Dialogue` traversal and the runtime graph are designed to be used from the Unity main thread. Loading performs async file I/O, but the result is consumed back on the main thread via `await`. Do not drive a `Dialogue` from background threads.

---

## What does `LoadDialogueAsync` return when something goes wrong?

`null`, with a `LogError` describing the cause: an empty name, a missing registry, an unresolved file handler (`None`/invalid format), a missing/empty/undeserializable file, a document with no dialogue or without nodes, or a dialogue with no starting node. It is also `null`, without an error, when the starting node is not connected to anything. Always check for `null` before calling `StartDialogue`.
