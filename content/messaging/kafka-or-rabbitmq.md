---
title: Would you choose Kafka or RabbitMQ?
level: senior
summary: RabbitMQ to distribute work, with flexible routing and confirmation of each message. Kafka for a stream of events that several systems read, with high volume and the possibility of reading it again.
tags: [kafka, rabbitmq, messaging, trade-offs]
related: [messaging/kafka-partitions-and-groups, messaging/rabbitmq-exchanges-and-acks, azure/choose-messaging-service]
---

| | RabbitMQ | Kafka |
| --- | --- | --- |
| Model | Queue: the message is removed when confirmed | Log: it remains until retention ends |
| Who has the intelligence | The broker routes and delivers | The consumer controls its position |
| Scaling consumers | Add as many as you want | Limited by the partitions |
| Order | By queue, with one consumer | By partition |
| Reading again | Not with normal queues | Yes, it is its strength |
| A message that fails | Dead-letter exchange included | You build it |
| Equivalent in Azure | Service Bus | Event Hubs, which accepts Kafka clients |

**Ask what the message represents.** "Generate this invoice" is work: someone does it once and it is over. "An order was created" is a fact: today three systems are interested in it, and next year a fourth will want the history.

## Example

An online store sends emails and generates PDFs through RabbitMQ: independent tasks, of varying length, with individual retries. It publishes orders and clicks to Kafka, where billing, recommendations and the data warehouse read them at their own pace.

## Likely follow-up

**Does RabbitMQ not have streams too?** Yes. It includes streams that can be read again, and Kafka has added share groups that behave like a queue. The boundary is less clear, but each is still strongest in its original use.

**You have 200 messages per minute and a team of four. Which one?** The simplest to operate, probably a managed service such as Service Bus. Kafka brings partitions, retention and rebalances that you do not need at that volume.

**How do you leave the door open to changing?** With your own publishing interface and contracts that do not depend on the broker. Do not expect the change to be free: order, retries and duplicates behave differently.

## Official documentation

- [RabbitMQ: quorum queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Apache Kafka: design](https://kafka.apache.org/44/design/design/)
- [Azure Event Hubs for Apache Kafka](https://learn.microsoft.com/azure/event-hubs/azure-event-hubs-apache-kafka-overview)
