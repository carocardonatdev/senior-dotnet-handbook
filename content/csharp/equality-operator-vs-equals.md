---
title: What is the difference between == and .Equals()?
level: junior
summary: == is an operator resolved at compile time (and can be overloaded per type); .Equals() is a virtual instance method resolved at runtime — for reference types both default to identity comparison unless a type overrides them to compare values.
tags: [csharp, equality, fundamentals]
related: [csharp/class-vs-struct-vs-record]
---

`==` and `.Equals()` both check equality, but they’re resolved differently and can disagree:

- **`==` is an operator.** For a given pair of types, the compiler picks which `==` implementation to call **at compile time**, based on the *static* (compile-time) type of the operands. Unless a type explicitly overloads `operator ==`, the default for reference types is reference identity (same object), and for value types it’s a bitwise/field comparison. Because it’s compile-time-bound, `==` on two variables typed as `object` uses `object`’s `==` — reference equality — even if the runtime objects are of a type that overloaded `==` for value comparison.
- **`.Equals()` is a virtual instance method** declared on `object` and typically overridden per type. Because it’s virtual, it’s resolved at **runtime** based on the object’s actual type — so `a.Equals(b)` calls whatever `Equals` the *runtime* type of `a` actually implements, regardless of the variables’ compile-time types.

For built-in reference types without an override, both behave identically (reference equality). The difference shows up specifically when a type overrides `Equals` (and often `operator ==` to match it) for value-based comparison — `string` and `record` types both do this — and when comparing through a more general compile-time type like `object`.

## Where and how is this used in practice?

```csharp
string a = "hello";
string b = new string("hello".ToCharArray()); // Different object, same content.

Console.WriteLine(a == b);        // True — string overloads == for value comparison.
Console.WriteLine(a.Equals(b));   // True — string overrides Equals to match.

object oa = a;
object ob = b;
Console.WriteLine(oa == ob);      // Still True here, because string's == overload is used
                                   // even through object references, since string overloads == itself.

public class Point
{
    public int X, Y;
    public override bool Equals(object? obj) =>
        obj is Point p && p.X == X && p.Y == Y; // Overridden for value comparison.
    public override int GetHashCode() => HashCode.Combine(X, Y);
    // No operator== overload here — == still falls back to reference identity!
}

var p1 = new Point { X = 1, Y = 2 };
var p2 = new Point { X = 1, Y = 2 };
Console.WriteLine(p1 == p2);       // False — no == overload, still reference equality.
Console.WriteLine(p1.Equals(p2));  // True — Equals was overridden.
```

`Point` shows the trap directly: overriding `Equals` alone changes what `.Equals()` reports but does **not** change what `==` does — a type that wants both to agree needs to overload `operator ==`/`operator !=` explicitly (or use a `record`, which generates both consistently).
