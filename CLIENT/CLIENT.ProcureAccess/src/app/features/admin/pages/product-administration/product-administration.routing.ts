// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { ResolveFn, Routes } from '@angular/router';

import { PAGE_TITLE_KEY } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';

import { AdminApiService } from '../../services/api/admin-api.service';
import { ProductAdministration } from './product-administration';
import { loadProductAdministration, ProductAdministrationLoad } from './product-administration-load';

/** The page title of each view (UX copy §5.16). */
const TITLES = { list: 'pageTitle.admin.requests', forbidden: 'pageTitle.forbidden', server: 'pageTitle.server' } as const;

/**
 * Loads the open requests before S81 shows, so the route change titles, focuses and announces the
 * page with its content there (A11Y-03); a refusal shows „Kein Zugriff“, any other failure the S80
 * server text in place. The loading bar shows meanwhile.
 */
export const productAdministrationResolver: ResolveFn<string> = async () => {
  const load = inject(ProductAdministrationLoad);
  const store = inject(ProcureAccessStore);
  store.incrementLoadingCount();
  try {
    load.view = await loadProductAdministration(inject(AdminApiService));
  } finally {
    store.decrementLoadingCount();
  }
  return TITLES[load.view.kind];
};

/** S81 at `/verwaltung/produktvorschlaege`, lazy; the guards are the parent route's. */
export const PRODUCT_ADMINISTRATION_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: ProductAdministration,
    providers: [ProductAdministrationLoad],
    resolve: { [PAGE_TITLE_KEY]: productAdministrationResolver },
  },
];
