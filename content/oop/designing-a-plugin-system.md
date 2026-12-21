---
title: How would you design a plugin system using pure OOP?
level: senior
summary: Define a stable extension point interface, discover implementations at runtime, and load them without the host ever knowing concrete types.
tags: [polymorphism, interfaces, architecture]
related: [oop/open-closed-principle, oop/what-is-an-interface]
---

A plugin system is a direct, large-scale application of polymorphism and the Open/Closed Principle: the host application defines a stable extension-point interface, and plugins are concrete implementations discovered and loaded at runtime — new functionality is added by writing a new plugin, never by modifying the host.

```csharp
public interface IReportExporter
{
    string FormatName { get; }
    Task ExportAsync(Report report, Stream output);
}

public class PdfExporter : IReportExporter
{
    public string FormatName => "PDF";
    public Task ExportAsync(Report report, Stream output) => /* ... */ Task.CompletedTask;
}
```

The host only ever depends on `IReportExporter` — it never references `PdfExporter` or any other concrete plugin type by name, which is what allows new exporters to be added without recompiling or redeploying the host.

## Where and how is this used in practice?

The remaining design problem is **discovery**: how the host finds and instantiates plugin implementations without hardcoding them. Common approaches are reflection-based assembly scanning or a dedicated plugin manifest/registration mechanism:

```csharp
public class ExporterRegistry
{
    private readonly Dictionary<string, IReportExporter> _exporters;

    public ExporterRegistry(IEnumerable<IReportExporter> exporters)
        => _exporters = exporters.ToDictionary(e => e.FormatName);

    public IReportExporter Get(string format) => _exporters[format];
}

// composition root: scan loaded assemblies for IReportExporter implementations
var exporterTypes = AppDomain.CurrentDomain.GetAssemblies()
    .SelectMany(a => a.GetTypes())
    .Where(t => typeof(IReportExporter).IsAssignableFrom(t) && !t.IsInterface);
```

Real plugin architectures (Visual Studio extensions, ASP.NET Core middleware, MEF-based systems) follow this same shape: a stable interface (the contract every plugin implements), a discovery mechanism (scanning, manifest files, or explicit registration), and a host that only ever programs against the interface — the concrete plugin types are invisible to it by design.
