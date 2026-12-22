---
title: What is GraphQL, and what are a schema, a query, a mutation and a resolver?
level: junior
summary: It is a query language for APIs. The client asks for exactly the fields it needs, in one request, and the server answers with that shape. The schema says what can be requested, and resolvers obtain each field.
tags: [graphql, schema, resolver]
related: [api-protocols/choose-api-style, api-protocols/graphql-n-plus-one, api-protocols/graphql-protection]
---

In REST, a screen with an order, its customer and its products may need three calls, and each one returns fields you do not use. In GraphQL you describe what you want, and receive it in one.

| Term | Meaning |
| --- | --- |
| Schema | The contract: types, fields and which are required |
| Query | Read |
| Mutation | Change something |
| Subscription | Receive updates, usually through WebSocket |
| Resolver | The code that obtains one field |

There is usually **one endpoint**, `/graphql`, and requests are sent with `POST`.

In the schema, `String!` means that the value is never null, and `[Line!]!` is a list that always exists and contains no nulls.

## Example

```graphql
query {
  order(id: "81") {
    status
    customer { name }
    lines { quantity product { name } }
  }
}
```

```csharp
// Hot Chocolate, the most widely used library in .NET
builder.Services.AddGraphQLServer().AddQueryType<Query>();
app.MapGraphQL();

public sealed class Query
{
    public Task<Order?> GetOrder(string id, OrderService orders, CancellationToken cancellationToken) =>
        orders.FindAsync(id, cancellationToken); // becomes the field "order"
}
```

## Likely follow-up

**How are errors reported?** The response has a `data` part and an `errors` part, and both can be present. A field can fail while the rest arrives, often with a status of `200`. The client must look at `errors`, and so must your monitoring.

**Which disadvantages would you mention?** HTTP caching is more difficult, a client can write a very expensive query, and N+1 appears easily. For a simple API with one client, REST is less work.

**Is GraphQL a database?** No. It is a layer in front of your services. The data can come from SQL Server, another API or a file.

## Official documentation

- [Introduction to GraphQL](https://graphql.org/learn/)
- [Schemas and types](https://graphql.org/learn/schema/)
- [Hot Chocolate documentation](https://chillicream.com/docs/hotchocolate/v15)
