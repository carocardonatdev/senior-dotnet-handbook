---
title: A container does not work as expected. Which Docker commands do you use to find out why?
level: junior
summary: Check whether it is running with docker ps -a, read its output with docker logs, look inside with docker exec and check its configuration with docker inspect. In most cases the logs already give the answer.
tags: [docker, troubleshooting, commands]
related: [containers/what-is-docker, containers/docker-network-and-volumes, containers/docker-for-dotnet]
---

| Question | Command |
| --- | --- |
| Is it running? Did it stop? | `docker ps -a` |
| What did it write? | `docker logs -f orders` |
| Let me look inside | `docker exec -it orders sh` |
| Which variables and ports does it have? | `docker inspect orders` |
| How much memory does it use? | `docker stats` |
| Free up disk space | `docker system prune` |

**Common symptoms**

- **It stops immediately.** A container lives as long as its main process. If your app throws an exception at startup, the container ends. Read the logs.
- **It is running but I cannot connect.** Check that `-p` exists and points to the port on which the app listens inside, `8080` in .NET 8 and later, not `80`.
- **It listens on `localhost`.** Inside a container, that means only the container itself. It must listen on all addresses, as .NET images do by default.
- **I changed the code and see no difference.** You need to build the image again **and** create the container again.

## Example

```bash
$ docker ps -a
CONTAINER ID   IMAGE            STATUS                     NAMES
3f1c2a9d8e7b   orders-api:1.0   Exited (134) 5 seconds ago orders

$ docker logs orders
Unhandled exception. System.ArgumentNullException: Value cannot be null. (Parameter 'connectionString')

$ docker run -d --name orders2 -p 5000:8080 \
    -e ConnectionStrings__Orders="..." orders-api:1.0
```

The two underscores replace the `:` of the .NET configuration.

## Likely follow-up

**What does exit code 137 mean?** That the process was killed with `SIGKILL`. Often it went over the memory limit, or did not stop in time. `docker inspect` shows `OOMKilled`.

**`docker exec` says that `sh` does not exist. Why?** The image is *chiseled*: it has no shell or package manager, to reduce its attack surface. Use the logs, or `docker debug`.

**What is the difference between `stop` and `kill`?** `stop` asks the app to finish, and waits 10 seconds before forcing it. `kill` ends it at once.

## Official documentation

- [Docker CLI reference](https://docs.docker.com/reference/cli/docker/)
- [Containerize a .NET app](https://learn.microsoft.com/dotnet/core/docker/build-container)
