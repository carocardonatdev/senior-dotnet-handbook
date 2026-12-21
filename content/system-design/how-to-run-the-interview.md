---
title: How do you use the 45 minutes of a system design interview?
level: mid
summary: Lead the conversation: requirements, numbers, a simple design that works, and then depth where the risk is. There is no single right answer, so what counts is how you justify your choices.
tags: [method, communication, requirements]
related: [system-design/estimating-capacity, architecture/design-order-system]
---

| Minutes | What you do |
| --- | --- |
| 0-8 | Requirements: what is included, what is not, who uses it |
| 8-12 | Numbers: requests, data, latency, availability |
| 12-22 | Main components, API and data. Follow one request from start to end |
| 22-38 | Go deeper into the one or two riskiest parts |
| 38-45 | Failures, monitoring and what you would change with more time |

**Questions that show experience**

- What must never happen? Losing an order, charging twice, showing someone else's data.
- Can the data be a few seconds old?
- Is there an existing system or a team that limits the options?

Start with **the simplest design that meets the requirements**, and add pieces when a number justifies it. Drawing Kafka, Redis and ten microservices in the first minute suggests that you design from habit.

## Useful phrases

- "Let me start with the requirements."
- "I'll assume 100 requests per second. Does that sound reasonable?"
- "The risky part here is... so I'd like to focus on that."
- "I'm choosing X, and the trade-off is Y."

## Likely follow-up

**The interviewer keeps asking about a part you do not know well. What do you do?** Say what you do know and reason from there: "I haven't operated Cosmos DB at that scale, but I'd expect the partition key to be the main risk". Inventing is worse, because the next question will reveal it.
