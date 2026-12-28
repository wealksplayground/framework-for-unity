# API Reference

## `SerializeHandlingType`

**Namespace:** `WealksPlayground.Systems.SerializeHandling.Runtime.Enums`

Identifies how an object graph is serialized. Suitable for serialization in the Inspector.

| Value | Underlying int | Description |
|---|---|---|
| `None` | 0 | No format selected. Used as a default or invalid state. |
| `Json` | 1 | JSON serialization via Newtonsoft.Json. |

The underlying integers are fixed so serialized Inspector selections remain stable.

---

## `SerializeHandler`

**Namespace:** `WealksPlayground.Systems.SerializeHandling.Runtime`
**Base class:** *abstract*

Serialization back-end that centralizes the Try-pattern and error logging, delegating the format-specific conversion to derived handlers. Deals only with `object <-> string`; it knows nothing about storage.

### Public methods

#### `TrySerialize`

```csharp
public bool TrySerialize<T>(T data, out string content)
```

Serializes `data` into its string representation. Returns `false` and a `null` content when serialization throws or the handler returns `null`.

#### `TryDeserialize`

```csharp
public bool TryDeserialize<T>(string content, out T data)
```

Deserializes `content` into a value of type `T`. Returns `false` when the content is null or empty, when the deserialized result is null, or when the conversion throws.

### Protected methods

Implemented by each concrete handler to supply the format:

```csharp
protected abstract string SerializeContent<T>(T data);
protected abstract T DeserializeContent<T>(string content);
```

---

## `JsonSerializeHandler`

**Namespace:** `WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling`
**Base class:** `SerializeHandler`

Converts object graphs to and from compact JSON using `Newtonsoft.Json.JsonConvert`. Unity value types such as `Vector3`, `Quaternion` or `Color` are written with their stored values only, without computed properties.

```csharp
public JsonSerializeHandler()
```

---

## `SerializeHandlerFactory`

**Namespace:** `WealksPlayground.Systems.SerializeHandling.Runtime`

Creates the `SerializeHandler` implementation that matches a `SerializeHandlingType`.

### `TryCreate`

```csharp
public static bool TryCreate(SerializeHandlingType serializeHandlingType, out SerializeHandler serializeHandler)
```

Creates the handler for `serializeHandlingType`. Returns `false` and a `null` handler when the type is `None` or unsupported.

| Value | Result |
|---|---|
| `Json` | `new JsonSerializeHandler()` |
| `None` / other | `null`, returns `false` |
