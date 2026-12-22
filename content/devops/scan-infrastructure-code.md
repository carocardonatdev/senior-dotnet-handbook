---
title: How do you automate the security of infrastructure as code?
level: mid
summary: Scan the code in the pull request with a tool such as Checkov or Trivy, block the serious findings and enforce the same rules in the cloud. The scanner prevents mistakes, and the policy in the cloud stops what gets past it.
tags: [iac, security, checkov, trivy, devsecops]
related: [devops/infrastructure-as-code, devops/terraform-state-and-secrets, security/supply-chain]
---

One line can make a storage account public. The scanner reads Terraform, CloudFormation, Bicep, Kubernetes files or a Dockerfile, and compares them with hundreds of rules before anything is created.

**Three moments**

1. **On your machine and in the pull request:** Checkov or Trivy, over the code. Cheap and fast.
2. **Over the plan:** the result of `terraform plan` includes the final values of variables and modules, which the code does not show.
3. **In the cloud:** Azure Policy, or service control policies in AWS. They also cover what someone creates by hand.

**Start gradually.** If on the first day there are 400 warnings that block everyone, the team will disable the tool. Block only the critical ones in new code, and reduce the rest over time.

## Example

```yaml
jobs:
  iac-security:
    runs-on: ubuntu-latest
    permissions:
      contents: read
    steps:
      - uses: actions/checkout@v4   # better pinned to a commit
      - run: pip install checkov    # and with a fixed version
      - run: checkov --directory infra --framework terraform --compact
```

```hcl
resource "azurerm_storage_account" "web" {
  #checkov:skip=CKV_AZURE_59:Public website, contains no customer data
  # ...
}
```

An exception goes next to the code, with its reason, and is reviewed in the pull request.

## Likely follow-up

**The scanner passes. Is the infrastructure secure?** Not necessarily. It finds known patterns, but it does not understand your architecture. It will not tell you that a service has more permissions than it needs for its job.

**Which permissions does the pipeline itself have?** Often too many. Use a federated identity, one that only reads for the `plan` in pull requests, and another that can write only from the main branch and with approval.

**What happened to tfsec?** Its functionality moved to Trivy, which also scans images and dependencies.

## Official documentation

- [Checkov](https://www.checkov.io/)
- [Trivy](https://trivy.dev/)
- [Microsoft Security DevOps for GitHub](https://learn.microsoft.com/azure/defender-for-cloud/github-action)
- [Azure Policy overview](https://learn.microsoft.com/azure/governance/policy/overview)
