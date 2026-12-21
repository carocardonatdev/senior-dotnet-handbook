---
title: Why can you assign IEnumerable<string> to IEnumerable<object>, but not List<string> to List<object>?
level: senior
summary: IEnumerable<T> only returns values, so treating strings as objects is always safe. List<T> also accepts values, and the conversion would let someone add a number to a list of strings.
tags: [generics, variance, type-system]
related: [csharp/generic-constraints, csharp/what-are-generics]
---

- **Covariance** (`out T`) applies when a type only produces `T`. A source of strings can act as a source of objects.
- **Contravariance** (`in T`) applies when a type only consumes `T`. A handler for any object can act as a handler for strings.
- **Invariance** is what remains when a type does both, as `List<T>` does.

Variance is only available on interfaces and delegates, and only for reference types. `IEnumerable<int>` does not convert to `IEnumerable<object>`.

## Example

```csharp
IEnumerable<object> items = new List<string> { "a", "b" };   // covariant

Action<object> logAny = value => Console.WriteLine(value);
Action<string> logText = logAny;                              // contravariant

public interface IHandler<in TMessage>
{
    Task HandleAsync(TMessage message);
}
```

## Likely follow-up

**Where has C# broken this rule?** Arrays are covariant. `object[] items = new string[1]` compiles, and assigning `items[0] = 1` throws `ArrayTypeMismatchException` at run time.
