---
title: What is the difference between method overloading and method overriding?
level: junior
summary: Overloading is defining multiple methods with the same name but different parameter signatures within the same type, resolved at compile time; overriding is a derived class replacing a base class's virtual method, resolved at runtime based on the actual object type.
tags: [csharp, oop, polymorphism]
related: [csharp/what-is-polymorphism, csharp/virtual-vs-override-vs-new]
---

Despite the similar names, these solve completely different problems:

- **Overloading** happens **within one type** (or across a base/derived pair without `virtual`/ `override`): multiple methods share the same name but differ in their **parameter list** (number, type, or order of parameters). The compiler decides **at compile time** which overload to call, based on the argument types at the call site. This is compile-time (static) polymorphism.
- **Overriding** happens **across an inheritance relationship**: a base class marks a method `virtual` (or `abstract`), and a derived class provides a new implementation using `override`, with the **exact same signature**. Which implementation actually runs is decided **at runtime**, based on the object’s actual concrete type — this is runtime (dynamic) polymorphism.

A quick way to keep them straight: overloading is about **choosing between different methods with different parameters**, decided by what you pass in; overriding is about **choosing which version of the same method** (same name, same parameters) runs, decided by what type the object actually is.

## Where and how is this used in practice?

```csharp
public class Calculator
{
    // Overloading — same name "Add", different parameter signatures, resolved at COMPILE TIME.
    public int Add(int a, int b) => a + b;
    public double Add(double a, double b) => a + b;
    public int Add(int a, int b, int c) => a + b + c;
}
var calc = new Calculator();
calc.Add(1, 2);        // Compiler picks the (int, int) overload.
calc.Add(1.5, 2.5);    // Compiler picks the (double, double) overload.

public class Shape
{
    public virtual string Describe() => "A shape"; // Overridable.
}
public class Circle : Shape
{
    // Overriding — SAME name, SAME signature, resolved at RUNTIME based on actual type.
    public override string Describe() => "A circle";
}

Shape s = new Circle();
Console.WriteLine(s.Describe()); // "A circle" — runtime dispatch picks Circle's version,
                                  // even though the COMPILE-TIME type of `s` is just Shape.
```

`calc.Add(...)` is resolved the moment the code compiles — the compiler looks at the argument types and bakes in which overload gets called. `s.Describe()` is resolved only when the line actually runs, by checking what `s` really points to — that’s the fundamental difference between compile-time and runtime polymorphism these two features represent.
