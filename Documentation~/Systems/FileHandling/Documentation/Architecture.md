# Architecture

## Overview

The FileHandling system splits a file operation into two responsibilities:

| Class | Responsibility |
|---|---|
| `FileHandler` | **Orchestration** — path composition, directory creation, existence checks, listings, and error logging. Format-agnostic. |
| `JsonFileHandler` / `CompressedJsonFileHandler` | **Format** — the raw read and write of the composed full path. |

Callers always work with paths **without extension**. The base appends the handler's extension, so the same calling code can switch between a plain and a compressed format by swapping the handler — nothing else changes.

---

## Class Diagram

```mermaid
classDiagram
    class FileHandlingType {
        <<enum>>
        None
        CompressedJson
        PlainJson
    }

    class FileHandler {
        <<abstract>>
        +FileExists(string) bool
        +DirectoryExists(string) bool
        +TryCreateFileAsync(string, string) Task~bool~
        +ReadFileAsync(string) Task~string~
        +WriteFileAsync(string, string) Task~bool~
        +WriteFileSync(string, string) bool
        +AppendFileAsync(string, string) Task~bool~
        +DeleteFile(string) bool
        +GetFiles(string) string[]
        +GetDirectories(string) string[]
        #GetFileExtension() string
        #ReadContentAsync(string) Task~string~
        #WriteContentAsync(string, string) Task~bool~
        #WriteContentSync(string, string) bool
    }

    class JsonFileHandler {
        #GetFileExtension() string
        #ReadContentAsync(string) Task~string~
        #WriteContentAsync(string, string) Task~bool~
        #WriteContentSync(string, string) bool
    }

    class CompressedJsonFileHandler {
        #GetFileExtension() string
        #ReadContentAsync(string) Task~string~
        #WriteContentAsync(string, string) Task~bool~
        #WriteContentSync(string, string) bool
    }

    class FileHandlerFactory {
        <<static>>
        +TryCreate(FileHandlingType, out FileHandler) bool
    }

    JsonFileHandler --|> FileHandler : extends
    CompressedJsonFileHandler --|> FileHandler : extends
    FileHandlerFactory ..> FileHandlingType : reads
    FileHandlerFactory ..> FileHandler : creates
```

---

## Runtime Layout

```
Runtime/
├── FileHandler.cs                          ← abstract base (orchestration)
├── FileHandlerFactory.cs                   ← resolves a FileHandler from FileHandlingType
├── FileHandling/                           ← concrete format implementations
│   ├── JsonFileHandler.cs
│   └── CompressedJsonFileHandler.cs
└── Enums/
    └── FileHandlingType.cs
```

---

## Path Composition

Every public method that touches a path receives it **without** extension. Internally the base builds the full path as `$"{path}.{GetFileExtension()}"` before any `System.IO` call. This single rule keeps two guarantees:

1. Callers never hard-code `.json` or `.jsonz`; the format is owned entirely by the handler.
2. The same path can be listed back through `GetFiles`, which strips the extension again, so listings and reads use identical identifiers.

Directory creation is handled the same way: before any write, the base ensures the directory containing the composed path exists.

---

## Read / Write Delegation

```
Caller ──► FileHandler (public API)
              │  compose full path
              │  check existence / create directory
              │  log on failure
              ▼
          ReadContentAsync / WriteContentAsync   ◄── overridden per format
              │
              ▼
          System.IO  (plain text or GZip bytes)
```

`FileHandler` never reads or writes bytes itself. It delegates the raw transfer to these members:

- `ReadContentAsync(fullPath)` — returns the decoded text of an existing file.
- `WriteContentAsync(fullPath, content)` — writes the text to a temporary file next to the target and returns whether it succeeded. The base then replaces the target with it, so an interrupted write keeps the previous content.
- `WriteContentSync(fullPath, content)` — the same for `WriteFileSync`. By default it blocks on `WriteContentAsync`; both built-in handlers override it.

---

## Append Semantics

`AppendFileAsync` is format-neutral by design. Because a GZip stream cannot be appended to in place, the base reads the existing content back through `ReadContentAsync`, concatenates the new content, and rewrites the whole file through `WriteContentAsync`. The same path works identically for plain and compressed handlers; when the file does not exist yet, it is created with the given content.

---

## Design Decisions

### Why paths without extension?

The extension is a property of the *format*, not of the *data*. Keeping it out of the caller's hands means the decision of "plain vs compressed" lives in exactly one place — the handler — and can be driven from a serialized `FileHandlingType` without rewriting any call site.

### Why the Try-pattern and happy-path logging?

File I/O fails for expected reasons (missing file, locked path, permissions). Rather than throwing, every method returns a sentinel (`false`, `null`, or an empty array) and logs the cause through `UnityEngine.Debug`, so a single failed save never tears down a frame.

### Why no Newtonsoft dependency?

The system handles *files*, not *object graphs*. Serialization is the caller's concern — the Logger and Project modules serialize their own types through the **SerializeHandling** system and hand plain strings to the handler. Keeping FileHandling on pure `System.IO` means it needs no other package.

### Why keep the factory separate from the handlers?

`FileHandlerFactory` is the only place that maps the serializable `FileHandlingType` enum onto a concrete handler. Consumers that expose the enum in the Inspector resolve a handler through the factory; consumers that already know the format can simply `new` the handler directly.
