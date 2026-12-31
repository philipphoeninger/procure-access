// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Provider, signal } from '@angular/core';

import { AppSettings, ExternalDirectory } from '@app/core/settings/app-settings';

/**
 * The advice address and the external directories as a page finds them after `serverTimeZoneGuard`
 * (S9-20), without a request. Nothing is configured by default, as in `appsettings.json`.
 */
export function provideAppSettings({
  adviceUrl = null,
  externalDirectories = [],
}: { adviceUrl?: string | null; externalDirectories?: ExternalDirectory[] } = {}): Provider {
  const known: Pick<AppSettings, 'adviceUrl' | 'externalDirectories'> = {
    adviceUrl: signal(adviceUrl),
    externalDirectories: signal(externalDirectories),
  };
  return { provide: AppSettings, useValue: known };
}
