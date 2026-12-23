---
title: Users are signed out after every deployment, or when the app runs on several instances. Why?
level: senior
summary: The keys that encrypt the cookies are not shared or are lost on restart. Store the Data Protection keys in a common place, protect them with Key Vault and set the same application name on every instance.
tags: [data-protection, cookies, aspnet-core, key-vault]
related: [security/encryption-layers, azure/deployment-slots, containers/docker-for-dotnet]
---

ASP.NET Core encrypts authentication cookies and antiforgery tokens with **Data Protection**. Its keys are created automatically and, if you configure nothing, their location depends on where the app runs.

- **In a container** they are written inside it, and disappear with it.
- **On several servers**, each one can have its own. A cookie created by A means nothing to B.
- **In App Service** they are shared by the instances of one slot, **but not between slots**. After a swap, the previous cookies are no longer valid.

Keys last 90 days and rotate by themselves. The old ones are kept so that data already encrypted can still be read, so do not delete them.

## Example

```csharp
builder.Services.AddDataProtection()
    .SetApplicationName("orders-web")
    .PersistKeysToAzureBlobStorage(new Uri(blobUri), credential)
    .ProtectKeysWithAzureKeyVault(new Uri(keyVaultKeyId), credential);
```

The last line is not decoration. When you choose where to store the keys, the framework **stops encrypting them at rest** unless you say how.

You can also use it for your own short-lived data:

```csharp
var protector = provider.CreateProtector("password-reset").ToTimeLimitedDataProtector();
var token = protector.Protect(userId, lifetime: TimeSpan.FromMinutes(30));
```

## Likely follow-up

**What is the text passed to `CreateProtector` for?** It is the *purpose*, and it isolates uses. A token created for "password-reset" cannot be used where "email-confirmation" is expected, even with the same key.

**Would you use it to encrypt data in the database for years?** No. It is designed for temporary data. For long-term storage, manage the keys explicitly with Key Vault.

**Do APIs with JWT have this problem?** Not with the token, which is validated with the public key of the provider. It affects cookies, antiforgery and the state of the OpenID Connect login.

## Official documentation

- [Configure ASP.NET Core Data Protection](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview)
- [Key management and lifetime](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/default-settings)
- [Key storage providers](https://learn.microsoft.com/aspnet/core/security/data-protection/implementation/key-storage-providers)
