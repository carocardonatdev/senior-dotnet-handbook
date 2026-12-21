---
title: What role does SOLID play in API contract design (versioning, backward compatibility)?
level: senior
summary: OCP argues for additive changes over breaking edits, ISP argues for resource-specific contracts over one bloated endpoint, and LSP governs what a new API version is allowed to change.
tags: [solid, api-design, versioning]
related: [solid/open-closed-principle, solid/interface-segregation-principle]
---

An API contract is an interface in the SOLID sense — external clients depend on it exactly like a class depends on a C# interface — so the same principles translate directly, with real consequences because API consumers can’t be recompiled alongside the server:

- **OCP** argues for **additive, backward-compatible changes** as the default evolution strategy: adding a new optional field or a new endpoint doesn’t break existing clients (extension without modification); changing the meaning or type of an existing field does (modification of something “closed”). This is why API design guides favor additive changes and reserve breaking changes for new major versions.
- **ISP** argues against one bloated “God endpoint” or GraphQL schema field that serves every possible client’s needs — a mobile client forced to receive a payload shaped for the admin dashboard’s needs is coupled to fields it never uses, exactly like a class forced to implement methods it doesn’t call. Resource-specific or client-specific contracts (or GraphQL field selection) are ISP applied to network payloads.
- **LSP governs what a new API version is allowed to promise.** A `v2` endpoint that’s meant to be a drop-in replacement for `v1` must honor `v1`’s contract: it shouldn’t require new mandatory request fields `v1` clients don’t send (strengthened precondition) or omit response fields `v1` clients depend on (weakened postcondition). Violating this is why “non-breaking” version bumps sometimes break clients anyway.

## Where and how is this used in practice?

```json
// OCP-respecting evolution: v1 clients are unaffected by the new optional field.
// v1 response:  { "orderId": "123", "total": 49.99 }
// v1.1 response: { "orderId": "123", "total": 49.99, "estimatedDelivery": "2026-08-10" }

// OCP-violating change: existing clients parsing "total" as a number now break.
// v1 response:      { "orderId": "123", "total": 49.99 }
// breaking response: { "orderId": "123", "total": { "amount": 49.99, "currency": "USD" } }
```

```csharp
// ISP applied to endpoint design: a lean summary contract for list views,
// a full contract for detail views — neither client pays for fields it won't use.
public record OrderSummaryDto(string OrderId, decimal Total, string Status);
public record OrderDetailDto(string OrderId, decimal Total, string Status,
    IReadOnlyList<OrderLineDto> Lines, AddressDto ShippingAddress, PaymentInfoDto Payment);
```

Teams that formalize this as policy (e.g. “no breaking changes without a major version bump, verified by contract tests against `v1` consumers”) are, in effect, enforcing LSP and OCP at the API boundary — the same discipline that keeps a class hierarchy safe to extend, applied to a contract that thousands of external clients depend on and can’t be forced to update in lockstep.
