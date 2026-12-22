---
title: How do users, roles and policies work in AWS IAM?
level: junior
summary: A policy is a document that says what is allowed. A role is an identity that a service or person takes on temporarily, with temporary credentials. Applications use roles, never permanent keys.
tags: [aws, iam, security, roles]
related: [aws/aws-for-azure-developers, azure/managed-identity, azure/passwordless-access]
---

| Concept | What it is | Similar in Azure |
| --- | --- | --- |
| Policy | JSON with permitted actions and resources | Role definition in RBAC |
| Role | An identity that is taken on for a while | Managed identity |
| User | A permanent identity with its own keys | A user, or a service principal with a secret |
| Trust policy | Who can take on the role | Federated credentials |

**A name that confuses:** in Azure, a "role" is a set of permissions. In AWS, a **role is an identity**, and the permissions are in its policies.

A role has two parts. The *trust policy* says **who** can use it, for example the Lambda service. The *permissions policy* says **what** they can do with it.

**How it decides:** everything is denied at the start. An `Allow` opens it, and an explicit `Deny` always wins.

## Example

```json
{
  "Version": "2012-10-17",
  "Statement": [{
    "Effect": "Allow",
    "Action": ["s3:GetObject", "s3:PutObject"],
    "Resource": "arn:aws:s3:::contoso-invoices/2026/*"
  }]
}
```

It can read and write invoices from 2026, and nothing else. It cannot delete, or see other buckets. In the code you do not configure anything, because the SDK finds the credentials of the role:

```csharp
var s3 = new AmazonS3Client();
```

An **ARN** is the unique name of a resource in AWS, like the resource ID in Azure.

## Likely follow-up

**What is wrong with an access key in `appsettings.json`?** It does not expire and works from anywhere. If it reaches a repository, someone can use it within minutes. A role gives temporary credentials that renew themselves.

**You receive `AccessDenied`. Where do you look?** Which identity is making the call (`aws sts get-caller-identity`), whether its policy includes that action and that ARN, and whether something else denies it, such as the policy of the bucket or of the organisation.

## Official documentation

- [How IAM works](https://docs.aws.amazon.com/IAM/latest/UserGuide/intro-structure.html)
- [Security best practices in IAM](https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html)
