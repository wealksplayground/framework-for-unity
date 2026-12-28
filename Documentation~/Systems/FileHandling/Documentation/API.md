# API Reference

## `FileHandlingType`

**Namespace:** `WealksPlayground.Systems.FileHandling.Runtime.Enums`

Identifies how a file is stored and read. Suitable for serialization in the Inspector.

| Value | Underlying int | Extension | Description |
|---|---|---|---|
| `None` | 0 | — | No format selected. Used as a default or invalid state. |
| `CompressedJson` | 1 | `.jsonz` | GZip-compressed JSON files. |
| `PlainJson` | 2 | `.json` | Plain, human-readable JSON files. |

The underlying integers are fixed so serialized Inspector selections remain stable.

---

## `FileHandler`

**Namespace:** `WealksPlayground.Systems.FileHandling.Runtime`
**Base class:** *abstract*

Storage back-end that centralizes path composition, directory creation, existence checks, listings, and error logging, delegating the format-specific I/O to derived handlers. **Every path argument is passed without extension**; the handler appends its own.

### Public methods

#### `FileExists`

```csharp
public bool FileExists(string path)
```

Returns whether a file exists for the given path. Returns `false` on error.

#### `DirectoryExists`

```csharp
public bool DirectoryExists(string directoryPath)
```

Returns whether the given directory exists. Returns `false` on error.

#### `TryCreateFileAsync`

```csharp
public async Task<bool> TryCreateFileAsync(string path, string content)
```

Creates a new file with the given content, creating any missing directories first. Returns `false` if a file already exists at the path or the write fails.

#### `ReadFileAsync`

```csharp
public async Task<string> ReadFileAsync(string path)
```

Reads the content of a file. Returns `null` if the file is missing, empty, or an error occurs.

#### `WriteFileAsync`

```csharp
public async Task<bool> WriteFileAsync(string path, string content)
```

Writes content to a file, overwriting it and creating any missing directories first. Returns `false` on error.

Every write goes to a temporary `.tmp` file next to the target, which replaces it only once complete, so an interrupted write keeps the previous content.

#### `AppendFileAsync`

```csharp
public async Task<bool> AppendFileAsync(string path, string content)
```

Appends content to a file, preserving any content already stored. Creates the file with the given content when it does not exist. Works for both plain and compressed formats by reading and recomposing the whole file. Returns `false` on error.

#### `DeleteFile`

```csharp
public bool DeleteFile(string path)
```

Deletes a file if present. Returns `true` when the file no longer exists (including when it was already absent); `false` only on error.

#### `GetFiles`

```csharp
public string[] GetFiles(string directoryPath)
```

Returns the names (without extension) of the files matching this handler's extension inside the given directory. Returns an empty array if the directory does not exist or an error occurs.

#### `GetDirectories`

```csharp
public string[] GetDirectories(string directoryPath)
```

Returns the leaf names of the subdirectories inside the given directory. Returns an empty array if the directory does not exist or an error occurs.

#### `WriteFileSync`

```csharp
public bool WriteFileSync(string path, string content)
```

Synchronous version of `WriteFileAsync`, for shutdown paths where the asynchronous flow cannot complete. Returns `false` on error.

### Protected methods

Implemented by each concrete handler to supply the format:

```csharp
protected abstract string GetFileExtension();                       // without the dot
protected abstract Task<string> ReadContentAsync(string fullPath);  // fullPath includes the extension
protected abstract Task<bool> WriteContentAsync(string fullPath, string content); // fullPath is the temporary file that replaces the real one
protected virtual bool WriteContentSync(string fullPath, string content); // blocks on WriteContentAsync by default
```

---

## `JsonFileHandler`

**Namespace:** `WealksPlayground.Systems.FileHandling.Runtime.FileHandling`
**Base class:** `FileHandler`

Stores files as UTF-8 `.json` using asynchronous `System.IO.File` reads and writes.

```csharp
public JsonFileHandler()
```

---

## `CompressedJsonFileHandler`

**Namespace:** `WealksPlayground.Systems.FileHandling.Runtime.FileHandling`
**Base class:** `FileHandler`

Stores files as GZip-compressed `.jsonz`, compressing and decompressing their UTF-8 content in memory.

```csharp
public CompressedJsonFileHandler()
```

---

## `FileHandlerFactory`

**Namespace:** `WealksPlayground.Systems.FileHandling.Runtime`

Creates the `FileHandler` implementation that matches a `FileHandlingType`.

### `TryCreate`

```csharp
public static bool TryCreate(FileHandlingType fileHandlingType, out FileHandler fileHandler)
```

Creates the handler for `fileHandlingType`. Returns `false` and a `null` handler when the type is `None` or unsupported.

| Value | Result |
|---|---|
| `PlainJson` | `new JsonFileHandler()` |
| `CompressedJson` | `new CompressedJsonFileHandler()` |
| `None` / other | `null`, returns `false` |
