---
title: How do you make sure a user can only access their own data?
level: senior
summary: Roles are not enough, because they do not say which records belong to whom. Check the ownership of the specific resource on the server for every request, ideally as part of the query itself.
tags: [security, authorization, policies]
related: [aspnet-core/jwt-security, aspnet-core/http-methods-and-status-codes]
---

`GET /orders/123` with a valid token answers who the user is. It does not answer whether order 123 is theirs. Changing the number in the address is one of the most common API vulnerabilities, known as broken object level authorization.

Two complementary ways to prevent it:

- **Filter in the query**, so that a foreign record is simply not found. In multi-tenant systems, an EF Core global query filter applies this by default.
- **Resource-based authorization** for rules that depend on the state of the object, for example "the owner may cancel an order that has not shipped".

Identifiers that are hard to guess help, but they are not a permission check.

## Example

```csharp
public sealed class CanCancelHandler : AuthorizationHandler<CanCancelRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, CanCancelRequirement requirement, Order order)
    {
        if (order.OwnerId == context.User.FindFirstValue("sub") && !order.HasShipped)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

var result = await authorization.AuthorizeAsync(User, order, new CanCancelRequirement());
```

## Likely follow-up

**How do you keep new endpoints from being left open?** Set a fallback policy that requires an authenticated user, so an endpoint is public only when someone marks it as such. Add tests that request another user's record and expect a `404`.
