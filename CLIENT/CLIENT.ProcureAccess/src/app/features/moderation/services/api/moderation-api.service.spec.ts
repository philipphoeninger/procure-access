// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { API_URL } from '@app/app.config';
import { CALLER_SHOWS_FAILURES } from '@app/core/errors/problem-details';

import { ReportedEntry } from '../../models/report';
import { ModerationApiService } from './moderation-api.service';

const ENTRY: ReportedEntry = { kind: 'entry', id: 'e 1', version: 2, displayName: 'Prüfhaus Nord', product: 'BewerberPro', publishedAt: '2026-10-01T09:00:00+00:00' };

describe('ModerationApiService', () => {
  it('reports an entry with the version shown and shows its failures itself (SPEC §8.33)', async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: API_URL, useValue: '/api' }],
    });
    const http = TestBed.inject(HttpTestingController);

    const done = TestBed.inject(ModerationApiService).report(ENTRY, { reason: 'other', description: 'Falsch.' });

    const sent = http.expectOne('/api/v1/directory/entries/e%201/reports');
    const request = sent.request;
    expect(request.method).toBe('POST');
    expect(request.body).toEqual({ version: 2, reason: 'other', description: 'Falsch.' });
    expect(request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    sent.flush(null, { status: 201, statusText: 'Created' });
    await expect(done).resolves.toBeUndefined();
    http.verify();
  });
});
