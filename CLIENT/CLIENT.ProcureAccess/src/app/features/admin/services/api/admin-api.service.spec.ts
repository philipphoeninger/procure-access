// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { API_URL } from '@app/app.config';
import { CALLER_SHOWS_FAILURES } from '@app/core/errors/problem-details';

import { AdminApiService } from './admin-api.service';

describe('AdminApiService (SPEC §8.29, §8.31; R-ADM-02)', () => {
  let api: AdminApiService;
  let backend: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: API_URL, useValue: '/api' }],
    });
    api = TestBed.inject(AdminApiService);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  it('reads the open requests and shows their failures itself', async () => {
    const answer = api.requests();

    const request = backend.expectOne('/api/v1/admin/product-identity-requests');
    expect(request.request.method).toBe('GET');
    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    request.flush({ total: 0, requests: [] });
    await expect(answer).resolves.toEqual({ total: 0, requests: [] });
  });

  it('accepts a request without a body', async () => {
    const answer = api.accept('r/1');

    const request = backend.expectOne('/api/v1/admin/product-identity-requests/r%2F1/accept');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toBeNull();
    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    request.flush({ softwareProductId: 'p-1', requesterNotified: true });
    await expect(answer).resolves.toEqual({ softwareProductId: 'p-1', requesterNotified: true });
  });

  it('rejects a request with its reason', async () => {
    const answer = api.reject('r-1', 'Schon im Verzeichnis.');

    const request = backend.expectOne('/api/v1/admin/product-identity-requests/r-1/reject');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ reason: 'Schon im Verzeichnis.' });
    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    request.flush({ requesterNotified: false });
    await expect(answer).resolves.toEqual({ requesterNotified: false });
  });

  it('merges the duplicate into the target', async () => {
    const answer = api.merge('dup-1', 'target-1');

    const request = backend.expectOne('/api/v1/admin/products/dup-1/merge');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ targetProductId: 'target-1' });
    expect(request.request.context.get(CALLER_SHOWS_FAILURES)).toBe(true);
    request.flush({ softwareProductId: 'dup-1', targetProductId: 'target-1' });
    await expect(answer).resolves.toEqual({ softwareProductId: 'dup-1', targetProductId: 'target-1' });
  });
});
