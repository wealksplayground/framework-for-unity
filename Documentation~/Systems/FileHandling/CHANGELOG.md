# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-12-31

### Added

- `FileHandler` abstract base that centralizes path composition (it appends the extension of the handler), directory creation, existence checks, listings, and error logging.
- Public file lifecycle API on `FileHandler`: `FileExists`, `DirectoryExists`, `TryCreateFileAsync`, `ReadFileAsync`, `WriteFileAsync`, `WriteFileSync`, `AppendFileAsync`, `DeleteFile`, `GetFiles`, and `GetDirectories`. File paths are passed without extension.
- `JsonFileHandler` storing plain UTF-8 `.json` files via `System.IO`.
- `CompressedJsonFileHandler` storing GZip-compressed `.jsonz` files, compressing and decompressing their UTF-8 content in memory.
- `FileHandlingType` enum (`None`, `CompressedJson`, `PlainJson`) selecting the storage format; suitable for serialization in the Inspector.
- `FileHandlerFactory.TryCreate` resolving a `FileHandler` from a `FileHandlingType`.
- No external dependencies: pure `System.IO` and `System.IO.Compression`.
