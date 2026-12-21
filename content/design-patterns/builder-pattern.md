---
title: What is the Builder pattern?
level: junior
summary: Builder separates the construction of a complex object from its representation, letting you assemble it step by step — through a fluent chain or a dedicated builder object — instead of one giant constructor.
tags: [design-patterns, creational, builder]
related: [design-patterns/factory-method-pattern, design-patterns/design-pattern-categories]
---

Builder is a **creational pattern** for constructing a complex object step by step, separating *how it’s assembled* from *what it ends up being*. Instead of one constructor with a dozen optional parameters (or a dozen overloaded constructors covering every combination), a builder exposes chainable methods that set one piece of state at a time, then a final `Build()` call produces the finished, validated object.

It solves a specific problem: **the “telescoping constructor” anti-pattern**, where a class ends up with constructors like `Order(id)`, `Order(id, customer)`, `Order(id, customer, discount)`, `Order(id, customer, discount, notes)` — trying to cover every combination of optional fields. Builder replaces all of that with one flexible, readable construction path, and can also enforce invariants (required fields, valid combinations) at the single `Build()` step rather than scattering that validation across constructor overloads.

## Where and how is this used in practice?

```csharp
public class OrderBuilder
{
    private readonly List<OrderLine> _lines = new();
    private string? _customerId;
    private decimal _discount;

    public OrderBuilder ForCustomer(string customerId) { _customerId = customerId; return this; }
    public OrderBuilder AddLine(string sku, int qty) { _lines.Add(new OrderLine(sku, qty)); return this; }
    public OrderBuilder WithDiscount(decimal discount) { _discount = discount; return this; }

    public Order Build()
    {
        if (_customerId is null) throw new InvalidOperationException("Customer is required.");
        if (_lines.Count == 0) throw new InvalidOperationException("Order must have at least one line.");
        return new Order(_customerId, _lines, _discount);
    }
}

// Usage — reads like a sentence, and only the parts that matter are set:
var order = new OrderBuilder()
    .ForCustomer("cust-42")
    .AddLine("SKU-1", 2)
    .AddLine("SKU-2", 1)
    .WithDiscount(0.1m)
    .Build();
```

This is exactly the shape used by many real .NET APIs — `HostBuilder`, `WebApplicationBuilder`, Entity Framework’s `DbContextOptionsBuilder` — where a fluent chain configures a complex object incrementally before a final call (`Build()`, `Run()`) produces the finished, immutable result.
