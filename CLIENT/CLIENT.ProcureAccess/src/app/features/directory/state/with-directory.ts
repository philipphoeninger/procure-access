// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { inject, Injector } from '@angular/core';
import { patchState, signalStoreFeature, withMethods, withState } from '@ngrx/signals';
import { Subscription } from 'rxjs';

import { FilterOptionsLayers } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { LOADING_INPUT } from '@app/shared/state/with-loading';

import { DirectoryQuery, DirectorySearchResponse } from '../models/directory';
import { DirectoryApiService } from '../services/api/directory-api.service';

/**
 * - `idle`: nothing searched since the start
 * - `loading`: a search for `query` is running; the results of the previous one stay on screen
 * - `loaded`: `result` answers `query`
 * - `failed`: the last search failed; S40 shows the S80 server text in place
 */
export type DirectorySearchStatus = 'idle' | 'loading' | 'loaded' | 'failed';

/**
 * - `idle` / `loading` / `loaded`: the filter options of the active release for `optionsKey`
 * - `unavailable`: no release is active (404); S40 offers no catalog filter (O-S4-3)
 * - `failed`: the options could not be read; S40 offers no catalog filter
 */
export type DirectoryOptionsStatus = 'idle' | 'loading' | 'loaded' | 'unavailable' | 'failed';

/** The higher filters the catalog answers the exclusions for (SPEC §8.1). */
export interface DirectoryOptionsSelection {
  useCase?: string;
  appTypeIds: readonly string[];
}

export interface DirectoryState {
  query: DirectoryQuery | null;
  status: DirectorySearchStatus;
  result: DirectorySearchResponse | null;
  options: FilterOptionsLayers | null;
  /** The selection `options` answer, as {@link optionsKeyOf}. */
  optionsKey: string | null;
  optionsStatus: DirectoryOptionsStatus;
}

export const initialDirectoryState: DirectoryState = {
  query: null,
  status: 'idle',
  result: null,
  options: null,
  optionsKey: null,
  optionsStatus: 'idle',
};

/** One key per selection: the use case and the app types in any order. */
export function optionsKeyOf(selection: DirectoryOptionsSelection): string {
  return JSON.stringify([selection.useCase ?? null, [...selection.appTypeIds].sort()]);
}

/**
 * The directory slice of the root store (ARCHITECTURE §8.1; S7-26): the search of S40 and the
 * filter options it offers. Public data, in memory only; a sign-out keeps it.
 *
 * - `searchDirectory` sends a search and **cancels the one still running** (R-DIR-01): its request
 *   is unsubscribed, so an older answer can never replace a newer one. It resolves with the answer,
 *   or with `null` when a newer search replaced it or it failed. The results of the previous search
 *   stay on screen while the next one loads (no skeleton, Handoff §6).
 * - `loadDirectoryOptions` reads the filter options of the active release with the exclusions
 *   under the given use case and app types (`GET /api/v1/catalog/filter-options`), once per
 *   selection; a read for another selection drops the answer of an earlier one.
 */
export const withDirectory = () =>
  signalStoreFeature(
    LOADING_INPUT,
    withState({ directory: initialDirectoryState }),
    withMethods((store, api = inject(DirectoryApiService)) => {
      // Read when S40 first asks for options, so the slice needs no catalog client before
      const injector = inject(Injector);
      const catalog = () => injector.get(CatalogApiService);
      let running: { cancel: () => void } | undefined;
      const optionsReads = new Map<string, Promise<FilterOptionsLayers | null>>();
      let latestOptionsKey: string | null = null;

      const patchDirectory = (changes: Partial<DirectoryState>) =>
        patchState(store, (state) => ({ directory: { ...state.directory, ...changes } }));

      return {
        searchDirectory(query: DirectoryQuery): Promise<DirectorySearchResponse | null> {
          running?.cancel();
          patchDirectory({ query, status: 'loading' });
          store.incrementLoadingCount();
          return new Promise((resolve) => {
            let settled = false;
            const settle = (answer: DirectorySearchResponse | null) => {
              if (settled) return;
              settled = true;
              store.decrementLoadingCount();
              resolve(answer);
            };
            let subscription: Subscription | undefined = undefined;
            const search = {
              cancel: () => {
                subscription?.unsubscribe();
                settle(null);
              },
            };
            running = search;
            subscription = api.search(query).subscribe({
              next: (answer) => {
                if (running === search) running = undefined;
                patchDirectory({ query, status: 'loaded', result: answer });
                settle(answer);
              },
              error: () => {
                if (running === search) running = undefined;
                patchDirectory({ status: 'failed' });
                settle(null);
              },
            });
          });
        },

        loadDirectoryOptions(selection: DirectoryOptionsSelection): Promise<FilterOptionsLayers | null> {
          const key = optionsKeyOf(selection);
          latestOptionsKey = key;
          const state = store.directory();
          if (state.optionsKey === key && state.optionsStatus === 'loaded') return Promise.resolve(state.options);
          if (state.optionsStatus === 'unavailable') return Promise.resolve(null);
          const reading = optionsReads.get(key);
          if (reading !== undefined) return reading;

          patchDirectory({ optionsStatus: 'loading' });
          store.incrementLoadingCount();
          const read = catalog()
            .getFilterOptions({
              ...(selection.useCase === undefined ? {} : { useCase: selection.useCase }),
              appTypeIds: [...selection.appTypeIds],
              productPartIds: [],
            })
            .then((answer) => {
              if (latestOptionsKey === key) patchDirectory({ options: answer.layers, optionsKey: key, optionsStatus: 'loaded' });
              return answer.layers;
            })
            .catch((error: unknown) => {
              const unavailable = error instanceof HttpErrorResponse && error.status === 404;
              if (unavailable || latestOptionsKey === key) {
                patchDirectory({ options: null, optionsKey: null, optionsStatus: unavailable ? 'unavailable' : 'failed' });
              }
              return null;
            })
            .finally(() => {
              optionsReads.delete(key);
              store.decrementLoadingCount();
            });
          optionsReads.set(key, read);
          return read;
        },
      };
    }),
  );
