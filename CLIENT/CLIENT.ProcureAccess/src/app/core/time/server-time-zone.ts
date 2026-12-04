// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { lastValueFrom } from 'rxjs';

import { API_URL } from '@app/app.config';

/** The answer of `GET /api/v1/settings` (SPEC §8.17). */
export interface AppSettingsResponse {
  /** 🔧 `App:TimeZone` as an IANA name, e.g. `Europe/Berlin`. */
  timeZone: string;
}

/**
 * The application's time zone (🔧 `App:TimeZone`, SPEC §8.17; S8-07, TD-108): every calendar day
 * the server names or checks is a day of this zone — the export's date, the staleness of an entry
 * (R-ENT-07), the expiry of a share link —, so the client shows the day of a date of the server in
 * it too, wherever the browser is. Loaded once per page load, like the configurator's weight range
 * (S5-22); a failure is not kept, so the next {@link ready} asks again.
 *
 * Every page that shows a date of the server waits for {@link ready} before it opens, through
 * `serverTimeZoneGuard`; {@link zone} is read only there (by `injectServerDay`).
 */
@Injectable({ providedIn: 'root' })
export class ServerTimeZone {
  private readonly apiUrl = inject(API_URL);
  private readonly http = inject(HttpClient);
  private value: string | null = null;
  private loading: Promise<boolean> | null = null;

  /**
   * True once the zone is here. A failure resolves to false: the request is not marked, so the
   * error interceptor has shown the system state already (offline notice or server page).
   */
  ready(): Promise<boolean> {
    if (this.value !== null) return Promise.resolve(true);
    this.loading ??= lastValueFrom(this.http.get<AppSettingsResponse>(`${this.apiUrl}/v1/settings`)).then(
      (settings) => {
        this.value = settings.timeZone;
        return true;
      },
      () => {
        this.loading = null;
        return false;
      },
    );
    return this.loading;
  }

  /** The IANA name of the zone; only after {@link ready} resolved to true. */
  zone(): string {
    if (this.value === null) {
      throw new Error('ServerTimeZone.zone() read before ready() resolved: add serverTimeZoneGuard to the route');
    }
    return this.value;
  }
}
