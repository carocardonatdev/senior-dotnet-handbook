---
title: What is a "code smell," and how does it relate to SOLID?
level: junior
summary: A code smell is a surface symptom that something may be structurally wrong; SOLID principles give names to the specific design problems many common smells point to.
tags: [solid, code-smells, refactoring]
related: [solid/what-is-solid, solid/identifying-ocp-violations]
---

A **code smell** is a surface-level indicator in the source code that suggests a deeper design problem might exist — not a bug (the code still works), but a sign that maintaining or extending it will likely be harder than it should be. The term comes from Kent Beck and Martin Fowler’s refactoring work.

SOLID and code smells connect directly: many well-known smells are just symptoms of a specific SOLID principle being violated, and knowing SOLID gives you the vocabulary to name *which* underlying problem a smell is pointing to — which in turn tells you what kind of refactoring will actually fix it.

| Smell | Usually points to |
| --- | --- |
| A class with many unrelated methods, or “does everything” | SRP violation |
| A `switch`/`if` chain over a type, repeated in several places | OCP violation |
| A subclass overriding a method to throw `NotImplementedException` | LSP violation |
| An interface with methods most implementers stub out or ignore | ISP violation |
| A class directly `new`-ing up a concrete database/HTTP client | DIP violation |

## Where and how is this used in practice?

```csharp
public class ReportGenerator
{
    public string Generate(string type)
    {
        if (type == "pdf") { /* ... */ }
        else if (type == "csv") { /* ... */ }
        else if (type == "html") { /* ... */ }
        else throw new NotSupportedException();
        return "";
    }
}
```

Spotting the growing `if/else if` chain (the smell) and naming it as an OCP violation (the diagnosis) points directly at the fix: introduce an `IReportFormatter` interface with `PdfFormatter`, `CsvFormatter`, `HtmlFormatter` implementations, so a new format is added as a new class instead of another `else if` branch. The smell tells you *something’s* wrong; SOLID tells you *what* and *how to fix it*.
