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
import { fireEvent } from '@testing-library/dom';
import { render, screen, within } from '@testing-library/angular';
import { of, Subject } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { CriteriaResponse, Criterion } from '@app/features/configurator/models/criteria';
import { FilterOptionsLayers } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { criterion as catalogCriterion } from '@app/features/configurator/testing/criteria-fixture';
import { excluded, filterOptions } from '@app/features/configurator/testing/filter-options-fixture';
import { ContributorProfile } from '@app/features/identity/models/contributor-profile';
import { ContributorProfileApiService } from '@app/features/identity/services/api/contributor-profile-api.service';
import { formatGermanDate, todayIsoDate } from '@app/shared/date/german-date';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ProductIdentityMatch } from '../../models/directory';
import { EntryPreview } from '../../models/product-page';
import { VendorPublicationRequest } from '../../models/vendor-publication';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { vendorEntry } from '../../testing/product-page-fixtures';
import { VendorPublicationPage } from './vendor-publication';
import { VendorPublicationLoad, VendorPublicationView } from './vendor-publication-load';
import { VendorUpdate } from './vendor-republish';

@Component({ selector: 'pa-test-page', template: '' })
class PageStub {}

/** The shell's outlet, in which the router opens S55. */
@Component({ selector: 'pa-test-outlet', imports: [RouterOutlet], template: '<router-outlet />' })
class Outlet {}

const HR = { layer: 'useCase' as const, id: 'hr', name: 'HR' };

function form(options: FilterOptionsLayers = filterOptions(), hasVendorProfile = true, maxTestEvidences = 20): VendorPublicationView {
  return { kind: 'form', options, hasVendorProfile, maxTestEvidences, update: null };
}

const NO_ID = '00000000-0000-0000-0000-000000000000';

/** The server's preview of a new product without assessments (SPEC §8.27). */
const PREVIEW: EntryPreview = {
  product: { id: NO_ID, name: 'BewerberPro', vendor: 'Beispiel GmbH' },
  entry: vendorEntry({
    id: NO_ID,
    version: 1,
    contributor: { displayName: 'Beispiel Software', kind: 'vendor' },
    wasTested: false,
    documentation: { testEvidences: [] },
    fulfillment: null,
  }),
};

/** A problem of the API (SPEC §8.6). */
function problem(status: number, type: string, errors?: Record<string, string[]>): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { type: `https://procureaccess.example/problems/${type}`, ...(errors ? { errors } : {}) } });
}

const MATCH: ProductIdentityMatch = { id: 'p-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH', websiteUrl: 'https://bewerberpro.example' };
const VENDOR_PROFILE: ContributorProfile = { id: 'cp-9', displayName: 'Beispiel Software', kind: 'vendor', createdAt: '2026-12-10T09:00:00Z' };

function criterion(revisionId: number, productPart: string | null): Criterion {
  return catalogCriterion(`K${revisionId}`, 'A', null, { revisionId, number: `9.${revisionId}`, title: `Kriterium ${revisionId}`, plainLanguage: null, productPart, allowedRatings: ['fulfilled', 'barrier'] });
}

const CRITERIA: CriteriaResponse = { release: 'T.1', criteria: [criterion(1, null), criterion(2, 'video')], appTypesWithoutCriteria: [] };

type Fixture = { whenStable(): Promise<unknown> };

describe('VendorPublicationPage (S55, R-VEN-01 – R-VEN-07)', () => {
  let setPageTitleState: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;
  let identityMatches: ReturnType<typeof vi.fn>;
  let getFilterOptions: ReturnType<typeof vi.fn>;
  let getCriteria: ReturnType<typeof vi.fn>;
  let dialogOpen: ReturnType<typeof vi.fn>;
  let changePageInPlace: ReturnType<typeof vi.fn>;
  let vendorPreview: ReturnType<typeof vi.fn>;
  let publishVendor: ReturnType<typeof vi.fn>;

  async function openPage(
    view: VendorPublicationView = form(),
    {
      wide = true,
      matches = [],
      options = () => filterOptions(),
      mine = [],
    }: { wide?: boolean; matches?: ProductIdentityMatch[]; options?: (useCase?: string) => FilterOptionsLayers; mine?: ContributorProfile[] } = {},
  ) {
    changePageInPlace = vi.fn();
    vendorPreview = vi.fn().mockResolvedValue(PREVIEW);
    publishVendor = vi.fn().mockResolvedValue({ softwareProductId: 'p-9', entryId: 'e-9', versionNumber: 1, publishedAt: '2026-12-14T09:00:00+00:00' });
    setPageTitleState = vi.fn();
    announce = vi.fn().mockResolvedValue(undefined);
    identityMatches = vi.fn().mockResolvedValue(matches);
    getFilterOptions = vi.fn((selection: { useCase?: string }) => Promise.resolve({ release: 'T.1', layers: options(selection.useCase) }));
    getCriteria = vi.fn().mockResolvedValue(CRITERIA);
    dialogOpen = vi.fn();
    const load = new VendorPublicationLoad();
    load.view = view;
    const rendered = await render(Outlet, {
      routes: [
        { path: 'beitragen/pruefergebnis', component: VendorPublicationPage, providers: [{ provide: VendorPublicationLoad, useValue: load }] },
        { path: '**', component: PageStub },
      ],
      providers: [
        provideTestTranslations(),
        provideServerTimeZone(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState, changePageInPlace } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: ProcureAccessStore, useValue: { incrementLoadingCount: vi.fn(), decrementLoadingCount: vi.fn(), signedIn: signal(true) } },
        { provide: BreakpointObserver, useValue: { observe: () => of({ matches: wide }), isMatched: () => wide } },
        { provide: ContributorProfileApiService, useValue: { mine: vi.fn().mockResolvedValue(mine), create: vi.fn() } },
        { provide: DirectoryApiService, useValue: { identityMatches, vendorPreview, publishVendor } },
        { provide: CatalogApiService, useValue: { getFilterOptions, getCriteria } },
        { provide: MatDialog, useValue: { open: dialogOpen } },
      ],
    });
    await TestBed.inject(Router).navigateByUrl('/beitragen/pruefergebnis');
    await settle(rendered.fixture);
    return rendered;
  }

  async function settle(fixture: Fixture, ms = 0) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve, ms));
    await fixture.whenStable();
  }

  async function click(element: HTMLElement, fixture: Fixture) {
    element.click();
    await settle(fixture);
  }

  async function type(element: HTMLElement, value: string, fixture: Fixture) {
    fireEvent.input(element, { target: { value } });
    await settle(fixture);
  }

  const nextButton = () => screen.getByRole('button', { name: 'Weiter' });
  const summaryLines = () =>
    within(screen.getByRole('heading', { level: 2, name: /(muss|müssen) noch korrigiert werden/ }).closest('pa-notice') as HTMLElement)
      .getAllByRole('link')
      .map((link) => link.textContent?.replace(/\s+/g, ' ').trim());

  /** Step 1 complete: a new product with its vendor and the app type „Web“. */
  async function completeStep1(fixture: Fixture) {
    await type(screen.getByRole('textbox', { name: 'Produktname' }), 'BewerberPro', fixture);
    await type(screen.getByRole('textbox', { name: 'Anbieter' }), 'Beispiel GmbH', fixture);
    await click(screen.getByRole('checkbox', { name: 'Web' }), fixture);
    await click(nextButton(), fixture);
  }

  /** Step 2 complete with „Nein“. */
  async function completeStep2(fixture: Fixture) {
    await click(screen.getByRole('radio', { name: 'Nein' }), fixture);
    await click(nextButton(), fixture);
  }

  /** Step 4 complete: who, for whom, today, and the confirmation. */
  async function completeStep4(fixture: Fixture) {
    await type(screen.getByRole('textbox', { name: 'Zustimmung erteilt von' }), 'Leitung IT', fixture);
    await type(screen.getByRole('textbox', { name: 'für (auftraggebende Stelle)' }), 'Beispiel GmbH', fixture);
    await type(screen.getByRole('textbox', { name: 'Datum der Zustimmung' }), formatGermanDate(todayIsoDate()), fixture);
    await click(screen.getByRole('checkbox', { name: /^Ich bestätige, dass die auftraggebende Stelle/ }), fixture);
    await click(nextButton(), fixture);
  }

  /** From step 1 to step 5 with a new product, „Nein“, no criteria and a complete consent. */
  async function toStep5(fixture: Fixture) {
    await completeStep1(fixture);
    await completeStep2(fixture);
    await click(screen.getByRole('button', { name: 'Ohne Kriterien weiter' }), fixture);
    await completeStep4(fixture);
  }

  const submitButton = () => screen.getByRole('button', { name: 'Prüfergebnis veröffentlichen' });

  it('INV:A11Y-09 INV:A11Y-01 shows the H1, the intro, the five steps and step 1 in the order of U57; the page title names the step', async () => {
    await openPage();

    expect(screen.getByRole('heading', { level: 1, name: 'Prüfergebnis veröffentlichen' })).toBeTruthy();
    expect(screen.getByText(/^Sie bieten Software an oder haben sie im Auftrag geprüft\?/)).toBeTruthy();
    expect(screen.getByText(/„Angaben der Anbieterseite“ gekennzeichnet .* Dafür brauchen Sie weder eine Organisation/)).toBeTruthy();
    const steps = screen.getAllByRole('listitem').map((item) => item.textContent?.replace(/\s+/g, ' ').trim());
    expect(steps).toEqual(['1 Produkt', '2 Prüfung', '3 Kriterien (optional)', '4 Zustimmung', '5 Vorschau und Veröffentlichen']);
    expect(screen.getByRole('heading', { level: 2, name: 'Produkt' })).toBeTruthy();
    expect(screen.getByText('Wählen Sie Ihr Produkt im Verzeichnis oder nehmen Sie es neu auf.')).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Produktname' })).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Anbieter' })).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Webseite des Produkts' })).toBeTruthy();
    expect(screen.getByRole('combobox', { name: 'Für welche Verwendungszwecke ist das Produkt gedacht? (optional)' })).toBeTruthy();
    const appTypes = screen.getByRole('group', { name: 'Für welche Anwendungstypen gilt das Prüfergebnis?' });
    expect(within(appTypes).getAllByRole('checkbox').map((box) => box.getAttribute('name') ?? box.id)).toHaveLength(3);
    expect(screen.getByText(/^Beides erscheint am Eintrag mit dem Zusatz/)).toBeTruthy();
    expect(screen.getByRole('link', { name: 'Abbrechen' }).getAttribute('href')).toBe('/beitragen');
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 1, step: 'Produkt' }, error: false });
    await expectNoAxeViolations();
  });

  it('INV:A11Y-09 shows the text line „Schritt 1 von 5: Produkt“ instead of the step list below 600 px (Figma S55-M)', async () => {
    await openPage(form(), { wide: false });

    expect(screen.getByText('Schritt 1 von 5: Produkt')).toBeTruthy();
    expect(screen.queryAllByRole('listitem')).toHaveLength(0);
  });

  it('shows „Seite nicht gefunden“ without an active release', async () => {
    await openPage({ kind: 'notFound' });

    expect(screen.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeTruthy();
    expect(screen.queryByRole('heading', { level: 2, name: 'Produkt' })).toBeNull();
  });

  it('INV:PUB-08 without a vendor or auditor profile shows `vendor.noProfile` and the chooser for these two kinds; a created profile opens step 1', async () => {
    const { fixture } = await openPage(form(filterOptions(), false));
    dialogOpen.mockReturnValue({ afterClosed: () => of(VENDOR_PROFILE) });

    expect(screen.getByText('Um ein Prüfergebnis zu veröffentlichen, legen Sie zuerst ein Beitragsprofil für einen Anbieter oder eine Prüfstelle an.')).toBeTruthy();
    expect(screen.queryByRole('heading', { level: 2, name: 'Produkt' })).toBeNull();
    await click(screen.getByRole('button', { name: 'Neues Beitragsprofil anlegen' }), fixture);

    expect(dialogOpen.mock.lastCall?.[1]).toMatchObject({ data: { kinds: ['vendor', 'auditor'] } });
    const heading = screen.getByRole('heading', { level: 2, name: 'Produkt' });
    expect(document.activeElement).toBe(heading);
    expect(announce).toHaveBeenCalledWith('contribute.profile.created', { name: 'Beispiel Software' });
  });

  it('INV:API-02 checks step 1 on „Weiter“: the summary names name, vendor and app types; the title starts with „Fehler:“; the step stays', async () => {
    const { fixture } = await openPage();

    await click(nextButton(), fixture);

    expect(summaryLines()).toEqual([
      'Produktname: Bitte geben Sie Produktname an.',
      'Anbieter: Bitte geben Sie Anbieter an.',
      'Bitte wählen Sie mindestens einen Anwendungstyp.',
    ]);
    expect(document.activeElement?.closest('pa-error-summary')).not.toBeNull();
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 1, step: 'Produkt' }, error: true });
    expect(screen.getByRole('heading', { level: 2, name: 'Produkt' })).toBeTruthy();
    expect(screen.getByText('Bitte wählen Sie mindestens einen Anwendungstyp.', { selector: 'p' }).id).toBe('pa-vendor-app-types-error');
  });

  it('INV:PUB-07 offers the matches of the resolver as radios below the name; a chosen product shows its stored vendor and website read only', async () => {
    const { fixture } = await openPage(form(), { matches: [MATCH] });

    await type(screen.getByRole('textbox', { name: 'Produktname' }), 'Bewerber', fixture);
    await settle(fixture, 450);

    expect(identityMatches).toHaveBeenLastCalledWith('Bewerber', null);
    const group = screen.getByRole('group', { name: 'Diese Produkte im Verzeichnis haben einen ähnlichen Namen:' });
    const radios = within(group).getAllByRole('radio');
    expect(radios.map((radio) => radio.closest('mat-radio-button')?.textContent?.replace(/\s+/g, ' ').trim())).toEqual([
      'BewerberPro Anbieter: Beispiel Software GmbH https://bewerberpro.example',
      'Keines davon – „Bewerber“ neu ins Verzeichnis aufnehmen',
    ]);
    expect(radios.some((radio) => (radio as HTMLInputElement).checked)).toBe(false);

    await click(screen.getByRole('checkbox', { name: 'Web' }), fixture);
    await click(nextButton(), fixture);
    expect(summaryLines()).toEqual(['Produkt: Bitte wählen Sie eine Option.']);

    await click(radios[0], fixture);
    const vendor = screen.getByRole<HTMLInputElement>('textbox', { name: 'Anbieter' });
    expect(vendor.readOnly).toBe(true);
    expect(vendor.value).toBe('Beispiel Software GmbH');
    expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Webseite des Produkts' }).value).toBe('https://bewerberpro.example');
    await click(nextButton(), fixture);
    expect(screen.getByRole('heading', { level: 2, name: 'Prüfung' })).toBeTruthy();
  });

  it('reads the matches on „Weiter“ when typing has not paused yet, so a match is never skipped', async () => {
    const { fixture } = await openPage(form(), { matches: [MATCH] });

    await type(screen.getByRole('textbox', { name: 'Produktname' }), 'BewerberPro', fixture);
    await type(screen.getByRole('textbox', { name: 'Anbieter' }), 'Beispiel GmbH', fixture);
    await click(screen.getByRole('checkbox', { name: 'Web' }), fixture);
    await click(nextButton(), fixture);

    expect(identityMatches).toHaveBeenCalledWith('BewerberPro', null);
    expect(summaryLines()).toEqual(['Produkt: Bitte wählen Sie eine Option.']);
  });

  it('reads a name once when „Weiter“ and the pause in typing ask for it while a slow answer is on its way', async () => {
    const { fixture } = await openPage(form(), { matches: [MATCH] });
    await type(screen.getByRole('textbox', { name: 'Anbieter' }), 'Beispiel GmbH', fixture);
    await click(screen.getByRole('checkbox', { name: 'Web' }), fixture);
    // The answer takes longer than the pause in typing (400 ms)
    identityMatches.mockReturnValue(new Promise((resolve) => setTimeout(() => resolve([MATCH]), 600)));

    await type(screen.getByRole('textbox', { name: 'Produktname' }), 'BewerberPro', fixture);
    nextButton().click();
    await settle(fixture, 900);

    expect(identityMatches).toHaveBeenCalledTimes(1);
    expect(summaryLines()).toEqual(['Produkt: Bitte wählen Sie eine Option.']);
    expect(screen.getByRole('heading', { level: 2, name: 'Produkt' })).toBeTruthy();
  });

  it('INV:CFG-02 INV:A11Y-01 a chosen use case excludes app types with their reason, unticks a ticked one and says so; its chip has a named remove button', async () => {
    const options = (useCase?: string) => (useCase === 'hr' ? excluded(filterOptions(), 'appTypes', 'document', HR) : filterOptions());
    const { fixture } = await openPage(form(), { options });

    await click(screen.getByRole('checkbox', { name: 'Document' }), fixture);
    expect(screen.getByRole<HTMLInputElement>('checkbox', { name: 'Document' }).checked).toBe(true);
    expect(announce).not.toHaveBeenCalledWith(expect.stringMatching(/^vendor\.step1\.appTypes\.reset/), expect.anything());

    const useCases = screen.getByRole('combobox', { name: 'Für welche Verwendungszwecke ist das Produkt gedacht? (optional)' });
    fireEvent.focusIn(useCases);
    await type(useCases, 'H', fixture);
    await click(screen.getByRole('option', { name: 'HR' }), fixture);

    expect(getFilterOptions).toHaveBeenLastCalledWith({ useCase: 'hr', appTypeIds: [], productPartIds: [] });
    const document_ = screen.getByRole<HTMLInputElement>('checkbox', { name: 'Document' });
    expect(document_.checked).toBe(false);
    expect(document_.getAttribute('aria-disabled')).toBe('true');
    expect(screen.getByText('Passt nicht zum Verwendungszweck HR')).toBeTruthy();
    // The reason line is not read out: the unticking is announced (TD-115, U266)
    expect(announce).toHaveBeenCalledExactlyOnceWith('vendor.step1.appTypes.reset.one', { count: 1 });
    // With a chip in the field (#580: J7 checks this state)
    await expectNoAxeViolations();

    await click(screen.getByRole('button', { name: 'HR entfernen' }), fixture);
    expect(screen.queryByRole('button', { name: 'HR entfernen' })).toBeNull();
    expect(screen.getByRole('checkbox', { name: 'Document' }).getAttribute('aria-disabled')).not.toBe('true');
  });

  it('INV:A11Y-01 a step change focuses the step heading and updates `pageTitle.vendor.step`; the draft stays when going back', async () => {
    const { fixture } = await openPage();

    await completeStep1(fixture);

    const heading = screen.getByRole('heading', { level: 2, name: 'Prüfung' });
    expect(document.activeElement).toBe(heading);
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 2, step: 'Prüfung' }, error: false });
    expect(announce).toHaveBeenCalledWith('vendor.stepIndicator', expect.objectContaining({ n: 2, step: 'Prüfung' }));

    await click(screen.getByRole('button', { name: 'Zurück' }), fixture);
    expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Produktname' }).value).toBe('BewerberPro');
    expect(screen.getByRole<HTMLInputElement>('checkbox', { name: 'Web' }).checked).toBe(true);
  });

  it('INV:API-02 step 2 needs an answer; with „Ja“ every evidence card is checked: required fields, a future date, a second card of one procedure', async () => {
    const { fixture } = await openPage();
    await completeStep1(fixture);

    await click(nextButton(), fixture);
    expect(summaryLines()).toEqual(['Prüfung: Bitte wählen Sie eine Option.']);

    await click(screen.getByRole('radio', { name: 'Ja' }), fixture);
    expect(screen.getByText('Bei „Ja“ geben Sie mindestens einen Prüfnachweis an. Jedes Prüfverfahren kann nur einmal vorkommen.')).toBeTruthy();
    expect(screen.getByRole('heading', { level: 3, name: 'Prüfnachweis 1' })).toBeTruthy();
    // One card cannot be removed: „Ja“ needs an evidence
    expect(screen.queryByRole('button', { name: 'Prüfnachweis 1 entfernen' })).toBeNull();
    expect(screen.getByText(`Format: TT.MM.JJJJ, zum Beispiel ${formatGermanDate(todayIsoDate())}`)).toBeTruthy();

    const future = new Date();
    future.setFullYear(future.getFullYear() + 1);
    await type(screen.getByRole('textbox', { name: 'Datum der Prüfung' }), formatGermanDate(todayIsoDate(future)), fixture);
    await click(nextButton(), fixture);
    expect(summaryLines()).toEqual([
      'Prüfnachweis 1 – Art der Prüfung: Bitte wählen Sie eine Option.',
      'Prüfnachweis 1 – Prüfende Stelle: Bitte geben Sie Prüfende Stelle an.',
      'Prüfnachweis 1 – Datum der Prüfung: Das Datum liegt in der Zukunft. Bitte prüfen Sie es.',
    ]);
    expect(screen.getByRole('heading', { level: 2, name: 'Prüfung' })).toBeTruthy();
  });

  it('offers no further evidence at the limit of the server and offers it again after a removal (SPEC §7.2, U271)', async () => {
    const { fixture } = await openPage(form(filterOptions(), true, 2));
    await completeStep1(fixture);
    await click(screen.getByRole('radio', { name: 'Ja' }), fixture);

    await click(screen.getByRole('button', { name: 'Weiteren Prüfnachweis hinzufügen' }), fixture);
    expect(screen.getAllByRole('combobox', { name: 'Art der Prüfung' })).toHaveLength(2);
    expect(screen.queryByRole('button', { name: 'Weiteren Prüfnachweis hinzufügen' })).toBeNull();

    await click(screen.getByRole('button', { name: 'Prüfnachweis 2 entfernen' }), fixture);
    expect(screen.getByRole('button', { name: 'Weiteren Prüfnachweis hinzufügen' })).toBeTruthy();
  });

  it('adds a card with the focus in its „Art der Prüfung“, marks a second card of one procedure and removes it with the focus on the card before', async () => {
    const { fixture } = await openPage();
    await completeStep1(fixture);
    await click(screen.getByRole('radio', { name: 'Ja' }), fixture);

    await click(screen.getByRole('button', { name: 'Weiteren Prüfnachweis hinzufügen' }), fixture);
    const kinds = screen.getAllByRole('combobox', { name: 'Art der Prüfung' });
    expect(kinds).toHaveLength(2);
    expect(document.activeElement).toBe(kinds[1]);

    for (const kind of kinds) {
      await click(kind, fixture);
      await click(screen.getByRole('option', { name: 'BIK BITV-Test (Web)' }), fixture);
    }
    expect(screen.getByText('Für dieses Prüfverfahren gibt es schon einen Prüfnachweis.')).toBeTruthy();

    await click(screen.getByRole('button', { name: 'Prüfnachweis 2 entfernen' }), fixture);
    expect(screen.getAllByRole('combobox', { name: 'Art der Prüfung' })).toHaveLength(1);
    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 3, name: 'Prüfnachweis 1: BIK BITV-Test (Web)' }));
    expect(announce).toHaveBeenCalledWith('candidate.evidence.list.removed');
  });

  it('INV:SIG-03 asks before „Nein“ drops typed evidences; „Abbrechen“ keeps „Ja“ and the card', async () => {
    const { fixture } = await openPage();
    await completeStep1(fixture);
    await click(screen.getByRole('radio', { name: 'Ja' }), fixture);
    await type(screen.getByRole('textbox', { name: 'Prüfende Stelle' }), 'Prüfstelle Nord', fixture);
    // The dialog answers later, as a real one does after the user's choice
    const closed = new Subject<boolean>();
    dialogOpen.mockReturnValue({ afterClosed: () => closed });

    await click(screen.getByRole('radio', { name: 'Nein' }), fixture);
    closed.next(false);
    closed.complete();
    await settle(fixture);

    expect(dialogOpen.mock.lastCall?.[1]).toMatchObject({ data: { titleKey: 'candidate.evidence.list.statusChange.title' } });
    expect(screen.getByRole<HTMLInputElement>('radio', { name: 'Ja' }).checked).toBe(true);
    expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Prüfende Stelle' }).value).toBe('Prüfstelle Nord');
    expect(screen.queryByRole('radio', { name: 'Nicht bekannt' })).toBeNull();
  });

  it('INV:CAT-15 step 3 reads product parts and criteria for the app types of step 1; Basisfunktionalität stays locked; other parts read again', async () => {
    const { fixture } = await openPage();
    await completeStep1(fixture);
    await completeStep2(fixture);

    expect(screen.getByRole('heading', { level: 2, name: 'Kriterien (optional)' })).toBeTruthy();
    expect(getFilterOptions).toHaveBeenLastCalledWith({ useCase: undefined, appTypeIds: ['web'], productPartIds: [] });
    expect(getCriteria).toHaveBeenLastCalledWith({ appTypeIds: ['web'], productPartIds: ['base'], testTypeIds: [] }, undefined, []);
    const parts = screen.getByRole('group', { name: 'Welche Funktionen hat das Produkt?' });
    expect(within(parts).getByRole('checkbox', { name: 'Base' }).getAttribute('aria-disabled')).toBe('true');
    expect(screen.getByText('Immer ausgewählt.')).toBeTruthy();
    expect(screen.getByRole('heading', { level: 3, name: 'Allgemeine Kriterien' })).toBeTruthy();
    expect(screen.getByRole('heading', { level: 3, name: 'Video' })).toBeTruthy();
    expect(screen.queryByText(/^Ihre Einschätzungen erscheinen als Liste bei Ihrem Bericht/)).toBeNull();

    await click(within(parts).getByRole('checkbox', { name: 'Video' }), fixture);
    expect(getCriteria).toHaveBeenLastCalledWith({ appTypeIds: ['web'], productPartIds: ['base', 'video'], testTypeIds: [] }, undefined, []);
    expect(announce).toHaveBeenCalledWith('common.results.shown', { count: 2 }, expect.anything());
  });

  it('INV:PUB-05 INV:API-02 step 4 starts empty and checks every field and the confirmation; the consent is not shown publicly', async () => {
    const { fixture } = await openPage();
    await completeStep1(fixture);
    await completeStep2(fixture);
    await click(screen.getByRole('button', { name: 'Ohne Kriterien weiter' }), fixture);

    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 2, name: 'Zustimmung' }));
    expect(screen.getByText('Prüfergebnisse dürfen nur mit Zustimmung der Stelle veröffentlicht werden, die die Prüfung beauftragt hat.')).toBeTruthy();
    for (const name of ['Zustimmung erteilt von', 'für (auftraggebende Stelle)', 'Datum der Zustimmung', 'Wie wurde zugestimmt? (optional)']) {
      expect(screen.getByRole<HTMLInputElement>('textbox', { name }).value).toBe('');
    }
    const confirm = screen.getByRole<HTMLInputElement>('checkbox', { name: /^Ich bestätige, dass die auftraggebende Stelle/ });
    expect(confirm.checked).toBe(false);
    expect(screen.getByText(/^Die Angaben zur Zustimmung werden nicht öffentlich angezeigt/)).toBeTruthy();
    expect(screen.queryByText(/^Für jede neue Fassung brauchen wir/)).toBeNull();
    await expectNoAxeViolations();

    await click(nextButton(), fixture);
    expect(summaryLines()).toEqual([
      'Zustimmung erteilt von: Bitte geben Sie Zustimmung erteilt von an.',
      'für (auftraggebende Stelle): Bitte geben Sie für (auftraggebende Stelle) an.',
      'Datum der Zustimmung: Bitte geben Sie Datum der Zustimmung an.',
      'Bitte bestätigen Sie die Zustimmung der auftraggebenden Stelle.',
    ]);
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 4, step: 'Zustimmung' }, error: true });
    expect(confirm.getAttribute('aria-describedby')).toContain('pa-vendor-consent-confirm-error');

    const future = new Date();
    future.setFullYear(future.getFullYear() + 1);
    await type(screen.getByRole('textbox', { name: 'Datum der Zustimmung' }), formatGermanDate(todayIsoDate(future)), fixture);
    await click(nextButton(), fixture);
    expect(summaryLines()).toContain('Datum der Zustimmung: Das Datum liegt in der Zukunft. Bitte prüfen Sie es.');
    expect(screen.getByRole('heading', { level: 2, name: 'Zustimmung' })).toBeTruthy();
  });

  it('INV:PUB-14 INV:SIG-03 step 5 asks for the profile first, then shows the server\'s preview with the real entry card, unlinked', async () => {
    const { fixture } = await openPage(form(), { mine: [VENDOR_PROFILE] });
    await toStep5(fixture);

    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 2, name: 'Vorschau und Veröffentlichen' }));
    expect(screen.getByRole('group', { name: /^Veröffentlichen als/ })).toBeTruthy();
    expect(vendorPreview).not.toHaveBeenCalled();
    expect(screen.queryByRole('heading', { level: 3, name: 'So erscheint Ihr Eintrag' })).toBeNull();

    await click(screen.getByRole('radio', { name: /^Beispiel Software/ }), fixture);

    expect(vendorPreview).toHaveBeenCalledWith(
      {
        contributorProfileId: 'cp-9',
        productIdentity: { name: 'BewerberPro', vendor: 'Beispiel GmbH' },
        context: { appTypeIds: ['web'], useCaseTemplateIds: [] },
        wasTested: false,
        testEvidences: [],
      },
      null,
    );
    const preview = screen.getByRole('region', { name: 'So erscheint Ihr Eintrag' });
    expect(within(preview).getByText('BewerberPro')).toBeTruthy();
    expect(within(preview).getByText('Anbieter: Beispiel GmbH')).toBeTruthy();
    expect(within(preview).getAllByText('Angaben der Anbieterseite').length).toBeGreaterThan(0);
    expect(within(preview).getByText('Keine Einschätzungen einzelner Kriterien veröffentlicht.')).toBeTruthy();
    // Nothing is stored yet: no link to an entry of zeros
    expect(within(preview).queryByRole('link', { name: /Eintrag ansehen|Einschätzung je Kriterium/ })).toBeNull();
    await expectNoAxeViolations();
  });

  it('INV:PUB-06 INV:PRV-08 publishes with the consent and one request id per page; a busy entry is sent again with the same id; the success shows in place', async () => {
    const { fixture } = await openPage(form(), { mine: [VENDOR_PROFILE] });
    await toStep5(fixture);
    await click(screen.getByRole('radio', { name: /^Beispiel Software/ }), fixture);
    publishVendor.mockRejectedValueOnce(problem(409, 'conflict'));

    await click(submitButton(), fixture);
    const notice = screen.getByText('Der Eintrag wird gerade an anderer Stelle geändert. Bitte versuchen Sie es gleich noch einmal.');
    expect(screen.getByText('Eintrag nicht veröffentlicht')).toBeTruthy();
    expect(document.activeElement?.contains(notice)).toBe(true);

    await click(submitButton(), fixture);
    const [first, second] = publishVendor.mock.calls as [VendorPublicationRequest, string | null][];
    expect(second[0].clientRequestId).toBe(first[0].clientRequestId);
    expect(second[1]).toBeNull();
    expect(second[0]).toMatchObject({
      contributorProfileId: 'cp-9',
      productIdentity: { name: 'BewerberPro', vendor: 'Beispiel GmbH' },
      consent: { givenBy: 'Leitung IT', onBehalfOf: 'Beispiel GmbH', consentedAt: todayIsoDate(), confirmed: true },
    });
    expect(second[0].consent).not.toHaveProperty('evidenceNote');

    expect(screen.getByRole('heading', { level: 1, name: 'Prüfergebnis veröffentlicht' })).toBeTruthy();
    expect(screen.getByText(/^Ihr Prüfergebnis ist veröffentlicht\. Sie finden es unter „Meine Beiträge“\./)).toBeTruthy();
    expect(screen.getByRole('link', { name: 'Eintrag ansehen' }).getAttribute('href')).toBe('/eintraege/e-9');
    expect(changePageInPlace).toHaveBeenCalledWith('pageTitle.vendor.success');
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { product: 'BewerberPro' } });
    await expectNoAxeViolations();
  });

  it('INV:API-02 INV:A11Y-01 a consent the server refuses returns to step 4 with German messages at its fields, never the server\'s sentences (#587)', async () => {
    const { fixture } = await openPage(form(), { mine: [VENDOR_PROFILE] });
    await toStep5(fixture);
    await click(screen.getByRole('radio', { name: /^Beispiel Software/ }), fixture);
    // The server's sentences as SPEC §8.26's endpoint answers them (protocol S9-03 §2)
    const english = {
      'consent.consentedAt': ['The date of the consent lies in the future.'],
      'consent.givenBy': ['No control characters.'],
      'consent.confirmed': ['A test result is published only with the confirmed consent of the commissioning party.'],
    };
    publishVendor.mockRejectedValueOnce(problem(400, 'validation', english));

    await click(submitButton(), fixture);

    expect(screen.getByRole('heading', { level: 2, name: 'Zustimmung' })).toBeTruthy();
    expect(summaryLines()).toEqual([
      'Datum der Zustimmung: Das Datum liegt in der Zukunft. Bitte prüfen Sie es.',
      'Zustimmung erteilt von: Diese Angabe wurde nicht angenommen. Bitte prüfen Sie sie.',
      'Bitte bestätigen Sie die Zustimmung der auftraggebenden Stelle.',
    ]);
    expect(document.activeElement?.closest('pa-error-summary')).not.toBeNull();
    for (const sentence of Object.values(english).flat()) expect(document.body.textContent).not.toContain(sentence);
  });

  it('INV:A11Y-01 a refused preview shows German lines in step 5, never the server\'s sentences (#587); a withdrawn entry says so', async () => {
    const { fixture } = await openPage(form(), { mine: [VENDOR_PROFILE] });
    const english = {
      'testEvidences[0].testDate': ['The test date lies in the future.'],
      'context.appTypeIds[0]': ["'document' is excluded by use case 'hr'."],
      'assessments[0].criterionRevisionId': ['This criterion is not in the scope of the stated app types and product parts under the current catalog release.'],
    };
    vendorPreview.mockRejectedValueOnce(problem(400, 'validation', english));
    await toStep5(fixture);
    await click(screen.getByRole('radio', { name: /^Beispiel Software/ }), fixture);

    const summary = screen.getByRole('heading', { level: 2, name: /3 Angaben müssen noch korrigiert werden/ }).closest('pa-notice') as HTMLElement;
    expect(within(summary).getByText('Das Datum liegt in der Zukunft. Bitte prüfen Sie es.')).toBeTruthy();
    expect(within(summary).getByText(/^Diese Angabe passt nicht zu Ihrer übrigen Auswahl\./)).toBeTruthy();
    expect(within(summary).getByText('Eine Angabe wurde nicht angenommen. Bitte prüfen Sie Ihre Eingaben.')).toBeTruthy();
    for (const sentence of Object.values(english).flat()) expect(document.body.textContent).not.toContain(sentence);
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 5, step: 'Vorschau und Veröffentlichen' }, error: true });

    publishVendor.mockRejectedValueOnce(problem(409, 'entry-withdrawn'));
    await click(submitButton(), fixture);
    expect(screen.getByText(/^Dieser Eintrag wurde zurückgezogen und kann nicht mehr aktualisiert werden\./)).toBeTruthy();
  });

  describe('update mode (R-VEN-07)', () => {
    const UPDATE: VendorUpdate = {
      entryId: 'e-1',
      product: { id: 'p-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH', websiteUrl: 'https://bewerberpro.example' },
      profile: { id: 'cp-9', displayName: 'Beispiel Software' },
      options: filterOptions(),
      useCaseIds: [],
      appTypeIds: ['web'],
      wasTested: true,
      evidences: [{ kind: 'procedure', testType: 'Software', testedBy: 'Prüfhaus Nord', testDate: '2026-03-14', testedVersion: '4.2', evidenceUrl: null }],
      productPartIds: [],
      criteria: null,
      assessments: new Map(),
    };

    it('INV:PUB-15 INV:PUB-05 prefills everything but the consent, shows the product as text and the profile fixed, and sends a new version of the entry', async () => {
      const { fixture } = await openPage({ kind: 'form', options: filterOptions(), hasVendorProfile: true, maxTestEvidences: 20, update: UPDATE });

      expect(screen.getByRole('heading', { level: 1, name: 'Neues Prüfergebnis für BewerberPro' })).toBeTruthy();
      expect(screen.getByText(/^Ihre bisherigen Angaben sind vorausgefüllt\./)).toBeTruthy();
      expect(screen.queryByRole('textbox', { name: 'Produktname' })).toBeNull();
      expect(screen.queryByText('Wählen Sie Ihr Produkt im Verzeichnis oder nehmen Sie es neu auf.')).toBeNull();
      expect(screen.getByText('BewerberPro')).toBeTruthy();
      expect(screen.getByText('Anbieter: Beispiel Software GmbH')).toBeTruthy();
      expect(screen.getByText('https://bewerberpro.example')).toBeTruthy();
      expect(screen.getByRole<HTMLInputElement>('checkbox', { name: 'Web' }).checked).toBe(true);
      expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 1, step: 'Produkt', product: 'BewerberPro' }, error: false });
      await expectNoAxeViolations();

      await click(nextButton(), fixture);
      expect(identityMatches).not.toHaveBeenCalled();
      expect(screen.getByRole<HTMLInputElement>('radio', { name: 'Ja' }).checked).toBe(true);
      expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Prüfende Stelle' }).value).toBe('Prüfhaus Nord');
      expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Datum der Prüfung' }).value).toBe('14.03.2026');
      await click(nextButton(), fixture);
      await click(screen.getByRole('button', { name: 'Ohne Kriterien weiter' }), fixture);

      // Step 4: the note of the update mode; nothing of the last consent
      expect(screen.getByText(/^Für jede neue Fassung brauchen wir die Zustimmung der auftraggebenden Stelle erneut\./)).toBeTruthy();
      expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Zustimmung erteilt von' }).value).toBe('');
      await completeStep4(fixture);

      // Step 5: the profile fixed, the preview of the entry read at once
      expect(screen.queryByRole('group', { name: /^Veröffentlichen als/ })).toBeNull();
      expect(screen.getByText(/^Der Eintrag wird weiter unter dem Beitragsprofil „Beispiel Software“ veröffentlicht\./)).toBeTruthy();
      expect(vendorPreview).toHaveBeenCalledWith(expect.objectContaining({ contributorProfileId: 'cp-9', productIdentity: { softwareProductId: 'p-1' } }), 'e-1');

      await click(submitButton(), fixture);
      expect(publishVendor).toHaveBeenCalledWith(
        expect.objectContaining({
          testEvidences: [{ testKind: 'procedure', testTypeId: 'softwareTest', otherTestTypeName: null, testedBy: 'Prüfhaus Nord', testDate: '2026-03-14', testedVersion: '4.2' }],
        }),
        'e-1',
      );
      expect(screen.getByRole('heading', { level: 1, name: 'Prüfergebnis veröffentlicht' })).toBeTruthy();
    });
  });
});
