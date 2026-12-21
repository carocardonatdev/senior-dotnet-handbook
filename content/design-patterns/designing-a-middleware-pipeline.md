---
title: How would you design a plugin/middleware pipeline (like ASP.NET Core's) using design patterns?
level: senior
summary: A middleware pipeline combines Chain of Responsibility (each stage decides whether to handle or forward) with Decorator (each stage wraps the next), built by a fluent Builder that assembles the chain once at startup.
tags: [design-patterns, middleware, chain-of-responsibility, decorator]
related: [design-patterns/chain-of-responsibility-pattern, design-patterns/decorator-vs-proxy-vs-adapter, design-patterns/builder-pattern]
---

A middleware pipeline like ASP.NET Core’s is a composition of three patterns, each solving one piece of the design:

- **Chain of Responsibility** for the core execution shape — each middleware component receives a request and a reference to “the next thing in the pipeline,” and decides whether to handle the request itself, pass it along, or both. No middleware component knows how many components come after it or what they do.
- **Decorator**, layered on top of that same shape — because each middleware typically calls `next()` and then does additional work *after* the inner call returns (logging the response, adding a response header), the pipeline behaves like a stack of decorators wrapping the final request handler, not just a one-directional chain. This is what makes “short-circuiting” (some middleware chooses not to call `next()` at all, e.g. an authentication failure) and “wrapping” (work both before and after the inner call) both possible with the same structure.
- **Builder**, for pipeline construction — the fluent `app.Use(...)` / `app.UseMiddleware<T>()` chain assembles the pipeline once, at startup, in a readable, incremental way, exactly like the Builder pattern’s fluent chain-then-`Build()` shape, except here “building” produces a callable delegate chain rather than one object.

The core building block is a single delegate type representing “a step that takes a context and the next step, and returns a task” — everything else is composition of that one shape.

## Where and how is this used in practice?

```csharp
public delegate Task RequestDelegate(HttpContext context);
public delegate RequestDelegate Middleware(RequestDelegate next);

public class Pipeline
{
    private readonly List<Middleware> _middlewares = new();

    // Builder-style fluent registration.
    public Pipeline Use(Middleware middleware) { _middlewares.Add(middleware); return this; }

    public RequestDelegate Build(RequestDelegate finalHandler)
    {
        // Compose right-to-left: each middleware WRAPS the one built so far — Decorator stacking.
        RequestDelegate pipeline = finalHandler;
        for (int i = _middlewares.Count - 1; i >= 0; i--)
            pipeline = _middlewares[i](pipeline);
        return pipeline;
    }
}

// Usage:
var app = new Pipeline()
    .Use(next => async ctx => { Console.WriteLine("Before logging"); await next(ctx); Console.WriteLine("After logging"); })
    .Use(next => async ctx => { if (!ctx.IsAuthenticated) return; await next(ctx); }) // Can short-circuit.
    .Build(finalHandler: ctx => Task.CompletedTask);
```

Each registered middleware is a Chain of Responsibility link that can forward or short-circuit, composed like nested Decorators (work runs both before and after the inner call), assembled by a Builder-style fluent registration — which is exactly why ASP.NET Core’s actual middleware pipeline, stripped of its production-grade error handling and DI integration, has this same three-pattern shape underneath.
