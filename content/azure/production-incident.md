---
title: Response times tripled 20 minutes ago. Walk me through what you do.
level: senior
summary: Restore service first and find the root cause later. Check the impact and what changed, roll back if a deployment matches the time, and use traces to see which dependency is slow.
tags: [incidents, application-insights, diagnostics]
related: [architecture/observability, data-access/slow-query]
---

1. **Measure the impact.** All users or some? All endpoints or one? Tell people that it is being handled, and name one person to coordinate.
2. **Ask what changed.** Deployments, configuration, feature flags, traffic, a certificate. If the timing matches a deployment, **roll back now** and investigate calmly afterwards.
3. **Locate it.** Compare a slow trace with a normal one in Application Insights. It shows whether the time goes to the database, an external API or the app itself.
4. **Mitigate.** Scale out, turn off a feature, force the previous query plan or activate a fallback.
5. **Confirm** with the same metric that raised the alert.
6. **Learn.** Write a review without blame, with a few actions that have an owner.

## Example

```kusto
dependencies
| where timestamp > ago(1h)
| summarize p95 = percentile(duration, 95), calls = count()
    by target, bin(timestamp, 5m)
| order by timestamp desc, p95 desc
```

## Likely follow-up

**Latency rose, but CPU and memory are low. What does that suggest?** The app is waiting: a slow dependency, blocked queries, an exhausted connection pool or thread pool starvation. Adding instances may not help and can add pressure to whatever is slow.

**What do interviewers want to hear here?** A real case of yours: how you found out, what you decided with incomplete information and what changed afterwards.
