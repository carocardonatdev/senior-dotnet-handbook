---
title: What is the Null Object pattern, and what problem does it solve?
level: senior
summary: Null Object provides a neutral, do-nothing implementation of an interface to use instead of null, eliminating null checks at every call site while keeping the calling code's control flow uniform.
tags: [design-patterns, null-object, strategy]
related: [design-patterns/strategy-pattern, design-patterns/singleton-pattern]
---

Null Object is a pattern where, instead of returning or storing `null` to represent “no implementation available,” you provide a real object implementing the same interface whose methods do nothing (or return a neutral, safe default). Calling code always has a real object to call methods on — there’s no `null` reference to check for, and no `NullReferenceException` risk at that call site.

It solves a specific, recurring problem: **`null` checks scattered across every place a reference might be absent**, each one a small opportunity for an easy-to-miss bug (`NullReferenceException` being one of the most common runtime failures in object-oriented code). Null Object replaces “is this null? if so, skip / use a default” logic at N call sites with one class, written once, that encodes what “nothing” should actually behave like.

Structurally, it’s the same shape as Strategy — an interchangeable implementation behind a shared interface — with the specific twist that this particular implementation’s job is to do nothing. It’s often paired with Singleton, since a Null Object instance is stateless and safely shared.

**Where it doesn’t fit**: when the caller genuinely needs to distinguish “absent” from “present but neutral” — e.g., “no logger configured” vs. “a logger configured to log nothing” might be semantically the same, but “no customer found” vs. “a customer object representing an anonymous guest” usually are *not* interchangeable, and collapsing that distinction with a Null Object would hide a real absence that calling code needed to react to.

## Where and how is this used in practice?

```csharp
public interface ILogger { void Log(string message); }

// Real implementation.
public class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}

// Null Object — implements the SAME interface, does nothing. Safe to share as a singleton.
public sealed class NullLogger : ILogger
{
    public static readonly NullLogger Instance = new();
    private NullLogger() { }
    public void Log(string message) { /* intentionally does nothing */ }
}

public class OrderService
{
    private readonly ILogger _logger;
    // No null check needed anywhere below — a caller who doesn't want logging
    // just passes NullLogger.Instance instead of null.
    public OrderService(ILogger? logger) => _logger = logger ?? NullLogger.Instance;

    public void PlaceOrder(Order order)
    {
        _logger.Log($"Placing order {order.Id}"); // Always safe — never a null check here.
    }
}
```

Without Null Object, `_logger.Log(...)` would need an `if (_logger != null)` guard at every call site inside `OrderService` — with it, that check is written exactly once, inside `NullLogger` itself, and every caller gets uniform, guard-free control flow.
