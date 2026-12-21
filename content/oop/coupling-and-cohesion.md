---
title: What are coupling and cohesion?
level: mid
summary: Coupling measures how dependent modules are on each other; cohesion measures how focused a single module's responsibilities are.
tags: [design-principles, architecture]
related: [oop/single-responsibility-principle, oop/avoiding-god-objects]
---

**Coupling** measures how much one class/module depends on the internal details of another — high coupling means a change in one place is likely to force changes elsewhere. **Cohesion** measures how focused a single class’s responsibilities are — high cohesion means everything inside a class is closely related and works toward one clear purpose.

The general goal in OOP design is **low coupling, high cohesion**: classes that do one thing well internally, and interact with each other through narrow, stable interfaces rather than reaching into each other’s internals.

```csharp
// High coupling: OrderProcessor reaches directly into EmailService's internals
public class OrderProcessor
{
    public void Process(Order order)
    {
        var smtp = new SmtpClient("smtp.example.com");   // knows concrete implementation details
        smtp.Send(order.CustomerEmail, "Order confirmed");
    }
}

// Lower coupling: depends only on an abstraction
public class OrderProcessor
{
    private readonly IEmailService _emailService;
    public OrderProcessor(IEmailService emailService) => _emailService = emailService;

    public void Process(Order order) => _emailService.Send(order.CustomerEmail, "Order confirmed");
}
```

## Where and how is this used in practice?

Low cohesion often shows up as a class that has grown to do several unrelated things — a `UserManager` that handles authentication, sends emails, and generates PDF reports is a red flag: those responsibilities have nothing to do with each other and should live in separate, focused classes (`AuthService`, `EmailService`, `ReportGenerator`).

High coupling often shows up as a change that “shouldn’t” ripple — renaming a private field in one class breaks unrelated tests elsewhere because other classes were reading its concrete type directly instead of through an interface. Reviewing coupling and cohesion is usually the first thing to check when a codebase feels hard to change safely: fixing cohesion means splitting overloaded classes; fixing coupling means introducing interfaces and dependency injection at the seams between them.
