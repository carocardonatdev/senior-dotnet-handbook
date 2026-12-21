---
title: How would you apply DIP in communication between microservices (not just within a single class)?
level: senior
summary: Services depend on contracts they (or a shared, versioned schema) own — events and API shapes defined by the consumer's needs — rather than directly on another service's internal implementation.
tags: [solid, dip, microservices]
related: [solid/dependency-inversion-principle, solid/dip-and-hexagonal-architecture]
---

At the microservice level, DIP means services should depend on **contracts** (event schemas, API interfaces, message formats) rather than on another service’s concrete internal implementation or database. This shows up in a few concrete architectural choices:

- **Event-driven communication over direct database access.** A service publishing `OrderPlaced` events (an abstraction it owns and controls) lets other services depend on that event contract, instead of consumer services querying `OrderService`’s database directly — which would couple them to internal schema details that were never meant to be a public contract.
- **Consumer-driven contracts.** Rather than a producer service unilaterally deciding its API shape, the contract is negotiated based on what consumers actually need — analogous to a high-level module defining the interface a low-level module must implement, rather than the low-level module dictating the shape upward.
- **Anti-corruption layers at service boundaries.** When integrating with a legacy service or third-party API whose contract can’t be controlled, wrap it behind a translation layer that exposes a clean abstraction to the rest of the system — isolating the “detail” (the messy external contract) from the “policy” (your domain’s clean model), the same DIP shape as wrapping a concrete class behind an interface.
- **Schema registries with compatibility rules** (for event-driven systems) enforce, at the infrastructure level, that producers can’t make breaking changes to a contract consumers depend on — DIP’s “detail depends on abstraction” encoded as a build-time or deploy-time check.

## Where and how is this used in practice?

```plaintext
Violates DIP: InventoryService reads directly from OrderService's database —
coupled to internal schema it doesn't own and was never designed as a contract.

  OrderService [DB: orders, order_lines] ◄──(direct SQL query)── InventoryService

Respects DIP: both services depend on an event contract, owned and versioned
independently of either service's internal schema.

  OrderService ──publishes──► [OrderPlaced event schema] ──consumed by──► InventoryService
```

```csharp
// The event contract — owned independently, versioned, consumed via a schema registry.
// Neither service's internal database shape is exposed through it.
public record OrderPlaced(string OrderId, IReadOnlyList<OrderLineSummary> Lines, DateTime PlacedAt);
public record OrderLineSummary(string ProductId, int Quantity);
```

`OrderService` can freely change its internal database schema (normalize a table, switch databases entirely) without coordinating with `InventoryService`, as long as it keeps publishing `OrderPlaced` in its agreed shape — exactly the payoff DIP provides at the class level, now protecting service teams from each other’s implementation churn.
