---
title: What is a design pattern, and why do they exist?
level: junior
summary: A design pattern is a reusable, named solution to a recurring design problem — not code you copy, but a proven structure you adapt, letting teams communicate a whole approach in one word.
tags: [design-patterns, fundamentals]
related: [design-patterns/design-pattern-categories, design-patterns/pattern-vs-principle]
---

A design pattern is a **general, reusable solution to a problem that recurs in a particular context** in software design. It isn’t finished code you paste in — it’s a described structure of classes/objects and their relationships (roles, collaboration, trade-offs) that you adapt to your specific situation. The idea was popularized by the “Gang of Four” book (*Design Patterns: Elements of Reusable Object-Oriented Software*, 1994), which catalogued 23 patterns that experienced object-oriented designers kept independently reinventing.

Patterns exist for a few concrete reasons:

- **They capture proven solutions.** Instead of rediscovering a good way to decouple an object from the concrete classes it creates, you reuse a solution that’s already been battle-tested across many codebases (the Factory Method pattern).
- **They give teams a shared vocabulary.** Saying “let’s use a Decorator here” communicates an entire structure — wrapping, delegation, same-interface composition — in three words, instead of a paragraph of explanation.
- **They document trade-offs, not just structure.** A pattern description includes when to use it and when *not* to — e.g. Singleton solves single-instance access but introduces global state and hidden coupling, which is exactly why it’s controversial.

## Where and how is this used in practice?

In day-to-day code review, patterns act as compressed communication. A comment like this says a lot in one line:

```csharp
// Using Strategy here instead of a switch statement so new discount rules
// can be added without touching PriceCalculator.
public class PriceCalculator
{
    private readonly IDiscountStrategy _discount;
    public PriceCalculator(IDiscountStrategy discount) => _discount = discount;
    public decimal CalculateTotal(Order order) => _discount.Apply(order.Subtotal);
}
```

A reviewer who knows the Strategy pattern immediately understands the intent (interchangeable algorithms behind one interface), the trade-off (an extra interface and indirection layer), and what “done right” looks like — without the author having to re-explain object-oriented composition from scratch. That shared vocabulary, more than any specific class structure, is the main reason patterns are still taught and referenced daily.
