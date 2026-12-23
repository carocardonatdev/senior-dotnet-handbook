---
title: What is an API gateway, and when would you add a Backend for Frontend?
level: mid
summary: A gateway is the single entrance to several services, and handles routing, authentication and limits. A Backend for Frontend is an API made for one interface, such as mobile, and it joins and shapes the data that screen needs.
tags: [api-gateway, bff, microservices, yarp]
related: [architecture/what-is-a-microservice, aspnet-core/rate-limiting, security/oauth-and-openid-connect]
---

Without a gateway, the browser has to know the address of every service, and each service repeats authentication, CORS and limits.

| | API gateway | BFF |
| --- | --- | --- |
| Serves | All the clients | One interface |
| Contains | Technical matters | Composition for its screens |
| Owner | Platform team | The team of that interface |
| Example | Azure API Management, YARP | "API for the mobile app" |

They can be combined: the gateway in front and a BFF for each interface behind it.

**The BFF also improves security.** Tokens stay on the server, and the browser only has a protected cookie. An XSS attack cannot steal a token that is not there.

**The great risk is business logic in the gateway.** If the discount is calculated there, every team has to wait for that component, and you have built another monolith at the entrance.

## Example

YARP is the Microsoft library for creating a gateway or proxy in .NET:

```csharp
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

app.MapReverseProxy();
```

```json
"ReverseProxy": {
  "Routes": {
    "orders": {
      "ClusterId": "orders",
      "AuthorizationPolicy": "default",
      "Match": { "Path": "/api/orders/{**rest}" }
    }
  },
  "Clusters": {
    "orders": { "Destinations": { "d1": { "Address": "http://orders-api/" } } }
  }
}
```

## Likely follow-up

**Is it a single point of failure?** It would be with one instance. Run several and keep it simple, without state.

**If the gateway validates the token, do the services validate it too?** Yes. If someone gets inside the network, or a service is exposed by mistake, each one must protect itself.

**When is a BFF unnecessary?** With a single interface. Its API is already made for it, and adding another layer only adds work.

## Official documentation

- [API gateways in microservices](https://learn.microsoft.com/azure/architecture/microservices/design/gateway)
- [Backends for Frontends pattern](https://learn.microsoft.com/azure/architecture/patterns/backends-for-frontends)
- [YARP documentation](https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp/yarp-overview)
