---
title: How do you handle testing code that heavily uses the Decorator or Chain of Responsibility pattern?
level: senior
summary: Test each layer/handler in isolation against a fake of the next link, rather than only testing the fully-assembled stack end-to-end — isolated tests pinpoint exactly which layer broke, and stay fast and independent of the others.
tags: [design-patterns, testing, decorator, chain-of-responsibility]
related: [design-patterns/decorator-pattern, design-patterns/chain-of-responsibility-pattern]
---

Both patterns share a testing risk: because every layer/handler implements the same interface and delegates to “the next one,” it’s tempting to only write end-to-end tests against the fully assembled stack. That works, but it has two costs — a failure in layer 3 of 5 only shows up as “the whole stack produced the wrong output,” with no direct signal about which layer is at fault, and the test suite grows slow and brittle as more layers are added, since every test exercises every layer every time.

The more effective approach tests at **two levels**, deliberately:

- **Unit test each layer/handler in isolation**, injecting a **test double for the next link** (a mock, stub, or simple fake implementing the shared interface) instead of a real neighboring layer. This verifies exactly what that one layer is responsible for: does it call the next link under the right conditions? Does it correctly transform input/output? Does it correctly decide *not* to call the next link when it shouldn’t (a cache hit, a handler that fully resolves the request)?
- **A smaller number of integration/end-to-end tests against the fully composed stack**, to catch ordering bugs and interaction effects that only appear when real layers are wired together (e.g., “does the caching layer actually sit outside the retry layer, per the intended composition order?”).

This mirrors how the pattern’s own decoupling should be exploited: since each layer only depends on the shared interface, it can be tested against a fake of that interface without needing the rest of the real stack running at all.

## Where and how is this used in practice?

```csharp
// Testing ONE Decorator layer in isolation, against a fake "next" implementation.
public class FakeProductCatalog : IProductCatalog
{
    public int CallCount;
    public Product GetById(int id) { CallCount++; return new Product(id); }
}

[Fact]
public void CachingProductCatalog_ReturnsFromCacheOnSecondCall()
{
    var fake = new FakeProductCatalog();
    var cache = new MemoryCache(new MemoryCacheOptions());
    var sut = new CachingProductCatalog(fake, cache);

    sut.GetById(1);
    sut.GetById(1); // Second call should hit the cache, not the fake.

    Assert.Equal(1, fake.CallCount); // Verifies CachingProductCatalog's ONE responsibility.
}

// Testing ONE Chain of Responsibility handler in isolation, against a fake "next" handler.
[Fact]
public void TierOneSupport_ForwardsHighSeverityToNextHandler()
{
    var nextHandlerCalled = false;
    var fakeNext = new FakeHandler(() => nextHandlerCalled = true);
    var tierOne = new TierOneSupport();
    tierOne.SetNext(fakeNext);

    tierOne.Handle(new SupportTicket(Severity.High));

    Assert.True(nextHandlerCalled); // Verifies TierOneSupport's forwarding decision, nothing else.
}
```

Each test above pins down exactly one layer’s contract — if `CachingProductCatalog` breaks its caching logic, only its own test fails, not five other tests belonging to unrelated layers, which is the practical payoff of testing at the layer boundary instead of only at the fully assembled stack.
