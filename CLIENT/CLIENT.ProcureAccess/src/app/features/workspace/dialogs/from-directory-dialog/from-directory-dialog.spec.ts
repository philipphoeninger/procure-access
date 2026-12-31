// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { fireEvent } from '@testing-library/dom';
import { render, screen, within } from '@testing-library/angular';
import { of, throwError } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { DirectoryProductSummary, DirectorySearchResponse } from '@app/features/directory/models/directory';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideAppSettings } from '@app/testing/provide-app-settings';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { CandidatesApiService } from '../../services/api/candidates-api.service';
import { ProjectsApiService } from '../../services/api/projects-api.service';
import { TEST_CANDIDATE, TEST_PROJECT } from '../../testing/candidate-fixtures';
import { WorkspaceTestStore } from '../../testing/workspace-test-store';
import { FromDirectoryDialog, FromDirectoryResult } from './from-directory-dialog';

const base = 'https://procureaccess.de/problems/';

function product(id: string, name: string, vendor: string | null): DirectoryProductSummary {
  return {
    id,
    name,
    vendor,
    appTypes: [],
    vendorEntryCount: 1,
    independentEntryCount: 2,
    reportCount: 0,
    lastPublishedAt: '2026-12-01T09:00:00Z',
    useCaseEntryCount: null,
  };
}

const OFFICE = product('prod-1', 'Beispiel Office', 'Beispiel GmbH');
const PRO = product('prod-2', 'Beispiel Office Pro', null);

function answer(items: DirectoryProductSummary[], total = items.length, page = 1): DirectorySearchResponse {
  return { total, page, pageSize: 20, items };
}

/** S32's menu item, as far as the dialog needs it: opens the dialog and keeps what it closes with. */
@Component({
  template: '<button type="button" (click)="open()">open</button>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {
  private readonly dialog = inject(MatDialog);
  result: FromDirectoryResult | undefined | 'open' = 'open';

  open(): void {
    FromDirectoryDialog.open(this.dialog, TEST_PROJECT)
      .afterClosed()
      .subscribe((result) => (this.result = result));
  }
}

function problem(status: number, type: string): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { type: `${base}${type}`, title: type, status } });
}

describe('dialog „Produkt aus dem Verzeichnis übernehmen“ of S32 (R-CAN-01, S8-21b)', () => {
  let search: ReturnType<typeof vi.fn>;
  let addFromDirectory: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;

  async function openDialog(searchAnswer: DirectorySearchResponse = answer([OFFICE, PRO]), adviceUrl: string | null = null) {
    search = vi.fn().mockReturnValue(of(searchAnswer));
    addFromDirectory = vi.fn().mockResolvedValue({ ...TEST_CANDIDATE, id: 'c-new' });
    announce = vi.fn().mockResolvedValue(undefined);
    const rendered = await render(Host, {
      providers: [
        provideTestTranslations(),
        provideAppSettings({ adviceUrl }),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: DirectoryApiService, useValue: { search } },
        { provide: CandidatesApiService, useValue: { addFromDirectory } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: ProjectsApiService, useValue: {} },
        { provide: ProcureAccessStore, useClass: WorkspaceTestStore },
      ],
    });
    const fixture = rendered.fixture;
    screen.getByRole('button', { name: 'open' }).click();
    await settle(fixture);
    return { fixture, host: fixture.componentInstance, dialog: screen.getByRole('dialog') };
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }, ms = 0) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve, ms));
    await fixture.whenStable();
  }

  /** Types the text and presses Enter, which searches at once. */
  async function searchFor(fixture: { whenStable(): Promise<unknown> }, text: string) {
    const field = screen.getByRole<HTMLInputElement>('textbox', { name: 'Produkt oder Anbieter suchen' });
    field.value = text;
    fireEvent.input(field);
    fireEvent.keyDown(field, { key: 'Enter' });
    await settle(fixture);
  }

  it('is named by its title, focuses the search field and shows no result before a search', async () => {
    const { dialog } = await openDialog();

    expect(screen.getByRole('dialog', { name: 'Produkt aus dem Verzeichnis übernehmen' })).toBe(dialog);
    expect(document.activeElement).toBe(within(dialog).getByRole('textbox', { name: 'Produkt oder Anbieter suchen' }));
    expect(within(dialog).queryByRole('list')).toBeNull();
    expect(search).not.toHaveBeenCalled();
    expect(within(dialog).getByRole('button', { name: 'Abbrechen' })).toBeTruthy();
  });

  it('INV:SIG-01 lists the results with name, vendor and one „übernehmen“ each — no count of entries — and announces their number', async () => {
    const { fixture, dialog } = await openDialog();

    await searchFor(fixture, '  Beispiel Office ');

    expect(search).toHaveBeenCalledWith(expect.objectContaining({ q: 'Beispiel Office', page: 1 }));
    expect(within(dialog).getByText('2 Produkte gefunden.')).toBeTruthy();
    const items = within(within(dialog).getByRole('list')).getAllByRole('listitem');
    expect(items).toHaveLength(2);
    expect(items[0].textContent).toContain('Anbieter: Beispiel GmbH');
    expect(within(items[0]).getByRole('button', { name: '„Beispiel Office“ übernehmen' })).toBeTruthy();
    expect(within(items[1]).getByRole('button', { name: '„Beispiel Office Pro“ übernehmen' })).toBeTruthy();
    expect(items[1].textContent).not.toContain('Anbieter');
    expect(dialog.textContent).not.toMatch(/Einträge|Eintrag/);
    expect(announce).toHaveBeenCalledWith('directory.results', { count: 2 }, expect.objectContaining({ throttleKey: 'directory.results' }));
    await expectNoAxeViolations();
  });

  it('INV:A11Y-01 shows the advice note only below an empty result and only while its address is configured (R-ADV-01)', async () => {
    const { fixture, dialog } = await openDialog(answer([]), 'https://beratung.example/');
    const note = () => within(dialog).queryByRole('link', { name: 'Zur Beratung des Projekts WERTE.IT (öffnet in neuem Tab)' });

    expect(note()).toBeNull();
    await searchFor(fixture, 'Quarkwerk');
    expect(within(dialog).getByText(/^Sie finden keine passenden Produkte\?/)).toBeTruthy();
    expect(note()?.getAttribute('href')).toBe('https://beratung.example/');
    await expectNoAxeViolations();

    search.mockReturnValue(of(answer([OFFICE])));
    await searchFor(fixture, 'Beispiel');
    expect(note()).toBeNull();
  });

  it('shows no advice note below an empty result while no address is configured (R-ADV-01)', async () => {
    const { fixture, dialog } = await openDialog(answer([]));

    await searchFor(fixture, 'Quarkwerk');

    expect(within(dialog).getByText(/^Kein Produkt gefunden/)).toBeTruthy();
    expect(dialog.textContent).not.toContain('WERTE.IT');
  });

  it('searches 300 ms after the last keystroke as S40 does, and an emptied field shows nothing', async () => {
    const { fixture, dialog } = await openDialog();
    const field = screen.getByRole<HTMLInputElement>('textbox', { name: 'Produkt oder Anbieter suchen' });

    field.value = 'Beispiel';
    fireEvent.input(field);
    await settle(fixture);
    expect(search).not.toHaveBeenCalled();
    await settle(fixture, 350);
    expect(search).toHaveBeenCalledTimes(1);
    expect(within(dialog).getAllByRole('listitem')).toHaveLength(2);

    field.value = '   ';
    fireEvent.input(field);
    await settle(fixture, 350);
    expect(search).toHaveBeenCalledTimes(1);
    expect(within(dialog).queryByRole('list')).toBeNull();
  });

  it('shows „Kein Produkt gefunden.“ for no result', async () => {
    const { fixture, dialog } = await openDialog(answer([]));

    await searchFor(fixture, 'Quarkwerk');

    expect(within(dialog).getByText('Kein Produkt gefunden.')).toBeTruthy();
    expect(within(dialog).queryByRole('list')).toBeNull();
  });

  it('pages through more than 20 results with the paginator of S40', async () => {
    const { fixture, dialog } = await openDialog(answer([OFFICE, PRO], 25));

    await searchFor(fixture, 'Beispiel');
    within(dialog).getByRole('button', { name: 'Nächste Seite' }).click();
    await settle(fixture);

    expect(search).toHaveBeenLastCalledWith(expect.objectContaining({ q: 'Beispiel', page: 2 }));
    expect(within(dialog).getByText('21 – 25 von 25')).toBeTruthy();
  });

  it('a failed search keeps the shown results (the error interceptor shows the failure)', async () => {
    const { fixture, dialog } = await openDialog();
    await searchFor(fixture, 'Beispiel');
    search.mockReturnValueOnce(throwError(() => problem(500, 'server')));

    await searchFor(fixture, 'Beispiel O');

    expect(within(dialog).getAllByRole('listitem')).toHaveLength(2);
  });

  it('„übernehmen“ adds the product to the project and closes with the new candidate', async () => {
    const { fixture, host, dialog } = await openDialog();
    await searchFor(fixture, 'Beispiel');

    within(dialog).getByRole('button', { name: '„Beispiel Office Pro“ übernehmen' }).click();
    await settle(fixture);

    expect(addFromDirectory).toHaveBeenCalledWith(TEST_PROJECT.id, 'prod-2');
    expect(host.result).toEqual({ kind: 'added', candidate: { ...TEST_CANDIDATE, id: 'c-new' } });
    expect(screen.queryByRole('dialog')).toBeNull();
  });

  it('while sending, every „übernehmen“ is aria-disabled and a second click sends nothing', async () => {
    const { fixture, dialog } = await openDialog();
    await searchFor(fixture, 'Beispiel');
    addFromDirectory.mockReturnValueOnce(new Promise(() => undefined));

    within(dialog).getByRole('button', { name: '„Beispiel Office“ übernehmen' }).click();
    await settle(fixture);
    within(dialog).getByRole('button', { name: '„Beispiel Office Pro“ übernehmen' }).click();
    await settle(fixture);

    expect(addFromDirectory).toHaveBeenCalledTimes(1);
    for (const button of within(dialog).getAllByRole('button', { name: /übernehmen$/ })) {
      expect(button.getAttribute('aria-disabled')).toBe('true');
    }
  });

  it.each([
    ['candidate-duplicate', 409, 'Dieses Produkt ist schon in diesem Projekt.'],
    ['antiforgery', 400, 'Ihre Aktion wurde aus Sicherheitsgründen nicht ausgeführt.'],
    ['server', 500, 'Bitte versuchen Sie es noch einmal.'],
  ])('%s shows the error notice with its text and keeps the dialog open', async (type, status, text) => {
    const { fixture, host, dialog } = await openDialog();
    await searchFor(fixture, 'Beispiel');
    addFromDirectory.mockRejectedValueOnce(problem(status, type));

    within(dialog).getByRole('button', { name: '„Beispiel Office“ übernehmen' }).click();
    await settle(fixture);

    expect(within(dialog).getByText('Das Produkt wurde nicht übernommen.')).toBeTruthy();
    expect(dialog.textContent).toContain(text);
    expect(host.result).toBe('open');
    await expectNoAxeViolations();
  });

  it('INV:SEC-10 an unconfirmed address shows the notice of S20, focused', async () => {
    const { fixture, dialog } = await openDialog();
    await searchFor(fixture, 'Beispiel');
    addFromDirectory.mockRejectedValueOnce(problem(403, 'email-unconfirmed'));

    within(dialog).getByRole('button', { name: '„Beispiel Office“ übernehmen' }).click();
    await settle(fixture);

    expect(document.activeElement?.querySelector('pa-confirm-required-notice')).not.toBeNull();
  });

  it('a project archived meanwhile closes the dialog with a reload', async () => {
    const { fixture, host, dialog } = await openDialog();
    await searchFor(fixture, 'Beispiel');
    addFromDirectory.mockRejectedValueOnce(problem(409, 'project-archived'));

    within(dialog).getByRole('button', { name: '„Beispiel Office“ übernehmen' }).click();
    await settle(fixture);

    expect(host.result).toEqual({ kind: 'reload', announce: 'projects.archived.note' });
  });
});
