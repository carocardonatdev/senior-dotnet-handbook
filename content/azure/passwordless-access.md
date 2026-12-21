---
title: How should an app in Azure connect to other services without storing secrets?
level: mid
summary: Give the app a managed identity, grant that identity only the roles it needs, and let DefaultAzureCredential obtain tokens. There is no password to store or rotate.
tags: [managed-identity, security, key-vault]
---

A managed identity is an identity in Microsoft Entra ID whose credentials Azure creates and rotates. The app requests a token at run time and the target service checks its role assignments.

- **System-assigned** identities live and die with one resource.
- **User-assigned** identities are independent, so several resources can share one and roles can be granted before the app is deployed.

Key Vault is still the right place for secrets you cannot avoid, such as a third-party API key. The app reads them with the same identity.

## Example

```csharp
var credential = new DefaultAzureCredential();

builder.Services.AddSingleton(
    new ServiceBusClient("my-namespace.servicebus.windows.net", credential));
```

The same code works locally, where the credential comes from your Azure CLI or Visual Studio sign-in.

## Likely follow-up

**Would you use `DefaultAzureCredential` in production?** It is convenient because it tries several sources in order. In production a specific credential such as `ManagedIdentityCredential` is more predictable and easier to troubleshoot.
