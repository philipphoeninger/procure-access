// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { signalStore } from '@ngrx/signals';
import { Observable, Subject } from 'rxjs';

import { FilterOptionsResponse } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { withLoading } from '@app/shared/state/with-loading';

import { DirectoryQuery, DirectorySearchResponse, EMPTY_DIRECTORY_QUERY } from '../models/directory';
import { DirectoryApiService } from '../services/api/directory-api.service';
import { comparedList } from './compared-list';
import { optionsKeyOf, withDirectory } from './with-directory';

const DirectoryTestStore = signalStore(withLoading(), withDirectory());

const answer = (total: number): DirectorySearchResponse => ({ total, page: 1, pageSize: 20, items: [] });
const OPTIONS: FilterOptionsResponse = {
  release: 'T.1',
  layers: { useCases: [], appTypes: [], productParts: [], testTypes: [] },
};

describe('withDirectory', () => {
  let store: InstanceType<typeof DirectoryTestStore>;
  let searches: { query: DirectoryQuery; fresh: boolean; answer: Subject<DirectorySearchResponse>; cancelled: boolean }[];
  let getFilterOptions: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    searches = [];
    getFilterOptions = vi.fn(() => Promise.resolve(OPTIONS));
    // An Observable that records its cancellation like HttpClient's request does
    const search = (query: DirectoryQuery, fresh: boolean) => {
      const entry = { query, fresh, answer: new Subject<DirectorySearchResponse>(), cancelled: false };
      searches.push(entry);
      return new Observable<DirectorySearchResponse>((subscriber) => {
        let settled = false;
        const inner = entry.answer.subscribe({
          next: (value) => ((settled = true), subscriber.next(value), subscriber.complete()),
          error: (error: unknown) => ((settled = true), subscriber.error(error)),
        });
        return () => {
          entry.cancelled = !settled;
          inner.unsubscribe();
        };
      });
    };
    TestBed.configureTestingModule({
      providers: [
        DirectoryTestStore,
        { provide: DirectoryApiService, useValue: { search } },
        { provide: CatalogApiService, useValue: { getFilterOptions } },
      ],
    });
    store = TestBed.inject(DirectoryTestStore);
  });

  it('searches with the loading bar and keeps the answer with its query (R-DIR-01)', async () => {
    const found = store.searchDirectory(EMPTY_DIRECTORY_QUERY);
    expect(store.directory.status()).toBe('loading');
    expect(store.isLoading()).toBe(true);

    searches[0].answer.next(answer(3));

    await expect(found).resolves.toEqual(answer(3));
    expect(store.directory.status()).toBe('loaded');
    expect(store.directory.result()).toEqual(answer(3));
    expect(store.directory.query()).toEqual(EMPTY_DIRECTORY_QUERY);
    expect(store.isLoading()).toBe(false);
  });

  it('reads past the browser cache only when asked, for a signed-in reader (TD-117)', () => {
    void store.searchDirectory(EMPTY_DIRECTORY_QUERY);
    void store.searchDirectory(EMPTY_DIRECTORY_QUERY, true);

    expect(searches.map((search) => search.fresh)).toEqual([false, true]);
  });

  it('cancels the search still running when a newer one starts, so an older answer never shows (R-DIR-01)', async () => {
    const older = store.searchDirectory({ ...EMPTY_DIRECTORY_QUERY, q: 'off' });
    const newer = store.searchDirectory({ ...EMPTY_DIRECTORY_QUERY, q: 'office' });

    expect(searches[0].cancelled).toBe(true);
    await expect(older).resolves.toBeNull();
    searches[0].answer.next(answer(9));
    searches[1].answer.next(answer(2));

    await expect(newer).resolves.toEqual(answer(2));
    expect(store.directory.result()).toEqual(answer(2));
    expect(store.directory.query()?.q).toBe('office');
    expect(store.isLoading()).toBe(false);
  });

  it('keeps the previous results on screen while the next search loads (no skeleton, Handoff §6)', async () => {
    const first = store.searchDirectory(EMPTY_DIRECTORY_QUERY);
    searches[0].answer.next(answer(25));
    await first;

    void store.searchDirectory({ ...EMPTY_DIRECTORY_QUERY, page: 2 });

    expect(store.directory.status()).toBe('loading');
    expect(store.directory.result()).toEqual(answer(25));
  });

  it('reports a failed search as `failed` and resolves with null', async () => {
    const found = store.searchDirectory(EMPTY_DIRECTORY_QUERY);
    searches[0].answer.error(new HttpErrorResponse({ status: 500 }));

    await expect(found).resolves.toBeNull();
    expect(store.directory.status()).toBe('failed');
    expect(store.isLoading()).toBe(false);
  });

  it('reads the filter options of a selection once, with no product part', async () => {
    const selection = { useCase: 'hr', appTypeIds: ['web'] };

    await expect(store.loadDirectoryOptions(selection)).resolves.toEqual(OPTIONS.layers);
    await expect(store.loadDirectoryOptions({ useCase: 'hr', appTypeIds: ['web'] })).resolves.toEqual(OPTIONS.layers);

    expect(getFilterOptions).toHaveBeenCalledTimes(1);
    expect(getFilterOptions).toHaveBeenCalledWith({ useCase: 'hr', appTypeIds: ['web'], productPartIds: [] });
    expect(store.directory.optionsStatus()).toBe('loaded');
    expect(store.directory.optionsKey()).toBe(optionsKeyOf(selection));
    expect(store.isLoading()).toBe(false);
  });

  it('marks the options unavailable without an active release (404) and does not ask again', async () => {
    getFilterOptions.mockRejectedValueOnce(new HttpErrorResponse({ status: 404 }));

    await expect(store.loadDirectoryOptions({ appTypeIds: [] })).resolves.toBeNull();
    await expect(store.loadDirectoryOptions({ useCase: 'hr', appTypeIds: [] })).resolves.toBeNull();

    expect(store.directory.optionsStatus()).toBe('unavailable');
    expect(getFilterOptions).toHaveBeenCalledTimes(1);
  });

  it('drops the options answered for an earlier selection', async () => {
    let answerEarlier: (value: FilterOptionsResponse) => void = () => undefined;
    getFilterOptions.mockReturnValueOnce(new Promise((resolve) => (answerEarlier = resolve)));
    const earlier = store.loadDirectoryOptions({ useCase: 'hr', appTypeIds: [] });
    await store.loadDirectoryOptions({ useCase: 'school', appTypeIds: [] });

    answerEarlier(OPTIONS);
    await earlier;

    expect(store.directory.optionsKey()).toBe(optionsKeyOf({ useCase: 'school', appTypeIds: [] }));
  });

  describe('the compared list (S7-29 D1 (a))', () => {
    it('answers the remembered list only for its organisation, and forgets it', () => {
      expect(store.comparedListIn('org-1')).toBeNull();

      store.rememberComparison({ organizationId: 'org-1', configurationId: 'list-1' });
      expect(store.comparedListIn('org-1')).toBe('list-1');
      expect(store.comparedListIn('org-2')).toBeNull();
      expect(store.comparedListIn(null)).toBeNull();

      store.forgetComparison();
      expect(store.comparedListIn('org-1')).toBeNull();
    });

    it('forgets it for „Keine“', () => {
      store.rememberComparison({ organizationId: 'org-1', configurationId: 'list-1' });
      store.rememberComparison(null);
      expect(store.directory().comparison).toBeNull();
    });

    it('compares only while signed in (comparedList)', () => {
      store.rememberComparison({ organizationId: 'org-1', configurationId: 'list-1' });
      const session = (signedIn: boolean) => ({
        signedIn: () => signedIn,
        activeOrganization: () => ({ id: 'org-1' }),
        comparedListIn: (id: string | null) => store.comparedListIn(id),
      });

      expect(comparedList(session(true))).toBe('list-1');
      expect(comparedList(session(false))).toBeNull();
    });
  });
});
