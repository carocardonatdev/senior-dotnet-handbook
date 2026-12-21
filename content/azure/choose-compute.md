---
title: How do you choose between App Service, Functions, Container Apps and AKS?
level: senior
summary: Choose the one with the least to operate that meets your needs. App Service for web apps, Functions for event-driven code, Container Apps for containers without managing a cluster, and AKS only when you need Kubernetes itself and have people to run it.
tags: [app-service, container-apps, aks]
related: [azure/functions-hosting-plan, aspnet-core/health-checks]
---

| Service | You manage | Choose it when |
| --- | --- | --- |
| Functions | Code | Work arrives as events and varies a lot |
| App Service | Code and plan | It is a web app or API with steady traffic |
| Container Apps | A container image | Several services, scaling by queue length, jobs |
| AKS | Cluster, upgrades, networking, policies | You need operators, custom networking or full control |

Questions that decide it:

- Does the team have experience with Kubernetes, including nights and upgrades?
- Is the traffic steady or does it drop to zero?
- Are there special requirements, such as GPUs, sidecars or a specific network design?

The cost of AKS is not only the invoice but also the time of the people who keep it healthy.

## Likely follow-up

**Everyone uses Kubernetes. Why wouldn't you?** With three services and a small team, the cluster takes time away from the product. Because the services are already containers, moving from Container Apps to AKS later is a reasonable step. The opposite mistake costs more.
