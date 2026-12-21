---
title: What are mixins/traits?
level: mid
summary: Reusable, composable units of behavior that can be mixed into a class without a traditional single-inheritance relationship.
tags: [inheritance, language-design]
related: [oop/diamond-problem, oop/composition-over-inheritance]
---

A mixin (or trait) is a reusable unit of behavior meant to be “mixed into” multiple, otherwise unrelated classes, giving them shared functionality without forcing them into the same inheritance hierarchy. It’s a middle ground between single inheritance (one base class only) and full multiple inheritance (with all its ambiguity risk) — languages like Ruby (`module` mixins) and Scala (`trait`) support this natively.

```ruby
module Loggable
  def log(message) = puts("[#{self.class}] #{message}")
end

class OrderProcessor
  include Loggable   # mixed in, not inherited
end

class PaymentGateway
  include Loggable   # unrelated class, same behavior
end
```

Both classes gain `log` without sharing a common ancestor and without C++-style diamond ambiguity, because the mixin mechanism has explicit rules for resolving conflicts between mixed-in methods.

## Where and how is this used in practice?

C# has no first-class mixin/trait syntax, but two features approximate the same goal: **default interface methods** (C# 8+) let an interface carry shared implementation that “mixes in” to any implementing class, and **extension methods** add behavior to existing types without touching their class hierarchy at all.

```csharp
public interface ILoggable
{
    void Log(string message) => Console.WriteLine($"[{GetType().Name}] {message}");
}

public class OrderProcessor : ILoggable { }
public class PaymentGateway : ILoggable { }

new OrderProcessor().Log("Processing order");   // uses the interface's default implementation
```

Both classes gain logging behavior by declaring the interface, without needing a shared base class — the same core idea mixins provide in languages built around them, adapted to C#‘s single-inheritance model.
