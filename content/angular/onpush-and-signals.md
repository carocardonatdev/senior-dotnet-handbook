---
title: How does OnPush change detection work, and what do signals add?
level: mid
summary: OnPush skips a component until an input changes, an event fires inside it, or it is explicitly marked. Signals tell Angular exactly which values a template read, so updates mark the component for you.
tags: [change-detection, signals, performance]
related: [angular/choose-rxjs-operator]
---

With the default strategy Angular checks the component on every change detection pass. With `OnPush` it checks it only when:

- an input receives a new reference
- an event handled in its template fires
- the `async` pipe receives a value, or code calls `markForCheck()`
- a signal read in the template changes

The classic mistake is mutating an object and passing the same reference. The input did not change as far as Angular can tell, so the view stays old. Replace the object or array instead of modifying it.

## Example

```typescript
@Component({
  selector: 'app-cart',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<p>Total: {{ total() }}</p>`,
})
export class CartComponent {
  readonly items = signal<CartItem[]>([]);
  readonly total = computed(() =>
    this.items().reduce((sum, item) => sum + item.price, 0));

  add(item: CartItem) {
    this.items.update(items => [...items, item]);
  }
}
```

## Likely follow-up

**Do signals replace RxJS?** No. Signals hold current state that templates read. RxJS is better for events over time, such as debouncing a search box or cancelling a previous request. `toSignal` and `toObservable` connect the two.
