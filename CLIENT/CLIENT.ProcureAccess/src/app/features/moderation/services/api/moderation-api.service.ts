// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient, HttpContext } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { API_URL } from '@app/app.config';
import { CALLER_SHOWS_FAILURES } from '@app/core/errors/problem-details';

import { ReportedItem, ReportStatement } from '../../models/report';

/** Client of the Moderation module's endpoints (ARCHITECTURE §7.2). */
@Injectable({ providedIn: 'root' })
export class ModerationApiService {
  private readonly apiUrl = inject(API_URL);
  private readonly http = inject(HttpClient);

  /**
   * `POST /api/v1/directory/entries/{id}/reports` (S90, SPEC §8.33): reports the version of the
   * entry that was shown; 201 without a body, and nothing is answered about the entry. The dialog
   * shows every failure itself.
   */
  async report(item: ReportedItem, statement: ReportStatement): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(
        `${this.apiUrl}/v1/directory/entries/${encodeURIComponent(item.id)}/reports`,
        { version: item.version, reason: statement.reason, description: statement.description },
        { context: new HttpContext().set(CALLER_SHOWS_FAILURES, true) },
      ),
    );
  }
}
