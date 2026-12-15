// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient, HttpContext } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { API_URL } from '@app/app.config';
import { CALLER_SHOWS_FAILURES } from '@app/core/errors/problem-details';

import { MergeResult, ProductIdentityRequestList, RequestDecision } from '../../models/admin';

/**
 * Client of the platform administration under `/api/v1/admin` (SPEC §8.29, §8.31; R-ADM-02): the
 * open product requests with accept and reject, and the merge of a duplicate product. Only for the
 * role `PlatformAdmin` (TEN-06), never cached. S81 shows every failure itself, in place
 * (`CALLER_SHOWS_FAILURES`): the list as S80, a decision or a merge in its error notice. The
 * searches of the merge use the identity matches of the directory (§8.22).
 */
@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly apiUrl = inject(API_URL);
  private readonly http = inject(HttpClient);

  /** `GET /api/v1/admin/product-identity-requests`: the open requests, the oldest first, with the resolver's matches. */
  requests(): Promise<ProductIdentityRequestList> {
    return firstValueFrom(
      this.http.get<ProductIdentityRequestList>(`${this.apiUrl}/v1/admin/product-identity-requests`, { context: callerShowsFailures() }),
    );
  }

  /** `POST …/{id}/accept`: creates the product and mails the requester. */
  accept(requestId: string): Promise<RequestDecision> {
    return firstValueFrom(
      this.http.post<RequestDecision>(`${this.apiUrl}/v1/admin/product-identity-requests/${encodeURIComponent(requestId)}/accept`, null, {
        context: callerShowsFailures(),
      }),
    );
  }

  /** `POST …/{id}/reject` with the reason, which the requester's e-mail names. */
  reject(requestId: string, reason: string): Promise<RequestDecision> {
    return firstValueFrom(
      this.http.post<RequestDecision>(
        `${this.apiUrl}/v1/admin/product-identity-requests/${encodeURIComponent(requestId)}/reject`,
        { reason },
        { context: callerShowsFailures() },
      ),
    );
  }

  /** `POST /api/v1/admin/products/{id}/merge`: the duplicate `{id}` goes into the target; cannot be undone. */
  merge(duplicateId: string, targetProductId: string): Promise<MergeResult> {
    return firstValueFrom(
      this.http.post<MergeResult>(
        `${this.apiUrl}/v1/admin/products/${encodeURIComponent(duplicateId)}/merge`,
        { targetProductId },
        { context: callerShowsFailures() },
      ),
    );
  }
}

function callerShowsFailures(): HttpContext {
  return new HttpContext().set(CALLER_SHOWS_FAILURES, true);
}
