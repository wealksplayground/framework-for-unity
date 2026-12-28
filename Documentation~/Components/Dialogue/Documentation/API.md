# API Reference

This document covers the public API of the Dialogue module. The main entry points are the `DialogueComponent` MonoBehaviour, the static `DialogueStore` loader, the `DialogueRegistry` that binds events and functions, and the `Dialogue` traversal state machine. The `Building/` types (`DialogueDocumentIndex`, `DataEvaluator`, `DialogueGraphBuilder`) are `internal` and not part of the public contract. The import DTOs (`WealksPlayground.Components.Dialogue.Runtime.Import`) are public classes that mirror the [file format](FileFormat.md), but no other public member uses them. File I/O and JSON parsing are provided by the shared **FileHandling** and **SerializeHandling** systems.

---

## `Mood` enum

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime.Enums`

Emotional tone a dialogue line is delivered with.

| Value | Description |
|---|---|
| `None` | No mood set. Sentinel / default. |
| `Neutral` | Neutral delivery. |
| `Happy` | Happy delivery. |
| `Sad` | Sad delivery. |
| `Angry` | Angry delivery. |
| `Surprised` | Surprised delivery. |
| `Confused` | Confused delivery. |
| `Fearful` | Fearful delivery. |

---

## `FileHandlingType` enum

**Namespace:** `WealksPlayground.Systems.FileHandling.Runtime.Enums`

Selects the on-disk format used to read dialogue files. Assigned from the Inspector on `DialogueComponent` and consumed when loading.

| Value | Extension | Effect |
|---|---|---|
| `None` | — | No format selected. Sentinel / invalid state; the handler is not created and loading is aborted with a `LogError`. |
| `CompressedJson` | `.jsonz` | Dialogues are read from GZip-compressed JSON files, decompressed to UTF-8 in memory. |
| `PlainJson` | `.json` | Dialogues are read from plain, human-readable JSON files directly from disk. |

---

## `DialogueComponent` class

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime`
**Base class:** `MonoBehaviour`

Attach to a GameObject. Owns a `DialogueRegistry`, binds the game's events and functions in `Awake`, and loads dialogues through the `DialogueStore`.

### Properties

#### `Registry`

```csharp
public DialogueRegistry Registry { get; }
```

The registry that binds the dialogue's events and functions to this game's callbacks. Created in `Awake`.

### Methods

#### `LoadDialogueAsync`

```csharp
public Task<DialogueBase> LoadDialogueAsync(string dialogueName)
```

Loads the dialogue named `dialogueName` from the fixed `StreamingAssets/Dialogues` root using this component's registry and file format.

| Parameter | Type | Description |
|---|---|---|
| `dialogueName` | `string` | Dialogue file name **without extension**, located under the Dialogues root. |

**Returns:** The root `DialogueBase`, or `null` on failure.

#### `RegisterBindings` (protected, overridable)

```csharp
protected virtual void RegisterBindings()
```

Called once in `Awake`. Override it to register the game's event and function callbacks on `Registry`, for example `Registry.RegisterFunction<bool>("HasKey", arguments => inventory.HasKey())`.

---

## `DialogueStore` class

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime`
**Type:** `static`

#### `LoadDialogue`

```csharp
public static async Task<DialogueBase> LoadDialogue(
    string dialogueName, DialogueRegistry registry,
    FileHandlingType fileHandlingType = FileHandlingType.PlainJson)
```

Loads and builds the dialogue named `dialogueName` from the fixed `StreamingAssets/Dialogues` root. The root is resolved internally (`Path.Combine(Application.streamingAssetsPath, "Dialogues")`), so callers pass only the dialogue name.

| Parameter | Type | Description |
|---|---|---|
| `dialogueName` | `string` | Dialogue file name **without extension**, located under the Dialogues root. |
| `registry` | `DialogueRegistry` | Registry that binds the dialogue's events and functions to game callbacks. |
| `fileHandlingType` | `FileHandlingType` | On-disk format of the dialogue files. Defaults to `PlainJson`. |

**Returns:** The root `DialogueBase`. Pass it to `StartDialogue` instead of inspecting its type: a dialogue that begins with a branch returns an unresolved root.
**Returns `null` when:** `dialogueName` is null or whitespace; `registry` is `null`; the file handler cannot be resolved (`None`/invalid); the file is missing, empty, or cannot be deserialized; the document holds no dialogue, or one without `Nodes`; the dialogue has no starting node or that node has no flow output; or the starting node does not lead to a line. A `LogError` is written in each case, except when the output of the starting node is not connected.

---

## `DialogueRegistry` class

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime`

Binds the event and function names referenced by a dialogue to game-side callbacks.

#### `RegisterEvent`

```csharp
public bool RegisterEvent(string name, Action<DialogueArguments> callback)
```

Registers the callback invoked when the dialogue raises the event `name`, replacing any previous binding.
**Returns:** `false` when the name or callback is missing; otherwise `true`.

#### `RegisterFunction<T>`

```csharp
public bool RegisterFunction<T>(string name, Func<DialogueArguments, T> function)
```

Registers the function evaluated for `name`, replacing any previous binding. `T` must match the return type declared in the file (`bool`, `int`, `string`, or `float`).
**Returns:** `false` when the name or function is missing; otherwise `true`.

#### `ProcessEvent`

```csharp
public bool ProcessEvent(string name, DialogueArguments arguments)
```

Invokes the event bound to `name` with `arguments`.
**Returns:** `false` when no event is bound to that name (a `LogError` is written); otherwise `true`.

#### `ProcessFunction<T>`

```csharp
public bool ProcessFunction<T>(string name, DialogueArguments arguments, out T result)
```

Invokes the function bound to `name` and returns its result through `out result`.
**Returns:** `false` and a default `result` when no function returning `T` is bound to that name (a `LogError` is written); otherwise `true`.

---

## `DialogueArguments` class

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime`
**Modifier:** `sealed`

Typed, name-keyed container of the argument values passed to an event or function. The dialogue system builds it; your callbacks read it.

#### `Set`

```csharp
public void Set(string name, object value)
```

Stores `value` under `name`, replacing any existing entry.

#### `TryGet<T>`

```csharp
public bool TryGet<T>(string name, out T value)
```

Reads the argument `name` as `T`.
**Returns:** `false` and a default `value` when the name is unknown or the stored value is not convertible to `T` (a `LogError` is written); otherwise `true`.

#### `Get<T>`

```csharp
public T Get<T>(string name)
```

Reads the argument `name` as `T`, returning the default when the name is unknown or the value is not convertible.

---

## `Dialogue` class

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime`

Traversal state machine over the `DialogueBase` graph. Create one per active conversation.

### Events

| Event | Type | Raised when |
|---|---|---|
| `OnDialogueStart` | `Action<DialogueBase>` | A dialogue starts, also after a subdialogue jump; carries the root node, which is the first line. |
| `OnDialogue` | `Action<DialogueBase>` | The traversal advances to a new line. It is not raised for the first line, which arrives through `OnDialogueStart`. |
| `OnDialogueEnd` | `Action` | The traversal reaches the end (or a subdialogue jump ends the current dialogue). |

### Methods

#### `StartDialogue`

```csharp
public void StartDialogue(DialogueBase root)
```

Starts the conversation at `root`: raises `OnDialogueStart` and runs the root's on-enter events. When the dialogue begins with a branch, its condition is evaluated here, on the calling thread; if the branch leads nowhere, only `OnDialogueEnd` is raised.

#### `Continue`

```csharp
public void Continue()
```

Advances a `DialogueSimple` line to its next node. Does nothing if the current node is not a simple line.

#### `Continue(Choice)`

```csharp
public void Continue(Choice choice)
```

Selects `choice` on a `DialogueChoice` line: runs the choice's on-select events and the line's on-exit events, and advances to the next node of the choice. Does nothing if the current node is not a choice line or the choice does not belong to it.

#### `EndDialogue`

```csharp
public void EndDialogue()
```

Ends the conversation, running the current node's on-exit events and raising `OnDialogueEnd`. If a subdialogue is still loading, its jump is cancelled.

---

## `DialogueBase` class

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime.Conversation`
**Modifier:** `abstract`

Base of every conversation node. Instances are produced by the loader and are not constructed directly.

| Property | Type | Description |
|---|---|---|
| `Actor` | `Actor` | The speaking actor (carries its `Name`), or `null`. |
| `Mood` | `Mood` | The delivery mood. |
| `Section` | `string` | Localization section key (localized nodes), or `null`. |
| `Label` | `string` | Localization label key (localized nodes), or `null`. |
| `FreeText` | `string` | Raw text (free-text nodes), or `null`. |

> The module does not translate `Section`/`Label`; resolving them to text is the game's responsibility (e.g. via the Localizer module).

### `DialogueSimple : DialogueBase`

| Property | Type | Description |
|---|---|---|
| `NextDialogue` | `DialogueBase` | The next node, resolved on access (routing through a branch when the flow reaches one). `null` ends the chain. |

### `DialogueChoice : DialogueBase`

| Property | Type | Description |
|---|---|---|
| `Choices` | `Choice[]` | The options offered by this line, resolved on access. |

### `DialogueSubdialogue : DialogueBase`

A jump that loads another dialogue and ends the current one. It carries no line of its own and is handled by the `Dialogue` traversal automatically; it exposes no public members.

---

## `Choice` class

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime.Conversation`

A single selectable option of a `DialogueChoice`.

| Property | Type | Description |
|---|---|---|
| `Section` | `string` | Localization section key (localized options), or `null`. |
| `Label` | `string` | Localization label key (localized options), or `null`. |
| `FreeText` | `string` | Raw text (free-text options), or `null`. |
| `NextDialogue` | `DialogueBase` | The node the option continues to, resolved on access. |

---

## Branching types

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime.Branching`

These types model runtime routing. They are produced by the loader; games do not usually construct them directly.

### `Branch<T>` (abstract)

| Member | Type | Description |
|---|---|---|
| `Name` | `string` | Descriptive name of the branch. |
| `Value` | `T` | The resolved value, computed on access from the branch condition. |

### `BoolBranch<T> : Branch<T>`

```csharp
public BoolBranch(string name, Func<bool> condition,
    ConditionalEntry<T> trueValue, ConditionalEntry<T> falseValue)
```

Resolves to `trueValue` or `falseValue` depending on `condition`.

### `SwitchBranch<T> : Branch<T>`

```csharp
public SwitchBranch(string name, Func<int> condition,
    Dictionary<int, ConditionalEntry<T>> cases, ConditionalEntry<T> defaultCase = null)
```

Resolves to the case entry matching `condition`, or to `defaultCase` when no case matches. The default mirrors the conditional branch node's default output.

### `ConditionalEntry<T>`

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime.Conditional`

| Property | Type | Description |
|---|---|---|
| `Value` | `T` | The resolved value, computed on each access from the branch, a lazy producer, or a fixed value. The lazy producer breaks construction cycles in the graph. |

---

## POCOs

**Namespace:** `WealksPlayground.Components.Dialogue.Runtime.POCOs`

| Type | Members | Description |
|---|---|---|
| `Actor` | `string Name` | The speaking actor carried by a dialogue node. |
| `Event` | `string Name`, `Action Action` | A dialogue event: its name and the action that raises it through the registry. |
