// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient, HttpContext } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { lastValueFrom } from 'rxjs';

import { API_URL } from '@app/app.config';
import { CALLER_HANDLES_PROBLEMS } from '@app/core/errors/problem-details';
import { ContributorProfile, CreateContributorProfileRequest } from '../../models/contributor-profile';

/** Problem types of `POST /api/v1/contributor-profiles` that the form of S50 shows itself (SPEC §8.6). */
export const CREATE_PROFILE_PROBLEMS: readonly string[] = ['validation', 'antiforgery', 'email-unconfirmed', 'display-name-taken', 'rate-limit'];

/**
 * HTTP calls of the contributor-profile endpoints (SPEC R-CTR-01; S8-12). The answers are never
 * kept in browser storage (R-SET-02) and every answer is `no-store`.
 */
@Injectable({ providedIn: 'root' })
export class ContributorProfileApiService {
  private readonly apiUrl = inject(API_URL);
  private readonly http = inject(HttpClient);

  /** The signed-in user's profiles, oldest first; a failure keeps the system states of the error interceptor. */
  mine(): Promise<ContributorProfile[]> {
    return lastValueFrom(this.http.get<ContributorProfile[]>(`${this.apiUrl}/v1/contributor-profiles`));
  }

  /** Creates a profile of the signed-in user; the answer carries the display name as stored. */
  create(request: CreateContributorProfileRequest): Promise<ContributorProfile> {
    return lastValueFrom(
      this.http.post<ContributorProfile>(`${this.apiUrl}/v1/contributor-profiles`, request, {
        context: new HttpContext().set(CALLER_HANDLES_PROBLEMS, CREATE_PROFILE_PROBLEMS),
      }),
    );
  }
}
