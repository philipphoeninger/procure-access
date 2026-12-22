// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT } from '@angular/common';
import { inject } from '@angular/core';

import { ServerTimeZone } from '@app/core/time/server-time-zone';

/**
 * The day of a point in time (an ISO date-time from the API, e.g. `publishedAt`) in `timeZone`, as
 * `language` writes it: „14.05.2026“ in German. The one formatter of a date of the server (S8-07,
 * TD-108); its zone is the server's, so the day is the one the server counts wherever the browser
 * is. A calendar day the API sends as `yyyy-MM-dd` needs no zone: `formatGermanDate`.
 */
export function serverDayFormat(language: string, timeZone: string): (isoDateTime: string) => string {
  const format = new Intl.DateTimeFormat(language, { dateStyle: 'medium', timeZone });
  return (isoDateTime) => format.format(new Date(isoDateTime));
}

/**
 * {@link serverDayFormat} in the page's language and the server's 🔧 `App:TimeZone` — the format
 * S40 – S42, S14, S15 and S30 show. Call in an injection context of a page whose route waits for
 * `serverTimeZoneGuard`; the returned function formats any number of values.
 */
export function injectServerDay(): (isoDateTime: string) => string {
  const language = inject(DOCUMENT).documentElement.lang || 'de';
  return serverDayFormat(language, inject(ServerTimeZone).zone());
}

/**
 * Today in `timeZone` as `yyyy-MM-dd` — the day the server counts as today (🔧 `App:TimeZone`)
 * when it checks that a date is not in the future (TD-116, S9-05). Near midnight it may differ
 * from the browser's day (`todayIsoDate`), which only a browser in another zone would show.
 */
export function serverToday(timeZone: string, now: Date = new Date()): string {
  const parts = new Intl.DateTimeFormat('en-US', { timeZone, year: 'numeric', month: '2-digit', day: '2-digit' }).formatToParts(now);
  const part = (type: Intl.DateTimeFormatPartTypes) => parts.find((p) => p.type === type)?.value ?? '';
  return `${part('year')}-${part('month')}-${part('day')}`;
}

/**
 * {@link serverToday} in the server's 🔧 `App:TimeZone`, asked anew at each call (a page may stay
 * open past midnight). Call in an injection context of a page whose route waits for
 * `serverTimeZoneGuard` (S34a, S55).
 */
export function injectServerToday(): () => string {
  const zone = inject(ServerTimeZone).zone();
  return () => serverToday(zone);
}

/**
 * The time of day of a point in time in `timeZone`, as `language` writes it: „14:05“ in German.
 * Next to the day where the day alone does not tell two things apart (`criteria.saved.option.time`,
 * S8-27, O-S8-6).
 */
export function serverTimeFormat(language: string, timeZone: string): (isoDateTime: string) => string {
  const format = new Intl.DateTimeFormat(language, { timeStyle: 'short', timeZone });
  return (isoDateTime) => format.format(new Date(isoDateTime));
}

/** {@link serverTimeFormat} as {@link injectServerDay}: the page's language and the server's zone. */
export function injectServerTime(): (isoDateTime: string) => string {
  const language = inject(DOCUMENT).documentElement.lang || 'de';
  return serverTimeFormat(language, inject(ServerTimeZone).zone());
}
