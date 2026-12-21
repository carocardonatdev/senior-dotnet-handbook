---
title: How would you apply ISP when designing a generic repository?
level: mid
summary: Split a monolithic IRepository<T> into role-based pieces — reader, writer, paged-query — so each consumer depends only on the capability it actually uses.
tags: [solid, isp, repository-pattern]
related: [solid/interface-segregation-principle, solid/isp-and-cqrs]
---

A single generic `IRepository<T>` interface bundling `Add`, `Update`, `Delete`, `GetById`, `GetAll`, `GetPaged`, and maybe bulk operations is a textbook fat interface once the codebase has many entity types and many kinds of consumers — a read-only reporting service ends up depending on (and having to fake, in tests) delete and update methods it will never call.

Applying ISP means splitting the generic repository into narrower, role-based interfaces that consumers can mix and match per entity, instead of one interface everyone is forced to implement and depend on in full:

```csharp
public interface IReadRepository<T> { T? GetById(int id); IEnumerable<T> GetAll(); }
public interface IWriteRepository<T> { void Add(T entity); void Update(T entity); void Delete(int id); }
public interface IPagedQueryRepository<T> { IEnumerable<T> GetPage(int pageNumber, int pageSize); }
```

## Where and how is this used in practice?

```csharp
public class ProductRepository : IReadRepository<Product>, IWriteRepository<Product>, IPagedQueryRepository<Product>
{
    public Product? GetById(int id) { /* ... */ return null; }
    public IEnumerable<Product> GetAll() { /* ... */ return []; }
    public void Add(Product entity) { /* ... */ }
    public void Update(Product entity) { /* ... */ }
    public void Delete(int id) { /* ... */ }
    public IEnumerable<Product> GetPage(int pageNumber, int pageSize) { /* ... */ return []; }
}

// A read-only catalog page depends only on the interface it needs.
public class CatalogService
{
    private readonly IReadRepository<Product> _products;
    public CatalogService(IReadRepository<Product> products) => _products = products;
}
```

`ProductRepository` still implements every capability for entities that genuinely need full CRUD, but `CatalogService` — and its unit tests — never see `Add`, `Update`, or `Delete`. For entity types that are truly read-only by design (e.g. an audit log), the repository class simply implements `IReadRepository<T>` alone, with no dead `Add`/`Update` methods to stub out at all.
