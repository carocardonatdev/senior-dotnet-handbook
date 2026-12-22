---
title: How do you reduce the cold start of a .NET function in AWS Lambda?
level: senior
summary: First do less at startup and give it more memory. Then consider SnapStart, which restores an initialised snapshot, or Native AOT, which starts without compiling. If you need constant milliseconds, pay for provisioned concurrency.
tags: [aws, lambda, cold-start, native-aot]
related: [azure/functions-hosting-plan, aws/aws-for-azure-developers]
---

When there is no free environment, Lambda creates one, loads your code, starts .NET and runs your initialisation. In .NET, much of the time goes to compiling code the first time it is used.

| Option | How it helps | What it costs |
| --- | --- | --- |
| Less code and more memory | More memory also gives more CPU | Little, always start here |
| **SnapStart** (.NET 8 and later) | Restores the state after initialisation | Only published versions, some restrictions |
| **Native AOT** | Already compiled, and uses less memory | Libraries that use reflection may fail |
| **Provisioned concurrency** | Environments always ready | You pay for them even when idle |

SnapStart and provisioned concurrency cannot be combined.

**Be careful with SnapStart:** many environments start from the same snapshot. An identifier, a random seed or a temporary credential created during initialisation would be **the same in all of them**. Create them inside the handler, and check the connections after restoring.

## Example

```csharp
public sealed class Function
{
    // Once per environment: reused between calls
    private static readonly AmazonDynamoDBClient Dynamo = new();

    public async Task<string> HandleAsync(OrderRequest request, ILambdaContext context)
    {
        var requestId = Guid.CreateVersion7(); // here, not in a static field
        context.Logger.LogInformation($"Processing {requestId}");
        // ...
        return requestId.ToString();
    }
}
```

## Likely follow-up

**Do cold starts always matter?** No. In a function that reads from a queue, nobody notices one more second. In an API used by people, look at the 99th percentile.

**A Lambda function opens connections to SQL Server and exhausts them. Why?** Each environment attends one request at a time and has its own pool. A thousand simultaneous requests are a thousand environments. Use RDS Proxy, limit the concurrency or put a queue in between.

**When would you not use Lambda?** With work of more than 15 minutes, constant high traffic, where a container usually costs less, or long connections such as WebSockets managed by your own code.

## Official documentation

- [Improving startup performance with Lambda SnapStart](https://docs.aws.amazon.com/lambda/latest/dg/snapstart.html)
- [.NET 10 runtime in AWS Lambda](https://aws.amazon.com/blogs/compute/net-10-runtime-now-available-in-aws-lambda)
- [Building Lambda functions with C#](https://docs.aws.amazon.com/lambda/latest/dg/lambda-csharp.html)
