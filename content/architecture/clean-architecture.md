---
title: What does Clean Architecture protect you from, and when is it too much?
level: mid
summary: It keeps business rules independent of the database, the framework and external services by pointing all dependencies inwards. In an application that is mostly CRUD, there are few rules to protect and the layers only add work.
tags: [clean-architecture, layers, dependencies]
related: [solid/dip-and-hexagonal-architecture, architecture/vertical-slices]
---

The central rule is the direction of dependencies:

- **Domain:** entities and rules. It references nothing.
- **Application:** use cases and the interfaces they need.
- **Infrastructure:** EF Core, messaging, external APIs. It implements those interfaces.
- **API:** receives requests and connects everything.

The benefit is practical. Rules can be tested without a database, and replacing a provider does not touch them.

Signs that it has gone too far are an interface for every class, five files to add one field, and use cases that only pass a call to the repository.

## Example

```csharp
// Application: declares what it needs
public interface IPaymentGateway
{
    Task<PaymentResult> ChargeAsync(Money amount, string token, CancellationToken cancellationToken);
}

// Infrastructure: knows the provider
internal sealed class AcmePaymentGateway(HttpClient http) : IPaymentGateway { /* ... */ }
```

## Likely follow-up

**Should the domain use `DbContext` directly?** In the strict version, no. Many teams let the application layer use EF Core, since `DbContext` is already a unit of work and changing database engines is rare. What matters is making that decision knowingly and applying it consistently.
