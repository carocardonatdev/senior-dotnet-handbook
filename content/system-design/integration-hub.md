---
title: Design a platform that connects your system with 20 external providers.
level: senior
summary: Give each provider an adapter that translates to your own model, receive webhooks by storing them and answering immediately, and assume that every provider will be slow, fail, repeat and change without warning.
tags: [integrations, webhooks, reliability]
related: [aspnet-core/idempotent-post, architecture/bounded-contexts]
---

**Requirements to clarify:** direction of the data, volume, how quickly it must be synchronised, who owns each piece of data.

**Receiving**

1. Verify the signature of the webhook over the **raw** body.
2. Store it as it arrived and answer `200` in milliseconds. Many providers cancel and retry after a few seconds.
3. Process it from a queue. The event identifier, with a unique constraint, discards repetitions.

**Sending**

- One queue and one rate limit **per provider**, so a slow one does not affect the other 19.
- Timeouts, retries with backoff and a circuit breaker.
- An idempotency key on anything that creates or charges.

**Translating**

- Each adapter converts to your model at the edge. The names and codes of the provider do not enter your domain.

**Reconciling**

- A webhook may never arrive. A daily job compares both sides and corrects the differences. It is the part people forget most often, and it is what makes the data trustworthy.

## Example

```csharp
public interface IOrderProvider
{
    string Name { get; }
    bool IsAuthentic(HttpRequest request, ReadOnlySpan<byte> rawBody);
    IReadOnlyList<OrderChange> Translate(ReadOnlySpan<byte> rawBody);
    IAsyncEnumerable<OrderChange> GetChangesSinceAsync(DateTimeOffset since, CancellationToken cancellationToken);
}
```

The last method is the one used for reconciliation.

## Likely follow-up

**Two events arrive in the wrong order. What do you do?** Do not trust the order of arrival. Compare the version or date in the event with what you have stored and ignore the old one. If the event has neither, use it only as a signal and ask the provider for the current state.

**A provider changes a field and breaks yours. How do you find out?** Validate the format on arrival, set aside what does not match, and raise an alert by provider. Since you keep the original, you can process it again once the adapter is fixed.
