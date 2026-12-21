---
title: What is wrong with creating a new HttpClient for each request?
level: mid
summary: Each client opens its own connections, and closed ones stay in TIME_WAIT, so under load the machine runs out of ports. A single static client avoids that but may keep using an old IP address. IHttpClientFactory solves both.
tags: [httpclient, dns, sockets]
related: [aspnet-core/resilient-http-calls]
---

Disposing an `HttpClient` closes its connections, but the operating system keeps each port reserved for a while. With enough requests, new connections fail with a socket error. The code looks correct, because `HttpClient` implements `IDisposable`.

A long-lived client has the opposite problem. It keeps connections open and does not notice DNS changes, which matters during a failover.

`IHttpClientFactory` reuses the handlers, which own the connections, and replaces them periodically. The clients it gives you are cheap and can be created as needed.

## Example

```csharp
builder.Services.AddHttpClient<ShippingClient>(client =>
{
    client.BaseAddress = new Uri("https://api.shipping.example");
    client.Timeout = TimeSpan.FromSeconds(10);
});

public sealed class ShippingClient(HttpClient http)
{
    public Task<Quote?> GetQuoteAsync(string zip, CancellationToken cancellationToken) =>
        http.GetFromJsonAsync<Quote>($"quotes/{Uri.EscapeDataString(zip)}", cancellationToken);
}
```

## Likely follow-up

**Can you inject a typed client into a singleton?** Avoid it. The singleton keeps the client and its handler, so the handler is never replaced and the DNS problem returns. Inject `IHttpClientFactory`, or use one client over a `SocketsHttpHandler` with `PooledConnectionLifetime` set.
