---
title: How do you release a risky change to production?
level: senior
summary: Separate deploying from releasing. Publish the code turned off behind a feature flag, activate it for a small group, watch the metrics and increase gradually, with the option of turning it off in seconds.
tags: [deployment, canary, feature-flags]
related: [azure/deployment-slots, devops/slo-and-error-budget]
---

| Strategy | How it works | Going back |
| --- | --- | --- |
| Rolling | Replaces instances little by little | Deploy the previous version, takes minutes |
| Blue-green | Two complete environments, switch traffic | Switch back, takes seconds |
| Canary | A percentage of traffic to the new version | Return it to zero |
| Feature flag | The code is there, activated by user or percentage | Turn it off, without deploying |

Before starting, define **what would make you stop**: for example, more than 1% errors or 20% more latency for five minutes. Deciding it during the problem leads to waiting too long.

For a rewrite of something critical, there is an even safer step. Run the new code in parallel, compare its result with the old one and use only the old one until they agree.

## Example

```csharp
if (await features.IsEnabledAsync("new-pricing"))
{
    return await newPricing.CalculateAsync(cart, cancellationToken);
}

return await currentPricing.CalculateAsync(cart, cancellationToken);
```

## Likely follow-up

**What is the cost of feature flags?** Each one doubles the possible combinations, and old ones become debt. Give them an owner and a removal date, and delete the flag when the change is complete.

**What can you not undo with a flag?** What has already been written: data in a new format, emails sent, charges made. That is where compatible migrations and starting with few users matter.
