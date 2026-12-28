# Changelog

All notable changes to the **SerializeHandling** system will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-12-31

### Added

- `SerializeHandler` abstract base that centralizes the Try-pattern wrapping and error logging around the format-specific `object <-> string` conversion: `TrySerialize<T>(T, out string)` and `TryDeserialize<T>(string, out T)`.
- `TryDeserialize` returns `false` for null/empty content and for a null deserialized result, so callers get a single, uniform failure signal.
- `JsonSerializeHandler` converting object graphs to and from compact JSON via Newtonsoft.Json.
- `SerializeHandlingType` enum (`None`, `Json`) selecting the serialization format; suitable for serialization in the Inspector.
- `SerializeHandlerFactory.TryCreate` resolving a `SerializeHandler` from a `SerializeHandlingType`.
- Single serialization abstraction of the components: `Project`, `Logger`, `Localizer` and `Dialogue` serialize through a `SerializeHandler` instead of calling `Newtonsoft.Json.JsonConvert` directly.
- XML documentation on all public and protected members.
