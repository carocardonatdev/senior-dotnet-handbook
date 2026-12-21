---
title: How would you apply LSP when designing exception hierarchies?
level: senior
summary: A caught base exception type must remain safe to handle generically for every subtype — subclasses shouldn't require different recovery logic or represent semantically different failures.
tags: [solid, lsp, exceptions]
related: [solid/liskov-substitution-principle, solid/silent-lsp-violation]
---

Exception hierarchies are a common, easy-to-miss place for LSP violations, because the “substitutability” that matters isn’t about method signatures — it’s about whether code that catches the base exception type can handle *any* subtype safely and correctly.

Applying LSP here means:

- **A caught base type’s `catch` block must remain a valid response for every subtype.** If code does `catch (PaymentException ex) { RetryPayment(); }`, every subtype of `PaymentException` must represent a genuinely retryable failure. If `InvalidCardException` (not retryable — the card is bad) also derives from `PaymentException`, that `catch` block is now behaviorally wrong for a subtype it was never designed to handle — an LSP violation surfacing as an exception hierarchy design flaw.
- **Don’t model unrelated failure semantics under one base type just because they occur in the same operation.** Group exceptions by *how the caller should react* (retry, fail permanently, prompt the user), not by *where in the code they’re thrown*.
- **Avoid subclasses that require new catch logic the base type’s callers were never written for** — if handling a new exception subtype correctly requires every existing `catch (BaseException)` block in the codebase to be revisited, the subtype isn’t truly substitutable for the base.

## Where and how is this used in practice?

```csharp
// LSP violation: PaymentException implies "safe to retry" to every existing catch
// block, but InvalidCardException is a permanent failure that should never be retried.
public class PaymentException : Exception { }
public class NetworkTimeoutException : PaymentException { }   // retryable
public class InvalidCardException : PaymentException { }      // NOT retryable — different semantics

// Existing code, written trusting the base type's implied contract:
try { ChargeCard(order); }
catch (PaymentException) { RetryPayment(order); } // silently retries a doomed charge

// LSP-respecting redesign: split by caller-relevant semantics, not by "where it happened."
public abstract class RetryablePaymentException : Exception { }
public class NetworkTimeoutException : RetryablePaymentException { }

public abstract class PermanentPaymentException : Exception { }
public class InvalidCardException : PermanentPaymentException { }
```

Now `catch (RetryablePaymentException)` is a contract every subtype genuinely honors — retrying is always the correct response — and `InvalidCardException` can’t accidentally be caught by code that assumes retrying is safe. This is exactly LSP’s substitutability principle applied to the “is this exception type interchangeable with its siblings, from the catcher’s point of view?” question.
