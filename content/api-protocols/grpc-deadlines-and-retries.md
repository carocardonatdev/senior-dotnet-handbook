---
title: How do you make gRPC calls reliable when a service is slow or down?
level: senior
summary: Set a deadline on every call, because there is none by default, and pass it on to the calls that follow. Retry only transient codes on operations that can be repeated safely.
tags: [grpc, resilience, deadlines, retries]
related: [aspnet-core/resilient-http-calls, api-protocols/grpc-load-balancing, csharp/how-to-cancel-an-async-operation]
---

**Deadlines.** Without one, a call can wait forever. A deadline is a moment in time, not a duration, and it travels to the server. Both sides watch it.

When it expires, the client gets `DeadlineExceeded`. The server method **does not stop by itself**: its cancellation token is triggered, and your code must pass that token to the database and to other calls.

**Propagation.** If A gives B two seconds, and B calls C, C should only get what is left. The client factory does this for you with `EnableCallContextPropagation`.

**Retries.** The client can retry by configuration. The deadline covers all the attempts together. Once the response has started to arrive, the call is considered committed and is not retried, so streams need their own logic to reconnect.

## Example

```csharp
builder.Services
    .AddGrpcClient<Inventory.InventoryClient>(o => o.Address = new Uri("https://inventory"))
    .EnableCallContextPropagation()
    .ConfigureChannel(o => o.ServiceConfig = new ServiceConfig
    {
        MethodConfigs =
        {
            new MethodConfig
            {
                Names = { MethodName.Default },
                RetryPolicy = new RetryPolicy
                {
                    MaxAttempts = 4,
                    InitialBackoff = TimeSpan.FromMilliseconds(200),
                    MaxBackoff = TimeSpan.FromSeconds(2),
                    BackoffMultiplier = 2,
                    RetryableStatusCodes = { StatusCode.Unavailable }
                }
            }
        }
    });

var stock = await client.GetStockAsync(request, deadline: DateTime.UtcNow.AddSeconds(2));
```

## Likely follow-up

**Would you retry `DeadlineExceeded`?** Not automatically. The server may have finished the work even though the answer arrived late. Retry only if the operation is idempotent.

**`MethodName.Default` applies to every method. Is that a problem?** It can be. A method that charges a card should be excluded, or should accept an idempotency key.

## Official documentation

- [Reliable gRPC services with deadlines and cancellation](https://learn.microsoft.com/aspnet/core/grpc/deadlines-cancellation)
- [Transient fault handling with gRPC retries](https://learn.microsoft.com/aspnet/core/grpc/retries)
- [gRPC client factory integration in .NET](https://learn.microsoft.com/aspnet/core/grpc/clientfactory)
