---
title: What is method overloading?
level: junior
summary: Defining multiple methods with the same name but different parameter lists, resolved at compile time.
tags: [polymorphism, oop-fundamentals]
related: [oop/method-overriding]
---

Method overloading lets a class define several methods with the same name but different parameter lists (different number, order, or types of parameters). The compiler picks which one to call based on the arguments at the call site — it’s resolved at **compile time**, unlike overriding, which is resolved at **runtime**.

```csharp
public class Logger
{
    public void Log(string message) => Console.WriteLine(message);
    public void Log(string message, Exception ex) => Console.WriteLine($"{message}: {ex.Message}");
    public void Log(int errorCode) => Console.WriteLine($"Error {errorCode}");
}

logger.Log("Started");                       // calls the first overload
logger.Log("Failed", new Exception("oops"));  // calls the second overload
```

Overloading is about offering convenient variations of the *same operation*, not about changing behavior for different subclasses — the method name is shared purely because the operations are conceptually the same action with different inputs.

## Where and how is this used in practice?

The .NET base class library relies heavily on overloading to offer sensible defaults while still allowing full control — `string.Split`, `File.ReadAllText`, and constructors are common examples:

```csharp
public class HttpClientWrapper
{
    public Task<string> GetAsync(string url) => GetAsync(url, CancellationToken.None);

    public Task<string> GetAsync(string url, CancellationToken cancellationToken)
    {
        // full implementation, other overload delegates here
        return Task.FromResult("");
    }
}
```

Callers who don’t care about cancellation can call the simpler overload; callers who do can use the explicit one — both are the “same” operation, just with different levels of control exposed.
