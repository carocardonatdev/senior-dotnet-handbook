---
title: Design a service that sends notifications by email, SMS and push.
level: senior
summary: Other services publish what happened, and this one decides who receives it, through which channel and when. Separate the channels with their own queues, so one slow provider does not stop the rest.
tags: [messaging, idempotency, prioritisation]
related: [azure/choose-messaging-service, architecture/outbox-pattern]
---

**Requirements to clarify:** volume, which messages are urgent, user preferences, whether a duplicate is serious.

**Flow**

1. A service publishes a request with an identifier, a user, a type and the data.
2. The notification service checks preferences and quiet hours, and applies the template in the user's language.
3. It puts one message in the queue of each channel.
4. The workers of each channel call the provider, with retries and rate limits.
5. The provider reports the result through a webhook, and it is stored.

**Decisions that matter**

- **Priority.** A login code cannot wait behind a campaign of one million emails. Use separate queues for urgent and bulk messages.
- **Duplicates.** Store the request identifier and channel with a unique constraint. If a worker stops after sending and before confirming, there may still be a duplicate, so pass an idempotency key if the provider accepts one.
- **Expiry.** A code that arrives an hour late is useless. Give each type a maximum age and discard it after that.

## Example

```text
services -> topic -> notification service -> urgent-email -> workers -> provider A / B
                                          -> bulk-email   -> workers
                                          -> sms          -> workers
                                          -> push         -> workers
```

## Likely follow-up

**The email provider is down. What happens?** The queue keeps the messages, and the circuit breaker stops the calls. For urgent messages, switch to a second provider or another channel. The other channels do not notice.

**A customer says they did not receive the email. How do you know?** Because each notification has a history: requested, sent, delivered or rejected, with the reason. Without it, support cannot answer.
