# FAQ

---

## What does the Project module do?

It centralizes a game's project configuration. It loads a **read-only project definition** (`ProjectData`) shipped with the build and manages the **per-user preferences** (`UserData`) that change at runtime and persist across sessions. The project definition carries the game's `Name`, `Version`, `DefaultLanguage`, `IncludedLanguages`, and `MinimumLogLevel`; the user preferences currently carry the `SelectedLanguage`.

---

## Where are the project and user files stored?

- **Project definition** — `StreamingAssets/Project/project.<ext>`, read-only, shipped with the build.
- **User preferences** — `persistentDataPath/Project/user.<ext>`, written at runtime.

`<ext>` is `json` or `jsonz` depending on the selected `File Handling Type`. `persistentDataPath` is used for the user file because `StreamingAssets` is read-only at runtime on several platforms (Android, iOS, WebGL).

The module reads the project definition with regular file I/O, so it does not support Android and WebGL, where `StreamingAssets` is not a regular folder.

---

## What happens on the first run, when there is no user file yet?

`InitializeAsync` detects the missing user file and creates one with `SelectedLanguage` defaulting to the project's `DefaultLanguage`. From then on the file exists and is reused on subsequent runs. A user file that is empty or cannot be read is replaced in the same way.

---

## What happens if `File Handling Type` is `None`?

No handler is created from the shared **FileHandling** system (`FileHandlerFactory.TryCreate` fails), so a `LogError` is written when the `Project` is built and file handling is disabled for the run. `InitializeAsync` and `TryChangeLanguageAsync` return early (with a `LogError`) and nothing is read from or written to disk. Select `PlainJson` or `CompressedJson` to enable file handling.

---

## What's the difference between the readable and compressed formats? What is `.jsonz`?

Both formats store the same data serialized as JSON. The difference is only how the file is written on disk, controlled by the `File Handling Type` in the Inspector:

- **Readable JSON (`.json`)** — plain, human-readable UTF-8 JSON. Easy to inspect and diff. Select `PlainJson`.
- **Compressed JSON (`.jsonz`)** — the same JSON content compressed with GZip. Smaller on disk at the cost of not being directly readable; it is decompressed to UTF-8 in memory when read back. Select `CompressedJson`.

---

## How do I change the selected language?

Call `await project.TryChangeLanguageAsync(LanguageType.Spanish)`. It persists the new language to the user file and returns `true` on success. If the write fails (or no valid handler is available) it returns `false` and the in-memory selection is rolled back to its previous value, keeping the in-memory state and the persisted file consistent.

---

## Why is the project definition read-only?

The project definition is immutable configuration that describes the shipped game, so it is never written back at runtime — only the per-user preferences change. Keeping them separate lets the definition live in `StreamingAssets` (bundled, read-only) while the preferences live in `persistentDataPath` (writable on every platform).

---

## Which modules does Project depend on?

Four modules of the framework: **Localizer** (for `LanguageType`), **Logger** (for `LogLevelType`), **FileHandling** (for the `FileHandler`, the `FileHandlerFactory`, and the `FileHandlingType` enum), and **SerializeHandling** (for the `JsonSerializeHandler`). All of them must be present in the project.

---

## Is the Project thread-safe?

No. It is designed to be used from the Unity main thread only. File I/O is asynchronous, but it is triggered and consumed back on the main thread. Do not call `Project` members from background threads.
