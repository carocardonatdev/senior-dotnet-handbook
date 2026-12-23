---
title: How do you update an application in Kubernetes without losing requests?
level: senior
summary: A rolling update replaces the pods gradually, but by itself it does not guarantee zero errors. You also need a readiness probe, an orderly shutdown and versions that can coexist.
tags: [kubernetes, deployment, rolling-update, graceful-shutdown]
related: [containers/kubernetes-manifests, devops/release-strategies, data-access/zero-downtime-migrations, aspnet-core/health-checks]
---

When you change the image, the Deployment creates pods of the new version, waits until they are ready and removes old ones.

- `maxUnavailable`: how many can be missing during the change.
- `maxSurge`: how many extra ones can exist.

**Where requests are lost**

1. **On entering.** Without a readiness probe, the new pod receives traffic before it is ready.
2. **On leaving.** Kubernetes tells the pod to stop and removes it from the Service **at the same time**. For a moment, requests still reach a pod that is closing. A pause of a few seconds before stopping solves it.
3. **In between.** Two versions run at once. If the new one renamed a column, the old one fails.

## Example

```yaml
spec:
  strategy:
    rollingUpdate: { maxUnavailable: 0, maxSurge: 1 }
  template:
    spec:
      terminationGracePeriodSeconds: 45
      containers:
        - name: api
          lifecycle:
            preStop:
              sleep: { seconds: 10 }   # time for the traffic to stop arriving
```

```csharp
// After the pause, ASP.NET Core finishes the requests in progress
builder.Services.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromSeconds(30));
```

The pause and the shutdown must fit in the 45 seconds. When they end, the process is killed.

```bash
kubectl rollout status deployment orders-api
kubectl rollout undo deployment orders-api     # back to the previous version
```

## Likely follow-up

**The new version does not pass its readiness probe. What happens?** With `maxUnavailable: 0`, the old pods remain and the update stops halfway. Users notice nothing. The pipeline should wait with `rollout status` and fail.

**Where do you run the database migrations?** In a separate step before the deployment, not when each pod starts, because several would try at once. They must also be compatible with the old version.

**How do you protect the application when a node is being maintained?** With a *PodDisruptionBudget*, which sets the minimum of pods available, and by spreading the pods over different nodes and zones.

## Official documentation

- [Kubernetes: performing a rolling update](https://kubernetes.io/docs/tutorials/kubernetes-basics/update/update-intro/)
- [Pod lifecycle: termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
- [Reliability best practices in AKS](https://learn.microsoft.com/azure/aks/best-practices-app-cluster-reliability)
