---
title: What is the difference between architectural patterns, design patterns, and idioms?
level: senior
summary: The three sit at different altitudes: idioms are language-specific low-level conventions, design patterns are reusable object-collaboration structures within an application, and architectural patterns shape the structure of an entire system.
tags: [design-patterns, architecture, fundamentals]
related: [design-patterns/what-is-a-design-pattern, design-patterns/enterprise-patterns-vs-gof-patterns]
---

These three terms describe reusable solutions at three different **altitudes** — the distinction that matters is scope and language-dependence, not “better” or “more advanced”:

- **Idioms** are low-level, **language-specific** conventions for handling a common situation cleanly — they don’t generalize across languages, because they exist to work *with* a particular language’s specific features. C#‘s `using` statement for deterministic disposal, null-conditional operators (`?.`) for safe navigation, or LINQ query comprehension syntax are idioms: the underlying need (release a resource; avoid a null check) is universal, but the exact *idiomatic* way to express it is specific to C#.
- **Design patterns** (the GoF catalog and its relatives) are **reusable object-collaboration structures**, applicable within a single application, largely **language-independent** in concept (Strategy, Observer, and Decorator translate conceptually into Java, Python, or TypeScript, even though the implementation ceremony varies). They operate at the scale of “how do a handful of classes work together,” as covered throughout this topic.
- **Architectural patterns** describe the **large-scale structure of an entire system or application** — how major components/layers/services are organized and communicate. Layered (N-tier) architecture, Hexagonal/Clean Architecture, microservices, event sourcing, and CQRS are architectural patterns: they constrain how whole subsystems relate, not how two classes collaborate.

The three compose, rather than compete: a system built with a microservices architectural pattern might implement individual services using Hexagonal Architecture (also architectural), whose internals use Strategy and Repository (design patterns), written in C# using `async`/`await` and LINQ (idioms) — each layer solving a problem at its own scope, using vocabulary appropriate to that scope.

## Where and how is this used in practice?

```plaintext
Architectural pattern (system-level):
  Microservices — OrderService, InventoryService, PaymentService as independent deployables.

Design pattern (class-collaboration-level, inside OrderService):
  Repository (data access) + Strategy (discount calculation) + Command (order placement).

Idiom (language-level, inside a single method):
  using var transaction = connection.BeginTransaction();
  var total = order.Lines.Sum(line => line.Price * line.Quantity); // LINQ idiom.
```

Using the right term in a design discussion matters because it signals *scope*: proposing “let’s use CQRS here” is an architectural-level conversation about splitting read/write models across a whole feature, while “let’s use Strategy here” is a class-level conversation about one method’s implementation — conflating the two levels in a discussion tends to produce solutions sized wrong for the actual problem.
