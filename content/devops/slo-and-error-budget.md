---
title: What is an SLO, and how does it change the way a team works?
level: senior
summary: It is a measurable reliability target from the user's point of view, such as 99.9% of orders accepted in under a second. What is left up to 100% is the error budget, which tells you when you can take risks and when to stop and stabilise.
tags: [slo, reliability, alerting]
related: [architecture/observability, devops/release-strategies]
---

- **SLI:** what you measure. The percentage of requests that are correct and fast.
- **SLO:** the target. 99.9% over 30 days.
- **SLA:** the contract with the customer, with penalties. It should be less strict than the SLO.

| Target | Allowed unavailability in 30 days |
| --- | --- |
| 99% | 7.2 hours |
| 99.9% | 43 minutes |
| 99.99% | 4.3 minutes |

The value is in the conversation. If there is budget left, release new things. If it has run out, the priority is reliability. It stops being a fight of opinions between product and engineering.

100% is not a good target. It is extremely expensive, and your users' own connection fails more often than that.

## Likely follow-up

**How does it improve alerts?** You alert when the budget is being spent too quickly, not when a server has high CPU. If at this rate it would run out in a few hours, wake someone up. If in several days, it is a task for tomorrow.

**Your service depends on another with 99.5%. Can you promise 99.9%?** Only if you can work without it for a while, with a queue, a cache or a fallback. If each request needs it, you cannot be more available than it is.
