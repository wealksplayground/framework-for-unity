# Changelog

All notable changes to the **Dialogue** module will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `DialogueStore` (static) — `LoadDialogue(string dialogueName, DialogueRegistry registry, FileHandlingType fileHandlingType = PlainJson)` loads a dialogue by name from the fixed `StreamingAssets/Dialogues` root (resolved internally, mirroring the Localizer's `StreamingAssets/Localizations`), resolving the `FileHandler` from the selected format and deserializing the document with a `JsonSerializeHandler`. Returns `null` (with a `LogError`) on any failure.
- `DialogueComponent` MonoBehaviour — owns a `DialogueRegistry`, binds the game's events and functions in `Awake` through the overridable `RegisterBindings`, exposes the `Registry`, and loads dialogues with `LoadDialogueAsync(string)` using the Inspector's `File Handling Type`. Registered under `Wealk's Playground/Components/Dialogue`.
- `DialogueRegistry` — binds exported event/function names to game callbacks: `RegisterEvent`, `RegisterFunction<T>`, `ProcessEvent`, and `ProcessFunction<T>` (Try-pattern, logging a `LogError` for a missing binding instead of throwing).
- `DialogueArguments` — typed, name-keyed argument container with `Set`, `Get<T>` and `TryGet<T>` for reading event/function parameters.
- `Dialogue` — traversal state machine over the graph: `StartDialogue`, `Continue`, `Continue(Choice)`, `EndDialogue`, and the `OnDialogueStart` / `OnDialogue` / `OnDialogueEnd` events. Handles subdialogue jumps automatically.
- Conversation graph: `DialogueBase` (abstract, carrying actor, mood, section/label or free text, and on-enter/on-exit events), `DialogueSimple`, `DialogueChoice`, `DialogueSubdialogue` (deferred jump-and-end), and `Choice`.
- Branching: `Branch<T>`, `BoolBranch<T>`, and `SwitchBranch<T>` (with a default case mirroring the conditional branch node's default output), plus `ConditionalEntry<T>` with fixed, lazy-producer and branch-routed resolution to break construction cycles.
- `Mood` enum: `None`, `Neutral`, `Happy`, `Sad`, `Angry`, `Surprised`, `Confused`, `Fearful` — mirroring the exporter's mood values.
- Import model (`POCOs/Import/`) — Newtonsoft-deserializable DTOs (`DialogueDocument`, `Actor`, `Event`, `Function`, `Parameter`, `Branch`, `Dialogue`, `Node`, `NodeContent`, `Port`, `ParameterValue`, `Relation`) and their enums (`NodeType`, `PortKind`, `PortDirectionType`, `ImportMoodType`, `FunctionReturnType`, `ParameterType`), mirroring the exporter's PascalCase names and string enum values, kept independent from the runtime POCOs.
- Graph building (`Building/`) — `DialogueDocumentIndex` flattens the document into node/port/relation/entity lookups; `DataEvaluator` compiles the data subgraph (literals, functions, comparators, logic operators) into delegates memoized per data output port that evaluate live; `DialogueGraphBuilder` walks the indexed document into the `DialogueBase` graph, memoizing nodes for cycles and resolving bool/conditional branches and subdialogue jumps.
- File access and serialization delegated to the shared **FileHandling** and **SerializeHandling** systems; the format is chosen through the public `FileHandlingType` enum (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`).
- Subdialogue support — a subdialogue is loaded lazily by the `TargetDialogueName` the exporter writes, read by name from the fixed `StreamingAssets/Dialogues` root, using the captured registry and file format.
