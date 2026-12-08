// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { BreakpointObserver } from '@angular/cdk/layout';
import { Component, inject, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router } from '@angular/router';
import { render, screen, within } from '@testing-library/angular';
import { of } from 'rxjs';

import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { CandidatePublication, CandidateTab } from '../../models/candidates';
import { candidateView, TEST_CANDIDATE, TEST_PROJECT } from '../../testing/candidate-fixtures';
import { CandidateDetailPage, candidateTabTitle } from './candidate-detail';
import { CandidateLoad, CandidateView } from './candidate-load';

@Component({ selector: 'pa-test-overview', template: '' })
class OverviewStub {}

/** A tab without content: titles the page as every tab does. */
@Component({ selector: 'pa-test-tab', template: '' })
class TabStub {
  constructor() {
    candidateTabTitle(inject(ActivatedRoute).snapshot.data['tab'] as CandidateTab);
  }
}

/** An entry under the user's own profile (SPEC §8.20). */
const PUBLICATION: CandidatePublication = {
  softwareProductId: 'prod-1',
  entryId: 'e-1',
  firstPublishedAt: '2026-12-07T09:00:00Z',
  publishedAt: '2026-12-07T09:00:00Z',
  versionNumber: 1,
  profileDisplayName: 'Beschaffung Nord',
  ownProfile: true,
  contributorProfileId: 'cp-1',
  changedSince: false,
};

describe('CandidateDetailPage (S34 with its tabs as routes, R-CAN-03)', () => {
  let setPageTitleState: ReturnType<typeof vi.fn>;

  async function openPage(
    view: CandidateView = candidateView(),
    { url = '/projekte/p-1/produkte/c-1', wide = true, role }: { url?: string; wide?: boolean; role?: string } = {},
  ) {
    setPageTitleState = vi.fn();
    const load = new CandidateLoad();
    load.view.set(view);
    const rendered = await render(CandidateDetailPage, {
      routes: [
        {
          path: 'projekte/:id/produkte/:pid',
          children: [
            { path: '', pathMatch: 'full', component: OverviewStub },
            { path: 'pruefnachweis', component: TabStub, data: { tab: 'evidence' } },
            { path: 'einschaetzung', component: TabStub, data: { tab: 'assessment' } },
          ],
        },
      ],
      providers: [
        provideTestTranslations(),
        { provide: CandidateLoad, useValue: load },
        { provide: PageTitleStrategy, useValue: { setPageTitleState } },
        { provide: ProcureAccessStore, useValue: { organizations: signal(role ? [{ id: 'org-1', name: 'Personalamt', role }] : []) } },
        { provide: BreakpointObserver, useValue: { observe: () => of({ matches: wide }), isMatched: () => wide } },
      ],
    });
    await TestBed.inject(Router).navigateByUrl(url);
    await rendered.fixture.whenStable();
    return rendered;
  }

  const tabLinks = () => screen.getAllByRole('tab');

  it('shows the product as H1, the vendor line and the three tabs as routes, Überblick selected, the tab in its panel', async () => {
    await openPage();

    expect(screen.getByRole('heading', { level: 1, name: 'BewerberPro' })).toBeTruthy();
    expect(screen.getByText('Anbieter: Beispiel Software GmbH')).toBeTruthy();
    // The path of the frame (owner decision S6-14 D6 (a)): Projekte › project › product
    const path = screen.getByRole('navigation', { name: 'Sie sind hier' });
    expect(within(path).getAllByRole('link').map((link) => [link.textContent?.trim(), link.getAttribute('href')])).toEqual([
      ['Projekte', '/projekte'],
      ['Neues Bewerbermanagement 2027', '/projekte/p-1'],
    ]);
    expect(within(path).getByText('BewerberPro').getAttribute('aria-current')).toBe('page');
    const links = tabLinks();
    expect(links.map((link) => link.textContent?.trim())).toEqual(['Überblick', 'Prüfnachweis', 'Einschätzung nach Kriterien']);
    expect(links.map((link) => link.getAttribute('href'))).toEqual([
      '/projekte/p-1/produkte/c-1',
      '/projekte/p-1/produkte/c-1/pruefnachweis',
      '/projekte/p-1/produkte/c-1/einschaetzung',
    ]);
    expect(links.map((link) => link.getAttribute('aria-selected'))).toEqual(['true', 'false', 'false']);
    const panel = screen.getByRole('tabpanel', { name: 'Überblick' });
    expect(panel.querySelector('pa-test-overview')).not.toBeNull();
    await expectNoAxeViolations();
  });

  it('selects the tab of the address and gives its page its own title (R-CAN-03)', async () => {
    await openPage(candidateView(), { url: '/projekte/p-1/produkte/c-1/einschaetzung' });

    expect(tabLinks().map((link) => link.getAttribute('aria-selected'))).toEqual(['false', 'false', 'true']);
    expect(setPageTitleState).toHaveBeenCalledWith({
      params: { tab: 'Einschätzung nach Kriterien', product: 'BewerberPro', project: 'Neues Bewerbermanagement 2027' },
    });
  });

  it('shows the short label „Einschätzung“ below 600 px; the page title keeps the full name (U31)', async () => {
    await openPage(candidateView(), { url: '/projekte/p-1/produkte/c-1/einschaetzung', wide: false });

    expect(tabLinks().map((link) => link.textContent?.trim())).toEqual(['Überblick', 'Prüfnachweis', 'Einschätzung']);
    const [state] = setPageTitleState.mock.lastCall as [{ params: { tab: string } }];
    expect(state.params.tab).toBe('Einschätzung nach Kriterien');
  });

  it('leaves out the vendor line without a vendor and shows the archived note (R-PRJ-05)', async () => {
    await openPage(candidateView({ project: { ...TEST_PROJECT, status: 'archived' }, candidate: { ...TEST_CANDIDATE, vendor: null } }));

    expect(screen.queryByText(/^Anbieter:/)).toBeNull();
    expect(screen.getByText(/^Dieses Projekt ist archiviert\./)).toBeTruthy();
  });

  describe('„Im Produktverzeichnis veröffentlichen“ (R-PUB-01)', () => {
    const cta = () => screen.queryByRole('link', { name: 'Im Produktverzeichnis veröffentlichen' });

    it('INV:A11Y-09 is a link to S35 for an Editor, always enabled, described by its hint while the test status is „Nicht bekannt“', async () => {
      await openPage(candidateView(), { role: 'editor' });

      const link = cta();
      expect(link?.getAttribute('href')).toBe('/projekte/p-1/produkte/c-1/veroeffentlichen');
      expect(link?.getAttribute('aria-disabled')).toBeNull();
      const hint = screen.getByText('Erst möglich, wenn angegeben ist, ob das Produkt geprüft wurde.');
      expect(link?.getAttribute('aria-describedby')).toBe(hint.id);
      await expectNoAxeViolations();
    });

    it('has no hint once the test status is „Ja“ or „Nein“', async () => {
      await openPage(candidateView({ candidate: { ...TEST_CANDIDATE, testStatus: 'notTested' } }), { role: 'owner' });

      expect(cta()?.getAttribute('aria-describedby')).toBeNull();
      expect(screen.queryByText('Erst möglich, wenn angegeben ist, ob das Produkt geprüft wurde.')).toBeNull();
    });

    it('is not offered to a Reader', async () => {
      await openPage(candidateView(), { role: 'reader' });
      expect(cta()).toBeNull();
    });

    it('is not offered in an archived project', async () => {
      await openPage(candidateView({ project: { ...TEST_PROJECT, status: 'archived' } }), { role: 'owner' });
      expect(cta()).toBeNull();
    });

    it('is not offered for a candidate with an entry', async () => {
      await openPage(candidateView({ candidate: { ...TEST_CANDIDATE, publication: PUBLICATION } }), { role: 'owner' });
      expect(cta()).toBeNull();
    });
  });

  describe('„Eintrag aktualisieren“ (S8-15; R-PUB-07, R-PUB-09)', () => {
    const update = () => screen.queryByRole('link', { name: 'Eintrag aktualisieren' });
    const changed = 'Sie haben seit der Veröffentlichung Änderungen vorgenommen. Möchten Sie den Eintrag aktualisieren?';
    const withEntry = (publication: CandidatePublication, project = TEST_PROJECT) =>
      candidateView({ project, candidate: { ...TEST_CANDIDATE, testStatus: 'tested', publication } });

    it('INV:PUB-15 takes the place of the publish button for the profile\'s user: a link to S35 in update mode, on every tab', async () => {
      await openPage(withEntry(PUBLICATION), { role: 'editor' });

      expect(update()?.getAttribute('href')).toBe('/projekte/p-1/produkte/c-1/veroeffentlichen');
      expect(update()?.getAttribute('aria-describedby')).toBeNull();
      expect(screen.queryByText(changed)).toBeNull();
      await expectNoAxeViolations();

      await TestBed.inject(Router).navigateByUrl('/projekte/p-1/produkte/c-1/einschaetzung');
      expect(update()).not.toBeNull();
    });

    it('is described by the changed-since hint when a published field changed (R-PUB-09)', async () => {
      await openPage(withEntry({ ...PUBLICATION, changedSince: true }), { role: 'owner' });

      const hint = screen.getByText(changed);
      expect(update()?.getAttribute('aria-describedby')).toBe(hint.id);
      await expectNoAxeViolations();
    });

    it('INV:PUB-15 is not offered for an entry of another user\'s profile, nor the changed-since question (R-PUB-07, S8-15 D4 (a))', async () => {
      await openPage(withEntry({ ...PUBLICATION, ownProfile: false, contributorProfileId: null, changedSince: true }), { role: 'editor' });

      expect(update()).toBeNull();
      expect(screen.queryByText(changed)).toBeNull();
    });

    it('is not offered to a Reader, nor the changed-since question', async () => {
      await openPage(withEntry({ ...PUBLICATION, changedSince: true }), { role: 'reader' });
      expect(update()).toBeNull();
      expect(screen.queryByText(changed)).toBeNull();
    });

    it('is not offered in an archived project (R-PRJ-05)', async () => {
      await openPage(withEntry(PUBLICATION, { ...TEST_PROJECT, status: 'archived' }), { role: 'owner' });
      expect(update()).toBeNull();
    });
  });

  it('INV:TEN-01 shows „Seite nicht gefunden“ in place, without tabs', async () => {
    await openPage({ kind: 'notFound' });

    expect(screen.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeTruthy();
    expect(screen.queryByRole('tablist')).toBeNull();
  });
});
