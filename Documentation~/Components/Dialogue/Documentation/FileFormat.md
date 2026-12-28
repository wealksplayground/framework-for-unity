# File Format

A dialogue is a JSON file that describes a graph: nodes, the ports of each node, and the relations that connect them. Any tool can write it, and small dialogues can be written by hand. The [sample dialogues](Samples.md) use most of what this page describes.

---

## Structure

One file holds one dialogue. Its name, without extension, is the name used to load it.

```json
{
    "Actors": [ { "Id": 1, "Name": "Merchant" } ],
    "Dialogues": [ {
        "Id": 1,
        "Name": "Greeting",
        "Nodes": [
            {
                "Id": 1,
                "Type": "Starting",
                "Ports": [ { "Id": 1, "Position": 0, "Direction": "Output", "Kind": "Flow" } ]
            },
            {
                "Id": 2,
                "Type": "FreeTextDialogue",
                "Content": { "ActorId": 1, "Mood": "Happy", "FreeText": "Hello!" },
                "Ports": [ { "Id": 2, "Position": 0, "Direction": "Input", "Kind": "Flow" } ]
            }
        ]
    } ],
    "Relations": [ { "OutputPortId": 1, "InputPortId": 2 } ]
}
```

| Property | Contents |
|---|---|
| `Actors` | `Id`, `Name` |
| `Events` | `Id`, `Name`, `Parameters` |
| `Functions` | `Id`, `Name`, `ReturnType` (`Boolean`, `Integer`, `String`, `Float`), `Parameters` |
| `Branches` | Cases of the `ConditionalBranch` nodes: `Id`, `NodeId`, `Value` (integer), `Name`, `OutputPortId` |
| `Dialogues` | A single item: `Id`, `Name`, `Description`, `Nodes` |
| `Relations` | `OutputPortId`, `InputPortId` |

- Only `Dialogues` is required, although without `Relations` nothing is connected. Omit any other list the dialogue does not use.
- Each `Parameters` item has a `Name` and a `Type` (`Boolean`, `Integer`, `String`, `Float`).
- Enum values are written by name.

### Ids

- Each kind of entity (actors, events, functions, nodes) has its own ids.
- **Port ids are unique in the whole file**, because relations refer to ports without naming their node.

---

## Nodes

Each node has an `Id`, a `Type`, its `Content` and its `Ports`. A port has an `Id`, a `Position`, a `Direction` (`Input` or `Output`) and a `Kind`:

- **`Flow`** — the order of the conversation.
- **`Data`** — values for conditions and parameters, and the events a line raises.

The runtime finds each port by its position, so use the ones in these tables. An optional port can be left out when nothing is connected to it.

### Conversation

| Type | Content | Ports |
|---|---|---|
| `Starting` | — | 0: flow output. Each dialogue has one starting node. |
| `FreeTextDialogue` | `ActorId`, `Mood`, `FreeText` | 0: flow input · 1: flow output (optional) · 2: on-enter events, data input (optional) · 3: on-exit events, data input (optional) |
| `LocalizedDialogue` | `ActorId`, `Mood`, `Section`, `Label` | Same as `FreeTextDialogue` |
| `FreeTextDialogueOption` | `ActorId`, `Mood`, `FreeText` | Same as `FreeTextDialogue`; connect output 1 to each option |
| `LocalizedDialogueOption` | `ActorId`, `Mood`, `Section`, `Label` | Same as `FreeTextDialogueOption` |
| `FreeTextOption` | `FreeText` | 0: flow input · 1: flow output (optional) · 2: on-select events, data input (optional) |
| `LocalizedOption` | `Section`, `Label` | Same as `FreeTextOption` |
| `Subdialogue` | `TargetDialogueName` | 0: flow input |

- `ActorId` and `Mood` are optional. The [`Mood`](API.md) values are the ones of the runtime enum.
- A flow output without a relation ends the conversation. An output leads to a single node, except in the two `DialogueOption` types, whose options appear in the order of their relations.

### Branches

| Type | Ports |
|---|---|
| `BoolBranch` | 0: flow input · 1: condition, data input · 2: flow output when true · 3: flow output when false |
| `ConditionalBranch` | 0: flow input · 1: integer, data input · 2: default flow output · 3 onwards: one flow output per case |

Each case of a `ConditionalBranch` also needs its item in `Branches`, which links the `Value` with the `OutputPortId`.

### Values

| Type | Content | Ports |
|---|---|---|
| `BooleanLiteral` | `ValueBoolean` | 0: data output |
| `IntegerLiteral` | `ValueInteger` | 0: data output |
| `FloatLiteral` | `ValueFloat` | 0: data output |
| `StringLiteral` | `ValueString` | 0: data output |
| `LogicAnd`, `LogicOr`, `LogicXor` | — | 0 and 1: data inputs · 2: data output |
| `Equal`, `Difference`, `BiggerThan`, `BiggerEqualThan`, `LessEqualThan`, `LessThan` | — | 0 and 1: data inputs · 2: data output |

### Events and functions

| Type | Content | Ports |
|---|---|---|
| `Event` | `EntityId`, `ParameterValues` | One data input per parameter, from 0 · data output in the next position |
| `Function` | `EntityId`, `ParameterValues` | One data input per parameter, from 0 · data output in the next position |

- `EntityId` is the id in `Events` or `Functions`. The game binds their names in the `DialogueRegistry`.
- A parameter takes the value connected to its input. Without a connection it takes its item in `ParameterValues`, which has a `Position` and the value that matches the type: `ValueBoolean`, `ValueInteger`, `ValueFloat` or `ValueString`.
- Connect the output of an event to the on-enter, on-exit or on-select port of a node to raise it there.

---

## Compressed files

A `.jsonz` file is the same JSON compressed with GZip. The **FileHandling** system writes it, and adds the extension:

```csharp
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;

if (FileHandlerFactory.TryCreate(FileHandlingType.CompressedJson, out var fileHandler))
    await fileHandler.WriteFileAsync(pathWithoutExtension, json);
```
