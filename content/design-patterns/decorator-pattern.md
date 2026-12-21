---
title: What is the Decorator pattern?
level: junior
summary: Decorator attaches new behavior to an object dynamically by wrapping it in another object that implements the same interface, letting you compose behavior at runtime instead of via a rigid inheritance hierarchy.
tags: [design-patterns, structural, decorator]
related: [design-patterns/adapter-pattern, design-patterns/facade-pattern]
---

Decorator is a **structural pattern** that adds behavior to an individual object by wrapping it in another object that implements the **same interface** and delegates to the wrapped object, adding its own behavior before or after the delegated call. Because the decorator implements the same interface as what it wraps, decorators can be **stacked** — each layer adds one concern, and the caller can’t tell (and doesn’t need to know) how many layers deep it’s calling.

It exists as an alternative to subclassing for adding behavior. Subclassing to add every combination of optional behavior (`Coffee`, `CoffeeWithMilk`, `CoffeeWithMilkAndSugar`, `CoffeeWithSugar`…) explodes combinatorially. Decorator instead lets you compose independent, single-purpose wrappers at runtime, in whatever combination is needed.

## Where and how is this used in practice?

```csharp
public interface IDataReader
{
    string Read();
}

public class FileDataReader : IDataReader
{
    public string Read() => File.ReadAllText("data.txt");
}

// Each decorator wraps an IDataReader and adds one concern, implementing the SAME interface.
public class EncryptedDataReader : IDataReader
{
    private readonly IDataReader _inner;
    public EncryptedDataReader(IDataReader inner) => _inner = inner;
    public string Read() => Decrypt(_inner.Read());
    private string Decrypt(string data) => /* ... */ data;
}

public class CachedDataReader : IDataReader
{
    private readonly IDataReader _inner;
    private string? _cached;
    public CachedDataReader(IDataReader inner) => _inner = inner;
    public string Read() => _cached ??= _inner.Read();
}

// Stacked at composition time — caller only ever sees IDataReader.
IDataReader reader = new CachedDataReader(new EncryptedDataReader(new FileDataReader()));
```

`reader.Read()` transparently gets caching *and* decryption, in that order, without `FileDataReader` knowing either concern exists, and without a `CachedEncryptedFileDataReader` subclass ever needing to be written. This is the same mechanism behind .NET’s `Stream` wrapping (`GZipStream` wrapping a `FileStream` wrapping a `BufferedStream`) — each layer adds one transformation, stacked at will.
