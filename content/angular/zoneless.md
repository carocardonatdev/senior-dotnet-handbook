---
title: What does zoneless change detection mean, and what would you check before migrating?
level: senior
summary: Angular no longer relies on zone.js to guess when something may have changed. It updates when it is notified, by a signal, the async pipe or a template event. Code that changes ordinary fields asynchronously stops refreshing the view.
tags: [change-detection, zoneless, signals]
related: [angular/onpush-and-signals, angular/slow-angular-screen]
---

`zone.js` patches timers, promises and events, and starts a check after any of them, even when nothing visible changed. Without it the app downloads less code, does less work and has cleaner stack traces. New applications are zoneless by default since Angular 21.

What notifies Angular now:

- a signal that a template reads
- the `async` pipe or `markForCheck()`
- an event handled in a template
- setting an input with `setInput`

An app that already uses `OnPush` everywhere is almost ready, because it follows the same rules.

## Example

```typescript
// Works with zone.js. Without it, nothing tells Angular that the field changed.
export class OldStatusComponent {
  message = 'Loading';

  constructor() {
    setTimeout(() => (this.message = 'Ready'), 1000);
  }
}

// Works in both cases: setting the signal notifies Angular
export class StatusComponent {
  readonly message = signal('Loading');

  constructor() {
    setTimeout(() => this.message.set('Ready'), 1000);
  }
}
```

## Likely follow-up

**How would you migrate a large application?** First move components to `OnPush` in small steps, which already reveals most of the problems. Review code that uses `NgZone.onStable` and similar, and check that third-party libraries are compatible. Then enable zoneless with good test coverage and remove `zone.js` from the build.
