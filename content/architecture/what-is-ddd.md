---
title: What is Domain-Driven Design, and what do entity, value object, aggregate and bounded context mean?
level: junior
summary: It is a way of building software around the business and its language. Entities have an identity, value objects are defined by their values, aggregates protect rules, and a bounded context is the area where a word has one meaning.
tags: [ddd, entities, value-objects, bounded-context]
related: [architecture/bounded-contexts, architecture/aggregate-design, oop/value-object-vs-entity, oop/rich-vs-anemic-domain-model]
---

The first idea is not about code. Developers and business experts should use **the same words**, and those words should appear in the classes. If the business says "confirm an order", there is a method `Confirm()`, and not `UpdateStatus(3)`. This is called the *ubiquitous language*.

| Term | Meaning | In an online store |
| --- | --- | --- |
| Entity | Has an identity that lasts, although its data changes | An order, a customer |
| Value object | Only its values matter. It does not change | An amount with its currency, an address |
| Aggregate | A group that is saved together and protects its rules | The order with its lines |
| Aggregate root | The only entrance to the group | The order |
| Domain event | Something that happened and matters to the business | "Order confirmed" |
| Repository | Loads and saves complete aggregates | `IOrderRepository` |
| Bounded context | The area where a word has one meaning | Sales, warehouse, billing |

**How to tell an entity from a value object:** two 10-dollar notes are the same to you, so they are a value. Two people called Ana Ruiz are not the same person, so they are entities.

DDD has two halves. The **strategic** one decides the boundaries: contexts and language. The **tactical** one gives you the pieces in the table. The first is worth more, although the second is the one people remember.

## Example

```csharp
public readonly record struct Money(decimal Amount, string Currency) // value object
{
    public static Money operator +(Money a, Money b) =>
        a.Currency == b.Currency
            ? a with { Amount = a.Amount + b.Amount }
            : throw new DomainException("Different currencies cannot be added");
}

public sealed class Order // entity, and root of its aggregate
{
    public Guid Id { get; private set; }
    public OrderStatus Status { get; private set; }

    public void Confirm() // the language of the business
    {
        if (Status != OrderStatus.Draft) throw new DomainException("Only a draft can be confirmed");
        Status = OrderStatus.Confirmed;
    }
}
```

## Likely follow-up

**When is DDD not worth it?** When there are almost no rules: a form that saves to a table. It pays off when the difficulty is in the business and not in the technology.

**Does DDD require microservices?** No. It works very well in a monolith, and the contexts found there are good candidates if you divide it one day.

**What is an anaemic model?** Classes with only properties, while all the rules are in services. Nothing stops someone from leaving an object in an invalid state.

## Official documentation

- [Domain analysis for microservices](https://learn.microsoft.com/azure/architecture/microservices/model/domain-analysis)
- [Tactical domain-driven design](https://learn.microsoft.com/azure/architecture/microservices/model/tactical-domain-driven-design)
- [Design a DDD-oriented microservice](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/ddd-oriented-microservice)
