// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { By } from '@angular/platform-browser';
import { render, screen } from '@testing-library/angular';
import { fireEvent } from '@testing-library/dom';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { TextKey } from '@app/core/errors/error-summary-item';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';
import { ContributorProfile, ProfileKind, PROFILE_KINDS } from '../../models/contributor-profile';
import { ContributorProfileApiService } from '../../services/api/contributor-profile-api.service';
import { ProfileChooser } from './profile-chooser';

const reader: ContributorProfile = { id: 'p-1', displayName: 'Lese Lupe', kind: 'individual', createdAt: '2026-12-01T09:00:00Z' };
const lab: ContributorProfile = { id: 'p-2', displayName: 'Prüfstelle Nord', kind: 'auditor', createdAt: '2026-12-02T09:00:00Z' };
const maker: ContributorProfile = { id: 'p-3', displayName: 'Beispiel GmbH', kind: 'vendor', createdAt: '2026-12-03T09:00:00Z' };

/** A host as S35 step 3: its own legend, hint and rule. */
@Component({
  imports: [ProfileChooser],
  template: `<pa-profile-chooser legendKey="publish.step3.question" [hintKey]="hint()" [kinds]="kinds()" [error]="error()" [(value)]="chosen" />`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {
  readonly hint = signal<string | null>('publish.step3.hint');
  readonly kinds = signal<readonly ProfileKind[]>(PROFILE_KINDS);
  readonly error = signal<TextKey | null>(null);
  readonly chosen = signal<string | null>(null);
}

describe('ProfileChooser (R-PUB-05, R-CTR-01)', () => {
  let mine: ReturnType<typeof vi.fn>;
  let create: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;

  async function openChooser(options: { profiles?: ContributorProfile[]; rejectList?: boolean; created?: ContributorProfile } = {}) {
    mine = options.rejectList ? vi.fn().mockRejectedValue(new Error('offline')) : vi.fn().mockResolvedValue(options.profiles ?? [reader, lab]);
    create = vi.fn().mockResolvedValue(options.created ?? maker);
    announce = vi.fn().mockResolvedValue(undefined);
    const rendered = await render(Host, {
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: ContributorProfileApiService, useValue: { mine, create } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: ProcureAccessStore, useValue: { session: () => ({ id: 'u1', email: 'ada@example.test' }), resendConfirmation: vi.fn() } },
      ],
    });
    await settle(rendered.fixture);
    return rendered;
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  }

  it.each([
    { options: { profiles: [] as ContributorProfile[] }, empty: true },
    { options: {}, empty: false },
    // Without an answer nothing is known: the error interceptor shows the failure, the host no note
    { options: { rejectList: true }, empty: false },
  ])('tells the host whether the loaded profiles offer none, for its note (S51 `contribute.report.noProfile`; %o)', async ({ options, empty }) => {
    const { fixture } = await openChooser(options);

    expect((fixture.debugElement.query(By.directive(ProfileChooser)).componentInstance as ProfileChooser).empty()).toBe(empty);
  });

  it('offers the profiles as radio buttons with name and kind, under the host\'s legend and hint, none preselected', async () => {
    const { fixture } = await openChooser();

    expect(screen.getByRole('group', { name: 'Unter welchem Beitragsprofil soll der Eintrag erscheinen?' })).toBeTruthy();
    const hint = screen.getByText('Angezeigt wird nur der Anzeigename des Profils, nicht Ihr Name und nicht Ihre Organisation.');
    expect(screen.getByRole('radiogroup').getAttribute('aria-describedby')).toBe(hint.id);
    expect(screen.getByRole('radio', { name: 'Lese Lupe · Einzelperson' })).toBeTruthy();
    expect(screen.getByRole('radio', { name: 'Prüfstelle Nord · Prüfstelle im Auftrag' })).toBeTruthy();
    expect(screen.getAllByRole<HTMLInputElement>('radio').some((radio) => radio.checked)).toBe(false);
    expect(fixture.componentInstance.chosen()).toBeNull();
    expect(screen.getByRole('button', { name: 'Neues Beitragsprofil anlegen' })).toBeTruthy();
    await expectNoAxeViolations();
  });

  it('gives the host the id of the chosen profile', async () => {
    const { fixture } = await openChooser();

    screen.getByRole('radio', { name: 'Prüfstelle Nord · Prüfstelle im Auftrag' }).click();
    await settle(fixture);

    expect(fixture.componentInstance.chosen()).toBe('p-2');
  });

  it('shows the profile the host has chosen', async () => {
    const { fixture } = await openChooser();

    fixture.componentInstance.chosen.set('p-1');
    await settle(fixture);

    expect(screen.getByRole<HTMLInputElement>('radio', { name: 'Lese Lupe · Einzelperson' }).checked).toBe(true);
  });

  it('offers only profiles of the kinds the host allows (S55: vendor and auditor)', async () => {
    const { fixture } = await openChooser({ profiles: [reader, lab, maker] });

    fixture.componentInstance.kinds.set(['vendor', 'auditor']);
    await settle(fixture);

    expect(screen.getAllByRole('radio').map((radio) => radio.getAttribute('value'))).toEqual(['p-2', 'p-3']);
  });

  it('shows the host\'s error under the group and links it', async () => {
    const { fixture } = await openChooser();

    fixture.componentInstance.error.set({ key: 'errors.field.requiredChoice' });
    await settle(fixture);

    const error = screen.getByText('Bitte wählen Sie eine Option.');
    expect(screen.getByRole('radiogroup').getAttribute('aria-describedby')?.split(' ')).toContain(error.id);
    await expectNoAxeViolations();
  });

  it.each([{ profiles: [] as ContributorProfile[] }, { rejectList: true }])(
    'shows only the button without a profile or without an answer (%o)',
    async (options) => {
      await openChooser(options);

      expect(screen.queryByRole('radiogroup')).toBeNull();
      expect(screen.getByRole('group', { name: 'Unter welchem Beitragsprofil soll der Eintrag erscheinen?' })).toBeTruthy();
      expect(screen.getByRole('button', { name: 'Neues Beitragsprofil anlegen' })).toBeTruthy();
      await expectNoAxeViolations();
    },
  );

  it('opens S50 as a dialog; the new profile joins the group, is chosen and announced', async () => {
    const { fixture } = await openChooser();

    screen.getByRole('button', { name: 'Neues Beitragsprofil anlegen' }).click();
    await settle(fixture);

    const dialog = screen.getByRole('dialog', { name: 'Beitragsprofil anlegen' });
    expect(dialog.textContent).toContain('Ihre E-Mail-Adresse, Ihr Name und Ihre Organisation werden nie angezeigt');
    expect(screen.getByRole('button', { name: 'Abbrechen' })).toBeTruthy();

    fireEvent.input(screen.getByLabelText('Anzeigename'), { target: { value: 'Beispiel GmbH' } });
    screen.getByRole('radio', { name: 'Für einen Anbieter' }).click();
    screen.getByRole('button', { name: 'Profil anlegen' }).click();
    await settle(fixture);
    await settle(fixture);

    expect(create).toHaveBeenCalledExactlyOnceWith({ displayName: 'Beispiel GmbH', kind: 'vendor' });
    expect(screen.queryByRole('dialog')).toBeNull();
    expect(screen.getByRole<HTMLInputElement>('radio', { name: 'Beispiel GmbH · Anbieter' }).checked).toBe(true);
    expect(fixture.componentInstance.chosen()).toBe('p-3');
    expect(announce).toHaveBeenCalledExactlyOnceWith('contribute.profile.created', { name: 'Beispiel GmbH' });
  });

  it('offers only the allowed kinds in the dialog and changes nothing after „Abbrechen“', async () => {
    const { fixture } = await openChooser();
    fixture.componentInstance.kinds.set(['vendor', 'auditor']);
    await settle(fixture);

    screen.getByRole('button', { name: 'Neues Beitragsprofil anlegen' }).click();
    await settle(fixture);

    const dialog = screen.getByRole('dialog');
    expect([...dialog.querySelectorAll('input[type=radio]')].map((radio) => radio.getAttribute('value'))).toEqual(['vendor', 'auditor']);

    screen.getByRole('button', { name: 'Abbrechen' }).click();
    await settle(fixture);
    await settle(fixture);

    expect(screen.queryByRole('dialog')).toBeNull();
    expect(create).not.toHaveBeenCalled();
    expect(announce).not.toHaveBeenCalled();
    expect(fixture.componentInstance.chosen()).toBeNull();
  });
});
