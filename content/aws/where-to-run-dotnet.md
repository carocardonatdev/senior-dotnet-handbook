---
title: Where would you run a .NET API in AWS?
level: mid
summary: ECS with Fargate is a good default for a container that receives constant traffic. Lambda for events and irregular traffic, EKS if the company already uses Kubernetes, and EC2 only when you need control of the machine.
tags: [aws, ecs, fargate, lambda, eks]
related: [azure/choose-compute, aws/lambda-cold-start, containers/what-is-docker]
---

| Service | What you hand over | Similar in Azure | Good for |
| --- | --- | --- | --- |
| Lambda | A function | Functions | Events, irregular traffic |
| ECS with Fargate | A container | Container Apps | APIs and workers |
| EKS | Containers and manifests | AKS | Companies with Kubernetes |
| Elastic Beanstalk | A published application | App Service | Traditional applications |
| EC2 | Everything | Virtual machine | Special requirements |

**The words of ECS:**

- **Task definition:** which image, how much CPU and memory, which variables. It is the recipe.
- **Task:** a running copy of that recipe.
- **Service:** keeps N tasks running and connects them to the load balancer.
- **Fargate:** AWS provides the machines. The alternative is managing your own EC2 instances.

**App Runner** appears in many tutorials as the simple option, but it has not accepted new customers since 30 April 2026. AWS recommends **ECS Express Mode**, which creates the load balancer, HTTPS and scaling for you.

## Example

For an orders API with traffic all day, and an invoice generated for each order:

```text
Internet --> Load balancer --> ECS service (3 tasks, orders API) --> RDS
                                        |
                                        +--> SQS --> Lambda (creates the PDF) --> S3
```

The API is always on, so a container is suitable. Invoices come and go, so Lambda only costs when there is work.

## Likely follow-up

**Lambda or a container for the API?** With few or irregular requests, Lambda is cheaper and needs no maintenance. With constant traffic, a container usually costs less and has no cold starts. Calculate it with real figures.

**ECS or EKS?** ECS is simpler and only exists in AWS. EKS gives you the Kubernetes ecosystem and more work. Without anyone who knows Kubernetes in the team, ECS.

**What is the difference between the two roles of a task?** The *execution role* is used by ECS to download the image and read secrets at startup. The *task role* is used by your code to call AWS. Confusing them is a frequent cause of `AccessDenied`.

## Official documentation

- [Amazon ECS: what is it?](https://docs.aws.amazon.com/AmazonECS/latest/developerguide/Welcome.html)
- [App Runner availability change](https://docs.aws.amazon.com/apprunner/latest/dg/apprunner-availability-change.html)
- [Compute services on Azure and AWS](https://learn.microsoft.com/azure/architecture/aws-professional/compute)
