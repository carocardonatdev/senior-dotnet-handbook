---
title: How would you configure autoscaling for an API in Kubernetes?
level: senior
summary: The HPA adds pods according to a metric, and the cluster autoscaler adds nodes when the pods do not fit. It depends on correct resource requests, because the CPU percentage is calculated from them.
tags: [kubernetes, autoscaling, hpa, keda]
related: [containers/kubernetes-for-developers, aspnet-core/health-checks, architecture/vertical-or-horizontal-scaling]
---

| Component | Scales | According to |
| --- | --- | --- |
| HPA | Pods | CPU, memory or your own metrics |
| KEDA | Pods, including to zero | Events: messages in a queue, Kafka lag |
| Cluster autoscaler | Nodes | Pods that find no space |

**The formula of the HPA** is a simple proportion: `pods = current pods x current metric / target`. With 4 pods at 90% and a target of 60%, it asks for 6.

That percentage is **relative to the request, not to the limit**. With a request of 100m and real use of 300m, the HPA sees 300% and creates pods without need. Without a request, it cannot scale by CPU at all.

**CPU is not always the right metric.** An API that waits for the database can be saturated at 20% CPU. For consumers, scale by pending messages.

## Example

```yaml
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata:
  name: orders-api
spec:
  scaleTargetRef: { apiVersion: apps/v1, kind: Deployment, name: orders-api }
  minReplicas: 3
  maxReplicas: 20
  metrics:
    - type: Resource
      resource:
        name: cpu
        target: { type: Utilization, averageUtilization: 60 }
  behavior:
    scaleDown:
      stabilizationWindowSeconds: 300   # avoids going up and down constantly
```

## Likely follow-up

**Traffic doubles in ten seconds. Does the HPA save you?** Not immediately. It has to measure, create the pods, perhaps wait for a node and start .NET. Keep a margin with the target and the minimum, and scale beforehand if you know the time of the peak.

**You scale the API and everything gets worse. Why?** The bottleneck was the database. More pods open more connections and saturate it further. Set the maximum according to what the dependencies can bear.

**Do you set a CPU limit?** It is debated. A limit slows the container down even if the node has free CPU, and in .NET it lengthens garbage collection. Many teams set a CPU request without a limit. For memory, always set a limit.

**What about readiness?** Without a readiness probe, a new pod receives traffic before it is ready, and scaling up produces errors.

## Official documentation

- [Kubernetes: horizontal pod autoscaling](https://kubernetes.io/docs/concepts/workloads/autoscaling/horizontal-pod-autoscale/)
- [Horizontal pod autoscaler in AKS](https://learn.microsoft.com/azure/aks/horizontal-pod-autoscaler)
- [Resource management best practices in AKS](https://learn.microsoft.com/azure/aks/developer-best-practices-resource-management)
- [KEDA](https://keda.sh/docs/)
