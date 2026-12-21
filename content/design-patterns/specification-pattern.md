---
title: What is the Specification pattern?
level: mid
summary: Specification encapsulates a business rule or query predicate as a reusable, combinable object with an IsSatisfiedBy check, so selection logic can be named, tested, and composed instead of duplicated as inline conditionals.
tags: [design-patterns, specification, ddd]
related: [design-patterns/repository-pattern, design-patterns/strategy-pattern]
---

Specification is a pattern — also from the DDD tradition, formalized by Eric Evans and Martin Fowler — that encapsulates a business rule or a selection predicate (“is this order eligible for free shipping,” “is this customer overdue”) as its own named object, instead of writing that condition inline as a boolean expression scattered across the codebase. A specification typically exposes one method, `IsSatisfiedBy(candidate)`, and specifications can be **combined** with logical operators (`And`, `Or`, `Not`) to build more complex rules out of simpler, independently named and testable ones.

It solves two related problems with scattered inline conditionals:

- **Duplication and drift** — “is eligible for free shipping” written as an inline `if` in three different places tends to drift out of sync when the rule changes in only one of them. Encapsulating it as one class means the rule is defined and changed in exactly one place.
- **Naming and testability** — a named `FreeShippingEligibleSpecification` class documents intent and can be unit tested in isolation, in a way a buried inline boolean expression can’t be.

It’s frequently combined with Repository: a specification describes *which* objects to select, and gets passed into a repository method (`FindBySpecification(spec)`) that translates it into a query — decoupling “what makes an object match” from “how to fetch matching objects.”

## Where and how is this used in practice?

```csharp
public interface ISpecification<T>
{
    bool IsSatisfiedBy(T candidate);
}

public class FreeShippingEligible : ISpecification<Order>
{
    public bool IsSatisfiedBy(Order order) => order.Subtotal >= 50m;
}

public class IsInternational : ISpecification<Order>
{
    public bool IsSatisfiedBy(Order order) => order.ShippingCountry != "US";
}

// Combinator — specifications compose without either side knowing about the other.
public class AndSpecification<T> : ISpecification<T>
{
    private readonly ISpecification<T> _left, _right;
    public AndSpecification(ISpecification<T> left, ISpecification<T> right) { _left = left; _right = right; }
    public bool IsSatisfiedBy(T candidate) => _left.IsSatisfiedBy(candidate) && _right.IsSatisfiedBy(candidate);
}

ISpecification<Order> domesticFreeShipping =
    new AndSpecification<Order>(new FreeShippingEligible(), new IsInternational());
```

Named, composable specifications like `FreeShippingEligible` can be unit tested directly (does this order satisfy it? yes/no), reused across a UI eligibility badge and a nightly batch report without duplicating the `>= 50m` threshold, and swapped for a new rule without hunting down every inline `if` that used to encode the same business logic.
