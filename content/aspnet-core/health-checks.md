---
title: What is the difference between a liveness and a readiness check?
level: mid
summary: Liveness asks whether the process is stuck and should be restarted. Readiness asks whether it can take traffic now. Checking the database in the liveness probe is a classic mistake that turns a database problem into a full outage.
tags: [health-checks, kubernetes, operations]
related: [azure/choose-compute, aspnet-core/resilient-http-calls]
---

- **Liveness** fails: the orchestrator restarts the container. It should check only the process itself.
- **Readiness** fails: the instance stops receiving traffic but keeps running, and returns when it recovers.

If liveness depends on the database and the database has a brief problem, every instance restarts at once. When the database returns, it receives a wave of cold instances opening connections.

## Example

```csharp
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database", tags: ["ready"]);

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});
```

`Predicate = _ => false` runs no checks, so the endpoint succeeds if the app can answer at all.

## Likely follow-up

**Should readiness include every dependency?** Only those without which the instance cannot do anything useful. If a recommendations service is down, the shop can still sell, and taking all instances out of rotation would make things worse.
