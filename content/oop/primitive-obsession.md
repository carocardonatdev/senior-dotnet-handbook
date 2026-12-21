---
title: What is primitive obsession, and how do you fix it in C#?
level: mid
summary: It is using string, int or decimal for concepts that have their own rules, like an email or an amount of money. Create a small type that validates on creation, so an invalid value cannot exist.
tags: [domain-modeling, value-objects, types]
related: [oop/value-object-vs-entity, oop/invariants]
---

With primitives, validation is repeated wherever the value is used, and the compiler does not notice when you mix up two arguments of the same type.

A `readonly record struct` or a `record` solves it in a few lines, with equality by value included.

You do not need a type for everything. It is worthwhile when the value has rules, has units or is easily confused with another.

## Example

```csharp
// Compiles even if you swap the two arguments
void Transfer(int fromAccountId, int toCustomerId, decimal amount) { }

public readonly record struct CustomerId(int Value);

public sealed record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (!MailAddress.TryCreate(value, out _))
        {
            throw new ArgumentException("The email address is not valid.", nameof(value));
        }

        Value = value.Trim().ToLowerInvariant();
    }
}
```

## Likely follow-up

**How do you store these types with EF Core?** With a value converter for a single value, or a complex type when there are several columns, such as amount and currency.

**What is the catch with a struct?** `default(CustomerId)` always exists and does not go through your constructor. If that state is dangerous, use a class.
