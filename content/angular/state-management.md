---
title: When does an Angular application need NgRx or another state library?
level: senior
summary: Later than most teams think. Start with local signals and services that hold shared state. Add a store when many screens change the same data and you need to trace how it reached its current value.
tags: [state, signals, ngrx]
related: [angular/onpush-and-signals, architecture/clean-architecture]
---

Not all state is the same, and mixing it causes most of the pain:

| State | Where it belongs |
| --- | --- |
| Is this panel open? | The component |
| Filters, page, selected tab | The URL, so they can be shared and survive a reload |
| Server data | A service or resource with loading, error and refresh |
| Cart, current user | A shared service with signals |
| Complex and shared, with many transitions | A store |

A store gives you explicit events, a history and one place for effects. In exchange, each change goes through more files.

## Example

```typescript
@Injectable({ providedIn: 'root' })
export class CartStore {
  private readonly items = signal<readonly CartItem[]>([]);

  readonly count = computed(() => this.items().length);
  readonly total = computed(() =>
    this.items().reduce((sum, item) => sum + item.price * item.quantity, 0));

  add(item: CartItem) {
    this.items.update(items => [...items, item]);
  }
}
```

The writable signal is private, so changes can only go through the methods.

## Likely follow-up

**What problem do you see most often in applications with a store?** Copies of server data that nobody refreshes, so two screens show different values. The server is the owner of that data. The browser has a cache, and it needs a policy for when it expires.
