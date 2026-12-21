---
title: What is the Template Method pattern?
level: junior
summary: Template Method defines the fixed skeleton of an algorithm in a base class, deferring specific steps to subclasses — the overall sequence can't change, but individual steps can be customized.
tags: [design-patterns, behavioral, template-method]
related: [design-patterns/strategy-pattern, design-patterns/iterator-pattern]
---

Template Method is a **behavioral pattern** where a base class defines the overall skeleton of an algorithm — the fixed sequence of steps — as a non-overridable method, while individual steps are implemented as `abstract` or `virtual` methods that subclasses override to fill in the specifics. The subclass customizes *what happens at each step*; it cannot change *the order the steps run in*, which is exactly the point — it guarantees the algorithm’s structure stays consistent across every variant.

This differs from Strategy in an important way: Strategy swaps out an **entire algorithm** as one interchangeable unit via composition; Template Method fixes the algorithm’s **overall shape** in a base class and lets subclasses vary only specific steps, via inheritance.

## Where and how is this used in practice?

```csharp
public abstract class ReportGenerator
{
    // The template method: fixed sequence, sealed so subclasses can't reorder the steps.
    public sealed void Generate()
    {
        var data = FetchData();
        var formatted = FormatData(data);
        Save(formatted);
    }

    protected abstract IEnumerable<Record> FetchData();
    protected abstract string FormatData(IEnumerable<Record> data);

    // A step with a sensible default — subclasses may override it, but don't have to.
    protected virtual void Save(string content) => File.WriteAllText("report.txt", content);
}

public class CsvReportGenerator : ReportGenerator
{
    protected override IEnumerable<Record> FetchData() => Database.GetAllRecords();
    protected override string FormatData(IEnumerable<Record> data) => ToCsv(data);
    private string ToCsv(IEnumerable<Record> data) => string.Join("\n", data);
}
```

Every subclass of `ReportGenerator` follows the exact same fetch-format-save sequence — a subclass literally cannot skip fetching data before formatting it, because `Generate()` is `sealed`. This is the same mechanism behind ASP.NET’s controller action filters and the .NET `Stream` base class, where the base type enforces a fixed lifecycle and derived types customize specific hooks within it.
