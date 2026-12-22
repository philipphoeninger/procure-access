// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { ResolveFn, Routes } from '@angular/router';

import { PAGE_TITLE_KEY } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';

import { ENTRY_VERSION_PARAM } from '../../models/directory';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { comparedList } from '../../state/compared-list';
import { EntryDetailPage } from './entry-detail';
import { EntryDetailLoad, loadEntryDetail, versionParam } from './entry-detail-load';

/**
 * Loads the entry before S42 shows — the version of `?fassung=`, compared with the list S41
 * compares with (owner decision S7-29 D1 (a)) —, so the route change titles, focuses and announces
 * „Eintrag von … – … – Produktverzeichnis“ with the names known (A11Y-03). An entry without a detail
 * shows „Seite nicht gefunden“ in place, any other failure the S80 server text. The loading bar
 * shows meanwhile. It runs again when only `?fassung=` changes.
 */
export const entryDetailResolver: ResolveFn<string> = async (route) => {
  const load = inject(EntryDetailLoad);
  const store = inject(ProcureAccessStore);
  const api = inject(DirectoryApiService);
  const version = versionParam(route.queryParamMap.get(ENTRY_VERSION_PARAM));
  if (version === 'invalid') {
    load.view = { kind: 'notFound' };
  } else {
    store.incrementLoadingCount();
    try {
      // Signed in past the browser cache, as S41 (S8-16a, TD-117)
      load.view = await loadEntryDetail(
        api,
        route.paramMap.get('id') ?? '',
        version,
        comparedList(store),
        () => store.forgetComparison(),
        store.signedIn(),
      );
    } finally {
      store.decrementLoadingCount();
    }
  }
  switch (load.view.kind) {
    case 'entry':
      return 'pageTitle.directory.entry';
    case 'notFound':
      return 'pageTitle.notFound';
    default:
      return 'pageTitle.server';
  }
};

/** S42 at `/eintraege/:id`, lazy and public (R-ENT-09); `?fassung=<n>` an earlier version. */
export const ENTRY_DETAIL_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: EntryDetailPage,
    providers: [EntryDetailLoad],
    runGuardsAndResolvers: 'paramsOrQueryParamsChange',
    resolve: { [PAGE_TITLE_KEY]: entryDetailResolver },
  },
];
