// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { WithdrawDialog, WithdrawDialogData } from './withdraw-dialog';

const problem = (status: number, name: string) =>
  new HttpErrorResponse({ status, error: { type: `https://procureaccess.de/problems/${name}`, status } });

describe('WithdrawDialog (S36, R-PUB-08)', () => {
  async function renderDialog(withdraw = vi.fn().mockResolvedValue(undefined), data: WithdrawDialogData = { entryId: 'entry-1' }) {
    const ref = { close: vi.fn(), disableClose: false };
    const rendered = await render(WithdrawDialog, {
      providers: [
        provideTestTranslations(),
        { provide: MatDialogRef, useValue: ref },
        { provide: MAT_DIALOG_DATA, useValue: data },
        { provide: DirectoryApiService, useValue: { withdraw } },
      ],
    });
    return { ...rendered, ref, withdraw };
  }

  const confirmButton = () => screen.getByRole('button', { name: 'Veröffentlichung zurückziehen' });
  const keepButton = () => screen.getByRole('button', { name: 'Eintrag behalten' });

  it('asks the question with what follows, „Eintrag behalten“ first and the action last (Handoff §5.3)', async () => {
    const { container } = await renderDialog();

    expect(screen.getByRole('heading', { level: 2, name: 'Veröffentlichung zurückziehen?' })).toBeTruthy();
    expect(
      screen.getByText('Der Eintrag ist danach im Produktverzeichnis nicht mehr sichtbar. Ihre Angaben im Projekt bleiben erhalten.'),
    ).toBeTruthy();
    expect([...container.querySelectorAll('button')]).toEqual([keepButton(), confirmButton()]);
    await expectNoAxeViolations(container);
  });

  it('shows the text its opener names instead: on S53 the note of a test result (UX copy U234)', async () => {
    await renderDialog(undefined, { entryId: 'entry-1', bodyKey: 'contribute.mine.withdraw.testResultNote' });

    expect(screen.getByText('Der Eintrag ist danach im Produktverzeichnis nicht mehr sichtbar. Ihr Beitragsprofil bleibt bestehen.')).toBeTruthy();
    expect(screen.queryByText(/Ihre Angaben im Projekt/)).toBeNull();
  });

  it('withdraws the entry and closes with true', async () => {
    const { fixture, ref, withdraw } = await renderDialog();

    confirmButton().click();
    await fixture.whenStable();

    expect(withdraw).toHaveBeenCalledWith('entry-1');
    expect(ref.close).toHaveBeenCalledWith(true);
  });

  it('keeps the entry: closes with false and sends nothing', async () => {
    const { fixture, ref, withdraw } = await renderDialog();

    keepButton().click();
    await fixture.whenStable();

    expect(ref.close).toHaveBeenCalledWith(false);
    expect(withdraw).not.toHaveBeenCalled();
  });

  it('stays open while the entry is withdrawn: spinner, aria-disabled, no second request, no closing', async () => {
    let answer!: () => void;
    const withdraw = vi.fn().mockReturnValue(new Promise<void>((resolve) => (answer = resolve)));
    const { fixture, ref } = await renderDialog(withdraw);

    confirmButton().click();
    await fixture.whenStable();

    expect(confirmButton().getAttribute('aria-disabled')).toBe('true');
    expect(confirmButton().querySelector('mat-progress-spinner')).not.toBeNull();
    expect(ref.disableClose).toBe(true);
    confirmButton().click();
    keepButton().click();
    await fixture.whenStable();
    expect(withdraw).toHaveBeenCalledTimes(1);
    expect(ref.close).not.toHaveBeenCalled();

    answer();
    await fixture.whenStable();
    expect(ref.close).toHaveBeenCalledWith(true);
  });

  it.each([
    ['another request publishes or withdraws the entry (409 conflict)', problem(409, 'conflict'), 'Der Eintrag wird gerade an anderer Stelle geändert. Bitte versuchen Sie es gleich noch einmal.'],
    ['the antiforgery check failed', problem(400, 'antiforgery'), 'Ihre Aktion wurde aus Sicherheitsgründen nicht ausgeführt.'],
    ['the server failed', new HttpErrorResponse({ status: 500 }), 'Das ist ein Fehler bei uns.'],
  ])('shows the error notice when %s; the dialog stays open and the next try can succeed', async (_case, error, text) => {
    const withdraw = vi.fn().mockRejectedValueOnce(error).mockResolvedValue(undefined);
    const { fixture, ref, container } = await renderDialog(withdraw);

    confirmButton().click();
    await fixture.whenStable();

    const notice = screen.getByText('Veröffentlichung nicht zurückgezogen').closest('pa-notice')!;
    expect(notice.textContent).toContain(text);
    expect(ref.close).not.toHaveBeenCalled();
    expect(ref.disableClose).toBe(false);
    expect(confirmButton().getAttribute('aria-disabled')).toBeNull();
    await expectNoAxeViolations(container);

    confirmButton().click();
    await fixture.whenStable();
    expect(ref.close).toHaveBeenCalledWith(true);
  });
});
