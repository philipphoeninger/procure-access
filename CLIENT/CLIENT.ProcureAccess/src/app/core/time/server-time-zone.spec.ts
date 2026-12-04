// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';

import { API_URL } from '@app/app.config';
import { serverTimeZoneGuard } from '@app/core/guards/server-time-zone.guard';

import { ServerTimeZone } from './server-time-zone';

describe('ServerTimeZone (SPEC §8.17, S8-07)', () => {
  let timeZone: ServerTimeZone;
  let backend: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: API_URL, useValue: '/api' }],
    });
    timeZone = TestBed.inject(ServerTimeZone);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  it('reads the zone from the server once, for every caller', async () => {
    const first = timeZone.ready();
    const second = timeZone.ready();
    backend.expectOne({ method: 'GET', url: '/api/v1/settings' }).flush({ timeZone: 'Europe/Vienna' });

    expect(await first).toBe(true);
    expect(await second).toBe(true);
    expect(timeZone.zone()).toBe('Europe/Vienna');
    expect(await timeZone.ready()).toBe(true);
  });

  it('answers false on a failure and asks again next time', async () => {
    const failed = timeZone.ready();
    backend.expectOne('/api/v1/settings').flush(null, { status: 500, statusText: 'Server Error' });
    expect(await failed).toBe(false);

    const retried = timeZone.ready();
    backend.expectOne('/api/v1/settings').flush({ timeZone: 'Europe/Berlin' });
    expect(await retried).toBe(true);
  });

  it('refuses to answer a zone it has not loaded', () => {
    expect(() => timeZone.zone()).toThrowError(/before ready\(\) resolved/);
  });

  it('lets a page open only once the zone is known, and not after a failure (serverTimeZoneGuard)', async () => {
    const guard = () =>
      TestBed.runInInjectionContext(() => serverTimeZoneGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot) as Promise<boolean>);

    const refused = guard();
    backend.expectOne('/api/v1/settings').flush(null, { status: 0, statusText: 'Unknown Error' });
    expect(await refused).toBe(false);

    const opened = guard();
    backend.expectOne('/api/v1/settings').flush({ timeZone: 'Europe/Berlin' });
    expect(await opened).toBe(true);
    expect(timeZone.zone()).toBe('Europe/Berlin');
  });
});
