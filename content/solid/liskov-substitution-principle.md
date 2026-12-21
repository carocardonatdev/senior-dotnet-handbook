---
title: What is the Liskov Substitution Principle (LSP)?
level: junior
summary: Objects of a subclass must be replaceable with objects of the base class without breaking the correctness of the program.
tags: [solid, lsp]
related: [solid/subclass-substitutability, solid/open-closed-principle]
---

The Liskov Substitution Principle, named after Barbara Liskov, states that objects of a subtype must be **substitutable for objects of their base type** without altering the correctness of the program. If code works correctly using a `Bird`, it must keep working correctly when handed any subclass of `Bird` — a caller shouldn’t need to know or care which concrete subtype it received.

This goes beyond just satisfying the compiler (matching method signatures). It’s about behavioral compatibility: a subclass shouldn’t weaken preconditions the base class promised to accept, strengthen postconditions the base class promised to deliver, or throw new exceptions the caller never had to handle.

## Where and how is this used in practice?

The textbook violation is `Square` inheriting from `Rectangle`:

```csharp
public class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    public int Area() => Width * Height;
}

// Violates LSP: setting Width on a Square silently changes Height too, breaking
// any code that assumed setting Width alone leaves Height unchanged.
public class Square : Rectangle
{
    public override int Width
    {
        get => base.Width;
        set { base.Width = value; base.Height = value; }
    }
}
```

Code like `rectangle.Width = 5; rectangle.Height = 10; Assert(rectangle.Area() == 50);` is correct for any real `Rectangle`, but breaks silently if handed a `Square`. That’s an LSP violation: the subclass looks correct in isolation but breaks a contract callers relied on. The fix is usually to stop modeling `Square` as a subtype of `Rectangle` and instead have both implement a common `IShape` interface with no shared mutable state.
