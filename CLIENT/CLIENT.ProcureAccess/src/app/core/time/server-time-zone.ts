// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject, Injectable } from '@angular/core';

import { AppSettings } from '@app/core/settings/app-settings';

/**
 * The application's time zone (🔧 `App:TimeZone`, SPEC §8.17; S8-07, TD-108): every calendar day
 * the server names or checks is a day of this zone — the export's date, the staleness of an entry
 * (R-ENT-07), the expiry of a share link —, so the client shows the day of a date of the server in
 * it too, wherever the browser is. Loaded once per page load with the other settings of the server
 * ({@link AppSettings}); a failure is not kept, so the next {@link ready} asks again.
 *
 * Every page that shows a date of the server waits for {@link ready} before it opens, through
 * `serverTimeZoneGuard`; {@link zone} is read only there (by `injectServerDay`).
 */
@Injectable({ providedIn: 'root' })
export class ServerTimeZone {
  private readonly settings = inject(AppSettings);

  /** True once the zone is here; false after a failure the error interceptor has shown. */
  ready(): Promise<boolean> {
    return this.settings.load();
  }

  /** The IANA name of the zone; only after {@link ready} resolved to true. */
  zone(): string {
    const zone = this.settings.timeZone();
    if (zone === null) {
      throw new Error('ServerTimeZone.zone() read before ready() resolved: add serverTimeZoneGuard to the route');
    }
    return zone;
  }
}
