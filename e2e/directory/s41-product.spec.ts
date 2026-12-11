// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { KONTOR_PRODUCT, MERGED_PRODUCT, OFFICE_PRODUCT } from '../support/directory';
import { arrowToOption, settled, tabTo } from '../support/keyboard';

/**
 * S41 „Produktseite“ (S7-28b; R-ENT-01 – R-ENT-08, R-ENT-10) on the seeded test directory of the
 * E2E stack (S7-24), opened from S40, keyboard only, with axe in both appearances (A11Y-01,
 * A11Y-08). Anonymous: the comparison with a list of the user's organisation is a component test,
 * because the seeded organisation must not be changed by a spec. The directory is only read here.
 */
const WIDE = { width: 1280, height: 900 };

const main = (page: Page) => page.getByRole('main');

/** S40 with `search`, then the result of `name` (and `vendor`) by its link, with the keyboard. */
async function openProduct(page: Page, search: string, name: string, vendor?: string): Promise<void> {
  await page.setViewportSize(WIDE);
  await page.goto(`/produkte?q=${encodeURIComponent(search)}`);
  const result = main(page)
    .getByRole('listitem')
    .filter({ has: page.getByRole('link', { name, exact: true }) })
    .filter({ hasText: vendor ?? '' })
    .first();
  const link = result.getByRole('link', { name, exact: true });
  await tabTo(page, link);
  await page.keyboard.press('Enter');
  await expect(page).toHaveURL(/\/produkte\/[0-9a-f-]{36}$/);
  await expect(page.getByRole('heading', { level: 1, name })).toBeVisible();
}

/** Material fades text in once per field after it starts; axe must see the settled colours (#339). */
async function fieldsSettled(page: Page): Promise<void> {
  const fields = main(page).locator('mat-form-field:visible');
  await expect(main(page).locator('mat-form-field.mat-form-field-animations-enabled:visible')).toHaveCount(await fields.count());
  await settled(main(page));
}

test.describe('S41 Produktseite', () => {
  test('INV:A11Y-01 INV:A11Y-08 INV:SIG-09 a result of S40 opens the product with both channels, the reports apart and a card with two signal regions', async ({ page }, testInfo) => {
    await openProduct(page, OFFICE_PRODUCT.name, OFFICE_PRODUCT.name, OFFICE_PRODUCT.vendor);

    await expect(page).toHaveTitle(`${OFFICE_PRODUCT.name} – Produktverzeichnis – ProcureAccess`);
    await expect(main(page).getByText(`Anbieter: ${OFFICE_PRODUCT.vendor}`)).toBeVisible();
    await expect(main(page).getByText(`1 Eintrag der Anbieterseite, 1 unabhängiger Eintrag, ${OFFICE_PRODUCT.reports} Erfahrungsberichte`)).toBeVisible();
    await expect(main(page).getByRole('note').filter({ hasText: 'Ein Gesamturteil gibt es bewusst nicht' })).toBeVisible();
    await expect(main(page).getByText('Melden Sie sich an, um die Einträge mit Ihrer eigenen Kriterienliste abzugleichen.')).toBeVisible();

    const vendor = main(page).getByRole('region', { name: 'Angaben der Anbieterseite' });
    const independent = main(page).getByRole('region', { name: 'Unabhängige Angaben' });
    await expect(vendor.locator('pa-entry-row')).toHaveCount(1);
    await expect(independent.locator('pa-entry-row')).toHaveCount(1);
    await expect(independent.getByRole('heading', { level: 3, name: 'Erfahrungsberichte' })).toBeVisible();
    await expect(independent.locator('pa-report-card')).toHaveCount(OFFICE_PRODUCT.reports);
    await expect(vendor.locator('pa-report-card')).toHaveCount(0);

    const toggle = vendor.locator('pa-entry-row').getByRole('button', { name: /^Details/ });
    await expect(toggle).toHaveAccessibleName('Details anzeigen');
    await tabTo(page, toggle);
    await page.keyboard.press('Enter');
    await expect(toggle).toHaveAttribute('aria-expanded', 'true');
    await expect(toggle).toHaveAccessibleName('Details ausblenden');
    await expect(toggle).toBeFocused();
    const card = vendor.getByRole('article');
    await expect(card.getByText('Auf Barrierefreiheit geprüft:')).toBeVisible();
    await expect(card.getByRole('region', { name: 'Welche Nachweise gibt es?' })).toBeVisible();
    await expect(card.getByRole('region', { name: 'Eingeschätzte Kriterien' })).toBeVisible();

    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'S41 with an open card');
  });

  test('keeps the H2 of an empty channel with its empty text, and sorts by name inside each section (R-ENT-01, R-ENT-05)', async ({ page }) => {
    await openProduct(page, KONTOR_PRODUCT.name, KONTOR_PRODUCT.name);

    const vendor = main(page).getByRole('region', { name: 'Angaben der Anbieterseite' });
    await expect(vendor.getByText('Die Anbieterseite hat zu diesem Produkt noch keine Angaben veröffentlicht.')).toBeVisible();
    await expect(main(page).getByRole('region', { name: 'Unabhängige Angaben' }).locator('pa-entry-row')).toHaveCount(1);

    const sort = main(page).getByRole('combobox', { name: 'Sortieren nach' });
    await expect(sort).toContainText('Zuletzt veröffentlicht');
    await sort.focus();
    await page.keyboard.press('Enter');
    await expect(page.getByRole('listbox').getByRole('option')).toHaveText(['Zuletzt veröffentlicht', 'Name']);
    await arrowToOption(page, 'Name');
    await page.keyboard.press('Enter');
    await expect(sort).toContainText('Name');
    await expect(sort).toBeFocused();
  });

  test('INV:PUB-07 a product shows the entries of the duplicate merged into it, and the duplicate is listed nowhere (R-ADM-02)', async ({ page }) => {
    await openProduct(page, MERGED_PRODUCT.name, MERGED_PRODUCT.name);

    await expect(main(page).getByRole('region', { name: 'Unabhängige Angaben' }).locator('pa-entry-row')).toHaveCount(MERGED_PRODUCT.entries);
    await expect(main(page).getByText(`${MERGED_PRODUCT.entries} unabhängige Einträge`)).toBeVisible();

    await page.goto(`/produkte?q=${encodeURIComponent(MERGED_PRODUCT.duplicate)}`);
    await expect(page.getByRole('heading', { level: 1, name: 'Produktverzeichnis' })).toBeVisible();
    await expect(main(page).getByRole('link', { name: MERGED_PRODUCT.duplicate, exact: true })).toHaveCount(0);
    await expect(main(page).getByRole('link', { name: 'Produkt vorschlagen' })).toBeVisible();
  });

  test('a product address without a page shows „Seite nicht gefunden“', async ({ page }) => {
    await page.goto('/produkte/00000000-0000-0000-0000-000000000000');

    await expect(page.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeVisible();
  });
});
