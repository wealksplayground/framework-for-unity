# Architecture

## Overview

The Dialogue module follows a layered design with a clear separation between the public Unity-facing API, the import model, the graph builder that turns that model into a runtime conversation, and the small state machine that traverses it. File I/O and serialization are delegated to the shared **FileHandling** and **SerializeHandling** systems, so the module owns only the dialogue-specific logic.

```
┌─────────────────────────────────────────┐
│          Scene / Game Code               │
│          (consumer)                      │
└───────────────┬─────────────────────────┘
                │ public API
┌───────────────▼─────────────────────────┐
│          DialogueComponent               │  MonoBehaviour (Runtime/)
│  - Owns the DialogueRegistry             │
│  - Binds events/functions                │
│  - LoadDialogueAsync                     │
└───────┬───────────────────────┬──────────┘
        │ uses                   │ owns
┌───────▼──────────┐   ┌─────────▼───────────────┐
│   DialogueStore  │   │     DialogueRegistry     │
│  (Runtime/)      │   │  event/function bindings │
│  load + build    │   └─────────────────────────┘
└───────┬──────────┘
        │ builds
┌───────▼─────────────────────────────────┐        ┌───────────────────────────┐
│   DialogueGraphBuilder + DataEvaluator   │        │          Dialogue          │
│   (Runtime/Building/)                     │ ────▶ │  (Runtime/) traversal state │
│   DialogueDocument → DialogueBase graph   │ root  │  StartDialogue / Continue   │
└───────┬──────────────────────────────────┘        └───────────────────────────┘
        │ reads through
┌───────▼──────────────┐   ┌───────────────────────────┐
│     FileHandler       │   │       SerializeHandler     │
│  (FileHandling system)│   │  (SerializeHandling system)│
└───────────────────────┘   └───────────────────────────┘
```

## Class Diagram

```mermaid
classDiagram
    class DialogueComponent {
        +DialogueRegistry Registry
        -FileHandlingType fileHandlingType
        -DialogueRegistry registry
        +LoadDialogueAsync(string) Task~DialogueBase~
        #RegisterBindings() void
    }

    class DialogueStore {
        <<static>>
        +LoadDialogue(string, DialogueRegistry, FileHandlingType) Task~DialogueBase~
    }

    class DialogueRegistry {
        +RegisterEvent(string, Action~DialogueArguments~) bool
        +RegisterFunction~T~(string, Func~DialogueArguments,T~) bool
        +ProcessEvent(string, DialogueArguments) bool
        +ProcessFunction~T~(string, DialogueArguments, out T) bool
    }

    class DialogueArguments {
        +Set(string, object) void
        +TryGet~T~(string, out T) bool
        +Get~T~(string) T
    }

    class Dialogue {
        +event Action~DialogueBase~ OnDialogueStart
        +event Action~DialogueBase~ OnDialogue
        +event Action OnDialogueEnd
        +StartDialogue(DialogueBase) void
        +Continue() void
        +Continue(Choice) void
        +EndDialogue() void
    }

    class DialogueBase {
        <<abstract>>
        +Actor Actor
        +Mood Mood
        +string Section
        +string Label
        +string FreeText
    }
    class DialogueSimple {
        +DialogueBase NextDialogue
    }
    class DialogueChoice {
        +Choice[] Choices
    }
    class DialogueSubdialogue {
        <<sealed>>
    }
    class DialogueBranchRoot {
        <<internal>>
    }
    class Choice {
        +string Section
        +string Label
        +string FreeText
        +DialogueBase NextDialogue
    }

    class ConditionalEntry~T~ {
        +T Value
    }
    class Branch~T~ {
        <<abstract>>
        +string Name
        +T Value
    }
    class BoolBranch~T~
    class SwitchBranch~T~

    class DialogueGraphBuilder {
        <<internal>>
        +Build() DialogueBase
    }
    class DataEvaluator {
        <<internal>>
        +BuildCondition(Node) Func~bool~
        +BuildSelector(Node) Func~int~
        +BuildArguments(IReadOnlyList~Parameter~, Node) DialogueArguments
    }
    class DialogueDocumentIndex {
        <<internal>>
    }
    class DialogueDocument {
        +List~Actor~ Actors
        +List~Event~ Events
        +List~Function~ Functions
        +List~Branch~ Branches
        +List~Dialogue~ Dialogues
        +List~Relation~ Relations
    }

    class FileHandler {
        <<abstract>>
        +ReadFileAsync(string) Task~string~
    }
    class SerializeHandler {
        <<abstract>>
        +TryDeserialize~T~(string, out T) bool
    }
    class FileHandlingType {
        <<enumeration>>
        None
        CompressedJson
        PlainJson
    }
    class Mood {
        <<enumeration>>
        None
        Neutral
        Happy
        Sad
        Angry
        Surprised
        Confused
        Fearful
    }

    DialogueComponent --> DialogueRegistry : owns
    DialogueComponent ..> DialogueStore : uses
    DialogueStore ..> DialogueGraphBuilder : builds with
    DialogueStore --> FileHandler : reads through
    DialogueStore --> SerializeHandler : deserializes with
    DialogueStore ..> DialogueDocument : parses
    DialogueGraphBuilder --> DialogueDocumentIndex : reads
    DialogueGraphBuilder --> DataEvaluator : owns
    DialogueGraphBuilder ..> DialogueBase : produces
    DataEvaluator ..> DialogueRegistry : queries functions
    DialogueDocumentIndex ..> DialogueDocument : indexes
    Dialogue --> DialogueBase : traverses
    DialogueBase <|-- DialogueSimple
    DialogueBase <|-- DialogueChoice
    DialogueBase <|-- DialogueSubdialogue
    DialogueBase <|-- DialogueBranchRoot
    DialogueChoice --> Choice : offers
    DialogueSimple --> ConditionalEntry~T~ : next
    Choice --> ConditionalEntry~T~ : next
    ConditionalEntry~T~ --> Branch~T~ : may route through
    Branch~T~ <|-- BoolBranch~T~
    Branch~T~ <|-- SwitchBranch~T~
    DialogueBase ..> Mood : uses
    DialogueStore ..> FileHandlingType : uses
```

## Class Responsibilities

| Class | Responsibility |
|---|---|
| `DialogueComponent` | Unity entry point. Owns the `DialogueRegistry`, binds the game's events and functions in `Awake`, and loads dialogues through `DialogueStore` using the Inspector's file format. |
| `DialogueStore` | Static loader. Resolves the `FileHandler`, reads and deserializes the document, and runs the `DialogueGraphBuilder` to produce the root `DialogueBase`. |
| `DialogueRegistry` | Binds the event/function names of the dialogue to game callbacks. Events run side effects; functions return a typed value the dialogue uses to evaluate branches. |
| `DialogueArguments` | Typed, name-keyed container of the values passed to an event or function. Read with `Get<T>` / `TryGet<T>`. |
| `Dialogue` | Traversal state machine over the `DialogueBase` graph. Exposes `StartDialogue`, `Continue`, `EndDialogue` and the `OnDialogueStart` / `OnDialogue` / `OnDialogueEnd` events. |
| `DialogueBase` | Abstract conversation node carrying the line's actor, mood and text keys, plus its on-enter / on-exit events. |
| `DialogueSimple` / `DialogueChoice` / `DialogueSubdialogue` | A line that continues to one next node; a line that offers choices; a jump that loads another dialogue and ends the current one. |
| `Choice` | A single selectable option with its section/label or free text, its next node, and its on-select events. |
| `Branch<T>` / `BoolBranch<T>` / `SwitchBranch<T>` | Runtime routing: a boolean picks a `true`/`false` entry; an integer selects a case entry with a default fallback. |
| `ConditionalEntry<T>` | A value that is fixed, produced lazily, or decided by a branch. The lazy producer breaks construction cycles in the graph. |
| `DialogueDocument` + import DTOs | Newtonsoft-deserializable mirror of the [file format](FileFormat.md) (nodes, ports, relations, entities). Independent from the runtime POCOs. |
| `DialogueDocumentIndex` | Flattens the document into lookups: nodes and ports by id, the relations in both directions, and the referenced entities by id. |
| `DataEvaluator` | Builds the runtime delegates for the data subgraph (literals, functions, comparators, logic). Delegates are memoized per output port but evaluate live. |
| `DialogueGraphBuilder` | Walks the indexed document into the `DialogueBase` graph, memoizing nodes for cycles and wrapping forward links in lazy entries. |
| `FileHandler` / `SerializeHandler` | Shared systems that perform the raw file read and the JSON deserialization; the module depends only on their public abstractions. |
| `FileHandlingType` | Value type from the FileHandling system. Selects the on-disk format (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`). |
| `Mood` | Emotional tone of a line. |

## Load Flow

```
caller
  │
  ├─ await DialogueStore.LoadDialogue("Intro", registry, PlainJson)
  │       │
  │       ├─ FileHandlerFactory.TryCreate(PlainJson) → FileHandler (or abort on None/invalid)
  │       │
  │       ├─ GetDialoguePath("Intro") → StreamingAssets/Dialogues/Intro   // fixed root
  │       │
  │       ├─ await fileHandler.ReadFileAsync(path)      // extension appended by the handler
  │       │
  │       ├─ new JsonSerializeHandler().TryDeserialize<DialogueDocument>(content)
  │       │
  │       ├─ new DialogueDocumentIndex(document)        // nodes/ports/relations/entities → lookups
  │       │
  │       └─ new DialogueGraphBuilder(index, registry, format).Build()
  │               │
  │               ├─ find the Starting node, resolve its flow output
  │               └─ return the first DialogueBase (the root), or an unresolved
  │                  DialogueBranchRoot when the dialogue begins with a branch
  │
  └─ root DialogueBase
```

The whole load is guarded: a missing handler, an unreadable or empty file, a failed deserialization, or an empty document each log an error and return `null` instead of throwing. Nodes are memoized by id, so a graph with cycles resolves each node to a single instance.

## Traversal Flow

```
caller
  │
  ├─ dialogue.StartDialogue(root)
  │       ├─ OnDialogueStart(root)
  │       └─ root.OnEnter()                 // runs the on-enter events
  │
  ├─ dialogue.Continue()                    // current is a DialogueSimple
  │       ├─ next = current.NextDialogue    // resolves a branch if the link routes through one
  │       ├─ current.OnExit()               // runs the on-exit events
  │       ├─ current = next, current.OnEnter()
  │       └─ OnDialogue(current)            // or OnDialogueEnd() when the chain ends
  │
  └─ dialogue.Continue(choice)              // current is a DialogueChoice
          ├─ choice.OnSelect()              // runs the on-select events
          ├─ next = choice.NextDialogue
          ├─ current.OnExit()               // runs the on-exit events
          └─ OnEnter + OnDialogue / OnDialogueEnd
```

`NextDialogue` is a `ConditionalEntry<DialogueBase>`. When the flow reaches a bool or conditional branch, the entry routes through a `BoolBranch` / `SwitchBranch` whose condition is a `Func<bool>` / `Func<int>` built by the `DataEvaluator`. The condition is evaluated **at the moment the link is read**, so the branch reflects the current game state every time it is reached. The link is read before the on-exit events of the line run, so they do not change the branch that follows that line. The on-select events of a choice run earlier and do.

## Subdialogue Flow

```
current = DialogueSubdialogue (reached as a NextDialogue)
  │
  ├─ Dialogue detects the subdialogue on enter
  │       ├─ OnDialogueEnd()                               // the current dialogue finishes, no return
  │       ├─ await subdialogue.LoadRootAsync()
  │       │       └─ DialogueStore.LoadDialogue(
  │       │              {TargetDialogueName}, registry, format)   // resolved from the fixed Dialogues root
  │       └─ StartDialogue(newRoot)                        // the target dialogue starts fresh
  │
  └─ traversal continues in the loaded dialogue
```

A subdialogue is a **jump-and-end**: the active dialogue ends and the target dialogue starts in its place, with no return. The target's file is loaded lazily, resolved by the `TargetDialogueName` of its node, read by name from the same fixed `StreamingAssets/Dialogues` root, using the registry and file format captured when the parent was loaded.

## Design Decisions

### Independent import model

The file is deserialized into a dedicated set of DTOs (`DialogueDocument` and friends) with their own enums, kept separate from the runtime POCOs. The file has PascalCase property names and string enum values, which Newtonsoft resolves by name, so the import model mirrors its shape exactly without coupling the runtime graph to the file format. Mapping (for example `ImportMoodType` → `Mood`) happens once, in the builder.

### Lazy links break graph cycles

Dialogue graphs can loop (a line returning to an earlier one). The builder memoizes each node by id and wraps every forward flow link in a lazy `ConditionalEntry` producer, so constructing a node never recurses into an unfinished one. The first time a link is read it resolves (and caches) its target; a self- or back-reference simply returns the already-built instance.

### Conditions evaluate live, delegates are built once

The `DataEvaluator` builds the data subgraph into delegates **once** (memoized per data output port), but those delegates read their inputs **every time they run**. A function is therefore re-queried through the registry, and its arguments re-read from the connected literals or data outputs, on each branch evaluation — so routing always reflects the current game state, while the graph is only walked once.

### Events and functions are game-bound through a registry

The dialogue only knows the **names** of its events and functions; the actual behavior lives in game code, bound on the `DialogueRegistry`. Events receive a `DialogueArguments` bag and run side effects; functions receive the same bag and return a typed value. Arguments are built lazily at call time, reading each parameter from its connected data output or, when unconnected, from the literal value stored at the parameter position.

### I/O delegated to the shared systems

The module does not implement file access or JSON parsing. It resolves a `FileHandler` from the public `FileHandlingType` via `FileHandlerFactory.TryCreate` and deserializes through a `JsonSerializeHandler`, exactly like the other Framework components. Dialogues are read by name from a fixed root — `Path.Combine(Application.streamingAssetsPath, "Dialogues")` — resolved inside `DialogueStore` (mirroring the Localizer's `StreamingAssets/Localizations` root), so callers never build paths. Choosing `CompressedJson` reads `.jsonz` files; `PlainJson` reads `.json`.

### Localization stays out of the runtime

An imported `DialogueBase` carries only the `Section`/`Label` keys (or the raw free text) and the actor's name — it does not translate anything. Resolving those keys to on-screen text is the game's responsibility (for example through the **Localizer** module), keeping the Dialogue module focused on graph traversal.
