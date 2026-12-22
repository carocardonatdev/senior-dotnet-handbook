---
title: When would you choose REST, gRPC, GraphQL or WebSockets?
level: mid
summary: REST for public and general-purpose APIs, gRPC for calls between your own services, GraphQL when many clients need different shapes of the same data, and WebSockets when the server must push. One system can use several.
tags: [rest, grpc, graphql, websocket]
related: [api-protocols/websocket-or-signalr, aspnet-core/http-methods-and-status-codes, architecture/sync-or-async-communication]
---

Start from who calls the API and what they need, not from the technology.

| | REST | gRPC | GraphQL | WebSocket |
| --- | --- | --- | --- | --- |
| Best for | Public APIs, CRUD | Service to service | Screens that combine data | Live updates |
| Contract | OpenAPI, optional | `.proto`, required | Schema, required | You define it |
| Format | JSON, readable | Protobuf, binary | JSON | Text or binary |
| HTTP caching | Simple | No | Difficult | No |
| From a browser | Yes | Needs gRPC-Web or transcoding | Yes | Yes |
| Streaming | Limited | In both directions | Subscriptions | In both directions |

What each one costs:

- **REST** can need several calls, or return more than the client uses.
- **gRPC** is harder to inspect by hand, and needs HTTP/2 along the whole path.
- **GraphQL** moves complexity to the server: N+1 queries, limits on expensive queries and permissions by field.
- **WebSocket** keeps a connection open per client, which affects scaling and deployments.

## Example

An online store could use REST for partners, gRPC between orders and inventory, and SignalR to show the delivery moving on a map.

## Likely follow-up

**Is gRPC always faster than REST?** It usually sends smaller messages and serialises them faster. If the time goes to a slow query, changing the protocol will not be noticed. Measure first.

**Can one service offer both gRPC and JSON?** Yes. JSON transcoding in ASP.NET Core exposes gRPC methods as REST endpoints through annotations in the `.proto` file.

## Official documentation

- [Compare gRPC services with HTTP APIs](https://learn.microsoft.com/aspnet/core/grpc/comparison)
- [gRPC JSON transcoding in ASP.NET Core](https://learn.microsoft.com/aspnet/core/grpc/json-transcoding)
- [Introduction to GraphQL](https://graphql.org/learn/)
