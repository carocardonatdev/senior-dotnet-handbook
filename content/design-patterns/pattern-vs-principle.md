---
title: What's the difference between a design pattern and a design principle (like SOLID)?
level: junior
summary: A principle is a general guideline for what makes a design good (e.g. 'depend on abstractions'); a pattern is a specific, named structure of classes that often exists precisely to satisfy one or more principles.
tags: [design-patterns, solid, fundamentals]
related: [design-patterns/what-is-a-design-pattern, solid/what-is-solid]
---

A **principle** is a general rule of thumb about what makes a design good — it doesn’t prescribe any specific class structure. SOLID’s Dependency Inversion Principle says “depend on abstractions, not concretions”; it doesn’t tell you which classes to write to achieve that.

A **pattern** is a specific, named, reusable structure of classes and their collaboration that solves one recurring problem. Patterns are more concrete than principles — you can point at code and say “this is a Factory Method” — while principles are more abstract and apply across many different structures.

The relationship between them: patterns are often **one concrete way to satisfy a principle**.

- The **Strategy pattern** is a common way to satisfy the **Open/Closed Principle** — new behavior is added as a new strategy class, without modifying the class that uses it.
- The **Factory Method** and **Adapter** patterns are common ways to satisfy the **Dependency Inversion Principle** — calling code depends on an interface, not a concrete class.
- **Decorator** satisfies OCP for adding behavior, the same way Strategy satisfies it for swapping algorithms.

But the relationship isn’t one-to-one or mandatory: you can violate SOLID while using a pattern correctly (a Singleton with dozens of unrelated responsibilities still violates SRP), and you can satisfy SOLID without using any named pattern at all — principles are the *goal*, patterns are *one toolbox* of proven ways to get there, not the only way.

## Where and how is this used in practice?

```csharp
// Principle (DIP): "high-level code should depend on abstractions."
// Pattern (Factory Method): one concrete way to achieve that dependency direction.
public interface INotifier { void Send(string message); }

public abstract class NotifierFactory
{
    public abstract INotifier Create(); // Factory Method
}
```

In design discussions, this distinction matters for how you critique code: “this violates DIP” is feedback about the *principle* — it says what’s wrong, without saying how to fix it. “Extract this into a Factory Method” is feedback about a *pattern* — a specific fix. A strong design review moves fluently between both: naming the principle being violated to explain *why* something is a problem, then naming a pattern as *one* way (not the only way) to resolve it.
