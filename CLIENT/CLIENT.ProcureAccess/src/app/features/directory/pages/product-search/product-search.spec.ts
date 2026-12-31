// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { fireEvent } from '@testing-library/dom';
import { screen, within } from '@testing-library/angular';
import { signalStore, withProps } from '@ngrx/signals';
import { Observable, of, Subject, throwError } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { CatalogSelection } from '@app/features/configurator/models/configurator-draft';
import { FilterOptionsResponse } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { withLoading } from '@app/shared/state/with-loading';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideAppSettings } from '@app/testing/provide-app-settings';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';
import { provideLayout } from '@app/testing/shell-test-doubles';

import { DirectoryProductSummary, DirectoryQuery, DirectorySearchResponse, EMPTY_DIRECTORY_QUERY } from '../../models/directory';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { withDirectory } from '../../state/with-directory';
import { ProductSearch } from './product-search';

/** Whether the tab is signed in: S40 then reads past the browser cache (TD-117). */
const signedIn = signal(false);
const DirectoryTestStore = signalStore(withLoading(), withDirectory(), withProps(() => ({ signedIn })));

/** The catalog of the tests: „Schulverwaltung“ excludes mobile apps, websites exclude the App-Test. */
function optionsFor(selection: CatalogSelection): FilterOptionsResponse {
  const school = selection.useCase === 'school';
  const web = selection.appTypeIds.includes('web');
  return {
    release: 'T.1',
    layers: {
      useCases: [
        { id: 'hr', name: 'HR-Anwendung', hint: null, excludedBy: [] },
        { id: 'school', name: 'Schulverwaltung', hint: null, excludedBy: [] },
      ],
      appTypes: [
        { id: 'web', name: 'Website oder Webanwendung', hint: null, excludedBy: [] },
        {
          id: 'mobile',
          name: 'Mobile Anwendung',
          hint: null,
          excludedBy: school ? [{ layer: 'useCase', id: 'school', name: 'Schulverwaltung' }] : [],
        },
      ],
      productParts: [],
      testTypes: [
        { id: 'softwareTest', name: 'BIT inklusiv Software-Test', url: 'https://example.org', excludedBy: [] },
        {
          id: 'appTest',
          name: 'BIT inklusiv App-Test',
          url: 'https://example.org',
          excludedBy: web ? [{ layer: 'appType', id: 'web', name: 'Website oder Webanwendung' }] : [],
        },
      ],
    },
  };
}

const product = (n: number, useCase: boolean): DirectoryProductSummary => ({
  id: `p-${n}`,
  name: `Produkt ${String(n).padStart(2, '0')}`,
  vendor: 'Beispiel GmbH',
  appTypes: [{ id: 'web', name: 'Website oder Webanwendung' }],
  vendorEntryCount: 1,
  independentEntryCount: 0,
  reportCount: 0,
  lastPublishedAt: '2026-09-02T09:00:00+00:00',
  useCaseEntryCount: useCase ? 1 : null,
});

/** 25 products, as the seeded directory has (S7-24); the empty search term finds nothing. */
function answerFor(query: DirectoryQuery, total = 25): DirectorySearchResponse {
  const found = query.q === 'Quarkwerk' ? 0 : total;
  const first = (query.page - 1) * 20;
  const count = Math.max(0, Math.min(20, found - first));
  return {
    total: found,
    page: query.page,
    pageSize: 20,
    items: Array.from({ length: count }, (_, i) => product(first + i + 1, query.useCase !== undefined)),
  };
}

describe('ProductSearch (S40, R-DIR-01 – R-DIR-07)', () => {
  let harness: RouterTestingHarness;
  let search: ReturnType<typeof vi.fn<(query: DirectoryQuery, fresh?: boolean) => Observable<DirectorySearchResponse>>>;
  let getFilterOptions: ReturnType<typeof vi.fn<(selection: CatalogSelection) => Promise<FilterOptionsResponse>>>;
  let announce: ReturnType<typeof vi.fn<A11yAnnouncerService['announce']>>;

  async function openPage(url = '/produkte', { wide = true, total = 25, noRelease = false, signedInTab = false, adviceUrl = null as string | null } = {}) {
    search = vi.fn((query: DirectoryQuery) => of(answerFor(query, total)));
    signedIn.set(signedInTab);
    getFilterOptions = vi.fn((selection: CatalogSelection) => Promise.resolve(optionsFor(selection)));
    if (noRelease) getFilterOptions.mockRejectedValue(new HttpErrorResponse({ status: 404 }));
    announce = vi.fn().mockResolvedValue(undefined);
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: 'produkte', component: ProductSearch }]),
        provideTestTranslations(),
        provideServerTimeZone(),
        provideAppSettings({ adviceUrl }),
        provideLayout(wide),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: ProcureAccessStore, useClass: DirectoryTestStore },
        { provide: DirectoryApiService, useValue: { search: (query: DirectoryQuery, fresh?: boolean) => search(query, fresh) } },
        { provide: CatalogApiService, useValue: { getFilterOptions: (selection: CatalogSelection) => getFilterOptions(selection) } },
        { provide: A11yAnnouncerService, useValue: { announce } },
      ],
    });
    harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(url);
    await settle();
  }

  async function settle() {
    for (let i = 0; i < 4; i++) {
      await harness.fixture.whenStable();
      await new Promise((resolve) => setTimeout(resolve));
    }
    await harness.fixture.whenStable();
  }

  const url = () => TestBed.inject(Router).url;
  const lastQuery = () => search.mock.calls.at(-1)![0];
  const cards = () => screen.queryAllByRole('heading', { level: 2 }).map((heading) => heading.textContent.trim());

  async function chooseInSelect(label: string, option: string) {
    screen.getByRole('combobox', { name: label }).click();
    await settle();
    (await screen.findByRole('option', { name: new RegExp(`^${option}`) })).click();
    await settle();
  }

  async function closeSelect() {
    fireEvent.keyDown(screen.getByRole('listbox'), { key: 'Escape' });
    await settle();
  }

  it('reads past the browser cache while signed in, so an hour-old anonymous answer cannot show (TD-117)', async () => {
    await openPage('/produkte', { signedInTab: true });

    expect(search).toHaveBeenCalledWith(EMPTY_DIRECTORY_QUERY, true);
  });

  it('lists the first 20 of 25 products with the count, the order notice and the paginator, and announces the count', async () => {
    await openPage();

    expect(screen.getByRole('heading', { level: 1, name: 'Produktverzeichnis' })).toBeTruthy();
    expect(screen.getByText(/ProcureAccess selbst bewertet keine Produkte/)).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Produkt oder Anbieter suchen' })).toBeTruthy();
    expect(search).toHaveBeenCalledWith(EMPTY_DIRECTORY_QUERY, false);
    expect(screen.getByText('25 Produkte gefunden.')).toBeTruthy();
    expect(screen.getByText(/Die Reihenfolge richtet sich nur nach Name/)).toBeTruthy();
    expect(screen.queryByText(/Gezeigt werden Produkte mit mindestens einem Eintrag/)).toBeNull();
    expect(cards()).toHaveLength(20);
    expect(screen.getByRole('button', { name: 'Nächste Seite' })).toBeTruthy();
    expect(screen.getByText('1 – 20 von 25')).toBeTruthy();
    expect(announce).toHaveBeenCalledWith('directory.results', { count: 25 }, { throttleMs: 1000, throttleKey: 'directory.results' });
    await expectNoAxeViolations();
  });

  it('offers the filters in layer order, both origins checked, and no „Mit Konformitätsbericht“ (R-DIR-02, O-33)', async () => {
    await openPage();

    const fields = screen.getAllByRole('combobox').map((field) => field.getAttribute('aria-label') ?? field.closest('mat-form-field')?.querySelector('mat-label')?.textContent.trim());
    expect(fields.slice(0, 3)).toEqual(['Verwendungszweck', 'Anwendungstyp', 'Prüfverfahren']);
    const origin = screen.getByRole('group', { name: 'Herkunft der Angaben' });
    expect(within(origin).getByRole<HTMLInputElement>('checkbox', { name: 'Angaben der Anbieterseite' }).checked).toBe(true);
    expect(within(origin).getByRole<HTMLInputElement>('checkbox', { name: 'Unabhängige Angaben' }).checked).toBe(true);
    expect(screen.queryByRole('checkbox', { name: 'Mit Konformitätsbericht' })).toBeNull();
    expect(screen.getAllByText('Mehrfachauswahl möglich')).toHaveLength(2);
  });

  it('restores every part of the search from the URL, so a reload shows the same results (R-DIR-03)', async () => {
    await openPage('/produkte?q=office&useCase=hr&appTypeIds=web&testKinds=own&channel=independent&sort=recent&page=2');

    expect(lastQuery()).toEqual({
      q: 'office',
      useCase: 'hr',
      appTypeIds: ['web'],
      testTypeIds: [],
      testKinds: ['own'],
      channel: 'independent',
      sort: 'recent',
      page: 2,
    });
    expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Produkt oder Anbieter suchen' }).value).toBe('office');
    expect(screen.getByRole<HTMLInputElement>('combobox', { name: 'Verwendungszweck' }).value).toBe('HR-Anwendung');
    expect(screen.getByRole('combobox', { name: 'Anwendungstyp' }).textContent).toContain('Website oder Webanwendung');
    expect(screen.getByRole('combobox', { name: 'Prüfverfahren' }).textContent).toContain('Eigene Prüfung ohne festes Verfahren');
    expect(screen.getByRole<HTMLInputElement>('checkbox', { name: 'Angaben der Anbieterseite' }).checked).toBe(false);
    expect(screen.getByRole<HTMLInputElement>('checkbox', { name: 'Unabhängige Angaben' }).checked).toBe(true);
    expect(screen.getByRole('combobox', { name: 'Sortieren nach' }).textContent).toContain('Zuletzt veröffentlicht');
    expect(screen.getByText('21 – 25 von 25')).toBeTruthy();
    expect(cards()).toEqual(['Produkt 21', 'Produkt 22', 'Produkt 23', 'Produkt 24', 'Produkt 25']);
  });

  it('with a use case puts its note before the order note in one notice and shows each product’s use-case line (S40-V, DIR-01)', async () => {
    await openPage('/produkte?useCase=hr');

    const notices = document.querySelectorAll('pa-notice');
    expect(notices).toHaveLength(1);
    const paragraphs = Array.from(notices[0].querySelectorAll('p'), (p) => p.textContent.trim());
    expect(paragraphs).toEqual([
      expect.stringContaining('Gezeigt werden Produkte mit mindestens einem Eintrag für den Verwendungszweck „HR-Anwendung“.'),
      expect.stringContaining('Die Reihenfolge richtet sich nur nach Name'),
    ]);
    expect(screen.getAllByText('1 Eintrag für „HR-Anwendung“')).toHaveLength(20);
    await expectNoAxeViolations();
  });

  it('sends the search text 300 ms after the last keystroke, once, in place of the current history entry (R-DIR-01)', async () => {
    await openPage();
    const field = screen.getByRole<HTMLInputElement>('textbox', { name: 'Produkt oder Anbieter suchen' });
    const searches = search.mock.calls.length;
    const pause = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

    field.value = 'off';
    fireEvent.input(field);
    await pause(200);
    field.value = 'office';
    fireEvent.input(field);
    await pause(250);
    expect(search.mock.calls.length).toBe(searches);

    await vi.waitFor(() => expect(search.mock.calls.length).toBe(searches + 1));
    await settle();
    expect(lastQuery().q).toBe('office');
    expect(url()).toBe('/produkte?q=office');
    expect(search.mock.calls.length).toBe(searches + 1);
  });

  it('sends the text at once on Enter', async () => {
    await openPage();
    const field = screen.getByRole<HTMLInputElement>('textbox', { name: 'Produkt oder Anbieter suchen' });

    field.value = 'Quarkwerk';
    fireEvent.input(field);
    fireEvent.keyDown(field, { key: 'Enter' });
    await settle();

    expect(url()).toBe('/produkte?q=Quarkwerk');
    expect(lastQuery().q).toBe('Quarkwerk');
  });

  it('applies a filter at once, writes it into the URL, starts at page 1 and announces the count (R-DIR-02, R-DIR-03)', async () => {
    await openPage('/produkte?page=2');

    await chooseInSelect('Anwendungstyp', 'Website oder Webanwendung');
    await closeSelect();

    expect(url()).toBe('/produkte?appTypeIds=web');
    expect(lastQuery()).toEqual({ ...EMPTY_DIRECTORY_QUERY, appTypeIds: ['web'] });
    expect(announce).toHaveBeenLastCalledWith('directory.results', { count: 25 }, { throttleMs: 1000, throttleKey: 'directory.results' });
  });

  it('sends „Andere Prüfung“ and „Eigene Prüfung …“ as test kinds next to the catalog procedures', async () => {
    await openPage();

    await chooseInSelect('Prüfverfahren', 'BIT inklusiv Software-Test');
    await chooseInSelect('Prüfverfahren', 'Andere Prüfung');
    await closeSelect();

    expect(lastQuery()).toEqual({ ...EMPTY_DIRECTORY_QUERY, testTypeIds: ['softwareTest'], testKinds: ['other'] });
    expect(url()).toBe('/produkte?testTypeIds=softwareTest&testKinds=other');
  });

  it('shows an excluded option with its reason, unavailable, as in S10 (R-DIR-02)', async () => {
    await openPage('/produkte?useCase=school');

    screen.getByRole('combobox', { name: 'Anwendungstyp' }).click();
    await settle();

    const mobile = screen.getByRole('option', { name: /^Mobile Anwendung/ });
    expect(mobile.getAttribute('aria-disabled')).toBe('true');
    expect(mobile.textContent).toContain('Passt nicht zum Verwendungszweck Schulverwaltung');
    expect(screen.getByRole('option', { name: 'Website oder Webanwendung' }).getAttribute('aria-disabled')).toBe('false');

    mobile.click();
    await settle();
    expect(url()).toBe('/produkte?useCase=school');
  });

  it('removes a lower filter value a new use case excludes and announces `directory.filter.reset` (R-DIR-02)', async () => {
    await openPage('/produkte?appTypeIds=mobile');
    const field = screen.getByRole<HTMLInputElement>('combobox', { name: 'Verwendungszweck' });

    field.focus();
    field.value = 'Schul';
    fireEvent.input(field);
    await settle();
    (await screen.findByRole('option', { name: 'Schulverwaltung' })).click();
    await settle();

    expect(url()).toBe('/produkte?useCase=school');
    expect(announce).toHaveBeenCalledWith('directory.filter.reset', { filter: 'Anwendungstyp', higher: 'Schulverwaltung' });
    expect(lastQuery()).toEqual({ ...EMPTY_DIRECTORY_QUERY, useCase: 'school' });
  });

  it('removes a procedure an app type excludes and names the app type in the announcement', async () => {
    await openPage('/produkte?testTypeIds=appTest');

    await chooseInSelect('Anwendungstyp', 'Website oder Webanwendung');
    await closeSelect();

    expect(url()).toBe('/produkte?appTypeIds=web');
    expect(announce).toHaveBeenCalledWith('directory.filter.reset', { filter: 'Prüfverfahren', higher: 'Website oder Webanwendung' });
  });

  it('drops values of a link the release does not offer, without a history entry and without an announcement', async () => {
    await openPage('/produkte?useCase=unknown&appTypeIds=web&appTypeIds=gone&testTypeIds=old');

    expect(url()).toBe('/produkte?appTypeIds=web');
    expect(lastQuery()).toEqual({ ...EMPTY_DIRECTORY_QUERY, appTypeIds: ['web'] });
    expect(search.mock.calls.every(([query]) => query.useCase === undefined)).toBe(true);
    expect(announce).not.toHaveBeenCalledWith('directory.filter.reset', expect.anything());
  });

  it('keeps the chosen use case in the field while the URL follows, never the previous one (review R1)', async () => {
    await openPage('/produkte?useCase=hr');
    const field = screen.getByRole<HTMLInputElement>('combobox', { name: 'Verwendungszweck' });

    field.focus();
    field.value = 'Schul';
    fireEvent.input(field);
    await settle();
    (await screen.findByRole('option', { name: 'Schulverwaltung' })).click();
    await harness.fixture.whenStable();

    expect(field.value).toBe('Schulverwaltung');
    await settle();
    expect(field.value).toBe('Schulverwaltung');
    expect(url()).toBe('/produkte?useCase=school');
  });

  it('puts the chosen use case back when typed text chose nothing', async () => {
    await openPage('/produkte?useCase=hr');
    const field = screen.getByRole<HTMLInputElement>('combobox', { name: 'Verwendungszweck' });

    field.focus();
    field.value = 'Sch';
    fireEvent.input(field);
    await settle();
    fireEvent.keyDown(field, { key: 'Escape', keyCode: 27 });
    await settle();

    expect(field.value).toBe('HR-Anwendung');
    expect(url()).toBe('/produkte?useCase=hr');
  });

  it('clears the use case with „Eingabe löschen“ and keeps the focus in the field', async () => {
    await openPage('/produkte?useCase=hr');

    screen.getByRole('button', { name: 'Eingabe löschen' }).click();
    await settle();

    expect(url()).toBe('/produkte');
    expect(document.activeElement).toBe(screen.getByRole('combobox', { name: 'Verwendungszweck' }));
  });

  it('restricts the origin to one channel; both or none checked search every channel', async () => {
    await openPage();

    screen.getByRole('checkbox', { name: 'Angaben der Anbieterseite' }).click();
    await settle();
    expect(url()).toBe('/produkte?channel=independent');

    screen.getByRole('checkbox', { name: 'Unabhängige Angaben' }).click();
    await settle();
    expect(url()).toBe('/produkte');
    expect(lastQuery().channel).toBeUndefined();
  });

  it('sorts only by name, last publication or number of entries and announces the new order (R-DIR-04, DIR-02)', async () => {
    await openPage();

    screen.getByRole('combobox', { name: 'Sortieren nach' }).click();
    await settle();
    expect(screen.getAllByRole('option').map((option) => option.textContent.trim())).toEqual([
      'Name',
      'Zuletzt veröffentlicht',
      'Anzahl der Einträge',
    ]);
    screen.getByRole('option', { name: 'Anzahl der Einträge' }).click();
    await settle();

    expect(url()).toBe('/produkte?sort=entries');
    expect(announce).toHaveBeenLastCalledWith('directory.sort.updated', { sort: 'Anzahl der Einträge' });
  });

  it('pages with the paginator into the URL, announcing only the range (R-DIR-06)', async () => {
    await openPage();
    announce.mockClear();

    screen.getByRole('button', { name: 'Nächste Seite' }).click();
    await settle();

    expect(url()).toBe('/produkte?page=2');
    expect(lastQuery().page).toBe(2);
    expect(cards()).toHaveLength(5);
    expect(announce).not.toHaveBeenCalled();
  });

  it('shows no paginator for 20 results or fewer (R-DIR-06)', async () => {
    await openPage('/produkte', { total: 20 });

    expect(cards()).toHaveLength(20);
    expect(screen.queryByRole('button', { name: 'Nächste Seite' })).toBeNull();
  });

  it('opens the last page for a page beyond it', async () => {
    await openPage('/produkte?page=7');

    expect(url()).toBe('/produkte?page=2');
    expect(cards()).toHaveLength(5);
  });

  it('INV:A11Y-01 shows the empty state with „Produkt vorschlagen“, a link to S52 (R-DIR-07, R-CTR-04; owner decision S8-16 7 (a))', async () => {
    await openPage('/produkte?q=Quarkwerk');

    expect(screen.getByText(/^Kein Produkt gefunden\. Prüfen Sie die Schreibweise/)).toBeTruthy();
    expect(screen.queryByRole('list')).toBeNull();
    expect(document.querySelector('pa-notice')).toBeNull();
    expect(screen.getByRole('link', { name: 'Produkt vorschlagen' }).getAttribute('href')).toBe('/beitragen/produkt-vorschlagen');
    expect(announce).toHaveBeenCalledWith('directory.results.zero', { count: 0 }, { throttleMs: 1000, throttleKey: 'directory.results' });
    await expectNoAxeViolations();
  });

  it('INV:A11Y-01 shows the advice note below the empty state while its address is configured (R-ADV-01)', async () => {
    await openPage('/produkte?q=Quarkwerk', { adviceUrl: 'https://beratung.example/' });

    const link = screen.getByRole('link', { name: 'Zur Beratung des Projekts WERTE.IT (öffnet in neuem Tab)' });
    expect(link.getAttribute('href')).toBe('https://beratung.example/');
    const suggest = screen.getByRole('link', { name: 'Produkt vorschlagen' });
    expect(suggest.compareDocumentPosition(link) & Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy();
    await expectNoAxeViolations();
  });

  it('shows no advice note without an address, and none with results (R-ADV-01)', async () => {
    await openPage('/produkte?q=Quarkwerk');
    expect(screen.queryByText(/WERTE\.IT/)).toBeNull();
    TestBed.resetTestingModule();

    await openPage('/produkte', { adviceUrl: 'https://beratung.example/' });
    expect(cards().length).toBeGreaterThan(0);
    expect(screen.queryByText(/WERTE\.IT/)).toBeNull();
  });

  it('searches again when the URL goes back, so the back button shows the earlier results (R-DIR-03)', async () => {
    await openPage('/produkte?q=office');
    await harness.navigateByUrl('/produkte?q=office&appTypeIds=web');
    await settle();

    await harness.navigateByUrl('/produkte?q=office');
    await settle();

    expect(lastQuery()).toEqual({ ...EMPTY_DIRECTORY_QUERY, q: 'office' });
    expect(screen.getByRole('combobox', { name: 'Anwendungstyp' }).textContent).toContain('Alle Anwendungstypen');
  });

  it('shows results that arrive after the page was created (zoneless, #82 Z1)', async () => {
    await openPage();
    const late = new Subject<DirectorySearchResponse>();
    search.mockReturnValueOnce(late);

    await harness.navigateByUrl('/produkte?q=office');
    await settle();
    late.next({ ...answerFor(EMPTY_DIRECTORY_QUERY), total: 1, items: [product(7, false)] });
    await settle();

    expect(cards()).toEqual(['Produkt 07']);
    expect(screen.getByText('1 Produkt gefunden.')).toBeTruthy();
  });

  it('shows the S80 server text in place when the search fails', async () => {
    await openPage();
    search.mockReturnValueOnce(throwError(() => new HttpErrorResponse({ status: 500 })));

    await harness.navigateByUrl('/produkte?q=office');
    await settle();

    expect(screen.queryByRole('heading', { level: 1, name: 'Produktverzeichnis' })).toBeNull();
    expect(screen.getByRole('heading', { level: 1 })).toBeTruthy();
  });

  it('offers no catalog filter without an active release and drops them from a link (O-S4-3)', async () => {
    await openPage('/produkte?useCase=hr&q=office', { noRelease: true });

    expect(url()).toBe('/produkte?q=office');
    expect(screen.queryByRole('combobox', { name: 'Verwendungszweck' })).toBeNull();
    expect(screen.getByRole('group', { name: 'Herkunft der Angaben' })).toBeTruthy();
    expect(screen.getByText('25 Produkte gefunden.')).toBeTruthy();
  });

  describe('below 600 px', () => {
    it('puts filters and sort in the closed disclosure, which names the active filters, and the hint in it (Handoff §2.2)', async () => {
      await openPage('/produkte?useCase=hr&sort=recent', { wide: false });

      const toggle = screen.getByRole('button', { name: 'Filter und Sortierung (1 aktiv)' });
      expect(toggle.getAttribute('aria-expanded')).toBe('false');
      const panel = document.getElementById(toggle.getAttribute('aria-controls')!)!;
      expect(panel.hidden).toBe(true);
      expect(within(panel).getByText(/Anwendungstyp und Prüfverfahren: Mehrfachauswahl\./)).toBeTruthy();
      expect(screen.queryByText('Mehrfachauswahl möglich')).toBeNull();

      toggle.click();
      await settle();

      expect(toggle.getAttribute('aria-expanded')).toBe('true');
      expect(panel.hidden).toBe(false);
      await expectNoAxeViolations();
    });

    it('names the disclosure without a count while no filter is set', async () => {
      await openPage('/produkte?q=office&sort=entries', { wide: false });

      expect(screen.getByRole('button', { name: 'Filter und Sortierung' })).toBeTruthy();
    });
  });
});
