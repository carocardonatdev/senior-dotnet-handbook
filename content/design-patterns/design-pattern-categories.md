---
title: What are the three main categories of design patterns (Creational, Structural, Behavioral)?
level: junior
summary: Creational patterns control object creation, Structural patterns compose objects into larger structures, and Behavioral patterns manage how objects communicate and share responsibility.
tags: [design-patterns, fundamentals]
related: [design-patterns/what-is-a-design-pattern, design-patterns/singleton-pattern, design-patterns/adapter-pattern, design-patterns/observer-pattern]
---

The Gang of Four’s 23 patterns are grouped into three categories, based on what problem they solve:

- **Creational patterns** deal with **how objects get created**, so the calling code doesn’t need to know or depend on concrete classes directly. Examples: Singleton (one shared instance), Factory Method (defer instantiation to a subclass/method), Builder (construct a complex object step by step), Abstract Factory (families of related objects), Prototype (clone an existing object).
- **Structural patterns** deal with **how objects and classes are composed** into larger structures while keeping them flexible and efficient. Examples: Adapter (make an incompatible interface fit), Decorator (attach behavior dynamically), Facade (simplify a complex subsystem behind one interface), Composite (treat individual objects and groups uniformly), Proxy (control access to another object).
- **Behavioral patterns** deal with **how objects communicate and distribute responsibility** among each other. Examples: Observer (notify dependents of state changes), Strategy (interchangeable algorithms), Template Method (skeleton algorithm, customizable steps), Iterator (sequential access without exposing internal structure), Command (encapsulate a request as an object).

## Where and how is this used in practice?

The category tells you what kind of problem you’re facing before you even pick a specific pattern:

```plaintext
Problem: "I need to build a complex Order object with many optional parts."
  -> Creational problem -> reach for Builder.

Problem: "My code expects IPaymentGateway but this SDK exposes a totally different shape."
  -> Structural problem -> reach for Adapter.

Problem: "Multiple parts of the system need to react whenever an order's status changes."
  -> Behavioral problem -> reach for Observer.
```

Recognizing the category first — “is this about *creating* something, *composing* something, or *coordinating behavior* between objects?” — narrows a catalog of 23 patterns down to 5-8 relevant candidates before you even compare specific pattern trade-offs, which is the practical value of the classification in day-to-day design decisions.
