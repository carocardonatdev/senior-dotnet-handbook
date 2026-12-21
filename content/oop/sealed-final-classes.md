---
title: What are sealed/final classes?
level: mid
summary: Classes (or members) marked to prevent further inheritance or overriding, used to lock down a design or protect invariants.
tags: [inheritance, design-principles]
related: [oop/when-not-to-use-inheritance]
---

A `sealed` class (C#) or `final` class (Java) cannot be inherited from — attempting to derive from it is a compile-time error. Individual overridden members can also be sealed (`sealed override`), preventing any *further* override deeper in the hierarchy, even though the class itself stays inheritable.

```csharp
public sealed class ApiKey
{
    public string Value { get; }
    public ApiKey(string value) => Value = value;
}

// public class SpecialApiKey : ApiKey { }   // compile error: cannot derive from sealed type
```

Sealing a class is a deliberate design decision: it guarantees the class’s behavior can never be altered through inheritance, which both protects invariants the class relies on and gives the runtime more room to optimize (sealed types enable certain devirtualization optimizations, since the JIT knows no override can exist).

## Where and how is this used in practice?

Sealing is common for small, self-contained value-like types and for classes whose correctness depends on behavior that a subclass could otherwise break:

```csharp
public sealed class Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency) => (Amount, Currency) = (amount, currency);

    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException("Currency mismatch.");
        return new Money(a.Amount + b.Amount, a.Currency);
    }
}
```

If `Money` could be subclassed, a derived class could override behavior in a way that breaks the currency-matching invariant the `+` operator relies on. Sealing it removes that risk entirely — the class’s guarantees hold for every instance, with no exceptions from subclasses.
