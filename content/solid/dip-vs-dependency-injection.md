---
title: What's the difference between DIP and Dependency Injection (DI)?
level: junior
summary: DIP is a design principle about depending on abstractions; DI is a technique for supplying those abstractions' concrete implementations from outside a class.
tags: [solid, dip, dependency-injection]
related: [solid/dependency-inversion-principle]
---

They’re related but not the same thing, and the similar names cause frequent confusion:

- **Dependency Inversion Principle (DIP)** is a *design principle*: high-level code should depend on abstractions, not concrete low-level implementations. It’s about the shape of your dependencies (who depends on whom), and it says nothing about *how* an object gets a reference to its dependency.
- **Dependency Injection (DI)** is a *technique*: supplying a class’s dependencies from the outside (via constructor, property, or method parameters) instead of the class creating them itself with `new`.

DI is one common, practical way to satisfy DIP — you inject an `IOrderRepository` implementation into `OrderProcessor`’s constructor rather than having `OrderProcessor` `new` it up internally. But you can apply DIP without a DI framework (manually passing an interface in), and you can use DI to wire together concrete classes with no abstraction at all, which wouldn’t satisfy DIP.

## Where and how is this used in practice?

```csharp
public interface IEmailSender { void Send(string to, string body); }
public class SmtpEmailSender : IEmailSender
{
    public void Send(string to, string body) { /* SMTP client */ }
}

public class WelcomeEmailService
{
    private readonly IEmailSender _sender;

    // DI: the dependency is injected via the constructor, not created internally.
    public WelcomeEmailService(IEmailSender sender) => _sender = sender;

    public void Welcome(string email) => _sender.Send(email, "Welcome!");
}

// In an ASP.NET Core Program.cs — a DI container wires the abstraction to its implementation.
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
```

`WelcomeEmailService` depends on the `IEmailSender` abstraction (DIP), and a DI container is the mechanism that resolves and hands it a `SmtpEmailSender` instance at runtime (DI). Swapping in a `SendGridEmailSender` for testing or a provider change requires only a one-line registration change — no edits to `WelcomeEmailService` itself.
