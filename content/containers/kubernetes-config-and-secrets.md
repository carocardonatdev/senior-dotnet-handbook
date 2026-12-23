---
title: How do you give configuration and secrets to an application in Kubernetes?
level: mid
summary: Normal configuration goes in a ConfigMap and passwords in a Secret, both outside the image. A Secret is only encoded in Base64, so protect who can read it or, better, keep the values in Key Vault.
tags: [kubernetes, configmap, secrets, key-vault]
related: [containers/kubernetes-manifests, azure/passwordless-access, security/leaked-secret, aspnet-core/options-pattern]
---

| | ConfigMap | Secret |
| --- | --- | --- |
| For | Addresses, options, levels of logging | Passwords, certificates |
| Format | Text | Base64, which is **not encryption** |
| Who should read it | The team | As few as possible |

They reach the application in two ways:

- **Environment variables:** simple. To see a change you must restart the pod.
- **Files in a volume:** they are updated without a restart, after a short time.

.NET reads both. For variables, `__` replaces `:`.

## Example

```yaml
apiVersion: v1
kind: ConfigMap
metadata: { name: orders-config }
data:
  Inventory__BaseUrl: http://inventory
  Logging__LogLevel__Default: Information
```

```yaml
# In the container of the Deployment
envFrom:
  - configMapRef: { name: orders-config }
env:
  - name: ConnectionStrings__Orders
    valueFrom:
      secretKeyRef: { name: orders-secrets, key: connection-string }
```

**Best of all is to have no secret.** In AKS, *workload identity* gives the pod an identity of Entra ID. With it, `DefaultAzureCredential` connects to Azure SQL or Key Vault without a password. EKS offers the same with IAM roles for pods.

## Likely follow-up

**Can you save the YAML of a Secret in Git?** No. Anyone can decode it. Use External Secrets or the Secrets Store CSI driver, which bring it from Key Vault, or Sealed Secrets, which stores it encrypted.

**You changed the ConfigMap and the app is still the same. Why?** Variables are read when the container starts. Run `kubectl rollout restart deployment orders-api`. Helm and Kustomize can do it automatically by including a hash of the configuration.

**Are Secrets encrypted in the cluster?** It depends on the configuration. By default, Kubernetes stores them without encryption in its database, `etcd`. Managed services encrypt the disk, and allow you to add your own key.

## Official documentation

- [Kubernetes: ConfigMaps](https://kubernetes.io/docs/concepts/configuration/configmap/)
- [Kubernetes: Secrets](https://kubernetes.io/docs/concepts/configuration/secret/)
- [Microsoft Entra Workload ID in AKS](https://learn.microsoft.com/azure/aks/workload-identity-overview)
