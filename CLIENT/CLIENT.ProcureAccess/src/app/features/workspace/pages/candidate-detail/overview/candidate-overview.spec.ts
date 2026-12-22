// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { signal } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { Router } from '@angular/router';
import { render, screen, within } from '@testing-library/angular';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { OrganizationRole } from '@app/features/organization/models/organization';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { Candidate, CandidatePublication, TestEvidence } from '../../../models/candidates';
import { CandidatesApiService } from '../../../services/api/candidates-api.service';
import { candidateView, TEST_CANDIDATE, TEST_PROJECT } from '../../../testing/candidate-fixtures';
import { CandidateLoad, CandidateView } from '../candidate-load';
import { CandidateOverview } from './candidate-overview';

const EVIDENCE: TestEvidence = {
  id: 'e-1',
  testKind: 'procedure',
  testTypeId: 'softwareTest',
  otherTestTypeName: null,
  testedBy: 'Prüfstelle',
  testDate: '2026-09-01',
  testedVersion: null,
  evidenceUrl: null,
  qualificationNote: null,
  etag: '"1-1"',
};

/** An entry under the user's own profile (SPEC §8.20). */
const PUBLICATION: CandidatePublication = {
  softwareProductId: 'prod-1',
  entryId: 'entry-1',
  firstPublishedAt: '2026-12-07T09:00:00+00:00',
  publishedAt: '2026-12-09T23:30:00+00:00',
  versionNumber: 2,
  profileDisplayName: 'Beschaffung Nord',
  ownProfile: true,
  contributorProfileId: 'profile-1',
  changedSince: false,
};

/** The same entry under another user's profile: no profile id (PRV-04). */
const OTHER_PUBLICATION: CandidatePublication = { ...PUBLICATION, ownProfile: false, contributorProfileId: null };

describe('CandidateOverview (S34 Überblick, R-CAN-04)', () => {
  let setPageTitleState: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;
  let api: { get: ReturnType<typeof vi.fn>; remove: ReturnType<typeof vi.fn> };
  let directory: { withdraw: ReturnType<typeof vi.fn>; product: ReturnType<typeof vi.fn> };
  let load: CandidateLoad;

  async function openTab(view: CandidateView = candidateView(), role: OrganizationRole = 'editor', product = vi.fn().mockRejectedValue(new Error('not asked'))) {
    setPageTitleState = vi.fn();
    announce = vi.fn().mockResolvedValue(undefined);
    api = { get: vi.fn(), remove: vi.fn().mockResolvedValue(undefined) };
    directory = { withdraw: vi.fn().mockResolvedValue(undefined), product };
    load = new CandidateLoad();
    load.view.set(view);
    const rendered = await render(CandidateOverview, {
      routes: [{ path: '**', children: [] }],
      providers: [
        provideTestTranslations(),
        provideServerTimeZone(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: CandidateLoad, useValue: load },
        { provide: CandidatesApiService, useValue: api },
        { provide: DirectoryApiService, useValue: directory },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState } },
        {
          provide: ProcureAccessStore,
          useValue: {
            organizations: signal([{ id: 'org-1', name: 'Personalamt', type: 'publicBody', role }]),
            incrementLoadingCount: vi.fn(),
            decrementLoadingCount: vi.fn(),
          },
        },
      ],
    });
    await rendered.fixture.whenStable();
    return rendered;
  }

  const withCandidate = (changes: Partial<Candidate>) => candidateView({ candidate: { ...TEST_CANDIDATE, ...changes } });
  const facts = (container: Element, heading: string) => {
    const card = screen.getByRole('heading', { level: 2, name: heading }).closest('section')!;
    expect(container.contains(card)).toBe(true);
    return [...card.querySelectorAll('dl > div')].map((row) => [
      row.querySelector('dt')?.textContent?.trim(),
      row.querySelector('dd')?.textContent?.trim(),
    ]);
  };

  it('shows the four cards with the facts of the product; the page title names the tab, product and project (R-CAN-03)', async () => {
    const { container } = await openTab();

    expect(screen.getAllByRole('heading', { level: 2 }).map((heading) => heading.textContent?.trim())).toEqual([
      'Produktangaben',
      'Stand der Bewertung',
      'Veröffentlichung',
      'Nur für Ihre Organisation',
    ]);
    expect(facts(container, 'Produktangaben')).toEqual([
      ['Produktname', 'BewerberPro'],
      ['Anbieter', 'Beispiel Software GmbH'],
      ['Webseite des Anbieters', 'https://www.beispiel-software.de/bewerberpro'],
      ['Was kann das Produkt? (Stichworte)', 'Bewerbermanagement, Stellenausschreibungen, Terminplanung'],
      ['Anwendungstyp', 'Website oder Webanwendung, Mobile App'],
      ['Im Produktverzeichnis', 'Nicht verknüpft'],
    ]);
    expect(screen.getByRole('link', { name: 'https://www.beispiel-software.de/bewerberpro' }).getAttribute('href')).toBe(
      'https://www.beispiel-software.de/bewerberpro',
    );
    expect(setPageTitleState).toHaveBeenCalledWith({
      params: { tab: 'Überblick', product: 'BewerberPro', project: 'Neues Bewerbermanagement 2027' },
    });
    await expectNoAxeViolations();
  });

  it('leaves out optional facts that are empty, and the private list when both notes are', async () => {
    const { container } = await openTab(
      withCandidate({ vendor: null, website: null, functionalSummary: null, privateSection: { contactNotes: null, internalNotes: null } }),
    );

    expect(facts(container, 'Produktangaben').map(([term]) => term)).toEqual(['Produktname', 'Anwendungstyp', 'Im Produktverzeichnis']);
    expect(facts(container, 'Nur für Ihre Organisation')).toEqual([]);
  });

  describe('„Stand der Bewertung“', () => {
    it('INV:SIG-13 shows the server\'s progress and K1 with its seven counts in the order of the scale (D3 (b))', async () => {
      await openTab();

      expect(screen.getByText('Auf Barrierefreiheit geprüft: Nicht bekannt')).toBeTruthy();
      expect(
        screen.getByText('36 von 46 Kriterien eingeschätzt · Kriterienliste „HR-Software 2027“ (Katalogversion T.1)'),
      ).toBeTruthy();
      const breakdown = screen.getByRole('heading', { level: 4, name: 'Ihre Einschätzung nach „HR-Software 2027“' }).closest('section')!;
      expect([...breakdown.querySelectorAll('dd')].map((value) => value.textContent?.trim())).toEqual([
        '22 Kriterien',
        '3 Kriterien',
        '6 Kriterien',
        '2 Kriterien',
        '1 Kriterium',
        '2 Kriterien',
        '10 Kriterien',
      ]);
      expect(screen.getByRole('button', { name: 'Was bedeuten die Bewertungsstufen?' })).toBeTruthy();
      expect(screen.getByRole('link', { name: 'Zum Prüfnachweis' }).getAttribute('href')).toBe('/projekte/p-1/produkte/c-1/pruefnachweis');
      expect(screen.getByRole('link', { name: 'Zur Einschätzung' }).getAttribute('href')).toBe('/projekte/p-1/produkte/c-1/einschaetzung');
      await expectNoAxeViolations();
    });

    it('names the evidences as S32 does: „Ja – 2 Prüfnachweise: …“, the name of „Andere Prüfung“ and „Eigene Prüfung“', async () => {
      await openTab(
        withCandidate({
          testStatus: 'tested',
          testEvidences: [EVIDENCE, { ...EVIDENCE, id: 'e-2', testKind: 'other', testTypeId: null, otherTestTypeName: 'Hausprüfung' }],
        }),
      );
      expect(
        screen.getByText('Auf Barrierefreiheit geprüft: Ja – 2 Prüfnachweise: BIT inklusiv Software-Test, Hausprüfung'),
      ).toBeTruthy();
    });

    it('uses the singular for one evidence and „Nein“ / „Ja“ without evidences', async () => {
      await openTab(withCandidate({ testStatus: 'tested', testEvidences: [{ ...EVIDENCE, testKind: 'own', testTypeId: null }] }));
      expect(screen.getByText('Auf Barrierefreiheit geprüft: Ja – 1 Prüfnachweis: Eigene Prüfung ohne festes Verfahren')).toBeTruthy();
    });

    it('shows „Nein“ for a product that was not tested', async () => {
      await openTab(withCandidate({ testStatus: 'notTested' }));
      expect(screen.getByText('Auf Barrierefreiheit geprüft: Nein')).toBeTruthy();
    });

    it('without a list: „Noch keine Kriterienliste“ and the project notice instead of progress and K1', async () => {
      const { container } = await openTab(
        candidateView({
          project: { ...TEST_PROJECT, criteriaList: null },
          candidate: { ...TEST_CANDIDATE, progress: null, fulfillment: null },
          criteria: null,
        }),
      );

      expect(facts(container, 'Produktangaben')).toContainEqual(['Anwendungstyp', 'Noch keine Kriterienliste']);
      expect(screen.getByText(/^Diesem Projekt ist noch keine Kriterienliste zugeordnet\./)).toBeTruthy();
      expect(screen.queryByText(/Kriterien eingeschätzt/)).toBeNull();
      expect(screen.queryByRole('heading', { level: 4 })).toBeNull();
      expect(screen.getByRole('link', { name: 'Zur Einschätzung' })).toBeTruthy();
    });
  });

  it('facts only: the publication card says it is not published, and nothing anywhere is a verdict (SIG-01)', async () => {
    const { container } = await openTab();

    expect(screen.getByText('Noch nicht im Produktverzeichnis veröffentlicht.')).toBeTruthy();
    expect(screen.getByText(/^Wenn Sie veröffentlichen, erscheinen Prüfnachweis und Einschätzungen/)).toBeTruthy();
    // The legend's footnote says „kein Gesamturteil“; no share, score or grade appears
    expect(container.textContent).not.toMatch(/%|Punkte|Note:|Gesamturteil:/);
    expect(container.querySelector('progress, meter, [role="progressbar"], [role="meter"], svg, canvas')).toBeNull();
  });

  it('INV:PRV-02 keeps the private notes in their own card on the overview, with the text that they are never published', async () => {
    const { container } = await openTab();

    const card = screen.getByRole('heading', { level: 2, name: 'Nur für Ihre Organisation' }).closest('section')!;
    expect(card.classList).toContain('pa-overview__card--private');
    expect(card.textContent).toContain('Diese Angaben werden nie veröffentlicht');
    expect(facts(container, 'Nur für Ihre Organisation')).toEqual([
      ['Ansprechpersonen und Kontaktdaten', 'Frau Beispiel, Vertrieb'],
      ['Interne Notizen', 'Demo am 20.10.2026 vereinbart.'],
    ]);
    const publication = screen.getByRole('heading', { level: 2, name: 'Veröffentlichung' }).closest('section')!;
    expect(publication.textContent).not.toContain('Frau Beispiel');
  });

  describe('„Bearbeiten“ → S33', () => {
    it('is offered to an Editor in both editable cards, each described by its card heading', async () => {
      await openTab();

      const links = screen.getAllByRole('link', { name: 'Bearbeiten' });
      expect(links.map((link) => link.getAttribute('href'))).toEqual([
        '/projekte/p-1/produkte/c-1/bearbeiten',
        '/projekte/p-1/produkte/c-1/bearbeiten',
      ]);
      expect(links.map((link) => document.getElementById(link.getAttribute('aria-describedby')!)?.textContent?.trim())).toEqual([
        'Produktangaben',
        'Nur für Ihre Organisation',
      ]);
    });

    it('is not offered to a Reader', async () => {
      await openTab(candidateView(), 'reader');
      expect(screen.queryByRole('link', { name: 'Bearbeiten' })).toBeNull();
    });

    it('is not offered for an archived project (R-PRJ-05)', async () => {
      await openTab(candidateView({ project: { ...TEST_PROJECT, status: 'archived' } }), 'owner');
      expect(screen.queryByRole('link', { name: 'Bearbeiten' })).toBeNull();
    });
  });

  describe('„Produkt aus dem Projekt entfernen“ (R-CAN-09)', () => {
    const removeButton = () => screen.getByRole('button', { name: 'Produkt aus dem Projekt entfernen' });
    const problem = (status: number, name: string) =>
      new HttpErrorResponse({ status, error: { type: `https://procureaccess.de/problems/${name}`, status } });

    /** Clicks the button and, in the dialog that names the product, `action`. */
    async function removeAnd(action: 'Produkt entfernen' | 'Abbrechen') {
      removeButton().click();
      const dialog = await screen.findByRole('dialog', { name: 'Produkt entfernen?' });
      expect(dialog.textContent).toContain(
        '„BewerberPro“ wird mit Prüfnachweisen und Einschätzungen aus diesem Projekt entfernt. Das lässt sich nicht rückgängig machen.',
      );
      within(dialog).getByRole('button', { name: action }).click();
    }

    it('is the last action of the tab; after the confirmation the product is removed with its tag, S32 opens and the removal is announced', async () => {
      const { fixture, container } = await openTab();
      const navigate = vi.spyOn(fixture.debugElement.injector.get(Router), 'navigateByUrl').mockResolvedValue(true);

      expect([...container.querySelectorAll('a[href], button')].at(-1)).toBe(removeButton());
      await removeAnd('Produkt entfernen');
      await vi.waitFor(() => expect(announce).toHaveBeenCalled());

      expect(api.remove).toHaveBeenCalledWith('c-1', '"1-1"');
      expect(navigate).toHaveBeenCalledWith('/projekte/p-1');
      expect(announce).toHaveBeenCalledWith('candidate.removed', { product: 'BewerberPro' });
      // Without an entry there is nothing to say about one (WSP-04)
      expect(document.body.textContent).not.toContain('Beitragsprofil');
    });

    it('removes nothing when the user cancels', async () => {
      const { fixture } = await openTab();

      await removeAnd('Abbrechen');
      await fixture.whenStable();

      expect(api.remove).not.toHaveBeenCalled();
      expect(announce).not.toHaveBeenCalled();
    });

    it('counts a product another session removed meanwhile as removed', async () => {
      const { fixture } = await openTab();
      const navigate = vi.spyOn(fixture.debugElement.injector.get(Router), 'navigateByUrl').mockResolvedValue(true);
      api.remove.mockRejectedValue(problem(404, 'not-found'));

      await removeAnd('Produkt entfernen');
      await vi.waitFor(() => expect(announce).toHaveBeenCalledWith('candidate.removed', { product: 'BewerberPro' }));

      expect(navigate).toHaveBeenCalledWith('/projekte/p-1');
    });

    it('stays on the tab after a refused removal and reads the product again, so the next try carries the stored tag', async () => {
      const { fixture } = await openTab();
      const navigate = vi.spyOn(fixture.debugElement.injector.get(Router), 'navigateByUrl').mockResolvedValue(true);
      api.remove.mockRejectedValueOnce(problem(409, 'conflict'));
      api.get.mockResolvedValue({ ...TEST_CANDIDATE, name: 'BewerberPro 2', etag: '"1-2"' });

      await removeAnd('Produkt entfernen');
      await vi.waitFor(() => expect(api.get).toHaveBeenCalledWith('c-1'));
      await fixture.whenStable();

      expect(navigate).not.toHaveBeenCalled();
      expect(announce).not.toHaveBeenCalled();
      expect(screen.getByText('BewerberPro 2')).toBeTruthy();
      removeButton().click();
      within(await screen.findByRole('dialog', { name: 'Produkt entfernen?' }))
        .getByRole('button', { name: 'Produkt entfernen' })
        .click();
      await vi.waitFor(() => expect(api.remove).toHaveBeenLastCalledWith('c-1', '"1-2"'));
    });

    it('is not offered to a Reader, who gets no action in the tab but the ways to the other tabs (R-CAN-10)', async () => {
      const { container } = await openTab(candidateView(), 'reader');

      expect(screen.queryByRole('button', { name: 'Produkt aus dem Projekt entfernen' })).toBeNull();
      expect(container.querySelector('input, select, textarea')).toBeNull();
      expect(screen.getAllByRole('link').map((link) => link.textContent?.trim())).toEqual([
        'https://www.beispiel-software.de/bewerberpro',
        'Zum Prüfnachweis',
        'Zur Einschätzung',
      ]);
    });

    it('is not offered for an archived project (R-PRJ-05)', async () => {
      await openTab(candidateView({ project: { ...TEST_PROJECT, status: 'archived' } }), 'owner');
      expect(screen.queryByRole('button', { name: 'Produkt aus dem Projekt entfernen' })).toBeNull();
    });
  });
  describe('„Im Produktverzeichnis“ of a linked candidate (R-CAN-04, #588)', () => {
    const linked = withCandidate({ directoryProduct: { id: 'prod-1', name: 'Beispiel Office' } });
    const header = (vendorEntryCount: number, independentEntryCount: number, reportCount: number) =>
      vi.fn().mockResolvedValue({ id: 'prod-1', name: 'Beispiel Office', vendorEntryCount, independentEntryCount, reportCount });

    it("links to S41 with the count of the product's visible entries, read past the browser cache", async () => {
      const product = header(1, 1, 1);
      const { container } = await openTab(linked, 'editor', product);

      const link = screen.getByRole('link', { name: 'Verknüpft: Beispiel Office – 3 veröffentlichte Einträge ansehen' });
      expect(link.getAttribute('href')).toBe('/produkte/prod-1');
      expect(product).toHaveBeenCalledExactlyOnceWith('prod-1', true);
      // The last fact of „Produktangaben“, as in the frame
      expect(facts(container, 'Produktangaben').at(-1)).toEqual(['Im Produktverzeichnis', 'Verknüpft: Beispiel Office – 3 veröffentlichte Einträge ansehen']);
      await expectNoAxeViolations();
    });

    it('says one entry in the singular', async () => {
      await openTab(linked, 'editor', header(0, 0, 1));

      expect(screen.getByRole('link', { name: 'Verknüpft: Beispiel Office – 1 veröffentlichten Eintrag ansehen' })).toBeTruthy();
    });

    for (const [status, cause] of [
      [404, 'the product has no visible entry'],
      [0, 'the read failed'],
    ] as const) {
      it(`links without a count when ${cause} (${status}, U87)`, async () => {
        await openTab(linked, 'editor', vi.fn().mockRejectedValue(new HttpErrorResponse({ status })));

        expect(screen.getByRole('link', { name: 'Verknüpft: Beispiel Office – im Produktverzeichnis ansehen' })).toBeTruthy();
      });
    }

    it('says „Nicht verknüpft“ without a link and asks the directory nothing', async () => {
      const product = header(1, 0, 0);
      const { container } = await openTab(withCandidate({ directoryProduct: null }), 'editor', product);

      expect(facts(container, 'Produktangaben')).toContainEqual(['Im Produktverzeichnis', 'Nicht verknüpft']);
      expect(product).not.toHaveBeenCalled();
    });
  });

  describe('„Veröffentlichung“ with an entry (R-CAN-04, R-PUB-07 – R-PUB-09)', () => {
    const card = () => screen.getByRole('heading', { level: 2, name: 'Veröffentlichung' }).closest('section')!;
    // The first publication links the candidate to the entry's product (SPEC §8.32)
    const withPublication = (publication: CandidatePublication, project = TEST_PROJECT) =>
      candidateView({
        project,
        candidate: { ...TEST_CANDIDATE, testStatus: 'tested', publication, directoryProduct: { id: 'prod-1', name: 'Beispiel Office' } },
      });

    it("names the day in the server's time zone and the profile, and offers the withdrawal; „Eintrag aktualisieren“ is in the title row", async () => {
      const { container } = await openTab(withPublication(PUBLICATION));

      // 23:30 UTC is the next day in Berlin, the server's 🔧 App:TimeZone (S8-07)
      expect(
        within(card()).getByText('Veröffentlicht am 10.12.2026. Spätere Änderungen hier werden nicht automatisch übernommen.'),
      ).toBeTruthy();
      expect(within(card()).getByText('Veröffentlicht unter dem Beitragsprofil „Beschaffung Nord“.')).toBeTruthy();
      expect(within(card()).queryByRole('link')).toBeNull();
      expect(within(card()).getByRole('button', { name: 'Veröffentlichung zurückziehen' })).toBeTruthy();
      expect(card().textContent).not.toContain('Noch nicht im Produktverzeichnis veröffentlicht.');
      expect(card().textContent).not.toContain('Wenn Sie veröffentlichen');
      expect(card().textContent).not.toContain('Sie haben seit der Veröffentlichung');
      // Linked by its publication: the row names the product, never „Nicht verknüpft“ (#588)
      expect(facts(container, 'Produktangaben')).toContainEqual(['Im Produktverzeichnis', 'Verknüpft: Beispiel Office – im Produktverzeichnis ansehen']);
      await expectNoAxeViolations();
    });

    it('INV:PUB-15 shows another Editor the hint about the other profile, and the withdrawal (R-PUB-07)', async () => {
      await openTab(withPublication({ ...OTHER_PUBLICATION, changedSince: true }));

      expect(
        within(card()).getByText(
          'Dieser Eintrag wurde unter dem Beitragsprofil „Beschaffung Nord“ veröffentlicht. Aktualisieren kann ihn nur, wer dieses Profil nutzt. Sie können die Veröffentlichung zurückziehen und den Eintrag danach unter Ihrem Profil neu veröffentlichen.',
        ),
      ).toBeTruthy();
      expect(within(card()).queryByRole('link', { name: 'Eintrag aktualisieren' })).toBeNull();
      expect(within(card()).getByRole('button', { name: 'Veröffentlichung zurückziehen' })).toBeTruthy();
      // The profile is named once
      expect(card().textContent).not.toContain('Veröffentlicht unter dem Beitragsprofil');
      await expectNoAxeViolations();
    });

    it('offers a Reader no action', async () => {
      await openTab(withPublication({ ...OTHER_PUBLICATION, changedSince: true }), 'reader');

      expect(within(card()).getByText('Veröffentlicht unter dem Beitragsprofil „Beschaffung Nord“.')).toBeTruthy();
      expect(within(card()).queryByRole('link')).toBeNull();
      expect(within(card()).queryByRole('button')).toBeNull();
    });

    it("offers the profile's user as a Reader only the withdrawal (SPEC §8.21)", async () => {
      await openTab(withPublication(PUBLICATION), 'reader');

      expect(within(card()).getByRole('button', { name: 'Veröffentlichung zurückziehen' })).toBeTruthy();
    });

    it('offers the withdrawal and no hint about updating in an archived project (a withdrawal changes nothing in it)', async () => {
      await openTab(withPublication(OTHER_PUBLICATION, { ...TEST_PROJECT, status: 'archived' }), 'owner');

      expect(within(card()).getByText('Veröffentlicht unter dem Beitragsprofil „Beschaffung Nord“.')).toBeTruthy();
      expect(card().textContent).not.toContain('Aktualisieren kann ihn nur');
      expect(within(card()).getByRole('button', { name: 'Veröffentlichung zurückziehen' })).toBeTruthy();
    });

    it('names no profile that is gone', async () => {
      await openTab(withPublication({ ...OTHER_PUBLICATION, profileDisplayName: null }));

      expect(card().textContent).not.toContain('Beitragsprofil');
      expect(within(card()).getByRole('button', { name: 'Veröffentlichung zurückziehen' })).toBeTruthy();
    });

    it('withdraws through S36: the card shows the product unpublished, its heading takes the focus and the withdrawal is announced (R-PUB-08)', async () => {
      const { fixture } = await openTab(withPublication(PUBLICATION));

      within(card()).getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
      const dialog = await screen.findByRole('dialog', { name: 'Veröffentlichung zurückziehen?' });
      within(dialog).getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
      await vi.waitFor(() => expect(announce).toHaveBeenCalledWith('publish.withdraw.done'));
      await fixture.whenStable();

      expect(directory.withdraw).toHaveBeenCalledWith('entry-1');
      expect(within(card()).getByText('Noch nicht im Produktverzeichnis veröffentlicht.')).toBeTruthy();
      expect(within(card()).queryByRole('button', { name: 'Veröffentlichung zurückziehen' })).toBeNull();
      await vi.waitFor(() => expect(document.activeElement).toBe(screen.getByRole('heading', { level: 2, name: 'Veröffentlichung' })));
      const view = load.view();
      expect(view.kind === 'candidate' ? view.candidate?.publication : undefined).toBeNull();
    });

    it('keeps the entry when the user chooses „Eintrag behalten“', async () => {
      const { fixture } = await openTab(withPublication(PUBLICATION));

      within(card()).getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
      within(await screen.findByRole('dialog', { name: 'Veröffentlichung zurückziehen?' }))
        .getByRole('button', { name: 'Eintrag behalten' })
        .click();
      await fixture.whenStable();

      expect(directory.withdraw).not.toHaveBeenCalled();
      expect(announce).not.toHaveBeenCalled();
      expect(within(card()).getByRole('button', { name: 'Veröffentlichung zurückziehen' })).toBeTruthy();
    });

    it("INV:WSP-04 says in the removal's confirmation that the entry stays and who can withdraw it afterwards (R-CAN-09)", async () => {
      const { fixture } = await openTab(withPublication(OTHER_PUBLICATION));

      screen.getByRole('button', { name: 'Produkt aus dem Projekt entfernen' }).click();
      const dialog = await screen.findByRole('dialog', { name: 'Produkt entfernen?' });
      expect(dialog.textContent).toContain(
        'Der veröffentlichte Eintrag bleibt im Produktverzeichnis sichtbar. Zurückziehen kann ihn danach nur, wer das Beitragsprofil „Beschaffung Nord“ nutzt.',
      );
      await expectNoAxeViolations(dialog);
      within(dialog).getByRole('button', { name: 'Abbrechen' }).click();
      await fixture.whenStable();
    });
  });
});
