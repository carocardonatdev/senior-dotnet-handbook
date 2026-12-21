---
title: How do you choose between Decorator, Proxy, and Adapter — they seem similar?
level: mid
summary: All three wrap one object behind a shared interface, but the intent differs: Adapter changes an incompatible interface to match, Decorator adds behavior while stacking freely, Proxy controls access while usually staying single-layer.
tags: [design-patterns, structural, adapter, decorator, proxy]
related: [design-patterns/adapter-pattern, design-patterns/decorator-pattern, design-patterns/proxy-pattern]
---

Adapter, Decorator, and Proxy all share the same structural skeleton — a wrapper object holding a reference to a wrapped object, exposing an interface the caller depends on. The way to distinguish them isn’t the code shape, which is nearly identical across all three, but the **intent behind the wrapping**:

- **Adapter — fixes a mismatched interface.** The wrapped object’s interface doesn’t match what the caller expects; the adapter’s job is purely **translation**. The wrapped type usually wasn’t designed to work with the caller at all (often third-party code).
- **Decorator — adds behavior, same interface, meant to stack.** The wrapped object already has the interface the caller expects; the decorator adds something extra (logging, caching, validation) around it, and multiple decorators are expected to be **layered** in combination.
- **Proxy — controls access, same interface, usually one layer.** The wrapped object already has the interface the caller expects; the proxy’s job is to **gate** access to it (lazy-load it, check permissions, add caching, redirect to a remote instance) — not to add new functionality on top, and proxies aren’t typically stacked the way decorators are.

A useful diagnostic question: *“does the interface change?”* → Adapter. *“Same interface, and am I composing several of these together to layer up behavior?”* → Decorator. *“Same interface, and am I gating/redirecting a single access point?”* → Proxy.

## Where and how is this used in practice?

```csharp
// Adapter — LegacyPaymentSdk doesn't implement IPaymentGateway at all. Interface CHANGES.
public class LegacyPaymentAdapter : IPaymentGateway { /* translates calls */ }

// Decorator — CachedDataReader already IS an IDataReader; adds a concern, MEANT to stack.
IDataReader reader = new CachedDataReader(new EncryptedDataReader(new FileDataReader()));

// Proxy — CachedReportServiceProxy already IS an IReportService; gates access, single layer.
IReportService service = new CachedReportServiceProxy(new RealReportService());
```

In real codebases the boundary can blur — a caching wrapper is sometimes called a “decorator” and sometimes a “caching proxy” depending on the author, and that’s fine; the GoF names are a vocabulary for communicating *intent* clearly, not a strict taxonomy to litigate. What matters in review is naming the actual reason the wrapper exists (translate? add behavior, stackable? gate access?), since that’s what tells the next reader what to expect if they add a second layer.
