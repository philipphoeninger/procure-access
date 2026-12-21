// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Router } from '@angular/router';

/**
 * The router state (`extras.state`) of the navigation that opened the calling page; read it while
 * the page is created or its route data arrive. The router creates a page while it activates the
 * routes, so that navigation is still the current one. A page in a nested outlet that its parent
 * renders only later — an outlet inside `@if`, as S34a below S34 — is created after the navigation
 * has ended: then it is the last successful one (S8-15b, TD-115). Never in browser storage (R-SET-02).
 */
export function openingNavigationState<T extends object>(router: Router): T | undefined {
  return (router.currentNavigation() ?? router.lastSuccessfulNavigation())?.extras.state as T | undefined;
}
