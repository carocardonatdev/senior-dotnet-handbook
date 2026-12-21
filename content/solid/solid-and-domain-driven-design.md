---
title: How does SOLID relate to Domain-Driven Design (aggregates, value objects, domain services)?
level: senior
summary: DDD's tactical patterns are largely SOLID applied to modeling a domain: aggregates enforce SRP-scoped consistency boundaries, value objects lean on LSP-safe immutability, domain services isolate cross-entity logic.
tags: [solid, ddd, architecture]
related: [solid/how-solid-principles-relate]
---

Domain-Driven Design’s tactical patterns can be read as SOLID applied specifically to domain modeling — the two aren’t competing frameworks, DDD is largely SOLID’s principles given domain-specific names and additional structure:

- **Aggregates and SRP** — an aggregate is a consistency boundary that should answer to one reason to change: the business invariant it enforces. An aggregate that grows to enforce two unrelated sets of invariants (e.g. `Order` also owning `Customer`’s loyalty-points logic) is an SRP violation at the domain-modeling level, and it’s exactly what causes the “large aggregate, contended writes” problems DDD practitioners warn about.
- **Value objects and LSP/immutability** — value objects are typically immutable, which sidesteps an entire class of LSP violations: a mutable subtype that changes shared state unexpectedly (like LSP’s classic `Square`/`Rectangle` example) simply can’t happen if the type never mutates after construction.
- **Domain services and SRP/ISP** — logic that doesn’t naturally belong to any single entity or value object (e.g. `TransferMoney(fromAccount, toAccount, amount)`, which touches two aggregates) is extracted into a domain service instead of being awkwardly bolted onto one entity — the same “give it its own home so it has one clear reason to change” instinct as SRP, applied to logic that spans multiple domain objects.
- **Repositories and DIP** — DDD repositories are a direct application of DIP: the domain layer defines the repository interface in domain terms, and infrastructure implements it, exactly as in the Dependency Inversion Principle.
- **Domain events and OCP** — new side effects in response to a domain event (`OrderPlaced`) are added as new event handlers, not by editing the aggregate that raised the event — OCP applied to reacting to domain changes.

## Where and how is this used in practice?

```csharp
// Aggregate: one consistency boundary, one reason to change (order-line invariants).
public class Order
{
    private readonly List<OrderLine> _lines = new();
    public void AddLine(Product product, int quantity)
    {
        if (_lines.Count >= 100) throw new InvalidOperationException("Order line limit reached.");
        _lines.Add(new OrderLine(product, quantity));
    }
}

// Value object: immutable, so no LSP-breaking mutation can ever occur through it.
public record Money(decimal Amount, string Currency)
{
    public Money Add(Money other) =>
        Currency == other.Currency
            ? this with { Amount = Amount + other.Amount }
            : throw new InvalidOperationException("Currency mismatch.");
}

// Domain service: logic spanning two aggregates gets its own home (SRP), rather
// than living awkwardly inside either Account entity.
public class MoneyTransferService
{
    public void Transfer(Account from, Account to, Money amount)
    {
        from.Withdraw(amount);
        to.Deposit(amount);
    }
}
```

Recognizing this connection is useful in practice: when a DDD aggregate feels wrong (too large, too many invariants), reaching for SRP’s “name the reason to change” question is often the fastest way to find the correct aggregate boundary.
