---
title: What is the difference between using WebSockets directly and using SignalR?
level: mid
summary: WebSocket is the protocol, a two-way channel with no rules about messages. SignalR is a library on top of it that adds groups, method calls, reconnection and alternative transports. In .NET, start with SignalR unless you need control of the protocol.
tags: [websocket, signalr, real-time]
related: [api-protocols/scale-signalr, api-protocols/choose-api-style]
---

With plain WebSockets you receive bytes. Everything else is yours: message format, who is connected, sending to a group, detecting lost connections and reconnecting.

SignalR gives you that, and falls back to Server-Sent Events or long polling if WebSockets are blocked.

**When plain WebSockets make sense:** the client is a device or a third party with its own protocol, or you want no dependency on a SignalR client.

**When you need neither:** if only the server sends, Server-Sent Events are simpler. If a delay of 30 seconds is fine, polling is simpler still.

## Example

```csharp
public interface IOrderClient { Task StatusChanged(Guid orderId, string status); }

[Authorize]
public sealed class OrderHub(IOrderAccess access) : Hub<IOrderClient>
{
    public async Task Follow(Guid orderId)
    {
        if (!await access.CanReadAsync(Context.User!, orderId))
            throw new HubException("Order not found");

        await Groups.AddToGroupAsync(Context.ConnectionId, $"order-{orderId}");
    }
}

// From any service
await hub.Clients.Group($"order-{id}").StatusChanged(id, "shipped"); // IHubContext<OrderHub, IOrderClient>
```

## Likely follow-up

**How do you authenticate the connection?** Browsers cannot add an `Authorization` header to a WebSocket, so SignalR sends the token in the query string. Use HTTPS, and make sure your logs do not record that URL.

**Does CORS protect WebSockets?** No. A page on another site can open one with the cookies of the user. Validate the `Origin` header, with `AllowedOrigins` in the WebSocket options.

**What happens to groups after reconnecting?** The connection has a new identifier and belongs to no group. The client has to join again, and ask for what it missed.

## Official documentation

- [WebSockets support in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/websockets)
- [Overview of ASP.NET Core SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction)
- [Security considerations in ASP.NET Core SignalR](https://learn.microsoft.com/aspnet/core/signalr/security)
