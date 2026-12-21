---
title: What is Managed Identity in Azure?
level: mid
summary: Secret-free authentication between Azure resources.
tags: [security, identity, azure-ad]
related: []
---

Managed Identity is an identity automatically managed by Azure AD, tied to a resource (a Function App, an App Service, a VM, etc.), that lets it authenticate against other Azure services **without needing to store secrets, connection strings, or API keys** in code or configuration. Azure handles creating, rotating, and protecting the credentials behind the scenes.

There are two types: **System-assigned** (tied to the lifecycle of a single resource) and **User-assigned** (an independent identity you can attach to several resources).

## Where and how is this used in practice?

A typical case: an Azure Function that needs to read secrets from a Key Vault. Instead of storing the Key Vault’s connection string in `local.settings.json` or environment variables (risking it leaking into a repository), you enable a Managed Identity on the Function and grant it read access to that specific Key Vault:

```csharp
var client = new SecretClient(
    new Uri("https://my-keyvault.vault.azure.net/"),
    new DefaultAzureCredential());

var secret = await client.GetSecretAsync("DbConnectionString");
```

`DefaultAzureCredential` automatically detects the Managed Identity in production (and uses your Azure CLI session locally), so the same code works in both environments without ever handling a secret manually.
