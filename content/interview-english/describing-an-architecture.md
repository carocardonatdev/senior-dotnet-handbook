---
title: How do you describe an architecture in English?
level: mid
summary: Start with one sentence about what the system does, then follow one request from beginning to end. Name each component, what it does and why it is there.
tags: [architecture, vocabulary, prepositions]
related: [architecture/sync-or-async-communication, interview-english/explaining-trade-offs]
---

A useful order:

1. **Purpose.** "It's a system that processes orders from three online shops."
2. **Path of a request.** "When a customer places an order, the API validates it and sends a message to a queue."
3. **Decisions.** "We put a queue there because the payment provider is slow."
4. **Failures.** "If the payment fails, the message goes back to the queue."

**Verbs you will need**

| English | Spanish |
| --- | --- |
| The API **exposes** three endpoints | expone |
| It **stores** the order **in** SQL Server | guarda en |
| It **publishes** an event **to** a topic | publica en |
| The worker **subscribes to** that topic | se suscribe a |
| The service **relies on** Redis | depende de |
| Requests **go through** the gateway | pasan por |
| The job **runs** every night | se ejecuta |
| It **scales out** when the queue grows | escala |
| We **split** the service **into** two | dividimos en |

Notice the prepositions. *Depend on*, *connect to*, *consist of* and *responsible for* are better learned as a unit.

## Practice

Describe the system you work on in two minutes, following the four steps. Then do it again in one minute. The short version forces you to choose what matters.

## Likely follow-up

**Why did you choose a queue there?** Answer with a cause and a consequence: "Because the provider can be down for minutes. With the queue, we don't lose any orders."
