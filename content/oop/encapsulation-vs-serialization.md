---
title: How do you balance encapsulation with the need to serialize objects (e.g., to JSON)?
level: senior
summary: Serializers typically need visible state, which pulls against encapsulation — resolved with dedicated DTOs or serializer-aware construction.
tags: [encapsulation, serialization, design-principles]
related: [oop/encapsulation-vs-abstraction, oop/rich-vs-anemic-domain-model]
---

Serialization creates real tension with encapsulation: a well-encapsulated domain object hides its state behind private fields and exposes only behavior, but most serializers (including `System.Text.Json`) need either public properties or a parameterless constructor plus settable properties to reconstruct an object — both of which weaken the very protection encapsulation is meant to provide.

```csharp
// Well-encapsulated, but painful to serialize directly
public class Order
{
    private readonly List<OrderLine> _lines = new();
    public OrderStatus Status { get; private set; }
    public void Submit() { /* enforces invariants */ }
}
```

`System.Text.Json` can’t populate `_lines` or set `Status` through `Submit()` — it would need either public setters (breaking encapsulation) or explicit configuration to use a constructor.

## Where and how is this used in practice?

The most common resolution is to **not serialize the domain object directly** — instead, map it to a dedicated Data Transfer Object (DTO) whose only job is to carry data across a boundary (API response, message queue payload), keeping the domain model’s encapsulation fully intact:

```csharp
public record OrderDto(int Id, string Status, IReadOnlyList<OrderLineDto> Lines);

public static class OrderMapper
{
    public static OrderDto ToDto(Order order) =>
        new(order.Id, order.Status.ToString(), order.Lines.Select(OrderLineDto.FromDomain).ToList());
}
```

`Order` never needs public setters or a serializer-friendly shape — the DTO absorbs that responsibility entirely. When a direct mapping is unavoidable (e.g. persisting via an ORM), constructor-based deserialization (supported by `System.Text.Json` via `[JsonConstructor]`) is preferable to exposing setters, since it still forces the object through validated construction rather than letting the serializer put it into an arbitrary, unvalidated state.
