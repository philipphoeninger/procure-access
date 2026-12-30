// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { signal, WritableSignal } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { render, screen, within } from '@testing-library/angular';
import { Observable, of, Subject } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { SnackbarService } from '@app/core/services/snackbar.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { ConfiguratorApiService } from '@app/features/configurator/services/api/configurator-api.service';
import { OrganizationRole } from '@app/features/organization/models/organization';
import { AccountApiService } from '@app/features/identity/services/api/account-api.service';
import { AuthService } from '@app/features/identity/services/auth.service';
import { ProjectsApiService } from '@app/features/workspace/services/api/projects-api.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { ProjectSummary } from '@app/features/workspace/models/projects';
import { SavedListSummary } from '@app/features/configurator/models/saved-lists';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { AddToProjectData } from '../../dialogs/add-to-project-dialog/add-to-project-dialog';
import { DirectoryProduct, ProductEntries } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { COMPARISON, experienceReport, independentEntry, vendorEntry } from '../../testing/product-page-fixtures';
import { ProductDetailPage } from './product-detail';
import { ProductPageLoad, ProductPageView } from './product-page-load';

const PRODUCT: DirectoryProduct = {
  id: 'p-1',
  name: 'BewerberPro',
  vendor: 'Beispiel Software GmbH',
  websiteUrl: 'https://bewerberpro.example',
  vendorEntryCount: 1,
  independentEntryCount: 2,
  reportCount: 1,
  lastPublishedAt: '2026-09-02T09:00:00+00:00',
};

/** The entries of the frame: one of Kanal 1, two of Kanal 2 — the newer one first —, one report. */
const ENTRIES: ProductEntries = {
  product: { id: 'p-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH' },
  entries: [
    vendorEntry(),
    independentEntry(),
    independentEntry({ id: 'e-3', contributor: { displayName: 'Inklusionsteam Süd', kind: 'institution' }, publishedAt: '2026-03-03T09:00:00+00:00' }),
  ],
  experienceReports: [experienceReport()],
  comparison: null,
};

const page = (entries: ProductEntries = ENTRIES, product: DirectoryProduct = PRODUCT): ProductPageView => ({ kind: 'product', product, entries });

describe('ProductDetailPage (S41)', () => {
  let announce: ReturnType<typeof vi.fn>;
  let setPageTitleState: ReturnType<typeof vi.fn>;
  let entriesCalls: { configurationId: string | null; answer: Subject<ProductEntries> }[];
  let signedIn: WritableSignal<boolean>;
  let activeOrganization: WritableSignal<{ id: string; role?: OrganizationRole } | null>;
  let listLists: ReturnType<typeof vi.fn>;
  let listProjects: ReturnType<typeof vi.fn>;
  let rememberComparison: ReturnType<typeof vi.fn>;
  let forgetComparison: ReturnType<typeof vi.fn>;
  let openDialog: ReturnType<typeof vi.fn>;
  let showError: ReturnType<typeof vi.fn>;

  async function openPage(
    view: ProductPageView,
    session: 'anonymous' | 'noOrganization' | 'organization' = 'anonymous',
    navigationState?: Record<string, unknown>,
    {
      role = 'editor',
      added,
      lists = [{ id: 'list-1', name: 'HR-Software 2027', releaseVersion: '2026.2', createdAt: '', modifiedAt: '', etag: '"1"' }],
      projects = [
        { id: 'pr-1', name: 'Neues Bewerbungsportal', status: 'open', productCount: 1, modifiedAt: '', criteriaListId: 'copy-1' },
        { id: 'pr-2', name: 'Altes Projekt', status: 'archived', productCount: 1, modifiedAt: '', criteriaListId: 'copy-2' },
      ],
    }: { role?: OrganizationRole; added?: unknown; lists?: SavedListSummary[]; projects?: ProjectSummary[] } = {},
  ) {
    openDialog = vi.fn().mockReturnValue({ afterClosed: () => of(added) });
    showError = vi.fn();
    announce = vi.fn().mockResolvedValue(undefined);
    setPageTitleState = vi.fn();
    entriesCalls = [];
    rememberComparison = vi.fn();
    forgetComparison = vi.fn();
    signedIn = signal(session !== 'anonymous');
    activeOrganization = signal(session === 'organization' ? { id: 'org-1', role } : null);
    listLists = vi.fn().mockResolvedValue(lists);
    listProjects = vi.fn().mockResolvedValue(projects);
    const load = new ProductPageLoad();
    load.view = view;
    const rendered = await render(ProductDetailPage, {
      routes: [{ path: 'produkte', children: [] }],
      // The state S51 gives the navigation to this page (owner decision S8-16 6 (a))
      configureTestBed: (testBed) => {
        if (navigationState === undefined) return;
        const router = testBed.inject(Router);
        vi.spyOn(router, 'currentNavigation').mockReturnValue({
          extras: { state: navigationState },
        } as unknown as ReturnType<Router['currentNavigation']>);
      },
      providers: [
        provideTestTranslations(),
        provideServerTimeZone(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: ProductPageLoad, useValue: load },
        { provide: PageTitleStrategy, useValue: { setPageTitleState } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        {
          provide: DirectoryApiService,
          useValue: {
            entries: (_: string, configurationId: string | null): Observable<ProductEntries> => {
              const answer = new Subject<ProductEntries>();
              entriesCalls.push({ configurationId, answer });
              return answer;
            },
          },
        },
        { provide: ConfiguratorApiService, useValue: { list: listLists } },
        { provide: ProjectsApiService, useValue: { list: listProjects } },
        { provide: MatDialog, useValue: { open: openDialog } },
        { provide: AccountApiService, useValue: { get: vi.fn().mockResolvedValue({ email: 'ada@example.test', emailConfirmed: true }) } },
        { provide: AuthService, useValue: { showLogin: vi.fn() } },
        { provide: SnackbarService, useValue: { showError } },
        {
          provide: ProcureAccessStore,
          useValue: {
            signedIn,
            activeOrganization,
            rememberComparison,
            forgetComparison,
            incrementLoadingCount: vi.fn(),
            decrementLoadingCount: vi.fn(),
          },
        },
      ],
    });
    await rendered.fixture.whenStable();
    return rendered;
  }

  const section = (name: string) => screen.getByRole('region', { name });
  const rowHeadings = (region: HTMLElement) =>
    within(region)
      .queryAllByRole('heading', { level: 3 })
      .filter((heading) => heading.classList.contains('pa-entry-row__heading'))
      .map((heading) => heading.querySelector('.pa-entry-row__by')?.textContent?.split(' · ')[0]);

  async function chooseOption(fixture: { whenStable(): Promise<unknown> }, combobox: string, option: string) {
    screen.getByRole('combobox', { name: combobox }).click();
    await fixture.whenStable();
    screen.getByRole('option', { name: option }).click();
    await fixture.whenStable();
  }

  it('INV:A11Y-01 shows path, name, vendor with website, the entry counts, the copy button and the notice that there is no verdict', async () => {
    const { container } = await openPage(page());

    const path = screen.getByRole('navigation', { name: 'Sie sind hier' });
    expect(within(path).getByRole('link', { name: 'Produkte' }).getAttribute('href')).toBe('/produkte');
    expect(within(path).getByText('BewerberPro').getAttribute('aria-current')).toBe('page');
    expect(screen.getByRole('heading', { level: 1, name: 'BewerberPro' })).toBeTruthy();
    expect(screen.getByText('Anbieter: Beispiel Software GmbH')).toBeTruthy();
    expect(screen.getByRole('link', { name: 'Webseite des Anbieters' }).getAttribute('href')).toBe('https://bewerberpro.example');
    expect(screen.getByRole('link', { name: 'Webseite des Anbieters' }).getAttribute('target')).toBeNull();
    expect(container.querySelector('.pa-product__counts')?.textContent?.trim()).toBe(
      '1 Eintrag der Anbieterseite, 2 unabhängige Einträge, 1 Erfahrungsbericht',
    );
    expect(screen.getByRole('button', { name: 'Link zur Produktseite kopieren' })).toBeTruthy();
    expect(screen.getByRole('note').textContent).toContain('Ein Gesamturteil gibt es bewusst nicht');
    expect(setPageTitleState).toHaveBeenCalledWith({ params: { product: 'BewerberPro' } });
    expect(container.textContent).not.toMatch(/%|Gesamtwert|Punkte|Sterne/);
    await expectNoAxeViolations();
  });

  it('shows the two channels in their own H2 sections, never mixed, Kanal 1 first (R-ENT-01, PRD §7)', async () => {
    await openPage(page());

    expect(screen.getAllByRole('heading', { level: 2 }).map((heading) => heading.textContent?.trim())).toEqual([
      'Angaben der Anbieterseite',
      'Unabhängige Angaben',
    ]);
    expect(rowHeadings(section('Angaben der Anbieterseite'))).toEqual(['Prüfhaus Nord']);
    expect(rowHeadings(section('Unabhängige Angaben'))).toEqual(['Team Vergabe Nord', 'Inklusionsteam Süd']);
  });

  it('keeps the H2 of an empty section with its empty text (R-ENT-01)', async () => {
    await openPage(page({ ...ENTRIES, entries: [independentEntry()], experienceReports: [] }));

    const vendor = section('Angaben der Anbieterseite');
    expect(within(vendor).getByText('Die Anbieterseite hat zu diesem Produkt noch keine Angaben veröffentlicht.')).toBeTruthy();
    expect(within(vendor).queryByRole('list')).toBeNull();
    expect(section('Unabhängige Angaben').textContent).not.toContain('noch keine unabhängigen Angaben');
  });

  it('shows the empty text of the independent section only without entries and without reports', async () => {
    await openPage(page({ ...ENTRIES, entries: [vendorEntry()], experienceReports: [] }));

    expect(within(section('Unabhängige Angaben')).getByText(/Zu diesem Produkt gibt es noch keine unabhängigen Angaben\./)).toBeTruthy();
  });

  it('links „Erfahrungsbericht schreiben“ to S51 last in „Unabhängige Angaben“, also signed out (R-CTR-02, owner decision S8-16 1 (a))', async () => {
    await openPage(page({ ...ENTRIES, entries: [vendorEntry()], experienceReports: [] }));

    const independent = section('Unabhängige Angaben');
    const links = within(independent).getAllByRole('link');
    expect(links.at(-1)?.textContent?.trim()).toBe('Erfahrungsbericht schreiben');
    expect(links.at(-1)?.getAttribute('href')).toBe('/produkte/p-1/erfahrungsbericht');
    expect(screen.queryByText(/^Vielen Dank für Ihren Bericht\./)).toBeNull();
  });

  it('shows the thanks of S51 below the H1 when S51 opened the page after a published report (owner decision S8-16 6 (a))', async () => {
    await openPage(page(), 'noOrganization', { reportPublished: true });

    const thanks = screen.getByText('Vielen Dank für Ihren Bericht. Er ist jetzt beim Produkt BewerberPro sichtbar.');
    const heading = screen.getByRole('heading', { level: 1 });
    expect(heading.compareDocumentPosition(thanks) & Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy();
    await expectNoAxeViolations();
  });

  it('INV:SIG-12 INV:SIG-14 shows experience reports only under „Erfahrungsberichte“, as report cards, never as rows', async () => {
    const { container } = await openPage(page({ ...ENTRIES, entries: [vendorEntry()] }));

    const independent = section('Unabhängige Angaben');
    expect(within(independent).getByRole('heading', { level: 3, name: 'Erfahrungsberichte' })).toBeTruthy();
    expect(within(independent).getByText(/Die Berichte werden nicht zusammengefasst\./)).toBeTruthy();
    expect(within(independent).getByRole('article', { name: 'Unabhängige Angaben' })).toBeTruthy();
    expect(within(independent).queryByText('Zu diesem Produkt gibt es noch keine unabhängigen Angaben.', { exact: false })).toBeNull();
    expect(container.querySelectorAll('pa-entry-row')).toHaveLength(1);
    expect(container.querySelectorAll('pa-report-card')).toHaveLength(1);
  });

  it('INV:SIG-09 INV:SIG-11 opens the card of a row right after it, with K4 and the two signal regions', async () => {
    const { fixture } = await openPage(page());
    const vendor = section('Angaben der Anbieterseite');
    const toggle = within(vendor).getByRole('button', { name: 'Details anzeigen' });
    const card = document.getElementById(toggle.getAttribute('aria-controls') ?? '') as HTMLElement;

    expect(card.tagName).toBe('ARTICLE');
    expect(card.closest('[hidden]')).not.toBeNull();

    toggle.click();
    await fixture.whenStable();

    expect(toggle.getAttribute('aria-expanded')).toBe('true');
    expect(card.closest('[hidden]')).toBeNull();
    expect(card.closest('li')).toBe(toggle.closest('li'));
    expect(within(card).getByText('Auf Barrierefreiheit geprüft', { exact: false })).toBeTruthy();
    expect(within(card).getByRole('region', { name: 'Welche Nachweise gibt es?' })).toBeTruthy();
    expect(within(card).getByRole('region', { name: 'Eingeschätzte Kriterien' })).toBeTruthy();
    await expectNoAxeViolations();
  });

  it('sorts by „Zuletzt veröffentlicht“ or by name only, inside each section, and announces the order (R-ENT-05)', async () => {
    const { fixture } = await openPage(page());

    expect(screen.getByRole('combobox', { name: 'Sortieren nach' }).textContent).toContain('Zuletzt veröffentlicht');
    screen.getByRole('combobox', { name: 'Sortieren nach' }).click();
    await fixture.whenStable();
    expect(screen.getAllByRole('option').map((option) => option.textContent?.trim())).toEqual(['Zuletzt veröffentlicht', 'Name']);
    screen.getByRole('option', { name: 'Name' }).click();
    await fixture.whenStable();

    expect(rowHeadings(section('Unabhängige Angaben'))).toEqual(['Inklusionsteam Süd', 'Team Vergabe Nord']);
    expect(rowHeadings(section('Angaben der Anbieterseite'))).toEqual(['Prüfhaus Nord']);
    expect(announce).toHaveBeenLastCalledWith('directory.sort.updated', { sort: 'Name' });
  });

  it('INV:DIR-03 keeps a stale entry in its place in both orders: staleness is a note, never an order', async () => {
    const stale = { isStale: true, ageInMonths: 20 };
    const entries = { ...ENTRIES, entries: [ENTRIES.entries[0], independentEntry(stale), ENTRIES.entries[2]] };
    const { fixture } = await openPage(page(entries));

    // „Zuletzt veröffentlicht“: by the date alone, the stale entry first as without the note
    expect(rowHeadings(section('Unabhängige Angaben'))).toEqual(['Team Vergabe Nord', 'Inklusionsteam Süd']);
    await chooseOption(fixture, 'Sortieren nach', 'Name');
    await fixture.whenStable();

    expect(rowHeadings(section('Unabhängige Angaben'))).toEqual(['Inklusionsteam Süd', 'Team Vergabe Nord']);
  });

  it('asks an anonymous user to sign in to compare, and offers no compare select (R-ENT-04)', async () => {
    await openPage(page());

    expect(screen.getByText('Melden Sie sich an, um die Einträge mit Ihrer eigenen Kriterienliste abzugleichen.')).toBeTruthy();
    expect(screen.queryByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' })).toBeNull();
  });

  it('shows neither the compare select nor the hint to a user without organisation (R-ENT-04)', async () => {
    await openPage(page(), 'noOrganization');

    expect(screen.queryByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' })).toBeNull();
    expect(screen.queryByText(/Melden Sie sich an/)).toBeNull();
    expect(listLists).not.toHaveBeenCalled();
  });

  it('offers „Keine“, the organisation’s lists and the copies of its running projects (R-ENT-04)', async () => {
    const { fixture } = await openPage(page(), 'organization');

    expect(listLists).toHaveBeenCalledWith('org-1');
    expect(listProjects).toHaveBeenCalledWith('org-1');
    expect(screen.getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' }).textContent).toContain('Keine');
    screen.getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' }).click();
    await fixture.whenStable();
    expect(screen.getAllByRole('option').map((option) => option.textContent?.trim())).toEqual([
      'Keine – Angaben so anzeigen, wie sie veröffentlicht wurden',
      'HR-Software 2027',
      'Kriterienliste des Projekts „Neues Bewerbungsportal“',
    ]);
  });

  it('tells two saved lists of one name apart by their last change, and compares with the chosen one (O-S8-6, #482)', async () => {
    const list = (id: string, modifiedAt: string): SavedListSummary => ({ id, name: 'HR-Software 2027', releaseVersion: '2026.2', createdAt: '', modifiedAt, etag: '"1"' });
    const lists = [list('list-1', '2026-11-12T08:00:00Z'), list('list-2', '2026-11-20T08:00:00Z')];
    const { fixture } = await openPage(page(), 'organization', undefined, { lists });

    screen.getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' }).click();
    await fixture.whenStable();
    expect(screen.getAllByRole('option').map((option) => option.textContent?.trim())).toEqual([
      'Keine – Angaben so anzeigen, wie sie veröffentlicht wurden',
      'HR-Software 2027 (geändert am 12.11.2026)',
      'HR-Software 2027 (geändert am 20.11.2026)',
      'Kriterienliste des Projekts „Neues Bewerbungsportal“',
    ]);
    screen.getByRole('option', { name: 'HR-Software 2027 (geändert am 20.11.2026)' }).click();
    await fixture.whenStable();

    expect(entriesCalls.at(-1)?.configurationId).toBe('list-2');
  });

  it('tells the copies of two running projects of one name apart by their last change, the time on the same day (#579, U270)', async () => {
    const project = (id: string, name: string, modifiedAt: string, status: ProjectSummary['status'] = 'open'): ProjectSummary => ({
      id,
      name,
      status,
      productCount: 1,
      modifiedAt,
      criteriaListId: `copy-${id}`,
    });
    const projects = [
      project('a', 'Intranet', '2026-11-12T08:00:00Z'),
      project('b', 'Intranet', '2026-11-20T08:00:00Z'),
      project('c', 'Intranet', '2026-11-20T13:05:00Z'),
      // Not offered, so it makes no collision: archived
      project('d', 'Portal', '2026-11-01T08:00:00Z', 'archived'),
      project('e', 'Portal', '2026-11-02T08:00:00Z'),
    ];
    const { fixture } = await openPage(page(), 'organization', undefined, { projects });

    screen.getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' }).click();
    await fixture.whenStable();
    const options = screen.getAllByRole('option').map((option) => option.textContent?.trim());
    // Day and time in Berlin, the server's 🔧 App:TimeZone; each option has its own accessible name
    expect(options).toEqual([
      'Keine – Angaben so anzeigen, wie sie veröffentlicht wurden',
      'HR-Software 2027',
      'Kriterienliste des Projekts „Intranet“ (geändert am 12.11.2026)',
      'Kriterienliste des Projekts „Intranet“ (geändert am 20.11.2026, 09:00 Uhr)',
      'Kriterienliste des Projekts „Intranet“ (geändert am 20.11.2026, 14:05 Uhr)',
      'Kriterienliste des Projekts „Portal“',
    ]);
    expect(new Set(options).size).toBe(options.length);
    screen.getByRole('option', { name: 'Kriterienliste des Projekts „Intranet“ (geändert am 20.11.2026, 14:05 Uhr)' }).click();
    await fixture.whenStable();

    expect(entriesCalls.at(-1)?.configurationId).toBe('copy-c');
  });

  it('compares with the chosen list when its answer arrives after the page was created, keeps the focus and announces it (#82 Z3/R5)', async () => {
    const { fixture } = await openPage(page(), 'organization');

    await chooseOption(fixture, 'Mit welcher Kriterienliste vergleichen?', 'HR-Software 2027');
    expect(entriesCalls.map((call) => call.configurationId)).toEqual(['list-1']);
    // Until the answer arrives the public entries stay
    expect(screen.getAllByText('Eingeschätzte Kriterien').length).toBeGreaterThan(0);

    entriesCalls[0].answer.next({ ...ENTRIES, comparison: { ...COMPARISON, configurationId: 'list-1' } });
    entriesCalls[0].answer.complete();
    await fixture.whenStable();

    expect(screen.getAllByText('Abgleich mit „HR-Software 2027“').length).toBe(3);
    expect(announce).toHaveBeenLastCalledWith('directory.product.compare.updated', { name: 'HR-Software 2027' });
    expect(document.activeElement).toBe(screen.getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' }));
  });

  it('cancels a comparison still running when another list is chosen, and announces „Abgleich ausgeschaltet.“ for „Keine“', async () => {
    const { fixture } = await openPage(page(), 'organization');

    await chooseOption(fixture, 'Mit welcher Kriterienliste vergleichen?', 'HR-Software 2027');
    await chooseOption(fixture, 'Mit welcher Kriterienliste vergleichen?', 'Keine – Angaben so anzeigen, wie sie veröffentlicht wurden');

    expect(entriesCalls.map((call) => call.configurationId)).toEqual(['list-1', null]);
    expect(entriesCalls[0].answer.observed).toBe(false);
    entriesCalls[1].answer.next(ENTRIES);
    await fixture.whenStable();
    expect(announce).toHaveBeenLastCalledWith('directory.product.compare.off');
  });

  it('keeps the previous choice and entries when the comparison fails', async () => {
    const { fixture } = await openPage(page(), 'organization');

    await chooseOption(fixture, 'Mit welcher Kriterienliste vergleichen?', 'HR-Software 2027');
    entriesCalls[0].answer.error(new Error('offline'));
    await fixture.whenStable();

    expect(screen.getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' }).textContent).toContain('Keine');
    expect(screen.queryByText('Abgleich mit „HR-Software 2027“')).toBeNull();
    expect(announce).not.toHaveBeenCalledWith('directory.product.compare.updated', expect.anything());
  });

  it('INV:TEN-01 turns the comparison off and offers only the other organisation’s lists when the header switches to it (R-SHL-03)', async () => {
    const { fixture } = await openPage(page(), 'organization');
    await chooseOption(fixture, 'Mit welcher Kriterienliste vergleichen?', 'HR-Software 2027');
    entriesCalls[0].answer.next({ ...ENTRIES, comparison: { ...COMPARISON, configurationId: 'list-1' } });
    await fixture.whenStable();

    // What the API answers for organisation B: one list, no project
    listLists.mockResolvedValue([{ id: 'list-b', name: 'Liste von B', releaseVersion: '2026.2', createdAt: '', modifiedAt: '', etag: '"1"' }]);
    listProjects.mockResolvedValue([]);
    activeOrganization.set({ id: 'org-2' });
    await fixture.whenStable();

    expect(entriesCalls.at(-1)?.configurationId).toBeNull();
    expect(listLists).toHaveBeenLastCalledWith('org-2');
    expect(listProjects).toHaveBeenLastCalledWith('org-2');
    screen.getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' }).click();
    await fixture.whenStable();
    expect(screen.getAllByRole('option').map((option) => option.textContent?.trim())).toEqual([
      'Keine – Angaben so anzeigen, wie sie veröffentlicht wurden',
      'Liste von B',
    ]);
  });

  it('remembers the compared list with its organisation for S42, and forgets it with „Keine“ (S7-29 D1 (a))', async () => {
    const { fixture } = await openPage(page(), 'organization');

    await chooseOption(fixture, 'Mit welcher Kriterienliste vergleichen?', 'HR-Software 2027');
    expect(rememberComparison).not.toHaveBeenCalled(); // only once the comparison arrives
    entriesCalls[0].answer.next({ ...ENTRIES, comparison: { ...COMPARISON, configurationId: 'list-1' } });
    await fixture.whenStable();
    expect(rememberComparison).toHaveBeenLastCalledWith({ organizationId: 'org-1', configurationId: 'list-1' });

    await chooseOption(fixture, 'Mit welcher Kriterienliste vergleichen?', 'Keine – Angaben so anzeigen, wie sie veröffentlicht wurden');
    entriesCalls[1].answer.next(ENTRIES);
    await fixture.whenStable();
    expect(rememberComparison).toHaveBeenLastCalledWith(null);
  });

  it('opens with the comparison the resolver read for the remembered list and keeps it (S7-29 D1 (a))', async () => {
    const { fixture } = await openPage(page({ ...ENTRIES, comparison: { ...COMPARISON, configurationId: 'list-1' } }), 'organization');
    await fixture.whenStable();

    expect(screen.getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' }).textContent).toContain('HR-Software 2027');
    expect(entriesCalls).toHaveLength(0);
    expect(screen.getAllByText('Abgleich mit „HR-Software 2027“').length).toBe(3);

    activeOrganization.set({ id: 'org-2' });
    await fixture.whenStable();
    expect(forgetComparison).toHaveBeenCalled();
    expect(entriesCalls.at(-1)?.configurationId).toBeNull();
  });

  it('links each card to its entry on S42 (R-ENT-09, U200)', async () => {
    const { fixture } = await openPage(page());
    within(section('Angaben der Anbieterseite')).getByRole('button', { name: 'Details anzeigen' }).click();
    await fixture.whenStable();

    const card = screen.getByRole('article', { name: 'Angaben der Anbieterseite' });
    expect(within(card).getByRole('link', { name: 'Eintrag ansehen' }).getAttribute('href')).toBe('/eintraege/e-1');
    expect(within(card).getByRole('link', { name: 'Einschätzung je Kriterium anzeigen' }).getAttribute('href')).toBe(
      '/eintraege/e-1#einschaetzung-je-kriterium',
    );
  });

  it('copies the public address of the product and announces it (R-ENT-10)', async () => {
    const writeText = vi.fn().mockResolvedValue(undefined);
    Object.defineProperty(navigator, 'clipboard', { value: { writeText }, configurable: true });
    const { fixture } = await openPage(page());

    screen.getByRole('button', { name: 'Link zur Produktseite kopieren' }).click();
    await fixture.whenStable();

    expect(writeText).toHaveBeenCalledWith(`${location.origin}/produkte/p-1`);
    expect(announce).toHaveBeenLastCalledWith('directory.product.linkCopied');
  });

  it('shows the address to copy by hand when the browser refuses the clipboard', async () => {
    Object.defineProperty(navigator, 'clipboard', { value: { writeText: vi.fn().mockRejectedValue(new Error('denied')) }, configurable: true });
    const { fixture } = await openPage(page());

    screen.getByRole('button', { name: 'Link zur Produktseite kopieren' }).click();
    await fixture.whenStable();

    expect(screen.getByText('Der Link konnte nicht kopiert werden. Bitte markieren und kopieren Sie ihn selbst.')).toBeTruthy();
    expect(screen.getByText(`${location.origin}/produkte/p-1`)).toBeTruthy();
    await expectNoAxeViolations();
  });

  it('shows „Seite nicht gefunden“ in place for a product without a page', async () => {
    await openPage({ kind: 'notFound' });

    expect(screen.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeTruthy();
    expect(setPageTitleState).not.toHaveBeenCalled();
  });
  describe('„Zu einem Projekt hinzufügen“ (R-ENT-11, S8-21b)', () => {
    const addButton = () => screen.queryByRole('button', { name: 'Zu einem Projekt hinzufügen' });

    it.each(['owner', 'editor'] as const)('is offered to an %s of the active organisation, after the copy button', async (role) => {
      await openPage(page(), 'organization', undefined, { role });

      const buttons = screen.getAllByRole('button').map((button) => button.textContent?.trim());
      expect(buttons.indexOf('Zu einem Projekt hinzufügen')).toBe(buttons.indexOf('Link zur Produktseite kopieren') + 1);
    });

    it('is not offered to a Reader, without an organisation or signed out', async () => {
      await openPage(page(), 'organization', undefined, { role: 'reader' });
      expect(addButton()).toBeNull();
    });

    it.each(['anonymous', 'noOrganization'] as const)('is not offered %s', async (session) => {
      await openPage(page(), session);
      expect(addButton()).toBeNull();
    });

    it('INV:TEN-01 reads the projects of the active organisation and offers the running ones in the chooser', async () => {
      const { fixture } = await openPage(page(), 'organization');
      listProjects.mockClear();

      addButton()!.click();
      await fixture.whenStable();

      expect(listProjects).toHaveBeenCalledWith('org-1');
      const { data } = (openDialog.mock.calls[0] as [unknown, { data: AddToProjectData }])[1];
      expect(data.product).toEqual({ id: PRODUCT.id, name: PRODUCT.name });
      expect(data.projects.map((project) => project.id)).toEqual(['pr-1']);
    });

    it('announces the product and the project after adding', async () => {
      const { fixture } = await openPage(page(), 'organization', undefined, {
        added: { project: { id: 'pr-1', name: 'Neues Bewerbungsportal' } },
      });

      addButton()!.click();
      await fixture.whenStable();

      expect(announce).toHaveBeenCalledWith('directory.product.addToProject.done', { product: PRODUCT.name, project: 'Neues Bewerbungsportal' });
    });

    it('shows the general notice and opens no dialog when the projects cannot be read', async () => {
      const { fixture } = await openPage(page(), 'organization');
      listProjects.mockRejectedValueOnce(new Error('offline'));

      addButton()!.click();
      await fixture.whenStable();

      expect(showError).toHaveBeenCalled();
      expect(openDialog).not.toHaveBeenCalled();
    });
  });

  it('offers „Eintrag melden“ on every experience-report card and nowhere else, also signed out (R-MOD-01)', async () => {
    const reports = [experienceReport(), experienceReport({ id: 'r-2', contributor: { displayName: 'Lesewelt', kind: 'institution' } })];
    const { fixture, container } = await openPage(page({ ...ENTRIES, experienceReports: reports }));
    for (const toggle of screen.getAllByRole('button', { name: 'Details anzeigen' })) toggle.click();
    await fixture.whenStable();

    const buttons = screen.getAllByRole('button', { name: 'Eintrag melden' });
    expect(buttons.map((button) => button.closest('pa-report-card') !== null)).toEqual([true, true]);
    expect(container.querySelectorAll('pa-entry-card pa-report-action, pa-entry-row pa-report-action')).toHaveLength(0);
    // The publisher line tells the buttons apart
    const lines = buttons.map((button) => document.getElementById(button.getAttribute('aria-describedby') ?? '')?.textContent ?? '');
    expect(lines.some((line) => line.includes('Lesewelt'))).toBe(true);
    expect(new Set(lines).size).toBe(2);
    await expectNoAxeViolations();
  });

  it('opens S90 for the report of the card (R-MOD-02)', async () => {
    const { fixture } = await openPage(page(), 'noOrganization');

    screen.getByRole('button', { name: 'Eintrag melden' }).click();
    await fixture.whenStable();

    const { id, version, publishedAt, contributor } = experienceReport();
    expect(openDialog.mock.calls[0]?.[1]).toMatchObject({
      data: { kind: 'entry', id, version, publishedAt, displayName: contributor.displayName, product: 'BewerberPro' },
    });
  });
});
