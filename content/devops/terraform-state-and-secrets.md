---
title: What is the Terraform state, and why must you protect it?
level: senior
summary: It is the record that links your code to the real resources. It can contain passwords in plain text, and two people writing at once can damage it. Store it remotely, encrypted, with locking and restricted access.
tags: [terraform, state, cloudformation, secrets, iac]
related: [devops/infrastructure-as-code, devops/scan-infrastructure-code, security/leaked-secret]
---

Terraform compares three things: your code, the **state** and reality. Without the state, it would not know that `azurerm_mssql_server.main` is that specific server, and would try to create another.

**Rules for the state**

- **Never in Git.** It is stored in Blob Storage, S3 or HCP Terraform.
- **With locking**, so that two executions do not write at once.
- **Encrypted, with versions and few people with access.** Whoever reads the state can read your secrets.
- **Divided** by environment and by component. An error in development should not be able to touch production.

**`sensitive = true` only hides the value on the screen.** It is still written to the state. To avoid that there are **ephemeral** values (Terraform 1.10) and **write-only** arguments (1.11), which are used and not stored.

**CloudFormation** does not have this problem in the same way: AWS keeps the state of each *stack*, shows the changes with a *change set* and rolls back if something fails. In exchange, it is mainly for AWS.

## Example

```hcl
terraform {
  required_version = ">= 1.11"
  backend "azurerm" {                # locks with a lease on the blob
    resource_group_name  = "rg-terraform"
    storage_account_name = "stcontosotfstate"
    container_name       = "state"
    key                  = "orders/production.tfstate"
    use_azuread_auth     = true
  }
}

ephemeral "random_password" "sql" { length = 32 }

resource "azurerm_key_vault_secret" "sql" {
  name             = "sql-password"
  key_vault_id     = azurerm_key_vault.main.id
  value_wo         = ephemeral.random_password.sql.result # does not reach the state
  value_wo_version = 1                                    # increase it to rotate
}
```

Better still is not to have a password: use a managed identity.

## Likely follow-up

**A resource already exists, created by hand. How do you bring it in?** With an `import` block and `terraform plan`, until the plan proposes no changes.

**The plan says "must be replaced" on the database. What do you do?** Stop. Some property cannot be changed without recreating it, and the data would be lost. Find out which one, and protect the resource with `prevent_destroy`.

**A pipeline was cancelled and the state is locked. What now?** Make sure that nobody is running it, and then use `force-unlock`. Doing it without checking is how a state gets damaged.

## Official documentation

- [Terraform: manage sensitive data](https://developer.hashicorp.com/terraform/language/state/sensitive-data)
- [Terraform: azurerm backend](https://developer.hashicorp.com/terraform/language/backend/azurerm)
- [AWS CloudFormation: change sets](https://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/using-cfn-updating-stacks-changesets.html)
