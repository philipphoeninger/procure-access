// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { fireEvent } from '@testing-library/dom';
import { render, screen, within } from '@testing-library/angular';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { SavedListSummary } from '@app/features/configurator/models/saved-lists';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { Project } from '../../models/projects';
import { ProjectsApiService } from '../../services/api/projects-api.service';
import { WorkspaceTestStore } from '../../testing/workspace-test-store';
import { AssignCriteriaListData, AssignCriteriaListDialog, AssignCriteriaListResult } from './assign-criteria-list-dialog';

const base = 'https://procureaccess.de/problems/';
const PROJECT: Project = {
  id: 'p-1',
  organizationId: 'org-1',
  etag: '"1-1"',
  name: 'Neues Bewerbermanagement 2027',
  status: 'open',
  productCount: 0,
  createdAt: '2026-11-18T09:00:00Z',
  modifiedAt: '2026-11-18T09:00:00Z',
  criteriaList: null,
  criteriaListLocked: false,
  candidates: [],
};
const WITH_LIST: Project = { ...PROJECT, criteriaList: { id: 'copy-1', name: 'HR-Software 2027', releaseVersion: 'T.1' } };

const list = (id: string, name: string, modifiedAt = '2026-11-10T09:00:00Z'): SavedListSummary => ({
  id,
  name,
  releaseVersion: 'T.1',
  createdAt: '2026-11-01T09:00:00Z',
  modifiedAt,
  etag: '"1-1"',
});
const LISTS = [list('list-a', 'Allgemeine Bürosoftware'), list('list-b', 'Barrierefreie Fachverfahren')];

/** S32's button, as far as the dialog needs it: opens the dialog and keeps what it closes with. */
@Component({
  template: '<button type="button" (click)="open()">open</button>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {
  readonly data = input<AssignCriteriaListData>({ project: PROJECT, lists: LISTS });
  private readonly dialog = inject(MatDialog);
  result: AssignCriteriaListResult | undefined | 'open' = 'open';

  open(): void {
    AssignCriteriaListDialog.open(this.dialog, this.data())
      .afterClosed()
      .subscribe((result) => (this.result = result));
  }
}

function problem(status: number, body: object): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: body });
}

describe('dialog „Kriterienliste zuordnen / ersetzen“ of S32 (R-PRJ-04)', () => {
  let assign: ReturnType<typeof vi.fn>;

  async function openDialog({
    project = PROJECT,
    lists = LISTS,
    api = vi.fn(),
  }: { project?: Project; lists?: SavedListSummary[]; api?: ReturnType<typeof vi.fn> } = {}) {
    assign = api;
    const rendered = await render(Host, {
      inputs: { data: { project, lists } },
      providers: [
        provideTestTranslations(),
        provideServerTimeZone(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: ProjectsApiService, useValue: { assignCriteriaList: assign } },
        { provide: A11yAnnouncerService, useValue: { announce: vi.fn().mockResolvedValue(undefined) } },
        { provide: ProcureAccessStore, useClass: WorkspaceTestStore },
      ],
    });
    const fixture = rendered.fixture;
    screen.getByRole('button', { name: 'open' }).click();
    await settle(fixture);
    return { fixture, host: fixture.componentInstance, dialog: screen.getByRole('dialog') };
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  }

  async function choose(fixture: { whenStable(): Promise<unknown> }, name: string) {
    screen.getByRole('combobox', { name: /^Kriterienliste/ }).click();
    await settle(fixture);
    screen.getByRole('option', { name }).click();
    await settle(fixture);
  }

  async function submit(fixture: { whenStable(): Promise<unknown> }, dialog: HTMLElement, name: string) {
    within(dialog).getByRole('button', { name }).click();
    await settle(fixture);
  }

  it('INV:WSP-02 offers the organisation lists by name, focused, with the hint and without a warning when the project has none', async () => {
    const { fixture, dialog } = await openDialog();

    expect(screen.getByRole('dialog', { name: 'Kriterienliste zuordnen' })).toBe(dialog);
    const select = within(dialog).getByRole('combobox', { name: /^Kriterienliste/ });
    expect(document.activeElement).toBe(select);
    expect(dialog.textContent).toContain('Das Projekt erhält eine eigene Kopie der Liste');
    expect(within(dialog).queryByText(/^Die bisherige Kopie/)).toBeNull();
    expect(within(dialog).getByRole('button', { name: 'Zuordnen' }).getAttribute('aria-describedby')).toBeNull();
    await expectNoAxeViolations();

    select.click();
    await settle(fixture);
    expect(screen.getAllByRole('option').map((option) => option.textContent?.trim())).toEqual([
      'Allgemeine Bürosoftware',
      'Barrierefreie Fachverfahren',
    ]);
  });

  it('tells lists of one name apart by the day of their last change, and by the time on the same day (O-S8-6, #482)', async () => {
    const lists = [
      list('l-1', 'Bürosoftware', '2026-11-12T08:05:00Z'),
      list('l-2', 'bürosoftware', '2026-11-12T13:40:00Z'),
      list('l-3', 'Bürosoftware', '2026-11-03T10:00:00Z'),
      list('l-4', 'Fachverfahren', '2026-11-12T08:05:00Z'),
    ];
    const copy = { id: 'copy-2', name: 'bürosoftware', releaseVersion: 'T.1' };
    const { fixture, dialog } = await openDialog({ lists, api: vi.fn().mockResolvedValue(copy) });

    screen.getByRole('combobox', { name: /^Kriterienliste/ }).click();
    await settle(fixture);
    // Each option has its own accessible name; times and days in the server's zone (CET).
    expect(screen.getAllByRole('option').map((option) => option.textContent?.trim())).toEqual([
      'Bürosoftware (geändert am 12.11.2026, 09:05 Uhr)',
      'bürosoftware (geändert am 12.11.2026, 14:40 Uhr)',
      'Bürosoftware (geändert am 03.11.2026)',
      'Fachverfahren',
    ]);
    await expectNoAxeViolations();
    screen.getByRole('option', { name: 'bürosoftware (geändert am 12.11.2026, 14:40 Uhr)' }).click();
    await settle(fixture);
    await submit(fixture, dialog, 'Zuordnen');

    expect(assign).toHaveBeenCalledWith('p-1', 'l-2', '"1-1"');
  });

  it('sends the chosen list with the project tag and closes with the new copy', async () => {
    const copy = { id: 'copy-2', name: 'Barrierefreie Fachverfahren', releaseVersion: 'T.1' };
    const { fixture, host, dialog } = await openDialog({ api: vi.fn().mockResolvedValue(copy) });

    await choose(fixture, 'Barrierefreie Fachverfahren');
    await submit(fixture, dialog, 'Zuordnen');

    expect(assign).toHaveBeenCalledWith('p-1', 'list-b', '"1-1"');
    expect(host.result).toEqual({ kind: 'assigned', list: copy });
    expect(screen.queryByRole('dialog')).toBeNull();
  });

  it('asks for a choice before sending', async () => {
    const { fixture, dialog } = await openDialog();

    await submit(fixture, dialog, 'Zuordnen');

    expect(assign).not.toHaveBeenCalled();
    expect(within(dialog).getByRole('link', { name: /Kriterienliste/ })).toBeTruthy();
  });

  it('warns before replacing: what is deleted, also as the description of „Ersetzen“ (O-S7-3 D2 (a))', async () => {
    const { dialog } = await openDialog({ project: WITH_LIST });

    expect(screen.getByRole('dialog', { name: 'Kriterienliste ersetzen' })).toBe(dialog);
    const warning = within(dialog).getByText(/^Die bisherige Kopie „HR-Software 2027“ wird mit allen Änderungen daran gelöscht/);
    const replace = within(dialog).getByRole('button', { name: 'Ersetzen' });
    expect(replace.getAttribute('aria-describedby')).toBe(warning.id);
    await expectNoAxeViolations();
  });

  it('says when the organisation has no saved list and offers only „Abbrechen“', async () => {
    const { dialog } = await openDialog({ lists: [] });

    expect(dialog.textContent).toContain('Ihre Organisation hat noch keine gespeicherte Kriterienliste.');
    expect(within(dialog).queryByRole('combobox')).toBeNull();
    expect(within(dialog).getAllByRole('button').map((button) => button.textContent?.trim())).toEqual(['Abbrechen']);
    await expectNoAxeViolations();
  });

  it('INV:WSP-02 closes with a reload and the lock text when a product was assessed meanwhile (409 locked-criteria-list)', async () => {
    const { fixture, host, dialog } = await openDialog({
      project: WITH_LIST,
      api: vi.fn().mockRejectedValue(problem(409, { type: `${base}locked-criteria-list`, status: 409 })),
    });

    await choose(fixture, 'Allgemeine Bürosoftware');
    await submit(fixture, dialog, 'Ersetzen');

    expect(host.result).toEqual({ kind: 'reload', announce: 'projects.detail.criteriaLocked' });
  });

  it('closes with a reload and the archived note for a project archived meanwhile (409 project-archived)', async () => {
    const { fixture, host, dialog } = await openDialog({
      api: vi.fn().mockRejectedValue(problem(409, { type: `${base}project-archived`, status: 409 })),
    });

    await choose(fixture, 'Allgemeine Bürosoftware');
    await submit(fixture, dialog, 'Zuordnen');

    expect(host.result).toEqual({ kind: 'reload', announce: 'projects.archived.note' });
  });

  it('INV:SEC-10 shows the confirmation notice for an unconfirmed address and keeps the choice', async () => {
    const { fixture, dialog } = await openDialog({
      api: vi.fn().mockRejectedValue(problem(403, { type: `${base}email-unconfirmed`, status: 403 })),
    });

    await choose(fixture, 'Allgemeine Bürosoftware');
    await submit(fixture, dialog, 'Zuordnen');

    expect(document.activeElement?.textContent).toContain('Bitte bestätigen Sie zuerst Ihre E-Mail-Adresse.');
    expect(within(dialog).getByRole('combobox', { name: /^Kriterienliste/ }).textContent).toContain('Allgemeine Bürosoftware');
  });

  it('shows the error notice for a list deleted meanwhile (400 at sourceConfigurationId) and keeps the dialog open', async () => {
    const { fixture, dialog } = await openDialog({
      api: vi.fn().mockRejectedValue(
        problem(400, { type: `${base}validation`, status: 400, errors: { sourceConfigurationId: ['Choose a saved list.'] } }),
      ),
    });

    await choose(fixture, 'Allgemeine Bürosoftware');
    await submit(fixture, dialog, 'Zuordnen');

    const alert = within(dialog).getByRole('alert');
    expect(alert.textContent).toContain('Kriterienliste nicht zugeordnet');
    expect(alert.textContent).toContain('Die Kriterienliste konnte nicht zugeordnet werden.');
    expect(screen.getByRole('dialog')).toBe(dialog);
    await expectNoAxeViolations();
  });

  describe('409 conflict (API-03, S37)', () => {
    const conflict = () => problem(409, { type: `${base}conflict`, status: 409, editorDisplayName: 'a.schmidt@example.test' });

    it('INV:API-03 opens S37 with the other editor; after Escape the button sends nothing and opens S37 again', async () => {
      const { fixture, host, dialog } = await openDialog({ project: WITH_LIST, api: vi.fn().mockRejectedValue(conflict()) });

      await choose(fixture, 'Allgemeine Bürosoftware');
      await submit(fixture, dialog, 'Ersetzen');

      const s37 = screen.getByRole('alertdialog', { name: 'Inzwischen geändert' });
      expect(s37.textContent).toContain('a.schmidt@example.test hat diesen Inhalt geändert');

      fireEvent.keyDown(s37, { key: 'Escape', code: 'Escape', keyCode: 27 });
      await settle(fixture);
      expect(screen.queryByRole('alertdialog')).toBeNull();

      await submit(fixture, dialog, 'Ersetzen');
      expect(assign).toHaveBeenCalledTimes(1);
      expect(screen.getByRole('alertdialog', { name: 'Inzwischen geändert' })).toBeTruthy();
      expect(host.result).toBe('open');
    });

    it('closes both dialogs with a reload for „Neue Fassung laden“', async () => {
      const { fixture, host, dialog } = await openDialog({ api: vi.fn().mockRejectedValue(conflict()) });

      await choose(fixture, 'Allgemeine Bürosoftware');
      await submit(fixture, dialog, 'Zuordnen');
      within(screen.getByRole('alertdialog')).getByRole('button', { name: 'Neue Fassung laden' }).click();
      await settle(fixture);

      expect(screen.queryByRole('dialog')).toBeNull();
      expect(host.result).toEqual({ kind: 'reload' });
    });
  });

  it('„Abbrechen“ closes without a result, so the page changes nothing (#634)', async () => {
    const { fixture, host, dialog } = await openDialog();

    within(dialog).getByRole('button', { name: 'Abbrechen' }).click();
    await settle(fixture);

    expect(screen.queryByRole('dialog')).toBeNull();
    expect(host.result).toBeUndefined();
    expect(assign).not.toHaveBeenCalled();
  });
});
