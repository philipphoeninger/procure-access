// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { EntryDetail } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';

/** What S42 shows: the entry with its table, or the S80 page in place. */
export type EntryDetailView = { kind: 'entry'; detail: EntryDetail } | { kind: 'notFound' } | { kind: 'server' };

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class EntryDetailLoad {
  view: EntryDetailView = { kind: 'notFound' };
}

/**
 * The version `?fassung=` asks for: null without the parameter (the current version), a whole
 * number from 1, or `invalid` for anything else, which S42 answers with „Seite nicht gefunden“
 * without asking the server.
 */
export function versionParam(value: string | null): number | null | 'invalid' {
  if (value === null) return null;
  return /^[1-9]\d{0,8}$/.test(value) ? Number(value) : 'invalid';
}

/**
 * Reads the entry for S42. With a compared list it asks for the comparison first; when that fails
 * — the list was deleted, the session ended, the server failed — the public view follows, and only
 * if the public read succeeds is the list forgotten (it, not the entry, was the cause). An entry
 * without a detail — unknown, hidden, an experience report, a version it does not have (404), a
 * malformed id (404 by the route constraint, 400) — is „not found“, any other failure the
 * server's. `fresh` (signed in) reads the public view past the browser cache, as S41 does (TD-117).
 */
export async function loadEntryDetail(
  api: DirectoryApiService,
  entryId: string,
  version: number | null,
  configurationId: string | null,
  forgetComparison: () => void,
  fresh = false,
): Promise<EntryDetailView> {
  if (configurationId !== null) {
    try {
      return { kind: 'entry', detail: await api.entry(entryId, version, configurationId) };
    } catch {
      const view = await loadEntryDetail(api, entryId, version, null, forgetComparison, fresh);
      if (view.kind === 'entry') forgetComparison();
      return view;
    }
  }
  try {
    return { kind: 'entry', detail: await api.entry(entryId, version, null, true, fresh) };
  } catch (error: unknown) {
    const status = error instanceof HttpErrorResponse ? error.status : 0;
    return status === 404 || status === 400 ? { kind: 'notFound' } : { kind: 'server' };
  }
}
