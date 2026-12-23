---
title: What is Kubernetes, and what problem does it solve that Docker does not?
level: junior
summary: Docker runs containers on one machine. Kubernetes manages them across many. You declare what you want, for example three copies of the API, and it works constantly to keep it that way.
tags: [kubernetes, containers, orchestration]
related: [containers/what-is-docker, containers/kubernetes-for-developers, containers/kubernetes-manifests, azure/choose-compute]
---

With one container, Docker is enough. With forty services on ten machines, questions appear: where does each one go? What if a machine fails at 3 in the morning? How do I update without stopping?

**The central idea is the desired state.** You do not say "start a container". You say "there must always be three". If one dies, Kubernetes sees two, compares and creates another. This loop never stops.

It is like a thermostat: you set the temperature, and not when to switch on.

**The parts, from the inside out**

| Piece | What it is |
| --- | --- |
| Pod | The smallest unit: your container, sometimes with a helper |
| Deployment | "I want 3 pods of this version" |
| Service | A fixed name and address for pods that come and go |
| Node | A machine, physical or virtual |
| Cluster | All the nodes together, with a *control plane* that decides |

In Azure, the managed version is **AKS**, and in AWS, **EKS**.

## Example

Docker Desktop includes a cluster to practise with:

```bash
kubectl create deployment web --image=nginx --replicas=3
kubectl get pods

kubectl delete pod web-5d4f8c7b9-abcde   # remove one (use a name from the previous list)
kubectl get pods                         # there are three again, one of them new

kubectl delete deployment web            # this does remove them
```

Doing this yourself once teaches more than any definition.

## Likely follow-up

**Do you always need Kubernetes?** No. It requires people who maintain it. For a few services, Container Apps or App Service give you scaling and updates without managing a cluster.

**What is the difference between a pod and a container?** A pod contains one or more containers that share an address and start together. Normally there is one. A second is used to help the first, for example as a proxy, and is called a *sidecar*.

**Does Kubernetes use Docker?** It runs images built with Docker, because the format is standard. Inside, it uses another engine, normally containerd.

## Official documentation

- [Kubernetes: overview](https://kubernetes.io/docs/concepts/overview/)
- [Kubernetes basics (interactive tutorial)](https://kubernetes.io/docs/tutorials/kubernetes-basics/)
- [Core concepts for AKS](https://learn.microsoft.com/azure/aks/core-aks-concepts)
