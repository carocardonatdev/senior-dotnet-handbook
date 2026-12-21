---
title: When do you use switchMap, mergeMap, concatMap or exhaustMap?
level: senior
summary: They differ in what happens when a new value arrives while the previous request is running. switchMap cancels it, concatMap queues, mergeMap runs both, and exhaustMap ignores the new one.
tags: [rxjs, http, concurrency]
related: [angular/onpush-and-signals]
---

| Operator | New value while busy | Good fit |
| --- | --- | --- |
| `switchMap` | Drops the old one, starts the new one | Search as you type |
| `concatMap` | Waits its turn | Saves that must keep their order |
| `mergeMap` | Runs in parallel | Independent uploads |
| `exhaustMap` | Is ignored | Submit and login buttons |

Using `switchMap` for saves is a common bug. Unsubscribing aborts the HTTP request in the browser, but the server may already have processed it, so the client no longer knows the result.

## Example

```typescript
readonly results$ = this.query.valueChanges.pipe(
  debounceTime(300),
  distinctUntilChanged(),
  switchMap(text => this.api.search(text).pipe(
    catchError(() => of([])),
  )),
);
```

## Likely follow-up

**Why is `catchError` inside the inner pipe?** An error ends the stream it reaches. On the outside, one failed request would stop the search box from working until the component is created again.
