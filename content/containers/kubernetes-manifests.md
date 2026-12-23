---
title: Explain this Kubernetes Deployment line by line.
level: mid
summary: A manifest has four parts, which are the version, the kind, the metadata and the spec. In a Deployment, the spec says how many copies there are, how to recognise them by their labels and what each pod is like.
tags: [kubernetes, deployment, yaml, labels]
related: [containers/what-is-kubernetes, containers/kubernetes-networking, aspnet-core/health-checks, containers/kubernetes-autoscaling]
---

Being able to read a manifest aloud is a very common test in interviews.

## Example

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: orders-api
spec:
  replicas: 3                       # three copies at all times
  selector:
    matchLabels: { app: orders-api } # "my pods are those with this label"
  template:                         # what each pod is like
    metadata:
      labels: { app: orders-api }   # must match the selector
    spec:
      containers:
        - name: api
          image: contoso.azurecr.io/orders-api:1.4.0   # never "latest"
          ports: [{ containerPort: 8080 }]
          env:
            - name: ASPNETCORE_ENVIRONMENT
              value: Production
          resources:
            requests: { cpu: 200m, memory: 256Mi }     # reserved
            limits: { memory: 512Mi }                  # maximum
          startupProbe:
            httpGet: { path: /health/live, port: 8080 }
            failureThreshold: 30
            periodSeconds: 2
          livenessProbe:
            httpGet: { path: /health/live, port: 8080 }
          readinessProbe:
            httpGet: { path: /health/ready, port: 8080 }
```

**Labels are the glue.** The Deployment does not keep a list of its pods. It looks for those with its label, and so does the Service. If a label does not match, traffic does not arrive and there is no error to tell you.

**Units:** `200m` is 0.2 of a CPU, and `256Mi` are mebibytes.

**The three probes**

| Probe | Question | If it fails |
| --- | --- | --- |
| Startup | Has it finished starting? | It is restarted. Until it passes, the others wait |
| Liveness | Is it stuck? | It is restarted |
| Readiness | Can it receive traffic now? | It stops receiving, but keeps running |

## Likely follow-up

**Why not use the tag `latest`?** You do not know which version is running, you cannot go back to the previous one and two pods could have different versions.

**How do you apply it?** With `kubectl apply -f deployment.yaml`. You can repeat it: Kubernetes only changes what is different. In a team, the pipeline or a GitOps tool such as Argo CD does it.

**What is Helm for?** To avoid copying the same YAML for each environment. It uses templates with values, and installs the set as one package. Kustomize does something similar without templates.

## Official documentation

- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Liveness, readiness and startup probes](https://kubernetes.io/docs/concepts/workloads/pods/probes/)
- [Labels and selectors](https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/)
