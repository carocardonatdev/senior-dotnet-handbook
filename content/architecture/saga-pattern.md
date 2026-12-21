---
title: How do you handle a business transaction that spans several services?
level: senior
summary: With a saga: a sequence of local transactions where each step has a compensating action that undoes its effect if a later one fails. It gives eventual consistency, not isolation.
tags: [saga, consistency, microservices]
related: [architecture/outbox-pattern, azure/durable-functions-replay]
---

A distributed transaction with two-phase commit locks resources in every participant, and most cloud services and brokers do not support it.

In a saga for an order, you reserve stock, charge the card and create the shipment. If the shipment fails, you refund the charge and release the stock.

There are two ways to coordinate it:

- **Choreography:** each service reacts to the events of the others. It is simple with two or three steps, and after that nobody can see the whole process.
- **Orchestration:** one component directs the steps and knows the state. It is easier to follow and to change.

Points that show experience:

- A compensation is a new business action, not a rollback. The customer sees the charge and the refund.
- Compensations can fail too, so they must be idempotent and retried.
- Put the step that cannot be undone, like sending an email, at the end.

## Example

```text
Reserve stock     ->  fails: end
Charge card       ->  fails: release stock
Create shipment   ->  fails: refund, release stock
Send email        ->  fails: retry, nothing to undo
```

## Likely follow-up

**What can other users see in the middle of a saga?** Intermediate states, since there is no isolation. Model them explicitly with a status such as `Pending`, and make the rest of the system understand it.
