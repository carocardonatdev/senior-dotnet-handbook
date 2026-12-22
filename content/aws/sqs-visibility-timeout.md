---
title: Why does an SQS message appear again while it is still being processed?
level: senior
summary: Because the visibility timeout expired. SQS hides a message while someone works on it, 30 seconds by default, and shows it again if it has not been deleted. Adjust the time, extend it if necessary and make the handler idempotent.
tags: [aws, sqs, idempotency, visibility-timeout]
related: [azure/duplicate-messages, messaging/poison-messages, aws/sqs-sns-or-eventbridge]
---

It is the equivalent of the lock in Service Bus. Receiving does not delete: you delete when you finish.

- **Too short:** two consumers do the same work.
- **Too long:** if the consumer fails, nobody retries until the time ends.

Choose a value close to the longest normal duration. For variable work, use a shorter time and extend it periodically with `ChangeMessageVisibility`. The total maximum is **12 hours** from the first receive.

Even with a perfect timeout, a standard queue can deliver a message twice. The timeout reduces duplicates, and idempotency resolves them.

## Example

```csharp
var response = await sqs.ReceiveMessageAsync(new ReceiveMessageRequest
{
    QueueUrl = queueUrl,
    MaxNumberOfMessages = 10,
    WaitTimeSeconds = 20,       // long polling: fewer empty calls
    VisibilityTimeout = 120
}, cancellationToken);

foreach (var message in response.Messages ?? []) // it can be null in version 4 of the SDK
{
    await handler.HandleAsync(message, cancellationToken); // idempotent by message.MessageId
    await sqs.DeleteMessageAsync(queueUrl, message.ReceiptHandle, cancellationToken);
}
```

If a handler fails, its message is not deleted. After several receives, the redrive policy moves it to the dead-letter queue.

## Likely follow-up

**A Lambda function processes batches of 10 and one fails. What happens?** By default the 10 return. Enable `ReportBatchItemFailures` and return only the identifiers that failed.

**Which timeout do you use with Lambda?** AWS recommends at least six times the timeout of the function, to leave room for retries.

**What limit can surprise you?** Around 120,000 messages in process at a time in a standard queue. If consumers receive and do not delete, you reach it.

## Official documentation

- [Amazon SQS visibility timeout](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-visibility-timeout.html)
- [Using Lambda with Amazon SQS](https://docs.aws.amazon.com/lambda/latest/dg/with-sqs.html)
