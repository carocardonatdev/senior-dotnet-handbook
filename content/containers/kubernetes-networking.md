---
title: How does a request from the internet reach your pod in Kubernetes?
level: mid
summary: It enters through a load balancer, a Gateway or Ingress chooses the service according to the host and path, and the Service sends it to a pod that is ready. Between services, the internal name is enough.
tags: [kubernetes, networking, service, ingress, gateway-api]
related: [containers/kubernetes-manifests, containers/kubernetes-for-developers, api-protocols/grpc-load-balancing]
---

```text
Internet --> Load balancer --> Gateway or Ingress --> Service --> Pod (ready)
                               shop.com/orders        orders-api   10.0.3.17
```

Pods have addresses that change every time one is replaced. The **Service** gives them a fixed name and only sends to those that pass their readiness probe.

| Type of Service | Can be reached from | Use |
| --- | --- | --- |
| ClusterIP (default) | Inside the cluster | Almost all services |
| NodePort | A port on each node | Tests |
| LoadBalancer | Outside, with its own address | The entry point |

**Between services**, use the name: `http://inventory`. From another *namespace*, `http://inventory.warehouse`.

**Ingress or Gateway API.** Both route HTTP by host and path. Ingress is the older one and is still widely used. Gateway API is its successor. The popular **ingress-nginx** controller was retired, and its maintenance ended in March 2026, so a new project should choose something else. The Ingress resource itself still exists.

## Example

```yaml
apiVersion: v1
kind: Service
metadata: { name: orders-api }
spec:
  selector: { app: orders-api }      # the label of the pods
  ports: [{ port: 80, targetPort: 8080 }]
---
apiVersion: gateway.networking.k8s.io/v1
kind: HTTPRoute
metadata: { name: orders }
spec:
  parentRefs: [{ name: public-gateway }]
  hostnames: ["shop.contoso.com"]
  rules:
    - matches: [{ path: { type: PathPrefix, value: /orders } }]
      backendRefs: [{ name: orders-api, port: 80 }]
```

## Likely follow-up

**The Service exists but does not respond. How do you investigate?** Look at `kubectl get endpointslices`. If it is empty, no pod matches: either the label is wrong or none is ready. If there are addresses, check `targetPort`. `kubectl port-forward` lets you test the pod without the rest.

**Can any pod call any other?** By default, yes. A *NetworkPolicy* restricts it, if the network of the cluster supports it.

**Where does HTTPS end?** Usually at the Gateway or Ingress, and inside it continues in HTTP. If you need encryption inside too, a service mesh provides it.

## Official documentation

- [Kubernetes: Service](https://kubernetes.io/docs/concepts/services-networking/service/)
- [Kubernetes: Gateway API](https://kubernetes.io/docs/concepts/services-networking/gateway/)
- [Ingress in AKS, and the retirement of ingress-nginx](https://learn.microsoft.com/azure/aks/concepts-network-ingress)
