---
title: What is vertical slice architecture, and how does it compare with layers?
level: mid
summary: It organises code by feature instead of by technical type, so everything needed for one use case is together. It reduces the number of places a change touches, at the cost of some duplication.
tags: [vertical-slices, organization, cohesion]
related: [architecture/clean-architecture, solid/vertical-slices-and-srp]
---

With layers, adding a feature touches a controller, a service, a repository and their interfaces, spread over several projects. With slices, `CancelOrder` is one folder with its endpoint, validation, logic and data access.

Each slice can be as simple or as complex as it needs. A query can go straight to a projection while a delicate command uses a rich domain model.

The two ideas are compatible. Slices can share a domain model with real business rules, and that model should not depend on the slices.

## Example

```text
Features/
  Orders/
    PlaceOrder.cs      request, validator, handler, endpoint
    CancelOrder.cs
    GetOrder.cs
Domain/
  Order.cs             rules shared by several slices
```

## Likely follow-up

**What do you do when two slices repeat code?** Wait until they repeat for the same reason. If the repeated part is a business rule, move it to the domain. If the two only look alike today, joining them couples features that will evolve separately.
