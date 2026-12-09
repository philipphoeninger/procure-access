// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { ResolveFn, Routes } from '@angular/router';

import { PAGE_TITLE_KEY } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { MyContributions } from './my-contributions';
import { loadMyContributions, MyContributionsLoad } from './my-contributions-load';

/**
 * Loads the list before S53 shows, so the route change titles, focuses and announces the page with
 * its content there (A11Y-03); a failure shows the S80 server text in place. The loading bar shows
 * meanwhile.
 */
export const myContributionsResolver: ResolveFn<string> = async () => {
  const load = inject(MyContributionsLoad);
  const store = inject(ProcureAccessStore);
  store.incrementLoadingCount();
  try {
    load.view = await loadMyContributions(inject(DirectoryApiService));
  } finally {
    store.decrementLoadingCount();
  }
  return load.view.kind === 'list' ? 'pageTitle.contribute' : 'pageTitle.server';
};

/** S53 at `/beitragen`, lazy; `authGuard` and the server's time zone are the parent route's. */
export const MY_CONTRIBUTIONS_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: MyContributions,
    providers: [MyContributionsLoad],
    resolve: { [PAGE_TITLE_KEY]: myContributionsResolver },
  },
];
