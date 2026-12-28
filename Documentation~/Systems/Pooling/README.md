# Pooling

A lazy, multi-type object pool for Unity. Store and reuse instances keyed by the static type parameter `T` used at the call site — not the object's runtime type — with an optional per-type capacity limit. The pool is object-agnostic — it only stores and provides instances; it never creates, resets, or destroys them.

---

## Features

- **Multi-type in one pool** — a single `Pool` holds many types at once, each keyed by the static type parameter `T` used at the call site.
- **Lazy allocation** — a type-specific pool is created only the first time an instance of that type is returned.
- **Optional per-type cap** — pass `maxSizePerType` to bound retained instances; returns beyond the cap are discarded.
- **`Try` semantics** — every operation returns a `bool` and never allocates on the empty/full path.
- **Bulk return** — return a whole sequence at once and learn how many instances were stored.
- **Object-agnostic** — the pool does not create or reset objects; the caller owns instantiation and cleanup.
- **Pure C# class** — no `MonoBehaviour`, no static state; plug it into any architecture.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using WealksPlayground.Systems.Pooling.Runtime;

public class ProjectileSpawner {
    // Keep at most 32 retained instances per type.
    private readonly Pool pool = new Pool(maxSizePerType: 32);

    public Projectile Spawn() {
        // Reuse a pooled instance, or create one when the pool is empty.
        if (!pool.TryGet<Projectile>(out var projectile))
            projectile = new Projectile();

        return projectile;
    }

    public void Despawn(Projectile projectile) {
        // Hand the spent instance back so it can be reused later.
        pool.TryReturn(projectile);
    }
}
```

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Internal structure, data flow, and design decisions |
| [API Reference](Documentation/API.md) | Full public API with signatures, type parameters, and exceptions |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

---

## License

[MIT](LICENSE.md)
