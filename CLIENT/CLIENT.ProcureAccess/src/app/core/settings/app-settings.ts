// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { lastValueFrom } from 'rxjs';

import { API_URL } from '@app/app.config';

/** One external product directory of S84 (SPEC R-EXT-01). */
export interface ExternalDirectory {
  name: string;
  /** An `https://` address; the server checks it at its start. */
  url: string;
  description: string | null;
}

/** The answer of `GET /api/v1/settings` (SPEC §8.17, §8.39). */
export interface AppSettingsResponse {
  /** 🔧 `App:TimeZone` as an IANA name, e.g. `Europe/Berlin`. */
  timeZone: string;
  /** 🔧 `Contact:Advice`: `https://…` or `mailto:…`; null while none is configured. */
  adviceUrl: string | null;
  /** 🔧 `ExternalDirectories`; empty while none is configured. */
  externalDirectories: ExternalDirectory[];
}

/**
 * The settings of the application the server decides (SPEC §8.17, §8.39): its time zone (S8-07), the
 * advice address and the external product directories (S9-20). Loaded once per page load; a failure
 * is not kept, so the next {@link load} asks again. `serverTimeZoneGuard` waits for them before
 * S32 and S40 open; until they are here there is no advice address and no directory.
 */
@Injectable({ providedIn: 'root' })
export class AppSettings {
  private readonly apiUrl = inject(API_URL);
  private readonly http = inject(HttpClient);
  private readonly answer = signal<AppSettingsResponse | null>(null);
  private loading: Promise<boolean> | null = null;

  /** The IANA name of the server's time zone; null until {@link load} resolved to true. */
  readonly timeZone = computed(() => this.answer()?.timeZone ?? null);
  // `?.`/`??` on the members too: for an hour after the deployment of S9-20 a browser may still hold
  // the cached answer without them (SPEC §8.17).
  readonly adviceUrl = computed(() => this.answer()?.adviceUrl ?? null);
  readonly externalDirectories = computed<readonly ExternalDirectory[]>(() => this.answer()?.externalDirectories ?? []);

  /**
   * True once the settings are here. A failure resolves to false: the request is not marked, so the
   * error interceptor has shown the system state already (offline notice or server page).
   */
  load(): Promise<boolean> {
    if (this.answer() !== null) return Promise.resolve(true);
    this.loading ??= lastValueFrom(this.http.get<AppSettingsResponse>(`${this.apiUrl}/v1/settings`)).then(
      (settings) => {
        this.answer.set(settings);
        return true;
      },
      () => {
        this.loading = null;
        return false;
      },
    );
    return this.loading;
  }
}
