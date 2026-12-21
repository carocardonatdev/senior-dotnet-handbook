---
title: What is the Diamond Problem in inheritance, and how is it resolved?
level: mid
summary: The ambiguity that arises when a type inherits the same member from two different paths through a multiple-inheritance hierarchy.
tags: [inheritance, language-design]
related: [oop/deep-inheritance-maintainability, oop/when-not-to-use-inheritance]
---

The Diamond Problem occurs in languages that support multiple inheritance of implementation: if class `D` inherits from both `B` and `C`, and both `B` and `C` inherit from a common base `A` (and override the same member), it’s ambiguous which version of that member `D` should get — the inheritance graph forms a diamond shape (`A` at the top, `B`/`C` in the middle, `D` at the bottom).

```plaintext
      A
     / \
    B   C
     \ /
      D
```

C# and Java sidestep this entirely by disallowing multiple inheritance of *classes* — a class can only extend one base class. They still allow implementing multiple *interfaces*, but since (traditionally) interfaces carried no implementation, there was nothing to be ambiguous about. C#8+ default interface methods reintroduce a version of the problem, resolved by requiring the implementing class to explicitly override the member if two interfaces provide conflicting defaults.

```csharp
public interface IA { void Greet() => Console.WriteLine("A"); }
public interface IB { void Greet() => Console.WriteLine("B"); }

public class C : IA, IB
{
    // must resolve the ambiguity explicitly:
    void IA.Greet() => Console.WriteLine("A via C");
    void IB.Greet() => Console.WriteLine("B via C");
}
```

## Where and how is this used in practice?

Languages that do allow multiple implementation inheritance (like C++) require explicit disambiguation syntax to specify which base’s member to use, and it’s widely considered one of the strongest arguments for why C# and Java restrict inheritance to a single base class:

```cpp
class D : public B, public C {
    void foo() { B::method(); }   // must explicitly pick a path
};
```

In practice, the Diamond Problem is one of the main reasons the OOP community shifted toward “favor composition over inheritance” and toward capability-based interfaces rather than deep, multi-branch inheritance hierarchies — composition never has this ambiguity, since collaborators are held as fields, not merged into a single inheritance graph.
