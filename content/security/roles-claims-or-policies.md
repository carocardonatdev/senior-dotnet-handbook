---
title: What is the difference between authorising by role, by claim and by policy?
level: mid
summary: A role is a group, a claim is a fact about the user, and a policy is a named rule that can combine both with your own logic. Use policies in the endpoints, so that the rule lives in one place.
tags: [authorization, policies, claims, roles, aspnet-core]
related: [aspnet-core/resource-authorization, security/oauth-and-openid-connect, aspnet-core/jwt-security]
---

**Authentication** answers who you are, and fails with `401`. **Authorisation** answers what you can do, and fails with `403`.

| | Example | Problem if you only use this |
| --- | --- | --- |
| Role | `Admin`, `Support` | Roles multiply: `SupportReadOnlyColombia` |
| Claim | `department = finance` | The condition is repeated in each endpoint |
| Policy | `CanApproveRefunds` | None: it is where you define the rule |

With `[Authorize(Roles = "Admin,Support")]` on forty endpoints, changing the rule means changing forty lines. With a policy, one.

**Protect by default.** With a *fallback policy*, an endpoint without any attribute requires a user. Forgetting the attribute then produces a `401` and not a data leak.

## Example

```csharp
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy("CanApproveRefunds", policy => policy
        .RequireRole("Support", "Admin")
        .RequireClaim("scope", "refunds.write")
        .AddRequirements(new MaximumAmountRequirement(500)));

builder.Services.AddScoped<IAuthorizationHandler, MaximumAmountHandler>();

app.MapPost("/refunds/{id}/approve", ApproveRefund).RequireAuthorization("CanApproveRefunds");
app.MapHealthChecks("/health").AllowAnonymous();
```

## Likely follow-up

**A policy has three requirements. Do all of them have to be met?** Yes, all. But if one requirement has several handlers, it is enough for one to succeed.

**What is the difference between the default policy and the fallback one?** The default applies when you write `[Authorize]` without a name. The fallback applies when there is no attribute at all.

**Does the policy check that the refund belongs to the user's country?** Not in the attribute, because the refund has not been loaded yet. Load it and call `IAuthorizationService` with the resource.

**How do you check a scope when the token has several?** They usually come in one claim, separated by spaces, so `RequireClaim` with one value fails. Read the claim and split it, or use the library of your identity provider.

## Official documentation

- [Policy-based authorization in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authorization/policies)
- [Introduction to authorization](https://learn.microsoft.com/aspnet/core/security/authorization/introduction)
- [Resource-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased)
