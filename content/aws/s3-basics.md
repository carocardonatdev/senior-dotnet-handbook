---
title: What is Amazon S3, and how do you let a user upload a large file safely?
level: junior
summary: S3 stores objects in buckets, like Blob Storage. For uploads, the API creates a presigned URL that is valid for a few minutes, and the browser sends the file directly to S3 without passing through your server.
tags: [aws, s3, storage, presigned-url]
related: [aws/iam-basics, aws/aws-for-azure-developers, system-design/file-processing]
---

| S3 | Blob Storage |
| --- | --- |
| Bucket | Container |
| Object | Blob |
| Key | Blob name |
| Presigned URL | SAS token |
| Storage class (Standard, Glacier) | Access tier (Hot, Archive) |

It is not a file system. A key such as `2026/12/invoice.pdf` is only a name with slashes, and the folders in the console are an illusion.

**What you should know**

- The name of a bucket is normally unique across all AWS customers.
- New buckets block public access. Leave it like that.
- After a write, a read returns the new version.
- *Lifecycle* rules move or delete old objects automatically.

## Example

```csharp
app.MapPost("/uploads", async (IAmazonS3 s3) =>
{
    var key = $"incoming/{Guid.CreateVersion7()}.pdf"; // our name, not the user's

    var url = await s3.GetPreSignedURLAsync(new GetPreSignedUrlRequest
    {
        BucketName = "contoso-uploads",
        Key = key,
        Verb = HttpVerb.PUT,
        ContentType = "application/pdf",
        Expires = DateTime.UtcNow.AddMinutes(5)
    });

    return Results.Ok(new { key, url });
}).RequireAuthorization();
```

When the file arrives, S3 can notify a queue or a Lambda function, which checks it before anyone uses it.

## Likely follow-up

**Why not receive the file in the API?** It works for small files. With large ones, each upload occupies memory, bandwidth and a connection of your server for minutes.

**Can you trust the file because you signed the URL?** No. The URL says where and until when, but not what is inside. Check the real type and the size, and scan it before moving it out of `incoming`.

## Official documentation

- [What is Amazon S3?](https://docs.aws.amazon.com/AmazonS3/latest/userguide/Welcome.html)
- [Presigned URLs](https://docs.aws.amazon.com/AmazonS3/latest/userguide/using-presigned-url.html)
