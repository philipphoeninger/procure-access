// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TestBed } from '@angular/core/testing';

import { browserTimeZone, restoreBrowserTimeZone, useBrowserTimeZone } from '@app/testing/browser-time-zone';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';

import { injectServerDay, injectServerToday, serverDayFormat, serverToday } from './server-day';

/** The day the browser would show without the server's zone: the format before S8-07. */
const browserDay = (isoDateTime: string) => new Intl.DateTimeFormat('de', { dateStyle: 'medium' }).format(new Date(isoDateTime));

// Moments whose day in Europe/Berlin differs from the day in UTC or in Los Angeles: just after
// Berlin's midnight in summer (CEST) and in winter (CET), and a Berlin morning that is the evening
// before in Los Angeles. The server counts these days (AppTimeZone.DayOf; S7-16, R-ENT-07).
const MOMENTS = [
  { at: '2026-05-13T22:30:00Z', serverDay: '14.05.2026' },
  { at: '2026-01-14T23:30:00+00:00', serverDay: '15.01.2026' },
  { at: '2026-05-14T05:00:00Z', serverDay: '14.05.2026' },
];

describe('serverDayFormat (S8-07, TD-108)', () => {
  afterEach(() => restoreBrowserTimeZone());

  for (const zone of ['UTC', 'America/Los_Angeles']) {
    it(`shows the server's day with the browser in ${zone}, where the browser's own day differs`, () => {
      useBrowserTimeZone(zone);
      expect(browserTimeZone()).toBe(zone);
      const serverDay = serverDayFormat('de', 'Europe/Berlin');

      for (const moment of MOMENTS) {
        expect(serverDay(moment.at)).toBe(moment.serverDay);
      }
      // the browser's zone really is another one: without the server's zone some day differs
      expect(MOMENTS.some((moment) => browserDay(moment.at) !== moment.serverDay)).toBe(true);
    });
  }

  it('follows the zone the server names, not a fixed one', () => {
    useBrowserTimeZone('Europe/Berlin');

    expect(serverDayFormat('de', 'America/Los_Angeles')('2026-05-14T05:00:00Z')).toBe('13.05.2026');
    expect(serverDayFormat('de', 'Europe/Berlin')('2026-05-14T05:00:00Z')).toBe('14.05.2026');
  });

  it('injectServerDay formats in the zone of ServerTimeZone and the language of the page', () => {
    useBrowserTimeZone('America/Los_Angeles');
    TestBed.configureTestingModule({ providers: [provideServerTimeZone('Europe/Berlin')] });

    const serverDay = TestBed.runInInjectionContext(() => injectServerDay());

    expect(serverDay('2026-05-13T22:30:00Z')).toBe('14.05.2026');
  });
});

describe('serverToday (TD-116, S9-05)', () => {
  afterEach(() => {
    restoreBrowserTimeZone();
    vi.useRealTimers();
  });

  it("is the server's day as yyyy-MM-dd, also where the browser's day is another one", () => {
    useBrowserTimeZone('UTC');

    // 22:30 UTC on 13 May is already 14 May in Berlin; the browser in UTC would say the 13th
    expect(serverToday('Europe/Berlin', new Date('2026-05-13T22:30:00Z'))).toBe('2026-05-14');
    expect(serverToday('America/Los_Angeles', new Date('2026-01-01T05:00:00Z'))).toBe('2025-12-31');
  });

  it('injectServerToday asks the clock at each call, so a page open past midnight moves on', () => {
    vi.useFakeTimers({ now: new Date('2026-12-22T22:30:00Z'), toFake: ['Date'] });
    TestBed.configureTestingModule({ providers: [provideServerTimeZone('Europe/Berlin')] });
    const today = TestBed.runInInjectionContext(() => injectServerToday());

    expect(today()).toBe('2026-12-22');
    vi.setSystemTime(new Date('2026-12-22T23:30:00Z'));
    expect(today()).toBe('2026-12-23');
  });
});
