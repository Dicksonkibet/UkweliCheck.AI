import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

/** Route guard for staff areas. UX only: the API enforces permissions for real. */
export const authGuard: CanActivateFn = async () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (!auth.isLoggedIn()) return router.parseUrl('/login');
  if (!auth.me()) await auth.loadMe();
  return auth.isLoggedIn() ? true : router.parseUrl('/login');
};
