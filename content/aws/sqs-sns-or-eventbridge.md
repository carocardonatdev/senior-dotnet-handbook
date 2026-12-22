---
title: When do you use SQS, SNS or EventBridge?
level: mid
summary: SQS so that one consumer processes work at its own pace, SNS to notify many subscribers at once, and EventBridge to route events by their content. SNS or EventBridge in front of several SQS queues is a very common combination.
tags: [aws, sqs, sns, eventbridge, messaging]
related: [azure/choose-messaging-service, aws/sqs-visibility-timeout, aws/aws-for-azure-developers]
---

| | SQS | SNS | EventBridge |
| --- | --- | --- | --- |
| Model | Queue: you ask for messages | Notification: it pushes them | Bus: rules decide the destination |
| Keeps messages | Up to 14 days | No | No, it only retries |
| Filters | No | By subscription | By pattern in the content |
| Order | With FIFO queues | With FIFO topics | No |
| Similar in Azure | Service Bus queue | Service Bus topic | Event Grid |

**Why put a queue behind.** SNS and EventBridge do not store messages for a consumer that is down for hours. With an SQS queue for each consumer, each one has its buffer, its retries and its dead-letter queue. This is called **fan-out**.

## Example

```text
Orders --> EventBridge --(rule: total > 1000)--> SQS fraud    --> Lambda
                       --(rule: all)-----------> SQS billing  --> ECS service
                       --(rule: country = CO)--> SQS invoices --> Lambda
```

Adding a consumer is one more rule. The orders service does not change.

## Likely follow-up

**Standard or FIFO?** Standard for most cases: almost unlimited throughput, with possible duplicates and changes in order. FIFO keeps the order for each `MessageGroupId` and removes repeated sends in a five-minute window, with lower throughput.

**And Kinesis or MSK?** When you need to read the history again or process a continuous stream at high volume. It is the same reasoning as Event Hubs compared with Service Bus.

## Official documentation

- [AWS decision guide: SNS, SQS or EventBridge](https://docs.aws.amazon.com/decision-guides/latest/sns-or-sqs-or-eventbridge/sns-or-sqs-or-eventbridge.html)
- [Messaging services on Azure and AWS](https://learn.microsoft.com/azure/architecture/aws-professional/messaging)
