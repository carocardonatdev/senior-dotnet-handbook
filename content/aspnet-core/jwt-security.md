---
title: What must an API check in a JWT, and how do you revoke one?
level: senior
summary: Check the signature, issuer, audience and expiry. A JWT cannot be revoked by itself because it is validated without asking the issuer, so keep it short-lived and control access through the refresh token.
tags: [security, jwt, authentication]
related: [aspnet-core/resource-authorization, aspnet-core/middleware-order]
---

The API validates the token locally with the public key of the issuer:

- **Signature:** nobody altered it, and it uses an algorithm you accept.
- **Issuer:** it comes from your identity provider.
- **Audience:** it was issued for this API. Skipping this check lets a token meant for another application work on yours.
- **Expiry**, with a small tolerance for clock differences.

The payload is encoded, **not encrypted**. Anyone who has the token can read it, so it must not contain secrets.

For revocation, access tokens last minutes and refresh tokens are stored on the server, where they can be cancelled. If you need immediate effect, check a list of revoked token IDs, accepting the cost of a lookup per request.

## Example

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://login.example.com/"; // issuer and signing keys
        options.Audience = "orders-api";
        options.MapInboundClaims = false; // keep the original claim names, such as "sub"
        options.TokenValidationParameters.ClockSkew = TimeSpan.FromMinutes(1);
    });
```

## Likely follow-up

**Where should a browser app keep the token?** Anything in `localStorage` can be read by injected script. A stronger option is a backend for frontend, where the server keeps the tokens and the browser only has an `HttpOnly`, `Secure`, `SameSite` cookie. That design then needs protection against CSRF.
