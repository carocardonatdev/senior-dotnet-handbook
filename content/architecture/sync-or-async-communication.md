---
title: When should services call each other directly, and when should they use messages?
level: mid
summary: Call directly when the user needs the answer to continue. Use messages when the work can happen later, so that one service being down does not stop the other.
tags: [microservices, messaging, coupling]
related: [architecture/outbox-pattern, azure/choose-messaging-service]
---

With a chain of synchronous calls, availability multiplies. Five services that are each up 99.9% of the time give about 99.5% together, and their latencies add up.

| | Direct call | Message |
| --- | --- | --- |
| The other service must be up | Yes | No |
| Answer | Immediate | Later, if at all |
| Consistency | Easier to reason about | Eventual |
| Failures | Visible to the caller | Retries and dead-letter queue |

A sentence often settles it. "Show the price" needs an answer. "Send the confirmation" is a consequence that can wait.

## Likely follow-up

**What do you show the user if the process is asynchronous?** Accept the request with `202` and a way to check its status, or notify them when it finishes. The interface has to say "we received your order" and not "your order is confirmed" until it is true.

**How do you avoid calling another service to read its data?** Keep a local copy of what you need, updated from its events. You gain autonomy and accept that the copy may be a little behind.
