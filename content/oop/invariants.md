---
title: How do you design a class so that it can never be in an invalid state?
level: senior
summary: Check the rules in the constructor, expose methods that represent business actions instead of setters, and model different states with different types when their data differs.
tags: [domain-modeling, encapsulation, invariants]
related: [oop/rich-vs-anemic-domain-model, oop/primitive-obsession]
---

An **invariant** is something that must always be true, such as "a paid order has a payment date". If any code can change `Status` and `PaidAt` separately, someone will eventually change only one.

- **No public setters.** `order.Pay(date)` changes everything together and rejects the operation if it does not apply.
- **Collections are read-only from outside.** Returning the internal `List` lets others skip your rules.
- **Avoid nullable fields that depend on a status.** With one type per state, the payment date exists only on a paid order, and the compiler helps you.

## Example

```csharp
public sealed class Order
{
    private readonly List<OrderLine> _lines = [];

    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
    public DateTimeOffset? PaidAt { get; private set; }

    public void AddLine(OrderLine line)
    {
        if (PaidAt is not null)
        {
            throw new InvalidOperationException("A paid order cannot be changed.");
        }

        _lines.Add(line);
    }

    public void Pay(DateTimeOffset at)
    {
        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("An empty order cannot be paid.");
        }

        PaidAt ??= at;
    }
}
```

## Likely follow-up

**And a rule that needs other objects, like a unique email?** The object cannot guarantee it alone. Check it in the use case to give a good message, and let a unique index in the database enforce it, because two requests can pass the check at the same time.
