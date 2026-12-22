---
title: What is gRPC, and which types of call does it support?
level: junior
summary: It is a framework for calling methods on another service through a contract written in a .proto file. It supports unary, server streaming, client streaming and bidirectional streaming calls over HTTP/2.
tags: [grpc, protobuf, streaming]
related: [api-protocols/choose-api-style, api-protocols/evolve-proto-contract, csharp/async-streams]
---

You describe the service in a `.proto` file. The build generates a base class for the server and a typed client, so both sides share one contract.

| Type | Request | Response | Example |
| --- | --- | --- | --- |
| Unary | One | One | Get an order |
| Server streaming | One | Many | Follow the status of an order |
| Client streaming | Many | One | Upload readings from a sensor |
| Bidirectional | Many | Many | A chat, or live synchronisation |

Messages use **Protobuf**. On the wire, each field is identified by its number and not by its name. That makes messages small, and explains why the numbers must never change.

## Example

```protobuf
syntax = "proto3";
package orders.v1;

service Orders {
  rpc GetOrder (GetOrderRequest) returns (OrderReply);
  rpc WatchOrder (GetOrderRequest) returns (stream OrderReply);
}

message GetOrderRequest { string order_id = 1; }
message OrderReply { string order_id = 1; string status = 2; }
```

```csharp
public override async Task WatchOrder(GetOrderRequest request,
    IServerStreamWriter<OrderReply> responseStream, ServerCallContext context)
{
    await foreach (var status in tracker.FollowAsync(request.OrderId, context.CancellationToken))
    {
        await responseStream.WriteAsync(new OrderReply { OrderId = request.OrderId, Status = status });
    }
}
```

## Likely follow-up

**How are errors returned?** With gRPC status codes, not HTTP ones. The server throws an `RpcException` with, for example, `StatusCode.NotFound`, and the client catches it.

**Can a browser call it directly?** No, because browsers do not expose enough control over HTTP/2. Use gRPC-Web or JSON transcoding.

## Official documentation

- [Overview for gRPC on .NET](https://learn.microsoft.com/aspnet/core/grpc/)
- [Create Protobuf messages for .NET apps](https://learn.microsoft.com/aspnet/core/grpc/protobuf)
- [Call gRPC services with the .NET client](https://learn.microsoft.com/aspnet/core/grpc/client)
