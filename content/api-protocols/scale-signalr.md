---
title: What changes when a SignalR application runs on more than one server?
level: senior
summary: Each server only knows its own connections, so a message sent on one does not reach clients on the others. You need Azure SignalR Service or a Redis backplane, and usually sticky sessions.
tags: [signalr, scaling, redis, azure-signalr]
related: [api-protocols/websocket-or-signalr, architecture/vertical-or-horizontal-scaling, azure/deployment-slots]
---

Two separate problems appear:

1. **Reaching everyone.** A client is connected to server A and the event happens on server B. Something has to carry the message between them.
2. **Staying on the same server.** A connection may start with several HTTP requests, and all of them must reach the same process.

| | Redis backplane | Azure SignalR Service |
| --- | --- | --- |
| Who holds the connections | Your servers | The service |
| Sticky sessions | Required | Not required |
| What you scale by | Number of clients | Number of messages |
| Good fit | Your own data centre | Applications in Azure |

With Redis, sticky sessions can only be avoided if every client uses WebSockets alone **and** skips negotiation.

## Example

```csharp
builder.Services.AddSignalR()
    .AddStackExchangeRedis(connectionString, options =>
        options.Configuration.ChannelPrefix = RedisChannel.Literal("orders"));

// or, in Azure
builder.Services.AddSignalR().AddAzureSignalR();
```

The prefix matters when several applications share a Redis server. Without it, they receive each other's messages.

## Likely follow-up

**Redis goes down for a minute. Are the messages delivered later?** No. SignalR does not store them. Treat a push as a hint: keep the real state in the database, and have the client reload it after reconnecting.

**What do you watch in production?** Open connections per server, since they stay open while idle and use memory and sockets. Also reconnections during deployments, because every client returns at the same time. Add a random delay to the reconnection.

## Official documentation

- [ASP.NET Core SignalR hosting and scaling](https://learn.microsoft.com/aspnet/core/signalr/scale)
- [Set up a Redis backplane](https://learn.microsoft.com/aspnet/core/signalr/redis-backplane)
- [What is Azure SignalR Service?](https://learn.microsoft.com/azure/azure-signalr/signalr-overview)
