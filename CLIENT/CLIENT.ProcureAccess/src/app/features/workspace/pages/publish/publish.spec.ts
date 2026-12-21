// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { BreakpointObserver } from '@angular/cdk/layout';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { Router, RouterOutlet } from '@angular/router';
import { render, screen, within } from '@testing-library/angular';
import { of } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { SnackbarService } from '@app/core/services/snackbar.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { ConfiguratorApiService } from '@app/features/configurator/services/api/configurator-api.service';
import { ProductIdentityMatch } from '@app/features/directory/models/directory';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { ContributorProfile } from '@app/features/identity/models/contributor-profile';
import { ContributorProfileApiService } from '@app/features/identity/services/api/contributor-profile-api.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { Candidate, CandidatePublication } from '../../models/candidates';
import { Project } from '../../models/projects';
import { CandidatesApiService } from '../../services/api/candidates-api.service';
import { ProjectsApiService } from '../../services/api/projects-api.service';
import { PublishDraft, PublishDraftService } from '../../services/publish-draft.service';
import { TEST_CANDIDATE, TEST_PROJECT } from '../../testing/candidate-fixtures';
import { PublishPage } from './publish';
import { PublishLoad, publishTitleKey, PublishView } from './publish-load';

@Component({ selector: 'pa-test-page', template: '' })
class PageStub {}

/** The shell's outlet, in which the router opens S35. */
@Component({ selector: 'pa-test-outlet', imports: [RouterOutlet], template: '<router-outlet />' })
class Outlet {}

const READY: Candidate = { ...TEST_CANDIDATE, testStatus: 'tested' };
const OFFICE: ProductIdentityMatch = { id: 'prod-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH', websiteUrl: 'https://bewerberpro.example' };
const SIMILAR: ProductIdentityMatch = { id: 'prod-2', name: 'BewerberPro Cloud', vendor: null, websiteUrl: null };
const PROFILE: ContributorProfile = { id: 'cp-1', displayName: 'Beschaffung Nord', kind: 'institution', createdAt: '2026-12-01T09:00:00Z' };
const PUBLISHED: CandidatePublication = {
  softwareProductId: 'prod-1',
  entryId: 'e-1',
  firstPublishedAt: '2026-12-07T09:00:00Z',
  publishedAt: '2026-12-07T09:00:00Z',
  versionNumber: 1,
  profileDisplayName: 'Beschaffung Nord',
  ownProfile: true,
  contributorProfileId: 'cp-1',
  changedSince: true,
};
const RESULT = { softwareProductId: 'prod-1', entryId: 'e-9', versionNumber: 1, publishedAt: '2026-12-08T10:00:00Z' };

function view(changes: { project?: Partial<Project>; candidate?: Partial<Candidate>; matches?: ProductIdentityMatch[] } = {}): PublishView {
  return {
    kind: 'publish',
    project: { ...TEST_PROJECT, ...changes.project },
    candidate: { ...READY, ...changes.candidate },
    matches: changes.matches ?? [OFFICE, SIMILAR],
  };
}

function problem(status: number, type: string, errors?: Record<string, string[]>): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { type: `https://procureaccess.example/problems/${type}`, status, errors } });
}

describe('PublishPage (S35, R-PUB-01 – R-PUB-06)', () => {
  let publish: ReturnType<typeof vi.fn>;
  let setPageTitleState: ReturnType<typeof vi.fn>;
  let changePageInPlace: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;
  let getCandidate: ReturnType<typeof vi.fn>;
  let dialogOpen: ReturnType<typeof vi.fn>;

  async function openPage(
    shown: PublishView = view(),
    {
      role = 'editor',
      state,
      profiles = [PROFILE],
      draft,
    }: { role?: string; state?: Record<string, unknown>; profiles?: ContributorProfile[]; draft?: Partial<PublishDraft> } = {},
  ) {
    publish = vi.fn().mockResolvedValue(RESULT);
    setPageTitleState = vi.fn();
    changePageInPlace = vi.fn();
    announce = vi.fn().mockResolvedValue(undefined);
    getCandidate = vi.fn().mockResolvedValue(shown.kind === 'publish' ? shown.candidate : READY);
    dialogOpen = vi.fn();
    const load = new PublishLoad();
    load.view.set(shown);
    const rendered = await render(Outlet, {
      routes: [
        { path: 'projekte/:id/produkte/:pid/veroeffentlichen', component: PublishPage, providers: [{ provide: PublishLoad, useValue: load }] },
        { path: '**', component: PageStub },
      ],
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState, changePageInPlace } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: SnackbarService, useValue: { showError: vi.fn() } },
        {
          provide: ProcureAccessStore,
          useValue: {
            organizations: signal([{ id: 'org-1', name: 'Personalamt', role }]),
            incrementLoadingCount: vi.fn(),
            decrementLoadingCount: vi.fn(),
            session: () => ({ id: 'u1', email: 'ada@example.test' }),
            resendConfirmation: vi.fn(),
          },
        },
        { provide: BreakpointObserver, useValue: { observe: () => of({ matches: true }), isMatched: () => true } },
        { provide: ContributorProfileApiService, useValue: { mine: vi.fn().mockResolvedValue(profiles), create: vi.fn() } },
        { provide: CandidatesApiService, useValue: { publish, get: getCandidate } },
        { provide: ProjectsApiService, useValue: { get: vi.fn().mockResolvedValue(TEST_PROJECT) } },
        { provide: ConfiguratorApiService, useValue: { list: vi.fn().mockResolvedValue([]) } },
        { provide: CatalogApiService, useValue: {} },
        { provide: DirectoryApiService, useValue: { identityMatches: vi.fn().mockResolvedValue([OFFICE]) } },
        { provide: MatDialog, useValue: { open: dialogOpen } },
      ],
    });
    // A form left for S34b, opened again with „Zurück zum Veröffentlichen“
    let seeded: PublishDraft | null = null;
    if (draft !== undefined) {
      const drafts = TestBed.inject(PublishDraftService);
      seeded = { ...drafts.start('c-1'), ...draft };
      drafts.save(seeded);
      state ??= { resumePublish: true };
    }
    await TestBed.inject(Router).navigateByUrl('/projekte/p-1/produkte/c-1/veroeffentlichen', state ? { state } : {});
    await settle(rendered.fixture);
    return { ...rendered, draft: seeded };
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  }

  async function click(element: HTMLElement, fixture: { whenStable(): Promise<unknown> }) {
    element.click();
    await settle(fixture);
  }

  const heading2 = () => screen.getByRole('heading', { level: 2 });

  describe('blocked (R-PUB-02)', () => {
    it('INV:A11Y-09 shows the test status notice with „Zum Prüfnachweis“ to S34a instead of the stepper, the path and the way back', async () => {
      await openPage(view({ candidate: { testStatus: 'unknown' } }));

      expect(screen.getByRole('heading', { level: 1, name: 'Eintrag veröffentlichen' })).toBeTruthy();
      const path = screen.getByRole('navigation', { name: 'Sie sind hier' });
      expect(within(path).getAllByRole('link').map((link) => link.getAttribute('href'))).toEqual([
        '/projekte',
        '/projekte/p-1',
        '/projekte/p-1/produkte/c-1',
      ]);
      expect(within(path).getByText('Veröffentlichen').getAttribute('aria-current')).toBe('page');
      expect(screen.getByText('Prüfstatus fehlt noch')).toBeTruthy();
      expect(screen.getByRole('link', { name: 'Zum Prüfnachweis' }).getAttribute('href')).toBe('/projekte/p-1/produkte/c-1/pruefnachweis');
      expect(screen.getByText('Danach folgen: Produkt zuordnen, Inhalt prüfen, Namen wählen, bestätigen.')).toBeTruthy();
      expect(screen.getByRole('link', { name: 'Zurück zum Produkt' }).getAttribute('href')).toBe('/projekte/p-1/produkte/c-1');
      expect(screen.queryByText('Produkt zuordnen', { selector: 'li *' })).toBeNull();
      expect(screen.queryByText('Kriterienliste fehlt noch')).toBeNull();
      expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { product: 'BewerberPro' } });
      await expectNoAxeViolations();
    });

    it('„Zum Prüfnachweis“ asks S34a to focus its test status (navigation state)', async () => {
      const { fixture } = await openPage(view({ candidate: { testStatus: 'unknown' } }));
      const router = TestBed.inject(Router);
      const navigate = vi.spyOn(router, 'navigateByUrl');

      await click(screen.getByRole('link', { name: 'Zum Prüfnachweis' }), fixture);

      const [, extras] = navigate.mock.lastCall as [unknown, { state?: unknown }];
      expect(extras.state).toEqual({ focusTestStatus: true });
    });

    it('shows both notices when the list is missing too, the test status first (owner decision S8-14a 4)', async () => {
      await openPage(view({ candidate: { testStatus: 'unknown' }, project: { criteriaList: null } }));

      // Each title after the notice's hidden prefix „Achtung:“
      const titles = screen.getAllByText(/fehlt noch$/).map((title) => title.textContent?.replace(/^Achtung:\s*/, '').trim());
      expect(titles).toEqual(['Prüfstatus fehlt noch', 'Kriterienliste fehlt noch']);
      expect(screen.getByRole('button', { name: 'Kriterienliste zuordnen' })).toBeTruthy();
      await expectNoAxeViolations();
    });

    it('„Kriterienliste zuordnen“ opens the dialog of S32 and then shows the stepper as a new page', async () => {
      const { fixture } = await openPage(view({ project: { criteriaList: null } }));
      dialogOpen.mockReturnValue({ afterClosed: () => of({ kind: 'assigned', list: TEST_PROJECT.criteriaList }) });

      await click(screen.getByRole('button', { name: 'Kriterienliste zuordnen' }), fixture);
      await settle(fixture);

      expect(dialogOpen).toHaveBeenCalled();
      expect(changePageInPlace).toHaveBeenCalledWith('pageTitle.publish.step');
      expect(announce).toHaveBeenCalledWith('projects.criteria.assigned', { name: 'HR-Software 2027' });
      expect(heading2().textContent?.trim()).toBe('Produkt zuordnen');
    });
  });

  it('INV:SEC-10 shows „Kein Zugriff“ to a Reader (R-PUB-01: Editor and Owner only)', async () => {
    await openPage(view(), { role: 'reader' });

    expect(screen.getByRole('heading', { level: 1, name: 'Kein Zugriff' })).toBeTruthy();
    expect(screen.queryByRole('navigation', { name: 'Sie sind hier' })).toBeNull();
  });

  it('shows the archived note and no stepper in an archived project (R-PRJ-05)', async () => {
    await openPage(view({ project: { status: 'archived' } }));

    expect(screen.getByText(/^Dieses Projekt ist archiviert\./)).toBeTruthy();
    expect(screen.queryByRole('button', { name: 'Weiter' })).toBeNull();
  });

  describe('step 1 „Produkt zuordnen“ (R-PUB-03)', () => {
    it('INV:PUB-07 offers the resolver\'s matches in their order, then the new product, none chosen; the title names the step', async () => {
      await openPage();

      const group = screen.getByRole('group', { name: 'Welches Produkt im Verzeichnis ist gemeint?' });
      expect(within(group).getByText('Diese Produkte im Verzeichnis haben einen ähnlichen Namen:')).toBeTruthy();
      const options = within(group).getAllByRole('radio');
      expect(options.map((option) => option.closest('mat-radio-button')?.textContent?.trim())).toEqual([
        'BewerberPro Anbieter: Beispiel Software GmbH https://bewerberpro.example',
        'BewerberPro Cloud',
        'Keines davon – „BewerberPro“ neu ins Verzeichnis aufnehmen',
      ]);
      expect(options.some((option) => (option as HTMLInputElement).checked)).toBe(false);
      expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 1, step: 'Produkt zuordnen', product: 'BewerberPro' }, error: false });
      await expectNoAxeViolations();
    });

    it('without matches offers only the new product', async () => {
      await openPage(view({ matches: [] }));

      expect(screen.queryByText('Diese Produkte im Verzeichnis haben einen ähnlichen Namen:')).toBeNull();
      expect(screen.getAllByRole('radio')).toHaveLength(1);
    });

    it('INV:A11Y-01 „Weiter“ without a choice shows the error under the group and focuses its first option', async () => {
      const { fixture } = await openPage();

      await click(screen.getByRole('button', { name: 'Weiter' }), fixture);

      const error = screen.getByText('Bitte wählen Sie eine Option.');
      expect(screen.getByRole('group', { name: 'Welches Produkt im Verzeichnis ist gemeint?' }).getAttribute('aria-describedby')).toBe(error.id);
      expect(document.activeElement).toBe(screen.getAllByRole('radio')[0]);
      expect(heading2().textContent?.trim()).toBe('Produkt zuordnen');
    });

    it('INV:A11Y-01 a choice moves on to step 2 and focuses its heading', async () => {
      const { fixture } = await openPage();

      await click(screen.getByRole('radio', { name: /^BewerberPro Cloud/ }), fixture);
      await click(screen.getByRole('button', { name: 'Weiter' }), fixture);

      expect(heading2().textContent?.trim()).toBe('Inhalt prüfen');
      expect(document.activeElement).toBe(heading2());
    });

    it('is skipped when the candidate has an entry: step 2 first, step 1 done, no „Zurück“', async () => {
      await openPage(view({ candidate: { publication: PUBLISHED } }));

      expect(heading2().textContent?.trim()).toBe('Inhalt prüfen');
      expect(screen.getByText('Produkt zuordnen', { exact: false, selector: '.pa-stepper__label' }).textContent).toContain('erledigt');
      expect(screen.queryByRole('button', { name: 'Zurück' })).toBeNull();
    });

    it('is skipped for a candidate linked to a product of the directory, and the request names no product (S8-21b)', async () => {
      const linked = { candidate: { directoryProduct: { id: 'prod-1', name: 'BewerberPro' } } };
      const { fixture, draft } = await openPage(view(linked), { draft: { step: 3, profileId: 'cp-1', confirmed: true } });

      // A first publication, not an update: the title stays „Eintrag veröffentlichen“
      expect(screen.getByRole('heading', { level: 1 }).textContent?.trim()).toBe('Eintrag veröffentlichen');
      expect(screen.getByText('Produkt zuordnen', { exact: false, selector: '.pa-stepper__label' }).textContent).toContain('erledigt');
      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);
      expect(publish).toHaveBeenCalledWith('c-1', { contributorProfileId: 'cp-1', clientRequestId: draft?.clientRequestId });
    });
  });

  describe('step 2 „Inhalt prüfen“ (R-PUB-04)', () => {
    async function openStep2() {
      const rendered = await openPage(view({ candidate: { publication: PUBLISHED } }));
      return rendered;
    }

    it('INV:PRV-02 lists what is and is not published as real lists, the note on notes, and the link to S34b', async () => {
      await openStep2();

      const shownList = screen.getByRole('heading', { level: 3, name: 'Das wird veröffentlicht' }).nextElementSibling as HTMLElement;
      expect(within(shownList).getAllByRole('listitem').map((item) => item.textContent?.trim())).toEqual([
        'Produktname und Anbieter',
        'ob und wie das Produkt geprüft wurde',
        'Ihre Einschätzungen je Kriterium mit Begründung',
        'Katalogversion und Datum',
      ]);
      const hiddenList = screen.getByRole('heading', { level: 3, name: 'Das wird nicht veröffentlicht' }).nextElementSibling as HTMLElement;
      expect(within(hiddenList).getAllByRole('listitem')).toHaveLength(4);
      expect(screen.getByText(/^Bitte prüfen Sie die Begründungen/)).toBeTruthy();
      expect(screen.getByRole('link', { name: 'Einschätzungen und Begründungen bearbeiten' }).getAttribute('href')).toBe(
        '/projekte/p-1/produkte/c-1/einschaetzung',
      );
      await expectNoAxeViolations();
    });

    it('„Einschätzungen und Begründungen bearbeiten“ lets S34b offer the way back', async () => {
      const { fixture } = await openStep2();
      const drafts = TestBed.inject(PublishDraftService);

      await click(screen.getByRole('link', { name: 'Einschätzungen und Begründungen bearbeiten' }), fixture);

      expect(drafts.returning('c-1')).toBe(true);
    });

    it('„Zurück zum Veröffentlichen“ (navigation state) opens step 2 with the choices kept', async () => {
      await openPage(view(), { draft: { step: 1, product: 'prod-2', profileId: 'cp-1' } });

      expect(heading2().textContent?.trim()).toBe('Inhalt prüfen');
      expect(screen.getByText('Produkt zuordnen', { exact: false, selector: '.pa-stepper__label' }).textContent).toContain('erledigt');
    });

    it('the form kept for S34b keeps its request id and its choices', async () => {
      const { fixture, draft } = await openPage(view(), { draft: { step: 3, product: 'prod-2', profileId: 'cp-1', confirmed: true } });

      expect(heading2().textContent?.trim()).toBe('Bestätigen');
      expect(screen.getByRole<HTMLInputElement>('checkbox', { name: /^Ich bestätige/ }).checked).toBe(true);
      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);
      expect(publish).toHaveBeenCalledWith('c-1', {
        contributorProfileId: 'cp-1',
        productIdentity: { softwareProductId: 'prod-2' },
        clientRequestId: draft?.clientRequestId,
      });
    });

    it('a new visit starts a new form', async () => {
      await openPage(view(), { draft: { step: 2, product: 'prod-2' }, state: {} });

      expect(heading2().textContent?.trim()).toBe('Produkt zuordnen');
      expect(screen.getAllByRole('radio').some((option) => (option as HTMLInputElement).checked)).toBe(false);
    });
  });

  describe('steps 3 and 4', () => {
    async function openAt(step: number) {
      return openPage(view(), { draft: { step, product: 'new' } });
    }

    it('INV:PUB-09 step 3 offers the profiles under the step\'s question and notes „Unabhängige Angaben“', async () => {
      await openAt(2);

      expect(screen.getByRole('group', { name: 'Unter welchem Beitragsprofil soll der Eintrag erscheinen?' })).toBeTruthy();
      expect(screen.getByRole('radio', { name: 'Beschaffung Nord · Organisation' })).toBeTruthy();
      expect(screen.getByText('Ihr Eintrag wird als „Unabhängige Angaben“ gekennzeichnet.')).toBeTruthy();
      await expectNoAxeViolations();
    });

    it('step 3 „Weiter“ without a profile shows the error at the chooser and focuses its first option', async () => {
      const { fixture } = await openAt(2);

      await click(screen.getByRole('button', { name: 'Weiter' }), fixture);

      expect(screen.getByText('Bitte wählen Sie eine Option.')).toBeTruthy();
      expect(document.activeElement).toBe(screen.getByRole('radio', { name: 'Beschaffung Nord · Organisation' }));
    });

    it('INV:API-02 step 4 without the confirmation fills the error summary, links it to the checkbox and titles „Fehler:“', async () => {
      const { fixture } = await openAt(3);

      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);

      expect(publish).not.toHaveBeenCalled();
      const summaryLink = screen.getByRole('link', { name: /Bitte bestätigen Sie, dass Ihre Angaben nach bestem Wissen zutreffen\.$/ });
      expect(summaryLink.getAttribute('href')).toBe('#pa-publish-confirm-input');
      const checkbox = screen.getByRole('checkbox', { name: /^Ich bestätige/ });
      expect(checkbox.getAttribute('aria-describedby')).toBe('pa-publish-confirm-error');
      expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 4, step: 'Bestätigen', product: 'BewerberPro' }, error: true });
      await expectNoAxeViolations();
    });

    it('INV:PUB-06 publishes with the form\'s request id and shows the success page in place', async () => {
      const { fixture, draft } = await openPage(view(), { draft: { step: 3, product: 'new', profileId: 'cp-1' } });

      await click(screen.getByRole('checkbox', { name: /^Ich bestätige/ }), fixture);
      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);

      expect(publish).toHaveBeenCalledWith('c-1', {
        contributorProfileId: 'cp-1',
        productIdentity: { createNew: true },
        clientRequestId: draft?.clientRequestId,
      });
      expect(screen.getByRole('heading', { level: 1, name: 'Eintrag veröffentlicht' })).toBeTruthy();
      expect(screen.getByRole('link', { name: 'Eintrag ansehen' }).getAttribute('href')).toBe('/eintraege/e-9');
      expect(changePageInPlace).toHaveBeenCalledWith('pageTitle.publish.success');
      expect(TestBed.inject(PublishDraftService).resume('c-1')).toBeNull();
      await expectNoAxeViolations();
    });

    it('INV:PUB-06 sends the same request id again after a failure: „conflict“ shows the busy notice', async () => {
      const { fixture, draft } = await openPage(view(), { draft: { step: 3, product: 'new', profileId: 'cp-1', confirmed: true } });
      publish.mockRejectedValueOnce(problem(409, 'conflict'));

      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);

      expect(screen.getByText('Eintrag nicht veröffentlicht')).toBeTruthy();
      expect(screen.getByText(/^Der Eintrag wird gerade an anderer Stelle geändert\./)).toBeTruthy();
      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);
      const ids = publish.mock.calls.map(([, body]) => (body as { clientRequestId: string }).clientRequestId);
      expect(ids).toEqual([draft?.clientRequestId, draft?.clientRequestId]);
    });

    it('a „request-conflict“ shows the general text and the next send uses a new request id', async () => {
      const { fixture } = await openPage(view(), { draft: { step: 3, product: 'new', profileId: 'cp-1', confirmed: true } });
      publish.mockRejectedValueOnce(problem(409, 'request-conflict'));

      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);

      expect(screen.getByText(/^Das ist ein Fehler bei uns\./)).toBeTruthy();
      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);
      const ids = publish.mock.calls.map(([, body]) => (body as { clientRequestId: string }).clientRequestId);
      expect(ids[1]).not.toBe(ids[0]);
    });

    it('INV:PUB-15 „profile-mismatch“ returns to step 3 with its notice focused', async () => {
      const { fixture } = await openPage(view(), { draft: { step: 3, product: 'new', profileId: 'cp-1', confirmed: true } });
      publish.mockRejectedValueOnce(problem(409, 'profile-mismatch'));

      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);

      expect(heading2().textContent?.trim()).toBe('Unter welchem Namen?');
      const text = screen.getByText(/^Dieser Eintrag ist unter einem anderen Beitragsprofil veröffentlicht\./);
      expect(document.activeElement?.contains(text)).toBe(true);
    });

    it('INV:API-02 INV:A11Y-01 a field error at „productIdentity“ lands in step 1 with the German text of the choice, never the server\'s sentence (#587)', async () => {
      const { fixture } = await openPage(view(), { draft: { step: 3, product: 'prod-1', profileId: 'cp-1', confirmed: true } });
      // The server's sentence as SPEC §8.19's endpoint answers it (protocol S9-03 §2)
      const english = 'Name a product of the directory or ask for a new one.';
      publish.mockRejectedValueOnce(problem(400, 'validation', { productIdentity: [english] }));

      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);

      expect(heading2().textContent?.trim()).toBe('Produkt zuordnen');
      expect(screen.getByText('Bitte wählen Sie eine Option.')).toBeTruthy();
      expect(document.body.textContent).not.toContain(english);
      expect(document.activeElement).toBe(screen.getByRole('radio', { name: /^BewerberPro Anbieter/ }));
    });

    it('INV:A11Y-01 a field error the user cannot correct (the request id) shows `errors.server.body`, never the server\'s sentence (#587)', async () => {
      const { fixture } = await openPage(view(), { draft: { step: 3, product: 'prod-1', profileId: 'cp-1', confirmed: true } });
      const english = 'The id of the form instance is required.';
      publish.mockRejectedValueOnce(problem(400, 'validation', { clientRequestId: [english] }));

      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);

      expect(screen.getByText(/^Das ist ein Fehler bei uns\./)).toBeTruthy();
      expect(document.body.textContent).not.toContain(english);
    });

    it('INV:SIG-10 a „test-status-unknown“ reads the candidate again and shows the blocked page', async () => {
      const { fixture } = await openPage(view(), { draft: { step: 3, product: 'new', profileId: 'cp-1', confirmed: true } });
      getCandidate.mockResolvedValue({ ...READY, testStatus: 'unknown' });
      publish.mockRejectedValueOnce(problem(422, 'test-status-unknown', { testStatus: ['…'] }));

      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);
      await settle(fixture);

      expect(screen.getByText('Prüfstatus fehlt noch')).toBeTruthy();
      expect(changePageInPlace).toHaveBeenCalledWith('pageTitle.publish');
    });

    it('ticking the box clears the error summary and „Fehler:“ in the title', async () => {
      const { fixture } = await openAt(3);
      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);
      expect(screen.queryByText('1 Angabe muss noch korrigiert werden', { exact: false })).not.toBeNull();

      await click(screen.getByRole('checkbox', { name: /^Ich bestätige/ }), fixture);

      expect(screen.queryByText('1 Angabe muss noch korrigiert werden', { exact: false })).toBeNull();
      expect(screen.queryByText('Bitte bestätigen Sie, dass Ihre Angaben nach bestem Wissen zutreffen.')).toBeNull();
      expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 4, step: 'Bestätigen', product: 'BewerberPro' }, error: false });
    });

    it('a stepper shown again after the blocked page opens at its first step and the title says so', async () => {
      const { fixture } = await openPage(view(), { draft: { step: 3, product: 'new', profileId: 'cp-1', confirmed: true } });
      const projects = TestBed.inject(ProjectsApiService) as unknown as { get: ReturnType<typeof vi.fn> };
      projects.get.mockResolvedValueOnce({ ...TEST_PROJECT, criteriaList: null });
      publish.mockRejectedValueOnce(problem(422, 'no-criteria-list'));
      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);
      await settle(fixture);
      expect(screen.getByText('Kriterienliste fehlt noch', { exact: false })).toBeTruthy();

      dialogOpen.mockReturnValue({ afterClosed: () => of({ kind: 'assigned', list: TEST_PROJECT.criteriaList }) });
      await click(screen.getByRole('button', { name: 'Kriterienliste zuordnen' }), fixture);
      await settle(fixture);

      expect(heading2().textContent?.trim()).toBe('Produkt zuordnen');
      expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 1, step: 'Produkt zuordnen', product: 'BewerberPro' }, error: false });
    });

    it('INV:SEC-10 an unconfirmed address shows the notice of S20 in step 4, focused', async () => {
      const { fixture } = await openPage(view(), { draft: { step: 3, product: 'new', profileId: 'cp-1', confirmed: true } });
      publish.mockRejectedValueOnce(problem(403, 'email-unconfirmed'));

      await click(screen.getByRole('button', { name: 'Eintrag veröffentlichen' }), fixture);

      expect(document.activeElement?.querySelector('pa-confirm-required-notice')).not.toBeNull();
    });
  });
  describe('update mode (S8-15; R-PUB-05, R-PUB-07, PUB-15)', () => {
    const OTHER: CandidatePublication = { ...PUBLISHED, ownProfile: false, contributorProfileId: null };

    it('INV:PUB-15 says „Eintrag aktualisieren“, shows the profile of the first publication without a choice and sends it', async () => {
      // A profile kept in an older form does not count: an update keeps the entry's profile
      const { fixture, draft } = await openPage(view({ candidate: { publication: PUBLISHED } }), { draft: { step: 2, profileId: 'cp-other' } });

      expect(screen.getByRole('heading', { level: 1, name: 'Eintrag aktualisieren' })).toBeTruthy();
      expect(heading2().textContent?.trim()).toBe('Unter welchem Namen?');
      expect(
        screen.getByText(
          'Der Eintrag wird weiter unter dem Beitragsprofil „Beschaffung Nord“ veröffentlicht. Beim Aktualisieren lässt sich das Profil nicht ändern.',
        ),
      ).toBeTruthy();
      expect(screen.getByText('Angezeigt wird nur der Anzeigename des Profils, nicht Ihr Name und nicht Ihre Organisation.')).toBeTruthy();
      expect(screen.getByText('Ihr Eintrag wird als „Unabhängige Angaben“ gekennzeichnet.')).toBeTruthy();
      expect(screen.queryByRole('group', { name: 'Unter welchem Beitragsprofil soll der Eintrag erscheinen?' })).toBeNull();
      expect(screen.queryByRole('radio')).toBeNull();
      expect(screen.queryByRole('button', { name: 'Neues Beitragsprofil anlegen' })).toBeNull();
      await expectNoAxeViolations();

      await click(screen.getByRole('button', { name: 'Weiter' }), fixture);
      expect(heading2().textContent?.trim()).toBe('Bestätigen');
      await click(screen.getByRole('checkbox', { name: /^Ich bestätige/ }), fixture);
      await click(screen.getByRole('button', { name: 'Eintrag aktualisieren' }), fixture);

      expect(publish).toHaveBeenCalledWith('c-1', { contributorProfileId: 'cp-1', clientRequestId: draft?.clientRequestId });
      expect(screen.getByRole('heading', { level: 1, name: 'Eintrag aktualisiert' })).toBeTruthy();
      expect(changePageInPlace).toHaveBeenCalledWith('pageTitle.publish.update.success');
      await expectNoAxeViolations();
    });

    it('INV:PUB-15 shows the refusal for an entry of another user\'s profile instead of a choice; „Weiter“ focuses it and nothing can be sent (R-PUB-07)', async () => {
      // A profile kept in an older form is not sent either
      const { fixture } = await openPage(view({ candidate: { publication: OTHER } }), { draft: { step: 2, profileId: 'cp-1' } });

      const text = screen.getByText(/^Dieser Eintrag ist unter einem anderen Beitragsprofil veröffentlicht\./);
      expect(screen.queryByRole('radio')).toBeNull();
      expect(screen.queryByText(/^Der Eintrag wird weiter unter dem Beitragsprofil/)).toBeNull();

      await click(screen.getByRole('button', { name: 'Weiter' }), fixture);

      expect(heading2().textContent?.trim()).toBe('Unter welchem Namen?');
      expect(document.activeElement?.contains(text)).toBe(true);
      expect(screen.queryByText('Bitte wählen Sie eine Option.')).toBeNull();
      expect(screen.getByText('Bestätigen', { exact: false, selector: '.pa-stepper__label' }).textContent).not.toContain('erledigt');
      expect(publish).not.toHaveBeenCalled();
      await expectNoAxeViolations();
    });

    it('names the step in the title as „Eintrag aktualisieren“ does (UX copy U225)', () => {
      const updating = view({ candidate: { publication: PUBLISHED } });
      expect(publishTitleKey(updating, true)).toBe('pageTitle.publish.update.step');
      expect(publishTitleKey(updating, false)).toBe('pageTitle.publish.update');
      expect(publishTitleKey(view(), true)).toBe('pageTitle.publish.step');
      expect(publishTitleKey(view(), false)).toBe('pageTitle.publish');
      expect(publishTitleKey({ kind: 'notFound' }, false)).toBe('pageTitle.publish');
    });
  });
});
