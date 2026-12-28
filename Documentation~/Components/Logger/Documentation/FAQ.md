# FAQ

---

## Can I have multiple `Logger` instances?

Nothing prevents it: each `LoggerComponent` builds its own `Logger`, which writes to its own session file. The intended pattern is a single one, wrapped in an `IService` and registered in `ServiceFactory` from a persistent bootstrap GameObject; `TryRegister` rejects a second registration.

---

## What happens if `File Handling Type` is `None`?

No handler is created from the shared **FileHandling** system (`FileHandlerFactory.TryCreate` fails), so a `LogError` is written when the `Logger` is built and file dumping is disabled for the run. Messages are still filtered, buffered in memory, and mirrored to the Unity console, but nothing is persisted to disk — and `GetSessionsAsync`/`GetSessionAsync` return empty lists. Select `PlainJson` or `CompressedJson` to enable persistence.

---

## What's the difference between the readable and compressed formats? What is `.jsonz`?

Both formats store the same data — a list of `LogMessage` records serialized as JSON. The difference is only how the file is written on disk, controlled by the `File Handling Type` in the Inspector:

- **Readable JSON (`.json`)** — plain, human-readable UTF-8 JSON. Easy to inspect and diff. Select `PlainJson`.
- **Compressed JSON (`.jsonz`)** — the same JSON content compressed with GZip. Smaller on disk at the cost of not being directly readable; it is decompressed to UTF-8 in memory when read back. Select `CompressedJson`.

---

## When are logs written to a file?

Messages accumulate in an in-memory buffer. They are written to the session file and removed from memory in the following situations (provided a valid handler is present):

- **Buffer overflow** — the buffer exceeds `maxLogMessages`. The flush runs asynchronously.
- **`FlushAsync()`** — called explicitly from external code; allows forcing a flush before a critical transition or from a debug menu.

Until then, messages live only in memory (and in the Unity console). The module does not hook the application lifecycle, so flush when quitting or going to the background from the code that owns the logger. Blocking on the task there is safe:

```csharp
private void OnApplicationQuit() => logger.FlushAsync().GetAwaiter().GetResult();
```

---

## Where are the logs stored?

Under `persistentDataPath/Logger/`, with one file per session named `{sessionHash}.{ext}` — where `sessionHash` follows the format `yyyyMMdd_HHmmss_{8-char-guid}` (e.g., `20261002_103045_a3f2c1d0`) and `ext` is `json` or `jsonz` depending on the selected `File Handling Type`. Each dump merges the new messages with those already stored for that session. `persistentDataPath` is used because `StreamingAssets` is read-only at runtime on several platforms (Android, iOS, WebGL).

---

## How do I retrieve the logs of a session?

Await `GetSessionsAsync()` to list the identifiers of every session stored on disk, then pass one to `GetSessionAsync(sessionHash)` to load its `LogMessage` entries. Both return empty lists when no valid file handler is available (and `GetSessionAsync` also returns empty if the session file does not exist).

---

## How do I keep the logs from piling up?

Each run writes a new file, and the module does not delete any by itself. Delete the old ones with `DeleteSessionAsync(sessionHash)`, for example when the game starts. The identifiers begin with the date, so this keeps the ten newest sessions (it needs `using System.Linq;`):

```csharp
var sessions = await logger.GetSessionsAsync();
foreach (var session in sessions.OrderByDescending(name => name).Skip(10))
    await logger.DeleteSessionAsync(session);
```

`GetSessionsAsync` only lists the files of the selected `File Handling Type`, so the ones of the other format have to be deleted with a logger that uses it.

---

## Is the Logger thread-safe?

No. `Logger` is designed to be called from the Unity main thread only. Dumping uses async file I/O that finishes on another thread; a lock protects the message buffer and a semaphore prevents overlapping writes, but the rest of the class is not synchronized. Do not call `Logger` members from background threads.
