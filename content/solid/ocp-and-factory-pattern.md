---
title: How does OCP relate to the Factory/Abstract Factory pattern?
level: mid
summary: Factories isolate object-creation decisions behind their own extension point, so adding a new creatable type doesn't require editing the code that consumes the created objects.
tags: [solid, ocp, design-patterns]
related: [solid/open-closed-principle, solid/strategy-pattern-and-ocp]
---

The Factory Method and Abstract Factory patterns apply OCP specifically to **object creation**. Without them, code that needs to create one of several related types typically ends up with a `switch`/`if` chain choosing which concrete class to `new` up — every new type means editing that creation logic, an OCP violation.

A factory hides that decision behind its own extension point: consuming code asks the factory for an object (via an interface) without knowing or caring which concrete type gets created. Adding a new creatable type means adding a new factory implementation (or a new branch registered with the factory), not modifying the code that consumes what the factory produces.

## Where and how is this used in practice?

```csharp
public interface IDocumentExporter { byte[] Export(Document doc); }
public class PdfExporter : IDocumentExporter { public byte[] Export(Document doc) => []; }
public class CsvExporter : IDocumentExporter { public byte[] Export(Document doc) => []; }

public interface IDocumentExporterFactory
{
    IDocumentExporter Create(string format);
}

public class DocumentExporterFactory : IDocumentExporterFactory
{
    private readonly Dictionary<string, Func<IDocumentExporter>> _exporters = new()
    {
        ["pdf"] = () => new PdfExporter(),
        ["csv"] = () => new CsvExporter(),
    };

    public IDocumentExporter Create(string format) => _exporters[format]();
}

// Consumer never branches on format — it's closed for modification.
public class ReportController
{
    private readonly IDocumentExporterFactory _factory;
    public ReportController(IDocumentExporterFactory factory) => _factory = factory;
    public byte[] Export(Document doc, string format) => _factory.Create(format).Export(doc);
}
```

Adding an `XlsxExporter` means registering one new dictionary entry in the factory — `ReportController` is never touched. The factory itself still has one line to add per new format, but that edit is isolated to a single, well-known registration point instead of being scattered across every place that used to branch on format.
