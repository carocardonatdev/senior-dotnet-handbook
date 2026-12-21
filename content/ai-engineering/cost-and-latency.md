---
title: An AI feature works well but is slow and expensive. How do you improve it?
level: senior
summary: Measure tokens and time per step first. Then send less context, use a smaller model where evaluations show it is enough, reuse what repeats and stream the answer so the wait feels shorter.
tags: [cost, latency, caching]
related: [ai-engineering/tokens-and-context, aspnet-core/caching-strategy]
---

In rough order of return for the effort:

1. **Don't call the model** when a rule or a normal query solves it.
2. **Reduce the input.** Send the five relevant passages instead of thirty, and summarise long histories.
3. **Match the model to the task.** Classifying a ticket rarely needs the largest one. Send difficult cases to a stronger model.
4. **Use prompt caching.** Many providers charge less for a repeated prefix, so put the stable part first and the variable part last.
5. **Limit the output**, which is usually more expensive per token and is generated one token at a time.
6. **Run in parallel** the calls that do not depend on each other.
7. **Use batch processing** for work that can wait, often at a lower price.

**Streaming** does not reduce the total time, but the user starts reading almost immediately.

Every change can lower quality, so check each one with your evaluation set.

## Example

```csharp
await foreach (var update in chat.GetStreamingResponseAsync(messages, options, cancellationToken))
{
    await response.WriteAsync(update.Text, cancellationToken);
    await response.Body.FlushAsync(cancellationToken);
}
```

## Likely follow-up

**How do you prevent a surprise on the invoice?** Quotas per user, a maximum of steps for agents, an alert on daily spending and a switch to turn the feature off. Record the cost per feature and per customer, so that you know which one is growing.
