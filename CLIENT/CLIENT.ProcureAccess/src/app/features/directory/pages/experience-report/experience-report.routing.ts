// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { ResolveFn, Router, Routes } from '@angular/router';

import { PAGE_TITLE_KEY } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { mergedProductRedirect } from '../merged-product-redirect';
import { ExperienceReportPage } from './experience-report';
import { ExperienceReportLoad, loadExperienceReport } from './experience-report-load';

/**
 * Loads the product and the app types before S51 shows, so the route change titles, focuses and
 * announces „Erfahrungsbericht schreiben – {{product}}“ with the name already known (A11Y-03). The
 * loading bar shows meanwhile.
 */
export const experienceReportResolver: ResolveFn<string> = async (route, state) => {
  const load = inject(ExperienceReportLoad);
  const store = inject(ProcureAccessStore);
  const router = inject(Router);
  const id = route.paramMap.get('id') ?? '';
  store.incrementLoadingCount();
  try {
    load.view = await loadExperienceReport(inject(DirectoryApiService), inject(CatalogApiService), id);
  } finally {
    store.decrementLoadingCount();
  }
  switch (load.view.kind) {
    case 'form':
      // The report form of a product merged into another is the form of that product (S8-22b).
      return mergedProductRedirect(router, state.url, id, load.view.product.id) ?? 'pageTitle.contribute.report';
    case 'notFound':
      return 'pageTitle.notFound';
    default:
      return 'pageTitle.server';
  }
};

/** S51 at `/produkte/:id/erfahrungsbericht`, lazy; `authGuard` in `app.routes.ts` asks for the sign-in first. */
export const EXPERIENCE_REPORT_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: ExperienceReportPage,
    providers: [ExperienceReportLoad],
    resolve: { [PAGE_TITLE_KEY]: experienceReportResolver },
  },
];
