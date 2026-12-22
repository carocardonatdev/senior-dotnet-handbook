---
title: Which encryption would you use for data in transit, at rest and in use?
level: mid
summary: TLS for everything that travels, storage encryption for disks and backups, and encryption in the application for the few fields that not even the database administrator should read. Each one protects against a different threat.
tags: [encryption, tls, tde, always-encrypted, key-vault]
related: [security/password-storage, security/data-protection-keys, azure/managed-identity]
---

Always start with the question: *from whom are you protecting it?*

| Layer | Technology | Protects from | Does **not** protect from |
| --- | --- | --- | --- |
| In transit | TLS 1.2 or 1.3 | Someone listening to the network | Whoever controls one end |
| At rest | TDE, storage encryption | A stolen disk or backup | Someone with permission to query |
| By column | Always Encrypted | The database administrator | An attacker inside your application |
| In the application | AES-GCM with keys in Key Vault | A leaked database | An attacker inside your application |

**TDE** is transparent: anyone who can run a `SELECT` sees the data. **Always Encrypted** encrypts in the client, and the server never has the key. In exchange, you lose most operations on that column.

**Symmetric or asymmetric:** AES uses one key and is fast, for data. RSA and elliptic curves use a pair, for signing and for exchanging keys. TLS combines them.

**Practical rules:** do not invent algorithms, use authenticated modes such as AES-GCM, and keep the keys outside the code and the database.

## Example

```csharp
public static byte[] Encrypt(byte[] plaintext, byte[] key)
{
    var nonce = RandomNumberGenerator.GetBytes(12); // new every time, never repeated with this key
    var ciphertext = new byte[plaintext.Length];
    var tag = new byte[16];

    using var aes = new AesGcm(key, tag.Length);
    aes.Encrypt(nonce, plaintext, ciphertext, tag);

    return [.. nonce, .. tag, .. ciphertext]; // the nonce and the tag are not secret
}
```

When decrypting, if someone has altered a single byte, the tag does not match and an exception is thrown.

## Likely follow-up

**How do you rotate a key without encrypting everything again?** With *envelope encryption*. Each piece of data has its own key, and that key is encrypted with a master key in Key Vault. You rotate the master and encrypt only the small keys again.

**Can you search by an encrypted column?** With deterministic encryption, by equality, but it reveals which rows share a value. Another option is to store an HMAC of the value and search by it.

**Is Base64 encryption?** No. It is a way of representing bytes, and anyone can reverse it. The same applies to the content of a JWT.

## Official documentation

- [Transparent data encryption (TDE)](https://learn.microsoft.com/sql/relational-databases/security/encryption/transparent-data-encryption)
- [Always Encrypted](https://learn.microsoft.com/sql/relational-databases/security/encryption/always-encrypted-database-engine)
- [.NET cryptography model](https://learn.microsoft.com/dotnet/standard/security/cryptography-model)
