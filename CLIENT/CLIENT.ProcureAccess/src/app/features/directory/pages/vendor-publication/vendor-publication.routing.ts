// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { ResolveFn, Routes } from '@angular/router';

import { PAGE_TITLE_KEY } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { ContributorProfileApiService } from '@app/features/identity/services/api/contributor-profile-api.service';

import { VendorPublicationPage } from './vendor-publication';
import { loadVendorPublication, VendorPublicationLoad } from './vendor-publication-load';

/**
 * Loads the profiles and the filter options before S55 shows, so the route change titles, focuses
 * and announces the page with what it shows (A11Y-03); the loading bar shows meanwhile. The page
 * fills the step of `pageTitle.vendor.step` itself.
 */
export const vendorPublicationResolver: ResolveFn<string> = async () => {
  const load = inject(VendorPublicationLoad);
  const store = inject(ProcureAccessStore);
  store.incrementLoadingCount();
  try {
    load.view = await loadVendorPublication(inject(ContributorProfileApiService), inject(CatalogApiService));
  } finally {
    store.decrementLoadingCount();
  }
  switch (load.view.kind) {
    case 'form':
      return 'pageTitle.vendor.step';
    case 'notFound':
      return 'pageTitle.notFound';
    default:
      return 'pageTitle.server';
  }
};

/** S55 at `/beitragen/pruefergebnis`, lazy; `authGuard` in `app.routes.ts` asks for the sign-in first. */
export const VENDOR_PUBLICATION_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: VendorPublicationPage,
    providers: [VendorPublicationLoad],
    resolve: { [PAGE_TITLE_KEY]: vendorPublicationResolver },
  },
];
