---
title: What are access modifiers (public, private, protected)?
level: junior
summary: Keywords that control which code can see and use a class member, forming the basis of encapsulation.
tags: [encapsulation, oop-fundamentals]
related: [oop/encapsulation-vs-abstraction, oop/properties-getters-setters]
---

Access modifiers control the visibility of a class member (or the class itself) from other code. The core C# modifiers are:

- **`public`** — accessible from anywhere.
- **`private`** — accessible only within the declaring class (the default if omitted).
- **`protected`** — accessible within the declaring class and its subclasses.
- **`internal`** — accessible only within the same assembly.
- **`protected internal`** / **`private protected`** — combinations of the above.

```csharp
public class Account
{
    private decimal _balance;              // only Account itself can touch this
    protected void ApplyInterest() { }      // Account and subclasses can call this
    public decimal Balance => _balance;     // anyone can read this
}
```

These modifiers are the language-level enforcement mechanism behind encapsulation: without them, every field and method would be equally reachable from anywhere, and a class could never guarantee its own invariants.

## Where and how is this used in practice?

A typical layered design uses access modifiers to make the intended API surface explicit and keep implementation details swappable:

```csharp
public class OrderRepository
{
    private readonly DbConnection _connection;      // implementation detail, hidden

    public async Task<Order> GetByIdAsync(int id)    // public API
    {
        return await QueryOrderAsync(id);            // internal helper
    }

    private Task<Order> QueryOrderAsync(int id) => /* ... */ null!;
}
```

Callers of `OrderRepository` can only ever call `GetByIdAsync` — they have no way to reach `_connection` or `QueryOrderAsync` directly, so the internal query logic and connection handling can be refactored freely without breaking any consumer.
