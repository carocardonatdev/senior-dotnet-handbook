---
title: How do you test an API endpoint that requires authentication?
level: mid
summary: Run the real app with WebApplicationFactory and replace only the authentication scheme with one for tests that builds the user you need. The real authorization rules still run, so you can test them too.
tags: [integration-tests, webapplicationfactory, authentication]
related: [testing/unit-or-integration, aspnet-core/resource-authorization]
---

The aim is to replace as little as possible. Asking a real identity provider for tokens makes tests slow and fragile. Disabling authorization leaves untested precisely what you want to protect.

With a test scheme, each test declares who is calling. The same endpoint can be tried as the owner, as another user and anonymously.

## Example

```csharp
public sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Test-User", out var userId))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var identity = new ClaimsIdentity([new Claim("sub", userId.ToString())], Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}

[Fact]
public async Task A_user_cannot_read_the_order_of_another()
{
    _client.DefaultRequestHeaders.Add("X-Test-User", "luis");
    var response = await _client.GetAsync($"/orders/{_ordersOfAna}");

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
}
```

The handler lives in the test project and is registered only there.

## Likely follow-up

**What does this not cover?** The configuration of the real token validation, such as the audience or the signing keys. Cover it with a small check against a deployed environment.
