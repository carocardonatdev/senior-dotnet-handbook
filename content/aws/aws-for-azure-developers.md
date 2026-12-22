---
title: You know Azure. How would you explain the equivalent AWS services?
level: junior
summary: Lambda is Functions, S3 is Blob Storage, SQS and SNS cover Service Bus, and an IAM role does the work of a managed identity. The ideas transfer, but limits and details change, so check them before designing.
tags: [aws, azure, cloud, iam]
related: [azure/choose-compute, azure/managed-identity, aws/sqs-sns-or-eventbridge]
---

| Need | Azure | AWS |
| --- | --- | --- |
| Functions | Functions | Lambda |
| Containers without a cluster | Container Apps | ECS with Fargate |
| Kubernetes | AKS | EKS |
| Files and objects | Blob Storage | S3 |
| Queue | Service Bus queues, Queue Storage | SQS |
| Publish and subscribe | Service Bus topics | SNS |
| Event routing | Event Grid | EventBridge |
| Event stream | Event Hubs | Kinesis, MSK (Kafka) |
| Relational database | Azure SQL | RDS, Aurora |
| NoSQL | Cosmos DB | DynamoDB |
| Secrets | Key Vault | Secrets Manager, KMS for keys |
| Identity without passwords | Managed identity | IAM role |
| Monitoring | Azure Monitor | CloudWatch |
| Infrastructure as code | Bicep | CloudFormation, CDK |

**Differences to remember**

- AWS has no exact equivalent of a resource group. Work is separated with **accounts** and tags.
- In IAM, everything is denied unless a policy allows it, and an explicit deny always wins.

## Example

```csharp
builder.Services.AddAWSService<IAmazonS3>(); // AWSSDK.Extensions.NETCore.Setup

// No keys in the code: the SDK takes the credentials from the role of the service
await s3.PutObjectAsync(new PutObjectRequest
{
    BucketName = "contoso-invoices",
    Key = $"2026/{invoice.Id}.pdf",
    InputStream = pdf
}, cancellationToken);
```

This is the same idea as `DefaultAzureCredential`.

## Likely follow-up

**You have no professional experience with AWS. What do you say?** The truth, and then what you can contribute: the concepts you have used in production in Azure, the equivalents and something small that you have built in AWS. It is more convincing than exaggerating.

**Would you design an application to work in both clouds?** Only if there is a real requirement. Keep the business logic independent, and accept that queues, identity and monitoring will be specific.

## Official documentation

- [Azure for AWS professionals](https://learn.microsoft.com/azure/architecture/aws-professional/) (it also works in the other direction)
- [AWS SDK for .NET developer guide](https://docs.aws.amazon.com/sdk-for-net/v4/developer-guide/welcome.html)
- [IAM: policy evaluation logic](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html)
