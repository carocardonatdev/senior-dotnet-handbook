---
title: When would you use IAsyncEnumerable<T> instead of Task<List<T>>?
level: mid
summary: When the results arrive over time or are too many to hold in memory. The caller processes each item as it arrives instead of waiting for the full list.
tags: [async, iasyncenumerable, streaming]
related: [csharp/what-is-deferred-execution, csharp/what-is-cancellationtoken]
---

With `Task<List<T>>` nothing is available until everything has been loaded, and all of it is in memory at once. `IAsyncEnumerable<T>` combines `await` with `yield return`: it gets one item, hands it over and continues when the caller asks for the next.

Good fits are large exports, paged external APIs and messages that arrive continuously. For a page of twenty rows a list is simpler.

## Example

```csharp
public async IAsyncEnumerable<Customer> GetAllAsync(
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
{
    string? next = "customers?page=1";
    while (next is not null)
    {
        var page = await _client.GetPageAsync(next, cancellationToken);
        foreach (var customer in page.Items)
        {
            yield return customer;
        }

        next = page.NextUrl;
    }
}

await foreach (var customer in GetAllAsync(cancellationToken))
{
    await ExportAsync(customer, cancellationToken);
}
```

## Likely follow-up

**What is the risk when streaming from EF Core?** The connection stays open while you process the items. If each one is slow, you hold a connection from the pool for the whole time. Reading in batches is often the better balance.
