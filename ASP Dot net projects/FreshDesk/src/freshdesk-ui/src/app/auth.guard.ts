import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { ApiService } from './api.service';

export function roleGuard(...allowedRoles: string[]): CanActivateFn {
  return () => {
    const api = inject(ApiService);
    const router = inject(Router);

    if (!api.user()) {
      return router.parseUrl('/login');
    }

    return allowedRoles.includes(api.role()) ? true : router.parseUrl('/');
  };
}

export function homeFor(role: string): string {
  return role === 'Customer' ? '/my-tickets' : '/agent/tickets';
}
