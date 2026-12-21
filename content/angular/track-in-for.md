---
title: Why does @for require a track expression?
level: mid
summary: It tells Angular how to recognise each item when the list changes. With a stable ID it moves and reuses the existing DOM elements. Without one it destroys and recreates them, losing focus, scroll and the state of the components.
tags: [templates, performance, rendering]
related: [angular/slow-angular-screen, angular/onpush-and-signals]
---

When you reload a list from the API, all the objects are new even if the data is the same. If Angular compares by reference, it concludes that everything changed.

- `track item.id` is the right choice for data that comes from a server.
- `track $index` is acceptable for lists that never change order. If you insert at the beginning, each row receives the data of another, and what the user typed can appear in the wrong one.

## Example

```html
@for (order of orders(); track order.id) {
  <app-order-row [order]="order" />
} @empty {
  <p>You have no orders yet.</p>
}
```

## Likely follow-up

**The list has 10,000 rows and is still slow. What now?** `track` avoids unnecessary work, but 10,000 rows are still in the page. Paginate, or render only the visible ones with virtual scrolling from the Angular CDK.
