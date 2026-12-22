// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { API_URL } from '@app/app.config';
import { BACKGROUND_REQUEST, CALLER_HANDLES_PROBLEMS, CALLER_SHOWS_FAILURES } from '@app/core/errors/problem-details';
import { firstValueFrom, Observable } from 'rxjs';

import { DIRECTORY_PAGE_SIZE, DirectoryQuery, DirectorySearchResponse, IDENTITY_MATCH_NAME_MIN_LENGTH, ProductIdentityMatch } from '../../models/directory';
import { ContributionCriteria, ContributionRequest, ContributionResult } from '../../models/experience-report';
import { MyContribution, MyContributions } from '../../models/my-contributions';
import { DirectoryProduct, EntryDetail, EntryPreview, ProductEntries, ProductIdentity } from '../../models/product-page';
import { ProductRequest, ProductRequestResult } from '../../models/product-request';
import { VendorPreviewRequest, VendorPublicationRequest, VendorPublicationResult, VendorPublicationSettings } from '../../models/vendor-publication';

/**
 * Problem types of an experience report that S51 shows itself (SPEC §8.23, UX copy §6.3 U233): the
 * field errors, the missing consent, the unconfirmed address, the rate limit, antiforgery and a
 * request id used for another report. `not-found` (the product left the directory, or no release is
 * active) keeps the error interceptor's text.
 */
export const REPORT_PROBLEMS: readonly string[] = [
  'validation',
  'consent-required',
  'email-unconfirmed',
  'rate-limit',
  'antiforgery',
  'request-conflict',
];

/**
 * Problem types of a product request that S52 shows itself (SPEC §8.24): the field errors, the
 * unconfirmed address and antiforgery. The rate limit keeps the error interceptor's
 * `errors.rateLimit` (S8-16 plan).
 */
export const PRODUCT_REQUEST_PROBLEMS: readonly string[] = ['validation', 'email-unconfirmed', 'antiforgery'];

/**
 * Problem types of the preview of S55 step 5 that the page shows itself (SPEC §8.27): the field
 * errors (also the 422 at `scope.productPartIds`), an excluded selection, a profile of another
 * kind, and in the update mode another profile and a withdrawn entry; the unconfirmed address and
 * antiforgery. `not-found` (no active release, the entry gone) keeps the error interceptor's text.
 */
export const VENDOR_PREVIEW_PROBLEMS: readonly string[] = [
  'validation',
  'selection-excluded',
  'profile-kind',
  'profile-mismatch',
  'entry-withdrawn',
  'email-unconfirmed',
  'antiforgery',
];

/**
 * Problem types of the publication of S55 that the page shows itself (SPEC §8.26): those of the
 * preview, the entry busy with another request, a request id used for other content and the rate
 * limit (UX copy §6.3).
 */
export const VENDOR_PUBLICATION_PROBLEMS: readonly string[] = [...VENDOR_PREVIEW_PROBLEMS, 'conflict', 'request-conflict', 'rate-limit'];

/**
 * How a public read of the directory meets the browser cache. A public answer may be kept — the
 * search of S40 for an hour, the product page S41 and the entry S42 for five minutes (🔧
 * `Directory:Entries:CacheAge`) —, and the browser keys its cache by the
 * address, not by the cookie. `fresh` asks the server again (`no-cache`, answered with 304 when
 * nothing changed), so a signed-in reader sees what they published, reported or withdrew at once —
 * also when the tab read the same address signed out just before (S8-16a, C232; S40 and S42 since
 * S9-05, TD-117).
 */
function cacheOf(fresh: boolean): RequestCache | undefined {
  return fresh ? 'no-cache' : undefined;
}

/**
 * Client of the directory endpoints under `/api/v1/directory` (ARCHITECTURE §7.2): the search of
 * S40 (SPEC §8.14), the product page S41 (§8.15, §8.16), the entry detail S42 (§8.16), the
 * withdrawal of S36 (§8.21), the experience report of S51 (§8.23, §8.25), the list „Meine
 * Beiträge“ of S53 (§8.28) and the vendor publication of S55 with its preview (§8.26, §8.27). The search and the entries answer an
 * Observable, so a newer request can cancel the one still running (R-DIR-01, R-ENT-04). Failures
 * are the error interceptor's (offline, S80), except where the caller handles them.
 */
@Injectable({ providedIn: 'root' })
export class DirectoryApiService {
  private readonly apiUrl = inject(API_URL);
  private readonly http = inject(HttpClient);

  /** `GET /api/v1/directory/products` with the parameters of the query that are set; `fresh`: past the browser cache ({@link cacheOf}). */
  search(query: DirectoryQuery, fresh = false): Observable<DirectorySearchResponse> {
    return this.http.get<DirectorySearchResponse>(`${this.apiUrl}/v1/directory/products`, { params: searchParams(query), cache: cacheOf(fresh) });
  }

  /**
   * `GET /api/v1/directory/products/{id}`: the header facts of S41; 404 for an unknown or empty
   * product; the id of a product merged into another answers that product, with its `id` (S8-22b). S41 shows every failure in place („Seite nicht gefunden“ or the S80 text).
   */
  product(productId: string, fresh = false): Promise<DirectoryProduct> {
    return firstValueFrom(
      this.http.get<DirectoryProduct>(`${this.apiUrl}/v1/directory/products/${encodeURIComponent(productId)}`, {
        context: new HttpContext().set(CALLER_SHOWS_FAILURES, true),
        cache: cacheOf(fresh),
      }),
    );
  }

  /**
   * `GET /api/v1/directory/products/{id}/identity` (SPEC §8.30; S8-22a): name and vendor of a stored
   * product for the signed-in user — also of one the administration took from a product request,
   * which has no entry and therefore no page yet. S51 shows every failure in place.
   */
  productIdentity(productId: string): Promise<ProductIdentity> {
    return firstValueFrom(
      this.http.get<ProductIdentity>(`${this.apiUrl}/v1/directory/products/${encodeURIComponent(productId)}/identity`, {
        context: new HttpContext().set(CALLER_SHOWS_FAILURES, true),
      }),
    );
  }

  /**
   * `GET /api/v1/directory/products/{id}/entries`: the public variant, or with `configurationId`
   * the comparison with a criteria list of the user's organisation, which needs a session and is
   * never cached (TEN-03, SPEC §8.16). `callerShowsFailures` for the first read of the page, which
   * shows a failure in place; a later read (the compare select) leaves it to the error interceptor.
   * `fresh`: past the browser cache ({@link cacheOf}).
   */
  entries(productId: string, configurationId: string | null = null, callerShowsFailures = false, fresh = false): Observable<ProductEntries> {
    const params = configurationId === null ? undefined : new HttpParams().set('configurationId', configurationId);
    return this.http.get<ProductEntries>(`${this.apiUrl}/v1/directory/products/${encodeURIComponent(productId)}/entries`, {
      params,
      context: new HttpContext().set(CALLER_SHOWS_FAILURES, callerShowsFailures),
      cache: cacheOf(fresh),
    });
  }

  /**
   * `GET /api/v1/directory/entries/{id}` (S42, SPEC §8.16): the entry with the given version (the
   * current one for null), its versions and the table per criterion; with `configurationId` the
   * comparison with a criteria list of the user's organisation (signed in, never cached). 404 for an
   * unknown or hidden entry, an experience report, a version the entry does not have and — in the
   * comparison — a list the user cannot read. `callerShowsFailures` for the read of the page, which
   * shows a failure in place; a later read (the public view after another organisation was chosen)
   * leaves it to the error interceptor. `fresh`: past the browser cache ({@link cacheOf}); the
   * comparison is never stored anyway.
   */
  entry(
    entryId: string,
    version: number | null = null,
    configurationId: string | null = null,
    callerShowsFailures = true,
    fresh = false,
  ): Promise<EntryDetail> {
    let params = new HttpParams();
    if (version !== null) params = params.set('version', String(version));
    if (configurationId !== null) params = params.set('configurationId', configurationId);
    return firstValueFrom(
      this.http.get<EntryDetail>(`${this.apiUrl}/v1/directory/entries/${encodeURIComponent(entryId)}`, {
        params,
        context: new HttpContext().set(CALLER_SHOWS_FAILURES, callerShowsFailures),
        cache: cacheOf(fresh),
      }),
    );
  }

  /**
   * `GET /api/v1/directory/products/identity-matches` (SPEC §8.22, R-PUB-03, PUB-07): the products
   * the shared resolver offers for a name, most similar first; signed in, never cached. A name of
   * fewer than {@link IDENTITY_MATCH_NAME_MIN_LENGTH} characters after trimming, which the server
   * refuses, has no matches and asks nothing. Failures are the error interceptor's (a 429 its
   * `errors.rateLimit`), except with `background`: S33's name hint asks on its own when a field is
   * left, so its failure shows nothing — never S80 over the form (`BACKGROUND_REQUEST`, S8-21b).
   */
  async identityMatches(name: string, vendor: string | null, background = false): Promise<ProductIdentityMatch[]> {
    if (name.trim().length < IDENTITY_MATCH_NAME_MIN_LENGTH) return [];
    let params = new HttpParams().set('name', name.trim());
    const vendorName = vendor?.trim() ?? '';
    if (vendorName !== '') params = params.set('vendor', vendorName);
    const answer = await firstValueFrom(
      this.http.get<{ matches: ProductIdentityMatch[] }>(`${this.apiUrl}/v1/directory/products/identity-matches`, {
        params,
        context: new HttpContext().set(BACKGROUND_REQUEST, background),
      }),
    );
    return answer.matches;
  }

  /**
   * `GET /api/v1/directory/contribution-criteria` (S51, SPEC §8.25, R-CTR-03): the criteria and
   * levels a report may assess for the stated app types (all app types without one), under the active
   * release; signed in, never cached. An Observable, so S51 cancels the read for app types the user
   * has changed meanwhile. Failures are the error interceptor's.
   */
  contributionCriteria(appTypeIds: readonly string[]): Observable<ContributionCriteria> {
    let params = new HttpParams();
    for (const id of appTypeIds) params = params.append('appTypeIds[]', id);
    return this.http.get<ContributionCriteria>(`${this.apiUrl}/v1/directory/contribution-criteria`, { params });
  }

  /**
   * `POST /api/v1/directory/products/{id}/contributions` (S51, SPEC §8.23, R-CTR-02): publishes an
   * experience report; the same `clientRequestId` with the same content answers the same result
   * again (PUB-06). S51 shows the problems of {@link REPORT_PROBLEMS} itself.
   */
  contribute(productId: string, body: ContributionRequest): Promise<ContributionResult> {
    return firstValueFrom(
      this.http.post<ContributionResult>(`${this.apiUrl}/v1/directory/products/${encodeURIComponent(productId)}/contributions`, body, {
        context: new HttpContext().set(CALLER_HANDLES_PROBLEMS, REPORT_PROBLEMS),
      }),
    );
  }

  /**
   * `GET /api/v1/directory/my-contributions` (S53, SPEC §8.28, R-CTR-05): everything the signed-in
   * account published under its own contributor profiles, withdrawn entries included, the newest
   * publication first; never cached. S53 shows every failure itself.
   */
  async myContributions(): Promise<MyContribution[]> {
    const answer = await firstValueFrom(
      this.http.get<MyContributions>(`${this.apiUrl}/v1/directory/my-contributions`, {
        context: new HttpContext().set(CALLER_SHOWS_FAILURES, true),
      }),
    );
    return answer.items;
  }

  /**
   * `POST /api/v1/directory/product-identity-requests` (S52, SPEC §8.24, R-CTR-04): proposes a
   * product that is not in the directory; 201 with the working days of its review. S52 shows the
   * problems of {@link PRODUCT_REQUEST_PROBLEMS} itself.
   */
  requestProduct(body: ProductRequest): Promise<ProductRequestResult> {
    return firstValueFrom(
      this.http.post<ProductRequestResult>(`${this.apiUrl}/v1/directory/product-identity-requests`, body, {
        context: new HttpContext().set(CALLER_HANDLES_PROBLEMS, PRODUCT_REQUEST_PROBLEMS),
      }),
    );
  }

  /**
   * `DELETE /api/v1/directory/entries/{id}` (S36, SPEC §8.21, R-PUB-08): withdraws an entry of any
   * kind; 204 also when it was withdrawn before. The dialog shows every failure itself.
   */
  async withdraw(entryId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(`${this.apiUrl}/v1/directory/entries/${encodeURIComponent(entryId)}`, {
        context: new HttpContext().set(CALLER_SHOWS_FAILURES, true),
      }),
    );
  }

  /**
   * `GET /api/v1/directory/vendor-publications/settings` (SPEC §8.26; S9-06, TD-122): how many test
   * evidences one publication may carry, so S55 offers no further one at the limit. A failure keeps
   * the system states of the error interceptor.
   */
  vendorPublicationSettings(): Promise<VendorPublicationSettings> {
    return firstValueFrom(this.http.get<VendorPublicationSettings>(`${this.apiUrl}/v1/directory/vendor-publications/settings`));
  }

  /**
   * `POST /api/v1/directory/vendor-publications/preview`, in the update mode
   * `…/vendor-publications/{entryId}/preview` (S55 step 5, SPEC §8.27, R-VEN-06): the entry card of
   * the statement, built and projected as the product page would, without storing anything. S55
   * shows the problems of {@link VENDOR_PREVIEW_PROBLEMS} itself.
   */
  vendorPreview(body: VendorPreviewRequest, entryId: string | null): Promise<EntryPreview> {
    const path = entryId === null ? 'preview' : `${encodeURIComponent(entryId)}/preview`;
    return firstValueFrom(
      this.http.post<EntryPreview>(`${this.apiUrl}/v1/directory/vendor-publications/${path}`, body, {
        context: new HttpContext().set(CALLER_HANDLES_PROBLEMS, VENDOR_PREVIEW_PROBLEMS),
      }),
    );
  }

  /**
   * `POST /api/v1/directory/vendor-publications`, in the update mode `PUT …/{entryId}` (S55, SPEC
   * §8.26, R-VEN-05 – R-VEN-07): publishes the test result, or a new version of the entry; the same
   * `clientRequestId` with the same content answers the same result again (PUB-06). S55 shows the
   * problems of {@link VENDOR_PUBLICATION_PROBLEMS} itself.
   */
  publishVendor(body: VendorPublicationRequest, entryId: string | null): Promise<VendorPublicationResult> {
    const url = `${this.apiUrl}/v1/directory/vendor-publications`;
    const context = new HttpContext().set(CALLER_HANDLES_PROBLEMS, VENDOR_PUBLICATION_PROBLEMS);
    return firstValueFrom(
      entryId === null
        ? this.http.post<VendorPublicationResult>(url, body, { context })
        : this.http.put<VendorPublicationResult>(`${url}/${encodeURIComponent(entryId)}`, body, { context }),
    );
  }
}

/** The query parameters of SPEC §8.14; unset filters are left out, the page size is always 20. */
export function searchParams(query: DirectoryQuery): HttpParams {
  let params = new HttpParams();
  const text = query.q.trim();
  if (text !== '') params = params.set('q', text);
  if (query.useCase !== undefined) params = params.set('useCase', query.useCase);
  for (const id of query.appTypeIds) params = params.append('appTypeIds[]', id);
  for (const id of query.testTypeIds) params = params.append('testTypeIds[]', id);
  for (const kind of query.testKinds) params = params.append('testKinds[]', kind);
  if (query.channel !== undefined) params = params.set('channel', query.channel);
  return params
    .set('sort', query.sort)
    .set('page', String(query.page))
    .set('pageSize', String(DIRECTORY_PAGE_SIZE));
}
