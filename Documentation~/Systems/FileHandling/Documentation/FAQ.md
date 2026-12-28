# FAQ

## General

### Q: Do I pass the file extension in the path?

**No.** Every method takes a path **without** extension. The handler appends its own (`json` for `JsonFileHandler`, `jsonz` for `CompressedJsonFileHandler`). This lets you switch formats without touching any call site.

---

### Q: How do I choose between plain and compressed storage?

Create the handler you want directly (`new JsonFileHandler()` or `new CompressedJsonFileHandler()`), or resolve it from a `FileHandlingType` through `FileHandlerFactory.TryCreate`. Exposing the `FileHandlingType` enum as a serialized field lets the format be picked in the Inspector.

---

### Q: Does the system serialize my objects for me?

**No.** FileHandling deals with files, not object graphs. Serialize your data to a string (for example with Newtonsoft.Json) and pass that string to `WriteFileAsync` / `TryCreateFileAsync`; deserialize the string returned by `ReadFileAsync`. This is why the system has no serialization dependency.

---

## Behavior

### Q: What does `ReadFileAsync` return when the file is missing or empty?

`null`. A message is logged through `UnityEngine.Debug`, but no exception is thrown.

---

### Q: Does `DeleteFile` fail when the file does not exist?

**No.** It returns `true` whenever the file is gone, including when it was never there. It returns `false` only on an actual error.

---

### Q: How does `AppendFileAsync` work on a compressed file?

A GZip stream cannot be appended to in place, so the method reads the existing content back, concatenates the new content, and rewrites the whole file. The behavior is identical for plain and compressed handlers, and the file is created when it does not exist yet.

---

### Q: Do I need to create directories before writing?

**No.** `TryCreateFileAsync`, `WriteFileAsync`, `WriteFileSync`, and `AppendFileAsync` create any missing directories in the composed path before writing.

---

## Listings

### Q: Do `GetFiles` results include the extension?

**No.** `GetFiles` returns file names **without** extension and only for files matching the handler's own format, so the names can be fed straight back into `ReadFileAsync`. `GetDirectories` returns the leaf names of subdirectories.

---

### Q: What do the listing methods return for a directory that doesn't exist?

An empty array. They are safe to call without a prior `DirectoryExists` check.

---

## Dependencies

### Q: Does FileHandling depend on any packages?

**No.** It uses only `System.IO` and `System.IO.Compression`, plus `UnityEngine.Debug` for logging. There is no Newtonsoft.Json dependency and no render-pipeline or input assumptions.
