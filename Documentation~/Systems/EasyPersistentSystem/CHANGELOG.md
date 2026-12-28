# Changelog

All notable changes to the **EasyPersistentSystem** system will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-12-31

### Added

- `EasyPersistentSystem` static facade with an initialization guard: `Initialize(SerializeHandler, string)` sets the serializer (default `JsonSerializeHandler`) and base directory (default `persistentDataPath/EasyPersistent`), and every operation checks `IsInitialized` before running, returning a safe default otherwise.
- Public async API: `SaveAsync<T>(data, key, container)`, `SaveBatchAsync(entries, container)`, `LoadAsync<T>(key, container)`, `ExistsAsync(key, container)`, `DeleteAsync(key, container)`, `DeleteContainerAsync(container)`, `GetKeysAsync(container)`, `CompactAsync(container)`, and `CompactAllAsync()`.
- `EpsEntry` POCO (`Key`, `Data`) for batch writes, keeping the payload as `object` so each value is deserialized into its concrete type on load.
- Append-only binary file format: fixed `HEADER` (magic `WPEP`, format version, generation, index offset/length/checksum, should-compact flag, header checksum) + immutable `DATA BLOCKS` + a full `INDEX` written at the end of each operation.
- Safe publication of writes: blocks and the new index are appended and flushed before the header is repointed and its generation incremented, so an interruption recovers the last valid generation.
- Generation-based in-memory index cache per container, reloaded only when the on-disk generation differs.
- Per-container write serialization via `SemaphoreSlim(1,1)`, with reads working on a coherent index snapshot.
- Compaction that rebuilds a container into a temp file using only current blocks, validates it, and atomically replaces the original; it no-ops when the header's should-compact flag is clear.
- CRC32 integrity checks (`Crc32`, polynomial `0xEDB88320`) for the header, the index, and every block; offsets and lengths are validated before any physical read.
- Container → file mapping: a validated flat container name maps to `{baseDirectory}/{container}.eps`.
- Serialization delegated to the shared **SerializeHandling** system, keeping the physical format independent of the serializer and of the logical version of the stored data.
- XML documentation on all public and internal members.
