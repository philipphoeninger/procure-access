// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Location } from '@angular/common';
import { provideLocationMocks } from '@angular/common/testing';
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, RouterOutlet } from '@angular/router';
import { render, screen } from '@testing-library/angular';

import { authGuard } from '@app/core/guards/auth.guard';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { LOGIN_PATH } from '@features/identity/models/login-navigation';

import { ADMIN_REQUESTS_PATH } from '../models/admin';
import { FORBIDDEN_PATH, platformAdminGuard } from './platform-admin.guard';

@Component({ selector: 'pa-test-start', template: '<h1>Start</h1>', changeDetection: ChangeDetectionStrategy.OnPush })
class StartPage {}

@Component({ selector: 'pa-test-admin', template: '<h1>Produktvorschläge</h1>', changeDetection: ChangeDetectionStrategy.OnPush })
class AdminPage {}

@Component({ selector: 'pa-test-forbidden', template: '<h1>Kein Zugriff</h1>', changeDetection: ChangeDetectionStrategy.OnPush })
class ForbiddenPage {}

@Component({ selector: 'pa-test-login', template: '<h1>Anmelden</h1>', changeDetection: ChangeDetectionStrategy.OnPush })
class LoginPage {}

@Component({
  imports: [RouterOutlet],
  template: '<router-outlet /><router-outlet name="login" />',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {}

describe('platformAdminGuard (S81, R-ADM-02; S8-23)', () => {
  let signedIn: boolean;
  let platformAdmin: boolean;

  async function open(): Promise<{ location: Location }> {
    const { fixture } = await render(Host, {
      providers: [
        provideLocationMocks(),
        provideRouter([
          { path: '', component: StartPage },
          { path: ADMIN_REQUESTS_PATH, component: AdminPage, canActivate: [authGuard, platformAdminGuard] },
          { path: FORBIDDEN_PATH, component: ForbiddenPage },
          { path: LOGIN_PATH, component: LoginPage, outlet: 'login' },
        ]),
        {
          provide: ProcureAccessStore,
          useValue: { sessionReady: () => Promise.resolve(), signedIn: () => signedIn, isPlatformAdmin: () => platformAdmin },
        },
      ],
    });
    await TestBed.inject(Router).navigateByUrl(`/${ADMIN_REQUESTS_PATH}`);
    await fixture.whenStable();
    return { location: TestBed.inject(Location) };
  }

  beforeEach(() => {
    signedIn = true;
    platformAdmin = false;
  });

  it('INV:TEN-06 lets a PlatformAdmin through to S81', async () => {
    platformAdmin = true;

    const { location } = await open();

    expect(screen.getByRole('heading', { level: 1, name: 'Produktvorschläge' })).toBeTruthy();
    expect(location.path()).toBe('/verwaltung/produktvorschlaege');
  });

  it('INV:TEN-06 shows „Kein Zugriff“ in place to a signed-in user without the role; the address stays', async () => {
    const { location } = await open();

    expect(screen.getByRole('heading', { level: 1, name: 'Kein Zugriff' })).toBeTruthy();
    expect(screen.queryByRole('heading', { name: 'Produktvorschläge' })).toBeNull();
    expect(location.path()).toBe('/verwaltung/produktvorschlaege');
  });

  it('sends an anonymous visitor to the sign-in first (authGuard comes first)', async () => {
    signedIn = false;

    await open();

    expect(screen.getByRole('heading', { level: 1, name: 'Anmelden' })).toBeTruthy();
    expect(screen.queryByRole('heading', { name: 'Kein Zugriff' })).toBeNull();
  });
});
