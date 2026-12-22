---
title: What is SignalR, and what are hubs, clients and groups?
level: junior
summary: It is the ASP.NET Core library for sending information from the server to the client at the moment it happens. A hub is the class where both meet, and you can send to everyone, to one user or to a group.
tags: [signalr, real-time, hub]
related: [api-protocols/websocket-or-signalr, api-protocols/scale-signalr]
---

HTTP works by questions: if the client does not ask, the server cannot speak. For a chat or a live dashboard, SignalR keeps a connection open so that the server can speak first.

| Term | Meaning |
| --- | --- |
| Hub | The class with the methods that clients can call |
| Connection | A client tab. It has a `ConnectionId` that changes on reconnecting |
| User | A person. They can have several connections |
| Group | A set of connections with a name, such as `order-81` |
| Transport | How it travels: WebSocket, Server-Sent Events or long polling |

**Who receives the message:**

```text
Clients.All            everyone
Clients.Caller         only the one who called
Clients.Others         everyone except the one who called
Clients.User("17")     every tab and device of that user
Clients.Group("81")    those in the group
```

## Example

```csharp
builder.Services.AddSignalR();
app.MapHub<ChatHub>("/chat");

public sealed class ChatHub : Hub
{
    public Task Send(string text) =>
        Clients.All.SendAsync("messageReceived", Context.UserIdentifier, text);
}
```

```typescript
const connection = new HubConnectionBuilder()
  .withUrl('/chat', { accessTokenFactory: () => auth.token() })
  .withAutomaticReconnect()
  .build();

connection.on('messageReceived', (user, text) => messages.update(m => [...m, { user, text }]));
await connection.start();
await connection.invoke('Send', 'Hello');
```

## Likely follow-up

**Can you store data in a property of the hub?** No. An instance is created for each call and then discarded. Store state in a database, in a singleton service or in `Context.Items`, which lasts as long as the connection.

**How do you send from a controller or a background service?** By injecting `IHubContext<ChatHub>`.

**If the client is disconnected, does it receive the message later?** No. When it returns, it must ask the API for the current state.

## Official documentation

- [Overview of ASP.NET Core SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction)
- [Use hubs in SignalR](https://learn.microsoft.com/aspnet/core/signalr/hubs)
- [SignalR JavaScript client](https://learn.microsoft.com/aspnet/core/signalr/javascript-client)
