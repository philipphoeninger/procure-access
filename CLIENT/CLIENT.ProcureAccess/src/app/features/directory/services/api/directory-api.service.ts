// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { API_URL } from '@app/app.config';
import { Observable } from 'rxjs';

import { DIRECTORY_PAGE_SIZE, DirectoryQuery, DirectorySearchResponse } from '../../models/directory';

/**
 * Client of the public directory endpoints under `/api/v1/directory` (ARCHITECTURE §7.2): the
 * search of S40 (SPEC §8.14). The search answers an Observable, so a newer search can cancel the
 * one still running (R-DIR-01). Its failures are the error interceptor's (offline, S80): the page
 * sends only values the catalog offers, so a 400 is not expected.
 */
@Injectable({ providedIn: 'root' })
export class DirectoryApiService {
  private readonly apiUrl = inject(API_URL);
  private readonly http = inject(HttpClient);

  /** `GET /api/v1/directory/products` with the parameters of the query that are set. */
  search(query: DirectoryQuery): Observable<DirectorySearchResponse> {
    return this.http.get<DirectorySearchResponse>(`${this.apiUrl}/v1/directory/products`, { params: searchParams(query) });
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
