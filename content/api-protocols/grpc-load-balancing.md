---
title: You scaled a gRPC service to five pods, but only one receives traffic. Why?
level: senior
summary: gRPC sends many calls through one long-lived HTTP/2 connection, and a connection-level balancer assigns the whole connection to one pod. Balance by call, with a layer 7 proxy or in the client.
tags: [grpc, http2, load-balancing, kubernetes]
related: [api-protocols/grpc-deadlines-and-retries, containers/kubernetes-for-developers]
---

With HTTP/1.1, simultaneous calls use several connections, so spreading connections also spreads the work. HTTP/2 **multiplexes**: hundreds of calls share one connection. A normal Kubernetes `Service` balances connections, so everything goes to the pod that received the first one.

| Solution | How it works | Cost |
| --- | --- | --- |
| Layer 7 proxy (Envoy, Linkerd, YARP) | Understands HTTP/2 and distributes each call | One more hop, and one more component |
| Balancing in the client | The client knows all the addresses and rotates | Configuration in every client |

## Example

```csharp
// A headless service returns the address of every pod
var channel = GrpcChannel.ForAddress("dns:///inventory-headless:8080", new GrpcChannelOptions
{
    Credentials = ChannelCredentials.Insecure, // TLS is handled by the mesh in this example
    ServiceConfig = new ServiceConfig { LoadBalancingConfigs = { new RoundRobinConfig() } }
});
```

Without the last line the client uses *pick first*, and you are back at the beginning.

## Likely follow-up

**Should you create a channel for each call to spread the load?** No. Each new channel repeats the TCP and TLS negotiation. Channels are expensive and are meant to be reused; clients created from them are cheap.

**What if one connection is not enough?** Servers usually allow about 100 simultaneous streams per connection, and the rest wait in the client. `EnableMultipleHttp2Connections` opens more. It is already active unless you supply your own handler.

**Are streams balanced too?** Only when they start. All the messages of a stream go to the same pod.

## Official documentation

- [gRPC client-side load balancing](https://learn.microsoft.com/aspnet/core/grpc/loadbalancing)
- [Performance best practices with gRPC](https://learn.microsoft.com/aspnet/core/grpc/performance)
