---
title: How do you avoid memory leaks from subscriptions in Angular?
level: mid
summary: Let the framework manage them when you can, with the async pipe or toSignal. If you subscribe by hand to something that does not end on its own, add takeUntilDestroyed.
tags: [rxjs, memory, subscriptions]
related: [angular/choose-rxjs-operator, csharp/find-a-memory-leak]
---

When a component is destroyed, its subscriptions are not cancelled automatically. The observable keeps the callback, and the callback keeps the component. Besides memory, you will see code from closed screens still running.

| Source | Do you need to unsubscribe? |
| --- | --- |
| An `HttpClient` request | It completes, so there is no lasting leak |
| `interval`, `fromEvent`, WebSocket | Yes |
| A `Subject` in a global service | Yes |
| `async` pipe, `toSignal` | They do it for you |

An HTTP request ends by itself, but cancelling it is still useful. Otherwise its callback may run after the component has gone.

## Example

```typescript
export class PricesComponent {
  private readonly prices = inject(PriceService);

  // Preferred: no manual subscription
  readonly latest = toSignal(this.prices.stream$, { initialValue: null });

  constructor() {
    this.prices.alerts$
      .pipe(takeUntilDestroyed())
      .subscribe(alert => this.show(alert));
  }

  private show(alert: PriceAlert) { /* ... */ }
}
```

## Likely follow-up

**Where should `takeUntilDestroyed` go in the pipe?** Last. An operator after it, such as `switchMap`, could keep an inner observable alive.

**And if you call it outside the constructor?** It needs an injection context. In `ngOnInit`, pass it a `DestroyRef` that you injected earlier.
