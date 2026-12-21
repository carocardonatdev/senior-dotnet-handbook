---
title: Would you use a Result type or exceptions for business errors?
level: senior
summary: A result for outcomes the caller must expect and handle, like insufficient stock. Exceptions for what should not happen, like a lost connection. The important thing is that the whole team follows the same criterion.
tags: [errors, result-pattern, api-design]
related: [csharp/exceptions-for-control-flow, aspnet-core/error-handling]
---

An exception does not appear in the signature, so nobody reminds the caller to handle it. A `Result` makes the failure visible. Exceptions are also expensive when they occur thousands of times per second.

The result has its costs. Each layer must pass it on, C# has no special syntax for that, and it is easy to ignore a returned value without noticing.

A reasonable division:

| Situation | Use |
| --- | --- |
| Invalid user input | Result or validation errors |
| Business rule not met | Result |
| Not found | `null` or a result |
| Bug or broken invariant | Exception |
| Database unavailable | Exception |

## Example

```csharp
public abstract record PlaceOrderResult
{
    public sealed record Placed(int OrderId) : PlaceOrderResult;
    public sealed record OutOfStock(string Sku) : PlaceOrderResult;
}

return await orders.PlaceAsync(request, cancellationToken) switch
{
    PlaceOrderResult.Placed placed => Results.Created($"/orders/{placed.OrderId}", null),
    PlaceOrderResult.OutOfStock item => Results.Problem($"{item.Sku} is sold out.", statusCode: 409),
    _ => throw new UnreachableException()
};
```

## Likely follow-up

**What would you do in a project that already uses exceptions for everything?** Keep the style. Two mixed styles are worse than either of them. If you want to change it, agree on it with the team and start with a complete module, not with isolated methods.
