---
title: What are generic constraints?
level: junior
summary: Constraints (the where clause) restrict what types can be substituted for a generic type parameter, letting generic code call members that aren't available on every possible type — a required interface, a base class, a constructor, or a value/reference type restriction.
tags: [csharp, generics]
related: [csharp/what-are-generics]
---

By default, a generic type parameter `T` can be substituted with **any** type, which means the compiler only lets you use members guaranteed to exist on every possible type — essentially just `object`’s members (`ToString()`, `Equals()`, `GetType()`). To call anything more specific (`CompareTo`, a specific constructor, arithmetic operators), you need to **constrain** `T` to guarantee it actually has that capability, using a `where` clause.

Common constraint kinds:

- **`where T : SomeInterface`** — `T` must implement a specific interface, unlocking that interface’s members (e.g. `where T : IComparable<T>` to call `.CompareTo()`).
- **`where T : SomeBaseClass`** — `T` must inherit from a specific class.
- **`where T : class`** — `T` must be a reference type (allows `null` checks, reference equality).
- **`where T : struct`** — `T` must be a non-nullable value type.
- **`where T : new()`** — `T` must have a public parameterless constructor, allowing `new T()` inside the generic code.
- **Multiple constraints** can be combined: `where T : class, IComparable<T>, new()`.

Without the right constraint, code that’s obviously “correct” from a human’s perspective (calling `.CompareTo()` on something that’s clearly comparable) simply won’t compile, because the compiler can’t assume anything about an unconstrained `T` beyond what `object` guarantees.

## Where and how is this used in practice?

```csharp
// Without a constraint, this doesn't compile — the compiler can't assume T has CompareTo.
// static T FindMax<T>(T a, T b) => a.CompareTo(b) > 0 ? a : b; // Compile error!

// WITH the constraint, CompareTo becomes available because it's guaranteed to exist.
static T FindMax<T>(T a, T b) where T : IComparable<T> =>
    a.CompareTo(b) > 0 ? a : b;

// new() constraint — needed to instantiate T inside generic code.
public class ObjectPool<T> where T : new()
{
    private readonly Stack<T> _pool = new();
    public T Rent() => _pool.Count > 0 ? _pool.Pop() : new T(); // Requires new() constraint.
    public void Return(T item) => _pool.Push(item);
}

// Multiple constraints combined.
public class Repository<T> where T : class, IEntity, new()
{
    public T CreateNew() => new T();          // Needs new().
    public void Validate(T entity) => entity.Validate(); // Needs IEntity.
    // T can be compared for null with `is null` safely, since `class` guarantees a reference type.
}
```

`FindMax<T>` only compiles once `T` is constrained to `IComparable<T>`, because that’s the compiler’s only guarantee that whatever concrete type gets substituted for `T` will actually have a `.CompareTo()` method to call — constraints are what let generic code safely use members beyond the bare minimum `object` provides.
