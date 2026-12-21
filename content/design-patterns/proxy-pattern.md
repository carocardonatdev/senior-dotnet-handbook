---
title: What is the Proxy pattern?
level: mid
summary: Proxy provides a stand-in object that implements the same interface as a real subject and controls access to it — for lazy loading, permission checks, caching, or remote calls — without the client knowing a proxy is involved.
tags: [design-patterns, structural, proxy]
related: [design-patterns/decorator-vs-proxy-vs-adapter, design-patterns/adapter-pattern]
---

Proxy is a **structural pattern** where an object (the proxy) implements the **same interface** as another object (the real subject) and stands in for it, controlling access to it. The client depends only on the shared interface and typically has no idea whether it’s talking to the real object or a proxy — the proxy decides when, whether, and how to actually delegate the call.

Common proxy variants, distinguished by *what kind of access control* they add:

- **Virtual proxy** — defers creating an expensive real object until it’s actually needed (lazy loading). E.g. a proxy for a large image that only loads the bytes from disk on the first `Render()` call.
- **Protection proxy** — checks permissions before delegating, rejecting unauthorized calls without the real subject needing any authorization logic itself.
- **Remote proxy** — represents an object that actually lives in a different process or machine, hiding network calls behind a normal-looking local method call.
- **Caching proxy** — returns a cached result for repeated calls instead of re-delegating to the real (possibly expensive) subject every time.

## Where and how is this used in practice?

```csharp
public interface IReportService
{
    string GenerateReport(int reportId);
}

public class RealReportService : IReportService
{
    public string GenerateReport(int reportId) => /* expensive DB + computation */ "report data";
}

// Virtual + caching proxy: same interface, defers/reuses expensive work transparently.
public class CachedReportServiceProxy : IReportService
{
    private readonly IReportService _real;
    private readonly Dictionary<int, string> _cache = new();

    public CachedReportServiceProxy(IReportService real) => _real = real;

    public string GenerateReport(int reportId)
    {
        if (!_cache.TryGetValue(reportId, out var report))
        {
            report = _real.GenerateReport(reportId); // Delegates only when necessary.
            _cache[reportId] = report;
        }
        return report;
    }
}

// The caller only ever sees IReportService — it has no idea caching is happening.
IReportService service = new CachedReportServiceProxy(new RealReportService());
```

This is precisely how Entity Framework’s **lazy-loading proxies** work: EF generates a runtime proxy subclass of your entity that implements the same shape, and only issues a database query to load a navigation property the first time it’s actually accessed — the calling code just reads a property, unaware a proxy intercepted that access.
