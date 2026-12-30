// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { render, screen, within } from '@testing-library/angular';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { ProjectSummary } from '@app/features/workspace/models/projects';
import { CandidatesApiService } from '@app/features/workspace/services/api/candidates-api.service';
import { ProjectsApiService } from '@app/features/workspace/services/api/projects-api.service';
import { TEST_CANDIDATE } from '@app/features/workspace/testing/candidate-fixtures';
import { WorkspaceTestStore } from '@app/features/workspace/testing/workspace-test-store';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { AddToProjectData, AddToProjectDialog, AddToProjectResult } from './add-to-project-dialog';

const base = 'https://procureaccess.de/problems/';

function project(id: string, name: string): ProjectSummary {
  return { id, name, status: 'open', productCount: 0, modifiedAt: '2026-12-01T09:00:00Z', criteriaListId: null };
}

const PROJECTS = [project('p-1', 'Bürosoftware 2027'), project('p-2', 'HR-Software 2027')];
const PRODUCT = { id: 'prod-1', name: 'Beispiel Office' };

/** S41's button, as far as the dialog needs it: opens the dialog and keeps what it closes with. */
@Component({
  template: '<button type="button" (click)="open()">open</button>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {
  readonly data = input<AddToProjectData>({ product: PRODUCT, projects: PROJECTS });
  private readonly dialog = inject(MatDialog);
  result: AddToProjectResult | undefined | 'open' = 'open';

  open(): void {
    AddToProjectDialog.open(this.dialog, this.data())
      .afterClosed()
      .subscribe((result) => (this.result = result));
  }
}

function problem(status: number, type: string): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { type: `${base}${type}`, title: type, status } });
}

describe('dialog „Zu welchem Projekt hinzufügen?“ of S41 (R-ENT-11, S8-21b)', () => {
  let addFromDirectory: ReturnType<typeof vi.fn>;

  async function openDialog(projects: readonly ProjectSummary[] = PROJECTS) {
    addFromDirectory = vi.fn().mockResolvedValue({ ...TEST_CANDIDATE, id: 'c-new' });
    const rendered = await render(Host, {
      inputs: { data: { product: PRODUCT, projects } },
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: CandidatesApiService, useValue: { addFromDirectory } },
        { provide: ProjectsApiService, useValue: {} },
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

  async function click(fixture: { whenStable(): Promise<unknown> }, element: HTMLElement) {
    element.click();
    await settle(fixture);
  }

  it('INV:TEN-01 offers the given projects as a radio group named by the title, without a preselection, the first focused', async () => {
    const { dialog } = await openDialog();

    expect(screen.getByRole('dialog', { name: 'Zu welchem Projekt hinzufügen?' })).toBe(dialog);
    const group = within(dialog).getByRole('radiogroup', { name: 'Zu welchem Projekt hinzufügen?' });
    const options = within(group).getAllByRole<HTMLInputElement>('radio');
    expect(options.map((option) => option.labels?.[0]?.textContent?.trim())).toEqual(['Bürosoftware 2027', 'HR-Software 2027']);
    expect(options.some((option) => option.checked)).toBe(false);
    expect(document.activeElement).toBe(options[0]);
    expect(within(dialog).getByRole('button', { name: 'Hinzufügen' })).toBeTruthy();
    await expectNoAxeViolations();
  });

  it('„Hinzufügen“ without a choice names the missing choice under the title, describes the group and focuses the first option', async () => {
    const { fixture, dialog } = await openDialog();

    await click(fixture, within(dialog).getByRole('button', { name: 'Hinzufügen' }));

    const error = within(dialog).getByText('Bitte wählen Sie eine Option.');
    const group = within(dialog).getByRole('radiogroup');
    expect(group.getAttribute('aria-describedby')).toBe(error.id);
    expect(document.activeElement).toBe(within(dialog).getAllByRole('radio')[0]);
    expect(addFromDirectory).not.toHaveBeenCalled();
    await expectNoAxeViolations();
  });

  it('adds the product to the chosen project and closes with it', async () => {
    const { fixture, host, dialog } = await openDialog();

    await click(fixture, within(dialog).getByRole('radio', { name: 'HR-Software 2027' }));
    await click(fixture, within(dialog).getByRole('button', { name: 'Hinzufügen' }));

    expect(addFromDirectory).toHaveBeenCalledWith('p-2', 'prod-1');
    expect(host.result).toEqual({ project: PROJECTS[1] });
    expect(screen.queryByRole('dialog')).toBeNull();
  });

  it('without a running project shows the empty text and only „Abbrechen“', async () => {
    const { dialog } = await openDialog([]);

    expect(dialog.textContent).toContain('Ihre Organisation hat kein laufendes Projekt.');
    expect(within(dialog).queryByRole('radiogroup')).toBeNull();
    expect(within(dialog).getAllByRole('button').map((button) => button.textContent?.trim())).toEqual(['Abbrechen']);
    await expectNoAxeViolations();
  });

  it.each([
    ['candidate-duplicate', 409, 'Dieses Produkt ist schon in diesem Projekt.'],
    ['project-archived', 409, 'Dieses Projekt ist archiviert'],
    ['server', 500, 'Bitte versuchen Sie es noch einmal.'],
  ])('%s shows the error notice with its text; the choice stays for another try', async (type, status, text) => {
    const { fixture, host, dialog } = await openDialog();
    addFromDirectory.mockRejectedValueOnce(problem(status, type));

    await click(fixture, within(dialog).getByRole('radio', { name: 'Bürosoftware 2027' }));
    await click(fixture, within(dialog).getByRole('button', { name: 'Hinzufügen' }));

    expect(within(dialog).getByText('Das Produkt wurde nicht hinzugefügt.')).toBeTruthy();
    expect(dialog.textContent).toContain(text);
    expect(within(dialog).getByRole<HTMLInputElement>('radio', { name: 'Bürosoftware 2027' }).checked).toBe(true);
    expect(host.result).toBe('open');
    await expectNoAxeViolations();
  });

  it('INV:SEC-10 an unconfirmed address shows the notice of S20, focused', async () => {
    const { fixture, dialog } = await openDialog();
    addFromDirectory.mockRejectedValueOnce(problem(403, 'email-unconfirmed'));

    await click(fixture, within(dialog).getByRole('radio', { name: 'Bürosoftware 2027' }));
    await click(fixture, within(dialog).getByRole('button', { name: 'Hinzufügen' }));

    expect(document.activeElement?.querySelector('pa-confirm-required-notice')).not.toBeNull();
  });

  it('while sending, „Hinzufügen“ is aria-disabled and a second click sends nothing', async () => {
    const { fixture, dialog } = await openDialog();
    addFromDirectory.mockReturnValueOnce(new Promise(() => undefined));

    await click(fixture, within(dialog).getByRole('radio', { name: 'Bürosoftware 2027' }));
    const submit = within(dialog).getByRole('button', { name: 'Hinzufügen' });
    await click(fixture, submit);
    await click(fixture, submit);

    expect(addFromDirectory).toHaveBeenCalledTimes(1);
    expect(submit.getAttribute('aria-disabled')).toBe('true');
  });

  it('„Abbrechen“ closes without a result, so the page changes nothing (#634)', async () => {
    const { fixture, host, dialog } = await openDialog();

    within(dialog).getByRole('button', { name: 'Abbrechen' }).click();
    await settle(fixture);

    expect(screen.queryByRole('dialog')).toBeNull();
    expect(host.result).toBeUndefined();
    expect(addFromDirectory).not.toHaveBeenCalled();
  });
});
