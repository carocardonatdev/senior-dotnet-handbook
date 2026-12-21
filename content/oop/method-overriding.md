---
title: What is method overriding?
level: junior
summary: Redefining a base class's virtual method in a derived class, resolved at runtime based on the object's actual type.
tags: [polymorphism, inheritance, oop-fundamentals]
related: [oop/method-overloading, oop/what-is-polymorphism]
---

Method overriding lets a derived class provide its own implementation of a method already defined in its base class, as long as the base method is marked `virtual` (or the class member is `abstract`) and the derived one uses `override`. Unlike overloading, the method signature stays identical — what changes is the *implementation*, and which one runs is decided at **runtime** based on the object’s actual type, not its declared type.

```csharp
public class Employee
{
    public virtual decimal CalculateBonus() => 500m;
}

public class SalesEmployee : Employee
{
    public override decimal CalculateBonus() => 1000m;
}

Employee e = new SalesEmployee();
Console.WriteLine(e.CalculateBonus());   // 1000 — the override runs, even though e is typed as Employee
```

This runtime dispatch is exactly what enables polymorphism: code written against the base type automatically gets the correct, specialized behavior for whatever concrete subclass it’s actually handed.

## Where and how is this used in practice?

Overriding is the mechanism behind template-method-style designs, where a base class defines a fixed algorithm skeleton and subclasses customize specific steps:

```csharp
public abstract class ReportGenerator
{
    public string Generate()
    {
        var data = FetchData();
        return FormatReport(data);   // customized per subclass
    }

    protected abstract string FetchData();
    protected virtual string FormatReport(string data) => data;
}

public class PdfReportGenerator : ReportGenerator
{
    protected override string FetchData() => "raw data";
    protected override string FormatReport(string data) => $"[PDF] {data}";
}
```

`Generate()` never changes; each subclass only overrides the steps it needs to customize, and the correct implementation is picked automatically at runtime.
