---
title: Design a system used by 500 companies, where none can see another's data.
level: senior
summary: Choose between a shared database, one per customer or a mix, according to isolation needs and cost. Then enforce the tenant in one central place, because one forgotten filter is a data leak.
tags: [multi-tenancy, isolation, security]
related: [aspnet-core/resource-authorization, azure/cosmos-partition-key]
---

| Model | Isolation | Cost | Operation |
| --- | --- | --- | --- |
| Shared tables with `TenantId` | Low | Low | Simple, one migration |
| One database per customer | High | Higher | 500 migrations and backups |
| Mixed | By customer | Medium | Large or regulated ones apart |

A reasonable beginning is shared tables, designed so that a customer **can be moved** to its own database: all tables have `TenantId`, and the connection is chosen by tenant.

**Enforcing isolation in layers**

1. The tenant comes from the token, never from a parameter in the request.
2. A global query filter in EF Core adds it to every query.
3. Row-level security in SQL Server, as a second barrier if the code forgets.
4. `TenantId` in cache keys, file paths, messages and logs.
5. An automatic test that tries to read another tenant's data on every endpoint.

## Example

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Invoice>().HasQueryFilter(i => i.TenantId == _tenant.Id);
    modelBuilder.Entity<Invoice>().HasIndex(i => new { i.TenantId, i.CreatedAt });
}
```

`_tenant` is a field of the context, so its value is read in each query.

## Likely follow-up

**One customer uses half of the resources. What do you do?** Limits per tenant on requests and simultaneous jobs, metrics by tenant to see it, and the possibility of moving that customer to its own resources. It is known as the noisy neighbour problem.

**What does the filter not protect?** Raw SQL that does not go through a filtered entity, background jobs without a user, and any use of `IgnoreQueryFilters`. Review those three cases especially.
