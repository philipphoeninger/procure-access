// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { registerConfirmedAccount } from '../support/accounts';
import { expectNoAxeViolations } from '../support/axe';
import { EMPTY_SEARCH_TERM, OFFICE_PRODUCT } from '../support/directory';
import { settled } from '../support/keyboard';
import { ZOOM_400, expectReflow } from '../support/reflow';
import { signInThroughApi } from '../support/session';
import { routeExternalLinks } from '../support/settings';

/**
 * Reflow of the directory (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): the directory search S40 with its open disclosure, results and paginator
 * since S7-26; the product page S41 with an open card since S7-28b; the entry detail S42 with its list
 * per criterion since S7-29; the dialog S90 „Eintrag melden“ with its errors, its counter and its
 * confirmation since S9-14; the empty state of S40 with the advice note since S9-20.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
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

  test('S40 without a result shows the advice note only while its address is configured, and needs no horizontal scrolling (R-ADV-01)', async ({ page }, testInfo) => {
    const advice = page.getByRole('link', { name: 'Zur Beratung des Projekts WERTE.IT (öffnet in neuem Tab)' });
    const suggest = page.getByRole('main').getByRole('link', { name: 'Produkt vorschlagen' });
    // The stack configures no address: no note
    await page.goto(`/produkte?q=${EMPTY_SEARCH_TERM}`);
    await expect(suggest).toBeVisible();
    await expect(advice).toHaveCount(0);

    await routeExternalLinks(page, { adviceUrl: 'https://beratung.example/kontakt' });
    await page.goto(`/produkte?q=${EMPTY_SEARCH_TERM}`);
    await expect(suggest).toBeVisible();
    await expect(advice).toHaveAttribute('href', 'https://beratung.example/kontakt');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S40 without a result, with the advice note at 320 px');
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

  test('S90 „Eintrag melden“ with its errors, its counter and its confirmation needs no horizontal scrolling', async ({ page }, testInfo) => {
    // An account of its own: it sends a report, one per user and entry
    const address = `reflow-s90-${testInfo.project.name}-${Date.now()}@example.invalid`;
    const password = 'e2e-Passwort-lang-genug';
    await registerConfirmedAccount(page.request, address, password);
    await signInThroughApi(page, address, password);
    await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);
    await page
      .getByRole('main')
      .getByRole('listitem')
      .filter({ hasText: OFFICE_PRODUCT.vendor })
      .getByRole('link', { name: OFFICE_PRODUCT.name, exact: true })
      .first()
      .click();
    await page.locator('pa-report-card').first().getByRole('button', { name: 'Eintrag melden' }).click();
    const dialog = page.getByRole('dialog', { name: 'Eintrag melden' });
    await expect(dialog.getByRole('heading', { level: 2 })).toBeFocused();
    await expectReflow(page);
    // Each reason is a line of at least 48 px (Handoff §5.3 „Step 7: S90“)
    for (const option of await dialog.locator('mat-radio-button').all()) {
      expect((await option.boundingBox())!.height).toBeGreaterThanOrEqual(48);
    }

    // The errors with the summary, then a long description with its counter
    await expect(dialog.locator('mat-form-field.mat-form-field-animations-enabled')).toHaveCount(1);
    await dialog.getByRole('button', { name: 'Meldung senden' }).click();
    await expect(dialog.getByRole('link', { name: /Bitte wählen Sie eine Option\./ })).toBeVisible();
    await settled(dialog);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S90 with errors at 320 px');
    await dialog.getByRole('radio', { name: 'Anderer Grund' }).click();
    await dialog.getByRole('textbox', { name: 'Beschreibung' }).fill('Falsch. '.repeat(240));
    await expect(dialog.getByText('1919 von 2000 Zeichen')).toBeVisible();
    await expectReflow(page);

    await dialog.getByRole('button', { name: 'Meldung senden' }).click();
    const sent = page.getByRole('dialog', { name: 'Meldung gesendet' });
    await expect(sent.getByRole('heading', { level: 2 })).toBeFocused();
    await settled(sent);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S90 sent at 320 px');
  });
});
