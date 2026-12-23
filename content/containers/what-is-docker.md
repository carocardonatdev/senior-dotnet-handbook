---
title: What is a container, and how is it different from an image and a virtual machine?
level: junior
summary: An image is a package with your application and everything it needs. A container is that image running, as an isolated process. A virtual machine carries a complete operating system, while containers share the one of the host.
tags: [docker, containers, images]
related: [containers/docker-commands, containers/docker-for-dotnet, containers/what-is-kubernetes]
---

If you program in C#, there is an easy comparison: **the image is the class and the container is the object**. From one image you can start many containers.

| | Container | Virtual machine |
| --- | --- | --- |
| Contains | The app and its dependencies | A complete operating system |
| Starts in | About a second | Often a minute |
| Size | Megabytes | Gigabytes |
| Isolation | Good. Shares the kernel | Stronger |

**The words you need**

- **Dockerfile:** the recipe to create the image.
- **Layer:** each step of the recipe. Layers are reused, so building again is fast.
- **Registry:** where images are kept, such as Docker Hub or Azure Container Registry.
- **Tag:** the version, as in `orders-api:1.4.0`.

An image **never changes**. To update, you create another one and replace the containers.

What a container writes is lost when it is removed. Data that matters goes in a volume or, better, in a database outside.

**What problem does it solve?** "It works on my machine". The same package you tested reaches production, with the same version of .NET and the same libraries.

## Example

```bash
docker build -t orders-api:1.0 .              # recipe -> image
docker run -d -p 5000:8080 orders-api:1.0     # image -> container
curl http://localhost:5000/health
```

`-p 5000:8080` connects port 5000 of your machine to port 8080 of the container, the default in .NET images.

## Likely follow-up

**Can a Linux container run on Windows?** Yes, because Docker Desktop runs a small Linux system underneath, through WSL 2. The container needs a Linux kernel from somewhere.

**Do you need a Dockerfile for .NET?** Not always. `dotnet publish /t:PublishContainer` creates the image directly. The Dockerfile gives you more control, and interviewers usually ask about it.

**Is Docker the same as Kubernetes?** No. Docker creates and runs containers on one machine. Kubernetes decides on which of many machines they run, and replaces them if they fail.

## Official documentation

- [Docker: what is a container?](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-a-container/)
- [Introduction to .NET and Docker](https://learn.microsoft.com/dotnet/core/docker/introduction)
