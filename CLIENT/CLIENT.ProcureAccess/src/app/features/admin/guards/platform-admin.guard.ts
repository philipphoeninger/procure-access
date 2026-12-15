// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { CanActivateFn, RedirectCommand, Router } from '@angular/router';

import { ProcureAccessStore } from '@app/core/state/app.store';

/** The route of S80 „Kein Zugriff“ (`app.routes.ts`). */
export const FORBIDDEN_PATH = 'unauthorized';

/**
 * Lets only a user with the platform role `PlatformAdmin` through (S81, R-ADM-02; S8-23). Everyone
 * else gets S80 „Kein Zugriff“ in place: the address bar shows the address asked for (`browserUrl`),
 * as for „Seite nicht gefunden“. The role is the session probe's (owner decision S8-23 1 (a): the
 * role carries no permission, and the server's policy checks the role alone); the server stays the
 * authority (TEN-06), and S81 shows „Kein Zugriff“ too when its list is refused.
 *
 * Put it after `authGuard`: the router takes the first guard's redirect, so an anonymous visitor
 * signs in first and comes back here.
 */
export const platformAdminGuard: CanActivateFn = async (_route, state) => {
  const store = inject(ProcureAccessStore);
  const router = inject(Router);
  await store.sessionReady();
  if (store.isPlatformAdmin()) {
    return true;
  }
  return new RedirectCommand(router.parseUrl(`/${FORBIDDEN_PATH}`), { browserUrl: state.url });
};
