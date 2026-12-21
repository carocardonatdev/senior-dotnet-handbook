---
title: What is the Interface Segregation Principle (ISP), applied to a real case?
level: senior
summary: Clients shouldn't be forced to depend on methods they don't use — prefer several small, focused interfaces over one large one.
tags: [solid, interfaces, design-principles]
related: [oop/single-responsibility-principle, oop/open-closed-principle, oop/liskov-substitution-principle, oop/dependency-inversion-principle, oop/what-is-an-interface]
---

The Interface Segregation Principle (the “I” in SOLID) states that no client should be forced to depend on methods it doesn’t use. A large, “fat” interface that bundles many unrelated operations forces every implementer to provide (or stub out) methods it has no real business implementing — prefer several small, focused interfaces that clients can depend on individually.

```csharp
// Violates ISP: any printer implementation is forced to handle scanning and faxing too
public interface IMultiFunctionDevice
{
    void Print(Document doc);
    void Scan(Document doc);
    void Fax(Document doc);
}

public class SimplePrinter : IMultiFunctionDevice
{
    public void Print(Document doc) { /* ... */ }
    public void Scan(Document doc) => throw new NotSupportedException();   // ISP violation
    public void Fax(Document doc) => throw new NotSupportedException();
}
```

Splitting into focused interfaces lets each device implement only what it actually supports, and lets clients depend only on the capability they need:

```csharp
public interface IPrinter { void Print(Document doc); }
public interface IScanner { void Scan(Document doc); }
public interface IFax { void Fax(Document doc); }

public class SimplePrinter : IPrinter
{
    public void Print(Document doc) { /* ... */ }
}
```

## Where and how is this used in practice?

ISP shows up constantly in repository/service interfaces that accumulate methods over time until most implementers only need a fraction of them:

```csharp
// Before: one bloated interface most callers only partially need
public interface IUserService
{
    Task<User> GetByIdAsync(int id);
    Task UpdatePasswordAsync(int id, string newPassword);
    Task SendWelcomeEmailAsync(int id);
    Task<Report> GenerateActivityReportAsync(int id);
}

// After: split by client need
public interface IUserReader { Task<User> GetByIdAsync(int id); }
public interface IPasswordManager { Task UpdatePasswordAsync(int id, string newPassword); }
```

A read-only reporting feature can now depend only on `IUserReader`, with no visibility into (or accidental coupling to) password management — smaller interfaces also make mocking in tests far simpler, since a test double only needs to implement the handful of methods actually exercised.
