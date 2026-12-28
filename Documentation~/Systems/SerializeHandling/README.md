# SerializeHandling

A small, swappable serialization system for Unity. It centralizes the Try-pattern and error logging behind a single abstract handler, while each concrete handler owns only the format-specific `object <-> string` conversion. It is the serialization counterpart to the **FileHandling** system: FileHandling deals with *files*, SerializeHandling deals with *object graphs*.

## Features

- **Serializer-agnostic callers** — code depends on the abstract `SerializeHandler`, never on a concrete serializer, so the format can be swapped without touching call sites.
- **One built-in format** — `JsonSerializeHandler` converts to and from compact JSON via Newtonsoft.Json.
- **Try-pattern everywhere** — `TrySerialize` / `TryDeserialize` return `bool` and never throw for expected failures; errors are logged through `UnityEngine.Debug`.
- **Null-safe deserialization** — `TryDeserialize` returns `false` for null/empty content and for a null deserialized result.
- **Format-driven creation** — `SerializeHandlerFactory.TryCreate` resolves a handler from the public `SerializeHandlingType` enum, which can be exposed directly in the Inspector.
- **Decoupled from storage** — knows nothing about files; it turns data into a string you can hand to any storage back-end and back.

## Requirements

- Unity 6000.3 or higher
- `com.unity.nuget.newtonsoft-json` (used by `JsonSerializeHandler`)

## Quick Start

```csharp
using UnityEngine;
using WealksPlayground.Systems.SerializeHandling.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime.Enums;

public class SerializeExample : MonoBehaviour {
    private void Run() {
        // 1. Pick a handler — directly or through the factory.
        if (!SerializeHandlerFactory.TryCreate(SerializeHandlingType.Json, out var serializeHandler))
            return;

        // 2. Serialize any object graph into a string.
        if (serializeHandler.TrySerialize(new[] { 1, 2, 3 }, out var content))
            Debug.Log(content);

        // 3. Deserialize it back into the concrete type.
        if (serializeHandler.TryDeserialize<int[]>(content, out var numbers))
            Debug.Log(numbers.Length);
    }
}
```

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | System design, class diagram, and design decisions |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide to serializing and deserializing data |
| [API Reference](Documentation/API.md) | Full public API for all classes |
| [FAQ](Documentation/FAQ.md) | Answers to common questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

## License

[MIT](LICENSE.md)
