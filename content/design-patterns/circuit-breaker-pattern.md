---
title: How would you implement the Circuit Breaker pattern, and what GoF patterns does it build on?
level: senior
summary: Circuit Breaker wraps a remote call behind a State machine (Closed/Open/Half-Open) presented through a Proxy-like guard, failing fast instead of letting requests pile up against a dependency that's already struggling.
tags: [design-patterns, resilience, state, proxy]
related: [design-patterns/state-vs-strategy, design-patterns/proxy-pattern]
---

Circuit Breaker is a resilience pattern (from Michael Nygard’s *Release It!*, not the original GoF catalog — the same “later, non-GoF pattern source” situation as Repository) that wraps a call to an external dependency and stops issuing new calls once that dependency appears to be failing repeatedly, instead of letting every caller keep retrying against something that’s already down — which would otherwise pile up latency and resource exhaustion on top of an existing outage.

Structurally, it composes two GoF patterns directly:

- **State** — the breaker itself is a small state machine with three states: **Closed** (calls go through normally; failures are counted), **Open** (calls fail immediately without even attempting the real call, once a failure threshold is crossed), and **Half-Open** (after a cooldown period, a limited number of calls are allowed through as a probe — success transitions back to Closed, failure transitions back to Open). Each state decides its own transition, which is exactly the State pattern’s defining trait.
- **Proxy** — the breaker sits in front of the real call behind the *same interface* the caller already expects, and decides whether to actually delegate to the real implementation or short-circuit — precisely Proxy’s “control access” role, here gating on health rather than permissions or caching.

## Where and how is this used in practice?

```csharp
public enum BreakerState { Closed, Open, HalfOpen }

public class CircuitBreaker : IPaymentGateway // Proxy: same interface as the real dependency.
{
    private readonly IPaymentGateway _inner;
    private BreakerState _state = BreakerState.Closed;
    private int _failureCount;
    private DateTime _openedAt;
    private const int FailureThreshold = 5;
    private static readonly TimeSpan CooldownPeriod = TimeSpan.FromSeconds(30);

    public CircuitBreaker(IPaymentGateway inner) => _inner = inner;

    public PaymentResult Charge(decimal amount)
    {
        if (_state == BreakerState.Open)
        {
            if (DateTime.UtcNow - _openedAt < CooldownPeriod)
                throw new CircuitOpenException(); // Fail fast — never reaches the real dependency.
            _state = BreakerState.HalfOpen; // Cooldown elapsed — allow one probe call.
        }

        try
        {
            var result = _inner.Charge(amount);
            _failureCount = 0;
            _state = BreakerState.Closed; // Probe succeeded (or normal call succeeded).
            return result;
        }
        catch
        {
            _failureCount++;
            if (_failureCount >= FailureThreshold || _state == BreakerState.HalfOpen)
            {
                _state = BreakerState.Open; // Trip the breaker — start failing fast.
                _openedAt = DateTime.UtcNow;
            }
            throw;
        }
    }
}
```

Callers depend only on `IPaymentGateway` — `CircuitBreaker` slots in transparently, exactly like any other Proxy. In production, this is rarely hand-rolled: libraries like Polly implement the same State-machine-behind-a-Proxy structure with battle-tested edge-case handling (concurrency-safe state transitions, configurable half-open probe counts) rather than the simplified version shown here.
