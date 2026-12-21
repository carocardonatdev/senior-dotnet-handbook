---
title: What are the four pillars of Object-Oriented Programming?
level: junior
summary: Encapsulation (bundling data with the behavior that guards it), abstraction (exposing what matters, hiding how), inheritance (reusing and specializing behavior across a hierarchy), and polymorphism (one interface, many concrete behaviors).
tags: [csharp, oop, fundamentals]
related: [csharp/what-is-encapsulation, csharp/what-is-abstraction, csharp/what-is-inheritance, csharp/what-is-polymorphism]
---

Object-oriented programming is usually summarized by four foundational ideas:

- **Encapsulation** — bundling an object’s data together with the methods that operate on it, and restricting direct access to that data from outside (via access modifiers), so the object controls how its own state can be changed rather than exposing raw fields for anyone to mutate directly.
- **Abstraction** — exposing only what a consumer needs to know to use something (a method name, its parameters, what it returns) while hiding the details of how it’s actually implemented underneath — letting callers depend on *what* something does without being coupled to *how*.
- **Inheritance** — letting one class (`Manager`) reuse and extend the members of another (`Employee`), building a hierarchy of increasingly specialized types without duplicating the shared behavior and state in every derived class.
- **Polymorphism** — the ability to call the same method name on different concrete types and have each one respond according to its own specific behavior, letting calling code work against a common interface or base type without needing to know exactly which concrete type it’s dealing with.

These four aren’t independent — they compose. Inheritance is one mechanism for achieving polymorphism; encapsulation and abstraction both aim at controlling what’s exposed versus hidden, just at slightly different granularities (a member’s accessibility vs. a type’s overall public surface).

## Where and how is this used in practice?

```csharp
public abstract class Employee
{
    private decimal _baseSalary;                        // Encapsulation — no direct outside access.
    public Employee(decimal baseSalary) => _baseSalary = baseSalary;

    public abstract decimal CalculatePay();               // Abstraction — callers only need this signature.
}

public class Manager : Employee                           // Inheritance — reuses Employee's structure.
{
    private readonly decimal _bonus;
    public Manager(decimal baseSalary, decimal bonus) : base(baseSalary) => _bonus = bonus;
    public override decimal CalculatePay() => 5000 + _bonus; // Own specific behavior.
}

public class Developer : Employee
{
    public Developer(decimal baseSalary) : base(baseSalary) { }
    public override decimal CalculatePay() => 4500;
}

// Polymorphism — same call, different behavior per actual concrete type.
List<Employee> staff = new() { new Manager(0, 1000), new Developer(0) };
foreach (var employee in staff)
    Console.WriteLine(employee.CalculatePay()); // Calls the CORRECT override for each one.
```

`staff.foreach` never checks whether it’s holding a `Manager` or a `Developer` — it just calls `CalculatePay()` polymorphically, on objects encapsulating their own salary details, built from an abstract base that defines the shared shape, through an inheritance hierarchy — all four pillars working together in about fifteen lines.
