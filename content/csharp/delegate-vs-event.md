---
title: What is the difference between a delegate and an event?
level: junior
summary: A public delegate field can be invoked, reassigned, or cleared by ANY code that can see it; an event restricts outside code to only += / -= subscription — only the declaring class can invoke it or clear other subscribers' handlers.
tags: [csharp, delegates, events]
related: [csharp/what-is-a-delegate, csharp/what-is-an-event]
---

An `event` is built on top of a delegate, but the `event` keyword adds a crucial **access restriction** that a plain public delegate field doesn’t have:

- **A public delegate field** can be freely invoked, reassigned (`=`, replacing every existing subscriber), or cleared by **any** code that has a reference to the object — external code isn’t limited to adding its own handler; it can wipe out every other subscriber’s handler, or trigger the delegate directly, which is rarely what the declaring class actually wants to allow.
- **An `event`** restricts external code to only `+=`/`-=` (subscribe/unsubscribe). Only code **inside the declaring class** can invoke the event or assign to it directly (`=`) — from outside the class, those operations simply don’t compile.

This is encapsulation applied specifically to the “who can trigger this notification, and who can mess with other subscribers’ handlers” question — a plain delegate field exposes far more control to external code than is usually safe or intended.

## Where and how is this used in practice?

```csharp
public class UnsafePublisher
{
    public Action? OnSomethingHappened; // Plain public delegate field — NOT an event.
}

var unsafePub = new UnsafePublisher();
unsafePub.OnSomethingHappened += () => Console.WriteLine("Handler A");
unsafePub.OnSomethingHappened += () => Console.WriteLine("Handler B");

unsafePub.OnSomethingHappened = () => Console.WriteLine("Only this one now"); // Wipes A and B!
unsafePub.OnSomethingHappened?.Invoke(); // External code can trigger it directly too — "Only this one now".

public class SafePublisher
{
    public event Action? OnSomethingHappened; // event — restricts outside code to += / -=.

    public void Trigger() => OnSomethingHappened?.Invoke(); // Only THIS class can invoke it.
}

var safePub = new SafePublisher();
safePub.OnSomethingHappened += () => Console.WriteLine("Handler A");
safePub.OnSomethingHappened += () => Console.WriteLine("Handler B");
// safePub.OnSomethingHappened = () => { };   // Compile error — can't reassign from outside.
// safePub.OnSomethingHappened.Invoke();       // Compile error — can't invoke from outside.
safePub.Trigger(); // Both A and B run — the only way to raise it is through SafePublisher itself.
```

`UnsafePublisher`’s plain delegate field lets any external caller silently discard other subscribers’ handlers or fire the notification whenever it wants — `SafePublisher`’s `event` closes both holes, which is exactly why `event` (not a bare public delegate field) is the correct, idiomatic choice whenever a class wants to notify subscribers without handing them that much control.
