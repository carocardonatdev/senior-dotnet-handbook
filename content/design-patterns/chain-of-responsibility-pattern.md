---
title: What is the Chain of Responsibility pattern?
level: mid
summary: Chain of Responsibility passes a request along a chain of handlers until one of them handles it, decoupling the sender from knowing which specific handler will process it — or how many there are.
tags: [design-patterns, behavioral, chain-of-responsibility]
related: [design-patterns/command-pattern, design-patterns/template-method-pattern]
---

Chain of Responsibility is a **behavioral pattern** where a request travels along a chain of handler objects, each getting a chance to process it and decide whether to pass it further down the chain. The sender only ever talks to the first handler in the chain — it has no idea how many handlers exist, which one will actually process the request, or how the chain is structured.

Each handler implements the same interface, holds a reference to the next handler, and follows a consistent shape: check whether it can handle the request; if so, handle it (and optionally still forward it); if not, forward it unconditionally to the next handler (or do nothing if it’s the last link).

This decouples “who sends a request” from “who handles it,” and lets the chain’s composition change at runtime — handlers can be added, removed, or reordered without touching the sender or any other handler’s code.

## Where and how is this used in practice?

```csharp
public abstract class SupportHandler
{
    protected SupportHandler? Next;
    public SupportHandler SetNext(SupportHandler next) { Next = next; return next; }
    public abstract void Handle(SupportTicket ticket);
}

public class TierOneSupport : SupportHandler
{
    public override void Handle(SupportTicket ticket)
    {
        if (ticket.Severity == Severity.Low) Console.WriteLine("Tier 1 resolved it.");
        else Next?.Handle(ticket); // Can't handle it — pass it on.
    }
}

public class TierTwoSupport : SupportHandler
{
    public override void Handle(SupportTicket ticket)
    {
        if (ticket.Severity == Severity.Medium) Console.WriteLine("Tier 2 resolved it.");
        else Next?.Handle(ticket);
    }
}

public class EngineeringEscalation : SupportHandler
{
    public override void Handle(SupportTicket ticket) => Console.WriteLine("Escalated to engineering.");
}

// Build the chain once, at composition time:
var tier1 = new TierOneSupport();
tier1.SetNext(new TierTwoSupport()).SetNext(new EngineeringEscalation());

tier1.Handle(new SupportTicket(Severity.High)); // Travels: Tier1 -> Tier2 -> Engineering.
```

The submitting code just calls `tier1.Handle(ticket)` — it has no idea there are three tiers or which one will actually resolve it. This is the same mechanism behind ASP.NET Core’s **middleware pipeline**: each middleware component decides whether to handle a request itself or call `next()` to pass it down the chain, without any middleware knowing what comes after it.
