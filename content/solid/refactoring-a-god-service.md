---
title: How would you refactor a "God Service" applying all 5 SOLID principles together?
level: senior
summary: Extract cohesive responsibilities (SRP) behind narrow interfaces (ISP) that the service depends on abstractly (DIP), verify each extraction stays substitutable (LSP), and structure for new cases via extension (OCP).
tags: [solid, refactoring, architecture]
related: [solid/srp-refactoring-mixed-concerns, solid/how-solid-principles-relate]
---

A “God Service” — a class or service that has accumulated validation, persistence, business rules, external integrations, and orchestration all in one place — is refactored by applying the five principles in a specific, cooperative order rather than independently:

1. **SRP first: identify and name each distinct responsibility.** List every reason this class currently changes (a new validation rule, a new integration, a new persistence concern) and group its methods accordingly — this is the map for everything that follows.
2. **Extract each responsibility behind an interface (sets up DIP), sized narrowly (ISP).** Each extracted collaborator gets its own interface, shaped around what its actual consumers need — not a mirror of the God Service’s original method list.
3. **Verify extracted implementations are genuinely substitutable (LSP).** If extraction reveals two “flavors” of a responsibility that don’t actually share behavior (e.g. two validation paths with incompatible assumptions), that’s a signal that further splitting the interface — not forcing them under one — is the correct move.
4. **Structure the remaining orchestrator to be open for extension (OCP).** The God Service becomes a thin coordinator injected with its now-narrow collaborators; adding a new validation rule or integration becomes adding a new implementation, not editing the orchestrator.
5. **Wire concrete implementations at the composition root**, completing DIP end-to-end.

## Where and how is this used in practice?

```csharp
// Before: a God Service — validation, pricing, inventory, persistence, notification,
// and audit logging all tangled together, changing for six unrelated reasons.
public class OrderGodService { /* 400+ lines mixing everything */ }

// After: SRP extracted the responsibilities; ISP kept each interface narrow;
// DIP means OrderService depends on abstractions; LSP is honored because each
// interface has exactly one coherent contract; OCP means new rules are new classes.
public interface IOrderValidator { void Validate(Order order); }
public interface IPricingEngine { decimal CalculateTotal(Order order); }
public interface IInventoryReserver { void Reserve(Order order); }
public interface IOrderRepository { void Save(Order order); }
public interface IOrderNotifier { void NotifyPlaced(Order order); }

public class OrderService
{
    private readonly IOrderValidator _validator;
    private readonly IPricingEngine _pricing;
    private readonly IInventoryReserver _inventory;
    private readonly IOrderRepository _repository;
    private readonly IOrderNotifier _notifier;

    public OrderService(IOrderValidator validator, IPricingEngine pricing,
        IInventoryReserver inventory, IOrderRepository repository, IOrderNotifier notifier)
    { _validator = validator; _pricing = pricing; _inventory = inventory; _repository = repository; _notifier = notifier; }

    public void PlaceOrder(Order order)
    {
        _validator.Validate(order);
        order.Total = _pricing.CalculateTotal(order);
        _inventory.Reserve(order);
        _repository.Save(order);
        _notifier.NotifyPlaced(order);
    }
}
```

`OrderService` now reads as a five-line orchestration script — every one of its collaborators can be tested, extended, and swapped independently, and the constructor’s five narrow parameters (see also the “too many constructor parameters” smell) directly reflect the five responsibilities SRP identified in step 1, rather than the dozens of tangled concerns the God Service started with.
