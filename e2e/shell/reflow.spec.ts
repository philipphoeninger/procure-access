// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { SessionClock } from '../support/clock';
import { chooseFirstOption } from '../support/combobox';
import { expireSessionOnce, signInThroughApi } from '../support/session';
import { OFFICE_PRODUCT } from '../support/directory';
import { CONFIRMED_USER, E2E_ORGANIZATION, ORG_OWNER, ORG_READER, TEST_USER_PASSWORD } from '../support/users';

/**
 * Reflow of the shell pages (A11Y-09; S2-18, R-SHL-10, WCAG 1.4.10): at 320 × 256 CSS px, which is a
 * 1280 × 1024 window at 400 % zoom, no page scrolls sideways and every link and button lies
 * inside the viewport. Covers the pages of the new shell and the rebuilt screens: S10 since S4-13,
 * S11 with its summary, notices, detail panel and action bar since S4-18a, the export dialog S13
 * (full screen below 600 px, S13-M) since S4-21b, the sign-in page S01 (#170 L1) and the login
 * overlay since S5-09, the registration S02 and its confirmation pages since S5-12b, the password reset
 * S03 with both steps since S5-13b, the organisation pages S20 and S21 (with the error summary, the
 * last-Owner notice and the confirmation dialog) since S5-16b, S21's open invitations and invite form
 * and the page of an invitation link since S5-17b, the signed-in compact menu with the organisation
 * switch since S5-18, the save dialog S12 with its error summary, the saved lists S14 and a saved list
 * since S5-20b; since S5-21b the saved list editable for its Owner (filter row and action bar) and
 * the delete dialog of S14; the settings page S60 since S5-26; the account page S61 with its dialog and refusal notice since
 * S5-28b; the session warning since S5-30; the open rating legend on S11, a saved list and S16 since
 * S5-31; the project list S30 and the create dialog S31 since S6-13; the product form S33 and S34
 * Überblick with its tabs since S6-16; the project overview S32 with its menu and the dialog „Projekt
 * bearbeiten“ since S6-14; the evidence tab S34a since S6-17; the assessment tab S34b since S6-19; the conflict dialog S37 over „Projekt bearbeiten“ since S6-21a; S34a and S34b read only for a Reader since S6-22. S32's dialog „Kriterienliste ersetzen“ with its warning since S7-07; S32's dialog „Produkt aus dem Verzeichnis übernehmen“ and S41's chooser „Zu welchem Projekt hinzufügen?“, each with its error notice, since S8-21b. The directory search S40 with its open disclosure, results and paginator since S7-26; the product page S41 with an open card since S7-28b; the entry detail S42 with its list per criterion since S7-29; the contributor profile S50 with its error summary since S8-12; the experience report S51 with its criteria list and the product request S52, each with its error summary, since S8-16; the publication S35 (blocked, steps 1, 2 and 4) since S8-14; S34 with its entry, the withdrawal S36 with its error notice and S35 updating (step 3) since S8-15; „Meine Beiträge“ S53 with its three kinds, a withdrawn item and S36 with the note of a report since S8-18b. „Prüfergebnis veröffentlichen“ S55 without a vendor profile and its steps 1 – 3 (with the error summaries of steps 1 and 2) since S8-19; its step 4 with the error summary, step 5 with the preview and the success since S8-20. The administration S81 with the dialog „Ablehnen“ and the merge confirmation since S8-23. The legacy screens are
 * checked by hand until they are rebuilt (protocol S2-18). A rebuilt screen joins this list in its
 * step (TESTING V87).
 *
 * Every test also runs axe in both appearances on one of its states, the one that adds most to
 * what the other tests check (A11Y-01, A11Y-08; S7-19, owner decision O-S7-13 (b)), so every page
 * of this list has axe in the dark appearance at 400 % zoom.
 *
 * The width is compared with the set viewport, not with the document: mobile browsers widen the
 * layout viewport to fit content that is too wide, so the document alone would hide the overflow.
 */
const ZOOM_400 = { width: 320, height: 256 };

/**
 * `scrollingTabBars`: links inside a `mat-tab-nav-bar` that scrolls itself are not counted — the
 * tabs of S34 do not fit at 320 px and scroll inside their bar, never the page (Figma S34-M note,
 * TESTING V356); the test checks instead that the selected tab is scrolled into view.
 */
async function expectReflow(page: Page, { scrollingTabBars = false } = {}): Promise<void> {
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

const combobox = (page: Page) => page.getByRole('combobox', { name: 'Verwendungszweck' });

/** Types into the combobox and takes the first matching use case by keyboard. */
async function chooseUseCase(page: Page, typed: string, name: string): Promise<void> {
  await combobox(page).focus();
  await page.keyboard.type(typed);
  await chooseFirstOption(page, combobox(page), name);
}

async function next(page: Page, heading: string | RegExp): Promise<void> {
  await page.getByRole('button', { name: 'Weiter' }).click();
  await expect(page.getByRole('heading', { level: 2, name: heading })).toBeFocused();
}

/** S10 steps 1–3 on the test release T.1 with HR-Anwendung, Website oder Webanwendung and Audio; ends on step 4. */
async function toStep4(page: Page): Promise<void> {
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
async function routeCandidate(page: Page, candidate: Record<string, unknown> = {}): Promise<{ projectId: string; candidateId: string }> {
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

test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
  });

  for (const [path, heading] of [
    ['/', 'Barrierefreie Software beschaffen – Schritt für Schritt'],
    ['/gibt-es-nicht', 'Seite nicht gefunden'],
    ['/unauthorized', 'Kein Zugriff'],
    ['/error', 'Etwas ist schiefgelaufen'],
    ['/impressum', 'Impressum'],
    // Both H1s carry a soft hyphen (U94): match the part before it (Playwright matches a substring).
    ['/datenschutz', 'Datenschutz'],
    ['/barrierefreiheit', 'Erklärung zur Barriere'],
    ['/registrieren', 'Konto erstellen'],
    // Without a token the page shows its „invalid“ result and sends nothing (S5-12b)
    ['/registrieren/bestaetigen', 'Link nicht mehr gültig'],
    ['/passwort', 'Passwort zurücksetzen'],
    // Without a token in memory the new-password step shows „Link nicht mehr gültig“ (S5-13b)
    ['/passwort/neu', 'Link nicht mehr gültig'],
  ] as const) {
    test(`${path} („${heading}“) needs no horizontal scrolling`, async ({ page }, testInfo) => {
      await page.goto(path);
      await expect(page.getByRole('heading', { level: 1, name: heading })).toBeVisible();

      await expectReflow(page);
      await expectNoAxeViolations(page, testInfo, `${path} at 320 px`);
    });
  }

  test('the open compact menu needs no horizontal scrolling and reaches every item', async ({ page }, testInfo) => {
    await page.goto('/');
    await page.getByRole('button', { name: 'Menü', exact: true }).click();

    const nav = page.getByRole('navigation', { name: 'Hauptnavigation' });
    await expect(nav.getByRole('link', { name: 'Kriterien' })).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'open compact menu at 320 px');
    // 256 px are too low for all items: the menu scrolls vertically, so each one can be reached.
    for (const item of [
      nav.getByRole('link', { name: 'Kriterien' }),
      nav.getByRole('link', { name: 'Produkte' }),
      // „Anmelden“ follows the navigation in the menu, outside the nav landmark.
      page.getByRole('button', { name: 'Anmelden' }),
    ]) {
      await item.scrollIntoViewIfNeeded();
      await expect(item).toBeInViewport();
    }
  });

  test('the open compact menu signed in, with the organisation switch, needs no horizontal scrolling and reaches every item', async ({ page }, testInfo) => {
    // Two memberships with long names, answered here: the seeded organisation stays as it is (S5-16 7a)
    await page.route('**/api/v1/organizations', (route) =>
      route.fulfill({
        status: 200,
        json: [
          { id: E2E_ORGANIZATION.id, name: E2E_ORGANIZATION.name, type: 'publicBody', role: 'owner' },
          { id: 'reflow', name: 'Landesamt für Informationstechnik und Barrierefreiheitsüberwachung', type: 'publicBody', role: 'reader' },
        ],
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto('/');
    await page.getByRole('button', { name: 'Menü', exact: true }).click();

    const drawer = page.getByRole('dialog', { name: 'Menü' });
    const switchList = drawer.getByRole('list', { name: 'Organisation wechseln' });
    await expect(switchList.getByRole('button')).toHaveCount(2);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'open compact menu signed in with the organisation switch at 320 px');
    for (const item of [
      drawer.getByRole('link', { name: 'Projekte' }),
      ...(await switchList.getByRole('button').all()),
      drawer.getByRole('link', { name: 'Konto' }),
      drawer.getByRole('link', { name: 'Organisation', exact: true }),
      drawer.getByRole('link', { name: 'Einstellungen' }),
      drawer.getByRole('button', { name: 'Abmelden' }),
    ]) {
      await item.scrollIntoViewIfNeeded();
      await expect(item).toBeInViewport();
    }
  });

  test('the offline notice needs no horizontal scrolling', async ({ page }, testInfo) => {
    // As in start-and-error-pages.spec.ts: the app is loaded first, then the server stops answering.
    await page.goto('/');
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    await page.route('**/api/**', (route) => route.abort('internetdisconnected'));
    await page.getByRole('button', { name: 'Menü', exact: true }).click();
    await page.getByRole('navigation', { name: 'Hauptnavigation' }).getByRole('link', { name: 'Kriterien' }).click();
    // S10 has a status region of its own (reset notice), so the notice is found by its text.
    await expect(page.getByRole('main').getByRole('status').filter({ hasText: 'Keine Verbindung zum Server' })).toBeVisible();

    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'offline notice at 320 px');
  });

  test('S10 step 1 with the use-case list open needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.goto('/kriterien');
    await expect(page.getByRole('heading', { level: 1, name: 'Kriterien zusammenstellen' })).toBeVisible();
    await combobox(page).focus();
    await expect(page.getByRole('listbox').getByRole('option', { name: 'HR-Anwendung' })).toBeVisible();

    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S10 step 1 with the use-case list open at 320 px');
  });

  test('S10 step 4 with „Bisherige Auswahl“ and the reset notice on step 1 need no horizontal scrolling', async ({ page }, testInfo) => {
    await toStep4(page);
    await expect(page.getByRole('button', { name: 'Ändern' })).toHaveCount(3);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S10 step 4 with „Bisherige Auswahl“ at 320 px');

    await page.getByRole('button', { name: 'Ändern', description: 'Verwendungszweck: HR-Anwendung', exact: true }).click();
    await combobox(page).fill('');
    await chooseUseCase(page, 'Report', 'Reporting-Anwendung');
    await expect(page.getByRole('main').getByRole('status').filter({ hasText: 'Auswahl zurückgesetzt' })).toBeVisible();

    await expectReflow(page);
  });

  test('S11 with summary, notices, an open detail panel, the open rating legend and the action bar needs no horizontal scrolling', async ({ page }, testInfo) => {
    await toStep4(page);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Ihre Kriterienliste' })).toBeFocused();
    await expect(page.getByRole('button', { name: 'Liste exportieren' })).toBeVisible();
    await expectReflow(page);

    await page.getByRole('button', { name: 'Details anzeigen' }).first().click();
    await expect(page.getByRole('heading', { level: 3, name: 'Warum diese Priorität?' }).first()).toBeVisible();
    await expectReflow(page);

    await page.locator('pa-rating-legend button').click();
    await expect(page.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S11 with an open detail panel and the open rating legend at 320 px');
  });

  test('S12 with the error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only submitted empty and cancelled: the seeded organisation stays unchanged (owner decision S5-16 7a)
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await toStep4(page);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Ihre Kriterienliste' })).toBeFocused();
    await page.getByRole('button', { name: 'Liste speichern' }).click();
    const dialog = page.getByRole('dialog', { name: 'Kriterienliste speichern' });
    await expect(dialog.getByRole('textbox', { name: 'Name der Liste' })).toBeFocused();
    await expectReflow(page);

    await dialog.getByRole('button', { name: 'Liste speichern' }).click();
    await expect(dialog.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S12 with the error summary at 320 px');
    await dialog.getByRole('button', { name: 'Abbrechen' }).click();
  });

  test('S14 with lists and its delete dialog needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The lists are answered here: the seeded organisation stays unchanged (owner decision S5-16 7a)
    await page.route(`**/api/v1/configurations?organizationId=${E2E_ORGANIZATION.id}`, (route) =>
      route.fulfill({
        status: 200,
        json: [
          {
            id: '0e2e0000-0000-4000-8000-0000000000a1',
            name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
            releaseVersion: 'T.1',
            createdAt: '2026-11-16T09:00:00Z',
            modifiedAt: '2026-11-16T09:00:00Z',
          },
          { id: '0e2e0000-0000-4000-8000-0000000000a2', name: 'Zeiterfassung', releaseVersion: 'T.1', createdAt: '2026-11-15T09:00:00Z', modifiedAt: '2026-11-15T09:00:00Z' },
        ],
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto('/kriterienlisten');
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: 'Gespeicherte Kriterienlisten' })).toBeVisible();
    await expect(main.getByRole('listitem')).toHaveCount(2);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S14 with lists at 320 px');

    // Only opened and cancelled: nothing is deleted.
    await main.getByRole('button', { name: 'Liste löschen' }).first().click();
    const dialog = page.getByRole('dialog', { name: 'Kriterienliste löschen?' });
    await expect(dialog).toBeVisible();
    await expectReflow(page);
    await dialog.getByRole('button', { name: 'Abbrechen' }).click();
  });

  test('S30 with projects and the archived filter, and S31 with its error summary, need no horizontal scrolling', async ({ page }, testInfo) => {
    // The projects are answered here, and S31 is only submitted empty and cancelled: the seeded
    // organisation stays unchanged (owner decision S5-16 7a)
    await page.route(`**/api/v1/organizations/${E2E_ORGANIZATION.id}/projects`, (route) =>
      route.fulfill({
        status: 200,
        json: [
          {
            id: '0e2e0000-0000-4000-8000-0000000000b1',
            name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
            status: 'open',
            productCount: 12,
            modifiedAt: '2026-11-16T09:00:00Z',
          },
          { id: '0e2e0000-0000-4000-8000-0000000000b2', name: 'Zeiterfassung', status: 'archived', productCount: 0, modifiedAt: '2026-11-15T09:00:00Z' },
        ],
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto('/projekte');
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: 'Beschaffungsprojekte' })).toBeVisible();
    await expect(main.getByRole('listitem')).toHaveCount(1);
    await main.getByRole('checkbox', { name: 'Archivierte Projekte anzeigen' }).check();
    await expect(main.getByRole('listitem')).toHaveCount(2);
    await expectReflow(page);

    await main.getByRole('button', { name: 'Projekt anlegen' }).click();
    const dialog = page.getByRole('dialog', { name: 'Beschaffungsprojekt anlegen' });
    await expect(dialog.getByRole('textbox', { name: 'Name des Projekts' })).toBeFocused();
    await expectReflow(page);

    await dialog.getByRole('button', { name: 'Projekt anlegen' }).click();
    await expect(dialog.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S31 with the error summary at 320 px');
    await dialog.getByRole('button', { name: 'Abbrechen' }).click();
  });

  test('S32 with its list, products, the open menu, the dialog „Projekt bearbeiten“ with its error summary and S37 over it needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Project and the project's copy are answered here (the criteria come from T.1), and the dialog
    // is submitted empty, then refused with a conflict, and cancelled: the seeded organisation stays
    // unchanged (owner decision S5-16 7a)
    const projectId = '0e2e0000-0000-4000-8000-0000000000d1';
    const listId = '0e2e0000-0000-4000-8000-0000000000d2';
    const listName = 'Kriterienliste für die Fachanwendung der Personalverwaltung mit einem langen Namen';
    const candidate = (id: string, name: string) => ({
      id,
      name,
      vendor: 'Beispiel Software Gesellschaft mit beschränkter Haftung',
      testStatus: 'tested',
      testEvidences: [
        { testKind: 'procedure', testTypeId: 'softwareTest', otherTestTypeName: null },
        { testKind: 'other', testTypeId: null, otherTestTypeName: 'Prüfung der Schwerbehindertenvertretung mit Screenreadern' },
      ],
      progress: { done: 136, total: 146 },
      fulfillment: { fulfilled: 122, slightRestriction: 3, restriction: 6, barrier: 2, blockade: 1, notApplicable: 2, unknown: 10 },
      procedureAnswers: [],
    });
    // The client keeps the ETag of a project and refuses an answer without one (API-03, S6-20); a
    // change is refused as stale, so S37 opens (S6-21a).
    await page.route(`**/api/v1/projects/${projectId}`, (route) =>
      route.request().method() === 'PATCH'
        ? route.fulfill({
            status: 409,
            contentType: 'application/problem+json',
            body: JSON.stringify({
              type: 'https://procureaccess.de/problems/conflict',
              title: 'Conflict',
              status: 409,
              editorDisplayName: 'mitarbeiterin.der.personalverwaltung.mit.langer.adresse@stadtwerke-beispielstadt.example',
            }),
          })
        : route.fulfill({
        status: 200,
        headers: { ETag: '"1-1"' },
        json: {
          id: projectId,
          organizationId: E2E_ORGANIZATION.id,
          name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
          status: 'open',
          productCount: 2,
          createdAt: '2026-11-18T09:00:00Z',
          modifiedAt: '2026-11-18T09:00:00Z',
          criteriaList: { id: listId, name: listName, releaseVersion: 'T.1' },
          criteriaListLocked: true,
          candidates: [
            candidate('0e2e0000-0000-4000-8000-0000000000d3', 'Bewerbermanagementsystem mit Stellenausschreibung und Terminplanung'),
            candidate('0e2e0000-0000-4000-8000-0000000000d4', 'Personalverwaltungssoftware'),
          ],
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
          selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base', 'audio'], testTypeIds: ['bikWeb'] },
          criteria: [],
        },
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    await page.goto(`/projekte/${projectId}`);
    await expect(main.getByRole('heading', { level: 1, name: /^Barrierefreie Beschaffung/ })).toBeVisible();
    await expect(main.locator('.pa-project__counts').first().locator('li')).toHaveCount(7);
    await expect(main).toContainText('Die Kriterienliste kann nicht mehr gegen eine andere ausgetauscht werden');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S32 with its list and products at 320 px');

    await main.getByRole('button', { name: 'Produkt hinzufügen' }).click();
    await expect(page.getByRole('menu').getByRole('menuitem', { name: 'Neu erfassen' })).toBeVisible();
    await expectReflow(page);
    await page.keyboard.press('Escape');

    await main.getByRole('button', { name: 'Projekt bearbeiten' }).click();
    const dialog = page.getByRole('dialog', { name: 'Projekt bearbeiten' });
    const name = dialog.getByRole('textbox', { name: 'Name des Projekts' });
    await expect(name).toBeFocused();
    await expectReflow(page);
    await name.fill('');
    await dialog.getByRole('button', { name: 'Speichern' }).click();
    await expect(dialog.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);

    await name.fill('Neuer Name');
    await dialog.getByRole('button', { name: 'Speichern' }).click();
    const conflict = page.getByRole('alertdialog', { name: 'Inzwischen geändert' });
    await expect(conflict.getByRole('button', { name: 'Meine Änderungen kopieren' })).toBeFocused();
    await expectReflow(page);
    await page.keyboard.press('Escape');
    await expect(conflict).toBeHidden();
    await dialog.getByRole('button', { name: 'Abbrechen' }).click();
  });

  test('S32\'s dialog „Kriterienliste ersetzen“ with its error summary and warning needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Project, its copy and the organisation's lists are answered here, and the dialog is submitted
    // empty and cancelled: the seeded organisation stays unchanged (owner decision S5-16 7a)
    const projectId = '0e2e0000-0000-4000-8000-0000000000e1';
    const listId = '0e2e0000-0000-4000-8000-0000000000e2';
    const listName = 'Kriterienliste für die Fachanwendung der Personalverwaltung mit einem langen Namen';
    await page.route(`**/api/v1/projects/${projectId}`, (route) =>
      route.fulfill({
        status: 200,
        headers: { ETag: '"1-1"' },
        json: {
          id: projectId,
          organizationId: E2E_ORGANIZATION.id,
          name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
          status: 'open',
          productCount: 0,
          createdAt: '2026-11-18T09:00:00Z',
          modifiedAt: '2026-11-18T09:00:00Z',
          criteriaList: { id: listId, name: listName, releaseVersion: 'T.1' },
          criteriaListLocked: false,
          candidates: [],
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
          selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base'], testTypeIds: [] },
          criteria: [],
        },
      }),
    );
    await page.route(
      (url) => url.pathname === '/api/v1/configurations',
      (route) =>
        route.fulfill({
          status: 200,
          json: [
            {
              id: '0e2e0000-0000-4000-8000-0000000000e3',
              name: 'Gespeicherte Kriterienliste für Fachverfahren der Personalverwaltung mit Bewerbermanagement',
              releaseVersion: 'T.1',
              createdAt: '2026-11-18T09:00:00Z',
              modifiedAt: '2026-11-18T09:00:00Z',
              etag: '"1-1"',
            },
          ],
        }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    await page.goto(`/projekte/${projectId}`);
    await expect(main.getByRole('heading', { level: 1, name: /^Barrierefreie Beschaffung/ })).toBeVisible();
    await main.getByRole('button', { name: 'Kriterienliste ersetzen' }).click();
    const dialog = page.getByRole('dialog', { name: 'Kriterienliste ersetzen' });
    await expect(dialog.getByRole('combobox', { name: /^Kriterienliste/ })).toBeFocused();
    await expect(dialog).toContainText(`Die bisherige Kopie „${listName}“`);
    await expectReflow(page);

    await dialog.getByRole('button', { name: 'Ersetzen' }).click();
    await expect(dialog.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S32 dialog „Kriterienliste ersetzen“ with the error summary at 320 px');
    await dialog.getByRole('button', { name: 'Abbrechen' }).click();
    await expect(dialog).toBeHidden();
  });

  test('S32\'s dialog „Produkt aus dem Verzeichnis übernehmen“ with results, paginator and error notice, and S41\'s chooser with its errors, need no horizontal scrolling', async ({ page }, testInfo) => {
    // The project and the organisation's projects are answered here, every „Merken“ is refused with
    // 409: the seeded organisation stays unchanged (owner decision S5-16 7a); the search is read only
    const projectId = '0e2e0000-0000-4000-8000-0000000000f1';
    const projectName = 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke';
    await page.route(`**/api/v1/projects/${projectId}`, (route) =>
      route.fulfill({
        status: 200,
        headers: { ETag: '"1-1"' },
        json: {
          id: projectId,
          organizationId: E2E_ORGANIZATION.id,
          name: projectName,
          status: 'open',
          productCount: 0,
          createdAt: '2026-11-18T09:00:00Z',
          modifiedAt: '2026-11-18T09:00:00Z',
          criteriaList: null,
          criteriaListLocked: false,
          candidates: [],
        },
      }),
    );
    await page.route(`**/api/v1/organizations/${E2E_ORGANIZATION.id}/projects`, (route) =>
      route.fulfill({
        status: 200,
        json: [{ id: projectId, name: projectName, status: 'open', productCount: 0, modifiedAt: '2026-11-18T09:00:00Z', criteriaListId: null }],
      }),
    );
    await page.route(
      (url) => url.pathname.endsWith('/candidates'),
      (route) =>
        route.request().method() === 'POST'
          ? route.fulfill({
              status: 409,
              contentType: 'application/problem+json',
              json: { type: 'https://procureaccess.de/problems/candidate-duplicate', title: 'Duplicate', status: 409 },
            })
          : route.continue(),
    );
    const result = (id: string, name: string, vendor: string) => ({
      id,
      name,
      vendor,
      appTypes: [],
      vendorEntryCount: 0,
      independentEntryCount: 1,
      reportCount: 0,
      lastPublishedAt: '2026-11-18T09:00:00Z',
      useCaseEntryCount: null,
    });
    await page.route(
      (url) => url.pathname === '/api/v1/directory/products' && url.searchParams.get('q') === 'Personal',
      (route) =>
        route.fulfill({
          status: 200,
          json: {
            total: 25,
            page: 1,
            pageSize: 20,
            items: [
              result('0e2e0000-0000-4000-8000-0000000000f2', 'Personalverwaltung und Bewerbermanagement für Kommunen', 'Beispiel Software für die öffentliche Verwaltung GmbH'),
              result('0e2e0000-0000-4000-8000-0000000000f3', 'Personalakte digital', 'Kontor AG'),
            ],
          },
        }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    // S32: the dialog with the results of a search that fills more than one page
    await page.goto(`/projekte/${projectId}`);
    await expect(main.getByRole('heading', { level: 1, name: /^Barrierefreie Beschaffung/ })).toBeVisible();
    await main.getByRole('button', { name: 'Produkt hinzufügen' }).click();
    await page.getByRole('menuitem', { name: 'Aus dem Produktverzeichnis übernehmen' }).click();
    const fromDirectory = page.getByRole('dialog', { name: 'Produkt aus dem Verzeichnis übernehmen' });
    const search = fromDirectory.getByRole('textbox', { name: 'Produkt oder Anbieter suchen' });
    await expect(search).toBeFocused();
    await search.fill('Personal');
    await search.press('Enter');
    await expect(fromDirectory.getByRole('button', { name: 'Nächste Seite' })).toBeVisible();
    await expectReflow(page);
    await fromDirectory.getByRole('button', { name: '„Personalakte digital“ übernehmen' }).click();
    await expect(fromDirectory).toContainText('Das Produkt wurde nicht übernommen.');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S32 dialog „Produkt aus dem Verzeichnis übernehmen“ with its error notice at 320 px');
    await page.keyboard.press('Escape');
    await expect(fromDirectory).toBeHidden();

    // S41: the chooser, submitted without a choice, then refused
    await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);
    await main.getByRole('link', { name: OFFICE_PRODUCT.name, exact: true }).first().click();
    await expect(main.getByRole('heading', { level: 1, name: OFFICE_PRODUCT.name })).toBeVisible();
    await main.getByRole('button', { name: 'Zu einem Projekt hinzufügen' }).click();
    const chooser = page.getByRole('dialog', { name: 'Zu welchem Projekt hinzufügen?' });
    await expect(chooser.getByRole('radio', { name: projectName })).toBeFocused();
    await chooser.getByRole('button', { name: 'Hinzufügen' }).click();
    await expect(chooser).toContainText('Bitte wählen Sie eine Option.');
    await expectReflow(page);
    await chooser.getByRole('radio', { name: projectName }).check();
    await chooser.getByRole('button', { name: 'Hinzufügen' }).click();
    await expect(chooser).toContainText('Dieses Produkt ist schon in diesem Projekt.');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S41 chooser „Zu welchem Projekt hinzufügen?“ with its error notice at 320 px');
    await chooser.getByRole('button', { name: 'Abbrechen' }).click();
    await expect(chooser).toBeHidden();
  });

  test('S33 with its error summary, and S34 Überblick with K1, the open legend and its tabs, need no horizontal scrolling', async ({ page }, testInfo) => {
    const { projectId, candidateId } = await routeCandidate(page);
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    await page.goto(`/projekte/${projectId}/produkte/neu`);
    await expect(main.getByRole('heading', { level: 1, name: 'Produkt hinzufügen' })).toBeVisible();
    await main.getByRole('button', { name: 'Speichern' }).click();
    await expect(main.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);

    // Below 600 px the third tab has its short label (U31); at 320 px the three do not fit and the
    // bar scrolls inside itself (Figma S34-M note): the selected tab is in view, the page never scrolls
    const tabs = main.getByRole('tab');
    const selectedTabInView = async (index: number) => {
      await expect(tabs.nth(index)).toHaveAttribute('aria-selected', 'true');
      await expect
        .poll(() =>
          tabs.nth(index).evaluate((element) => {
            const label = element.getBoundingClientRect();
            const bar = element.closest('.mat-mdc-tab-link-container')!.getBoundingClientRect();
            return label.left >= bar.left - 1 && label.right <= bar.right + 1;
          }),
        )
        .toBe(true);
    };

    await page.goto(`/projekte/${projectId}/produkte/${candidateId}`);
    await expect(main.getByRole('heading', { level: 1, name: /^Bewerbermanagementsystem/ })).toBeVisible();
    await expect(main.locator('pa-fulfillment-breakdown dd')).toHaveCount(7);
    await expect(tabs).toHaveText(['Überblick', 'Prüfnachweis', 'Einschätzung']);
    await selectedTabInView(0);
    await expectReflow(page, { scrollingTabBars: true });

    await page.locator('pa-rating-legend button').click();
    await expect(page.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S34 Überblick with K1 and the open legend at 320 px');

    await page.goto(`/projekte/${projectId}/produkte/${candidateId}/einschaetzung`);
    await expect(main.getByRole('heading', { level: 1, name: /^Bewerbermanagementsystem/ })).toBeVisible();
    await selectedTabInView(2);
    await expectReflow(page, { scrollingTabBars: true });
  });

  test('S34b with compact K6, an open note, the union note, the derived rows, the progress row, the open legend and the filter needs no horizontal scrolling', async ({ page }, testInfo) => {
    const { projectId, candidateId } = await routeCandidate(page);
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    await page.goto(`/projekte/${projectId}/produkte/${candidateId}/einschaetzung`);
    await expect(main.getByRole('heading', { level: 1, name: /^Bewerbermanagementsystem/ })).toBeVisible();
    await expect(main.locator('pa-assessment-input mat-select')).toHaveCount(2);
    await expect(main.locator('.pa-assessment__procedure')).toHaveCount(2);
    await expectReflow(page, { scrollingTabBars: true });

    await main.locator('.pa-assessment-input__note-toggle').first().click();
    await expect(main.locator('pa-assessment-input textarea').first()).toBeFocused();
    await expectReflow(page, { scrollingTabBars: true });

    // S6-19b: the progress row, the open legend and the filter. Opening the legend stores the choice
    // in the user's settings: answered here, because the seeded user is shared and stays unchanged
    await page.route('**/api/v1/account/preferences', (route) =>
      route.request().method() === 'PUT' ? route.fulfill({ status: 200, json: route.request().postDataJSON() as unknown }) : route.continue(),
    );
    await expect(main.locator('.pa-assessment__count')).toHaveText('1 von 2 Kriterien eingeschätzt');
    await main.locator('pa-rating-legend button').click();
    await expect(main.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S34b with the progress row and the open legend at 320 px');
    await main.locator('.pa-assessment__filter input[type="checkbox"]').check();
    await expect(main.locator('pa-assessment-input')).toHaveCount(1);
    await expectReflow(page, { scrollingTabBars: true });
  });

  test('S34a with two evidence cards, „Andere Prüfung“ with its name, and its error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    const evidence = {
      testedBy: 'Prüfstelle für barrierefreie Informationstechnik der Freien und Hansestadt Hamburg',
      testDate: '2026-03-14',
      testedVersion: '4.2.1-LTS (Build 2026-03-01)',
      evidenceUrl: 'https://pruefstelle-beispiel.de/berichte/bewerbermanagementsystem/2026/barrierefreiheit.pdf',
      qualificationNote: 'Akkreditierte Prüfstelle, langjährige Erfahrung mit Software für die Personalverwaltung',
    };
    const { projectId, candidateId } = await routeCandidate(page, {
      testStatus: 'tested',
      testEvidences: [
        { id: '0e2e0000-0000-4000-8000-0000000000e1', etag: '"1-1"', testKind: 'procedure', testTypeId: 'softwareTest', otherTestTypeName: null, ...evidence },
        { id: '0e2e0000-0000-4000-8000-0000000000e2', etag: '"1-1"', testKind: 'other', testTypeId: null, otherTestTypeName: 'Hausinterner Prüfleitfaden der Personalverwaltung', ...evidence },
      ],
    });
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    await page.goto(`/projekte/${projectId}/produkte/${candidateId}/pruefnachweis`);
    await expect(main.getByRole('heading', { level: 3, name: 'Prüfnachweis 2: Hausinterner Prüfleitfaden der Personalverwaltung' })).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });

    // The open list of „Art der Prüfung“ with the two lines of „Andere Prüfung“
    await main.getByRole('combobox', { name: 'Art der Prüfung' }).first().click();
    await expect(page.getByRole('option', { name: /^Andere Prüfung/ })).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });
    await page.keyboard.press('Escape');

    // A third card sent half filled: the error summary names each field with its card (no request is sent)
    await main.getByRole('button', { name: 'Weiteren Prüfnachweis hinzufügen' }).click();
    await main.getByRole('textbox', { name: 'Wer hat geprüft?' }).nth(2).fill('Prüfstelle');
    await main.getByRole('button', { name: 'Speichern' }).click();
    await expect(main.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S34a with the error summary at 320 px');
  });

  test('S34a and S34b read only for a Reader, with two evidences, long texts and the open legend, need no horizontal scrolling', async ({ page }, testInfo) => {
    const evidence = {
      testedBy: 'Prüfstelle für barrierefreie Informationstechnik der Freien und Hansestadt Hamburg',
      testDate: '2026-03-14',
      testedVersion: '4.2.1-LTS (Build 2026-03-01)',
      evidenceUrl: 'https://pruefstelle-beispiel.de/berichte/bewerbermanagementsystem/2026/barrierefreiheit.pdf',
      qualificationNote: 'Akkreditierte Prüfstelle, langjährige Erfahrung mit Software für die Personalverwaltung',
    };
    const { projectId, candidateId } = await routeCandidate(page, {
      testStatus: 'tested',
      testEvidences: [
        { id: '0e2e0000-0000-4000-8000-0000000000e1', etag: '"1-1"', testKind: 'procedure', testTypeId: 'softwareTest', otherTestTypeName: null, ...evidence },
        { id: '0e2e0000-0000-4000-8000-0000000000e2', etag: '"1-1"', testKind: 'other', testTypeId: null, otherTestTypeName: 'Hausinterner Prüfleitfaden der Personalverwaltung', ...evidence },
      ],
    });
    // The seeded Reader only reads (owner decision S5-16 7a); the answers are routed (R-CAN-10, S6-22)
    await signInThroughApi(page, ORG_READER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    await page.goto(`/projekte/${projectId}/produkte/${candidateId}/pruefnachweis`);
    await expect(main.getByRole('heading', { level: 3, name: 'Prüfnachweis 2: Hausinterner Prüfleitfaden der Personalverwaltung' })).toBeVisible();
    await expect(main.locator('.pa-evidence__facts')).toHaveCount(3);
    await expect(main.locator('input, textarea, mat-select')).toHaveCount(0);
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S34a read only for a Reader at 320 px');

    await page.goto(`/projekte/${projectId}/produkte/${candidateId}/einschaetzung`);
    await expect(main.getByRole('heading', { level: 1, name: /^Bewerbermanagementsystem/ })).toBeVisible();
    await expect(main.locator('.pa-assessment__facts')).toHaveCount(2);
    await expect(main.locator('.pa-assessment__procedure')).toHaveCount(2);
    await expect(main.locator('input, textarea, mat-select')).toHaveCount(0);
    await expectReflow(page, { scrollingTabBars: true });

    // Opening the legend stores the choice in the user's settings: answered here, the seeded user stays unchanged
    await page.route('**/api/v1/account/preferences', (route) =>
      route.request().method() === 'PUT' ? route.fulfill({ status: 200, json: route.request().postDataJSON() as unknown }) : route.continue(),
    );
    await main.locator('pa-rating-legend button').click();
    await expect(main.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });
  });

  test('a saved list, editable for its Owner, with an open detail panel and the open rating legend needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The list is answered here; its criteria come from T.1 (the seeded organisation stays unchanged)
    const id = '0e2e0000-0000-4000-8000-0000000000a1';
    await page.route(`**/api/v1/configurations/${id}`, (route) =>
      route.fulfill({
        status: 200,
        headers: { ETag: '"1-1"' },
        json: {
          id,
          organizationId: E2E_ORGANIZATION.id,
          name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
          releaseVersion: 'T.1',
          createdAt: '2026-11-16T09:00:00Z',
          modifiedAt: '2026-11-16T09:00:00Z',
          procurementProjectId: null,
          selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base', 'audio'], testTypeIds: [] },
          criteria: [],
        },
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/kriterienlisten/${id}`);
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: /^Barrierefreie Beschaffung/ })).toBeVisible();
    await expect(main.getByRole('link', { name: 'Auswahl ändern' })).toBeVisible();
    await expectReflow(page);

    await main.getByRole('button', { name: 'Details anzeigen' }).first().click();
    await expect(main.getByRole('heading', { level: 3, name: 'Warum diese Priorität?' }).first()).toBeVisible();
    await expectReflow(page);

    await page.locator('pa-rating-legend button').click();
    await expect(page.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'saved list with an open detail panel and the open rating legend at 320 px');
  });

  test('S11 of a project\'s copy with the path „Projekte › project › list“ above the H1 needs no horizontal scrolling (#429, TD-91)', async ({ page }, testInfo) => {
    // Project, copy and one product are answered by routeCandidate (long names, criteria from T.1)
    const { projectId } = await routeCandidate(page);
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/projekte/${projectId}/kriterienliste`);
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: /^Kriterienliste für die Fachanwendung/ })).toBeVisible();
    const path = main.getByRole('navigation', { name: 'Sie sind hier' });
    await expect(path.getByRole('link', { name: 'Projekte' })).toBeVisible();
    await expect(path.getByRole('link', { name: /^Barrierefreie Beschaffung/ })).toBeVisible();
    await expect(path.locator('[aria-current="page"]')).toContainText(/^Kriterienliste für die Fachanwendung/);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S11 of a project copy with the path at 320 px');
  });

  test('S15 with a created link and two active links needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The list and its links are answered here, so the seeded organisation stays unchanged
    const id = '0e2e0000-0000-4000-8000-0000000000a2';
    await page.route(`**/api/v1/configurations/${id}`, (route) =>
      route.fulfill({
        status: 200,
        headers: { ETag: '"1-1"' },
        json: {
          id,
          organizationId: E2E_ORGANIZATION.id,
          name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
          releaseVersion: 'T.1',
          createdAt: '2026-11-16T09:00:00Z',
          modifiedAt: '2026-11-16T09:00:00Z',
          procurementProjectId: null,
          selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base'], testTypeIds: [] },
          criteria: [],
        },
      }),
    );
    const link = (n: string, expiresOn: string) => ({ id: `0e2e0000-0000-4000-8000-0000000000b${n}`, createdAt: '2026-11-02T10:00:00Z', expiresAt: `${expiresOn}T23:00:00Z`, expiresOn });
    await page.route(`**/api/v1/configurations/${id}/share-links`, (route) =>
      route.request().method() === 'POST'
        ? route.fulfill({ status: 201, json: { id: link('3', '2027-02-14').id, token: 'A'.repeat(43), expiresAt: '2027-02-14T23:00:00Z' } })
        : route.fulfill({
            status: 200,
            json: {
              expiry: { earliest: '2026-11-17', default: '2027-02-14', latest: '2027-11-16' },
              links: [link('1', '2026-12-01'), link('2', '2027-01-31')],
            },
          }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/kriterienlisten/${id}`);
    await page.getByRole('main').getByRole('button', { name: 'Freigabelink erstellen' }).click();
    const dialog = page.getByRole('dialog', { name: 'Freigabelink erstellen' });
    await expect(dialog.getByRole('button', { name: 'Link ungültig machen' })).toHaveCount(2);
    await expectReflow(page);

    await dialog.getByRole('button', { name: 'Link erstellen' }).click();
    await expect(dialog.getByRole('textbox', { name: 'Freigabelink' })).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S15 with a created link at 320 px');
    await dialog.getByRole('button', { name: 'Schließen' }).click();
  });

  test('S16, a shared list without an account, with the open rating legend, and its „Link nicht mehr gültig“ need no horizontal scrolling', async ({ page }, testInfo) => {
    // The shared list is answered here; its criteria come from T.1
    const token = 'B'.repeat(43);
    await page.route(`**/api/v1/shared/${token}`, (route) =>
      route.fulfill({
        status: 200,
        json: {
          name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
          releaseVersion: 'T.1',
          expiresAt: '2027-02-14T23:00:00Z',
          selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base', 'audio'], testTypeIds: [] },
          criteria: [],
        },
      }),
    );
    await page.goto(`/geteilt/${token}`);
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: /^Geteilte Kriterienliste: Barrierefreie Beschaffung/ })).toBeVisible();
    await expectReflow(page);

    await main.getByRole('button', { name: 'Details anzeigen' }).first().click();
    await expect(main.getByRole('heading', { level: 3, name: 'Warum diese Priorität?' }).first()).toBeVisible();
    await expectReflow(page);

    await page.locator('pa-rating-legend button').click();
    await expect(page.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S16 with the open rating legend at 320 px');

    await page.goto(`/geteilt/${'C'.repeat(43)}`);
    await expect(main.getByRole('heading', { level: 1, name: 'Link nicht mehr gültig' })).toBeVisible();
    await expectReflow(page);
  });

  test('S01 with the error summary needs no horizontal scrolling (#170 L1)', async ({ page }, testInfo) => {
    await page.goto('/(login:anmelden)');
    await expect(page.getByRole('heading', { level: 1, name: 'Anmelden' })).toBeVisible();
    await expectReflow(page);

    await page.getByRole('main').getByRole('button', { name: 'Anmelden' }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S01 with the error summary at 320 px');
  });

  test('S02 with the error summary and after the submit needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The registration is answered here: the real one is tested in identity/register.spec.ts
    await page.route('**/api/v1/auth/register', (route) => route.fulfill({ status: 204 }));
    await page.goto('/registrieren');
    const submit = page.getByRole('main').getByRole('button', { name: 'Konto erstellen' });
    await submit.click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S02 with the error summary at 320 px');

    await page.getByLabel('E-Mail-Adresse').fill('reflow@example.test');
    await page.getByLabel('Passwort', { exact: true }).fill('lang-genug-2026');
    await page.getByRole('checkbox', { name: /^Ich habe die Datenschutzhinweise/ }).check();
    await submit.click();
    await expect(page.getByRole('heading', { level: 2, name: 'E-Mail-Adresse bestätigen' })).toBeFocused();
    await expectReflow(page);
  });

  test('the confirmation page with „E-Mail-Adresse bestätigt“ needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.route('**/api/v1/auth/confirm-email', (route) => route.fulfill({ status: 204 }));
    await page.goto('/registrieren/bestaetigen?token=reflow');
    await expect(page.getByRole('heading', { level: 1, name: 'E-Mail-Adresse bestätigt' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'confirmation page at 320 px');
  });

  test('S03 with the error summary and after the request needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The request is answered here: the real one is tested in identity/password-reset.spec.ts
    await page.route('**/api/v1/auth/password-reset', (route) => route.fulfill({ status: 200, json: { validHours: 2 } }));
    await page.goto('/passwort');
    const submit = page.getByRole('main').getByRole('button', { name: 'Link anfordern' });
    await submit.click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S03 with the error summary at 320 px');

    await page.getByLabel('E-Mail-Adresse').fill('reflow@example.test');
    await submit.click();
    await expect(page.getByText(/Falls ein Konto zu reflow@example.test existiert/)).toBeFocused();
    await expectReflow(page);
  });

  test('the new-password step of S03 with the error summary and after saving needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.route('**/api/v1/auth/password-reset/complete', (route) => route.fulfill({ status: 204 }));
    await page.goto('/passwort/neu?token=reflow');
    const submit = page.getByRole('main').getByRole('button', { name: 'Passwort speichern' });
    await submit.click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S03 new password with the error summary at 320 px');

    await page.getByLabel('Neues Passwort').fill('lang-genug-2026');
    await submit.click();
    await expect(page.getByRole('heading', { level: 2, name: 'Passwort geändert' })).toBeFocused();
    await expectReflow(page);
  });

  test('S20 with the error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto('/organisation');
    await expect(page.getByRole('heading', { level: 1, name: 'Organisation anlegen oder beitreten' })).toBeVisible();
    await expectReflow(page);

    await page.getByRole('main').getByRole('button', { name: 'Organisation anlegen' }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S20 with the error summary at 320 px');
  });

  test('S50 with its long hint and the error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only submitted empty: nothing is created, the seeded user stays without a profile
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto('/beitragen/profil');
    await expect(page.getByRole('heading', { level: 1, name: 'Beitragsprofil anlegen' })).toBeVisible();
    const main = page.getByRole('main');
    await expect(main.getByRole('radio')).toHaveCount(4);
    // Material adds `mat-form-field-animations-enabled` 300 ms after a field starts (see register.spec.ts)
    await expect(main.locator('mat-form-field.mat-form-field-animations-enabled')).toHaveCount(1);
    await expectReflow(page);

    await main.getByRole('button', { name: 'Profil anlegen' }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expect(main.locator('mat-error')).toHaveText('Bitte geben Sie Anzeigename an.');
    await expect(main.getByRole('radiogroup')).toHaveAccessibleDescription('Bitte wählen Sie eine Option.');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S50 with the error summary at 320 px');
  });

  test('S35 blocked, and its steps 1, 2 and 4 with the error summary, need no horizontal scrolling', async ({ page }, testInfo) => {
    // Nothing is published: step 4 is only sent without the confirmation, which the client refuses
    const { projectId, candidateId } = await routeCandidate(page);
    await page.route(/\/api\/v1\/directory\/products\/identity-matches/, (route) =>
      route.fulfill({
        status: 200,
        json: {
          matches: [
            {
              id: '0e2e0000-0000-4000-8000-0000000000e1',
              name: 'Bewerbermanagementsystem mit Stellenausschreibung und Terminplanung',
              vendor: 'Beispiel Software Gesellschaft mit beschränkter Haftung',
              websiteUrl: 'https://www.beispiel-software.de/produkte/bewerbermanagement/barrierefreiheit',
            },
            { id: '0e2e0000-0000-4000-8000-0000000000e2', name: 'Bewerbermanagement Cloud', vendor: null, websiteUrl: null },
          ],
        },
      }),
    );
    await page.route('**/api/v1/contributor-profiles', (route) =>
      route.fulfill({
        status: 200,
        json: [
          {
            id: '0e2e0000-0000-4000-8000-0000000000e3',
            displayName: 'Beschaffungsstelle der Stadtwerke für Personalverwaltung',
            kind: 'institution',
            createdAt: '2026-12-01T09:00:00Z',
          },
        ],
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');
    const publishPath = `/projekte/${projectId}/produkte/${candidateId}/veroeffentlichen`;

    // Blocked while the test status is „Nicht bekannt“ (R-PUB-02, Figma `2023:633`)
    await page.goto(publishPath);
    await expect(main.getByRole('heading', { level: 1, name: 'Eintrag veröffentlichen' })).toBeVisible();
    await expect(main.getByRole('link', { name: 'Zum Prüfnachweis' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S35 blocked at 320 px');

    // The stepper once the test status is „Ja“; the later route answers first
    await routeCandidate(page, { testStatus: 'tested', publication: null });
    await page.goto(publishPath);
    await expect(main.getByText('Schritt 1 von 4: Produkt zuordnen')).toBeVisible();
    await expect(main.getByRole('radio')).toHaveCount(3);
    await expectReflow(page);

    await main.getByRole('radio', { name: /^Bewerbermanagement Cloud/ }).check();
    await main.getByRole('button', { name: 'Weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Inhalt prüfen' })).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S35 step 2 at 320 px');

    await main.getByRole('button', { name: 'Weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Unter welchem Namen?' })).toBeFocused();
    await main.getByRole('radio', { name: /^Beschaffungsstelle der Stadtwerke/ }).check();
    await expectReflow(page);
    await main.getByRole('button', { name: 'Weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Bestätigen' })).toBeFocused();

    await main.getByRole('button', { name: 'Eintrag veröffentlichen' }).click();
    await expect(main.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S35 step 4 with the error summary at 320 px');
  });

  test('S34 with its entry, S36 with its error notice, the removal with its note and S35 updating need no horizontal scrolling', async ({ page }, testInfo) => {
    // Nothing is published or withdrawn: the candidate's entry and the refused withdrawal are routed answers
    const profileName = 'Beschaffungsstelle der Stadtwerke für Personalverwaltung';
    const { projectId, candidateId } = await routeCandidate(page, {
      testStatus: 'tested',
      publication: {
        softwareProductId: '0e2e0000-0000-4000-8000-0000000000e1',
        entryId: '0e2e0000-0000-4000-8000-0000000000e4',
        firstPublishedAt: '2026-12-01T09:00:00Z',
        publishedAt: '2026-12-02T09:00:00Z',
        versionNumber: 2,
        profileDisplayName: profileName,
        ownProfile: true,
        contributorProfileId: '0e2e0000-0000-4000-8000-0000000000e3',
        changedSince: true,
      },
    });
    await page.route('**/api/v1/directory/entries/*', (route) =>
      route.request().method() === 'DELETE'
        ? route.fulfill({
            status: 409,
            contentType: 'application/problem+json',
            json: { type: 'https://procureaccess.de/problems/conflict', title: 'Conflict', status: 409, editorDisplayName: null },
          })
        : route.continue(),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    // S34 Überblick with the card „Veröffentlichung“ (R-CAN-04, R-PUB-07, R-PUB-09)
    await page.goto(`/projekte/${projectId}/produkte/${candidateId}`);
    await expect(main.getByText(`Veröffentlicht unter dem Beitragsprofil „${profileName}“.`)).toBeVisible();
    await expect(main.getByText(/^Sie haben seit der Veröffentlichung Änderungen vorgenommen\./)).toBeVisible();
    await expect(main.getByRole('link', { name: 'Eintrag aktualisieren' })).toBeVisible();
    // The tabs of S34 scroll inside their bar at 320 px, never the page (TESTING V356)
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S34 with its entry at 320 px');

    // S36: the routed 409 keeps the dialog open with its error notice (R-PUB-08)
    await main.getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    const dialog = page.getByRole('dialog', { name: 'Veröffentlichung zurückziehen?' });
    await expect(dialog.getByRole('heading', { level: 2 })).toBeFocused();
    await dialog.getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    await expect(dialog.getByText('Veröffentlichung nicht zurückgezogen')).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S36 with its error notice at 320 px');
    await dialog.getByRole('button', { name: 'Eintrag behalten' }).click();
    await expect(dialog).toBeHidden();

    // The removal's confirmation with the note that the entry stays (WSP-04); „Abbrechen“ removes nothing
    await main.getByRole('button', { name: 'Produkt aus dem Projekt entfernen' }).click();
    const removal = page.getByRole('dialog', { name: 'Produkt entfernen?' });
    await expect(removal.getByRole('heading', { level: 2 })).toBeFocused();
    await expect(removal.getByText(`Zurückziehen kann ihn danach nur, wer das Beitragsprofil „${profileName}“ nutzt.`, { exact: false })).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S34 removal with the note on the entry at 320 px');
    await removal.getByRole('button', { name: 'Abbrechen' }).click();
    await expect(removal).toBeHidden();

    // S35 updating: step 1 skipped, step 3 names the fixed profile (R-PUB-05, PUB-15)
    await page.goto(`/projekte/${projectId}/produkte/${candidateId}/veroeffentlichen`);
    await expect(main.getByRole('heading', { level: 1, name: 'Eintrag aktualisieren' })).toBeVisible();
    await expect(main.getByText('Schritt 2 von 4: Inhalt prüfen')).toBeVisible();
    await main.getByRole('button', { name: 'Weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Unter welchem Namen?' })).toBeFocused();
    await expect(main.getByText(`Der Eintrag wird weiter unter dem Beitragsprofil „${profileName}“ veröffentlicht.`, { exact: false })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S35 step 3 updating at 320 px');
  });

  test('S53 with its three kinds, a withdrawn item, long names and S36 with the note of a report needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Nothing is withdrawn: the list is a routed answer, and S36 is closed with „Eintrag behalten“
    const longProduct = 'Personalverwaltungssoftware für Kommunalverwaltungen und Zweckverbände';
    const profileName = 'Beschaffungsstelle der Stadtwerke für Personalverwaltung';
    const item = (entryId: string, kind: string, state: string, profileKind: string, versionNumber: number, withdrawnAt: string | null) => ({
      entryId: `0e2e0000-0000-4000-8000-0000000000${entryId}`,
      softwareProductId: '0e2e0000-0000-4000-8000-0000000000e1',
      productName: longProduct,
      kind,
      profile: { displayName: profileName, kind: profileKind },
      publishedAt: '2026-12-02T09:00:00Z',
      versionNumber,
      state,
      withdrawnAt,
    });
    await page.route('**/api/v1/directory/my-contributions', (route) =>
      route.fulfill({
        json: {
          items: [
            item('f1', 'experienceReport', 'published', 'individual', 1, null),
            item('f2', 'testResult', 'published', 'auditor', 3, null),
            item('f3', 'projectEntry', 'published', 'institution', 2, null),
            item('f4', 'experienceReport', 'withdrawn', 'individual', 1, '2026-12-05T09:00:00Z'),
          ],
        },
      }),
    );
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    // S53 (R-CTR-05): the list with a withdrawn item, which keeps its status and day
    await page.goto('/beitragen');
    await expect(main.getByRole('heading', { level: 1, name: 'Beitragen' })).toBeVisible();
    await expect(main.getByRole('listitem')).toHaveCount(4);
    await expect(main.getByText('Status: Zurückgezogen')).toBeVisible();
    await expect(main.getByText(`(Prüfstelle im Auftrag) · Version 3`, { exact: false })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S53 at 320 px');

    // S36 with the note of a report (R-CTR-06); „Eintrag behalten“ withdraws nothing
    await main.getByRole('listitem').first().getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    const dialog = page.getByRole('dialog', { name: 'Veröffentlichung zurückziehen?' });
    await expect(dialog.getByRole('heading', { level: 2 })).toBeFocused();
    await expect(dialog.getByText('Damit widerrufen Sie auch Ihre Einwilligung zur Veröffentlichung.', { exact: false })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S36 from S53 with the note of a report at 320 px');
    await dialog.getByRole('button', { name: 'Eintrag behalten' }).click();
    await expect(dialog).toBeHidden();
  });

  test('S60 needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only read: the seeded user's settings stay unchanged
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto('/einstellungen');
    await expect(page.getByRole('heading', { level: 1, name: 'Einstellungen' })).toBeVisible();
    await expect(page.getByRole('radio', { name: 'Deutsch' })).toBeChecked();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S60 at 320 px');
  });

  test('the session warning needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only signed in: the session's clock of this browser context moves, the seeded user stays unchanged
    const clock = await SessionClock.install(page);
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto('/einstellungen');
    await expect(page.getByRole('heading', { level: 1, name: 'Einstellungen' })).toBeVisible();

    await clock.move(25);
    const warning = page.getByRole('alertdialog', { name: 'Ihre Sitzung endet bald' });
    await expect(warning.getByRole('button', { name: 'Angemeldet bleiben' })).toBeFocused();
    await expectReflow(page);
    // One scroll for the whole panel with the actions inside it (O-S8-1, #502): the text never
    // scrolls on its own, so it scrolls with the focused action (axe `scrollable-region-focusable`).
    const scrolls = await warning.evaluate((dialog) => {
      const scrolling = (element: Element) => element.scrollHeight > element.clientHeight + 1;
      const panel = dialog.querySelector('.mat-mdc-dialog-surface')!;
      return {
        text: scrolling(dialog.querySelector('mat-dialog-content')!),
        panel: scrolling(panel) && getComputedStyle(panel).overflowY === 'auto',
        focusInPanel: panel.contains(document.activeElement),
      };
    });
    expect(scrolls).toEqual({ text: false, panel: true, focusInPanel: true });
    await expectNoAxeViolations(page, testInfo, 'session warning at 320 px');
  });

  test('S61 with its dialog and the refusal notice needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The seeded Owner is only read: the deletion is refused (the only Owner of the seeded organisation)
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto('/konto');
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: 'Konto' })).toBeVisible();
    await expectReflow(page);

    await main.getByRole('button', { name: 'Konto löschen' }).click();
    const dialog = page.getByRole('dialog');
    await expect(dialog.getByRole('heading', { name: 'Konto endgültig löschen?' })).toBeFocused();
    await expectReflow(page);

    await dialog.getByRole('textbox', { name: 'E-Mail-Adresse' }).fill(ORG_OWNER);
    await dialog.getByRole('button', { name: 'Konto endgültig löschen' }).click();
    await expect(main.getByRole('alert')).toContainText('Konto nicht gelöscht');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S61 with the refusal notice at 320 px');
  });

  test('S21 as a list with the last-Owner notice and the confirmation dialog needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The seeded organisation is only read: the refusal changes nothing, the dialog is cancelled
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/organisation/${E2E_ORGANIZATION.id}/mitglieder`);
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: `Mitglieder von ${E2E_ORGANIZATION.name}` })).toBeVisible();
    await expect(main.getByRole('listitem')).toHaveCount(3);
    await expectReflow(page);

    await main.getByRole('combobox', { name: `Rolle von ${ORG_OWNER}` }).click();
    await page.getByRole('option', { name: /^Bearbeiten/ }).click();
    await expect(main.getByRole('alert')).toContainText('Änderung nicht möglich');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S21 with the last-Owner notice at 320 px');

    await main.getByRole('button', { name: 'Aus der Organisation entfernen' }).first().click();
    await expect(page.getByRole('dialog').getByRole('heading', { name: 'Mitglied entfernen?' })).toBeFocused();
    await expectReflow(page);
    await page.getByRole('dialog').getByRole('button', { name: 'Abbrechen' }).click();
  });

  test('S21 with open invitations and the invite form with its error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The open invitation is answered here and the form is only submitted empty: the seeded
    // organisation stays unchanged (owner decision S5-16 7a); the real flow is organization/invitations.spec.ts
    await page.route(`**/api/v1/organizations/${E2E_ORGANIZATION.id}/invitations`, (route) =>
      route.fulfill({
        status: 200,
        json: [{ id: 'reflow', email: 'eine-recht-lange-adresse-zum-umbrechen@example.test', role: 'editor', expiresAt: '2026-12-01T00:00:00Z' }],
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/organisation/${E2E_ORGANIZATION.id}/mitglieder`);
    const main = page.getByRole('main');
    await expect(main.getByRole('region', { name: 'Offene Einladungen' })).toBeVisible();
    await expectReflow(page);

    await main.getByRole('button', { name: 'Einladung senden' }).click();
    await expect(page.locator('pa-invite-form pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S21 invite form with the error summary at 320 px');
  });

  test('the page of an invitation link, signed out and „nicht mehr gültig“, needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.route('**/api/v1/invitations/view', (route) =>
      route.fulfill({
        status: 200,
        json: {
          organizationName: 'Bezirksamt Hamburg-Mitte',
          role: 'editor',
          addressMatches: null,
          invitedEmail: null,
          alreadyMember: false,
          organizationId: null,
        },
      }),
    );
    await page.goto('/organisation/einladung?token=reflow');
    await expect(page.getByRole('heading', { level: 1, name: 'Einladung in eine Organisation' })).toBeVisible();
    await expect(page.getByRole('main').getByRole('button', { name: 'Konto erstellen' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'invitation link signed out at 320 px');

    await page.unroute('**/api/v1/invitations/view');
    await page.goto('/organisation/einladung');
    await expect(page.getByRole('heading', { level: 1, name: 'Einladung nicht mehr gültig' })).toBeVisible();
    await expectReflow(page);
  });

  test('the login overlay after a 401 needs no horizontal scrolling', async ({ page }, testInfo) => {
    await expireSessionOnce(page, '**/api/v1/catalog/criteria?**');
    await toStep4(page);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    const overlay = page.getByRole('dialog', { name: 'Sie wurden abgemeldet' });
    await expect(overlay.getByLabel('E-Mail-Adresse')).toBeFocused();

    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'login overlay after a 401 at 320 px');
    await overlay.getByRole('button', { name: 'Anmelden' }).scrollIntoViewIfNeeded();
    await expect(overlay.getByRole('button', { name: 'Anmelden' })).toBeInViewport();
  });

  test('S11 with a card of two procedures (tabs) needs no horizontal scrolling and keeps both tabs reachable', async ({ page }, testInfo) => {
    // T.1: „Mobile Anwendung (offen)“ is mapped to the Software-Test and the App-Test, so 99.1 (texts for both) gets two tabs.
    await page.goto('/kriterien');
    await chooseUseCase(page, 'HR', 'HR-Anwendung');
    await next(page, 'Was möchten Sie beschaffen?');
    await page.getByRole('checkbox', { name: 'Mobile Anwendung (offen)', exact: true }).press('Space');
    await next(page, 'Welche Funktionen hat das Produkt?');
    await next(page, /Soll das Produkt nach einem bestimmten Verfahren geprüft sein/);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Ihre Kriterienliste' })).toBeFocused();

    const card = page.getByRole('listitem').filter({
      has: page.getByRole('heading', { level: 2, name: 'Testkriterium mit Regeln auf allen vier Ebenen' }),
    });
    await card.getByRole('button', { name: 'Details anzeigen' }).click();
    await expect(card.getByRole('tab')).toHaveCount(2);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S11 with a card of two procedures at 320 px');
    // The first label is selected, and both labels fit the header without Material's pagination buttons (#312, TD-54).
    await expect(card.getByRole('tab', { name: 'Software-Test' })).toHaveAttribute('aria-selected', 'true');
    await expect(card.locator('.mat-mdc-tab-header')).not.toHaveClass(/mat-mdc-tab-header-pagination-controls-enabled/);

    // Both labels are reachable by keyboard (also where a wider font would bring the pagination back), and the header follows the selected tab into the viewport.
    for (const name of ['Software-Test', 'App-Test', 'Software-Test']) {
      const tab = card.getByRole('tab', { name });
      await card.getByRole('tab').first().focus();
      await page.keyboard.press('Home');
      if (name === 'App-Test') {
        await page.keyboard.press('ArrowRight');
      }
      // Arrow keys only move the focus between the tabs; Enter selects.
      await page.keyboard.press('Enter');
      await expect(tab).toHaveAttribute('aria-selected', 'true');
      // The header scrolls to the selected tab (animated, sub-pixel rounding at the edge), so allow 1 %.
      await expect(tab).toBeInViewport({ ratio: 0.99 });
      // And it lies inside the visible part of the tab header, not behind its edge or a pagination button.
      await expect
        .poll(() =>
          tab.evaluate((element) => {
            const label = element.getBoundingClientRect();
            const header = element.closest('.mat-mdc-tab-header')!.getBoundingClientRect();
            return label.left >= header.left - 1 && label.right <= header.right + 1;
          }),
        )
        .toBe(true);
      await expectReflow(page);
    }
  });

  test('S40 with the open disclosure, two app types chosen, results and the paginator needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Two app types: Material shows the chosen values in one cut-off line unless they wrap (S7-26)
    await page.goto('/produkte?appTypeIds=web&appTypeIds=softwareOpen');
    await expect(page.getByRole('heading', { level: 1, name: 'Produktverzeichnis' })).toBeVisible();
    const toggle = page.getByRole('button', { name: /^Filter und Sortierung/ });
    await toggle.click();
    await expect(toggle).toHaveAttribute('aria-expanded', 'true');
    await expect(page.getByRole('combobox', { name: 'Sortieren nach' })).toBeVisible();
    await expect(page.getByRole('main').getByRole('list').getByRole('listitem').first()).toBeVisible();
    await expectReflow(page);

    await page.goto('/produkte');
    await expect(page.getByRole('button', { name: 'Nächste Seite' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S40 with results and the paginator at 320 px');
  });

  test('S41 with an open entry card and the experience reports needs no horizontal scrolling (#170 L3)', async ({ page }, testInfo) => {
    await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);
    await page
      .getByRole('main')
      .getByRole('listitem')
      .filter({ hasText: OFFICE_PRODUCT.vendor })
      .getByRole('link', { name: OFFICE_PRODUCT.name, exact: true })
      .first()
      .click();
    await expect(page.getByRole('heading', { level: 1, name: OFFICE_PRODUCT.name })).toBeVisible();
    const vendor = page.getByRole('region', { name: 'Angaben der Anbieterseite' });
    await vendor.getByRole('button', { name: 'Details anzeigen' }).click();
    await expect(vendor.getByRole('article')).toBeVisible();
    await expect(page.locator('pa-report-card')).toHaveCount(OFFICE_PRODUCT.reports);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S41 with an open card at 320 px');
  });

  test('S42 with its card and the list per criterion needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);
    await page
      .getByRole('main')
      .getByRole('listitem')
      .filter({ hasText: OFFICE_PRODUCT.vendor })
      .getByRole('link', { name: OFFICE_PRODUCT.name, exact: true })
      .first()
      .click();
    const vendor = page.getByRole('region', { name: 'Angaben der Anbieterseite' });
    await vendor.getByRole('button', { name: 'Details anzeigen' }).click();
    await vendor.getByRole('link', { name: 'Eintrag ansehen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: new RegExp(`zu ${OFFICE_PRODUCT.name}$`) })).toBeVisible();
    // Below 600 px the table is a list: one H3 per criterion (Handoff §2.6)
    const section = page.getByRole('region', { name: 'Einschätzung je Kriterium' });
    await expect(section.getByRole('table')).toHaveCount(0);
    await expect(section.getByRole('list', { name: 'Einschätzung je Kriterium' }).getByRole('heading', { level: 3 }).first()).toBeVisible();
    await section.getByRole('button', { name: 'Was bedeuten die Bewertungsstufen?' }).click();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S42 with the open legend at 320 px');
  });

  test('S51 with the open criteria list and the error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only submitted empty: nothing is published, and the seeded user stays without a profile
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);
    await page
      .getByRole('main')
      .getByRole('listitem')
      .filter({ hasText: OFFICE_PRODUCT.vendor })
      .getByRole('link', { name: OFFICE_PRODUCT.name, exact: true })
      .first()
      .click();
    await page.getByRole('link', { name: 'Erfahrungsbericht schreiben' }).click();
    await expect(page.getByRole('heading', { level: 1, name: `Erfahrungsbericht zu ${OFFICE_PRODUCT.name}` })).toBeVisible();
    const main = page.getByRole('main');
    await expect(main.getByText(/^Um einen Bericht zu veröffentlichen, legen Sie zuerst ein Beitragsprofil an\./)).toBeVisible();
    await main.getByRole('button', { name: 'Zusätzlich einzelne Kriterien einschätzen' }).click();
    await expect(main.getByRole('searchbox', { name: 'In Kriterien suchen' })).toBeVisible();
    await expect(main.locator('pa-assessment-input').first()).toBeVisible();
    // Material adds `mat-form-field-animations-enabled` 300 ms after a field starts (see register.spec.ts)
    // `has` is queried inside each form field, so it starts from `page`, not from `main`
    const narrative = main.locator('mat-form-field', { has: page.getByRole('textbox', { name: 'Ihre Erfahrung' }) });
    await expect(narrative).toHaveClass(/mat-form-field-animations-enabled/);
    await expectReflow(page);

    await main.getByRole('button', { name: 'Erfahrungsbericht veröffentlichen' }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expect(main.getByText('Bitte beschreiben Sie Ihre Erfahrung. Ein oder zwei Sätze genügen.', { exact: true }).last()).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S51 with the criteria list and the error summary at 320 px');
  });

  test('S52 with the error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only submitted empty: nothing is stored, the seeded user sends no proposal
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto('/beitragen/produkt-vorschlagen');
    await expect(page.getByRole('heading', { level: 1, name: 'Produkt zur Aufnahme vorschlagen' })).toBeVisible();
    const main = page.getByRole('main');
    // Material adds `mat-form-field-animations-enabled` 300 ms after a field starts (see register.spec.ts)
    await expect(main.locator('mat-form-field.mat-form-field-animations-enabled')).toHaveCount(3);
    await expectReflow(page);

    await main.getByRole('button', { name: 'Vorschlag senden' }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expect(main.locator('mat-error')).toHaveText(['Bitte geben Sie Produktname an.', 'Bitte geben Sie Anbieter an.']);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S52 with the error summary at 320 px');
  });

  test('S55 without a vendor profile, steps 1 – 4 with their error summaries, step 5 with the preview and the success need no horizontal scrolling (Figma S55-M)', async ({ page }, testInfo) => {
    // Nothing is published: the seeded user has no profile; the vendor profile of the second visit,
    // the preview and the publication are routed answers, so no account and no directory changes.
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    // R-VEN-01: without a vendor or auditor profile, the profile creation comes first
    await page.goto('/beitragen/pruefergebnis');
    await expect(page.getByRole('heading', { level: 1, name: 'Prüfergebnis veröffentlichen' })).toBeVisible();
    await expect(main.getByText(/^Um ein Prüfergebnis zu veröffentlichen, legen Sie zuerst ein Beitragsprofil/)).toBeVisible();
    await expect(main.getByRole('button', { name: 'Neues Beitragsprofil anlegen' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S55 without a vendor profile at 320 px');

    await page.route('**/api/v1/contributor-profiles', (route) =>
      route.request().method() === 'GET'
        ? route.fulfill({ json: [{ id: '0e2e0000-0000-4000-8000-0000000000c5', displayName: 'Prüfstelle für barrierefreie Informationstechnik', kind: 'auditor', createdAt: '2026-12-01T09:00:00Z' }] })
        : route.continue(),
    );
    await page.reload();

    // Step 1 with the text line instead of the step list, checked empty (R-VEN-02, Figma S55-M)
    await expect(main.getByText('Schritt 1 von 5: Produkt')).toBeVisible();
    // Material adds `mat-form-field-animations-enabled` 300 ms after a field starts (see register.spec.ts)
    await expect(main.locator('mat-form-field', { has: page.getByRole('textbox', { name: 'Produktname' }) })).toHaveClass(/mat-form-field-animations-enabled/);
    await expectReflow(page);
    await main.getByRole('button', { name: 'Weiter', exact: true }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S55 step 1 with the error summary at 320 px');

    await main.getByRole('textbox', { name: 'Produktname' }).fill('Bewerbermanagementsystem für Kommunalverwaltungen und Zweckverbände');
    await main.getByRole('textbox', { name: 'Anbieter' }).fill('Beispiel Software für die öffentliche Verwaltung GmbH');
    // `pa-filter-option` takes its state from the page after the click, so `check()` would read it too early
    const web = main.getByRole('checkbox', { name: 'Website oder Webanwendung', exact: true });
    await web.click();
    await expect(web).toBeChecked();
    // A name of the seeded directory may be offered: then „Keines davon“ is chosen
    await main.getByRole('button', { name: 'Weiter', exact: true }).click();
    const newProduct = main.getByRole('radio', { name: /^Keines davon/ });
    const stepTwo = main.getByRole('heading', { level: 2, name: 'Prüfung' });
    await expect(stepTwo.or(newProduct)).toBeVisible();
    if (await newProduct.isVisible()) {
      await newProduct.check();
      await main.getByRole('button', { name: 'Weiter', exact: true }).click();
    }

    // Step 2 with „Ja“, one evidence card and its error summary (R-VEN-03, Figma S55-2)
    await expect(stepTwo).toBeFocused();
    await main.getByRole('radio', { name: 'Ja' }).check();
    await main.getByRole('textbox', { name: 'Prüfende Stelle' }).fill('Prüfstelle für barrierefreie Informationstechnik der Freien und Hansestadt Hamburg');
    await main.getByRole('button', { name: 'Weiter', exact: true }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S55 step 2 with an evidence card and the error summary at 320 px');

    // At 320 px the empty select's label covers its centre, so the list opens from the keyboard
    await main.getByRole('combobox', { name: 'Art der Prüfung' }).press('Enter');
    await page.getByRole('option', { name: 'BIK BITV-Test (Web)' }).click();
    await main.getByRole('textbox', { name: 'Datum der Prüfung' }).fill('14.03.2026');
    await main.getByRole('button', { name: 'Weiter', exact: true }).click();

    // Step 3 with the product parts and K6 in its compact form (R-VEN-04)
    await expect(main.getByRole('heading', { level: 2, name: 'Kriterien (optional)' })).toBeFocused();
    const audio = main.getByRole('checkbox', { name: 'Audio', exact: true });
    await audio.click();
    await expect(audio).toBeChecked();
    await expect(main.locator('pa-assessment-input').first()).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S55 step 3 with K6 at 320 px');

    // Step 4 with its error summary (R-VEN-05, Figma step 4 `2027:1125`, S55-E)
    await main.getByRole('button', { name: 'Ohne Kriterien weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Zustimmung' })).toBeFocused();
    await expect(main.locator('mat-form-field', { has: page.getByRole('textbox', { name: 'Zustimmung erteilt von' }) })).toHaveClass(/mat-form-field-animations-enabled/);
    await main.getByRole('button', { name: 'Weiter', exact: true }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S55 step 4 with the error summary at 320 px');

    await main.getByRole('textbox', { name: 'Zustimmung erteilt von' }).fill('Leitung Qualitätsmanagement und Barrierefreiheit');
    await main.getByRole('textbox', { name: 'für (auftraggebende Stelle)' }).fill('Beispiel Software für die öffentliche Verwaltung GmbH');
    await main.getByRole('textbox', { name: 'Datum der Zustimmung' }).fill('14.03.2026');
    const confirm = main.getByRole('checkbox', { name: /^Ich bestätige, dass die auftraggebende Stelle/ });
    await confirm.check();

    // Step 5 with the preview of the real entry card (R-VEN-06); the answers are routed
    const NO_ID = '00000000-0000-0000-0000-000000000000';
    await page.route('**/api/v1/directory/vendor-publications/preview', (route) =>
      route.fulfill({
        json: {
          product: { id: NO_ID, name: 'Bewerbermanagementsystem für Kommunalverwaltungen und Zweckverbände', vendor: 'Beispiel Software für die öffentliche Verwaltung GmbH' },
          entry: {
            id: NO_ID, channel: 'vendorOrAuditor', originKind: 'vendorPublication',
            contributor: { displayName: 'Prüfstelle für barrierefreie Informationstechnik', kind: 'auditor' },
            version: 1, publishedAt: '2026-12-14T09:00:00+00:00', catalogRelease: 'T.1', wasTested: true, ageInMonths: 0, isStale: false,
            documentation: { testEvidences: [{ kind: 'procedure', testType: 'BIK BITV-Test (Web)', testedBy: 'Prüfstelle für barrierefreie Informationstechnik der Freien und Hansestadt Hamburg', testDate: '2026-03-14', testedVersion: null, evidenceUrl: null }] },
            fulfillment: null,
            context: { source: 'vendorDeclared', appTypes: [{ id: 'web', name: 'Website oder Webanwendung' }], useCases: [] },
            procedureAnswers: null,
          },
        },
      }),
    );
    await page.route('**/api/v1/directory/vendor-publications', (route) =>
      route.request().method() === 'POST'
        ? route.fulfill({ json: { softwareProductId: '0e2e0000-0000-4000-8000-0000000000d1', entryId: '0e2e0000-0000-4000-8000-0000000000d2', versionNumber: 1, publishedAt: '2026-12-14T09:00:00+00:00' } })
        : route.continue(),
    );
    await main.getByRole('button', { name: 'Weiter', exact: true }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Vorschau und Veröffentlichen' })).toBeFocused();
    await main.getByRole('radio', { name: /^Prüfstelle für barrierefreie Informationstechnik/ }).check();
    await expect(main.getByRole('region', { name: 'So erscheint Ihr Eintrag' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S55 step 5 with the preview at 320 px');

    // The success in place (owner decision S8-20 1 (a))
    await main.getByRole('button', { name: 'Prüfergebnis veröffentlichen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Prüfergebnis veröffentlicht' })).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S55 success at 320 px');
  });

  test('S81 with two requests, the dialog „Ablehnen“ with its error summary and the merge with its confirmation needs no horizontal scrolling', async ({ page }, testInfo) => {
    // No seeded E2E user holds PlatformAdmin, and nothing may be decided or merged on the shared
    // stack: the probe's answer gains the role, the list and the matches are routed answers, the
    // dialog „Ablehnen“ is submitted empty and both dialogs are cancelled (owner decision S8-23 4 (a)).
    const longName = 'Personalverwaltungssoftware für Kommunalverwaltungen und Zweckverbände';
    const longVendor = 'Beispielhafte Softwaregesellschaft für öffentliche Verwaltungen mbH';
    const product = (id: string, name: string, vendor: string | null, websiteUrl: string | null) => ({
      id: `0e2e0000-0000-4000-8000-0000000000${id}`,
      name,
      vendor,
      websiteUrl,
    });
    await page.route('**/api/v1/auth/session', async (route) => {
      if (route.request().method() !== 'GET') return route.fallback();
      const response = await route.fetch();
      const body = (await response.json()) as { user: { roles: string[] } | null };
      if (body.user) body.user.roles = [...body.user.roles, 'PlatformAdmin'];
      return route.fulfill({ response, json: body });
    });
    await page.route('**/api/v1/admin/product-identity-requests', (route) =>
      route.request().method() === 'GET'
        ? route.fulfill({
            json: {
              total: 2,
              requests: [
                {
                  id: '0e2e0000-0000-4000-8000-0000000000a1',
                  name: longName,
                  vendor: longVendor,
                  websiteUrl: 'https://www.personalverwaltung-fuer-kommunen.example.invalid/produkte/bewerbermanagement',
                  createdAt: '2026-12-10T09:00:00Z',
                  matches: [product('b1', `${longName} Plus`, longVendor, null), product('b2', 'Personalverwaltung Kommunal', null, null)],
                },
                { id: '0e2e0000-0000-4000-8000-0000000000a2', name: 'BewerberPortal', vendor: 'Portal AG', websiteUrl: null, createdAt: '2026-12-11T09:00:00Z', matches: [] },
              ],
            },
          })
        : route.abort(),
    );
    await page.route((url) => url.pathname.endsWith('/api/v1/directory/products/identity-matches'), (route) =>
      route.fulfill({
        json: {
          matches: [
            product('c1', longName, longVendor, 'https://www.personalverwaltung-fuer-kommunen.example.invalid/produkte'),
            product('c2', `${longName} Plus`, null, null),
          ],
        },
      }),
    );
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    // S81 (R-ADM-02): two cards, the matches before the buttons
    await page.goto('/verwaltung/produktvorschlaege');
    await expect(main.getByRole('heading', { level: 1, name: 'Produktvorschläge' })).toBeVisible();
    await expect(main.getByRole('listitem')).toHaveCount(2);
    await expect(main.getByText(/^Ähnliche Produkte im Verzeichnis:/)).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S81 at 320 px');

    // „Ablehnen“ submitted empty: the error summary; „Abbrechen“ rejects nothing
    await main.getByRole('listitem').first().getByRole('button', { name: 'Ablehnen' }).click();
    const reject = page.getByRole('dialog', { name: `Vorschlag „${longName}“ ablehnen` });
    const reason = reject.getByRole('textbox', { name: 'Begründung für die vorschlagende Person' });
    await expect(reason).toBeFocused();
    // Material adds `mat-form-field-animations-enabled` 300 ms after a field starts (see register.spec.ts)
    await expect(reject.locator('mat-form-field.mat-form-field-animations-enabled')).toHaveCount(1);
    await reject.getByRole('button', { name: 'Ablehnen' }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S81 „Ablehnen“ with the error summary at 320 px');
    await reject.getByRole('button', { name: 'Abbrechen' }).click();
    await expect(reject).toBeHidden();

    // The merge: both searches with long matches, then the confirmation; „Abbrechen“ merges nothing
    await main.getByRole('textbox', { name: 'Welches Produkt ist doppelt?' }).fill('Personal');
    await main.getByRole('group', { name: 'Gefundene Produkte' }).getByRole('radio', { name: new RegExp(`^${longName} Plus`) }).check();
    await main.getByRole('textbox', { name: `In welches Produkt soll „${longName} Plus“ aufgehen?` }).fill('Personal');
    const target = main.getByRole('group', { name: 'Gefundene Produkte' }).nth(1);
    await expect(target.getByRole('radio')).toHaveCount(1);
    await target.getByRole('radio').check();
    await expectReflow(page);
    await main.getByRole('button', { name: 'Zusammenführen' }).click();
    const merge = page.getByRole('dialog', { name: 'Produkte zusammenführen' });
    await expect(merge.getByRole('heading', { level: 2 })).toBeFocused();
    await expect(merge.getByText(`„${longName} Plus“ geht in „${longName}“ auf.`)).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S81 merge confirmation at 320 px');
    await merge.getByRole('button', { name: 'Abbrechen' }).click();
    await expect(merge).toBeHidden();
  });

  test('S13 fills the screen with its actions at the bottom and needs no horizontal scrolling', async ({ page }, testInfo) => {
    await toStep4(page);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Ihre Kriterienliste' })).toBeFocused();
    await page.getByRole('button', { name: 'Liste exportieren' }).click();
    const dialog = page.getByRole('dialog', { name: 'Kriterienliste exportieren' });
    await expect(dialog).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S13 at 320 px');

    // Full screen (S13-M): the dialog covers the viewport, and „Datei herunterladen“ is inside it.
    const box = await dialog.boundingBox();
    expect(box).toMatchObject({ x: 0, y: 0, width: ZOOM_400.width, height: ZOOM_400.height });
    await expect(dialog.getByRole('button', { name: 'Datei herunterladen' })).toBeInViewport();
  });
});
