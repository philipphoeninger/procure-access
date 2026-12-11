// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { BreakpointObserver } from '@angular/cdk/layout';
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
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ProductIdentityMatch } from '../../models/directory';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { VendorPublicationPage } from './vendor-publication';
import { VendorPublicationLoad, VendorPublicationView } from './vendor-publication-load';

@Component({ selector: 'pa-test-page', template: '' })
class PageStub {}

/** The shell's outlet, in which the router opens S55. */
@Component({ selector: 'pa-test-outlet', imports: [RouterOutlet], template: '<router-outlet />' })
class Outlet {}

const HR = { layer: 'useCase' as const, id: 'hr', name: 'HR' };

function form(options: FilterOptionsLayers = filterOptions(), hasVendorProfile = true): VendorPublicationView {
  return { kind: 'form', options, hasVendorProfile };
}

const MATCH: ProductIdentityMatch = { id: 'p-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH', websiteUrl: 'https://bewerberpro.example' };
const VENDOR_PROFILE: ContributorProfile = { id: 'cp-9', displayName: 'Beispiel Software', kind: 'vendor', createdAt: '2026-12-10T09:00:00Z' };

function criterion(revisionId: number, productPart: string | null): Criterion {
  return catalogCriterion(`K${revisionId}`, 'A', null, { revisionId, number: `9.${revisionId}`, title: `Kriterium ${revisionId}`, plainLanguage: null, productPart, allowedRatings: ['fulfilled', 'barrier'] });
}

const CRITERIA: CriteriaResponse = { release: 'T.1', criteria: [criterion(1, null), criterion(2, 'video')], appTypesWithoutCriteria: [] };

type Fixture = { whenStable(): Promise<unknown> };

describe('VendorPublicationPage (S55 steps 1 – 3, R-VEN-01 – R-VEN-04)', () => {
  let setPageTitleState: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;
  let identityMatches: ReturnType<typeof vi.fn>;
  let getFilterOptions: ReturnType<typeof vi.fn>;
  let getCriteria: ReturnType<typeof vi.fn>;
  let dialogOpen: ReturnType<typeof vi.fn>;

  async function openPage(
    view: VendorPublicationView = form(),
    {
      wide = true,
      matches = [],
      options = () => filterOptions(),
    }: { wide?: boolean; matches?: ProductIdentityMatch[]; options?: (useCase?: string) => FilterOptionsLayers } = {},
  ) {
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
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        { provide: ProcureAccessStore, useValue: { incrementLoadingCount: vi.fn(), decrementLoadingCount: vi.fn(), signedIn: signal(true) } },
        { provide: BreakpointObserver, useValue: { observe: () => of({ matches: wide }), isMatched: () => wide } },
        { provide: ContributorProfileApiService, useValue: { mine: vi.fn().mockResolvedValue([]), create: vi.fn() } },
        { provide: DirectoryApiService, useValue: { identityMatches } },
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

  it('INV:CFG-02 a chosen use case excludes app types with their reason and unticks a ticked one; its chip has a named remove button', async () => {
    const options = (useCase?: string) => (useCase === 'hr' ? excluded(filterOptions(), 'appTypes', 'document', HR) : filterOptions());
    const { fixture } = await openPage(form(), { options });

    await click(screen.getByRole('checkbox', { name: 'Document' }), fixture);
    expect(screen.getByRole<HTMLInputElement>('checkbox', { name: 'Document' }).checked).toBe(true);

    const useCases = screen.getByRole('combobox', { name: 'Für welche Verwendungszwecke ist das Produkt gedacht? (optional)' });
    fireEvent.focusIn(useCases);
    await type(useCases, 'H', fixture);
    await click(screen.getByRole('option', { name: 'HR' }), fixture);

    expect(getFilterOptions).toHaveBeenLastCalledWith({ useCase: 'hr', appTypeIds: [], productPartIds: [] });
    const document_ = screen.getByRole<HTMLInputElement>('checkbox', { name: 'Document' });
    expect(document_.checked).toBe(false);
    expect(document_.getAttribute('aria-disabled')).toBe('true');
    expect(screen.getByText('Passt nicht zum Verwendungszweck HR')).toBeTruthy();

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

  it('„Ohne Kriterien weiter“ and „Weiter“ lead to step 4, which shows its heading, its intro and only „Zurück“ (S8-20 follows)', async () => {
    const { fixture } = await openPage();
    await completeStep1(fixture);
    await completeStep2(fixture);

    await click(screen.getByRole('button', { name: 'Ohne Kriterien weiter' }), fixture);

    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 2, name: 'Zustimmung' }));
    expect(screen.getByText('Prüfergebnisse dürfen nur mit Zustimmung der Stelle veröffentlicht werden, die die Prüfung beauftragt hat.')).toBeTruthy();
    expect(screen.queryByRole('button', { name: 'Weiter' })).toBeNull();
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { n: 4, step: 'Zustimmung' }, error: false });

    await click(screen.getByRole('button', { name: 'Zurück' }), fixture);
    await click(screen.getByRole('button', { name: 'Weiter' }), fixture);
    expect(screen.getByRole('heading', { level: 2, name: 'Zustimmung' })).toBeTruthy();
  });
});
