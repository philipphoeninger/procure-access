// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { ActivatedRouteSnapshot, ResolveFn, Routes } from '@angular/router';

import { PAGE_TITLE_KEY } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { ContributorProfileApiService } from '@app/features/identity/services/api/contributor-profile-api.service';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { VendorPublicationPage } from './vendor-publication';
import { loadVendorPublication, VendorPublicationLoad } from './vendor-publication-load';

/** The route parameter of the update mode (`/beitragen/pruefergebnis/:entryId`, S8-20). */
export const VENDOR_ENTRY_PARAM = 'entryId';

/**
 * Loads the profiles and the filter options — in the update mode the entry too — before S55
 * shows, so the route change titles, focuses and announces the page with what it shows (A11Y-03);
 * the loading bar shows meanwhile. The page fills the step (and the product) of the title itself.
 */
export const vendorPublicationResolver: ResolveFn<string> = async (route: ActivatedRouteSnapshot) => {
  const load = inject(VendorPublicationLoad);
  const store = inject(ProcureAccessStore);
  const apis = { profiles: inject(ContributorProfileApiService), catalog: inject(CatalogApiService), directory: inject(DirectoryApiService) };
  store.incrementLoadingCount();
  try {
    load.view = await loadVendorPublication(apis, route.paramMap.get(VENDOR_ENTRY_PARAM));
  } finally {
    store.decrementLoadingCount();
  }
  switch (load.view.kind) {
    case 'form':
      return load.view.update === null ? 'pageTitle.vendor.step' : 'pageTitle.vendor.republish.step';
    case 'notFound':
      return 'pageTitle.notFound';
    default:
      return 'pageTitle.server';
  }
};

/**
 * S55 at `/beitragen/pruefergebnis`, and in the update mode at `/beitragen/pruefergebnis/:entryId`
 * (R-VEN-07, S8-20), lazy; `authGuard` in `app.routes.ts` asks for the sign-in first.
 */
export const VENDOR_PUBLICATION_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: VendorPublicationPage,
    providers: [VendorPublicationLoad],
    resolve: { [PAGE_TITLE_KEY]: vendorPublicationResolver },
  },
  {
    path: `:${VENDOR_ENTRY_PARAM}`,
    component: VendorPublicationPage,
    providers: [VendorPublicationLoad],
    resolve: { [PAGE_TITLE_KEY]: vendorPublicationResolver },
  },
];
