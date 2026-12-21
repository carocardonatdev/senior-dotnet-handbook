---
title: What signs indicate an LSP violation in code?
level: mid
summary: Type-checking on subclasses, overrides that throw or do nothing, strengthened preconditions, and weakened postconditions are the classic tells.
tags: [solid, lsp]
related: [solid/liskov-substitution-principle, solid/detecting-lsp-violation-statically]
---

Several recurring patterns signal an LSP violation:

- **Type-checking on the base type** — `if (shape is Square) { ... } else if (shape is Circle) { ... }` inside code that’s supposed to work polymorphically means the code doesn’t actually trust the substitution to hold.
- **An override that throws** — a subclass method that throws `NotSupportedException` or `NotImplementedException` for a case the base class’s contract implied it would handle.
- **An override that silently does nothing** — a “no-op” override, often just as dangerous as throwing, because callers assume the operation succeeded.
- **Strengthened preconditions** — the override requires stricter input than the base method did (e.g. rejecting inputs the base class accepted).
- **Weakened postconditions** — the override returns a weaker guarantee than the base method promised (e.g. returning `null` where the base type guaranteed non-null).
- **Empty or trivial `catch` blocks added only in the subclass** to swallow exceptions the base class would have let propagate, masking a behavioral difference.

## Where and how is this used in practice?

```csharp
public class ReadWriteCache<T>
{
    public virtual void Set(string key, T value) { /* ... */ }
    public virtual T Get(string key) => default!;
}

// LSP violation: throws for an operation the base type's contract supports.
public class ReadOnlyCache<T> : ReadWriteCache<T>
{
    public override void Set(string key, T value) =>
        throw new NotSupportedException("This cache is read-only.");
}
```

Any code written as `void Warm(ReadWriteCache<int> cache) => cache.Set("k", 1);` compiles fine against `ReadOnlyCache<int>` but throws at runtime — the override-that-throws pattern is the giveaway. The fix here is usually to split `ReadWriteCache<T>` into an `IReadableCache<T>` and an `IWritableCache<T>`, so `ReadOnlyCache<T>` only implements the interface it can honestly satisfy.
