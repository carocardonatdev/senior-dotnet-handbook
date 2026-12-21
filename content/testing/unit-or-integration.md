---
title: How do you decide between a unit test and an integration test?
level: junior
summary: Unit test the logic that makes decisions. Use integration tests where the risk is in the connection between parts, such as queries, routing and serialization.
tags: [unit-tests, integration-tests]
related: [testing/ef-core-in-memory]
---

Ask where the bug would be. A discount calculation can be wrong on its own, so a fast unit test with many cases fits. A repository method is mostly a query, and testing it against a mock only proves that the mock was called.

Signs that a unit test is not helping:

- It has more lines of mock setup than of assertions.
- It breaks when you refactor without changing behaviour.
- It repeats the implementation step by step.

## Example

```csharp
[Theory]
[InlineData(99, 0)]
[InlineData(100, 10)]
[InlineData(250, 25)]
public void Orders_of_100_or_more_get_ten_percent_off(decimal total, decimal expected)
{
    Assert.Equal(expected, Discount.For(total));
}
```

The cases sit on both sides of the boundary, because that is where mistakes happen.

## Likely follow-up

**How do you write an integration test for an API?** `WebApplicationFactory<TEntryPoint>` runs the real application in memory, including routing, middleware and dependency injection. Replace only what you do not control, such as external APIs.
