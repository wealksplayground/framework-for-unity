# Getting Started

This guide walks you through setting up the Logger module from scratch, from adding the component to retrieving stored sessions.

---

## Step 1 — Add the component

1. Add an empty **GameObject** to your first scene (e.g., name it `Logger`).
2. Attach the **Logger** component (`LoggerComponent`, under **Wealk's Playground → Services**) to it.
3. The component builds its `Logger` on first access, and in `Awake` at the latest. It does not persist across scenes on its own: keep its GameObject in a persistent bootstrap, or call `DontDestroyOnLoad` yourself.

---

## Step 2 — Configure the component

In the Inspector:

- **Max Log Messages** — the maximum number of messages held in memory. Once the buffer exceeds this count and a valid file handler is present, its messages are dumped to the session file and removed from memory. `0` disables the automatic dump. Pick a value that balances how often you want to persist against memory use.
- **File Handling Type** — select the format used to store the session files: **Plain Json** (`.json`) for plain, human-readable files, or **Compressed Json** (`.jsonz`) for GZip-compressed files. `None` disables file dumping (an error is logged when the `Logger` is built).

---

## Step 3 — Initialize and use in code

Call `Initialize` once to set the minimum level, then log messages anywhere. A good place to initialize is a loading screen or a bootstrap MonoBehaviour:

```csharp
using UnityEngine;
using WealksPlayground.Components.Logger.Runtime;
using WealksPlayground.Components.Logger.Runtime.Enums;
using Logger = WealksPlayground.Components.Logger.Runtime.Logger; // UnityEngine also has a Logger

public class GameBootstrap : MonoBehaviour {
    [SerializeField]
    private LoggerComponent loggerComponent;

    private Logger logger;

    private void Awake() => logger = loggerComponent.Logger;

    private void Start() {
        logger.Initialize(LogLevelType.Information);

        logger.Information("Game started.");
        logger.Warning("Missing optional config; using defaults.");
        logger.Error("Save file could not be written.");
    }

    private void OnApplicationQuit() => logger.FlushAsync().GetAwaiter().GetResult();
}
```

Messages below the minimum level are not buffered or dumped. Every logged message is also mirrored to the Unity console with a level tag (`[INFO]`, `[WARNING]`, `[ERROR]`, …).

---

## Step 4 — Retrieve and delete stored sessions

Once messages have been dumped to disk, you can enumerate the stored sessions and load any of them:

```csharp
IReadOnlyList<string> sessions = await logger.GetSessionsAsync();

foreach (string sessionHash in sessions) {
    List<LogMessage> messages = await logger.GetSessionAsync(sessionHash);
    foreach (LogMessage message in messages)
        Debug.Log($"{message.RegisteredDate} [{message.LogLevel}] {message.Message}");
}
```

Both calls return empty lists when no valid file handler is available (and `GetSessionAsync` also returns empty if the session file does not exist).

Each run creates a new file. Delete the ones that you no longer need:

```csharp
await logger.DeleteSessionAsync(sessions[0]);
```

---

## Notes

- Session files are written to `persistentDataPath/Logger/`, one per run as `{sessionHash}.{json|jsonz}`, where `sessionHash` follows the format `yyyyMMdd_HHmmss_{8-char-guid}` (e.g., `20261002_103045_a3f2c1d0`).
- The file extension matches the selected **File Handling Type** (`.json` for **Plain Json**, `.jsonz` for **Compressed Json**).
- To reach the logger from anywhere, wrap it in an `IService` and register it in `ServiceFactory`.
- Pending messages are **not** flushed automatically when the app closes or goes to the background. Call `FlushAsync` from `OnApplicationQuit` and `OnApplicationPause`, as in Step 3.
- `Logger` is intended to be called from the Unity main thread only.
