// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { render, screen, within } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { MergeResult } from '../../models/admin';
import { AdminApiService } from '../../services/api/admin-api.service';
import { MergeConfirmData, MergeConfirmDialog } from './merge-confirm-dialog';

const base = 'https://procureaccess.de/problems/';
const DATA: MergeConfirmData = {
  duplicate: { id: 'dup', name: 'Office Beispiel', vendor: null, websiteUrl: null },
  target: { id: 'target', name: 'Beispiel Office Suite', vendor: 'Beispiel GmbH', websiteUrl: null },
};

@Component({
  template: '<button type="button" (click)="open()">open</button>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {
  private readonly dialog = inject(MatDialog);
  result: MergeResult | undefined | 'open' = 'open';

  open(): void {
    void MergeConfirmDialog.confirm(this.dialog, DATA).then((result) => (this.result = result));
  }
}

describe('confirmation „Produkte zusammenführen“ of S81 (R-ADM-02, U249)', () => {
  async function openDialog(merge = vi.fn()) {
    const rendered = await render(Host, {
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: AdminApiService, useValue: { merge } },
      ],
    });
    screen.getByRole('button', { name: 'open' }).click();
    await settle(rendered.fixture);
    return { fixture: rendered.fixture, host: rendered.fixture.componentInstance, dialog: screen.getByRole('dialog', { name: 'Produkte zusammenführen' }), merge };
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  }

  async function confirm(fixture: { whenStable(): Promise<unknown> }, dialog: HTMLElement) {
    within(dialog).getByRole('button', { name: 'Zusammenführen' }).click();
    await settle(fixture);
  }

  it('INV:A11Y-01 names both products and says the merge cannot be undone, the focus on its title', async () => {
    const { dialog } = await openDialog();

    expect(document.activeElement).toBe(within(dialog).getByRole('heading', { name: 'Produkte zusammenführen' }));
    expect(within(dialog).getByText('„Office Beispiel“ geht in „Beispiel Office Suite“ auf.')).toBeTruthy();
    expect(within(dialog).getByText(/Das lässt sich nicht rückgängig machen\.$/)).toBeTruthy();
    await expectNoAxeViolations(dialog);
  });

  it('merges the duplicate into the target and closes with the answer', async () => {
    const answer = { softwareProductId: 'dup', targetProductId: 'target' };
    const { fixture, dialog, host, merge } = await openDialog(vi.fn().mockResolvedValue(answer));

    await confirm(fixture, dialog);

    expect(merge).toHaveBeenCalledWith('dup', 'target');
    expect(host.result).toEqual(answer);
  });

  it('closes with nothing on „Abbrechen“', async () => {
    const { fixture, dialog, host, merge } = await openDialog();

    within(dialog).getByRole('button', { name: 'Abbrechen' }).click();
    await settle(fixture);

    expect(merge).not.toHaveBeenCalled();
    expect(host.result).toBeUndefined();
  });

  it.each([
    ['a conflict (409)', new HttpErrorResponse({ status: 409, error: { type: `${base}conflict`, status: 409 } }), 'Eines der beiden Produkte wurde inzwischen zusammengeführt. Bitte suchen Sie die Produkte noch einmal.'],
    [
      'a target among the duplicate\'s own duplicates (400)',
      new HttpErrorResponse({ status: 400, error: { type: `${base}validation`, status: 400, errors: { targetProductId: ['…'] } } }),
      '„Office Beispiel“ lässt sich nicht in dieses Produkt zusammenführen.',
    ],
    ['antiforgery', new HttpErrorResponse({ status: 400, error: { type: `${base}antiforgery`, status: 400 } }), /^Ihre Aktion wurde aus Sicherheitsgründen/],
    ['a server error', new HttpErrorResponse({ status: 500 }), 'Bitte versuchen Sie es noch einmal.'],
  ])('shows the error notice for %s and stays open', async (_name, error, text) => {
    const { fixture, dialog, host } = await openDialog(vi.fn().mockRejectedValue(error));

    await confirm(fixture, dialog);

    expect(within(dialog).getByText('Produkte nicht zusammengeführt')).toBeTruthy();
    expect(within(dialog).getByText(text)).toBeTruthy();
    expect(host.result).toBe('open');
    await expectNoAxeViolations(dialog);
  });
});
