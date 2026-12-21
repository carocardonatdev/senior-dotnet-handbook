---
title: How would you apply DIP in a traditional layered architecture?
level: mid
summary: Define repository/service abstractions in the domain or application layer, and have the infrastructure layer depend inward on them — inverting the naive top-to-bottom dependency flow.
tags: [solid, dip, architecture]
related: [solid/dependency-inversion-principle, solid/composition-root]
---

In a naive layered architecture (Presentation → Business → Data Access), dependencies flow downward: business logic directly references the data access layer’s concrete classes, meaning the business layer is compiled against, and coupled to, specific database technology.

Applying DIP inverts this: the **abstraction** (e.g. `IOrderRepository`) is defined in the business/domain layer, not the data access layer. The data access layer then depends *inward* on that interface to implement it, rather than the business layer depending *outward* on the data access layer’s concrete types. The compile-time dependency arrow between business and data access literally reverses direction — hence “inversion.”

## Where and how is this used in practice?

```plaintext
Domain/Business layer
  └─ Order.cs
  └─ IOrderRepository.cs         ← abstraction defined here, owned by this layer

Infrastructure/DataAccess layer
  └─ SqlOrderRepository.cs       ← implements IOrderRepository, depends inward on Domain

Presentation/Composition root
  └─ Program.cs                  ← wires SqlOrderRepository to IOrderRepository
```

```csharp
// Domain project — no reference to Infrastructure at all.
namespace Domain;
public interface IOrderRepository { Order? FindById(int id); void Save(Order order); }

// Infrastructure project — references Domain to implement its interface.
namespace Infrastructure;
public class SqlOrderRepository : Domain.IOrderRepository
{
    public Order? FindById(int id) { /* ADO.NET / EF Core */ return null; }
    public void Save(Order order) { /* ADO.NET / EF Core */ }
}
```

The `Domain` project has zero project reference to `Infrastructure`; it’s the other way around. This is what makes it possible to swap the database technology, run the domain layer in isolation for testing, or even reuse the same domain layer across multiple infrastructure implementations (SQL Server today, Cosmos DB tomorrow) without ever touching business logic.
