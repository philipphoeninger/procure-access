// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Provider } from '@angular/core';

import { ServerTimeZone } from '@app/core/time/server-time-zone';

/**
 * The server's time zone as `serverTimeZoneGuard` leaves it for a page (S8-07): known, without a
 * request. A component test of a page or component that shows a date of the server provides it;
 * `Europe/Berlin` is the default of 🔧 `App:TimeZone`.
 */
export function provideServerTimeZone(zone = 'Europe/Berlin'): Provider {
  const known: Pick<ServerTimeZone, 'ready' | 'zone'> = { ready: () => Promise.resolve(true), zone: () => zone };
  return { provide: ServerTimeZone, useValue: known };
}
