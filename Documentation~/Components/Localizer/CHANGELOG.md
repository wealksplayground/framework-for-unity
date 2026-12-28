# Changelog

All notable changes to the **Localizer** module will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `LocalizerComponent` MonoBehaviour — holds the Inspector configuration (mandatory sections, file handling type and available languages) and builds the `Localizer` it exposes.
- `Localizer` class — runtime localization. Exposes `AvailableLanguages` and `Language`.
- `InitializeAsync(LanguageType)` — loads all mandatory sections for the initial language. When the language is not available or a mandatory section is missing, it logs an error and changes nothing.
- `GetLabel(string, string)` — retrieves a localized string by section and label; returns `[section.label]` as fallback.
- `TryAddSectionAsync(string)` — asynchronously loads an optional section for the current language.
- `TryRemoveSection(string)` — unloads an optional section from memory; mandatory sections are protected.
- `TryChangeLanguageAsync(LanguageType)` — reloads the mandatory sections and the added optional sections for a new language atomically. It keeps the current language when a mandatory section is missing. An optional section that is missing is skipped, and returns with a language that provides it.
- `LanguageType` enum with 14 supported languages: Spanish, English, French, German, Italian, Russian, Portuguese, Japanese, Chinese Simplified, Chinese Traditional, Korean, Polish, Arabic, and Catalonian (plus the `None` sentinel).
- `ILocalizerProvider` interface — abstraction for localized-text providers, exposing the `OnRefreshTranslation` event, the `IsInitialized` flag, and `GetLocalizedText(string, string)`.
- Internal `Translator` class for in-memory label lookups (`section → label → text`).
- `LocalizerStore` (`Runtime/Files/`) and `LocalizerEditorStore` (`Editor/Files/`) — internal domain wrappers around a `FileHandler` from the shared **FileHandling** system and a `SerializeHandler` from the shared **SerializeHandling** system. The runtime one loads sections; the editor one also lists the language folders and their sections.
- File format selected with the `FileHandlingType` enum of the **FileHandling** system (`PlainJson` → `.json`, `CompressedJson` → `.jsonz`). File reading is disabled (with a `LogError`) when the type is `None` or invalid.
- Translation files resolved from `StreamingAssets/Localizations/{Language}/{Section}.{json|jsonz}`.
- Custom Unity Editor support: a `LocalizationCatalog` that scans `StreamingAssets` and a custom Inspector to select the file handling type and mandatory sections and browse the translations; available languages are detected automatically from the folder structure.
