# FAQ

---

## Why does `GetLabel` return `[section.label]` instead of an empty string?

The placeholder format makes missing or mistyped keys immediately visible in the UI during development — you can spot them at a glance without checking the console. An empty string would appear as a blank UI element with no obvious clue that something is wrong. In production, properly populated JSON files eliminate placeholders entirely.

---

## Can I have multiple `Localizer` instances in different scenes?

Nothing prevents it: each `LocalizerComponent` builds its own `Localizer`, with its own language and texts. The intended pattern is a single one, initialized once, wrapped in an `IService` and registered in `ServiceFactory` from a persistent bootstrap GameObject; `TryRegister` rejects a second registration.

---

## What happens if a section file is missing for the new language when calling `TryChangeLanguageAsync`?

It depends on whether the section is mandatory or optional:

- **A mandatory section is missing** — the switch is aborted immediately: `TryChangeLanguageAsync` returns `false`, the current language and translation table are left untouched, and a `LogError` names the missing section. Mandatory sections are loaded first precisely so a core section can never be absent after a successful switch.
- **An optional section is missing** — that single section is skipped for the target language, but it stays tracked. The switch still succeeds with the remaining sections, and the skipped section reappears automatically when you later switch to a language that provides it (it is never dropped permanently).

If nothing at all can be loaded for the requested language (e.g., the language folder does not exist), `TryChangeLanguageAsync` returns `false` and the current language is left unchanged, preventing a partial state.

---

## Do optional sections survive a language change?

Yes. The `Localizer` tracks every optional section you added with `TryAddSectionAsync`. Every language switch reloads the mandatory sections plus those tracked optional sections, so your optional sections are restored in the new language automatically — you do not need to re-add them after calling `TryChangeLanguageAsync`. If an optional section has no file in a given language it is skipped for that language only and comes back when a language that ships it is selected again.

---

## How do I add a new language to the project?

1. Create a new folder under `StreamingAssets/Localizations/` named exactly as the corresponding `LanguageType` enum value (e.g., `Korean`).
2. Add the translated files, with at least the mandatory sections, using the extension that matches the selected `File Handling Type` (`.json` for `PlainJson`, `.jsonz` for `CompressedJson`).
3. In the Unity Editor, open the `Localizer` component in the Inspector and click **Reload** to detect the new folder. The new language is picked up automatically from the catalog. If a section or a key is missing, the catalog logs a warning and loads the language anyway.
4. The language is now available to pass to `InitializeAsync` or `TryChangeLanguageAsync` at runtime.

---

## Can I add a language that is not in the `LanguageType` enum?

No. `LanguageType` is the authoritative list of supported languages, and the folder name must match an enum value exactly. To add an entirely new language, add a new value to the `LanguageType` enum, rebuild the project, create the matching `StreamingAssets` folder, and reload the Inspector catalog.

---

## Why is `Translator` internal?

`Translator` is the in-memory store and a pure implementation detail. Exposing it publicly would allow code outside the module to modify translation data directly — for example, removing a mandatory section or loading files for an unregistered language — bypassing all the validation that `Localizer` enforces, so it stays `internal`.

File I/O is not part of the Localizer itself: it lives in the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`), whose `FileHandler` and handlers are public. You still choose the file format through the public `FileHandlingType` enum: `PlainJson` reads `.json` files, and `CompressedJson` reads GZip-compressed `.jsonz` files. The handler is resolved when the `Localizer` is built from the type selected in the Inspector and wrapped in an internal `LocalizerStore`, so `Localizer` stays the only entry point that mutates translation state. The editor uses that very same FileHandling system and only keeps its own domain wrapper, `LocalizerEditorStore`, for listing folders and loading sections.

---

## What's the difference between the readable and compressed formats? What is `.jsonz`?

Both formats store the same data — a flat `key → value` JSON object per section. The difference is only how the file is written on disk, controlled by the `File Handling Type` in the Inspector:

- **Readable JSON (`.json`)** — plain, human-readable UTF-8 JSON. Easy to inspect, diff, and hand-edit. Select `PlainJson`.
- **Compressed JSON (`.jsonz`)** — the same JSON content compressed with GZip. Smaller on disk at the cost of not being directly readable; the runtime decompresses it to UTF-8 in memory when loading. Select `CompressedJson`.

The file extension must match the selected format (`.json` or `.jsonz`); otherwise the runtime will not find the section files.

---

## Is Localizer thread-safe?

No. `Localizer` and `Translator` are designed to be called from the Unity main thread only. `LocalizerStore.LoadSectionLabelsAsync` performs async file I/O, but its results are consumed back on the main thread via `await`. Do not call `Localizer` members from background threads.
