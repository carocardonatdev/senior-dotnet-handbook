---
title: What is the difference between XSS, CSRF and CORS?
level: mid
summary: XSS is an attack that runs someone else's script on your page. CSRF is an attack that makes the user's browser send a request they did not want. CORS is not an attack: it is the rule that decides which other sites can read your responses.
tags: [xss, csrf, cors]
related: [aspnet-core/jwt-security, aspnet-core/middleware-order]
---

| | What happens | Main defence |
| --- | --- | --- |
| XSS | A comment with `<script>` runs for others | Encode the output, content security policy |
| CSRF | Another site sends a form with your cookie | `SameSite` cookies, antiforgery tokens |
| CORS | The browser blocks reading from another origin | Allow only known origins |

**CSRF only exists with credentials that the browser sends on its own,** such as cookies. With a token in the `Authorization` header it does not apply, but then XSS can steal the token if script can read it.

**CORS does not protect your API.** Only browsers apply it. Anyone can call your API with `curl`, so you still need authentication and authorization.

## Example

```csharp
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins("https://shop.example.com")
    .WithMethods("GET", "POST")
    .WithHeaders("content-type", "authorization")
    .AllowCredentials()));
```

Accepting any origin **and** credentials would let any site read data as the user. ASP.NET Core rejects `AllowAnyOrigin` with `AllowCredentials`, but a function that accepts every origin has the same effect.

## Likely follow-up

**Do Angular and Razor protect you from XSS?** They encode what they show by default. The risk returns when you avoid it, with `bypassSecurityTrustHtml` or `Html.Raw`. If you must show HTML from a user, clean it with a library made for it.
