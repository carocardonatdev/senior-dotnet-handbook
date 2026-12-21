---
title: What is a constructor?
level: junior
summary: A special method that initializes an object's state when it's created, guaranteeing it starts in a valid state.
tags: [oop-fundamentals, classes]
related: [oop/class-vs-object, oop/immutable-objects]
---

A constructor is a special method that runs automatically when an object is created (`new`), used to initialize its fields and enforce that the object starts in a valid state. Unlike regular methods, a constructor has no return type and shares the class’s name.

```csharp
public class Rectangle
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Dimensions must be positive.");
        Width = width;
        Height = height;
    }
}

var r = new Rectangle(4, 2);   // constructor runs, validates, and sets state
```

Without a constructor enforcing the invariant, nothing would stop `Width` or `Height` from being zero or negative at some point after construction — the constructor is the one place guaranteed to run before the object is usable.

## Where and how is this used in practice?

Constructors are the natural place to wire up required dependencies, a pattern known as **constructor injection**, heavily used in ASP.NET Core and most DI-based systems:

```csharp
public class OrderService
{
    private readonly IPaymentProcessor _paymentProcessor;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IPaymentProcessor paymentProcessor, ILogger<OrderService> logger)
    {
        _paymentProcessor = paymentProcessor ?? throw new ArgumentNullException(nameof(paymentProcessor));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
}
```

Because the dependencies are required constructor parameters, it’s impossible to create an `OrderService` without them — the type system and the constructor together guarantee the object is never in a half-configured state.
