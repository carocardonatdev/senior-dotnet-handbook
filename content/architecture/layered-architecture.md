---
title: What is a layered architecture, and what is the difference between a layer and a tier?
level: junior
summary: It divides the application into presentation, business and data, and each layer only uses the one below. A layer is a separation in the code, and a tier is a separation between machines or processes.
tags: [layers, n-tier, separation-of-concerns]
related: [architecture/clean-architecture, architecture/hexagonal-onion-clean, architecture/vertical-slices]
---

| Layer | Responsibility | In ASP.NET Core |
| --- | --- | --- |
| Presentation | Receive and answer | Controllers, endpoints |
| Business | Rules and decisions | Services |
| Data | Read and save | Repositories, `DbContext` |

It is the design most people know, and it is a reasonable start for a small application. Each thing has its place, and any developer understands it on the first day.

**Layer or tier?** You can have three layers in a single process. If the business layer moves to its own server, there is now one more tier: a network call that can be slow or fail.

**Where it falls short**

- The business layer depends on the data layer, so it is hard to test the rules without a database.
- One new field touches all the layers.
- Logic escapes to the controllers, or services end up only passing calls along.

## Example

```csharp
// Presentation
app.MapPost("/orders", (CreateOrder request, OrderService service, CancellationToken ct) =>
    service.CreateAsync(request, ct));

// Business
public sealed class OrderService(OrderRepository orders)
{
    public Task<Guid> CreateAsync(CreateOrder request, CancellationToken ct)
    {
        if (request.Lines.Count == 0) throw new ValidationException("The order is empty");
        return orders.SaveAsync(Order.From(request), ct);
    }
}
```

`OrderService` knows `OrderRepository` directly. Clean Architecture reverses that arrow: the business defines an interface and the data layer implements it.

## Likely follow-up

**Can a controller use the repository directly?** In a strict design, no. In a relaxed one, yes, for simple reads. What matters is that the team decides and is consistent.

**When would you move to another architecture?** When the rules grow and testing them is expensive, or when every change touches five files. Not before, because the extra structure has a cost.

## Official documentation

- [N-tier architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/n-tier)
- [Common web application architectures](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
