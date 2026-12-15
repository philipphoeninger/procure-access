// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { fireEvent } from '@testing-library/dom';
import { render, screen, within } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ProductIdentityRequestItem } from '../../models/admin';
import { AdminApiService } from '../../services/api/admin-api.service';
import { RejectRequestDialog, RejectResult } from './reject-request-dialog';

const base = 'https://procureaccess.de/problems/';
const REQUEST: ProductIdentityRequestItem = {
  id: 'r-1',
  name: 'Beispiel Office',
  vendor: 'Beispiel GmbH',
  websiteUrl: null,
  createdAt: '2026-12-10T09:00:00+00:00',
  matches: [],
};

/** S81's button, as far as the dialog needs it: opens the dialog and keeps what it closes with. */
@Component({
  template: '<button type="button" (click)="open()">open</button>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {
  private readonly dialog = inject(MatDialog);
  result: RejectResult | undefined | 'open' = 'open';

  open(): void {
    void RejectRequestDialog.reject(this.dialog, REQUEST).then((result) => (this.result = result));
  }
}

describe('dialog „Vorschlag ablehnen“ of S81 (R-ADM-02, U248)', () => {
  async function openDialog(reject = vi.fn()) {
    const rendered = await render(Host, {
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: AdminApiService, useValue: { reject } },
      ],
    });
    screen.getByRole('button', { name: 'open' }).click();
    await settle(rendered.fixture);
    const dialog = screen.getByRole('dialog', { name: 'Vorschlag „Beispiel Office“ ablehnen' });
    return { fixture: rendered.fixture, host: rendered.fixture.componentInstance, dialog, reject };
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  }

  async function type(fixture: { whenStable(): Promise<unknown> }, dialog: HTMLElement, text: string) {
    const field = within(dialog).getByRole('textbox', { name: 'Begründung für die vorschlagende Person' });
    fireEvent.input(field, { target: { value: text } });
    await settle(fixture);
  }

  async function submit(fixture: { whenStable(): Promise<unknown> }, dialog: HTMLElement) {
    within(dialog).getByRole('button', { name: 'Ablehnen' }).click();
    await settle(fixture);
  }

  it('INV:A11Y-01 names the product in its title and starts in the reason field', async () => {
    const { dialog } = await openDialog();

    expect(document.activeElement).toBe(within(dialog).getByRole('textbox', { name: 'Begründung für die vorschlagende Person' }));
    expect(within(dialog).getByRole('button', { name: 'Abbrechen' })).toBeTruthy();
    await expectNoAxeViolations(dialog);
  });

  it('INV:API-02 asks for a reason in the error summary without a request', async () => {
    const { fixture, dialog, reject } = await openDialog();

    await type(fixture, dialog, '   ');
    await submit(fixture, dialog);

    expect(reject).not.toHaveBeenCalled();
    expect(within(dialog).getAllByText('Bitte geben Sie Begründung für die vorschlagende Person an.').length).toBeGreaterThan(0);
    await expectNoAxeViolations(dialog);
  });

  it('refuses more than 1 000 characters', async () => {
    const { fixture, dialog, reject } = await openDialog();

    await type(fixture, dialog, 'a'.repeat(1001));
    await submit(fixture, dialog);

    expect(reject).not.toHaveBeenCalled();
    expect(within(dialog).getAllByText('Bitte kürzen Sie den Text auf höchstens 1000 Zeichen. Derzeit sind es 1001.').length).toBeGreaterThan(0);
  });

  it('sends the trimmed reason and closes with the answer', async () => {
    const { fixture, dialog, host, reject } = await openDialog(vi.fn().mockResolvedValue({ requesterNotified: true }));

    await type(fixture, dialog, '  Schon im Verzeichnis.  ');
    await submit(fixture, dialog);

    expect(reject).toHaveBeenCalledWith('r-1', 'Schon im Verzeichnis.');
    expect(host.result).toEqual({ requesterNotified: true });
    expect(screen.queryByRole('dialog')).toBeNull();
  });

  it.each([409, 404])('closes with „decided“ when another administrator decided first (%i)', async (status) => {
    const type409 = status === 409 ? 'conflict' : 'not-found';
    const { fixture, dialog, host } = await openDialog(
      vi.fn().mockRejectedValue(new HttpErrorResponse({ status, error: { type: `${base}${type409}`, status } })),
    );

    await type(fixture, dialog, 'Doppelt.');
    await submit(fixture, dialog);

    expect(host.result).toBe('decided');
  });

  it('shows the error notice and stays open after another failure', async () => {
    const { fixture, dialog, host } = await openDialog(vi.fn().mockRejectedValue(new HttpErrorResponse({ status: 500 })));

    await type(fixture, dialog, 'Doppelt.');
    await submit(fixture, dialog);

    expect(within(dialog).getByText('Entscheidung nicht gespeichert')).toBeTruthy();
    expect(within(dialog).getByText('Bitte versuchen Sie es noch einmal.')).toBeTruthy();
    expect(host.result).toBe('open');
    await expectNoAxeViolations(dialog);
  });

  it('INV:API-02 shows a field error of the server at the field', async () => {
    const { fixture, dialog } = await openDialog(
      vi.fn().mockRejectedValue(
        new HttpErrorResponse({ status: 400, error: { type: `${base}validation`, status: 400, errors: { reason: ['Ungültiges Zeichen.'] } } }),
      ),
    );

    await type(fixture, dialog, 'Doppelt.');
    await submit(fixture, dialog);

    const field = within(dialog).getByRole('textbox', { name: 'Begründung für die vorschlagende Person' });
    expect(field.getAttribute('aria-invalid')).toBe('true');
    expect(within(dialog).getAllByText(/Ungültiges Zeichen\./).length).toBeGreaterThan(0);
  });
});
