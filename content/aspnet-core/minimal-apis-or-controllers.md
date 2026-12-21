---
title: Would you choose minimal APIs or controllers for a new project?
level: mid
summary: Both are supported and production-ready. Minimal APIs are lighter and make dependencies explicit per endpoint. Controllers bring more conventions, which helps large teams and codebases that already use them.
tags: [minimal-apis, controllers, api-design]
related: [aspnet-core/middleware-or-filter]
---

**Minimal APIs** have less overhead, work with native AOT and show in the signature exactly what each endpoint needs. The risk is a `Program.cs` with a thousand lines, so group endpoints by feature from the beginning.

**Controllers** offer a known structure and features such as model binders and the full set of filters. Their usual problem is the opposite: a controller with fifteen constructor parameters, of which each action uses two.

The choice matters less than keeping the HTTP layer thin. If handlers only translate between HTTP and the application, changing style later is easy.

## Example

```csharp
public static class OrderEndpoints
{
    public static void MapOrders(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/orders").RequireAuthorization().WithTags("Orders");
        group.MapGet("/{id:int}", GetOrder);
    }

    private static async Task<Results<Ok<OrderDto>, NotFound>> GetOrder(
        int id, IOrderQueries queries, CancellationToken cancellationToken) =>
        await queries.FindAsync(id, cancellationToken) is { } order
            ? TypedResults.Ok(order)
            : TypedResults.NotFound();
}
```

## Likely follow-up

**Would you migrate existing controllers?** Not without a concrete reason. Both styles can live in the same application, so new features can use minimal APIs while the rest stays as it is.
