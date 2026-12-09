// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { render, screen } from '@testing-library/angular';
import { fireEvent } from '@testing-library/dom';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';
import { ContributorProfile } from '../../models/contributor-profile';
import { ContributorProfileApiService } from '../../services/api/contributor-profile-api.service';
import { ContributorProfilePage } from './contributor-profile-page';

const stored: ContributorProfile = { id: 'p-1', displayName: 'Lese Lupe', kind: 'individual', createdAt: '2026-12-07T09:00:00Z' };

@Component({
  imports: [RouterOutlet],
  template: '<main id="main"><router-outlet /></main>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {}

describe('ContributorProfilePage (S50, R-CTR-01)', () => {
  let create: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;
  let setPageTitleState: ReturnType<typeof vi.fn>;

  /** Opens S50 through a navigation, as the app does; `returnUrl` travels in its state. */
  async function openPage(returnUrl?: unknown) {
    create = vi.fn().mockResolvedValue(stored);
    announce = vi.fn().mockResolvedValue(undefined);
    setPageTitleState = vi.fn();
    const rendered = await render(Host, {
      routes: [
        { path: 'beitragen/profil', component: ContributorProfilePage },
        { path: 'beitragen', children: [] },
        { path: 'produkte/:id', children: [] },
      ],
      providers: [
        provideTestTranslations(),
        { provide: ContributorProfileApiService, useValue: { create } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState } },
        { provide: ProcureAccessStore, useValue: { session: () => ({ id: 'u1', email: 'ada@example.test' }), resendConfirmation: vi.fn() } },
      ],
    });
    const router = rendered.fixture.debugElement.injector.get(Router);
    await router.navigate(['beitragen', 'profil'], returnUrl === undefined ? {} : { state: { returnUrl } });
    await rendered.fixture.whenStable();
    return rendered;
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  }

  async function createProfile(fixture: { whenStable(): Promise<unknown> }) {
    fireEvent.input(screen.getByLabelText('Anzeigename'), { target: { value: 'Lese Lupe' } });
    screen.getByRole('radio', { name: 'Als Einzelperson' }).click();
    screen.getByRole('button', { name: 'Profil anlegen' }).click();
    await settle(fixture);
  }

  it('shows the H1, the intro that names what is never shown, and the form', async () => {
    await openPage();

    expect(screen.getByRole('heading', { level: 1, name: 'Beitragsprofil anlegen' })).toBeTruthy();
    expect(screen.getByText(/Ihre E-Mail-Adresse, Ihr Name und Ihre Organisation werden nie angezeigt/)).toBeTruthy();
    expect(screen.getByLabelText('Anzeigename')).toBeTruthy();
    expect(screen.getByRole('button', { name: 'Profil anlegen' })).toBeTruthy();
    expect(screen.queryByRole('button', { name: 'Abbrechen' })).toBeNull();
    await expectNoAxeViolations();
  });

  it('marks the page title while the error summary shows', async () => {
    const { fixture } = await openPage();

    screen.getByRole('button', { name: 'Profil anlegen' }).click();
    await settle(fixture);

    expect(setPageTitleState).toHaveBeenLastCalledWith({ error: true });
  });

  it('opens „Meine Beiträge“ S53 after the profile is created and announces it with the stored name', async () => {
    const { fixture } = await openPage();
    const navigate = vi.spyOn(fixture.debugElement.injector.get(Router), 'navigateByUrl');

    await createProfile(fixture);

    expect(navigate).toHaveBeenCalledExactlyOnceWith('/beitragen');
    expect(announce).toHaveBeenCalledExactlyOnceWith('contribute.profile.created', { name: 'Lese Lupe' });
  });

  it('opens the page its caller named in the router state', async () => {
    const { fixture } = await openPage('/produkte/42?ansicht=berichte');
    const navigate = vi.spyOn(fixture.debugElement.injector.get(Router), 'navigateByUrl');

    await createProfile(fixture);

    expect(navigate).toHaveBeenCalledExactlyOnceWith('/produkte/42?ansicht=berichte');
  });

  it('never follows a return address of another site (open redirect)', async () => {
    const { fixture } = await openPage('https://example.test/produkte');
    const navigate = vi.spyOn(fixture.debugElement.injector.get(Router), 'navigateByUrl');

    await createProfile(fixture);

    expect(navigate).toHaveBeenCalledExactlyOnceWith('/beitragen');
  });
});
