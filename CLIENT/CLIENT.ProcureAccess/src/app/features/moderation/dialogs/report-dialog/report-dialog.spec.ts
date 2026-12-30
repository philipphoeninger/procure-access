// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { render, screen, within } from '@testing-library/angular';
import { fireEvent } from '@testing-library/dom';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ReportedEntry } from '../../models/report';
import { ModerationApiService } from '../../services/api/moderation-api.service';
import { ReportDialog } from './report-dialog';

const ENTRY: ReportedEntry = {
  kind: 'entry',
  id: 'e-1',
  version: 2,
  displayName: 'Prüfhaus Nord',
  product: 'BewerberPro',
  // 1 October in the server's time zone
  publishedAt: '2026-09-30T22:30:00+00:00',
};

const problem = (status: number, name: string, extra: object = {}) =>
  new HttpErrorResponse({ status, error: { type: `https://procureaccess.de/problems/${name}`, status, ...extra } });

describe('ReportDialog (S90, R-MOD-02)', () => {
  let announce: ReturnType<typeof vi.fn>;

  async function renderDialog(report = vi.fn().mockResolvedValue(undefined)) {
    announce = vi.fn().mockResolvedValue(undefined);
    const ref = { close: vi.fn(), disableClose: false };
    const rendered = await render(ReportDialog, {
      providers: [
        provideTestTranslations(),
        provideServerTimeZone(),
        { provide: MatDialogRef, useValue: ref },
        { provide: MAT_DIALOG_DATA, useValue: ENTRY },
        { provide: ModerationApiService, useValue: { report } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: ProcureAccessStore, useValue: { resendConfirmation: vi.fn(), session: () => ({ email: 'ada@example.test' }) } },
      ],
    });
    return { ...rendered, ref, report };
  }

  type Rendered = Awaited<ReturnType<typeof renderDialog>>;
  const send = () => screen.getByRole('button', { name: 'Meldung senden' });
  const description = () => screen.getByRole<HTMLTextAreaElement>('textbox', { name: 'Beschreibung' });
  const settle = async ({ fixture }: Rendered) => {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  };
  async function fill(rendered: Rendered, text = '  Das Datum\nstimmt nicht. ') {
    screen.getByRole('radio', { name: 'Eine Tatsache ist falsch dargestellt' }).click();
    fireEvent.input(description(), { target: { value: text } });
    await rendered.fixture.whenStable();
  }

  it('INV:A11Y-01 names what is reported, who learns what, the five reasons in their order and the description', async () => {
    const { container } = await renderDialog();

    expect(screen.getByRole('heading', { level: 2, name: 'Eintrag melden' })).toBeTruthy();
    expect(screen.getByText('Sie melden den Eintrag von Prüfhaus Nord zu BewerberPro vom 01.10.2026.')).toBeTruthy();
    expect(screen.getByText(/erfährt nicht, wer ihn gemeldet hat/)).toBeTruthy();
    const group = screen.getByRole('group', { name: 'Grund der Meldung' });
    expect(within(group).getAllByRole('radio').map((radio) => container.querySelector(`label[for="${radio.id}"]`)?.textContent?.trim())).toEqual([
      'Eine Tatsache ist falsch dargestellt',
      'Der Inhalt verletzt Rechte, zum Beispiel durch persönliche Daten, eine Beleidigung oder geschützte Inhalte',
      'Der Inhalt wurde ohne die nötige Zustimmung veröffentlicht',
      'Falsches Produkt, doppelter Eintrag oder Werbung',
      'Anderer Grund',
    ]);
    expect(within(group).queryByRole('radio', { checked: true })).toBeNull();
    expect(screen.getByText(/Höchstens 2000 Zeichen\./)).toBeTruthy();
    expect(screen.getAllByRole('button').map((button) => button.textContent?.trim())).toEqual(['Abbrechen', 'Meldung senden']);
    await expectNoAxeViolations(container);
  });

  it('asks for the reason and the description on submit, in the summary and at the fields, and sends nothing', async () => {
    const rendered = await renderDialog();

    send().click();
    await settle(rendered);

    const reason = screen.getByRole('link', { name: /Bitte wählen Sie eine Option\./ });
    expect(screen.getByRole('link', { name: /Bitte geben Sie Beschreibung an\./ })).toBeTruthy();
    const group = screen.getByRole('radiogroup');
    expect(document.getElementById(group.getAttribute('aria-describedby') ?? '')?.textContent).toContain('Bitte wählen Sie eine Option.');
    // Material sets no aria-invalid on an empty required field: the linked message counts
    const messages = (description().getAttribute('aria-describedby') ?? '').split(' ').map((id) => document.getElementById(id)?.textContent ?? '');
    expect(messages.join(' ')).toContain('Bitte geben Sie Beschreibung an.');
    expect(rendered.report).not.toHaveBeenCalled();
    await expectNoAxeViolations(rendered.container);

    reason.click();
    expect(document.activeElement).toBe(screen.getByRole('radio', { name: 'Eine Tatsache ist falsch dargestellt' }));
  });

  it('refuses a description of more than 2 000 characters after trimming, naming the count', async () => {
    const rendered = await renderDialog();
    await fill(rendered, ` ${'x'.repeat(2001)} `);

    send().click();
    await settle(rendered);

    expect(screen.getAllByText(/höchstens 2000 Zeichen\. Derzeit sind es 2001\./).length).toBe(2);
    expect(rendered.report).not.toHaveBeenCalled();
  });

  it('shows the counter from 1 800 characters and announces it only when the field is left', async () => {
    const rendered = await renderDialog();

    fireEvent.input(description(), { target: { value: 'x'.repeat(1799) } });
    await rendered.fixture.whenStable();
    fireEvent.blur(description());
    expect(screen.queryByText(/von 2000 Zeichen/)).toBeNull();
    expect(announce).not.toHaveBeenCalled();

    fireEvent.input(description(), { target: { value: 'x'.repeat(1800) } });
    await rendered.fixture.whenStable();
    expect(screen.getByText('1800 von 2000 Zeichen')).toBeTruthy();
    expect(announce).not.toHaveBeenCalled();
    fireEvent.blur(description());
    expect(announce).toHaveBeenCalledExactlyOnceWith('common.counter', { current: 1800, max: 2000 });
  });

  it('sends the reason and the trimmed description, then shows, focuses and announces the confirmation', async () => {
    const rendered = await renderDialog();
    await fill(rendered);

    send().click();
    await settle(rendered);

    expect(rendered.report).toHaveBeenCalledExactlyOnceWith(ENTRY, { reason: 'falseClaim', description: 'Das Datum\nstimmt nicht.' });
    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 2, name: 'Meldung gesendet' }));
    expect(screen.getByText(/^Ihre Meldung ist eingegangen\./)).toBeTruthy();
    expect(announce).toHaveBeenCalledWith('moderation.report.sent');
    expect(screen.queryByRole('textbox')).toBeNull();
    expect(rendered.ref.close).not.toHaveBeenCalled();
    expect(rendered.ref.disableClose).toBe(false);
    await expectNoAxeViolations(rendered.container);

    screen.getByRole('button', { name: 'Schließen' }).click();
    expect(rendered.ref.close).toHaveBeenCalledOnce();
  });

  it('stays open while sending: spinner, aria-disabled, no second request, no closing', async () => {
    let answer!: () => void;
    const rendered = await renderDialog(vi.fn().mockReturnValue(new Promise<void>((resolve) => (answer = resolve))));
    await fill(rendered);

    send().click();
    await rendered.fixture.whenStable();
    expect(send().getAttribute('aria-disabled')).toBe('true');
    expect(send().querySelector('mat-progress-spinner')).not.toBeNull();
    expect(rendered.ref.disableClose).toBe(true);
    send().click();
    screen.getByRole('button', { name: 'Abbrechen' }).click();
    expect(rendered.report).toHaveBeenCalledOnce();
    expect(rendered.ref.close).not.toHaveBeenCalled();

    answer();
    await settle(rendered);
    expect(screen.getByRole('heading', { name: 'Meldung gesendet' })).toBeTruthy();
  });

  it.each([
    ['own-content', problem(409, 'own-content'), 'Das ist Ihr eigener Beitrag.'],
    ['report-exists', problem(409, 'report-exists'), 'Sie haben diesen Inhalt schon gemeldet.'],
    ['not-found', problem(404, 'not-found'), 'Dieser Inhalt ist nicht mehr im Produktverzeichnis.'],
    ['INV:API-05 rate-limit', problem(429, 'rate-limit', { retryAfterMinutes: 600 }), 'Sie haben heute schon viele Meldungen gesendet.'],
    ['antiforgery', problem(400, 'antiforgery'), 'Ihre Aktion wurde aus Sicherheitsgründen nicht ausgeführt.'],
    ['a failure of the server', new HttpErrorResponse({ status: 500 }), 'Bitte versuchen Sie es noch einmal.'],
  ])('shows the error notice for %s, keeps what was typed and can send again', async (_case, error, text) => {
    const rendered = await renderDialog(vi.fn().mockRejectedValueOnce(error).mockResolvedValue(undefined));
    await fill(rendered);

    send().click();
    await settle(rendered);

    expect(screen.getByText('Meldung nicht gesendet').closest('pa-notice')?.textContent).toContain(text);
    expect(description().value).toContain('stimmt nicht.');
    expect(rendered.ref.disableClose).toBe(false);
    await expectNoAxeViolations(rendered.container);

    send().click();
    await settle(rendered);
    expect(screen.queryByText('Meldung nicht gesendet')).toBeNull();
    expect(screen.getByRole('heading', { name: 'Meldung gesendet' })).toBeTruthy();
  });

  it('INV:SEC-10 shows and focuses the notice of an unconfirmed address when the server refuses it', async () => {
    const rendered = await renderDialog(vi.fn().mockRejectedValue(problem(403, 'email-unconfirmed')));
    await fill(rendered);

    send().click();
    await settle(rendered);

    const notice = screen.getByText(/Bitte bestätigen Sie zuerst Ihre E-Mail-Adresse\./);
    expect(document.activeElement?.contains(notice)).toBe(true);
    expect(screen.queryByText('Meldung nicht gesendet')).toBeNull();
    await expectNoAxeViolations(rendered.container);
  });

  it('INV:API-02 shows field errors of the server in German at their fields, a refused version as a line without a field', async () => {
    const error = problem(400, 'validation', {
      errors: { reason: ['Required.'], description: ['No control characters.'], version: ['The entry has no such version.'] },
    });
    const rendered = await renderDialog(vi.fn().mockRejectedValue(error));
    await fill(rendered);

    send().click();
    await settle(rendered);

    expect(screen.getAllByText(/Bitte wählen Sie eine Option\./).length).toBe(2);
    expect(screen.getAllByText(/Diese Angabe wurde nicht angenommen\./).length).toBe(2);
    expect(screen.getByText(/Eine Angabe wurde nicht angenommen\./)).toBeTruthy();
    expect(rendered.container.textContent).not.toMatch(/Required|control characters|no such version/);
  });
});
