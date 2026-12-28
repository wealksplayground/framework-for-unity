# Getting Started

This guide walks through using the SerializeHandling system to turn an object graph into a string and back from a Unity script.

---

## Step 1 — Obtain a Handler

A handler is the object you call for every conversion. Create one directly when you already know the format:

```csharp
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;

var jsonHandler = new JsonSerializeHandler();
```

Or resolve one from a `SerializeHandlingType`, which is convenient when the format is selected in the Inspector:

```csharp
using WealksPlayground.Systems.SerializeHandling.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime.Enums;

if (!SerializeHandlerFactory.TryCreate(SerializeHandlingType.Json, out var serializeHandler)) {
    // SerializeHandlingType.None or an unsupported value returns false and a null handler.
    return;
}
```

---

## Step 2 — Serialize

`TrySerialize` follows the Try-pattern: it returns `false` and a `null` string when serialization throws.

```csharp
var profile = new PlayerProfile { Name = "Ada", Level = 7 };

if (serializeHandler.TrySerialize(profile, out var content)) {
    // content holds the serialized string, ready to be stored anywhere.
}
```

---

## Step 3 — Deserialize

`TryDeserialize<T>` parses the string back into the concrete type. It returns `false` when the content is null or empty, when the deserialized result is null, or when the conversion throws.

```csharp
if (serializeHandler.TryDeserialize<PlayerProfile>(content, out var loadedProfile)) {
    Debug.Log(loadedProfile.Name);
}
```

---

## Step 4 — Combine with Storage

SerializeHandling produces a string; a storage back-end such as **FileHandling** persists it. The two stay decoupled:

```csharp
if (serializeHandler.TrySerialize(profile, out var content))
    await fileHandler.WriteFileAsync(path, content);

var raw = await fileHandler.ReadFileAsync(path);
if (serializeHandler.TryDeserialize<PlayerProfile>(raw, out var restored)) {
    // ...
}
```

---

## Notes

- Serialization and storage are separate concerns: a `SerializeHandler` never touches the disk.
- `TryDeserialize` treats null/empty content and a null result as failures, so a single `if` guards every bad case.
- Switching formats is a one-line change: swap the handler (or the `SerializeHandlingType`) and leave every call untouched.
- The modules `Project`, `Logger`, `Localizer` and `Dialogue` do not let you select the serializer in the Inspector: they create a `JsonSerializeHandler` directly.
