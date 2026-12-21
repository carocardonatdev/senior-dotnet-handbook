---
title: What are standalone components, and how do you load part of an app only when it is needed?
level: junior
summary: A standalone component declares its own imports and does not need an NgModule. With loadComponent or loadChildren in the routes, its code is downloaded the first time the user goes there.
tags: [routing, lazy-loading, standalone]
related: [angular/slow-angular-screen]
---

Without lazy loading, the first visit downloads the entire application, including the administration area that most users never open.

Standalone components are the default since Angular 19, so you no longer write `standalone: true`.

## Example

```typescript
export const routes: Routes = [
  { path: '', component: HomeComponent },
  {
    path: 'admin',
    canMatch: [adminGuard],
    loadChildren: () => import('./admin/admin.routes').then(m => m.adminRoutes),
  },
  {
    path: 'reports',
    loadComponent: () => import('./reports/reports.component').then(m => m.ReportsComponent),
  },
];
```

With `canMatch`, a user without permission does not even download the code of that area.

## Likely follow-up

**Does the guard protect the data?** No. Everything in the browser can be modified by the user. The guard improves the experience, and the API has to check permissions on every request.

**How do you delay a heavy part inside a page?** With `@defer`, which loads a chart, for example, when it enters the viewport.
