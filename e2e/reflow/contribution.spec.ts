// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { signInThroughApi } from '../support/session';
import { OFFICE_PRODUCT } from '../support/directory';
import { CONFIRMED_USER, TEST_USER_PASSWORD } from '../support/users';
import { ZOOM_400, expectNoCutLabels, expectReflow } from '../support/reflow';

/**
 * Reflow of the contributions (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): the contributor profile S50 with its error summary since S8-12; the
 * experience report S51 with its criteria list and the product request S52, each with its error
 * summary, since S8-16; „Meine Beiträge“ S53 with its three kinds, a withdrawn item and S36 with the
 * note of a report since S8-18b. „Prüfergebnis veröffentlichen“ S55 without a vendor profile and its
 * steps 1 – 3 (with the error summaries of steps 1 and 2) since S8-19; its step 4 with the error
 * summary, step 5 with the preview and the success since S8-20.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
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
    // Every label of an empty field whole, above the field below 600 px where it is long (#586)
    await expectNoCutLabels(page);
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
    await expectNoCutLabels(page);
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
    await expectNoCutLabels(page);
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
});
