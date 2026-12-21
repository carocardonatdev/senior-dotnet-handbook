---
title: What is the Factory Method pattern?
level: junior
summary: Factory Method defines an interface for creating an object but lets subclasses (or a passed-in delegate/strategy) decide which concrete class to instantiate, so calling code depends on an abstraction, not a concrete type.
tags: [design-patterns, creational, factory-method]
related: [design-patterns/factory-method-vs-new, design-patterns/builder-pattern]
---

Factory Method is a **creational pattern** where object creation is delegated to a method — often overridden in a subclass, or supplied as a delegate/strategy — instead of the calling code calling `new` on a concrete class directly. The caller depends only on a base type or interface; the factory method decides which concrete implementation to produce.

The pattern is useful whenever:

- The exact type to create depends on runtime input (a document format, a shipping provider, a notification channel) and that decision logic shouldn’t be duplicated at every call site.
- You want to add new concrete types later **without modifying existing calling code** — new creation logic is a new factory branch or a new subclass, not an edit to every place `new` was called (this is Factory Method satisfying the Open/Closed Principle for object creation).
- Construction itself is nontrivial — it might need to pick a strategy, read configuration, or choose between several constructors based on input.

## Where and how is this used in practice?

```csharp
public abstract class NotificationCreator
{
    public abstract INotification Create();

    public void Notify(string message)
    {
        var notification = Create(); // Factory Method — subclass decides the concrete type.
        notification.Send(message);
    }
}

public class EmailNotificationCreator : NotificationCreator
{
    public override INotification Create() => new EmailNotification();
}

public class SmsNotificationCreator : NotificationCreator
{
    public override INotification Create() => new SmsNotification();
}
```

Calling code only ever depends on `NotificationCreator` and `INotification` — it never mentions `EmailNotification` or `SmsNotification` directly. Adding a `PushNotificationCreator` later requires zero changes to `Notify` or to any existing caller, which is the practical payoff: creation logic is isolated in one place per type, and new types plug in without touching what already works.
