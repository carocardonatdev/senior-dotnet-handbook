---
title: What is an immutable object, and why is it useful?
level: mid
summary: An object whose state cannot change after construction, eliminating a whole class of bugs around shared, mutable state.
tags: [immutability, design-principles]
related: [oop/value-object-vs-entity, oop/equals-and-gethashcode]
---

An immutable object is one whose observable state can never change once it’s constructed — every “modification” instead produces a new object, leaving the original untouched. In C#, this is typically achieved with read-only properties set only in the constructor (or `record` types, which provide immutability and value-based equality by default).

```csharp
public sealed class Point
{
    public double X { get; }
    public double Y { get; }

    public Point(double x, double y) => (X, Y) = (x, y);

    public Point Translate(double dx, double dy) => new Point(X + dx, Y + dy);  // returns a new object
}

var p1 = new Point(0, 0);
var p2 = p1.Translate(3, 4);   // p1 is unchanged; p2 is a new Point
```

Immutability is valuable because it eliminates an entire category of bugs: an immutable object can be freely shared across threads without locks (no thread can ever observe it mid-mutation), passed around without defensive copying, and used as a dictionary key or in a `HashSet` safely, since its hash code can never change after insertion.

## Where and how is this used in practice?

Domain value objects (like money, dates, or coordinates) are almost always modeled as immutable, since their entire identity *is* their value — there’s no meaningful notion of “the same `Money` object with a different amount,” only a different `Money` value:

```csharp
public record Money(decimal Amount, string Currency)
{
    public Money Add(Money other)
    {
        if (Currency != other.Currency) throw new InvalidOperationException("Currency mismatch.");
        return this with { Amount = Amount + other.Amount };
    }
}
```

`with` expressions make working with immutable records ergonomic — `Add` doesn’t mutate `this`, it produces a new `Money` value, which is exactly the semantics you want when passing amounts between threads or caching computed totals without fear of them being silently changed elsewhere.
