---
title: What should a backend developer know about Kubernetes?
level: mid
summary: How your app runs in it: deployments, services, probes, resource limits and orderly shutdown. You do not need to administer the cluster, but you must know why your pod restarts.
tags: [kubernetes, containers, operations]
related: [azure/choose-compute, aspnet-core/health-checks]
---

| Object | What it is |
| --- | --- |
| Pod | One or more containers that run together. It is temporary |
| Deployment | Keeps N copies running and updates them gradually |
| Service | A stable address in front of pods that change |
| Ingress | Receives external HTTP traffic and distributes it |
| ConfigMap / Secret | Configuration outside the image |

**Requests and limits:** the request is what is reserved to decide where to place the pod. The limit is the maximum. If memory goes over it, the container is killed. If CPU does, it is slowed down.

**Orderly shutdown:** when a pod is removed, it receives a signal and has 30 seconds by default. The app should stop accepting work and finish what it has. ASP.NET Core does it for requests in progress. Your background services must respect their token.

## Example

```bash
kubectl get pods                      # what is running, and how many restarts
kubectl describe pod orders-7d9f      # events: why it does not start
kubectl logs orders-7d9f --previous   # logs from before the last restart
```

## Likely follow-up

**What does `CrashLoopBackOff` mean?** The container starts, ends and is started again, with a longer wait each time. Look at the previous logs. Usually some configuration is missing or it cannot reach a dependency when starting.

**And `OOMKilled`?** It went over the memory limit. Before increasing it, find out whether it is a leak or the limit was too low for the normal use.
