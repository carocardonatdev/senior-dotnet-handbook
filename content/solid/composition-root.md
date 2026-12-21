---
title: What is the "composition root," and how does it relate to DIP?
level: mid
summary: The single place, near the application's entry point, where concrete implementations are wired to the abstractions the rest of the codebase depends on.
tags: [solid, dip, dependency-injection]
related: [solid/dependency-inversion-principle, solid/dip-vs-interfaces-everywhere]
---

The composition root is the single location in an application — typically near its entry point (`Program.cs`, `Startup.cs`, or a DI container’s registration block) — where concrete implementations are wired up to the abstractions that the rest of the codebase depends on. Every other part of the application refers only to interfaces; the composition root is the one place that knows about, and instantiates, concrete classes.

It’s the practical mechanism that makes DIP work at the application level: if every class depended on abstractions but *nothing* ever supplied a concrete implementation, the program couldn’t run. DIP says “depend on abstractions”; the composition root is where those abstractions are finally connected to something real, exactly once, in exactly one place.

## Where and how is this used in practice?

```csharp
// Program.cs — the composition root. This is the ONLY file that references
// concrete implementations directly; every other class depends on the interfaces.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IOrderRepository, SqlOrderRepository>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();
```

`OrderService`, `SqlOrderRepository`, and `SmtpEmailSender` are defined elsewhere in the codebase and never reference each other directly by concrete type — `Program.cs` is where they’re finally connected. Swapping `SqlOrderRepository` for `PostgresOrderRepository`, or scoping in a fake for integration tests, means editing exactly this one file, not hunting through the codebase for every place a repository gets constructed.
