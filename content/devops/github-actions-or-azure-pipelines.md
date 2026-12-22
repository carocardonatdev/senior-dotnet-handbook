---
title: How do GitHub Actions and Azure Pipelines compare?
level: mid
summary: Both run YAML with jobs and steps, and you can build the same pipeline in either. Actions fits best if the code is in GitHub. Azure Pipelines offers more detailed control of environments and approvals. The names change more than the ideas.
tags: [github-actions, azure-devops, ci-cd, pipelines]
related: [devops/ci-cd-pipeline, devops/release-strategies, azure/passwordless-access]
---

| Idea | GitHub Actions | Azure Pipelines |
| --- | --- | --- |
| Location | `.github/workflows/*.yml` | `azure-pipelines.yml` |
| Large phases | Jobs with `needs` | `stages` |
| Reusable piece | Action, reusable workflow | Task, template |
| Machine | Runner | Agent |
| Access to the cloud | OpenID Connect | Service connection |
| Production control | Environment with reviewers | Environment with approvals and checks |
| Shared variables | Secrets and variables | Variable groups, linked to Key Vault |

In both, the **approval is configured in the environment and not in the YAML**. This is intentional: whoever edits the pipeline cannot remove it.

**Without stored passwords.** Both can obtain a temporary token with a federated identity. The cloud trusts a specific repository and environment, so there is no secret to leak.

## Example

```yaml
# Azure Pipelines
stages:
  - stage: Build
    jobs:
      - job: Build
        pool: { vmImage: ubuntu-latest }
        steps:
          - script: dotnet test -c Release
          - script: dotnet publish src/Api -c Release -o $(Build.ArtifactStagingDirectory)
          - publish: $(Build.ArtifactStagingDirectory)
            artifact: api

  - stage: Production
    dependsOn: Build
    condition: and(succeeded(), eq(variables['Build.SourceBranch'], 'refs/heads/main'))
    jobs:
      - deployment: Deploy
        environment: production        # approvals are configured here, in the portal
        pool: { vmImage: ubuntu-latest }
        strategy:
          runOnce:
            deploy:
              steps:                    # the artifact is downloaded automatically
                - task: AzureWebApp@1
                  inputs:
                    azureSubscription: production-connection
                    appName: orders-api
                    package: $(Pipeline.Workspace)/api
```

## Likely follow-up

**What is a deployment job?** A job linked to an environment. It keeps the history of what was deployed there, and supports the `runOnce`, `rolling` and `canary` strategies.

**What risk does using third-party actions have?** They run with access to your code and your token. Pin them to a commit and not to a tag, which can be moved, and give the token the minimum permissions.

**How do you avoid copying the same YAML into thirty repositories?** With reusable workflows or templates in a central repository, with a version.

## Official documentation

- [Azure Pipelines: deployment jobs](https://learn.microsoft.com/azure/devops/pipelines/process/deployment-jobs)
- [Azure Pipelines: approvals and checks](https://learn.microsoft.com/azure/devops/pipelines/process/approvals)
- [GitHub Actions documentation](https://docs.github.com/actions)
