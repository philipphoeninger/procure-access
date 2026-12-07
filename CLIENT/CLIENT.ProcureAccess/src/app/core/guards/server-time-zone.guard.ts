// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';

import { ServerTimeZone } from '@app/core/time/server-time-zone';

/**
 * Opens a page that shows a date of the server only once the server's time zone is known (S8-07,
 * TD-108), so `injectServerDay` can format its days. If the zone cannot be read, the page does not
 * open and the error interceptor shows the system state (offline notice or server page), as for
 * the configurator's settings (S5-22). The zone is read once per page load; later navigations pass
 * at once.
 */
export const serverTimeZoneGuard: CanActivateFn = () => inject(ServerTimeZone).ready();
