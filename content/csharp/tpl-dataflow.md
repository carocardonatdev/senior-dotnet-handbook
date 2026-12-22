---
title: What does TPL Dataflow offer that a Channel does not?
level: senior
summary: Ready-made blocks that connect into a pipeline, each with its own parallelism, limit and batching. A Channel is only the queue between two steps. For one producer and one consumer use a Channel, and for several stages consider Dataflow.
tags: [tpl, dataflow, pipeline, concurrency]
related: [csharp/channels-producer-consumer, csharp/parallel-or-async]
---

Imagine importing files: download, parse, group in blocks of 500 and save. Each stage has a different speed and a different ideal parallelism.

| Block | What it does |
| --- | --- |
| `TransformBlock` | One input, one output |
| `TransformManyBlock` | One input, zero or more outputs |
| `BatchBlock` | Groups items |
| `ActionBlock` | The end of the pipeline |

Three defaults cause most of the problems:

- **Parallelism is 1.** Increase it for each block.
- **Capacity is unlimited.** A slow stage accumulates everything in memory. Set `BoundedCapacity`.
- **Completion is not passed on.** Without `PropagateCompletion`, the last block waits forever.

## Example

```csharp
var link = new DataflowLinkOptions { PropagateCompletion = true };

var download = new TransformBlock<Uri, string>(
    uri => http.GetStringAsync(uri, cancellationToken),
    new() { MaxDegreeOfParallelism = 8, BoundedCapacity = 50, CancellationToken = cancellationToken });
var parse = new TransformManyBlock<string, Product>(
    csv => ParseProducts(csv), new() { BoundedCapacity = 50 });
var batch = new BatchBlock<Product>(500, new() { BoundedCapacity = 2_000 });
var save = new ActionBlock<Product[]>(
    products => SaveAsync(products, cancellationToken), new() { BoundedCapacity = 4 });

download.LinkTo(parse, link);
parse.LinkTo(batch, link);
batch.LinkTo(save, link);

foreach (var uri in uris) await download.SendAsync(uri, cancellationToken);
download.Complete();
await save.Completion;
```

## Likely follow-up

**Why `SendAsync` and not `Post`?** When the block is full, `Post` returns `false` immediately and the item is lost if you do not check. `SendAsync` waits for space.

**What happens if one item fails?** The block enters a failed state and discards the rest. If a bad file should not stop the import, catch the exception inside the delegate and return a result that represents the error.

**Does it replace Service Bus or Kafka?** No. Everything lives in the memory of one process and is lost if it restarts.

## Official documentation

- [Dataflow (Task Parallel Library)](https://learn.microsoft.com/dotnet/standard/parallel-programming/dataflow-task-parallel-library)
- [Walkthrough: creating a dataflow pipeline](https://learn.microsoft.com/dotnet/standard/parallel-programming/walkthrough-creating-a-dataflow-pipeline)
