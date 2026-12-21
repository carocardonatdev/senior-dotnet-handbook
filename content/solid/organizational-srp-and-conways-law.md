---
title: What is "organizational SRP" (e.g., Conway's Law)?
level: senior
summary: Conway's Law observes that system structure mirrors communication structure; organizational SRP is designing team boundaries so each team owns one clear responsibility, mirrored by the code.
tags: [solid, srp, conways-law, team-topology]
related: [solid/srp-at-the-service-level, solid/single-responsibility-principle]
---

Conway’s Law states that any organization designing a system will produce a design whose structure mirrors the organization’s communication structure — if three teams build a compiler, you’ll get a three-pass compiler, whether or not that’s the ideal architecture.

“Organizational SRP” is applying the Single Responsibility Principle’s core question — “who is the one stakeholder this unit answers to?” — at the level of **teams**, not code. A team is organizationally cohesive when it owns one clear business capability end-to-end (its own services, its own data, its own deploys) and doesn’t need to coordinate with other teams for routine changes within that capability. When team boundaries are drawn around unclear or overlapping responsibilities, Conway’s Law guarantees the resulting *code* will inherit that same confusion — services with blurred boundaries, shared databases nobody clearly owns, and features that require three teams to ship.

This is why senior engineers treat team topology as a design decision, not just an org chart concern: the **reverse Conway maneuver** — deliberately structuring teams around the desired architecture — is a recognized technique for achieving SRP at the service level, because it’s easier to get clean boundaries in the code when the team boundaries are clean first.

## Where and how is this used in practice?

```plaintext
Unclear organizational SRP → blurred code boundaries:
  "Backend Team" owns Orders, Payments, and Shipping all together
  → OrderService.cs ends up with payment and shipping logic mixed in,
    because there's no team boundary forcing a code boundary.

Clear organizational SRP → clean code boundaries:
  Payments Team owns PaymentService end-to-end (API, DB, deploys, on-call)
  Logistics Team owns ShippingService end-to-end
  Sales Team owns OrderService end-to-end
  → each service naturally stays focused, because crossing into another
    team's concern requires an explicit API call, not just "add a method."
```

A concrete diagnostic senior engineers use: if two teams routinely need a synchronous meeting to ship a change to “one” service, that’s Conway’s Law revealing an organizational SRP violation — the reorganization (splitting the team or the service, or both) usually resolves the code smell that a purely technical refactor alone couldn’t fix.
