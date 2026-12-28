# FileHandling

A small, dependency-free file I/O system for Unity. It centralizes path composition, directory creation, existence checks, listings, and error logging behind a single abstract handler, while each concrete handler owns only the format-specific read and write.

## Features

- **Extension-agnostic paths** — every method takes a path **without** extension; the handler appends its own (`json`, `jsonz`, …), so callers never hard-code a format.
- **Two built-in formats** — `JsonFileHandler` writes plain UTF-8 `.json`; `CompressedJsonFileHandler` writes GZip-compressed `.jsonz`, compressing and decompressing in memory.
- **Full file lifecycle** — create, read, overwrite, append, delete, and existence checks, all with the Try-pattern and happy-path error logging.
- **Directory listings** — list the files (without extension) and the subdirectories of a folder for discovery scenarios.
- **Format-driven creation** — `FileHandlerFactory.TryCreate` resolves a handler from the public `FileHandlingType` enum, which can be exposed directly in the Inspector.
- **No external dependencies** — pure `System.IO` and `System.IO.Compression`; no Newtonsoft.Json, no engine assumptions beyond `UnityEngine.Debug` for logging.

## Requirements

- Unity 6000.3 or higher
- No additional packages required

## Quick Start

```csharp
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;

public class SaveExample : MonoBehaviour {
    private async Task RunAsync() {
        // 1. Pick a handler — directly or through the factory.
        if (!FileHandlerFactory.TryCreate(FileHandlingType.PlainJson, out var fileHandler))
            return;

        // 2. Paths are passed WITHOUT extension; the handler appends it.
        var path = $"{Application.persistentDataPath}/saves/slot1";

        await fileHandler.TryCreateFileAsync(path, "{\"level\":1}");
        await fileHandler.AppendFileAsync(path, "\n// appended");

        var content = await fileHandler.ReadFileAsync(path);
        Debug.Log(content);

        fileHandler.DeleteFile(path);
    }
}
```

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | System design, class diagram, and design decisions |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide to creating, reading, and listing files |
| [API Reference](Documentation/API.md) | Full public API for all classes |
| [FAQ](Documentation/FAQ.md) | Answers to common questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

## License

[MIT](LICENSE.md)
