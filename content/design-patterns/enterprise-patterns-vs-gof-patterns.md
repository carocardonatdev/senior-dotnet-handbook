---
title: How do enterprise patterns (Repository, Unit of Work, CQRS) relate to classic GoF patterns?
level: senior
summary: Enterprise patterns operate at a different altitude — application/data-access architecture rather than in-memory object collaboration — but several of them are built out of, or closely mirror, classic GoF structural and creational patterns underneath.
tags: [design-patterns, architecture, repository, cqrs]
related: [design-patterns/repository-pattern, design-patterns/unit-of-work-pattern, design-patterns/architectural-patterns-vs-design-patterns-vs-idioms]
---

Enterprise patterns — Repository and Unit of Work (from Fowler’s *Patterns of Enterprise Application Architecture*), and CQRS (Command Query Responsibility Segregation, popularized by Greg Young) — solve **data-access and application-architecture** problems, one level up from the GoF’s focus on in-memory object collaboration. They aren’t competitors to the GoF catalog; several of them are built directly on top of GoF structures:

- **Repository** is essentially the **Facade** pattern applied specifically to persistence — one simplified, collection-like interface hiding a more complex subsystem (queries, an ORM’s session, connection management) behind it. It also frequently returns objects assembled the way an **Abstract Factory** would, when a repository needs to reconstruct a family of related domain objects from raw query results.
- **Unit of Work** doesn’t map directly onto a GoF pattern, but it’s structurally close to a **Mediator**: it coordinates multiple repositories toward one atomic outcome (a commit), the same way a Mediator coordinates multiple collaborators without them referencing each other directly.
- **CQRS** splits reads and writes into entirely separate models and code paths — this is an *architectural* pattern (system-level), not a GoF pattern, but its “commands” are frequently implemented literally as GoF **Command** objects, and each command/query handler is commonly selected via a **Factory Method** or resolved through a mediator library — CQRS is often the system-level shape that several GoF and enterprise patterns get composed inside of.

The practical distinction to hold onto: GoF patterns are vocabulary for **object-level collaboration** (“how do these two classes talk to each other”), while Repository/Unit of Work/CQRS are vocabulary for **application-level architecture** (“how is this whole layer of the system organized”) — but the application-level patterns are frequently *implemented* using object-level GoF patterns underneath, so recognizing both layers at once is what a mature design review does.

## Where and how is this used in practice?

```csharp
// CQRS command, implemented as a GoF Command object.
public record PlaceOrderCommand(string CustomerId, List<OrderLine> Lines);

public interface ICommandHandler<TCommand> { void Handle(TCommand command); }

public class PlaceOrderHandler : ICommandHandler<PlaceOrderCommand>
{
    private readonly IUnitOfWork _uow; // Coordinates repositories — Mediator-like role.
    public PlaceOrderHandler(IUnitOfWork uow) => _uow = uow;

    public void Handle(PlaceOrderCommand command)
    {
        var order = new Order(command.CustomerId, command.Lines);
        _uow.Orders.Add(order);   // Repository — Facade over persistence.
        _uow.Commit();            // Unit of Work — atomic outcome across repositories.
    }
}
```

In one small handler: the command is a Command object, the repository is a Facade-like data-access abstraction, and Unit of Work plays a Mediator-like coordinating role — three enterprise/GoF patterns composing naturally within one CQRS command handler.
