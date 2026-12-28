# Getting Started

This guide walks through every step needed to use the Pooling system in a Unity project.

---

## Step 1 — Create a Pool

`Pool` is a plain C# class. Create one instance wherever it makes sense for your architecture — typically as a field on the system that owns the pooled objects.

```csharp
using WealksPlayground.Systems.Pooling.Runtime;

// Unbounded: each type-specific pool grows as needed.
var pool = new Pool();
```

To bound the memory the pool retains, pass a per-type limit:

```csharp
// At most 32 retained instances per type. Extra returns are discarded.
var pool = new Pool(maxSizePerType: 32);
```

The limit applies **per type**, not to the pool as a whole. A pool with `maxSizePerType: 32` can retain up to 32 `Projectile` instances *and* up to 32 `Particle` instances at the same time.

---

## Step 2 — Return instances to the pool

Hand a spent instance back with `TryReturn`. The first time a given type is returned, its type-specific pool is created automatically.

```csharp
Projectile projectile = /* an instance you are done with */;

bool stored = pool.TryReturn(projectile);
```

`TryReturn` returns `false` when the type-specific pool is already full — the instance is simply not retained, and you can let the garbage collector reclaim it, or destroy it when it is a `GameObject` or a component. It also returns `false` when that same instance is already in the pool. Passing `null` throws `ArgumentNullException`.

To return several instances at once, use the bulk overload and read back how many were stored:

```csharp
bool allStored = pool.TryReturn(spentProjectiles, out int added);
// 'added' is the number retained; iteration stops at the first rejection.
```

---

## Step 3 — Retrieve instances with the caller creating on miss

Ask the pool for a reusable instance with `TryGet`. Because the pool never creates objects, **the caller creates a new instance when `TryGet` returns `false`**.

```csharp
if (!pool.TryGet<Projectile>(out var projectile))
    projectile = new Projectile();

// 'projectile' is ready to use — either reused from the pool or freshly created.
```

This "get-or-create" pattern is the intended usage: the pool absorbs and hands back instances, while construction stays under your control.

---

## Step 4 — Put it together

A minimal spawner that reuses instances across its lifetime:

```csharp
using WealksPlayground.Systems.Pooling.Runtime;

public class ProjectileSpawner {
    private readonly Pool pool = new Pool(maxSizePerType: 64);

    public Projectile Spawn() {
        if (!pool.TryGet<Projectile>(out var projectile))
            projectile = new Projectile();

        projectile.Reset();
        return projectile;
    }

    public void Despawn(Projectile projectile) {
        pool.TryReturn(projectile);
    }
}
```

Note that resetting the instance (`projectile.Reset()`) is done by the caller — the pool does not touch object state.

---

## Notes

- **Keys are the static type parameter `T`.** An instance returned as `T` is retrieved as `T`, because the key is the static type argument at the call site, not the object's runtime type. If you return a `Projectile` through a `TryReturn<GameEntity>` call, it is pooled under `GameEntity` and will only be found by `TryGet<GameEntity>`.
- **The pool never resets an instance's state.** It stores references as-is; initialization and teardown are yours.
- **`Try` methods never throw on the empty/full path.** They throw only on a `null` argument.
