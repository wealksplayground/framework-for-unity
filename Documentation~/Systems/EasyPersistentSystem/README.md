# EasyPersistentSystem

An autonomous, static persistence system for Unity (EPS for short). It reads and writes only the blocks that belong to the keys you ask for, avoiding full-file reads and rewrites, and uses an append-only format so ordinary saves and deletes never rewrite existing data. Reclaiming wasted space is deferred to a separate, explicit compaction step.

It is a static utility — not a MonoBehaviour and not a ServiceFactory service. Call `Initialize` once, then use it from anywhere.

## Features

- **Key/container model** — values are stored under a `key` inside a `container`; each container maps to one physical `{container}.eps` file.
- **Block-level I/O** — a load reads just the one block for the requested key, validated by checksum, instead of parsing the whole file.
- **Append-only writes** — saves and deletes append new data and a fresh index at the end of the file; existing blocks are never moved or overwritten.
- **Safe publication** — the new blocks and index are flushed to disk before the header is repointed, so an interruption mid-write recovers the last valid generation.
- **Generation-based cache** — the in-memory index is reused while the on-disk generation matches, and reloaded only when it changes.
- **Batch writes** — `SaveBatchAsync` publishes many keys as a single new generation.
- **Explicit compaction** — `CompactAsync` / `CompactAllAsync` rebuild containers to reclaim obsolete blocks, run when *you* decide (typically at startup or shutdown).
- **Container deletion** — `DeleteContainerAsync` removes a whole container file, for example to delete a save slot.
- **Swappable serializer** — payloads are converted through the shared **SerializeHandling** system, independent of the physical format.

## Requirements

- Unity 6000.3 or higher
- `com.unity.nuget.newtonsoft-json` (used by the default `JsonSerializeHandler`)

## Quick Start

```csharp
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.POCOs;

public class SaveExample : MonoBehaviour {
    private async Task RunAsync() {
        // 1. Initialize once (defaults: JSON serializer, persistentDataPath/EasyPersistent).
        EasyPersistentSystem.Initialize();

        // 2. Save a value under a key in a container.
        await EasyPersistentSystem.SaveAsync(new[] { 1, 2, 3 }, "inventory", "profile1");

        // 3. Load it back.
        var inventory = await EasyPersistentSystem.LoadAsync<int[]>("inventory", "profile1");

        // 4. Batch-save, query, and delete.
        await EasyPersistentSystem.SaveBatchAsync(new[] {
            new EpsEntry("gold", 120),
            new EpsEntry("level", 7)
        }, "profile1");

        var exists = await EasyPersistentSystem.ExistsAsync("gold", "profile1");
        var keys = await EasyPersistentSystem.GetKeysAsync("profile1");
        await EasyPersistentSystem.DeleteAsync("level", "profile1");

        // 5. Reclaim space when it suits you (e.g. on startup or shutdown).
        await EasyPersistentSystem.CompactAllAsync();

        // 6. Delete a whole container with its file (e.g. a save slot).
        await EasyPersistentSystem.DeleteContainerAsync("profile1");
    }
}
```

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | File format, append-only strategy, generation cache, and design decisions |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide to saving, loading, and compacting |
| [API Reference](Documentation/API.md) | Full public API for all classes |
| [FAQ](Documentation/FAQ.md) | Answers to common questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

## License

[MIT](LICENSE.md)
