// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { render, screen, within } from '@testing-library/angular';
import { of } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { MyContribution } from '../../models/my-contributions';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { MyContributions, withdrawBodyKey } from './my-contributions';
import { loadMyContributions, MyContributionsLoad, MyContributionsView } from './my-contributions-load';

const REPORT: MyContribution = {
  entryId: 'e-1',
  softwareProductId: 'p-1',
  productName: 'BewerberPro',
  kind: 'experienceReport',
  profile: { displayName: 'Lesewelt', kind: 'individual' },
  publishedAt: '2026-08-21T09:00:00+00:00',
  versionNumber: 1,
  state: 'published',
  withdrawnAt: null,
};
const TEST_RESULT: MyContribution = {
  ...REPORT,
  entryId: 'e-2',
  productName: 'PersonalPlus Recruiting',
  kind: 'testResult',
  profile: { displayName: 'Beispiel IT eG', kind: 'vendor' },
};
const PROJECT_ENTRY: MyContribution = { ...REPORT, entryId: 'e-3', productName: 'TalentFlow', kind: 'projectEntry' };

async function renderPage(view: MyContributionsView, options: { closed?: boolean; readAgain?: () => Promise<MyContribution[]> } = {}) {
  const load = new MyContributionsLoad();
  load.view = view;
  const open = vi.fn(() => ({ afterClosed: () => of(options.closed ?? true) }));
  const announce = vi.fn().mockResolvedValue(undefined);
  const myContributions = vi.fn(options.readAgain ?? (() => Promise.resolve([])));
  const rendered = await render(MyContributions, {
    routes: [],
    providers: [
      provideTestTranslations(),
      provideServerTimeZone(),
      { provide: MyContributionsLoad, useValue: load },
      { provide: MatDialog, useValue: { open } },
      { provide: A11yAnnouncerService, useValue: { announce } },
      { provide: DirectoryApiService, useValue: { myContributions } },
    ],
  });
  return { ...rendered, open, announce, myContributions };
}

const items = () => within(screen.getByRole('list')).getAllByRole('listitem');

describe('MyContributions (S53, R-CTR-05)', () => {
  it('shows H1, intro and H2 of Figma 2056:2334 and one item per contribution, in the order of the answer', async () => {
    const { container } = await renderPage({ kind: 'list', items: [REPORT, TEST_RESULT, PROJECT_ENTRY] });

    expect(screen.getByRole('heading', { level: 1, name: 'Beitragen' })).toBeTruthy();
    expect(screen.getByText(/^Ihre Erfahrungen helfen Organisationen/)).toBeTruthy();
    expect(screen.getByRole('heading', { level: 2, name: 'Meine Beiträge' })).toBeTruthy();
    expect(items().map((item) => within(item).getByRole('heading', { level: 3 }).textContent?.trim())).toEqual([
      'BewerberPro – Erfahrungsbericht',
      'PersonalPlus Recruiting – Prüfergebnis',
      'TalentFlow – Eintrag aus einem Beschaffungsprojekt',
    ]);
    // The way to S55 (owner decision S8-19 4 (a)), then to S50 (U236)
    const links = screen.getAllByRole('link').filter((link) => link.closest('.pa-my-contributions__more') !== null);
    expect(links.map((link) => [link.textContent?.trim(), link.getAttribute('href')])).toEqual([
      ['Sie bieten Software an oder prüfen sie im Auftrag? Prüfergebnis veröffentlichen', '/beitragen/pruefergebnis'],
      ['Neues Beitragsprofil anlegen', '/beitragen/profil'],
    ]);
    // „Neues Prüfergebnis veröffentlichen“ only on the test result (R-VEN-07)
    expect(within(items()[0]).queryByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' })).toBeNull();
    expect(within(items()[1]).getByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' })).toBeTruthy();
    expect(within(items()[2]).queryByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' })).toBeNull();
    await expectNoAxeViolations(container);
  });

  it('INV:PUB-15 „Neues Prüfergebnis veröffentlichen“ opens S55 in the update mode for the entry; a withdrawn test result offers it not', async () => {
    const withdrawn: MyContribution = { ...TEST_RESULT, entryId: 'e-4', state: 'withdrawn', withdrawnAt: '2026-12-01T09:00:00+00:00' };
    await renderPage({ kind: 'list', items: [TEST_RESULT, withdrawn] });
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);

    within(items()[0]).getByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' }).click();

    expect(navigate).toHaveBeenCalledWith('/beitragen/pruefergebnis/e-2');
    expect(within(items()[1]).queryByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' })).toBeNull();
  });

  it('shows the empty state with „Produkt suchen“ to S40 when nothing is published', async () => {
    const { container } = await renderPage({ kind: 'list', items: [] });

    expect(screen.queryByRole('list')).toBeNull();
    expect(screen.getByText(/^Sie haben noch nichts veröffentlicht\./)).toBeTruthy();
    expect(screen.getByRole('link', { name: 'Produkt suchen' }).getAttribute('href')).toBe('/produkte');
    expect(screen.getByRole('link', { name: 'Neues Beitragsprofil anlegen' })).toBeTruthy();
    await expectNoAxeViolations(container);
  });

  it('shows the S80 server text in place when the list cannot be read', async () => {
    await renderPage({ kind: 'server' });

    expect(screen.queryByRole('heading', { level: 1, name: 'Beitragen' })).toBeNull();
    expect(screen.getByRole('heading', { level: 1 })).toBeTruthy();
  });

  it.each([
    [REPORT, 'contribute.mine.withdraw.reportNote'],
    [TEST_RESULT, 'contribute.mine.withdraw.testResultNote'],
    [PROJECT_ENTRY, undefined],
  ])('opens S36 with the text of the kind (R-CTR-06, U234): %#', (contribution, bodyKey) => {
    expect(withdrawBodyKey(contribution)).toBe(bodyKey);
  });

  it('withdraws through S36, reads the list again, focuses the item\'s status and announces it (Handoff §4.10)', async () => {
    const withdrawn: MyContribution = { ...REPORT, state: 'withdrawn', withdrawnAt: '2026-12-09T10:00:00+00:00' };
    const { fixture, open, announce, myContributions } = await renderPage(
      { kind: 'list', items: [REPORT, TEST_RESULT] },
      { readAgain: () => Promise.resolve([withdrawn, TEST_RESULT]) },
    );

    within(items()[0]).getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    await fixture.whenStable();

    expect(open).toHaveBeenCalledOnce();
    expect(open.mock.calls[0]).toEqual([expect.anything(), expect.objectContaining({ data: { entryId: 'e-1', bodyKey: 'contribute.mine.withdraw.reportNote' } })]);
    expect(myContributions).toHaveBeenCalledOnce();
    const status = within(items()[0]).getByText('Status: Zurückgezogen');
    expect(within(items()[0]).getByText(/· zurückgezogen am 09\.12\.2026$/)).toBeTruthy();
    expect(document.activeElement).toBe(status);
    expect(announce).toHaveBeenCalledExactlyOnceWith('publish.withdraw.done');
  });

  it('keeps everything when the entry is kept in S36', async () => {
    const { fixture, announce, myContributions } = await renderPage({ kind: 'list', items: [REPORT] }, { closed: false });

    screen.getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    await fixture.whenStable();

    expect(myContributions).not.toHaveBeenCalled();
    expect(announce).not.toHaveBeenCalled();
    expect(screen.getByText('Status: Sichtbar')).toBeTruthy();
  });

  it('shows the item as withdrawn without a day when the list cannot be read again', async () => {
    const { fixture, announce } = await renderPage(
      { kind: 'list', items: [REPORT, TEST_RESULT] },
      { readAgain: () => Promise.reject(new Error('offline')) },
    );

    within(items()[1]).getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    await fixture.whenStable();

    expect(within(items()[1]).getByText('Status: Zurückgezogen')).toBeTruthy();
    expect(within(items()[1]).queryByText(/zurückgezogen am/)).toBeNull();
    expect(within(items()[0]).getByText('Status: Sichtbar')).toBeTruthy();
    expect(document.activeElement).toBe(within(items()[1]).getByText('Status: Zurückgezogen'));
    expect(announce).toHaveBeenCalledExactlyOnceWith('publish.withdraw.done');
  });
});

describe('loadMyContributions', () => {
  it('reads the list, and turns any failure into the server text', async () => {
    const items = [REPORT];
    expect(await loadMyContributions({ myContributions: () => Promise.resolve(items) } as unknown as DirectoryApiService)).toEqual({
      kind: 'list',
      items,
    });
    expect(await loadMyContributions({ myContributions: () => Promise.reject(new Error('500')) } as unknown as DirectoryApiService)).toEqual({
      kind: 'server',
    });
  });
});
