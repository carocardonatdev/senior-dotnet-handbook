---
title: How would you handle errors consistently across an API?
level: mid
summary: Handle unexpected exceptions in one place, return the standard Problem Details format, and log the full error on the server while the client receives only a safe message and a trace ID.
tags: [errors, problem-details, logging]
related: [csharp/exceptions-for-control-flow, design-patterns/result-or-exception]
---

Without a common approach each endpoint invents its own error shape, and stack traces end up in responses. **Problem Details** is a standard JSON format for HTTP errors, and ASP.NET Core supports it directly.

Separate two kinds of failure:

- **Expected**, like validation or a business rule. Return a `4xx` with details the caller can act on. These are not errors for your alerts.
- **Unexpected**, like a null reference or a lost connection. Return a generic `500` and log everything.

## Example

```csharp
public sealed class GlobalExceptionHandler(
    IProblemDetailsService problems, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception");

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Title = "Something went wrong", Status = 500 }
        });
    }
}

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
app.UseExceptionHandler();
```

## Likely follow-up

**What do you do when the client cancels the request?** An `OperationCanceledException` caused by the caller leaving is not a failure. Handle it separately, so it does not fill the logs or trigger alerts.
