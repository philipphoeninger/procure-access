// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT } from '@angular/common';
import { inject } from '@angular/core';

/**
 * The day of a point in time (an ISO date-time from the API, e.g. `publishedAt`) as the page's
 * language writes it, „14.05.2026“ in German — the format S40 shows (`directory.result.updated`).
 * Call in an injection context; the returned function formats any number of values.
 */
export function injectPublishedDay(): (isoDateTime: string) => string {
  const language = inject(DOCUMENT).documentElement.lang || 'de';
  const format = new Intl.DateTimeFormat(language, { dateStyle: 'medium' });
  return (isoDateTime) => format.format(new Date(isoDateTime));
}
