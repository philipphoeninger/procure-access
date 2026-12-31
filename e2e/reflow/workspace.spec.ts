// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { signInThroughApi } from '../support/session';
import { EMPTY_SEARCH_TERM, OFFICE_PRODUCT } from '../support/directory';
import { E2E_ORGANIZATION, ORG_OWNER, ORG_READER, TEST_USER_PASSWORD } from '../support/users';
import { ZOOM_400, expectNoCutLabels, expectReflow, routeCandidate } from '../support/reflow';
import { routeExternalLinks } from '../support/settings';

/**
 * Reflow of the workspace (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): the project list S30 and the create dialog S31 since S6-13; the product form
 * S33 and S34 Überblick with its tabs since S6-16; the project overview S32 with its menu and the dialog
 * „Projekt bearbeiten“ since S6-14; the evidence tab S34a since S6-17; the assessment tab S34b since
 * S6-19; the conflict dialog S37 over „Projekt bearbeiten“ since S6-21a; S34a and S34b read only for a
 * Reader since S6-22. S32's dialog „Kriterienliste ersetzen“ with its warning since S7-07; S32's dialog
 * „Produkt aus dem Verzeichnis übernehmen“ and S41's chooser „Zu welchem Projekt hinzufügen?“, each
 * with its error notice, since S8-21b; S11 of a project's copy with its path (#429). S32's dialog
 * without a result, with the advice note, and S84 „In anderen Verzeichnissen suchen“ since S9-20.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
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

  test('S32\'s dialog „Produkt aus dem Verzeichnis übernehmen“ without a result, with the advice note, and S84 need no horizontal scrolling (R-ADV-01, R-EXT-02)', async ({ page }, testInfo) => {
    // Both settings and the project are answered here; nothing is stored
    const projectId = '0e2e0000-0000-4000-8000-0000000000f4';
    await routeExternalLinks(page, {
      adviceUrl: 'https://beratung.example/kontakt',
      externalDirectories: [
        {
          name: 'Verzeichnis barrierefreier Fachanwendungen für die öffentliche Verwaltung',
          url: 'https://verzeichnis.example/',
          description: 'Ein Beispiel mit einer Beschreibung, die bei 320 Pixeln Breite über mehrere Zeilen läuft.',
        },
        { name: 'Softwareverzeichnis', url: 'https://software.example/', description: null },
      ],
    });
    await page.route(`**/api/v1/projects/${projectId}`, (route) =>
      route.fulfill({
        status: 200,
        headers: { ETag: '"1-1"' },
        json: {
          id: projectId,
          organizationId: E2E_ORGANIZATION.id,
          name: 'Zeiterfassung',
          status: 'open',
          productCount: 0,
          createdAt: '2026-12-30T09:00:00Z',
          modifiedAt: '2026-12-30T09:00:00Z',
          criteriaList: null,
          criteriaListLocked: false,
          candidates: [],
        },
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/projekte/${projectId}`);
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: 'Zeiterfassung' })).toBeVisible();
    const addProduct = main.getByRole('button', { name: 'Produkt hinzufügen' });

    // The empty result of the directory search with the advice note
    await addProduct.click();
    await page.getByRole('menuitem', { name: 'Aus dem Produktverzeichnis übernehmen' }).click();
    const fromDirectory = page.getByRole('dialog', { name: 'Produkt aus dem Verzeichnis übernehmen' });
    const search = fromDirectory.getByRole('textbox', { name: 'Produkt oder Anbieter suchen' });
    await expect(search).toBeFocused();
    await search.fill(EMPTY_SEARCH_TERM);
    await search.press('Enter');
    await expect(fromDirectory.getByRole('link', { name: 'Zur Beratung des Projekts WERTE.IT (öffnet in neuem Tab)' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S32 dialog without a result, with the advice note at 320 px');
    await page.keyboard.press('Escape');
    await expect(fromDirectory).toBeHidden();

    // S84: the title first, the links, and the focus back on the menu button
    await addProduct.click();
    await page.getByRole('menuitem', { name: 'In anderen Verzeichnissen suchen' }).click();
    const external = page.getByRole('dialog', { name: 'In anderen Verzeichnissen suchen' });
    await expect(external.getByRole('heading', { level: 2 })).toBeFocused();
    await expect(external.getByRole('link')).toHaveCount(2);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S84 „In anderen Verzeichnissen suchen“ at 320 px');
    await external.getByRole('button', { name: 'Schließen' }).click();
    await expect(external).toBeHidden();
    await expect(addProduct).toBeFocused();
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
    // The empty fields of the third card show their whole labels, above the field below 600 px (#586)
    await expectNoCutLabels(page);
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
});
