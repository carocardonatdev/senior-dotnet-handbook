---
title: How do you choose a hosting plan for Azure Functions, and what is a cold start?
level: mid
summary: Flex Consumption is the recommended serverless plan: it scales to zero and supports virtual networks. A cold start is the delay of starting an instance when none is ready, and always-ready instances reduce it at a cost.
tags: [functions, hosting, cold-start]
related: [azure/functions-isolated-worker, azure/choose-compute]
---

| Plan | Scales to zero | Virtual network | Good for |
| --- | --- | --- | --- |
| Flex Consumption | Yes | Yes | New serverless workloads |
| Consumption | Yes | No | Existing simple apps |
| Premium | No | Yes | Steady traffic, prewarmed instances |
| Dedicated | No | Yes | Spare capacity in an App Service plan |

Flex Consumption runs on Linux only, scales each function separately and lets you pay for some instances that are always ready.

Whether a cold start matters depends on who is waiting. For a queue at night it is irrelevant. For an HTTP request from a user it is noticeable.

Besides choosing a plan, you can shorten it with fewer dependencies, less work at startup and ReadyToRun compilation.

## Likely follow-up

**A function takes 40 minutes. What do you do?** First check the time limit of the plan and the limit of about 230 seconds for an HTTP response. Usually the better answer is to split the work into messages, or to use Durable Functions, so that a restart does not lose 40 minutes of progress.
