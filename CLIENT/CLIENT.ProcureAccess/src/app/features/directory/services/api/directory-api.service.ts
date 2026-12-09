// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { API_URL } from '@app/app.config';
import { CALLER_SHOWS_FAILURES } from '@app/core/errors/problem-details';
import { firstValueFrom, Observable } from 'rxjs';

import { DIRECTORY_PAGE_SIZE, DirectoryQuery, DirectorySearchResponse, IDENTITY_MATCH_NAME_MIN_LENGTH, ProductIdentityMatch } from '../../models/directory';
import { MyContribution, MyContributions } from '../../models/my-contributions';
import { DirectoryProduct, EntryDetail, ProductEntries } from '../../models/product-page';

/**
 * Client of the directory endpoints under `/api/v1/directory` (ARCHITECTURE §7.2): the search of
 * S40 (SPEC §8.14), the product page S41 (§8.15, §8.16), the entry detail S42 (§8.16), the
 * withdrawal of S36 (§8.21) and the list „Meine Beiträge“ of S53 (§8.28). The search and the entries answer an
 * Observable, so a newer request can cancel the one still running (R-DIR-01, R-ENT-04). Failures
 * are the error interceptor's (offline, S80), except where the caller handles them.
 */
@Injectable({ providedIn: 'root' })
export class DirectoryApiService {
  private readonly apiUrl = inject(API_URL);
  private readonly http = inject(HttpClient);

  /** `GET /api/v1/directory/products` with the parameters of the query that are set. */
  search(query: DirectoryQuery): Observable<DirectorySearchResponse> {
    return this.http.get<DirectorySearchResponse>(`${this.apiUrl}/v1/directory/products`, { params: searchParams(query) });
  }

  /**
   * `GET /api/v1/directory/products/{id}`: the header facts of S41; 404 for an unknown, merged or
   * empty product. S41 shows every failure in place („Seite nicht gefunden“ or the S80 text).
   */
  product(productId: string): Promise<DirectoryProduct> {
    return firstValueFrom(
      this.http.get<DirectoryProduct>(`${this.apiUrl}/v1/directory/products/${encodeURIComponent(productId)}`, {
        context: new HttpContext().set(CALLER_SHOWS_FAILURES, true),
      }),
    );
  }

  /**
   * `GET /api/v1/directory/products/{id}/entries`: the public variant, or with `configurationId`
   * the comparison with a criteria list of the user's organisation, which needs a session and is
   * never cached (TEN-03, SPEC §8.16). `callerShowsFailures` for the first read of the page, which
   * shows a failure in place; a later read (the compare select) leaves it to the error interceptor.
   */
  entries(productId: string, configurationId: string | null = null, callerShowsFailures = false): Observable<ProductEntries> {
    const params = configurationId === null ? undefined : new HttpParams().set('configurationId', configurationId);
    return this.http.get<ProductEntries>(`${this.apiUrl}/v1/directory/products/${encodeURIComponent(productId)}/entries`, {
      params,
      context: new HttpContext().set(CALLER_SHOWS_FAILURES, callerShowsFailures),
    });
  }

  /**
   * `GET /api/v1/directory/entries/{id}` (S42, SPEC §8.16): the entry with the given version (the
   * current one for null), its versions and the table per criterion; with `configurationId` the
   * comparison with a criteria list of the user's organisation (signed in, never cached). 404 for an
   * unknown or hidden entry, an experience report, a version the entry does not have and — in the
   * comparison — a list the user cannot read. `callerShowsFailures` for the read of the page, which
   * shows a failure in place; a later read (the public view after another organisation was chosen)
   * leaves it to the error interceptor.
   */
  entry(entryId: string, version: number | null = null, configurationId: string | null = null, callerShowsFailures = true): Promise<EntryDetail> {
    let params = new HttpParams();
    if (version !== null) params = params.set('version', String(version));
    if (configurationId !== null) params = params.set('configurationId', configurationId);
    return firstValueFrom(
      this.http.get<EntryDetail>(`${this.apiUrl}/v1/directory/entries/${encodeURIComponent(entryId)}`, {
        params,
        context: new HttpContext().set(CALLER_SHOWS_FAILURES, callerShowsFailures),
      }),
    );
  }

  /**
   * `GET /api/v1/directory/products/identity-matches` (SPEC §8.22, R-PUB-03, PUB-07): the products
   * the shared resolver offers for a name, most similar first; signed in, never cached. A name of
   * fewer than {@link IDENTITY_MATCH_NAME_MIN_LENGTH} characters after trimming, which the server
   * refuses, has no matches and asks nothing. Failures are the error interceptor's (a 429 its
   * `errors.rateLimit`).
   */
  async identityMatches(name: string, vendor: string | null): Promise<ProductIdentityMatch[]> {
    if (name.trim().length < IDENTITY_MATCH_NAME_MIN_LENGTH) return [];
    let params = new HttpParams().set('name', name.trim());
    const vendorName = vendor?.trim() ?? '';
    if (vendorName !== '') params = params.set('vendor', vendorName);
    const answer = await firstValueFrom(
      this.http.get<{ matches: ProductIdentityMatch[] }>(`${this.apiUrl}/v1/directory/products/identity-matches`, { params }),
    );
    return answer.matches;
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
