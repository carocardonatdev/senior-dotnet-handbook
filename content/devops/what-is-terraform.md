---
title: How does Terraform work, and what do init, plan and apply do?
level: junior
summary: You describe the infrastructure you want in .tf files. init downloads what is needed, plan shows the changes and apply makes them. Terraform remembers what it created in a file called the state.
tags: [terraform, iac, hcl]
related: [devops/infrastructure-as-code, devops/terraform-state-and-secrets, devops/ci-cd-pipeline]
---

It is **declarative**: you do not write the steps, but the result. If you ask for a storage account and it already exists the same, it does nothing.

| Command | What it does |
| --- | --- |
| `terraform init` | Downloads the providers and connects to the state |
| `terraform fmt` and `validate` | Format and syntax |
| `terraform plan` | Shows what would change, without touching anything |
| `terraform apply` | Makes the changes |
| `terraform destroy` | Deletes everything it manages |

| Word | Meaning |
| --- | --- |
| Provider | The plugin for a platform: `azurerm`, `aws` |
| Resource | Something that Terraform creates and manages |
| Data source | Something that exists already and is only read |
| Variable and output | The input and the result |
| Module | A reusable group of resources, like a method |
| State | The record of what was created |

**How to read a plan:** `+` creates, `~` modifies, `-` deletes and **`-/+` deletes and creates again**. The last one on a database is an alarm signal.

## Example

```hcl
terraform {
  required_providers {
    azurerm = { source = "hashicorp/azurerm", version = "~> 4.0" }
  }
}

provider "azurerm" {
  features {}
  subscription_id = var.subscription_id
}

variable "subscription_id" { type = string }

variable "environment" { type = string }

resource "azurerm_resource_group" "orders" {
  name     = "rg-orders-${var.environment}"
  location = "eastus2"
}

resource "azurerm_storage_account" "files" {
  name                     = "stcontosoorders${var.environment}"
  resource_group_name      = azurerm_resource_group.orders.name # order is deduced from this
  location                 = azurerm_resource_group.orders.location
  account_tier             = "Standard"
  account_replication_type = "ZRS"
}
```

You do not say which goes first. By using the name of the group, the account depends on it, and Terraform works out the order.

## Likely follow-up

**How do you manage several environments?** With the same modules and different values, and a separate state for each environment. That way an error in development does not reach production.

**What is OpenTofu?** An open source version that was born when Terraform changed its licence in 2023. The language is almost the same.

**How is it different from Ansible?** Terraform creates infrastructure. Ansible mainly configures machines that already exist. They are sometimes used together.

## Official documentation

- [Terraform: introduction](https://developer.hashicorp.com/terraform/intro)
- [Get started with Terraform on Azure](https://developer.hashicorp.com/terraform/tutorials/azure-get-started)
- [Terraform on Azure](https://learn.microsoft.com/azure/developer/terraform/overview)
