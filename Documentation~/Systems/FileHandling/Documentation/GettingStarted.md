# Getting Started

This guide walks through using the FileHandling system to create, read, update, and list files from a Unity script.

---

## Step 1 — Obtain a Handler

A handler is the object you call for every file operation. Create one directly when you already know the format:

```csharp
using WealksPlayground.Systems.FileHandling.Runtime.FileHandling;

var plainHandler = new JsonFileHandler();              // .json
var compressedHandler = new CompressedJsonFileHandler(); // .jsonz
```

Or resolve one from a `FileHandlingType`, which is convenient when the format is selected in the Inspector:

```csharp
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;

if (!FileHandlerFactory.TryCreate(FileHandlingType.CompressedJson, out var fileHandler)) {
    // FileHandlingType.None or an unsupported value returns false and a null handler.
    return;
}
```

---

## Step 2 — Build a Path (Without Extension)

Every method takes a path **without** an extension — the handler appends its own. Compose paths from a stable root such as `Application.persistentDataPath`:

```csharp
using UnityEngine;

var path = $"{Application.persistentDataPath}/saves/profile1/inventory";
// plainHandler writes/reads ".../inventory.json"
// compressedHandler writes/reads ".../inventory.jsonz"
```

Missing directories are created automatically on write, so you never need to call `Directory.CreateDirectory` yourself.

---

## Step 3 — Create, Read, Write, Append

These methods are asynchronous and never throw: on failure they log the cause and return `false`, or `null` when reading. `WriteFileSync` is the synchronous version of `WriteFileAsync`, for shutdown paths such as quitting the application:

```csharp
// Create a new file. Returns false if one already exists at the path.
await fileHandler.TryCreateFileAsync(path, "{\"gold\":10}");

// Overwrite the whole file.
await fileHandler.WriteFileAsync(path, "{\"gold\":25}");

// Append more content, preserving what is already stored.
await fileHandler.AppendFileAsync(path, "\n// touched");

// Read it back. Returns null if the file is missing or empty.
var content = await fileHandler.ReadFileAsync(path);
if (content != null)
    Debug.Log(content);
```

---

## Step 4 — Check Existence and Delete

```csharp
if (fileHandler.FileExists(path)) {
    // ...
}

// Delete returns true when the file is gone (including when it never existed).
fileHandler.DeleteFile(path);
```

---

## Step 5 — List Files and Directories

Discovery methods work against a directory path and return plain arrays:

```csharp
var saveRoot = $"{Application.persistentDataPath}/saves";

// File names WITHOUT extension that match this handler's format.
foreach (var fileName in fileHandler.GetFiles($"{saveRoot}/profile1"))
    Debug.Log(fileName);

// Leaf names of the subdirectories.
foreach (var directoryName in fileHandler.GetDirectories(saveRoot))
    Debug.Log(directoryName);
```

Both return an empty array when the directory does not exist, so they are safe to call without a prior existence check.

---

## Notes

- Paths are always passed **without** extension; the handler owns the extension (`json` / `jsonz`).
- `ReadFileAsync` returns `null` for a missing or empty file; `GetFiles` / `GetDirectories` return empty arrays for a missing directory.
- Serialization is the caller's responsibility — hand the handler a ready-made string and deserialize the string you read back.
- Switching formats is a one-line change: swap the handler (or the `FileHandlingType`) and leave every path untouched.
