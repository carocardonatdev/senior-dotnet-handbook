---
title: What is the Builder pattern?
level: mid
summary: Separates the construction of a complex object from its representation, assembling it step by step through a fluent API.
tags: [design-patterns, creational-patterns]
related: [oop/factory-method-pattern]
---

The Builder pattern separates the construction of a complex object from its final representation, assembling it incrementally through a series of method calls instead of one large constructor with many optional parameters. It’s especially useful when an object has many optional configuration values, where a telescoping constructor (multiple overloads for every combination of parameters) becomes unreadable.

```csharp
public class PizzaBuilder
{
    private readonly List<string> _toppings = new();
    private string _size = "medium";

    public PizzaBuilder WithSize(string size) { _size = size; return this; }
    public PizzaBuilder AddTopping(string topping) { _toppings.Add(topping); return this; }
    public Pizza Build() => new Pizza(_size, _toppings);
}

var pizza = new PizzaBuilder()
    .WithSize("large")
    .AddTopping("mushrooms")
    .AddTopping("olives")
    .Build();
```

Each step returns `this`, enabling the fluent chain, and `Build()` produces the final immutable `Pizza` once all configuration is done — the intermediate builder state never leaks out as a half-constructed object.

## Where and how is this used in practice?

Builders are common wherever a complex object (an HTTP request, a query, a UI layout) has many optional pieces that would otherwise require dozens of constructor overloads:

```csharp
var request = new HttpRequestBuilder()
    .WithUrl("https://api.example.com/orders")
    .WithMethod(HttpMethod.Post)
    .WithHeader("Authorization", "Bearer ...")
    .WithJsonBody(new { productId = 42 })
    .Build();
```

ASP.NET Core’s `IHostBuilder`/`WebApplicationBuilder` and Entity Framework’s `DbContextOptionsBuilder` follow exactly this pattern — configuration is assembled step by step, and only the final `Build()` call produces the fully-configured, ready-to-use object.
