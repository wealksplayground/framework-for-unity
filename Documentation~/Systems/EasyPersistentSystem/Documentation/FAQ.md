# FAQ

## General

### Q: Is EasyPersistentSystem a MonoBehaviour or a service?

Neither. It is a static utility, like a factory that holds internal state. Call `Initialize` once and use it from anywhere; there is no component to attach and nothing to register with `ServiceFactory`.

---

### Q: What is a container, and how does it map to a file?

A container is a logical group of keys. Each container maps to exactly one physical `{container}.eps` file under the base directory. On Windows and macOS, names that differ only in case refer to the same container. The container name must be a legal file name — no path separators or invalid characters.

---

## Behavior

### Q: What do I get for a key or container that doesn't exist?

Safe defaults: `LoadAsync` returns `default(T)`, `ExistsAsync` returns `false`, `GetKeysAsync` returns an empty list, and `DeleteAsync` returns `false`. The first `SaveAsync` creates the container file.

---

### Q: When does `DeleteAsync` return `true`?

Only when the key existed and was removed. A missing key, a missing container, or an error all return `false`.

---

### Q: How do I delete a whole save?

Call `DeleteContainerAsync`: it deletes the file of the container with all its keys. `DeleteAsync` only removes one key, and the file stays even when no key is left. With one container per save slot, deleting a slot is a single call.

---

### Q: I called an operation before `Initialize`. What happens?

The operation logs an error and returns a safe default (`false`, `default(T)`, or an empty list). No file is touched. Call `Initialize` once during startup to avoid this.

---

### Q: Why didn't my updated/deleted data free any disk space?

Writes are append-only: updating or deleting a key leaves its old block in the file and marks the container for compaction. Space is reclaimed only when you call `CompactAsync` or `CompactAllAsync`, or when `DeleteContainerAsync` deletes the whole file.

---

## Safety

### Q: What happens if the game crashes mid-write?

The new blocks and index are flushed before the header is repointed, so a crash before the header rewrite leaves the file at its last valid generation. The appended-but-unreferenced bytes are ignored on the next open and disappear the next time that a compaction rebuilds the file.

### Q: What if the game exits before compaction runs?

Nothing is lost. Obsolete blocks never affect the current index, so the container stays fully functional and can be compacted on a later startup. A good pattern is to compact flagged containers at startup and/or shutdown.

### Q: How is corruption detected?

The header, the index, and every block carry a CRC32, and all offsets and lengths are validated before any read. A mismatch fails the operation safely instead of returning corrupt data.

---

## Concurrency

### Q: Can I write to the same container from multiple places at once?

Yes. Writes and compactions on a container are serialized by a per-container `SemaphoreSlim`, so they never race on the same generation. Reads work on a coherent index snapshot and are not blocked by writes.

### Q: Do reads block while a write is happening?

No. A read uses the cached index for the current generation (or reloads it when the generation changed). Because a write publishes a brand-new index by swapping the reference, an in-flight read keeps using a consistent, immutable snapshot.

---

## Serialization

### Q: Can I change how data is serialized?

Yes. Pass a different `SerializeHandler` to `Initialize`. The physical file format is independent of the serializer, so changing it does not affect the on-disk layout. The default is `JsonSerializeHandler`.

### Q: Do my save types need anything to work in a build?

Only if the project uses a **Managed Stripping Level** of `Medium` or `High`: mark them and their members with `[Preserve]`, as explained in the [SerializeHandling FAQ](../../SerializeHandling/Documentation/FAQ.md).

### Q: Why is `EpsEntry.Data` typed as `object`?

Batch entries can mix types. The value is serialized as `object`, and `LoadAsync<T>` deserializes it back into the concrete `T` you request, so heterogeneous payloads in one container work correctly.
