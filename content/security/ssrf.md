---
title: Your API downloads an image from an address the user provides. What could go wrong?
level: senior
summary: The user can make your server call internal addresses that they cannot reach, such as the cloud metadata service or an internal API. It is called SSRF, and it needs an allowlist or network isolation, because checking the text of the address is not enough.
tags: [ssrf, input-validation, cloud]
related: [security/xss-csrf-cors, system-design/integration-hub]
---

The server is inside your network, so what looks like an innocent download can read internal services or, in the cloud, ask the metadata address `169.254.169.254` for information or tokens.

**Why checking the text fails**

- A domain of the attacker can resolve to an internal address.
- A public address can redirect to an internal one.
- The same IP can be written in several ways.
- The DNS answer can change between your check and the download.

**Defences, from best to worst**

1. An **allowlist** of known domains, if the feature allows it.
2. Do the download in an **isolated service** without access to the internal network or an identity with permissions.
3. Resolve the name, check that the IP is public and connect **to that same IP**.
4. Disable redirects, accept only `https`, and limit size and time.

## Example

```csharp
var handler = new SocketsHttpHandler
{
    AllowAutoRedirect = false,
    ConnectCallback = async (context, cancellationToken) =>
    {
        var addresses = await Dns.GetHostAddressesAsync(context.DnsEndPoint.Host, cancellationToken);
        var address = addresses.FirstOrDefault(IsPublic)
            ?? throw new HttpRequestException("That address is not allowed.");

        var socket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        try
        {
            await socket.ConnectAsync(address, context.DnsEndPoint.Port, cancellationToken);
            return new NetworkStream(socket, ownsSocket: true);
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }
};
```

Checking in `ConnectCallback` guarantees that the verified IP is the one used. `IsPublic` must exclude private, loopback and link-local ranges, in IPv4 and IPv6.

## Likely follow-up

**Where else does it appear?** In webhooks configured by customers, importing from an address, generating PDFs from HTML and link previews. An AI assistant that can open pages has the same risk.
