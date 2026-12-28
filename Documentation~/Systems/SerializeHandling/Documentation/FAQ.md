# FAQ

## General

### Q: How is SerializeHandling different from FileHandling?

**FileHandling** moves strings to and from files; **SerializeHandling** turns object graphs into those strings and back. They are complementary: serialize with a `SerializeHandler`, then store the resulting string with a `FileHandler`.

---

### Q: How do I choose a serializer?

Create the handler you want directly (`new JsonSerializeHandler()`), or resolve it from a `SerializeHandlingType` through `SerializeHandlerFactory.TryCreate`. Exposing the `SerializeHandlingType` enum as a serialized field lets the format be picked in the Inspector.

---

## Behavior

### Q: What does `TryDeserialize` return for null or empty content?

`false`, with the out value left at its default. A message is logged through `UnityEngine.Debug`, but no exception is thrown.

---

### Q: Why does `TryDeserialize` fail when the result is null?

A deserializer can return `null` for empty or `"null"` content. SerializeHandling folds that into the `false` branch so you only ever check one signal. If you need to distinguish "valid null" from "failure", that is intentionally out of scope — store a sentinel value instead.

---

### Q: Does `TrySerialize` ever throw?

No. It wraps the conversion in a try/catch, logs on failure, and returns `false` with a `null` content.

---

### Q: Why does deserialization work in the Editor but fail in a build?

With **Managed Stripping Level** set to `Medium` or `High`, Unity removes the members that no code uses directly, and the ones that are only read from JSON look unused. Mark the type, which keeps its constructor, and each member with `[Preserve]`:

```csharp
using UnityEngine.Scripting;

[Preserve]
public class SaveData {
    [Preserve]
    public int Gold { get; set; }
}
```

The types of the framework are already marked.

---

## Value Types

### Q: Can I serialize a `struct` or a nullable value type?

Yes. `TrySerialize<T>` and `TryDeserialize<T>` are generic. For a non-nullable value type the deserialized result is never null, so `TryDeserialize` succeeds whenever the conversion does; for a nullable type (`T?`) a null result reports `false`, matching reference-type behavior.

---

## Dependencies

### Q: Does SerializeHandling depend on any packages?

The abstraction itself depends only on `UnityEngine.Debug` for logging. The built-in `JsonSerializeHandler` uses `com.unity.nuget.newtonsoft-json`. A different serializer could be added without that dependency by deriving a new handler.
