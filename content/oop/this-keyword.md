---
title: What is this/self in an object?
level: junior
summary: A reference an object holds to itself, used to disambiguate members and to pass or return the current instance.
tags: [oop-fundamentals, classes]
related: [oop/what-is-a-constructor]
---

`this` (called `self` in some languages, like Python) is an implicit reference every instance method has to the specific object it was called on. It’s mainly used to:

1. Disambiguate between a field and a parameter/local variable that share the same name.
2. Pass the current object as an argument to another method.
3. Return the current instance, to enable method chaining (a fluent API).

```csharp
public class Person
{
    private string name;

    public Person(string name)
    {
        this.name = name;   // "this.name" is the field; "name" alone is the parameter
    }
}
```

Without `this.name`, the assignment `name = name` would just assign the parameter to itself and leave the field untouched — `this` resolves the ambiguity explicitly.

## Where and how is this used in practice?

Fluent builder-style APIs rely on `this` to chain calls, since each method returns the current instance:

```csharp
public class QueryBuilder
{
    private readonly List<string> _filters = new();

    public QueryBuilder Where(string filter)
    {
        _filters.Add(filter);
        return this;   // enables chaining
    }
}

var query = new QueryBuilder()
    .Where("status = 'active'")
    .Where("age > 18");
```

Each `Where` call returns `this`, so the next call runs on the same object — that’s the mechanism behind virtually every fluent API in .NET, from LINQ-style builders to `HttpRequestMessage` configuration helpers.
