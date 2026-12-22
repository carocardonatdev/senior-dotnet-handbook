---
title: How do you stop a GraphQL client from bringing down your server with one query?
level: senior
summary: Limit the depth, the size and the estimated cost of each query. If you control the clients, accept only queries registered in advance. Limiting requests per minute is not enough, because one request can be enormous.
tags: [graphql, security, rate-limiting]
related: [api-protocols/graphql-n-plus-one, aspnet-core/rate-limiting, aspnet-core/resource-authorization]
---

In REST you decide what each endpoint costs. In GraphQL the client writes the query, and can ask for customers, their orders, the products of each order and the customers who bought them.

Layers of protection, from strongest to weakest:

1. **Trusted documents.** The client build registers its queries and the server runs only those. Ideal for your own applications, impossible for a public API.
2. **Cost analysis.** Each field has a weight. A query over the limit is rejected before it runs.
3. **Maximum depth, and mandatory pagination** with a maximum page size.
4. **Limits on aliases and batches.** With aliases, one request can try the same login a thousand times.
5. **Timeouts**, for what the others miss.

## Example

```csharp
builder.Services.AddGraphQLServer()
    .AddQueryType<Query>()
    .AddAuthorization()
    .AddMaxExecutionDepthRule(8)
    .ModifyCostOptions(options => options.MaxFieldCost = 1_000)
    .ModifyPagingOptions(options =>
    {
        options.MaxPageSize = 50;
        options.RequirePagingBoundaries = true;
    });
```

## Likely follow-up

**Is it enough to disable introspection?** No. It hides the schema a little, but error messages with suggestions reveal it too. It adds to the other measures and does not replace them.

**Where do you check permissions?** In the business logic, for each object. The same `Order` can be reached by many paths through the graph, and protecting only the first field leaves the others open.

## Official documentation

- [GraphQL: security](https://graphql.org/learn/security/)
- [GraphQL: authorization](https://graphql.org/learn/authorization/)
- [Hot Chocolate: cost analysis](https://chillicream.com/docs/hotchocolate/v15/security/cost-analysis)
