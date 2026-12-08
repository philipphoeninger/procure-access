// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TestBed } from '@angular/core/testing';

import { SessionMarker } from './session-marker';

describe('SessionMarker (the marker of the browser\'s session, C224, #484)', () => {
  it('counts a change only for a marker that differs from the one held', () => {
    const marker = TestBed.inject(SessionMarker);

    marker.receive('first');
    marker.receive('first');
    expect(marker.changed()).toBe(0);

    marker.receive('second');
    marker.receive('second');
    expect(marker.changed()).toBe(1);
  });

  it('takes the first marker after forget() without a change: the session is this tab\'s own', () => {
    const marker = TestBed.inject(SessionMarker);
    marker.receive('first');

    marker.forget();
    marker.receive('second');

    expect(marker.changed()).toBe(0);
  });
});
