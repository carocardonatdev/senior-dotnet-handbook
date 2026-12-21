---
title: How would you design a caching layer using Proxy and Decorator together?
level: senior
summary: A caching layer is structurally a Proxy (it gates access and can serve a result without ever calling the real implementation) but is often composed like a Decorator, stacked with other cross-cutting concerns (logging, retries) around the same interface.
tags: [design-patterns, caching, proxy, decorator]
related: [design-patterns/proxy-pattern, design-patterns/decorator-vs-proxy-vs-adapter]
---

A cache in front of a service is a textbook Proxy: it implements the same interface as the real service, and it can short-circuit the call entirely (returning a cached value without ever reaching the real implementation) — controlling *whether* the underlying call happens at all, which is exactly Proxy’s role. In practice, though, caching is almost never the only cross-cutting concern wrapped around a service — logging, retries, and metrics usually need to be layered too — and that’s where Decorator’s stacking discipline becomes the organizing principle: each concern gets its own thin wrapper implementing the shared interface, composed in a deliberate order.

Design considerations that matter at senior scope, beyond “wrap it in a dictionary”:

- **Cache invalidation is the real design problem, not caching itself.** Decide up front: time-based expiry, explicit invalidation on write, or a hybrid — and where in the stack that invalidation gets triggered from (a paired write-through call, or a separate publisher).
- **Ordering matters when stacking multiple wrappers.** A caching wrapper usually goes *outside* a logging wrapper (so cache hits also get logged) but the caching wrapper itself should sit *outside* a retry wrapper (retries should only run for actual cache misses hitting the real service, not be triggered redundantly by the cache check).
- **Cache the failure mode deliberately, not accidentally.** Decide explicitly whether a failed underlying call should be cached (to avoid hammering a failing dependency) or never cached (so the next call retries immediately) — this is easy to get backwards by accident.
- **Thread-safety of the cache store itself** — `ConcurrentDictionary` or a proper distributed cache client, not a plain `Dictionary`, once this sits behind concurrent requests.

## Where and how is this used in practice?

```csharp
public interface IProductCatalog { Product GetById(int id); }

// Layer 1 (innermost): the real implementation.
public class SqlProductCatalog : IProductCatalog
{
    public Product GetById(int id) => /* database call */ new Product(id);
}

// Layer 2: caching Proxy — decides WHETHER to call the inner layer at all.
public class CachingProductCatalog : IProductCatalog
{
    private readonly IProductCatalog _inner;
    private readonly IMemoryCache _cache;
    public CachingProductCatalog(IProductCatalog inner, IMemoryCache cache) { _inner = inner; _cache = cache; }

    public Product GetById(int id) =>
        _cache.GetOrCreate($"product:{id}", entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(10);
            return _inner.GetById(id); // Only reached on a cache miss.
        });
}

// Layer 3 (outermost): a Decorator adding a cross-cutting concern ON TOP of caching.
public class LoggingProductCatalog : IProductCatalog
{
    private readonly IProductCatalog _inner;
    public LoggingProductCatalog(IProductCatalog inner) => _inner = inner;
    public Product GetById(int id)
    {
        Console.WriteLine($"Fetching product {id}");
        return _inner.GetById(id); // Logs BOTH cache hits and misses, since it wraps the cache.
    }
}

IProductCatalog catalog =
    new LoggingProductCatalog(new CachingProductCatalog(new SqlProductCatalog(), cache));
```

Every layer implements `IProductCatalog` — callers never know how many wrappers deep they’re calling, and each concern (caching, logging) can be added, removed, or reordered independently without touching `SqlProductCatalog` or any of the other layers.
