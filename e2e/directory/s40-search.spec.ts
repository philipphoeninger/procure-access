// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { chooseFirstOption } from '../support/combobox';
import { EMPTY_SEARCH_TERM, HR_USE_CASE, OFFICE_SEARCH, SEEDED_PRODUCT_COUNT } from '../support/directory';
import { arrowToOption, settled, tabTo } from '../support/keyboard';

/**
 * S40 „Produktverzeichnis“ (S7-26; R-DIR-01 – R-DIR-07) on the seeded test directory of the E2E
 * stack (S7-24), keyboard only, with axe in both appearances (A11Y-01, A11Y-08). The URL holds the
 * search (R-DIR-03): a reload and the back button show the same results. The directory is only
 * read here, so the seeded counts of `support/directory.ts` hold.
 */
const WIDE = { width: 1280, height: 900 };
const COMPACT = { width: 360, height: 780 };

const main = (page: Page) => page.getByRole('main');
const searchField = (page: Page) => page.getByRole('textbox', { name: 'Produkt oder Anbieter suchen' });
const useCaseField = (page: Page) => page.getByRole('combobox', { name: 'Verwendungszweck' });
const count = (page: Page, text: string) => main(page).getByText(text, { exact: true });
const results = (page: Page) => main(page).getByRole('list').getByRole('listitem');

async function openPage(page: Page, viewport: { width: number; height: number }, path = '/produkte'): Promise<void> {
  await page.setViewportSize(viewport);
  await page.goto(path);
  await expect(page.getByRole('heading', { level: 1, name: 'Produktverzeichnis' })).toBeVisible();
  await expect(main(page).getByText(/Produkte? gefunden\.|Kein Produkt gefunden\./).first()).toBeVisible();
}

/** Material fades text in once per field after it starts; axe must see the settled colours (#339). */
async function fieldsSettled(page: Page): Promise<void> {
  const fields = main(page).locator('mat-form-field:visible');
  await expect(main(page).locator('mat-form-field.mat-form-field-animations-enabled:visible')).toHaveCount(await fields.count());
  await settled(main(page));
}

test.describe('S40 Produktverzeichnis', () => {
  test('INV:A11Y-01 INV:A11Y-08 „Produkte“ in the header opens S40 with every seeded product, 20 per page', async ({ page }, testInfo) => {
    await page.setViewportSize(WIDE);
    await page.goto('/');
    const link = page.getByRole('navigation', { name: 'Hauptnavigation' }).getByRole('link', { name: 'Produkte' });
    await tabTo(page, link);
    await page.keyboard.press('Enter');

    await expect(page).toHaveURL(/\/produkte$/);
    await expect(page.getByRole('heading', { level: 1, name: 'Produktverzeichnis' })).toBeVisible();
    await expect(link).toHaveAttribute('aria-current', 'page');
    await expect(count(page, `${SEEDED_PRODUCT_COUNT} Produkte gefunden.`)).toBeVisible();
    await expect(results(page)).toHaveCount(20);
    await expect(main(page).getByText(`1 – 20 von ${SEEDED_PRODUCT_COUNT}`)).toBeVisible();
    await expect(main(page).getByText(/Die Reihenfolge richtet sich nur nach Name/)).toBeVisible();
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'S40 with every seeded product');
  });

  test('searches as the user types, keeps the search in the URL and shows it again after a reload (R-DIR-01, R-DIR-03)', async ({ page }) => {
    await openPage(page, WIDE);

    await searchField(page).focus();
    await page.keyboard.type(OFFICE_SEARCH.text);

    await expect(count(page, `${OFFICE_SEARCH.count} Produkte gefunden.`)).toBeVisible();
    await expect(page).toHaveURL(/\?q=Beispiel(%20|\+)Office$/);
    await expect(results(page)).toHaveCount(OFFICE_SEARCH.count);
    await expect(main(page).getByRole('button', { name: 'Nächste Seite' })).toHaveCount(0);

    await page.reload();

    await expect(count(page, `${OFFICE_SEARCH.count} Produkte gefunden.`)).toBeVisible();
    await expect(searchField(page)).toHaveValue(OFFICE_SEARCH.text);
  });

  test('INV:A11Y-01 INV:A11Y-08 a use case filters on entry context with its note before the order note; back shows the earlier results (R-DIR-02, R-DIR-03)', async ({ page }, testInfo) => {
    await openPage(page, WIDE);

    await useCaseField(page).focus();
    await page.keyboard.type('HR');
    await chooseFirstOption(page, useCaseField(page), HR_USE_CASE.name);

    await expect(count(page, `${HR_USE_CASE.count} Produkte gefunden.`)).toBeVisible();
    await expect(page).toHaveURL(/useCase=/);
    const notice = main(page).locator('pa-notice');
    await expect(notice).toHaveCount(1);
    await expect(notice.locator('p').first()).toContainText(`Verwendungszweck „${HR_USE_CASE.name}“`);
    await expect(notice.locator('p').last()).toContainText('Die Reihenfolge richtet sich nur nach Name');
    await expect(results(page).first()).toContainText(`für „${HR_USE_CASE.name}“`);
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'S40 with a use case');

    await page.goBack();

    await expect(count(page, `${SEEDED_PRODUCT_COUNT} Produkte gefunden.`)).toBeVisible();
    await expect(useCaseField(page)).toHaveValue('');
  });

  test('pages with the paginator and sorts only by name, publication or entries (R-DIR-04, R-DIR-06)', async ({ page }) => {
    await openPage(page, WIDE);

    const nextPage = main(page).getByRole('button', { name: 'Nächste Seite' });
    await tabTo(page, nextPage);
    await page.keyboard.press('Enter');
    await expect(main(page).getByText(`21 – ${SEEDED_PRODUCT_COUNT} von ${SEEDED_PRODUCT_COUNT}`)).toBeVisible();
    await expect(page).toHaveURL(/\?page=2$/);
    await expect(results(page)).toHaveCount(SEEDED_PRODUCT_COUNT - 20);

    const sort = main(page).getByRole('combobox', { name: 'Sortieren nach' });
    await sort.focus();
    await page.keyboard.press('Enter');
    await expect(page.getByRole('listbox').getByRole('option')).toHaveText(['Name', 'Zuletzt veröffentlicht', 'Anzahl der Einträge']);
    await arrowToOption(page, 'Anzahl der Einträge');
    await page.keyboard.press('Enter');

    await expect(page).toHaveURL(/\?sort=entries$/);
    await expect(main(page).getByText(`1 – 20 von ${SEEDED_PRODUCT_COUNT}`)).toBeVisible();
  });

  test('INV:A11Y-01 INV:A11Y-08 shows the empty state without „Produkt vorschlagen“ until S52 (R-DIR-07)', async ({ page }, testInfo) => {
    await openPage(page, WIDE, `/produkte?q=${EMPTY_SEARCH_TERM}`);

    await expect(main(page).getByText(/^Kein Produkt gefunden\. Prüfen Sie die Schreibweise/)).toBeVisible();
    await expect(results(page)).toHaveCount(0);
    await expect(main(page).getByRole('button', { name: 'Produkt vorschlagen' })).toHaveCount(0);
    await expect(main(page).getByRole('link', { name: 'Produkt vorschlagen' })).toHaveCount(0);
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'S40 without a result');
  });

  test('INV:A11Y-01 INV:A11Y-08 at 360 px the filters and the sort sit in the closed disclosure, which counts the active filters (Handoff §2.2)', async ({ page }, testInfo) => {
    await openPage(page, COMPACT, '/produkte?channel=independent');

    const toggle = main(page).getByRole('button', { name: 'Filter und Sortierung (1 aktiv)' });
    await expect(toggle).toHaveAttribute('aria-expanded', 'false');
    await expect(useCaseField(page)).toBeHidden();

    await tabTo(page, toggle);
    await page.keyboard.press('Enter');

    await expect(toggle).toHaveAttribute('aria-expanded', 'true');
    await expect(useCaseField(page)).toBeVisible();
    await expect(main(page).getByRole('checkbox', { name: 'Angaben der Anbieterseite' })).not.toBeChecked();
    await expect(main(page).getByRole('checkbox', { name: 'Unabhängige Angaben' })).toBeChecked();
    await expect(main(page).getByRole('combobox', { name: 'Sortieren nach' })).toBeVisible();
    await expect(main(page).getByText(/Anwendungstyp und Prüfverfahren: Mehrfachauswahl\./)).toBeVisible();
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'S40 at 360 px with the open disclosure');
  });
});
