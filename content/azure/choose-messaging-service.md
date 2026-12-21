---
title: When do you use Service Bus, Event Grid or Event Hubs?
level: senior
summary: Service Bus for commands and business messages that must not be lost. Event Grid for lightweight notifications that something happened. Event Hubs for large streams of data that several consumers read at their own pace.
tags: [service-bus, event-grid, event-hubs]
related: [azure/queue-or-topic, architecture/sync-or-async-communication]
---

| | Service Bus | Event Grid | Event Hubs |
| --- | --- | --- | --- |
| Carries | Work to do | A notification | A stream of data |
| Typical use | Process an order | A file was uploaded | Telemetry, clicks |
| Reading | Pull, with locks | Mostly push | Pull, by position |
| After reading | Message is removed | Delivered | Stays until retention ends |
| Strengths | Sessions, transactions, dead-letter queue | Filters, reacts to Azure events | Volume, replay |

They are often combined. A file arrives in Blob Storage, Event Grid announces it, and the event goes to a Service Bus queue where workers process it with retries.

## Likely follow-up

**Why not send an Event Grid event straight to your API?** You can, but Event Grid pushes at its own rate. If your API is slow or down, you depend on its retry window. With a queue in between, consumers work at their pace and you can inspect what failed.

**Could you use Event Hubs as a queue?** It has no lock, completion or dead-letter queue per message. A message that fails blocks its partition or has to be set aside by your own code. For individual work items Service Bus is the natural choice.
