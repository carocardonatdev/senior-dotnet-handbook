---
title: How would you evaluate if a design is genuinely "object-oriented" or just "procedural code with classes"?
level: senior
summary: Check whether behavior lives with the data it protects, or whether classes are just data bags manipulated by external procedural logic.
tags: [design-principles, code-review]
related: [oop/rich-vs-anemic-domain-model, oop/single-responsibility-principle, oop/coupling-and-cohesion]
---

A codebase can use classes everywhere and still be procedural in spirit — “classes” that are just data bags, with all the actual logic living in separate “manager”/“helper”/“service” classes that manipulate that data from the outside. A few concrete checks distinguish genuine OOP from this:

- **Where do invariants get enforced?** In real OOP, an object protects its own rules through its methods (`order.Submit()` validates before changing state). In procedural-with-classes, any external code can set properties directly, and validation (if it exists) is scattered across every call site that happens to remember to check.
- **How much does external code know about an object’s internals?** Genuine encapsulation means callers only see behavior (`account.Withdraw(amount)`), not raw state they must correctly manipulate themselves (`account.Balance -= amount`, done consistently everywhere by hand).
- **Does polymorphism replace conditionals on type?** A large `switch` on an enum or type tag, repeated at multiple call sites, is a signal that polymorphism should be doing that dispatch instead — the whole point of virtual methods is eliminating exactly this pattern.

```csharp
// Procedural-with-classes: Order is a data bag, OrderProcessor holds all the logic
public class Order { public List<OrderLine> Lines; public string Status; }
public class OrderProcessor
{
    public void Submit(Order order)
    {
        if (order.Lines.Count == 0) throw new InvalidOperationException();
        order.Status = "Submitted";   // nothing stops other code from setting Status directly, too
    }
}
```

## Where and how is this used in practice?

A quick, practical litmus test during code review: pick a class and ask “if I `grep` for direct writes to this class’s fields/properties, how many places outside the class itself do it?” In a genuinely object-oriented design, the answer for meaningful state should be close to zero — nearly all mutation happens through the object’s own methods:

```csharp
// Genuinely OOP: Order enforces its own invariant, nowhere else can set Status directly
public class Order
{
    private readonly List<OrderLine> _lines = new();
    public string Status { get; private set; } = "Draft";

    public void Submit()
    {
        if (!_lines.Any()) throw new InvalidOperationException();
        Status = "Submitted";
    }
}
```

If a codebase has classes but the actual business rules and mutation all happen in separate functions/services acting on public properties, it’s procedural code wearing an OOP costume — the fix isn’t more classes, it’s moving behavior back next to the data it’s responsible for protecting.
