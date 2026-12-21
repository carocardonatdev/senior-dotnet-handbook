---
title: Why does the order of middleware matter in ASP.NET Core?
level: mid
summary: Each middleware wraps the ones registered after it. Something registered too late never sees the request, and something registered too early lacks the information it needs, which can break security without any error.
tags: [middleware, pipeline, security]
related: [aspnet-core/middleware-or-filter, design-patterns/designing-a-middleware-pipeline]
---

A request goes through the middleware in the order it was added, and the response comes back in reverse. Any middleware can stop the request there.

Rules worth remembering:

1. Exception handling goes first, so that it can catch errors from everything after it.
2. Routing comes before authorization, because authorization needs to know which endpoint was chosen.
3. Authentication comes before authorization. The first finds out who you are, and the second decides what you may do.
4. CORS comes before authentication, since browsers send preflight requests without credentials.

## Example

```csharp
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();
```

## Likely follow-up

**Why is the rate limiter after authentication here?** So that limits can be applied per user. If the aim is to protect the login endpoint or reduce load from anonymous traffic, it belongs earlier and should use the client address. Some systems need both.
