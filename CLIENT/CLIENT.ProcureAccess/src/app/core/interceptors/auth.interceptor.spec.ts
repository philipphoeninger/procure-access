// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpClient, HttpContext, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';

import { API_URL } from '@app/app.config';
import { BACKGROUND_REQUEST } from '@app/core/errors/problem-details';
import { LoginOverlayService } from '@app/core/session/login-overlay.service';
import { SessionLimits } from '@app/core/session/session-limits';
import { SessionMarker } from '@app/core/session/session-marker';
import { authInterceptor, RETRIED_AFTER_SIGN_IN } from './auth.interceptor';

describe('authInterceptor (expiry headers, 401 → login overlay and retry, ARCHITECTURE §8.3)', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  let requestSignIn: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    requestSignIn = vi.fn();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: API_URL, useValue: '/api' },
        { provide: LoginOverlayService, useValue: { requestSignIn } },
      ],
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  const unauthorized = { status: 401, statusText: 'Unauthorized' };

  /** Lets the interceptor's awaited overlay answer settle (a macrotask), then expects the retry. */
  async function expectRetry(url: string) {
    await new Promise((resolve) => setTimeout(resolve, 0));
    return backend.expectOne(url);
  }

  it('Request_401ThenSignIn_OpensOverlayAndRetriesTheRequestOnce INV:SEC-03', async () => {
    requestSignIn.mockResolvedValue(true);
    const body = { note: 'kept' };

    const request = firstValueFrom(http.post('/api/configurations', body));
    backend.expectOne('/api/configurations').flush('', unauthorized);
    const retry = await expectRetry('/api/configurations');

    expect(requestSignIn).toHaveBeenCalledOnce();
    expect(retry.request.body).toEqual(body);
    expect(retry.request.context.get(RETRIED_AFTER_SIGN_IN)).toBe(true);
    retry.flush({ id: 7 });
    await expect(request).resolves.toEqual({ id: 7 });
  });

  it('Request_401AndOverlayClosed_FailsWithThe401WithoutRetry INV:SEC-03', async () => {
    requestSignIn.mockResolvedValue(false);

    const request = firstValueFrom(http.get('/api/configurations'));
    backend.expectOne('/api/configurations').flush('', unauthorized);

    await expect(request).rejects.toMatchObject({ status: 401 });
    expect(requestSignIn).toHaveBeenCalledOnce();
    backend.expectNone('/api/configurations');
  });

  it('Request_RetryAnswers401Again_FailsWithoutASecondOverlay INV:SEC-03', async () => {
    requestSignIn.mockResolvedValue(true);

    const request = firstValueFrom(http.get('/api/configurations'));
    backend.expectOne('/api/configurations').flush('', unauthorized);
    (await expectRetry('/api/configurations')).flush('', unauthorized);

    await expect(request).rejects.toMatchObject({ status: 401 });
    expect(requestSignIn).toHaveBeenCalledOnce();
  });

  it('SessionProbe_401_IsIgnoredAndOpensNoOverlay INV:SEC-03', async () => {
    const request = firstValueFrom(http.get('/api/v1/auth/session'));
    backend.expectOne('/api/v1/auth/session').flush('', unauthorized);

    await expect(request).rejects.toMatchObject({ status: 401 });
    expect(requestSignIn).not.toHaveBeenCalled();
  });

  it('opens no overlay for a request the user did not ask for', async () => {
    const request = firstValueFrom(
      http.post('/api/v1/configurator/criteria-list-shown', null, {
        context: new HttpContext().set(BACKGROUND_REQUEST, true),
      }),
    );
    backend.expectOne('/api/v1/configurator/criteria-list-shown').flush('', unauthorized);

    await expect(request).rejects.toMatchObject({ status: 401 });
    expect(requestSignIn).not.toHaveBeenCalled();
  });

  it.each([403, 404, 500])('passes a %i on without an overlay', async (status) => {
    const request = firstValueFrom(http.get('/api/configurations'));
    backend.expectOne('/api/configurations').flush('', { status, statusText: 'Error' });

    await expect(request).rejects.toMatchObject({ status });
    expect(requestSignIn).not.toHaveBeenCalled();
  });

  describe('session marker (C225, #484)', () => {
    const answer = (marker: string) => ({ headers: { 'X-Session-Marker': marker } });

    async function get(url: string, options: Parameters<ReturnType<HttpTestingController['expectOne']>['flush']>[1]) {
      const request = firstValueFrom(http.get(url));
      backend.expectOne(url).flush(options?.status ? '' : {}, options);
      await request.catch(() => undefined);
    }

    it('Response_WithAnotherSessionsMarker_CountsAChange INV:SEC-07', async () => {
      const marker = TestBed.inject(SessionMarker);

      await get('/api/v1/account', answer('first'));
      await get('/api/v1/account', answer('first'));
      expect(marker.changed()).toBe(0);

      await get('/api/v1/account', answer('second'));
      expect(marker.changed()).toBe(1);
    });

    it('FailedResponse_WithAnotherSessionsMarker_CountsAChangeToo INV:SEC-07', async () => {
      const marker = TestBed.inject(SessionMarker);
      await get('/api/v1/account', answer('first'));

      await get('/api/v1/projects/x', { status: 404, statusText: 'Not Found', ...answer('second') });

      expect(marker.changed()).toBe(1);
    });

    it('keeps the marker when an answer carries none (a public, cacheable answer)', async () => {
      const marker = TestBed.inject(SessionMarker);
      await get('/api/v1/account', answer('first'));

      await get('/api/v1/catalog/filter-options', {});
      await get('/api/v1/account', answer('first'));

      expect(marker.changed()).toBe(0);
    });
  });

  describe('the marker a request names, and the refused write (S9-06, #543)', () => {
    const base = 'https://procureaccess.de/problems/';
    const sessionChanged = (marker: string) => ({
      status: 409,
      statusText: 'Conflict',
      headers: { 'X-Session-Marker': marker },
    });

    it('Request_ToTheApi_NamesTheMarkerTheTabHoldsAndNoneBeforeTheFirstAnswer INV:SEC-07', async () => {
      const first = firstValueFrom(http.get('/api/v1/account'));
      const before = backend.expectOne('/api/v1/account');
      expect(before.request.headers.has('X-Session-Marker')).toBe(false);
      before.flush({}, { headers: { 'X-Session-Marker': 'first' } });
      await first;

      const write = firstValueFrom(http.put('/api/v1/account/preferences', {}));
      const named = backend.expectOne('/api/v1/account/preferences');
      expect(named.request.headers.get('X-Session-Marker')).toBe('first');
      named.flush({});
      await write;
    });

    it('names no marker to another address than the API (the texts of the web server)', async () => {
      TestBed.inject(SessionMarker).receive('first');

      const texts = firstValueFrom(http.get('./i18n/de.json'));
      const request = backend.expectOne('./i18n/de.json');
      expect(request.request.headers.has('X-Session-Marker')).toBe(false);
      request.flush({});
      await texts;
    });

    it('Write_RefusedAsSessionChanged_IsCountedAndNeverSentAgain INV:SEC-07', async () => {
      const marker = TestBed.inject(SessionMarker);
      marker.receive('first');

      const write = firstValueFrom(http.post('/api/v1/configurations', { name: 'kept' }));
      backend.expectOne('/api/v1/configurations').flush({ type: `${base}session-changed` }, sessionChanged('second'));

      await expect(write).rejects.toMatchObject({ status: 409 });
      expect(marker.refused()).toBe(1);
      // The answer named the session of the browser: the watch asks the probe, and a second try names it.
      expect(marker.changed()).toBe(1);
      expect(marker.current()).toBe('second');
      expect(requestSignIn).not.toHaveBeenCalled();
      backend.expectNone('/api/v1/configurations');
    });

    it('counts no refusal for a request the user did not ask for, and none for another 409', async () => {
      const marker = TestBed.inject(SessionMarker);
      marker.receive('first');

      const background = firstValueFrom(
        http.post('/api/v1/configurator/criteria-list-shown', null, { context: new HttpContext().set(BACKGROUND_REQUEST, true) }),
      );
      backend.expectOne('/api/v1/configurator/criteria-list-shown').flush({ type: `${base}session-changed` }, sessionChanged('first'));
      await background.catch(() => undefined);
      const conflict = firstValueFrom(http.patch('/api/v1/projects/x', {}));
      backend.expectOne('/api/v1/projects/x').flush({ type: `${base}conflict` }, { status: 409, statusText: 'Conflict' });
      await conflict.catch(() => undefined);

      expect(marker.refused()).toBe(0);
    });

    it('Request_RetriedAfterASignIn_NamesTheMarkerOfTheNewSession INV:SEC-07', async () => {
      const marker = TestBed.inject(SessionMarker);
      marker.receive('first');
      requestSignIn.mockResolvedValue(true);

      const request = firstValueFrom(http.post('/api/v1/configurations', {}));
      backend.expectOne('/api/v1/configurations').flush('', unauthorized);
      // The sign-in of the overlay forgets the marker and takes the one of its own session.
      marker.forget();
      marker.receive('second');
      const retry = await expectRetry('/api/v1/configurations');

      expect(retry.request.headers.get('X-Session-Marker')).toBe('second');
      retry.flush({});
      await request;
    });
  });

  describe('expiry headers (job 2, SEC-07)', () => {
    const renewed = {
      'X-Session-Expires-At': '2026-11-17T10:50:00Z',
      'X-Session-Absolute-Expires-At': '2026-11-17T18:00:00Z',
    };

    it('Response_WithExpiryHeaders_MovesTheSessionLimits INV:SEC-07', async () => {
      const limits = TestBed.inject(SessionLimits);
      limits.set('2026-11-17T10:30:00Z', '2026-11-17T18:00:00Z');

      const request = firstValueFrom(http.get('/api/v1/account'));
      backend.expectOne('/api/v1/account').flush({}, { headers: renewed });
      await request;

      expect(limits.expiresAt()).toBe('2026-11-17T10:50:00Z');
      expect(limits.absoluteExpiresAt()).toBe('2026-11-17T18:00:00Z');
    });

    it('FailedResponse_WithExpiryHeaders_MovesTheSessionLimitsToo INV:SEC-07', async () => {
      const limits = TestBed.inject(SessionLimits);

      const request = firstValueFrom(http.get('/api/v1/organizations/x/members'));
      backend
        .expectOne('/api/v1/organizations/x/members')
        .flush('', { status: 404, statusText: 'Not Found', headers: renewed });
      await expect(request).rejects.toMatchObject({ status: 404 });

      expect(limits.expiresAt()).toBe('2026-11-17T10:50:00Z');
      expect(limits.absoluteExpiresAt()).toBe('2026-11-17T18:00:00Z');
    });

    it('keeps the limits when an answer carries no expiry headers', async () => {
      const limits = TestBed.inject(SessionLimits);
      limits.set('2026-11-17T10:30:00Z', '2026-11-17T18:00:00Z');

      const request = firstValueFrom(http.get('/api/v1/catalog/filter-options'));
      backend.expectOne('/api/v1/catalog/filter-options').flush({});
      await request;

      expect(limits.expiresAt()).toBe('2026-11-17T10:30:00Z');
      expect(limits.absoluteExpiresAt()).toBe('2026-11-17T18:00:00Z');
    });
  });
});
