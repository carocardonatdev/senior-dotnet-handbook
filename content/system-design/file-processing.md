---
title: Design a system where customers upload CSV files with millions of rows.
level: senior
summary: Upload directly to storage, process in the background in blocks, and record progress so that it can continue after a failure. The customer sees the status and gets a report of the rejected rows.
tags: [blob-storage, batch, queues]
related: [data-access/bulk-updates, azure/durable-functions-replay]
---

**Requirements to clarify:** maximum size, time allowed, whether an invalid row cancels the whole file, whether the same file can be uploaded twice.

**Flow**

1. The API creates an import record and returns a temporary address to upload **directly** to Blob Storage. The file does not go through your servers.
2. When the upload ends, an event puts a message in a queue.
3. A worker reads the file as a stream, without loading it into memory, and divides it into blocks of 5,000 rows.
4. Each block is validated and saved in one transaction, together with the number of the block.
5. The final status and a file with the rejected rows and their reason are published.

**Decisions that matter**

- **Resuming.** Since the block number is saved with the data, a restarted worker skips the finished ones and does not duplicate anything.
- **Isolation.** A customer with a 10 GB file should not block the small ones. Limit the simultaneous blocks per customer.
- **Security.** Limit the size and type, scan for malware and never trust the file name.

## Likely follow-up

**A block always fails. Do you retry forever?** No. After several attempts, mark it as failed and continue with the others. Report the result as "completed with errors", with enough detail to correct it.

**The customer wants all or nothing. What changes?** Load everything into a staging table and validate it there. If it is correct, move it in one step. It needs more space, and the final step must be fast.
