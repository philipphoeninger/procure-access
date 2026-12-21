// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, type Page } from '@playwright/test';
import { chooseFirstOption } from './combobox';
import { E2E_ORGANIZATION } from './users';

/**
 * The shared helpers of the reflow specs `e2e/reflow/<area>.spec.ts` (A11Y-09; S2-18, R-SHL-10, WCAG
 * 1.4.10): at 320 × 256 CSS px, which is a 1280 × 1024 window at 400 % zoom, no page scrolls
 * sideways and every link and button lies inside the viewport. Until S9-07 the specs were one file,
 * `e2e/shell/reflow.spec.ts`; each spec now names the pages of its area and the task that added them.
 * The legacy screens are checked by hand until they are rebuilt (protocol S2-18). A rebuilt screen
 * joins the reflow spec of its area in its step (TESTING V87).
 *
 * Every test also runs axe in both appearances on one of its states, the one that adds most to
 * what the other tests check (A11Y-01, A11Y-08; S7-19, owner decision O-S7-13 (b)), so every page
 * of the reflow specs has axe in the dark appearance at 400 % zoom.
 *
 * The width is compared with the set viewport, not with the document: mobile browsers widen the
 * layout viewport to fit content that is too wide, so the document alone would hide the overflow.
 */
export const ZOOM_400 = { width: 320, height: 256 };

/**
 * `scrollingTabBars`: links inside a `mat-tab-nav-bar` that scrolls itself are not counted — the
 * tabs of S34 do not fit at 320 px and scroll inside their bar, never the page (Figma S34-M note,
 * TESTING V356); the test checks instead that the selected tab is scrolled into view.
 */
export async function expectReflow(page: Page, { scrollingTabBars = false } = {}): Promise<void> {
  const tooWide = () =>
    page.evaluate(([width, exemptTabs]) => {
      const pageWidth = Math.max(document.documentElement.scrollWidth, document.body.scrollWidth);
      const outside = [...document.querySelectorAll<HTMLElement>('a[href], button')]
        // The closed compact menu is hidden off-screen (`visibility: hidden`), so it does not count.
        .filter((element) => element.checkVisibility() && getComputedStyle(element).visibility === 'visible')
        .filter((element) => !(exemptTabs && element.closest('.mat-mdc-tab-link-container')))
        .filter((element) => {
          const box = element.getBoundingClientRect();
          return box.left < 0 || box.right > width;
        })
        .map((element) => element.textContent?.trim() || element.tagName);
      return { pageWidth: pageWidth > width ? pageWidth : 0, outside };
    }, [ZOOM_400.width, scrollingTabBars] as const);
  await expect.poll(tooWide).toEqual({ pageWidth: 0, outside: [] });
}

/**
 * No label of a form field in `main` is cut off (#586; CLAUDE §9 „no truncation“, Handoff §2.2
 * „Forms“): Material draws the label of an outlined field on one line and ends it with „…“ when it
 * does not fit — inside the empty field and in the notch of the border. Returns the cut labels'
 * texts through the poll, so a failure names them.
 */
export async function expectNoCutLabels(page: Page): Promise<void> {
  const cut = () =>
    page.evaluate(() =>
      [...document.querySelectorAll<HTMLElement>('main .mdc-floating-label')]
        .filter((label) => label.checkVisibility())
        .filter((label) => label.scrollWidth > label.clientWidth)
        .map((label) => label.textContent?.trim() ?? ''),
    );
  await expect.poll(cut).toEqual([]);
}

export const combobox = (page: Page) => page.getByRole('combobox', { name: 'Verwendungszweck' });

/** Types into the combobox and takes the first matching use case by keyboard. */
export async function chooseUseCase(page: Page, typed: string, name: string): Promise<void> {
  await combobox(page).focus();
  await page.keyboard.type(typed);
  await chooseFirstOption(page, combobox(page), name);
}

export async function next(page: Page, heading: string | RegExp): Promise<void> {
  await page.getByRole('button', { name: 'Weiter' }).click();
  await expect(page.getByRole('heading', { level: 2, name: heading })).toBeFocused();
}

/** S10 steps 1–3 on the test release T.1 with HR-Anwendung, Website oder Webanwendung and Audio; ends on step 4. */
export async function toStep4(page: Page): Promise<void> {
  await page.goto('/kriterien');
  await chooseUseCase(page, 'HR', 'HR-Anwendung');
  await next(page, 'Was möchten Sie beschaffen?');
  await page.getByRole('checkbox', { name: 'Website oder Webanwendung', exact: true }).press('Space');
  await next(page, 'Welche Funktionen hat das Produkt?');
  await page.getByRole('checkbox', { name: 'Audio', exact: true }).press('Space');
  await next(page, /Soll das Produkt nach einem bestimmten Verfahren geprüft sein/);
}

/**
 * Answers a project with its copy of a list and one product of it (S33, S34, S34a), so the seeded
 * organisation stays unchanged (owner decision S5-16 7a); the criteria come from T.1. `candidate`
 * changes the product's answer.
 */
export async function routeCandidate(page: Page, candidate: Record<string, unknown> = {}): Promise<{ projectId: string; candidateId: string }> {
  const projectId = '0e2e0000-0000-4000-8000-0000000000c1';
  const candidateId = '0e2e0000-0000-4000-8000-0000000000c2';
  const listId = '0e2e0000-0000-4000-8000-0000000000c3';
  const projectName = 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke';
  const listName = 'Kriterienliste für die Fachanwendung der Personalverwaltung mit einem langen Namen';
  // The client keeps the ETag of a project, a candidate and a saved list and refuses an answer without one (API-03, S6-20).
  await page.route(`**/api/v1/projects/${projectId}`, (route) =>
    route.fulfill({
      status: 200,
      headers: { ETag: '"1-1"' },
      json: {
        id: projectId,
        organizationId: E2E_ORGANIZATION.id,
        name: projectName,
        status: 'open',
        productCount: 1,
        createdAt: '2026-11-18T09:00:00Z',
        modifiedAt: '2026-11-18T09:00:00Z',
        criteriaList: { id: listId, name: listName, releaseVersion: 'T.1' },
        criteriaListLocked: false,
        candidates: [],
      },
    }),
  );
  await page.route(`**/api/v1/candidates/${candidateId}`, (route) =>
    route.fulfill({
      status: 200,
      headers: { ETag: '"1-1"' },
      json: {
        id: candidateId,
        projectId,
        organizationId: E2E_ORGANIZATION.id,
        name: 'Bewerbermanagementsystem mit Stellenausschreibung und Terminplanung',
        vendor: 'Beispiel Software Gesellschaft mit beschränkter Haftung',
        website: 'https://www.beispiel-software.de/produkte/bewerbermanagement/barrierefreiheit',
        functionalSummary: 'Bewerbermanagement, Stellenausschreibungen, Terminplanung',
        testStatus: 'unknown',
        privateSection: { contactNotes: 'Frau Beispiel, Vertrieb – vertrieb@beispiel-software.de', internalNotes: 'Demo vereinbart.' },
        testEvidences: [],
        createdAt: '2026-11-18T09:00:00Z',
        modifiedAt: '2026-11-18T09:00:00Z',
        progress: { done: 36, total: 146 },
        fulfillment: { fulfilled: 22, slightRestriction: 3, restriction: 6, barrier: 2, blockade: 1, notApplicable: 2, unknown: 110 },
        // The server always names the link, null without one; S35 skips step 1 for anything else (SPEC §8.32)
        directoryProduct: null,
        ...candidate,
      },
    }),
  );
  await page.route(`**/api/v1/configurations/${listId}`, (route) =>
    route.fulfill({
      status: 200,
      headers: { ETag: '"1-1"' },
      json: {
        id: listId,
        organizationId: E2E_ORGANIZATION.id,
        name: listName,
        releaseVersion: 'T.1',
        createdAt: '2026-11-18T09:00:00Z',
        modifiedAt: '2026-11-18T09:00:00Z',
        procurementProjectId: projectId,
        selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base', 'audio'], testTypeIds: [] },
        criteria: [],
      },
    }),
  );
  // S34b (S6-19): long titles, a note, the union note and two derived rows
  const levels = ['fulfilled', 'slightRestriction', 'restriction', 'barrier', 'blockade', 'notApplicable'];
  await page.route(`**/api/v1/candidates/${candidateId}/assessments`, (route) =>
    route.fulfill({
      status: 200,
      json: {
        candidateId,
        releaseVersion: 'T.1',
        ratingsFromSeveralProcedures: true,
        progress: { done: 1, total: 2 },
        criteria: [
          {
            criterionRevisionId: 1,
            number: '11.2.1.1',
            title: 'Tastaturbedienbarkeit',
            plainLanguageTitle: 'Formulare und Bedienelemente der Bewerbungsverwaltung lassen sich vollständig mit der Tastatur bedienen',
            productPart: null,
            allowedRatings: levels.slice(0, 5),
            value: 'slightRestriction',
            note: 'Eigener Test mit der Tastatur und dem Bildschirmleseprogramm NVDA in der Version 2026.1 unter Windows 11',
          },
          {
            criterionRevisionId: 2,
            number: '11.1.4.4',
            title: 'Fehlermeldungen werden dem betroffenen Eingabefeld zugeordnet und vom Bildschirmleseprogramm vorgelesen',
            plainLanguageTitle: null,
            productPart: null,
            allowedRatings: levels,
            value: 'unknown',
            note: null,
          },
        ],
        procedureAnswers: [
          { criterionRevisionId: 3, testTypeId: 'softwareTest', title: 'Geprüft nach BIT inklusiv Software-Test', answer: 'yes' },
          { criterionRevisionId: 4, testTypeId: 'bikWeb', title: 'Geprüft nach BIK BITV-Test (Web)', answer: 'notStated' },
        ],
      },
    }),
  );
  return { projectId, candidateId };
}
