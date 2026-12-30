// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Component, inject, signal, WritableSignal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { provideRouter, Router, RouterOutlet } from '@angular/router';
import { render, screen } from '@testing-library/angular';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { AccountApiService } from '@app/features/identity/services/api/account-api.service';
import { AuthService } from '@app/features/identity/services/auth.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ReportedEntry } from '../../models/report';
import { ReportAction } from './report-action';

const ENTRY: ReportedEntry = { kind: 'entry', id: 'e-1', version: 1, displayName: 'Prüfhaus Nord', product: 'BewerberPro', publishedAt: '2026-10-01T09:00:00+00:00' };

@Component({ template: 'Anmelden' })
class LoginStub {}

@Component({ imports: [ReportAction], template: '<p id="who">Prüfhaus Nord</p><pa-report-action [item]="entry" describedBy="who" />' })
class PageStub {
  protected readonly entry = ENTRY;
}

@Component({ imports: [RouterOutlet], template: '<router-outlet /><router-outlet name="login" />' })
class Shell {
  readonly router = inject(Router);
}

describe('ReportAction (R-MOD-01)', () => {
  let signedIn: WritableSignal<boolean>;
  let account: ReturnType<typeof vi.fn>;
  let open: ReturnType<typeof vi.fn>;

  async function renderPage(session: 'signedIn' | 'anonymous', emailConfirmed = true) {
    signedIn = signal(session === 'signedIn');
    account = vi.fn().mockResolvedValue({ email: 'ada@example.test', emailConfirmed });
    open = vi.fn();
    const rendered = await render(Shell, {
      providers: [
        provideTestTranslations(),
        provideRouter([
          { path: 'seite', component: PageStub },
          { path: 'registrieren', component: LoginStub },
          { path: 'anmelden', component: LoginStub, outlet: 'login' },
        ]),
        { provide: MatDialog, useValue: { open } },
        { provide: AccountApiService, useValue: { get: account } },
        {
          provide: AuthService,
          useFactory: () => {
            const router = inject(Router);
            return { showLogin: () => router.navigate([{ outlets: { login: ['anmelden'] } }]) };
          },
        },
        { provide: A11yAnnouncerService, useValue: { announce: vi.fn().mockResolvedValue(undefined) } },
        {
          provide: ProcureAccessStore,
          useValue: {
            signedIn,
            session: () => ({ email: 'ada@example.test' }),
            resendConfirmation: vi.fn(),
            incrementLoadingCount: vi.fn(),
            decrementLoadingCount: vi.fn(),
          },
        },
      ],
    });
    const router = TestBed.inject(Router);
    await router.navigateByUrl('/seite');
    await rendered.fixture.whenStable();
    const settle = async () => {
      for (let turn = 0; turn < 3; turn++) {
        await new Promise((resolve) => setTimeout(resolve));
        await rendered.fixture.whenStable();
      }
    };
    return { ...rendered, router, settle };
  }

  const button = () => screen.getByRole('button', { name: 'Eintrag melden' });
  const closeLogin = (router: Router) => router.navigate([{ outlets: { login: null } }]);

  it('opens S90 for the item, with the focus to return to the button, which the given text describes', async () => {
    const { settle } = await renderPage('signedIn');
    expect(button().getAttribute('aria-describedby')).toBe('who');

    button().click();
    await settle();

    expect(open).toHaveBeenCalledOnce();
    expect(open.mock.calls[0]?.[1]).toMatchObject({ data: ENTRY, restoreFocus: button(), autoFocus: 'first-heading' });
  });

  it('opens one dialog for two clicks', async () => {
    const { settle } = await renderPage('signedIn');

    button().click();
    button().click();
    await settle();

    expect(open).toHaveBeenCalledOnce();
  });

  it('INV:SEC-10 shows and focuses the notice of an unconfirmed address instead of S90, and opens S90 once it is confirmed', async () => {
    const { settle } = await renderPage('signedIn', false);

    button().click();
    await settle();

    expect(open).not.toHaveBeenCalled();
    const text = screen.getByText(/Bitte bestätigen Sie zuerst Ihre E-Mail-Adresse\./);
    expect(document.activeElement?.contains(text)).toBe(true);
    expect(screen.getByRole('button', { name: 'Bestätigungs-E-Mail erneut senden' })).toBeTruthy();
    await expectNoAxeViolations();

    account.mockResolvedValue({ email: 'ada@example.test', emailConfirmed: true });
    button().click();
    await settle();
    expect(open).toHaveBeenCalledOnce();
    expect(screen.queryByText(/Bitte bestätigen Sie zuerst/)).toBeNull();
  });

  it('opens nothing when the account cannot be read; the error interceptor shows why', async () => {
    const { settle } = await renderPage('signedIn');
    account.mockRejectedValueOnce(new Error('offline'));

    button().click();
    await settle();
    expect(open).not.toHaveBeenCalled();

    button().click();
    await settle();
    expect(open).toHaveBeenCalledOnce();
  });

  it('signed out: S01 opens over the page first, S90 after the sign-in', async () => {
    const { router, settle } = await renderPage('anonymous');

    button().click();
    await settle();
    expect(router.url).toBe('/seite(login:anmelden)');
    expect(account).not.toHaveBeenCalled();
    expect(open).not.toHaveBeenCalled();

    signedIn.set(true);
    await closeLogin(router);
    await settle();
    expect(router.url).toBe('/seite');
    expect(open).toHaveBeenCalledOnce();
  });

  it('signed out: S01 closed without a sign-in forgets the wish; a later sign-in opens nothing', async () => {
    const { router, settle } = await renderPage('anonymous');

    button().click();
    await settle();
    await closeLogin(router);
    await settle();
    signedIn.set(true);
    await settle();
    expect(open).not.toHaveBeenCalled();
    expect(account).not.toHaveBeenCalled();

    button().click();
    await settle();
    expect(open).toHaveBeenCalledOnce();
  });

  it('signed out: leaving the page from S01 (S02 „Konto erstellen“) forgets the wish', async () => {
    const { router, settle } = await renderPage('anonymous');

    button().click();
    await settle();
    signedIn.set(true);
    await router.navigate([{ outlets: { primary: ['registrieren'], login: null } }]);
    await settle();

    expect(account).not.toHaveBeenCalled();
    expect(open).not.toHaveBeenCalled();
  });
});
