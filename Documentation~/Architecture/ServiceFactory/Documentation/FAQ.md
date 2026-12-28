# FAQ

## Q: Why a static class instead of a singleton?

A singleton couples every consumer to a concrete instance and needs a scene object or lazy initializer to exist. `ServiceFactory` is a plain static class: there is nothing to instantiate, nothing to find in the scene, and the registry is available from the first frame. Services keep living wherever they naturally belong — the factory only holds references to them and hands them out by type.

---

## Q: Should I cache the service returned by TryGet?

No. A service's lifetime is independent of its consumers', so a cached reference can outlive the registration and end up pointing at a destroyed object after a scene change or a `TryUnregister`. Call `TryGet<T>` at the point of use — it always reflects the current registry, and the `bool` result lets you handle the "not available" case cleanly.

---

## Q: What happens if I register the same type twice?

The second `TryRegister<T>` is a no-op: it leaves the existing entry untouched and returns `false`. This is intentional — silently overwriting a service that other systems already resolved is almost always a bug. To replace a service deliberately, call `TryUnregister<T>()` first, then `TryRegister<T>(...)`.

---

## Q: Should I register by interface or by implementation?

By interface. Registering under an interface that extends `IService` (for example `TryRegister<IAudioService>(this)`) is what keeps consumers decoupled from the concrete class — they ask for a capability, not a type, so the implementation can be swapped or mocked without touching any call site. The service is stored under exactly the type argument you pass, so always pass the contract you want consumers to depend on.

---

## Q: What does TryRegister do if I pass a null service?

It returns `false`. A null service is rejected the same way as an already-registered type — through the `bool` return, not an exception — so the call stays part of ordinary control flow.

---

## Q: When should I call Clear?

Use `Clear` to tear down a whole context at once — for example between play-mode tests or on a full session reset — so no stale registrations leak into the next context. During normal play, prefer `TryUnregister<T>(this)` in each service's `OnDestroy` to keep the registry in sync with the Unity lifecycle.

---

## Q: Do I need to clear the registry when using "Enter Play Mode without Domain Reload"?

No — the factory does it for you. A `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` hook calls `Clear()` at the start of every play session, so the static registry always begins empty even when Domain Reload is disabled and static state would otherwise persist. This prevents services (and their now-destroyed backing objects) from a previous session from leaking into the next one. You only call `Clear` yourself when you want to reset mid-session, as described above.
