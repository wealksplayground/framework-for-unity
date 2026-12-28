# Architecture

## Overview

The SerializeHandling system splits a serialization operation into two responsibilities:

| Class | Responsibility |
|---|---|
| `SerializeHandler` | **Orchestration** — the Try-pattern wrapping, null handling, and error logging. Format-agnostic. |
| `JsonSerializeHandler` | **Format** — the raw `object <-> string` conversion. |

Callers always work with the abstract `SerializeHandler`. The base owns the failure handling, so the same calling code can switch serializers by swapping the handler — nothing else changes.

---

## Class Diagram

```mermaid
classDiagram
    class SerializeHandlingType {
        <<enum>>
        None
        Json
    }

    class SerializeHandler {
        <<abstract>>
        +TrySerialize(T, out string) bool
        +TryDeserialize(string, out T) bool
        #SerializeContent(T) string
        #DeserializeContent(string) T
    }

    class JsonSerializeHandler {
        #SerializeContent(T) string
        #DeserializeContent(string) T
    }

    class SerializeHandlerFactory {
        <<static>>
        +TryCreate(SerializeHandlingType, out SerializeHandler) bool
    }

    JsonSerializeHandler --|> SerializeHandler : extends
    SerializeHandlerFactory ..> SerializeHandlingType : reads
    SerializeHandlerFactory ..> SerializeHandler : creates
```

---

## Runtime Layout

```
Runtime/
├── SerializeHandler.cs                      ← abstract base (orchestration)
├── SerializeHandlerFactory.cs               ← resolves a SerializeHandler from SerializeHandlingType
├── SerializeHandling/                       ← concrete format implementations
│   ├── JsonSerializeHandler.cs
│   └── UnityContractResolver.cs             ← internal; writes only the stored values of Unity value types
└── Enums/
    └── SerializeHandlingType.cs
```

---

## Serialize / Deserialize Delegation

```
Caller ──► SerializeHandler (public API)
              │  wrap in Try-pattern
              │  null / empty guards
              │  log on failure
              ▼
          SerializeContent / DeserializeContent   ◄── overridden per format
              │
              ▼
          Newtonsoft.Json (compact JSON)
```

`SerializeHandler` never converts bytes itself. It delegates the raw transfer to the two abstract members:

- `SerializeContent(data)` — returns the string representation of the value.
- `DeserializeContent<T>(content)` — parses the string back into a value of type `T`.

`JsonSerializeHandler` maps these directly onto `JsonConvert.SerializeObject` / `JsonConvert.DeserializeObject<T>`, with an internal contract resolver that limits Unity value types such as `Vector3` to their stored values.

---

## Design Decisions

### Why separate serialization from storage?

Storage (**FileHandling**) and serialization are different concerns. FileHandling moves *strings* to and from the disk; SerializeHandling turns *object graphs* into those strings. Keeping them apart lets each evolve — or be swapped — without disturbing the other, which is exactly how the EasyPersistentSystem keeps its physical format independent of the serializer.

### Why the Try-pattern and happy-path logging?

Serialization fails for expected reasons (unexpected types, malformed input). Rather than throwing, every method returns a sentinel (`false` with a `null`/`default` out value) and logs the cause through `UnityEngine.Debug`, so a single failed conversion never tears down a frame.

### Why treat a null result as a failure?

A deserializer can legitimately return `null` for empty or `"null"` content. Collapsing that into the `false` branch gives callers one uniform signal to check instead of a separate null test after every call.

### Why keep the factory separate from the handlers?

`SerializeHandlerFactory` is the only place that maps the serializable `SerializeHandlingType` enum onto a concrete handler. Consumers that expose the enum resolve a handler through the factory; consumers that already know the format — like the Components modules — simply `new` the handler directly.
