---
title: How do you build a good Docker image for a .NET application?
level: mid
summary: Use a multi-stage build: compile with the SDK image and copy only the result to the smaller runtime image. Restore packages in a separate layer, and do not run as root.
tags: [docker, containers, dotnet]
related: [azure/choose-compute, aspnet-core/health-checks]
---

The final image does not need the compiler or your source code. A smaller image downloads faster, which shortens scaling, and has fewer components with vulnerabilities.

**Layers are cached from top to bottom.** If you copy only the project files and restore before copying the code, changing a class does not download all the packages again.

## Example

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Orders.Api/Orders.Api.csproj src/Orders.Api/
RUN dotnet restore src/Orders.Api
COPY . .
RUN dotnet publish src/Orders.Api -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Orders.Api.dll"]
```

A `.dockerignore` with `bin`, `obj` and `.git` prevents local files from entering the image.

## Likely follow-up

**Where do you put the configuration and secrets?** Outside the image. The same image must work in every environment, with configuration from environment variables and secrets from Key Vault. A secret copied in one layer remains there even if a later one deletes it.

**The container takes ten seconds to stop. Why?** It probably does not receive the stop signal and is killed after the time limit. Use the `ENTRYPOINT` form with brackets, so that `dotnet` is the main process, and respect the cancellation token in background services.
