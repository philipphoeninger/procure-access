// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';

import { API_URL } from '@app/app.config';
import { BACKGROUND_REQUEST, CALLER_HANDLES_PROBLEMS, CALLER_SHOWS_FAILURES } from '@app/core/errors/problem-details';

import { DirectorySearchResponse, EMPTY_DIRECTORY_QUERY } from '../../models/directory';
import { DirectoryApiService, VENDOR_PREVIEW_PROBLEMS } from './directory-api.service';

const ANSWER: DirectorySearchResponse = { total: 0, page: 1, pageSize: 20, items: [] };

describe('DirectoryApiService', () => {
  let api: DirectoryApiService;
  let backend: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: API_URL, useValue: '/api' }],
    });
    api = TestBed.inject(DirectoryApiService);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  it('searches without filters with the default sort, page 1 and 20 per page (SPEC §8.14, R-DIR-06)', async () => {
    const answer = firstValueFrom(api.search(EMPTY_DIRECTORY_QUERY));

    const request = backend.expectOne((r) => r.url === '/api/v1/directory/products');
    expect(request.request.method).toBe('GET');
    expect(request.request.params.keys()).toEqual(['sort', 'page', 'pageSize']);
    expect(request.request.params.get('sort')).toBe('name');
    expect(request.request.params.get('page')).toBe('1');
    expect(request.request.params.get('pageSize')).toBe('20');
    request.flush(ANSWER);
    await expect(answer).resolves.toEqual(ANSWER);
  });

  it('names every filter as SPEC §8.14 does, the lists with [] (R-DIR-01, R-DIR-02, R-DIR-04)', () => {
    api
      .search({
        q: ' office ',
        useCase: 'hr',
        appTypeIds: ['web', 'mobile'],
        testTypeIds: ['softwareTest'],
        testKinds: ['other', 'own'],
        channel: 'independent',
        sort: 'entries',
        page: 2,
      })
      .subscribe();

    const params = backend.expectOne((r) => r.url === '/api/v1/directory/products').request.params;
    expect(params.get('q')).toBe('office');
    expect(params.get('useCase')).toBe('hr');
    expect(params.getAll('appTypeIds[]')).toEqual(['web', 'mobile']);
    expect(params.getAll('testTypeIds[]')).toEqual(['softwareTest']);
    expect(params.getAll('testKinds[]')).toEqual(['other', 'own']);
    expect(params.get('channel')).toBe('independent');
    expect(params.get('sort')).toBe('entries');
    expect(params.get('page')).toBe('2');
    expect(params.has('hasReport')).toBe(false);
  });

  it('cancels the request when the caller unsubscribes (R-DIR-01: the previous request is cancelled)', () => {
    const subscription = api.search(EMPTY_DIRECTORY_QUERY).subscribe();
    const request = backend.expectOne((r) => r.url === '/api/v1/directory/products');

    subscription.unsubscribe();

    expect(request.cancelled).toBe(true);
  });

  it('reads the product of S41 and leaves its failures to the page (SPEC §8.15)', async () => {
    const answer = api.product('p 1');
    const request = backend.expectOne('/api/v1/directory/products/p%201');

    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    request.flush({ id: 'p 1' });
    await expect(answer).resolves.toEqual({ id: 'p 1' });
  });

  it('reads the identity of a product for S51 and leaves its failures to the page (SPEC §8.30)', async () => {
    const answer = api.productIdentity('p 1');
    const request = backend.expectOne('/api/v1/directory/products/p%201/identity');

    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    request.flush({ id: 'p 1', name: 'BewerberPro', vendor: null, hasPage: false });
    await expect(answer).resolves.toEqual({ id: 'p 1', name: 'BewerberPro', vendor: null, hasPage: false });
  });

  it('reads the public entries without configurationId, and the comparison with it (SPEC §8.16, TEN-03)', () => {
    api.entries('p-1', null, true).subscribe();
    const publicRequest = backend.expectOne((r) => r.url === '/api/v1/directory/products/p-1/entries');
    expect(publicRequest.request.params.keys()).toEqual([]);
    expect(publicRequest.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    publicRequest.flush({});

    api.entries('p-1', 'list-1').subscribe();
    const compared = backend.expectOne((r) => r.url === '/api/v1/directory/products/p-1/entries');
    expect(compared.request.params.get('configurationId')).toBe('list-1');
    expect(compared.request.context.get(CALLER_SHOWS_FAILURES)).toBe(false);
    compared.flush({});
  });

  it('reads the product and the public entries past the browser cache when asked (`no-cache`, S8-16a)', () => {
    void api.product('p-1');
    expect(backend.expectOne('/api/v1/directory/products/p-1').request.cache).toBeUndefined();
    void api.product('p-1', true);
    expect(backend.expectOne('/api/v1/directory/products/p-1').request.cache).toBe('no-cache');

    api.entries('p-1', null, true, true).subscribe();
    expect(backend.expectOne((r) => r.url === '/api/v1/directory/products/p-1/entries').request.cache).toBe('no-cache');
  });

  it('reads the search and an entry past the browser cache when asked (`no-cache`, TD-117)', () => {
    api.search(EMPTY_DIRECTORY_QUERY).subscribe();
    expect(backend.expectOne((r) => r.url === '/api/v1/directory/products').request.cache).toBeUndefined();
    api.search(EMPTY_DIRECTORY_QUERY, true).subscribe();
    expect(backend.expectOne((r) => r.url === '/api/v1/directory/products').request.cache).toBe('no-cache');

    void api.entry('e-1');
    expect(backend.expectOne((r) => r.url === '/api/v1/directory/entries/e-1').request.cache).toBeUndefined();
    void api.entry('e-1', null, null, true, true);
    expect(backend.expectOne((r) => r.url === '/api/v1/directory/entries/e-1').request.cache).toBe('no-cache');
  });

  it('INV:CAT-15 reads the criteria a report may assess for the stated app types, with [] (SPEC §8.25, R-CTR-03)', () => {
    api.contributionCriteria(['web', 'mobileOpen']).subscribe();
    const request = backend.expectOne((r) => r.url === '/api/v1/directory/contribution-criteria');
    expect(request.request.method).toBe('GET');
    expect(request.request.params.getAll('appTypeIds[]')).toEqual(['web', 'mobileOpen']);
    request.flush({ release: 'T.1', criteria: [] });

    api.contributionCriteria([]).subscribe();
    expect(backend.expectOne((r) => r.url === '/api/v1/directory/contribution-criteria').request.params.keys()).toEqual([]);
  });

  it('INV:PRV-09 sends a report with POST and shows its own problems (SPEC §8.23, R-CTR-02)', async () => {
    const body = {
      contributorProfileId: 'cp-1',
      clientRequestId: 'r-1',
      narrative: 'Nur mit der Maus.',
      consent: { given: true, textVersion: '2026-1' },
    };
    const answer = api.contribute('p 1', body);

    const request = backend.expectOne('/api/v1/directory/products/p%201/contributions');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(body);
    expect(request.request.context.get(CALLER_HANDLES_PROBLEMS)).toEqual([
      'validation',
      'consent-required',
      'email-unconfirmed',
      'rate-limit',
      'antiforgery',
      'request-conflict',
    ]);
    const result = { softwareProductId: 'p 1', entryId: 'e-1', versionNumber: 1, publishedAt: '2026-12-09T10:00:00Z' };
    request.flush(result);
    await expect(answer).resolves.toEqual(result);
  });

  it('INV:PUB-03 sends a product request with POST and shows its field errors, the unconfirmed address and antiforgery (SPEC §8.24, R-CTR-04)', async () => {
    const answer = api.requestProduct({ name: 'Urlaubsplaner Neu', vendor: 'Beispiel GmbH' });

    const request = backend.expectOne('/api/v1/directory/product-identity-requests');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ name: 'Urlaubsplaner Neu', vendor: 'Beispiel GmbH' });
    expect(request.request.context.get(CALLER_HANDLES_PROBLEMS)).toEqual(['validation', 'email-unconfirmed', 'antiforgery']);
    request.flush({ id: 'r-1', reviewWorkingDays: 5 }, { status: 201, statusText: 'Created' });
    await expect(answer).resolves.toEqual({ id: 'r-1', reviewWorkingDays: 5 });
  });

  it('reads an entry of S42, an earlier version with `version`, the comparison with `configurationId` (SPEC §8.16)', async () => {
    const current = api.entry('e 1');
    const first = backend.expectOne((r) => r.url === '/api/v1/directory/entries/e%201');
    expect(first.request.params.keys()).toEqual([]);
    expect(first.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    first.flush({ isCurrentVersion: true });
    await expect(current).resolves.toEqual({ isCurrentVersion: true });

    void api.entry('e-1', 2, 'list-1', false);
    const compared = backend.expectOne((r) => r.url === '/api/v1/directory/entries/e-1');
    expect(compared.request.params.get('version')).toBe('2');
    expect(compared.request.params.get('configurationId')).toBe('list-1');
    expect(compared.request.context.get(CALLER_SHOWS_FAILURES)).toBe(false);
    compared.flush({});
  });

  it('INV:PUB-07 asks the identity matches for the trimmed name and vendor and answers the list (SPEC §8.22, R-PUB-03)', async () => {
    const match = { id: 'prod-1', name: 'BewerberPro', vendor: 'Beispiel GmbH', websiteUrl: null };
    const answer = api.identityMatches('  BewerberPro ', ' Beispiel GmbH ');

    const request = backend.expectOne((r) => r.url === '/api/v1/directory/products/identity-matches');
    expect(request.request.method).toBe('GET');
    expect(request.request.params.get('name')).toBe('BewerberPro');
    expect(request.request.params.get('vendor')).toBe('Beispiel GmbH');
    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(false);
    expect(request.request.context.get(BACKGROUND_REQUEST)).toBe(false);
    request.flush({ matches: [match] });
    await expect(answer).resolves.toEqual([match]);
  });

  it('marks the question of S33\'s name hint as a background request, so its failure never leaves the form (S8-21b)', async () => {
    const answer = api.identityMatches('BewerberPro', null, true);

    const request = backend.expectOne((r) => r.url === '/api/v1/directory/products/identity-matches');
    expect(request.request.context.get(BACKGROUND_REQUEST)).toBe(true);
    request.flush({ matches: [] });
    await answer;
  });

  it('leaves out an empty vendor and asks nothing for a name of fewer than three characters after trimming', async () => {
    const answer = api.identityMatches('Abc', '  ');
    const request = backend.expectOne((r) => r.url === '/api/v1/directory/products/identity-matches');
    expect(request.request.params.keys()).toEqual(['name']);
    request.flush({ matches: [] });
    await answer;

    await expect(api.identityMatches(' ab ', null)).resolves.toEqual([]);
    backend.expectNone((r) => r.url === '/api/v1/directory/products/identity-matches');
  });

  it('withdraws an entry with DELETE and no body, and leaves every failure to the dialog (SPEC §8.21, R-PUB-08)', async () => {
    const answer = api.withdraw('entry 1');

    const request = backend.expectOne('/api/v1/directory/entries/entry%201');
    expect(request.request.method).toBe('DELETE');
    expect(request.request.body).toBeNull();
    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    request.flush(null, { status: 204, statusText: 'No Content' });
    await expect(answer).resolves.toBeUndefined();
  });

  it('reads „Meine Beiträge“ and answers its items, leaving every failure to S53 (SPEC §8.28, R-CTR-05)', async () => {
    const answer = api.myContributions();

    const request = backend.expectOne('/api/v1/directory/my-contributions');
    expect(request.request.method).toBe('GET');
    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    request.flush({ items: [{ entryId: 'e-1' }] });
    await expect(answer).resolves.toEqual([{ entryId: 'e-1' }]);
  });

  it('previews a vendor publication, in the update mode for its entry; the page shows the refusals of the preview (SPEC §8.27)', async () => {
    const body = { contributorProfileId: 'cp-1', productIdentity: { softwareProductId: 'p-1' }, context: { appTypeIds: ['web'], useCaseTemplateIds: [] }, wasTested: false, testEvidences: [] };
    const fresh = api.vendorPreview(body, null);
    const first = backend.expectOne('/api/v1/directory/vendor-publications/preview');
    expect(first.request.method).toBe('POST');
    expect(first.request.body).toEqual(body);
    expect(first.request.context.get(CALLER_HANDLES_PROBLEMS)).toEqual(VENDOR_PREVIEW_PROBLEMS);
    first.flush({ product: { id: 'p-1' } });
    await expect(fresh).resolves.toEqual({ product: { id: 'p-1' } });

    const update = api.vendorPreview(body, 'e 1');
    backend.expectOne('/api/v1/directory/vendor-publications/e%201/preview').flush({ product: { id: 'p-1' } });
    await update;
  });

  it('INV:PUB-06 publishes a test result with POST and a new version with PUT, the same body each time (SPEC §8.26)', async () => {
    const body = {
      contributorProfileId: 'cp-1',
      clientRequestId: 'c-1',
      productIdentity: { name: 'BewerberPro', vendor: 'Beispiel GmbH' },
      context: { appTypeIds: ['web'], useCaseTemplateIds: [] },
      wasTested: false,
      testEvidences: [],
      consent: { givenBy: 'Leitung IT', onBehalfOf: 'Beispiel GmbH', consentedAt: '2026-12-01', confirmed: true as const },
    };
    const result = { softwareProductId: 'p-1', entryId: 'e-1', versionNumber: 1, publishedAt: '2026-12-14T09:00:00Z' };

    const created = api.publishVendor(body, null);
    const post = backend.expectOne('/api/v1/directory/vendor-publications');
    expect(post.request.method).toBe('POST');
    expect(post.request.body).toEqual(body);
    expect(post.request.context.get(CALLER_HANDLES_PROBLEMS)).toEqual([...VENDOR_PREVIEW_PROBLEMS, 'conflict', 'request-conflict', 'rate-limit']);
    post.flush(result);
    await expect(created).resolves.toEqual(result);

    const updated = api.publishVendor(body, 'e 1');
    const put = backend.expectOne('/api/v1/directory/vendor-publications/e%201');
    expect(put.request.method).toBe('PUT');
    put.flush({ ...result, versionNumber: 2 });
    await expect(updated).resolves.toMatchObject({ versionNumber: 2 });
  });
});
