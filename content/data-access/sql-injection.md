---
title: What is SQL injection, and does EF Core protect you from it?
level: junior
summary: It happens when user input becomes part of the SQL text and changes what the query does. EF Core sends LINQ values as parameters, so it is safe, but raw SQL built by joining strings is not.
tags: [security, sql, ef-core]
related: [data-access/ef-core-or-dapper]
---

If the input is `' OR 1=1 --` and you paste it into the query, the database executes it as SQL. With a parameter it is only a value being compared.

LINQ queries are parameterised automatically. The risk returns with raw SQL. `FromSql` and `FromSqlInterpolated` turn interpolated values into parameters. `FromSqlRaw` uses the string exactly as you give it.

## Example

```csharp
// Vulnerable: the value becomes part of the SQL text
db.Users.FromSqlRaw($"SELECT * FROM Users WHERE Email = '{email}'");

// Safe: it looks like interpolation, but email is sent as a parameter
db.Users.FromSql($"SELECT * FROM Users WHERE Email = {email}");
```

## Likely follow-up

**How do you handle a column name chosen by the user, as in sorting?** Names cannot be parameters. Map the allowed values to known columns in code and reject the rest. Never put the received text in the query.
