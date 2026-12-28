# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `Pool` class — a lazy, multi-type object pool keyed by the static type parameter `T` used at the call site, with an optional per-type capacity limit.
- `Pool(int? maxSizePerType = null)` constructor — sets the optional maximum number of instances retained per type.
- `bool TryGet<T>(out T entity)` — retrieves a pooled instance of `T`, or returns `false` when none is available.
- `bool TryReturn<T>(T entity)` — returns a single instance, lazily creating the type-specific pool on first use.
- `bool TryReturn<T>(IEnumerable<T> entities, out int entitiesAdded)` — returns a sequence, reporting how many instances were stored.
