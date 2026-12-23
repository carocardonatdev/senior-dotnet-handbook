---
title: How do you make an architecture decision and leave a record of it?
level: senior
summary: Write down what matters most, compare real options against it and say what you give up. Record it in a short document next to the code, an ADR, so that in a year the team knows why and when to change it.
tags: [adr, trade-offs, documentation, leadership]
related: [behavioral/technical-decision, architecture/monolith-or-microservices, system-design/how-to-run-the-interview]
---

There is no best architecture, only one that suits certain conditions. That is why the question behind almost every senior interview is: *what did you give up, and why was it acceptable?*

**An order of work**

1. **What problem is there?** With figures: users, volume, deadlines, people in the team.
2. **Which qualities matter most?** Choose two or three: availability, cost, speed of delivery, security. You cannot maximise them all.
3. **Which options are there?** At least two that are real, and always "do nothing".
4. **Is it easy to go back?** If it is, decide quickly. If it is not, such as the choice of database, invest time and make a small test.
5. **Record it.**

An **ADR** (Architecture Decision Record) takes one page. It is not edited afterwards. If the decision changes, you write another one that replaces it, and the history is kept.

## Example

```markdown
# ADR 007: Use Service Bus between orders and billing

Status: accepted (2026-03-14)

## Context
Billing is down about once a month, and each time sales stop.
We process 200 orders per minute at the peak. Team of 5, all in Azure.

## Decision
Orders publishes "order-confirmed" in a Service Bus topic, with an outbox.

## Options considered
- Retries over HTTP: simple, but sales still depend on billing.
- Kafka: we do not need to read events again, and nobody here operates it.

## Consequences
+ Sales continue if billing is down.
- The invoice arrives with a delay. Agreed with the finance team.
- Consumers must be idempotent.
Review if we go over 5,000 orders per minute.
```

## Likely follow-up

**Which decisions deserve an ADR?** Those that are expensive to reverse or that someone will question later. Choosing a broker, yes. The name of a folder, no.

**The team does not agree. What do you do?** I make sure that we agree on the criteria before discussing the options. If doubts remain, a test of one or two days usually says more than another meeting. Then someone decides, and it is recorded, including the arguments against.

**Tell me about a decision that turned out badly.** Have a real one ready. What they value is that you recognise it, explain which information was missing and say how you corrected it.

## Official documentation

- [Maintain an architecture decision record](https://learn.microsoft.com/azure/well-architected/architect-role/architecture-decision-record)
- [Architecture styles in Azure](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/)
