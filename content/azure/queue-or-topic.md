---
title: What is the difference between a queue and a topic in Azure Service Bus?
level: junior
summary: A queue delivers each message to one consumer. A topic delivers a copy to every subscription, so several systems can react to the same event.
tags: [service-bus, messaging, pub-sub]
related: [azure/choose-messaging-service, azure/service-bus-ordering]
---

- **Queue:** work to be done once. If five workers read from it, they share the messages.
- **Topic with subscriptions:** something that happened and interests several parties. Each subscription behaves like its own queue, with its own retries and dead-letter queue.

Subscriptions can have filters, so a consumer receives only what it needs.

## Example

```csharp
await using var sender = client.CreateSender("order-events");

await sender.SendMessageAsync(new ServiceBusMessage(BinaryData.FromObjectAsJson(orderPlaced))
{
    MessageId = orderPlaced.OrderId.ToString(),
    Subject = "OrderPlaced",
    ApplicationProperties = { ["country"] = "CO" } // available to subscription filters
});
```

## Likely follow-up

**You publish to a topic with no matching subscription. Where does the message go?** Nowhere. It is accepted and discarded, without an error for the sender. That is a common surprise when a filter is wrong or a subscription has not been created yet.
