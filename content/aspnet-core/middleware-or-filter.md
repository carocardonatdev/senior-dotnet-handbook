---
title: When do you use middleware and when a filter?
level: mid
summary: Use middleware for concerns that apply to any request, such as logging or compression. Use a filter when you need what the framework already knows about the endpoint, like its bound arguments or its result.
tags: [middleware, filters, cross-cutting]
related: [aspnet-core/middleware-order]
---

Middleware works with the raw `HttpContext` and also sees requests that match no endpoint. Filters run later, around the action or handler, once model binding is done.

| Need | Choice |
| --- | --- |
| Correlation ID on every response | Middleware |
| Turning exceptions into a standard error | Exception handler middleware |
| Validating the request model | Filter |
| A rule for a few endpoints | Filter |

Controllers use action, resource, result and exception filters. Minimal APIs use endpoint filters.

## Example

```csharp
public sealed class ValidationFilter<T>(IValidator<T> validator) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var model = context.Arguments.OfType<T>().First();
        var result = await validator.ValidateAsync(model);

        return result.IsValid
            ? await next(context)
            : TypedResults.ValidationProblem(result.ToDictionary());
    }
}
```

## Likely follow-up

**Would you put business rules in a filter?** No. A rule hidden there does not run when the same operation starts from a queue or a scheduled job. Filters are for concerns of the HTTP layer.
