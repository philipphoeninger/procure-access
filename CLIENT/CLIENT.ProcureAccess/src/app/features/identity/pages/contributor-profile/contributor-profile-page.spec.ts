// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { afterNextRender, ChangeDetectionStrategy, Component, signal } from '@angular/core';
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

/** A parent that renders its outlet only after the navigation has ended, as S34 renders S34a's (TD-115). */
@Component({
  imports: [RouterOutlet],
  template: '@if (shown()) {<router-outlet />}',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class LateParent {
  protected readonly shown = signal(false);
  constructor() {
    afterNextRender(() => setTimeout(() => this.shown.set(true)));
  }
}

describe('ContributorProfilePage (S50, R-CTR-01)', () => {
  let create: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;
  let setPageTitleState: ReturnType<typeof vi.fn>;
  /** What the page waits for before its announcement: the title of the page it opens is announced. */
  let titleAnnounced: Promise<void>;

  /** Opens S50 through a navigation, as the app does; `returnUrl` travels in its state. `late`: below {@link LateParent}. */
  async function openPage(returnUrl?: unknown, { late = false } = {}) {
    create = vi.fn().mockResolvedValue(stored);
    announce = vi.fn().mockResolvedValue(undefined);
    setPageTitleState = vi.fn();
    titleAnnounced = Promise.resolve();
    const afterTitleAnnouncement = vi.fn(() => titleAnnounced);
    const rendered = await render(Host, {
      routes: [
        late
          ? { path: 'beitragen', component: LateParent, children: [{ path: 'profil', component: ContributorProfilePage }] }
          : { path: 'beitragen/profil', component: ContributorProfilePage },
        { path: 'beitragen', children: [] },
        { path: 'produkte/:id', children: [] },
      ],
      providers: [
        provideTestTranslations(),
        { provide: ContributorProfileApiService, useValue: { create } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState, afterTitleAnnouncement } },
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

  it('INV:A11Y-03 announces the new profile only after the title of the page it opens (TD-115)', async () => {
    const { fixture } = await openPage();
    let resolve!: () => void;
    titleAnnounced = new Promise<void>((done) => (resolve = done));

    await createProfile(fixture);
    expect(announce).not.toHaveBeenCalled();

    resolve();
    await settle(fixture);
    expect(announce).toHaveBeenCalledExactlyOnceWith('contribute.profile.created', { name: 'Lese Lupe' });
  });

  it('keeps the return address of its navigation when a parent renders it after the navigation ended (TD-115)', async () => {
    const { fixture } = await openPage('/produkte/42', { late: true });
    await settle(fixture);
    const navigate = vi.spyOn(fixture.debugElement.injector.get(Router), 'navigateByUrl');

    await createProfile(fixture);

    expect(navigate).toHaveBeenCalledExactlyOnceWith('/produkte/42');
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
