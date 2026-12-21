---
title: How would you detect an LSP violation without running the code?
level: mid
summary: Read each override against the base method's implied contract — parameters accepted, return guarantees, exceptions thrown — and look for type-checks or overridden state mutations.
tags: [solid, lsp, code-review]
related: [solid/signs-of-lsp-violation, solid/silent-lsp-violation]
---

Detecting LSP violations statically — during code review, without executing anything — comes down to comparing every override against the **contract implied by the base type**, checking three things:

1. **Preconditions** — does the override accept every input the base method accepted, or does it add new restrictions (throwing on inputs that used to work)?
2. **Postconditions** — does the override deliver everything the base method promised (same return guarantees, same invariants on shared/inherited state), or does it deliver less?
3. **Exceptions** — does the override introduce new exception types the base method’s callers were never written to catch?

In review, this shows up as reading each `override` method side-by-side with its base implementation and asking “would code written and tested against the base type still behave identically if I swap in this subclass?” — a purely textual/mental exercise, no execution needed.

## Where and how is this used in practice?

```csharp
public class Repository<T>
{
    // Contract: returns matching items, or an empty list if none match. Never null.
    public virtual List<T> Find(Func<T, bool> predicate) => new();
}

public class CachedRepository<T> : Repository<T>
{
    // Static review catches this: returns null on a cache miss instead of an empty list —
    // a weakened postcondition, even though it compiles and often "looks" fine in testing.
    public override List<T> Find(Func<T, bool> predicate) =>
        _cache.TryGetValue(predicate, out var result) ? result : null!;
}
```

A reviewer doesn’t need to run this to catch the bug — reading the base class’s documented “never null” guarantee against the override’s `null!` return is enough. This is exactly why LSP is often checked via **design-by-contract discipline** (documenting pre/postconditions explicitly) and code review checklists, rather than relying on tests to eventually surface the mismatch.
