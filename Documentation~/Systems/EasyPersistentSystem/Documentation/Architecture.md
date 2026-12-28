# Architecture

## Overview

EasyPersistentSystem (EPS) separates three responsibilities:

| Layer | Responsibility |
|---|---|
| `EasyPersistentSystem` (facade) | **Entry point** — initialization guard, key/container validation, container registry, and routing to the right store. |
| `EpsContainerStore` | **Orchestration** — one per container file: serialization, append-only publication, the generation cache, write serialization, and compaction. |
| `Format` + `IO` | **Physical format** — the on-disk layout (`EpsHeader`, `EpsIndex`, `EpsIndexEntry`, `Crc32`) and the random-access reads and writes (`EpsFileReader`, `EpsFileWriter`). |

Serialization is delegated to the shared **SerializeHandling** system, so the physical format stays independent of how payloads are turned into bytes, and of the logical version of the stored data.

---

## File Format

Every container is a single file laid out in three regions:

```
SAVED FILE (.eps)
│
├── HEADER            (fixed 64 bytes)
│   ├── Magic Number        ("WPEP")
│   ├── Format Version
│   ├── Generation
│   ├── Index Offset
│   ├── Index Length
│   ├── Index Checksum       (CRC32 of the index bytes)
│   ├── Should Compact
│   └── Header Checksum       (CRC32 of the preceding header bytes)
│
├── DATA BLOCKS       (append-only, immutable once written)
│   ├── Block 1
│   ├── Block 2
│   └── Block N
│
└── INDEX             (rewritten at the end after every operation)
    ├── Entry 1  (key, start offset, length, checksum)
    ├── Entry 2
    └── Entry N
```

### Header

Fixed-size (`EpsConstants.HEADER_SIZE` = 64 bytes), little-endian, zero-padded. It carries everything needed to locate and trust the current state: the magic tag identifies the format, the generation marks the latest confirmed version, and the index offset/length/checksum locate and validate the current index. The header checksum covers the preceding header bytes. The magic, the checksum and the format version are validated on read: a container with another format version is reported as unreadable and is never overwritten.

### Data blocks

Each block is the serialized, UTF-8-encoded content of one value. Blocks carry no locating metadata — that is the index's job — and are **immutable once written**. Updating a key appends a new block at the end of the data region and leaves the previous one obsolete, so existing blocks are never moved and other keys' offsets never change.

### Index

The index lists only the **current** entries. Each entry pairs a key with the start offset, length, and CRC32 of its block. A fresh, complete index is appended after every write or delete, and the header is repointed to it — so each generation of the file carries one index describing its current content. Obsolete blocks and superseded indices remain physically in the file until compaction.

---

## Class Diagram

```mermaid
classDiagram
    class EasyPersistentSystem {
        <<static>>
        +Initialize(SerializeHandler, string) void
        +SaveAsync(T, string, string) Task~bool~
        +SaveBatchAsync(IEnumerable~EpsEntry~, string) Task~bool~
        +LoadAsync(string, string) Task~T~
        +ExistsAsync(string, string) Task~bool~
        +DeleteAsync(string, string) Task~bool~
        +DeleteContainerAsync(string) Task~bool~
        +GetKeysAsync(string) Task~IReadOnlyList~string~~
        +CompactAsync(string) Task~bool~
        +CompactAllAsync() Task~bool~
    }

    class EpsContainerStore {
        -SerializeHandler serializeHandler
        -SemaphoreSlim writeLock
        -EpsIndex cachedIndex
        -long deletedGeneration
        +SaveAsync(string, T) Task~bool~
        +LoadAsync(string) Task~T~
        +DeleteAsync(string) Task~bool~
        +DeleteContainerAsync() Task~bool~
        +CompactAsync() Task~bool~
    }

    class EpsHeader { <<struct>> +ToBytes() byte[] +TryParse(byte[], out EpsHeader) bool }
    class EpsIndex { +AddOrReplace(EpsIndexEntry) +Remove(string) bool +ToBytes() byte[] }
    class EpsIndexEntry { <<struct>> +Key +StartOffset +Length +Checksum }
    class EpsFileReader { <<static>> +TryReadHeader() +TryReadIndex() +TryReadBlock() }
    class EpsFileWriter { <<static>> +TryAppendBlock() +TryAppendIndex() +TryWriteHeader() }
    class Crc32 { <<static>> +Compute(byte[]) uint }

    EasyPersistentSystem ..> EpsContainerStore : routes to
    EpsContainerStore ..> EpsFileReader : reads
    EpsContainerStore ..> EpsFileWriter : writes
    EpsContainerStore ..> EpsIndex : caches
    EpsFileReader ..> EpsHeader : parses
    EpsFileReader ..> EpsIndex : parses
    EpsHeader ..> Crc32 : checksums
    EpsIndex ..> EpsIndexEntry : holds
```

---

## Runtime Layout

```
Runtime/
├── EasyPersistentSystem.cs          ← static facade (guard, validation, container registry)
├── EpsContainerStore.cs             ← per-container orchestration (internal)
├── POCOs/
│   └── EpsEntry.cs                  ← batch entry (key + object data)
├── Format/
│   ├── EpsConstants.cs             ← magic, format version, header size
│   ├── EpsHeader.cs               ← fixed header serialize/parse + validation
│   ├── EpsIndex.cs                ← ordered current entries + lookup + serialize/parse
│   ├── EpsIndexEntry.cs           ← one current entry
│   └── Crc32.cs                   ← CRC32 (0xEDB88320)
└── IO/
    ├── EpsFileReader.cs           ← validated random-access reads
    └── EpsFileWriter.cs           ← append blocks/index, rewrite header
```

---

## Container → File Mapping

The facade validates each container name (non-empty, no invalid file-name characters) and maps it to a single flat file: `{baseDirectory}/{container}.eps`. A registry of `EpsContainerStore` instances is created lazily, one per container, so concurrent calls to the same container share one store (and therefore one write lock and one cache).

A missing file is a valid empty state: `LoadAsync` → `default`, `ExistsAsync` → `false`, `GetKeysAsync` → empty, `DeleteAsync` → `false`. The first `SaveAsync` creates the file with a header, the first block, and an index.

---

## Writing — Append-only + Safe Publication

A save (single or batch) never rewrites existing data:

1. Serialize **all** payloads first. If any serialization fails, abort before touching the file.
2. Load the current header and index (fresh from disk).
3. Append the new block(s) at the end of the file.
4. Build the new in-memory index: replace the reference for existing keys, add new ones.
5. Append the new index at the end of the file.
6. **Flush** the blocks and index to disk.
7. Rewrite the fixed header at offset 0, pointing at the new index and incrementing the generation.

Step 6 before step 7 is the safe-publication guarantee: the previous confirmed generation remains intact — its header still points at its index — until the new header is written. An interruption between the appends and the header rewrite leaves the appended bytes as unreferenced tail data, and the file still opens at the last valid generation.

`shouldCompact` is set when a write replaces an existing key, alone or in a batch, so compaction can later be decided from the header alone. A write that only adds new keys also leaves the superseded index in the file, but it does not request compaction.

### Deleting

A delete follows the same publication flow **without** appending a data block: drop the key from the index, append the new index, rewrite the header, and set `shouldCompact = true`. The deleted block stays in the file but is no longer reachable through the current index. `DeleteAsync` returns `true` only if the key existed.

### Deleting a container

`DeleteContainerAsync` takes the write lock, deletes the `.eps` file and the temp file of an interrupted compaction, and drops the cached index. The store remembers the last generation and the next file continues from it. Reads do not take the write lock, so repeating a generation would let a read that began before the deletion match the old index with the new file.

### Batch

A batch serializes every entry up front, appends all blocks, updates the index once, and publishes a single new generation — so an N-key write costs one index append and one header rewrite, not N.

---

## Reading — Generation-based Cache

Reads (`LoadAsync`, `ExistsAsync`, `GetKeysAsync`) are index-driven and never mutate the file:

1. Open the container and read + validate the header.
2. If the cached index's generation matches the header's generation, reuse the cached index. Otherwise read and validate the index from disk and cache it.
3. For a load, resolve the key in the index, validate the block's offset/length, read just that block, and validate its checksum before deserializing.

Because writes build a brand-new index instance and only publish it by replacing the cached reference, a reader holding an earlier snapshot keeps reading a consistent, immutable index even while a write is in progress. Writes are serialized per container by a `SemaphoreSlim(1,1)`; reads work on a coherent snapshot without taking that lock.

---

## Compaction

Compaction is explicit maintenance, never automatic. It reclaims the space of obsolete blocks and superseded indices by rebuilding the container from its current index only:

1. Open the container; read the header and current index. If `shouldCompact` is false, no-op and return `true`.
2. Create a temp file and reserve its header region.
3. For each current entry, read the live block (checksum-validated) and append it to the temp file, updating its offset.
4. Write a fresh index, then finalize the header with the new offsets, length, generation, and `shouldCompact = false`.
5. Validate the rebuilt file end to end (header, index, every block).
6. Atomically replace the original with the temp file (`File.Replace`, falling back to a move).

The original is preserved until the new file is validated, so a failure during compaction leaves the container intact. If the application exits before compaction runs, the container is still fully functional — obsolete blocks do not affect the current index — and it can be compacted on the next startup.

---

## Design Decisions

### Why append-only?

Ordinary saves and deletes are the hot path during play; moving blocks or recomputing offsets there would be costly and risky. Appending makes every write a tail operation whose cost depends on the new data and the number of keys, not on the size of the file, and defers the expensive reorganization to a maintenance step the game schedules itself.

### Why a separate index per generation?

A complete index at the end of each generation means publishing new state is a single header rewrite, and recovering after an interruption is just reading the last valid header. There is no partial-index state to reconcile.

### Why checksums and offset validation?

Blocks, the index, and the header each carry a CRC32, and every offset/length is bounds-checked before a physical read. Corruption (from a bad write, a truncated file, or external tampering) is detected before the bytes are trusted, and the operation fails safely instead of returning garbage.

### Why keep serialization external?

The physical format cares about bytes, offsets, and generations — not about object graphs. Delegating serialization to the **SerializeHandling** system lets the serializer evolve or be swapped without changing the file structure, and keeps the physical format version independent of the logical version of the data.
