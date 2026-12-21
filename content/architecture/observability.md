---
title: A request fails somewhere across six services. How do you find out where?
level: senior
summary: With distributed tracing. Every service propagates the same trace ID, so you can open one request and see each call, its duration and its error. Logs with that ID then give the detail.
tags: [observability, tracing, opentelemetry]
related: [azure/production-incident, aspnet-core/error-handling]
---

The three signals answer different questions:

- **Metrics:** is something wrong? They are cheap and good for alerts.
- **Traces:** where is it wrong?
- **Logs:** why is it wrong?

The trace travels in the `traceparent` HTTP header, and .NET handles it automatically for `HttpClient` and ASP.NET Core. With messages you need to check that the context travels in the properties of the message, because that is where traces usually break.

**OpenTelemetry** is the standard. You instrument once and can send the data to Application Insights or any other compatible tool.

## Example

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource("Orders"))
    .UseOtlpExporter();

private static readonly ActivitySource Source = new("Orders");

using var activity = Source.StartActivity("CalculateDiscount");
activity?.SetTag("order.items", order.Lines.Count);
```

## Likely follow-up

**Do you keep every trace?** With high traffic it is too expensive. Sample a percentage, but keep errors and slow requests. That decision requires seeing the complete trace first, which is known as tail sampling.

**What should an alert measure?** What the user suffers, such as error rate and latency at a high percentile. High CPU on its own is not a problem that deserves waking someone up.
