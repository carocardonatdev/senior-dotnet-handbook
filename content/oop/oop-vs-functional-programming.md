---
title: What trade-offs exist between OOP and functional programming?
level: senior
summary: OOP organizes around mutable objects with identity and behavior; FP organizes around pure functions and immutable data — each with different strengths.
tags: [functional-programming, paradigms, design-principles]
related: [oop/immutable-objects, oop/what-is-oop]
---

OOP models a system as objects with identity, encapsulated mutable state, and behavior that acts on that state — it’s a natural fit when a domain has entities with lifecycles that genuinely change over time (an `Order` that moves through states). Functional programming (FP) models a system as pure functions transforming immutable data, avoiding shared mutable state and side effects entirely — it’s a natural fit for computation and data transformation pipelines.

```csharp
// OOP: mutable object, state changes in place
public class BankAccount
{
    public decimal Balance { get; private set; }
    public void Deposit(decimal amount) => Balance += amount;   // mutates
}

// FP-flavored: pure function, no mutation, returns a new state
public static decimal Deposit(decimal balance, decimal amount) => balance + amount;
```

The FP version is trivially thread-safe and testable (same input always produces the same output, nothing to set up or tear down), but doesn’t naturally model an object with a persistent identity the way `BankAccount` does — you have to thread the balance through every call explicitly.

## Where and how is this used in practice?

Modern C# (and most mainstream OOP languages) blend both paradigms rather than choosing one exclusively: LINQ is a functional-style API (pure transformations, no mutation of the source sequence) layered on top of an otherwise object-oriented language, and `record` types bring FP-style immutability into an OOP class system.

```csharp
// functional-style transformation of a sequence, no mutation
var total = orders
    .Where(o => o.Status == OrderStatus.Completed)
    .Select(o => o.Total)
    .Sum();

// OOP entity with FP-flavored immutable value objects inside it
public class Order
{
    public IReadOnlyList<Money> LineTotals { get; }
}
```

The practical guidance most teams settle on: keep domain entities with genuine identity and lifecycle in an OOP style, but model their data (value objects) immutably and prefer pure, side-effect-free functions for calculations and transformations wherever mutable state isn’t actually needed — getting the benefits of both without dogmatically committing to either.
