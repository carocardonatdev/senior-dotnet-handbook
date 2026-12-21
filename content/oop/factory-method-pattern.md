---
title: What is the Factory Method pattern?
level: mid
summary: Delegates object creation to a dedicated method (or class), decoupling callers from the concrete type being instantiated.
tags: [design-patterns, creational-patterns]
related: [oop/builder-pattern]
---

The Factory Method pattern moves the responsibility of creating an object out of the calling code and into a dedicated method (often overridden by subclasses, or provided by a separate factory class), so callers depend on an abstraction rather than a concrete `new SomeType()` call. This decouples “what gets created” from “how it’s used.”

```csharp
public interface IDocument { void Open(); }
public class PdfDocument : IDocument { public void Open() => Console.WriteLine("Opening PDF"); }
public class WordDocument : IDocument { public void Open() => Console.WriteLine("Opening Word doc"); }

public abstract class DocumentCreator
{
    public abstract IDocument CreateDocument();          // the factory method
    public void OpenNewDocument() => CreateDocument().Open();
}

public class PdfCreator : DocumentCreator
{
    public override IDocument CreateDocument() => new PdfDocument();
}
```

`OpenNewDocument` never mentions `PdfDocument` or `WordDocument` directly — each subclass of `DocumentCreator` decides which concrete type gets created, while the calling logic stays generic.

## Where and how is this used in practice?

A simpler, very common variant is a static/standalone factory method rather than a full class hierarchy — used whenever construction logic is non-trivial (validation, picking between several concrete types) and shouldn’t be duplicated at every call site:

```csharp
public static class NotificationChannelFactory
{
    public static INotificationChannel Create(string channelType) => channelType switch
    {
        "email" => new EmailChannel(),
        "sms" => new SmsChannel(),
        _ => throw new ArgumentException($"Unknown channel: {channelType}")
    };
}

var channel = NotificationChannelFactory.Create(config.PreferredChannel);
```

Centralizing this decision in one factory means adding a new channel type only requires touching the factory, not every place in the codebase that currently constructs a notification channel.
