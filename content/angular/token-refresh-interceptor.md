---
title: How would you refresh an expired token without sending several refresh requests at once?
level: senior
summary: With an interceptor that, on a 401, starts one shared refresh and makes the other failed requests wait for it. Then each is repeated once with the new token.
tags: [interceptors, authentication, rxjs]
related: [aspnet-core/jwt-security, angular/choose-rxjs-operator]
---

A page may launch six requests together. If the token has expired, six `401` responses arrive, and six refreshes would follow. With rotating refresh tokens, the first one invalidates the rest and the user is logged out.

What needs care:

- Share the refresh in progress, and clear it when it ends.
- Do not intercept the refresh request itself, or you create a loop.
- Repeat each request only once.
- If the refresh fails, go to the login page.

## Example

```typescript
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private refresh$?: Observable<string>;

  refresh(): Observable<string> {
    return this.refresh$ ??= this.http.post<{ token: string }>('/auth/refresh', {}).pipe(
      map(response => response.token),
      finalize(() => (this.refresh$ = undefined)),
      shareReplay(1),
    );
  }
}

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  if (request.url.startsWith('/auth/')) {
    return next(request);
  }

  return next(request).pipe(
    catchError((error: HttpErrorResponse) =>
      error.status !== 401
        ? throwError(() => error)
        : auth.refresh().pipe(
            switchMap(token =>
              next(request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }))),
          )),
  );
};
```

## Likely follow-up

**Is there a design that avoids this?** Yes. With a backend for frontend, the server keeps and refreshes the tokens, and the browser only sends a secure cookie. The Angular app does not handle tokens at all.
