// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { render, screen } from '@testing-library/angular';
import { fireEvent } from '@testing-library/dom';

import { ProcureAccessStore } from '@app/core/state/app.store';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';
import { ContributorProfile, ProfileKind } from '../../models/contributor-profile';
import { ContributorProfileApiService } from '../../services/api/contributor-profile-api.service';
import { ProfileForm } from './profile-form';

const base = 'https://procureaccess.de/problems/';
const stored: ContributorProfile = { id: 'p-1', displayName: 'Lese Lupe', kind: 'individual', createdAt: '2026-12-07T09:00:00Z' };

describe('ProfileForm (S50, R-CTR-01)', () => {
  let create: ReturnType<typeof vi.fn>;
  let created: ReturnType<typeof vi.fn<(profile: ContributorProfile) => void>>;
  let cancelled: ReturnType<typeof vi.fn<() => void>>;
  let errorsShown: ReturnType<typeof vi.fn<(shown: boolean) => void>>;

  async function openForm(options: { rejectWith?: unknown; kinds?: readonly ProfileKind[]; cancelable?: boolean } = {}) {
    create = options.rejectWith === undefined ? vi.fn().mockResolvedValue(stored) : vi.fn().mockRejectedValue(options.rejectWith);
    created = vi.fn<(profile: ContributorProfile) => void>();
    cancelled = vi.fn<() => void>();
    errorsShown = vi.fn<(shown: boolean) => void>();
    return render(ProfileForm, {
      inputs: { ...(options.kinds ? { kinds: options.kinds } : {}), cancelable: options.cancelable ?? false },
      on: {
        created: (profile) => created(profile),
        cancelled: () => cancelled(),
        errorsShown: (shown) => errorsShown(shown),
      },
      providers: [
        provideTestTranslations(),
        { provide: ContributorProfileApiService, useValue: { create } },
        { provide: ProcureAccessStore, useValue: { session: () => ({ id: 'u1', email: 'ada@example.test' }), resendConfirmation: vi.fn() } },
      ],
    });
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  }

  async function submit(fixture: { whenStable(): Promise<unknown> }) {
    screen.getByRole('button', { name: 'Profil anlegen' }).click();
    await settle(fixture);
  }

  function nameField(): HTMLInputElement {
    return screen.getByLabelText<HTMLInputElement>('Anzeigename');
  }

  function fillName(value: string) {
    fireEvent.input(nameField(), { target: { value } });
  }

  it('shows the required note, the name with the pseudonymity hint and the four kinds without a preselection', async () => {
    await openForm();

    expect(screen.getByText('Alle Felder ohne „(optional)“ müssen ausgefüllt werden.')).toBeTruthy();
    const hint = screen.getByText(/wählen Sie einen Namen, der keine Rückschlüsse auf Sie zulässt/);
    expect(nameField().getAttribute('aria-describedby')).toContain(hint.id);
    expect(screen.getByRole('group', { name: 'Als wer schreiben Sie?' })).toBeTruthy();
    expect(screen.getAllByRole('radio').map((radio) => radio.getAttribute('value'))).toEqual([
      'individual',
      'institution',
      'vendor',
      'auditor',
    ]);
    expect(screen.getByRole('radio', { name: 'Als Einzelperson' })).toBeTruthy();
    expect(screen.getByRole('radio', { name: 'Für eine Organisation' })).toBeTruthy();
    expect(screen.getByRole('radio', { name: 'Für einen Anbieter' })).toBeTruthy();
    expect(screen.getByRole('radio', { name: 'Für eine Prüfstelle' })).toBeTruthy();
    expect(screen.getAllByRole<HTMLInputElement>('radio').some((radio) => radio.checked)).toBe(false);
    expect(screen.queryByRole('button', { name: 'Abbrechen' })).toBeNull();
    await expectNoAxeViolations();
  });

  it('offers only the kinds it is given (S55: vendor and auditor)', async () => {
    await openForm({ kinds: ['vendor', 'auditor'] });

    expect(screen.getAllByRole('radio').map((radio) => radio.getAttribute('value'))).toEqual(['vendor', 'auditor']);
  });

  it('lists the missing name and kind in the error summary and sends nothing (Handoff §6.4)', async () => {
    const { fixture } = await openForm();

    await submit(fixture);

    expect(screen.getByRole('heading', { level: 2, name: /2 Angaben müssen noch korrigiert werden/ })).toBeTruthy();
    expect(screen.getByRole('link', { name: /Anzeigename: Bitte geben Sie Anzeigename an/ }).getAttribute('href')).toBe(`#${nameField().id}`);
    const firstKind = screen.getByRole('radio', { name: 'Als Einzelperson' });
    expect(screen.getByRole('link', { name: /Als wer schreiben Sie\?: Bitte wählen Sie eine Option\./ }).getAttribute('href')).toBe(
      `#${firstKind.id}`,
    );
    const error = screen.getAllByText('Bitte wählen Sie eine Option.').find((element) => element.tagName === 'P')!;
    expect(screen.getByRole('radiogroup').getAttribute('aria-describedby')).toBe(error.id);
    expect(errorsShown).toHaveBeenLastCalledWith(true);
    expect(create).not.toHaveBeenCalled();
    await expectNoAxeViolations();
  });

  it('counts the 60 characters on the normal form: spaces at the ends and runs of spaces do not count (SPEC §7.2)', async () => {
    const { fixture } = await openForm();
    screen.getByRole('radio', { name: 'Als Einzelperson' }).click();

    fillName(`  ${'a'.repeat(30)}    ${'b'.repeat(30)}  `);
    await submit(fixture);

    expect(screen.getAllByText('Bitte kürzen Sie den Text auf höchstens 60 Zeichen. Derzeit sind es 61.').length).toBeGreaterThan(0);
    expect(create).not.toHaveBeenCalled();

    fillName(`  ${'a'.repeat(29)}    ${'b'.repeat(30)}  `);
    await submit(fixture);

    expect(create).toHaveBeenCalledExactlyOnceWith({ displayName: `${'a'.repeat(29)} ${'b'.repeat(30)}`, kind: 'individual' });
  });

  it('sends the name in its normal form (trimmed, one space, NFC) with the kind and emits the stored profile', async () => {
    const { fixture } = await openForm();

    fillName('  Zoe\u0301   Lupe ');
    screen.getByRole('radio', { name: 'Für eine Prüfstelle' }).click();
    await submit(fixture);

    expect(create).toHaveBeenCalledExactlyOnceWith({ displayName: 'Zo\u00e9 Lupe', kind: 'auditor' });
    expect(created).toHaveBeenCalledExactlyOnceWith(stored);
    expect(errorsShown).toHaveBeenLastCalledWith(false);

    // Still unavailable while the host leaves: a second click sends nothing.
    expect(screen.getByRole('button', { name: 'Profil anlegen' }).getAttribute('aria-disabled')).toBe('true');
    await submit(fixture);
    expect(create).toHaveBeenCalledOnce();
  });

  it('shows „Diesen Anzeigenamen gibt es schon“ at the field and in the summary for 409 display-name-taken, until the name is edited', async () => {
    const { fixture } = await openForm({
      rejectWith: new HttpErrorResponse({ status: 409, error: { type: `${base}display-name-taken` } }),
    });

    fillName('Lese Lupe');
    screen.getByRole('radio', { name: 'Als Einzelperson' }).click();
    await submit(fixture);

    const text = 'Diesen Anzeigenamen gibt es schon. Bitte wählen Sie einen anderen.';
    expect(screen.getByRole('link', { name: `Anzeigename: ${text}` }).getAttribute('href')).toBe(`#${nameField().id}`);
    const fieldError = screen.getAllByText(text).find((element) => element.closest('mat-error'))!;
    expect(nameField().getAttribute('aria-describedby')).toContain(fieldError.closest('mat-error')!.id);
    expect(nameField().getAttribute('aria-invalid')).toBe('true');
    expect(created).not.toHaveBeenCalled();
    expect(nameField().value).toBe('Lese Lupe');
    await expectNoAxeViolations();

    fillName('Lese Lupe 2');
    await settle(fixture);

    expect(screen.queryAllByText(text).some((element) => element.closest('mat-error'))).toBe(false);
  });

  it('shows the confirmation notice with „erneut senden“ when the address is not confirmed, and keeps the input (SEC-10)', async () => {
    const { fixture } = await openForm({
      rejectWith: new HttpErrorResponse({ status: 403, error: { type: `${base}email-unconfirmed` } }),
    });

    fillName('Lese Lupe');
    screen.getByRole('radio', { name: 'Als Einzelperson' }).click();
    await submit(fixture);

    expect(screen.getByText(/Bitte bestätigen Sie zuerst Ihre E-Mail-Adresse/)).toBeTruthy();
    expect(screen.getByRole('button', { name: 'Bestätigungs-E-Mail erneut senden' })).toBeTruthy();
    expect(document.activeElement?.classList.contains('pa-profile-form__confirm')).toBe(true);
    expect(nameField().value).toBe('Lese Lupe');
    expect(created).not.toHaveBeenCalled();
    await expectNoAxeViolations();
  });

  it('shows the wait of a 429 in the error summary and keeps the input (SPEC §7.3; S9-06, #526)', async () => {
    const { fixture } = await openForm({
      rejectWith: new HttpErrorResponse({ status: 429, error: { type: `${base}rate-limit`, retryAfterMinutes: 1440 } }),
    });

    fillName('Lese Lupe');
    screen.getByRole('radio', { name: 'Als Einzelperson' }).click();
    await submit(fixture);

    expect(screen.getByText(/Bitte warten Sie 1440 Minuten und versuchen Sie es dann erneut\./)).toBeTruthy();
    expect(errorsShown).toHaveBeenLastCalledWith(true);
    expect(nameField().value).toBe('Lese Lupe');
    expect(created).not.toHaveBeenCalled();
  });

  it('binds the field errors of a validation problem to the fields (API-02)', async () => {
    const { fixture } = await openForm({
      rejectWith: new HttpErrorResponse({
        status: 400,
        error: { type: `${base}validation`, errors: { displayName: ['The display name has at most 60 characters.'] } },
      }),
    });

    fillName('Lese Lupe');
    screen.getByRole('radio', { name: 'Als Einzelperson' }).click();
    await submit(fixture);

    expect(screen.getByRole('link', { name: /Anzeigename: The display name has at most 60 characters\./ })).toBeTruthy();
    expect(errorsShown).toHaveBeenLastCalledWith(true);
  });

  it('shows „Abbrechen“ before the submit button when cancelable and emits it', async () => {
    const { fixture } = await openForm({ cancelable: true });

    const buttons = screen.getAllByRole('button').map((button) => button.textContent.trim());
    expect(buttons).toEqual(['Abbrechen', 'Profil anlegen']);
    screen.getByRole('button', { name: 'Abbrechen' }).click();
    await settle(fixture);

    expect(cancelled).toHaveBeenCalledOnce();
    expect(create).not.toHaveBeenCalled();
  });
});
