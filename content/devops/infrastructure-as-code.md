---
title: Why describe infrastructure as code, and would you choose Bicep or Terraform?
level: mid
summary: Because it can be reviewed, repeated and recovered. Bicep is simpler if everything is in Azure. Terraform makes sense with several clouds or when the team already knows it.
tags: [iac, bicep, terraform]
related: [devops/ci-cd-pipeline, azure/passwordless-access]
---

Clicking in the portal leaves no record. Six months later nobody knows why production has a different setting from staging. With code, a change is a pull request, and creating another environment is a matter of parameters.

| | Bicep | Terraform |
| --- | --- | --- |
| Reach | Azure | Many providers |
| State | Azure itself | A file that must be stored and locked |
| New Azure features | Available immediately | May take a little longer |

In both, look at the plan before applying it. It shows what will be created, changed or **deleted**, and the last one deserves special attention.

## Example

```bicep
param location string = resourceGroup().location

resource storage 'Microsoft.Storage/storageAccounts@2023-05-01' = {
  name: 'orders${uniqueString(resourceGroup().id)}'
  location: location
  sku: { name: 'Standard_ZRS' }
  kind: 'StorageV2'
  properties: {
    minimumTlsVersion: 'TLS1_2'
    allowBlobPublicAccess: false
  }
}
```

## Likely follow-up

**Someone changed something by hand in production. What do you do?** Compare reality with the code (`what-if` in Bicep, `plan` in Terraform). If the change was right, add it to the code. If not, apply the code. Afterwards, restrict who can change production from the portal.
