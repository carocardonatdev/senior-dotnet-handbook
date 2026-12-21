---
title: How would you design a plugin system respecting OCP and DIP simultaneously?
level: senior
summary: The host defines a plugin abstraction it owns (DIP), plugins implement it and are discovered/loaded at runtime (OCP) — the host never recompiles when a new plugin appears.
tags: [solid, ocp, dip, plugin-architecture]
related: [solid/open-closed-principle, solid/dependency-inversion-principle]
---

A plugin system is where OCP and DIP become the same design decision: the **host application** defines a plugin interface it owns (DIP — the abstraction belongs to the high-level module, not to any individual plugin), and new functionality is added purely by writing new implementations of that interface (OCP — the host is closed for modification, open for extension via plugins), which are discovered and loaded without the host ever being recompiled.

Key design elements:

- **A narrow, stable plugin contract** — the interface plugins implement must be designed conservatively, since every future plugin depends on it (ISP matters here too: don’t force plugins to implement capabilities most of them won’t use).
- **A discovery/loading mechanism** — reflection over an assembly folder, a DI container’s assembly scanning, or an explicit manifest — that finds and instantiates plugin implementations at startup, decoupled from any specific plugin’s existence at compile time.
- **A stable extension point in the host**, where discovered plugins are registered and invoked through the interface only — the host code that invokes plugins never references a concrete plugin type.

## Where and how is this used in practice?

```csharp
// Host-owned abstraction (DIP) — plugins depend on this; the host never depends on plugins.
public interface IReportExporter
{
    string Format { get; }
    byte[] Export(Report report);
}

// A plugin, potentially shipped in a separate assembly/NuGet package entirely.
public class ExcelReportExporter : IReportExporter
{
    public string Format => "xlsx";
    public byte[] Export(Report report) { /* ... */ return []; }
}

// Host discovers plugins via reflection — new plugin assemblies extend the system
// without a single line of the host being edited (OCP).
public class PluginHost
{
    private readonly List<IReportExporter> _exporters;

    public PluginHost(string pluginFolder)
    {
        _exporters = Directory.GetFiles(pluginFolder, "*.dll")
            .SelectMany(f => Assembly.LoadFrom(f).GetTypes())
            .Where(t => typeof(IReportExporter).IsAssignableFrom(t) && !t.IsAbstract)
            .Select(t => (IReportExporter)Activator.CreateInstance(t)!)
            .ToList();
    }

    public byte[] Export(Report report, string format) =>
        _exporters.First(e => e.Format == format).Export(report);
}
```

Dropping a new `WordReportExporter.dll` into the plugin folder makes it available immediately — `PluginHost` was never recompiled or edited. This is the same pattern behind IDE extension systems, CMS plugin marketplaces, and payment gateway SDKs: OCP provides the “closed core, open extension” shape, and DIP is what makes the extension point an abstraction the host owns rather than a concrete dependency on any specific plugin.
