---
title: Why does GraphQL cause N+1 queries, and how does a DataLoader solve it?
level: mid
summary: Each field is resolved on its own, so a list of 50 products asks for its brand 50 times. A DataLoader collects the keys requested by all of them and loads them with one query.
tags: [graphql, dataloader, performance, hot-chocolate]
related: [data-access/n-plus-one, api-protocols/graphql-protection]
---

A client asks for 50 products and the name of each brand. The resolver of `brand` runs once per product, and knows nothing about the other 49. The result is 1 + 50 queries.

You cannot fix it with an `Include`, because the server does not know in advance which fields each client will request.

A **DataLoader** sits between the resolvers and the database:

1. Each resolver asks for a key, and waits.
2. The DataLoader gathers the keys and removes duplicates.
3. It runs one query with `WHERE Id IN (...)` and gives each resolver its result.

It also remembers what it loaded, but **only during that request**. It is not a cache shared between users.

## Example

```csharp
// Hot Chocolate generates IBrandByIdDataLoader from this method
internal static class BrandDataLoaders
{
    [DataLoader]
    public static Task<Dictionary<int, Brand>> GetBrandByIdAsync(
        IReadOnlyList<int> ids, CatalogContext db, CancellationToken cancellationToken) =>
        db.Brands.Where(b => ids.Contains(b.Id)).ToDictionaryAsync(b => b.Id, cancellationToken);
}

[ObjectType<Product>]
public static partial class ProductNode
{
    public static Task<Brand?> GetBrandAsync([Parent] Product product,
        IBrandByIdDataLoader brandById, CancellationToken cancellationToken) =>
        brandById.LoadAsync(product.BrandId, cancellationToken);
}
```

## Likely follow-up

**What about one-to-many, such as the reviews of each product?** Use a group DataLoader. Each key returns a list instead of one value.

**Could several resolvers share one `DbContext`?** Resolvers can run in parallel and `DbContext` does not support that. Give each fetch its own scope, or use a context factory.

## Official documentation

- [Hot Chocolate: DataLoader](https://chillicream.com/docs/hotchocolate/v15/fetching-data/dataloader)
- [GraphQL: performance](https://graphql.org/learn/performance/)
