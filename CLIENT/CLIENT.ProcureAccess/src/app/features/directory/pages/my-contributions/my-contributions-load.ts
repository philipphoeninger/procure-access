// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Injectable } from '@angular/core';

import { MyContribution } from '../../models/my-contributions';
import { DirectoryApiService } from '../../services/api/directory-api.service';

/** What S53 shows: the list (possibly empty), or the S80 server text in place. */
export type MyContributionsView = { kind: 'list'; items: MyContribution[] } | { kind: 'server' };

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class MyContributionsLoad {
  view: MyContributionsView = { kind: 'server' };
}

/** Reads the caller's contributions; any failure is the server's (the route needs a session). */
export async function loadMyContributions(api: DirectoryApiService): Promise<MyContributionsView> {
  try {
    return { kind: 'list', items: await api.myContributions() };
  } catch {
    return { kind: 'server' };
  }
}
