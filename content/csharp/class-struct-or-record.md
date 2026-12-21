---
title: When would you choose a class, a struct or a record?
level: junior
summary: Use a class for things with identity, a record for data compared by its values, and a small readonly struct when avoiding allocations matters.
tags: [types, records, value-types]
---

The choice comes down to two questions: how should two instances be compared, and should the value be copied or referenced?

| Type | Equality | Assignment copies | Typical use |
| --- | --- | --- | --- |
| `class` | Reference | The reference | Services, entities |
| `record` | By value | The reference | DTOs, messages, results |
| `struct` | By value | The whole value | Small values such as coordinates |

Prefer `readonly struct` or `readonly record struct` for structs. A mutable struct is easy to change by accident on a copy, leaving the original untouched.

## Example

```csharp
public record Money(decimal Amount, string Currency);

var price = new Money(10m, "USD");
var same = new Money(10m, "USD");

Console.WriteLine(price == same);                 // True: compared by value
var discounted = price with { Amount = 8m };      // price itself does not change
```

## Likely follow-up

**Is a record immutable?** Not always. Positional properties on a `record` are init-only, but you can add settable properties, and a `List<T>` inside a record can still be modified. A record also compares that list by reference, which often surprises people.
