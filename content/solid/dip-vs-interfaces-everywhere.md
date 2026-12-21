---
title: Why isn't DIP the same as "just use interfaces everywhere"?
level: mid
summary: DIP is about which direction the dependency points and who owns the abstraction — an interface that's still driven by the low-level implementation's shape satisfies neither.
tags: [solid, dip]
related: [solid/dependency-inversion-principle, solid/composition-root]
---

Slapping an `I` in front of every class name and extracting a matching interface doesn’t automatically satisfy DIP, because DIP is about **which direction the dependency points and who owns the abstraction** — not just “is there an interface somewhere.”

Two common ways this goes wrong even with interfaces everywhere:

- **The interface mirrors the implementation’s shape**, generated after the fact by extracting every public method of a concrete class (e.g. `ISqlOrderRepository` with SQL-flavored method names). High-level code technically depends on an interface, but that interface is still shaped by, and conceptually owned by, the low-level detail — the dependency direction hasn’t actually inverted.
- **The abstraction lives in the low-level module’s project/namespace** rather than being defined by (and living alongside) the high-level module that needs it. True DIP has the high-level module *own* the interface it depends on; the low-level module then depends on that interface to implement it — inverted from the naive direction.

## Where and how is this used in practice?

```csharp
// Looks like DIP (there's an interface!) but isn't: the abstraction is shaped by and
// owned alongside the SQL implementation, leaking SQL-flavored concepts upward.
public interface ISqlOrderRepository
{
    DataTable ExecuteOrderQuery(string sql);
}

// Genuine DIP: the high-level module defines the abstraction in its own terms —
// no SQL, no ADO.NET types — and the low-level module conforms to it.
public interface IOrderRepository
{
    Order? FindById(int id);
    void Save(Order order);
}

public class SqlOrderRepository : IOrderRepository
{
    public Order? FindById(int id) { /* SQL details hidden here */ return null; }
    public void Save(Order order) { /* SQL details hidden here */ }
}
```

`IOrderRepository` is defined in terms the business logic cares about (`Order`, `FindById`), with zero leakage of `DataTable` or SQL concepts — that’s what makes it a genuine abstraction the high-level module owns, rather than a thin interface wrapper around a low-level detail wearing an `I` prefix.
