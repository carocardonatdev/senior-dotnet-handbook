---
title: An Angular screen feels slow. How do you find out why?
level: senior
summary: Measure before optimising, and separate three problems: slow to load, slow to respond and waiting for the API. Each one has different tools and different solutions.
tags: [performance, profiling, bundle-size]
related: [angular/track-in-for, angular/zoneless]
---

**Slow to load.** Look at the size of the bundles and the network panel. Typical solutions are lazy routes, `@defer`, replacing a heavy library and optimised images.

**Slow to respond.** Record a profile while you interact, with Angular DevTools and the browser's performance panel. Common causes:

- A function called in the template that does heavy work at every check. Use `computed` or a pure pipe.
- Components without `OnPush` that are checked for no reason.
- Thousands of elements in the page.
- Calculations that block the main thread, which can move to a web worker.

**Waiting for the API.** The profile shows an idle browser. The solution is in the backend, or in making requests in parallel instead of one after the other.

## Example

```typescript
// Before: the template called a method that sorted the list on every check
// After: it is sorted again only when orders() changes
readonly sortedOrders = computed(() =>
  [...this.orders()].sort((a, b) => b.total - a.total));
```

## Likely follow-up

**It is fast on your machine and users complain. What do you do?** Try it with CPU and network throttling, and with an amount of data like theirs. Better still, collect real measurements of LCP and INP from users and look at the 75th percentile instead of the average.
