---
title: How would you evaluate whether a microservices architecture respects SRP at the service level (not just the class level)?
level: senior
summary: Ask the same 'reason to change' question at the service boundary: does each service answer to one bounded context/team, or does it absorb concerns owned by multiple stakeholders?
tags: [solid, srp, microservices, architecture]
related: [solid/single-responsibility-principle, solid/organizational-srp-and-conways-law]
---

SRP scales directly to the service level: instead of “does this class have one reason to change,” ask “does this service have one reason to change” — where “reason” now maps to a **bounded context** or **business capability**, not a single business rule.

Concrete evaluation criteria:

- **Deployment independence** — can this service be deployed without coordinating a release with another service’s team? If deploying `OrderService` routinely requires `InventoryService` to also redeploy, they likely share a responsibility that hasn’t been separated correctly.
- **Data ownership** — does the service own a cohesive slice of data, or does it reach into another service’s database/tables to do its job? Shared mutable data across service boundaries is the service-level equivalent of two classes sharing private fields — a strong SRP smell. Cross-service coupling belongs in DDD’s aggregate-boundary-style boundaries.
- **Team ownership** — can one team fully own this service’s roadmap, or do changes to it routinely require sign-off/coordination from an unrelated team? (This is the operational face of “organizational SRP” and Conway’s Law.)
- **Change correlation** — look at the service’s git history: do commits cluster around one business capability, or do they bounce between unrelated concerns (e.g. both pricing logic and shipping label generation)?

## Where and how is this used in practice?

```plaintext
Violates service-level SRP: OrderService owns order placement, payment processing,
AND shipping label generation — three business capabilities, three separate teams,
three separate reasons to redeploy.

  OrderService
    ├─ POST /orders            (Sales team's concern)
    ├─ POST /orders/{id}/pay   (Payments team's concern)
    └─ POST /orders/{id}/ship  (Logistics team's concern)

Respects service-level SRP: each capability is its own service, communicating via
events/APIs, each independently deployable by the team that owns it.

  OrderService (Sales)  --publishes OrderPlaced-->  PaymentService (Payments)
                         --publishes OrderPaid-->    ShippingService (Logistics)
```

A concrete test used in architecture review: “if the Payments team needs to add 3-D Secure support, does that require a change to `OrderService`’s codebase?” If yes, `OrderService` has absorbed a responsibility it doesn’t own — the fix is extracting a `PaymentService` with its own deployment lifecycle, its own data store, and its own on-call rotation, mirroring how SRP would extract a class at the code level.
