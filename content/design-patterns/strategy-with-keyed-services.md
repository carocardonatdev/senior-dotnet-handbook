---
title: How do you choose an implementation at run time with dependency injection in .NET?
level: mid
summary: Register all the implementations and select one by a key. You can inject the collection and look for the one that matches, or use keyed services, available since .NET 8.
tags: [strategy, dependency-injection, keyed-services]
related: [design-patterns/strategy-pattern, solid/strategy-pattern-and-ocp]
---

The first option uses nothing special. Each strategy says what it handles, and the class that needs it receives all of them. It is easy to test and fits when the value comes from the data.

**Keyed services** let the container resolve by key. They are ideal when the key is known when writing the code, for example two storage accounts.

For a key that arrives at run time you would call `GetRequiredKeyedService` with the provider. Do it in a small factory so the rest of the code does not depend on the container.

## Example

```csharp
public interface IShippingCalculator
{
    string Carrier { get; }
    decimal Calculate(Package package);
}

public sealed class ShippingQuotes(IEnumerable<IShippingCalculator> calculators)
{
    private readonly Dictionary<string, IShippingCalculator> _byCarrier =
        calculators.ToDictionary(c => c.Carrier, StringComparer.OrdinalIgnoreCase);

    public decimal? Quote(string carrier, Package package) =>
        _byCarrier.TryGetValue(carrier, out var calculator) ? calculator.Calculate(package) : null;
}

// With a key fixed in code
builder.Services.AddKeyedSingleton<IBlobStore, ArchiveStore>("archive");

public sealed class Exporter([FromKeyedServices("archive")] IBlobStore store);
```

## Likely follow-up

**What is the disadvantage of injecting the collection?** All the implementations are created even if you use one. If any of them is expensive to build, move that work out of the constructor or resolve by key.
