---
title: Why is composition often preferred over inheritance?
level: mid
summary: The fragile base class problem, tighter coupling, and how composition keeps behavior swappable.
tags: [composition, inheritance, design-principles, solid]
related: [oop/encapsulation-vs-abstraction, architecture/when-to-use-cqrs]
---

Inheritance creates a tight, compile-time coupling between a base class and every class that derives from it: a change to the base class can silently break subclasses (the “fragile base class problem”), and a class can only extend *one* base class in most mainstream OOP languages, which quickly leads to rigid, deep hierarchies when behavior doesn’t fit neatly into a single “is-a” relationship.

Composition builds behavior by combining small, focused objects at runtime instead of baking it into a static hierarchy. A class *has-a* collaborator (injected, typically through its constructor) rather than *is-a* specialization of one. This keeps classes loosely coupled, makes behavior swappable without touching the depending class, and avoids forcing unrelated types into the same inheritance tree just to reuse a bit of logic.

This is the idea behind “favor composition over inheritance”: use inheritance for genuine, stable *is-a* relationships, and composition for everything that’s really about *behavior* that might vary or be reused independently.

## Where and how is this used in practice?

Consider a notification system that needs to send alerts through different channels:

```csharp
// Fragile: forces every new channel into a rigid hierarchy
public abstract class Notifier
{
    public abstract void Send(string message);
}

public class EmailNotifier : Notifier { /* ... */ }
public class SmsNotifier : Notifier { /* ... */ }
// Adding "send via Email AND SMS" now means multiple inheritance, which isn't even possible.
```

With composition, the sending strategy is injected instead of inherited:

```csharp
public interface IMessageChannel
{
    Task SendAsync(string message);
}

public class NotificationService
{
    private readonly IEnumerable<IMessageChannel> _channels;

    public NotificationService(IEnumerable<IMessageChannel> channels)
        => _channels = channels;

    public async Task NotifyAsync(string message)
    {
        foreach (var channel in _channels)
            await channel.SendAsync(message);
    }
}
```

Now `NotificationService` can be composed with any combination of `EmailChannel`, `SmsChannel`, or a new `SlackChannel` — added later without touching `NotificationService` or any existing channel at all. This is exactly the pattern dependency injection containers in ASP.NET Core rely on: services are composed from smaller collaborators registered independently, not stitched together through inheritance.
