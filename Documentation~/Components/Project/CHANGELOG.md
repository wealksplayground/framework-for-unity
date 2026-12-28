# Changelog

All notable changes to the **Project** module will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `Project` class — loads the read-only project definition and the per-user preferences through the configured file handler and exposes the current selection for the session. Built by `ProjectComponent` from the Inspector configuration.
- `InitializeAsync()` — loads the project definition; loads the user preferences or, when missing, creates them defaulting `SelectedLanguage` to the project's `DefaultLanguage`.
- `TryChangeLanguageAsync(LanguageType)` — persists the new language and rolls the in-memory selection back if the write fails.
- `ProjectData` property — the loaded project definition (`Name`, `Version`, `DefaultLanguage`, `IncludedLanguages`, `MinimumLogLevel`).
- `UserData` property — the loaded user preferences (`SelectedLanguage`).
- `ProjectComponent` MonoBehaviour — holds the Inspector configuration and builds the `Project` instance it exposes via its `Project` property. The `Project` resolves the `FileHandler` from the serialized `fileHandlingType`.
- `ProjectData` POCO (`struct`) — carries `Name`, `Version`, `DefaultLanguage`, `IncludedLanguages`, and `MinimumLogLevel`.
- `UserData` POCO (`struct`) — carries `SelectedLanguage`.
- `ProjectStore` (`Runtime/Files/`) — internal domain wrapper that keeps the Project's storage logic (project definition under `StreamingAssets/Project`, user preferences under `persistentDataPath/Project`, file naming, and serialization) on top of a `FileHandler` from the shared **FileHandling** system and a `SerializeHandler` from the shared **SerializeHandling** system.
- File I/O delegated to the shared **FileHandling** system (`WealksPlayground.Systems.FileHandling`): the handler is resolved with `FileHandlerFactory.TryCreate` from the Inspector's `FileHandlingType` (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`) and file handling is disabled (with a `LogError`) when the type is `None` or invalid.
- XML documentation on all public members.
