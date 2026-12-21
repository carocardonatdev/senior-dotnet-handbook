---
title: How do you test code that depends on the current time?
level: mid
summary: Do not call DateTime.UtcNow directly. Receive a TimeProvider, use the system one in production and a fake one in tests, where you decide what time it is.
tags: [unit-tests, timeprovider, determinism]
related: [testing/flaky-tests]
---

A test that uses the real clock fails at midnight, at the end of the month or in another time zone, and testing "after 30 days" is impossible without waiting.

`TimeProvider` is part of .NET since version 8. It covers the current time, timers and delays, and `FakeTimeProvider` from the package `Microsoft.Extensions.TimeProvider.Testing` lets you move the clock forward.

## Example

```csharp
public sealed class Trial(DateTimeOffset startedAt, TimeProvider time)
{
    public bool HasExpired => time.GetUtcNow() >= startedAt.AddDays(30);
}

[Fact]
public void A_trial_expires_after_30_days()
{
    var time = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
    var trial = new Trial(time.GetUtcNow(), time);

    time.Advance(TimeSpan.FromDays(29));
    Assert.False(trial.HasExpired);

    time.Advance(TimeSpan.FromDays(1));
    Assert.True(trial.HasExpired);
}
```

## Likely follow-up

**Which other dependencies deserve the same treatment?** Everything the test does not control: random numbers, generated identifiers, the culture and time zone of the machine, and the network.
