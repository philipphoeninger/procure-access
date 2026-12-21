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
import { of } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { ContributorProfile } from '@app/features/identity/models/contributor-profile';
import { ContributorProfileApiService } from '@app/features/identity/services/api/contributor-profile-api.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ContributionCriteria, ContributionRequest } from '../../models/experience-report';
import { ProductIdentity } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { ExperienceReportPage } from './experience-report';
import { ExperienceReportLoad, ExperienceReportView } from './experience-report-load';

@Component({ selector: 'pa-test-page', template: '' })
class PageStub {}

/** The shell's outlet, in which the router opens S51. */
@Component({ selector: 'pa-test-outlet', imports: [RouterOutlet], template: '<router-outlet />' })
class Outlet {}

const PRODUCT: ProductIdentity = { id: 'prod-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH', hasPage: true };
const FORM: ExperienceReportView = {
  kind: 'form',
  product: PRODUCT,
  appTypes: [
    { id: 'web', name: 'Website oder Webanwendung', hint: null, excludedBy: [] },
    { id: 'mobileOpen', name: 'Mobile App', hint: null, excludedBy: [] },
  ],
};
const PROFILE: ContributorProfile = { id: 'cp-1', displayName: 'Lesewelt', kind: 'individual', createdAt: '2026-12-01T09:00:00Z' };
const RESULT = { softwareProductId: 'prod-1', entryId: 'e-9', versionNumber: 1, publishedAt: '2026-12-09T10:00:00Z' };
const ALL_LEVELS = ['fulfilled', 'slightRestriction', 'restriction', 'barrier', 'blockade', 'notApplicable'] as const;

function criteria(...ids: number[]): ContributionCriteria {
  return {
    release: 'T.1',
    criteria: ids.map((id) => ({
      criterionRevisionId: id,
      number: `9.${id}`,
      title: `Kriterium ${id}`,
      plainLanguageTitle: null,
      productPart: null,
      allowedValues: [...ALL_LEVELS],
    })),
  };
}

function problem(status: number, type: string, extra: Record<string, unknown> = {}): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { type: `https://procureaccess.example/problems/${type}`, status, ...extra } });
}

describe('ExperienceReportPage (S51, R-CTR-02, R-CTR-03)', () => {
  let contribute: ReturnType<typeof vi.fn>;
  let contributionCriteria: ReturnType<typeof vi.fn>;
  let setPageTitleState: ReturnType<typeof vi.fn>;
  let announce: ReturnType<typeof vi.fn>;
  let afterTitleAnnouncement: ReturnType<typeof vi.fn>;

  async function openPage(shown: ExperienceReportView = FORM, { profiles = [PROFILE] }: { profiles?: ContributorProfile[] } = {}) {
    contribute = vi.fn().mockResolvedValue(RESULT);
    contributionCriteria = vi.fn().mockReturnValue(of(criteria(1, 2)));
    setPageTitleState = vi.fn();
    announce = vi.fn().mockResolvedValue(undefined);
    afterTitleAnnouncement = vi.fn().mockResolvedValue(undefined);
    const load = new ExperienceReportLoad();
    load.view = shown;
    const rendered = await render(Outlet, {
      routes: [
        { path: 'produkte/:id/erfahrungsbericht', component: ExperienceReportPage, providers: [{ provide: ExperienceReportLoad, useValue: load }] },
        { path: '**', component: PageStub },
      ],
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState, afterTitleAnnouncement } },
        { provide: A11yAnnouncerService, useValue: { announce } },
        {
          provide: ProcureAccessStore,
          useValue: {
            incrementLoadingCount: vi.fn(),
            decrementLoadingCount: vi.fn(),
            session: () => ({ id: 'u1', email: 'ada@example.test' }),
            resendConfirmation: vi.fn(),
            signedIn: signal(true),
          },
        },
        { provide: BreakpointObserver, useValue: { observe: () => of({ matches: true }), isMatched: () => true } },
        { provide: ContributorProfileApiService, useValue: { mine: vi.fn().mockResolvedValue(profiles), create: vi.fn() } },
        { provide: DirectoryApiService, useValue: { contribute, contributionCriteria } },
        { provide: MatDialog, useValue: { open: vi.fn() } },
      ],
    });
    await TestBed.inject(Router).navigateByUrl('/produkte/prod-1/erfahrungsbericht');
    await settle(rendered.fixture);
    return rendered;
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

  async function type(element: HTMLElement, value: string, fixture: { whenStable(): Promise<unknown> }) {
    fireEvent.input(element, { target: { value } });
    await settle(fixture);
  }

  async function chooseAppType(name: string, fixture: { whenStable(): Promise<unknown> }) {
    await click(screen.getByRole('combobox', { name: /Wie haben Sie die Software genutzt\?/ }), fixture);
    await click(screen.getByRole('option', { name }), fixture);
  }

  /** The required parts: a profile, the narrative and the consent. */
  async function fillRequired(fixture: { whenStable(): Promise<unknown> }) {
    await click(screen.getByRole('radio', { name: /^Lesewelt/ }), fixture);
    await type(screen.getByRole('textbox', { name: 'Ihre Erfahrung' }), '  Das Formular lässt sich nur mit der Maus absenden.  ', fixture);
    await click(screen.getByRole('checkbox'), fixture);
  }

  const submitButton = () => screen.getByRole('button', { name: 'Erfahrungsbericht veröffentlichen' });
  const sent = () => contribute.mock.lastCall as [string, ContributionRequest];

  it('links to the search instead of S41 while the product has no page — one taken from a product request (S8-22a, P1 (a))', async () => {
    await openPage({ ...FORM, product: { ...PRODUCT, hasPage: false } });

    const path = screen.getByRole('navigation', { name: 'Sie sind hier' });
    expect(within(path).getAllByRole('link').map((link) => link.getAttribute('href'))).toEqual(['/produkte']);
    expect(within(path).getByText('BewerberPro')).toBeTruthy();
    expect(screen.getByRole('link', { name: 'Abbrechen' }).getAttribute('href')).toBe('/produkte');
    await expectNoAxeViolations();
  });

  it('INV:A11Y-09 shows the path, the H1, the fields with their questions as names and the consent with its hint', async () => {
    await openPage();

    const path = screen.getByRole('navigation', { name: 'Sie sind hier' });
    expect(within(path).getAllByRole('link').map((link) => link.getAttribute('href'))).toEqual(['/produkte', '/produkte/prod-1']);
    expect(within(path).getByText('Erfahrungsbericht').getAttribute('aria-current')).toBe('page');
    expect(screen.getByRole('heading', { level: 1, name: 'Erfahrungsbericht zu BewerberPro' })).toBeTruthy();
    expect(screen.getByText('Alle Felder ohne „(optional)“ müssen ausgefüllt werden.')).toBeTruthy();
    expect(screen.getByRole('group', { name: 'Veröffentlichen als' })).toBeTruthy();
    expect(screen.getByText(/^Angezeigt wird nur der Anzeigename des Profils/)).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Ihre Erfahrung' })).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Mit welchen Hilfsmitteln haben Sie die Software genutzt? (optional)' })).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Welche Version der Software haben Sie genutzt? (optional)' })).toBeTruthy();
    expect(screen.getByRole('button', { name: 'Zusätzlich einzelne Kriterien einschätzen' }).getAttribute('aria-expanded')).toBe('false');
    const consent = screen.getByRole('checkbox', { name: /^Ich willige ein, dass mein Bericht/ });
    expect(consent.getAttribute('aria-describedby')).toContain('pa-report-consent-hint');
    expect(screen.getByRole('link', { name: 'Abbrechen' }).getAttribute('href')).toBe('/produkte/prod-1');
    expect(screen.queryByText(/^Um einen Bericht zu veröffentlichen/)).toBeNull();
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { product: 'BewerberPro' }, error: false });
    expect(contributionCriteria).not.toHaveBeenCalled();
    await expectNoAxeViolations();
  });

  it('without a profile shows `contribute.report.noProfile` above „Neues Beitragsprofil anlegen“', async () => {
    await openPage(FORM, { profiles: [] });

    expect(screen.getByText(/^Um einen Bericht zu veröffentlichen, legen Sie zuerst ein Beitragsprofil an\./)).toBeTruthy();
    expect(screen.getByRole('button', { name: 'Neues Beitragsprofil anlegen' })).toBeTruthy();
  });

  it('shows „Seite nicht gefunden“ for a product that is not in the directory', async () => {
    await openPage({ kind: 'notFound' });

    expect(screen.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeTruthy();
    expect(screen.queryByRole('button', { name: 'Erfahrungsbericht veröffentlichen' })).toBeNull();
  });

  it('INV:API-02 checks on submit: the summary with the profile, the narrative and the consent takes the focus; nothing is sent', async () => {
    const { fixture } = await openPage();

    await click(submitButton(), fixture);

    const summary = screen.getByRole('heading', { level: 2, name: /3 Angaben müssen noch korrigiert werden/ }).closest('pa-notice')!;
    expect(within(summary as HTMLElement).getAllByRole('link').map((link) => link.textContent?.trim())).toEqual([
      'Veröffentlichen als: Bitte wählen Sie eine Option.',
      'Ihre Erfahrung: Bitte beschreiben Sie Ihre Erfahrung. Ein oder zwei Sätze genügen.',
      'Bitte willigen Sie in die Veröffentlichung ein. Ohne Einwilligung können wir den Bericht nicht veröffentlichen.',
    ]);
    expect(summary.contains(document.activeElement)).toBe(true);
    const consentError = screen.getAllByText(/^Bitte willigen Sie in die Veröffentlichung ein\./).find((element) => element.tagName === 'P')!;
    expect(screen.getByRole('checkbox').getAttribute('aria-describedby')).toContain(consentError.id);
    expect(setPageTitleState).toHaveBeenLastCalledWith({ params: { product: 'BewerberPro' }, error: true });
    expect(contribute).not.toHaveBeenCalled();
    await expectNoAxeViolations();
  });

  it('refuses a narrative over 5 000 characters with `errors.field.maxLength`', async () => {
    const { fixture } = await openPage();
    await fillRequired(fixture);
    await type(screen.getByRole('textbox', { name: 'Ihre Erfahrung' }), 'x'.repeat(5001), fixture);

    await click(submitButton(), fixture);

    expect(
      screen.getByRole('link', { name: 'Ihre Erfahrung: Bitte kürzen Sie den Text auf höchstens 5000 Zeichen. Derzeit sind es 5001.' }),
    ).toBeTruthy();
    expect(contribute).not.toHaveBeenCalled();
  });

  it('INV:PRV-09 INV:PUB-16 sends the report with the consent-text version and one request id, then opens S41 and announces the thanks', async () => {
    const { fixture } = await openPage();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl');
    await fillRequired(fixture);
    await type(screen.getByRole('textbox', { name: /^Mit welchen Hilfsmitteln/ }), '  Screenreader (NVDA) ', fixture);
    await chooseAppType('Website oder Webanwendung', fixture);

    await click(submitButton(), fixture);

    const [productId, body] = sent();
    expect(productId).toBe('prod-1');
    const { clientRequestId, ...rest } = body;
    expect(clientRequestId).toMatch(/^[0-9a-f-]{36}$/);
    expect(rest).toEqual({
      contributorProfileId: 'cp-1',
      narrative: 'Das Formular lässt sich nur mit der Maus absenden.',
      assistiveTechnologyContext: 'Screenreader (NVDA)',
      productVersionUsed: undefined,
      context: { appTypeIds: ['web'] },
      consent: { given: true, textVersion: '2026-1' },
    });
    const [url, extras] = navigate.mock.lastCall as [string, { state?: unknown }];
    expect(url).toBe('/produkte/prod-1');
    expect(extras.state).toEqual({ reportPublished: true });
    expect(announce).toHaveBeenCalledWith('contribute.report.success', { product: 'BewerberPro' });
    // After S41's title is in the live region, so the title does not replace the thanks (S8-16b)
    expect(afterTitleAnnouncement.mock.invocationCallOrder[0]).toBeLessThan(announce.mock.invocationCallOrder.at(-1)!);
  });

  it('INV:CAT-15 reads the offered criteria when the list opens and again for other app types; sends only assessed ones', async () => {
    const { fixture } = await openPage();
    const toggle = screen.getByRole('button', { name: 'Zusätzlich einzelne Kriterien einschätzen' });

    await click(toggle, fixture);
    expect(toggle.getAttribute('aria-expanded')).toBe('true');
    expect(contributionCriteria).toHaveBeenLastCalledWith([]);
    await click(within(screen.getByRole('group', { name: 'Kriterium 2' })).getByRole('radio', { name: 'Barriere' }), fixture);
    await click(within(screen.getByRole('group', { name: 'Kriterium 1' })).getByRole('radio', { name: 'Erfüllt' }), fixture);

    // Web offers criterion 2 only: the assessment of criterion 1 goes, the count is announced
    contributionCriteria.mockReturnValue(of(criteria(2)));
    await chooseAppType('Website oder Webanwendung', fixture);
    expect(contributionCriteria).toHaveBeenLastCalledWith(['web']);
    expect(screen.queryByRole('group', { name: 'Kriterium 1' })).toBeNull();
    expect(announce).toHaveBeenLastCalledWith('common.results.shown.one', { count: 1 }, { throttleMs: 1000, throttleKey: 'common.results.shown' });

    await fillRequired(fixture);
    await click(submitButton(), fixture);
    expect(sent()[1].assessments).toEqual([{ criterionRevisionId: 2, value: 'barrier' }]);
  });

  it('INV:PRV-09 shows `consent-required` at the checkbox and in the summary', async () => {
    const { fixture } = await openPage();
    await fillRequired(fixture);
    contribute.mockRejectedValue(problem(422, 'consent-required', { errors: { consent: ['Die Einwilligung fehlt.'] } }));

    await click(submitButton(), fixture);

    expect(screen.getByRole('link', { name: /^Bitte willigen Sie in die Veröffentlichung ein\./ })).toBeTruthy();
    expect(screen.getAllByText(/^Bitte willigen Sie in die Veröffentlichung ein\./)).toHaveLength(2);
  });

  it('INV:API-02 INV:A11Y-01 puts the server\'s field errors at their fields in German, never its English sentences (#587); an assessment\'s error is a line without a link', async () => {
    const { fixture } = await openPage();
    await fillRequired(fixture);
    // The server's sentences as SPEC §8.23's endpoint answers them (protocol S9-03 §2)
    const english = {
      narrative: ['At most 5000 characters.'],
      'consent.textVersion': ["The consent must name the version of the consent text shown now ('2026-2'). Load the form again."],
      'assessments[0].value': ['The criterion does not allow this value for the stated app types.'],
    };
    contribute.mockRejectedValue(problem(400, 'validation', { errors: english }));

    await click(submitButton(), fixture);

    const current = 'Das Formular lässt sich nur mit der Maus absenden.'.length;
    expect(screen.getByRole('link', { name: `Ihre Erfahrung: Bitte kürzen Sie den Text auf höchstens 5000 Zeichen. Derzeit sind es ${current}.` })).toBeTruthy();
    expect(screen.getByRole('link', { name: /^Der Text der Einwilligung wurde inzwischen geändert\./ })).toBeTruthy();
    const summary = screen.getByRole('heading', { level: 2, name: /3 Angaben müssen noch korrigiert werden/ }).closest('pa-notice') as HTMLElement;
    expect(within(summary).getByText('Eine Angabe wurde nicht angenommen. Bitte prüfen Sie Ihre Eingaben.').closest('a')).toBeNull();
    expect(screen.getByRole('textbox', { name: 'Ihre Erfahrung' }).getAttribute('aria-invalid')).toBe('true');
    for (const sentence of Object.values(english).flat()) expect(document.body.textContent).not.toContain(sentence);
  });

  it('INV:API-05 shows the rate limit with its minutes in the error notice, focused', async () => {
    const { fixture } = await openPage();
    await fillRequired(fixture);
    contribute.mockRejectedValue(problem(429, 'rate-limit', { retryAfterMinutes: 60 }));

    await click(submitButton(), fixture);

    const notice = screen.getByText('Bericht nicht veröffentlicht').closest('pa-notice') as HTMLElement;
    expect(within(notice).getByText(/Bitte warten Sie 60 Minuten/)).toBeTruthy();
    expect(document.activeElement?.contains(notice)).toBe(true);
  });

  it('INV:SEC-10 shows the notice of an unconfirmed address, focused, and keeps the input', async () => {
    const { fixture } = await openPage();
    await fillRequired(fixture);
    contribute.mockRejectedValue(problem(403, 'email-unconfirmed'));

    await click(submitButton(), fixture);

    expect(document.activeElement?.querySelector('pa-confirm-required-notice')).toBeTruthy();
    expect(screen.getByRole<HTMLTextAreaElement>('textbox', { name: 'Ihre Erfahrung' }).value).toContain('nur mit der Maus');
  });

  it('INV:PUB-06 sends the same request id again, and a new one after `request-conflict`', async () => {
    const { fixture } = await openPage();
    await fillRequired(fixture);
    contribute.mockRejectedValueOnce(problem(403, 'antiforgery'));

    await click(submitButton(), fixture);
    const notice = screen.getByText('Bericht nicht veröffentlicht').closest('pa-notice') as HTMLElement;
    expect(within(notice).getByText(/^Ihre Aktion wurde aus Sicherheitsgründen nicht ausgeführt\./)).toBeTruthy();
    const first = sent()[1].clientRequestId;
    contribute.mockRejectedValueOnce(problem(409, 'request-conflict'));
    await click(submitButton(), fixture);
    expect(sent()[1].clientRequestId).toBe(first);

    await click(submitButton(), fixture);
    expect(sent()[1].clientRequestId).not.toBe(first);
  });
});
