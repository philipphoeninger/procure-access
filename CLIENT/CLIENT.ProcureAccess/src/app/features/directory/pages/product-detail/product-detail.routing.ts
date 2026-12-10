// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { ResolveFn, Router, Routes } from '@angular/router';

import { PAGE_TITLE_KEY } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { comparedList } from '../../state/compared-list';
import { mergedProductRedirect } from '../merged-product-redirect';
import { ProductDetailPage } from './product-detail';
import { loadProductPage, ProductPageLoad } from './product-page-load';

/**
 * Loads the product and its entries before S41 shows — compared with the list chosen last in this
 * tab (S7-29 D1 (a)), else public —, so the route change titles, focuses
 * and announces „{{product}} – Produktverzeichnis“ with the name already known (A11Y-03). A product
 * without a page shows „Seite nicht gefunden“ in place, any other failure the S80 server text. The
 * loading bar shows meanwhile.
 */
export const productPageResolver: ResolveFn<string> = async (route, state) => {
  const load = inject(ProductPageLoad);
  const store = inject(ProcureAccessStore);
  const api = inject(DirectoryApiService);
  const router = inject(Router);
  const id = route.paramMap.get('id') ?? '';
  store.incrementLoadingCount();
  try {
    // Signed in past the browser cache: the reader's own report or withdrawal shows at once (S8-16a)
    load.view = await loadProductPage(api, id, comparedList(store), () => store.forgetComparison(), store.signedIn());
  } finally {
    store.decrementLoadingCount();
  }
  switch (load.view.kind) {
    case 'product':
      // A product merged into another answers that product: its address replaces this one (S8-22b).
      return mergedProductRedirect(router, state.url, id, load.view.product.id) ?? 'pageTitle.directory.product';
    case 'notFound':
      return 'pageTitle.notFound';
    default:
      return 'pageTitle.server';
  }
};

/** S41 at `/produkte/:id`, lazy and public (R-ENT-01, R-ENT-10: no account needed to open the link). */
export const PRODUCT_DETAIL_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: ProductDetailPage,
    providers: [ProductPageLoad],
    resolve: { [PAGE_TITLE_KEY]: productPageResolver },
  },
];
