---
title: What problem does Span<T> solve, and why can't you use it across an await?
level: senior
summary: It gives you a view over existing memory, such as part of an array or string, without copying it. It is a ref struct that lives only on the stack, so it cannot be kept in the state that an await stores on the heap.
tags: [performance, memory, span]
related: [csharp/gc-generations, csharp/value-types-vs-reference-types]
---

Parsing with `Substring` or `Split` creates a new string for each piece. A span points to the original data with an offset and a length, so slicing it allocates nothing.

The compiler enforces the restrictions of a `ref struct`: it cannot be a field of a class, it cannot be boxed, and it cannot be alive across an `await` or `yield`. These rules guarantee that the span never outlives the memory it points to.

When the data must cross an `await` or be stored in a field, use `Memory<T>` and get a span from it at the moment you process it.

## Example

```csharp
// "2026-12-21;4500;USD" without allocating any substring
static decimal ReadAmount(ReadOnlySpan<char> line)
{
    line = line[(line.IndexOf(';') + 1)..];
    return decimal.Parse(line[..line.IndexOf(';')], CultureInfo.InvariantCulture);
}
```

## Likely follow-up

**Would you use spans in ordinary business code?** Not by default. They pay off in hot paths that process a lot of text or binary data. Elsewhere clearer code is worth more than a few saved allocations.
