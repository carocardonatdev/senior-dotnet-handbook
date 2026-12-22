---
title: How do you change a gRPC contract without breaking existing clients?
level: mid
summary: Add fields with new numbers, never change or reuse a number, and reserve the ones you remove. For changes that do break clients, publish a new package version and run both for a while.
tags: [grpc, protobuf, versioning]
related: [api-protocols/grpc-call-types, architecture/event-versioning]
---

| Change | Does an old client still work? |
| --- | --- |
| Add a field, method or service | Yes, if the server accepts the field being missing |
| Rename a field | Yes with Protobuf, no if you also expose JSON |
| Remove a field | Yes on the wire, but reserve its number |
| Change a field number | **No** |
| Change to an incompatible type | **No** |
| Rename the package, service or method | **No**. The client receives `UNIMPLEMENTED` |

**Compatible on the wire is not the same as compatible.** If you add an optional field and then return an error when it is empty, you have broken every old client without touching the protocol.

A missing number or string arrives as its default value. If you must tell "zero" from "not sent", declare the field `optional`.

## Example

```protobuf
package orders.v1;

message OrderReply {
  reserved 3;               // it was discount_code
  reserved "discount_code"; // nobody can reuse the number or the name

  string order_id = 1;
  string status = 2;
  optional int32 loyalty_points = 4;
}
```

When a breaking change is unavoidable, create `orders.v2` and host both services in the same application. Keep the logic in a shared class, so each version only translates messages.

## Likely follow-up

**Why is reusing a number so dangerous?** An old client would read the new value as if it were the old field. Sometimes there is no error, only wrong data.

**How do you stop someone from doing it by accident?** Compare the `.proto` files with the main branch in the pipeline. Tools such as Buf detect breaking changes.

## Official documentation

- [Versioning gRPC services](https://learn.microsoft.com/aspnet/core/grpc/versioning)
- [Protocol Buffers: updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
