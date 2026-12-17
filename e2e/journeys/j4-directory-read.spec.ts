// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Locator, type Page } from '@playwright/test';
import { organizationOfAccount, registerConfirmedAccount, saveListThroughApi } from '../support/accounts';
import { expectNoAxeViolations } from '../support/axe';
import { OFFICE_PRODUCT } from '../support/directory';
import { arrowToOption, isShownInsteadOf, settled, tabTo } from '../support/keyboard';

/**
 * J4, directory read (TESTING §5.4, Flow C), with the keyboard only (A11Y-02): the test never
 * clicks, taps or moves the pointer, as J1 – J3 and J7. Axe runs on the states in both appearances
 * (A11Y-01, A11Y-08), and every browser project runs it at its own viewport.
 *
 * An anonymous visitor opens „Beispiel Office“ of „Beispiel GmbH“ from S40: S41 shows the public
 * variant — the hint to sign in, no compare select, „Eingeschätzte Kriterien“. The visitor signs in
 * through S01 over the page (the header's „Anmelden“, in the menu „Menü“ on a small screen) and
 * stays on S41, which now offers the lists of the user's organisation; choosing one compares the
 * same product with it (R-ENT-04, TEN-03). Every row and the open card of the Kanal-1 entry show the
 * eight counts in their fixed order — the seven values and „Damals nicht im Katalog“ (SIG-07,
 * SIG-08) — and „Welche Nachweise gibt es?“ in a region of its own (SIG-09). „Eintrag ansehen“
 * opens S42, which keeps the comparison (owner decision S7-29 D1 (a)) and shows the same.
 *
 * The seeded E2E organisation must not be changed and has no saved list (TD-109, #515): the test
 * registers its own account with an organisation and a list of T.1 through the API
 * (`support/accounts.ts`). The directory is only read.
 */
const PASSWORD = 'e2e-Passwort-lang-genug';

/** The eight counts of a comparison in their fixed order (SIG-08; `assessment.value.*`, `signals.fulfillment.notCovered.term`). */
const EIGHT_COUNTS = [
  'Erfüllt',
  'Leichte Einschränkung',
  'Einschränkung',
  'Barriere',
  'Blockade',
  'Nicht anwendbar',
  'Nicht eingeschätzt',
  'Damals nicht im Katalog',
];

const main = (page: Page) => page.locator('main');
const heading = (page: Page) => main(page).getByRole('heading', { level: 1 });
const announcement = (page: Page) => page.locator('.cdk-live-announcer-element');

/**
 * „Anmelden“ of the header, or of the menu „Menü“ where the header is compact, with the keyboard:
 * backwards from the H1, because the header comes before it (Firefox does not wrap Tab from the
 * end of the page back into it).
 */
async function openSignIn(page: Page): Promise<void> {
  const login = page.getByRole('banner').getByRole('button', { name: 'Anmelden' });
  const menu = page.getByRole('button', { name: 'Menü', exact: true });
  if (await isShownInsteadOf(login, menu)) {
    await tabTo(page, login, 'Shift+Tab');
  } else {
    await tabTo(page, menu, 'Shift+Tab');
    await page.keyboard.press('Enter');
    const drawer = page.getByRole('dialog', { name: 'Menü' });
    await expect(drawer).toBeVisible();
    await tabTo(page, drawer.getByRole('button', { name: 'Anmelden' }));
  }
  await page.keyboard.press('Enter');
  await expect(main(page).getByRole('heading', { level: 1, name: 'Anmelden' })).toBeFocused();
}

/**
 * K1 of a comparison: its heading names the list, its rows are the eight counts in their order,
 * each a number of criteria; „Welche Nachweise gibt es?“ is its own region, never inside it (SIG-09).
 */
async function expectComparedCard(card: Locator, listName: string): Promise<void> {
  const fulfillment = card.getByRole('region', { name: `Abgleich mit Ihrer Kriterienliste „${listName}“` });
  await expect(fulfillment).toBeVisible();
  await expect(fulfillment.locator('dt')).toHaveText(EIGHT_COUNTS);
  for (const count of await fulfillment.locator('dd:not(.pa-fulfillment__explain)').all()) {
    await expect(count).toHaveText(/^\d+ Kriteri(um|en)$/);
  }
  const documentation = card.getByRole('region', { name: 'Welche Nachweise gibt es?' });
  await expect(documentation).toBeVisible();
  await expect(documentation.getByRole('region')).toHaveCount(0);
  await expect(fulfillment.getByRole('region')).toHaveCount(0);
  await expect(card.getByRole('region', { name: 'Eingeschätzte Kriterien' })).toHaveCount(0);
}

test.describe('J4 directory read (R-ENT-01, R-ENT-04, R-ENT-09)', () => {
  test('INV:A11Y-02 INV:A11Y-01 INV:A11Y-08 INV:TEN-03 INV:SIG-08 INV:SIG-09 an anonymous visitor opens a product, signs in and compares it on S41 and S42 with a list of the own organisation', async ({
    page,
  }, testInfo) => {
    const suffix = `${testInfo.project.name}-${Date.now()}`;
    const address = `j4-${suffix}@example.invalid`;
    const listName = `J4 Bürosoftware ${suffix}`;

    // A confirmed account with an organisation of its own and one saved list of T.1; then signed out again
    await registerConfirmedAccount(page.request, address, PASSWORD);
    const organizationId = await organizationOfAccount(page.request, address, PASSWORD, `J4 Stadt ${suffix}`);
    await saveListThroughApi(page.request, organizationId, listName);
    await page.context().clearCookies();

    // S40 → S41, signed out: the public variant (R-ENT-04)
    await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);
    const result = main(page)
      .getByRole('listitem')
      .filter({ has: page.getByRole('link', { name: OFFICE_PRODUCT.name, exact: true }) })
      .filter({ hasText: OFFICE_PRODUCT.vendor })
      .first()
      .getByRole('link', { name: OFFICE_PRODUCT.name, exact: true });
    await expect(result).toBeVisible();
    await tabTo(page, result);
    await page.keyboard.press('Enter');
    await expect(heading(page)).toHaveText(OFFICE_PRODUCT.name);
    await expect(heading(page)).toBeFocused();
    const productUrl = page.url();
    await expect(main(page).getByText('Melden Sie sich an, um die Einträge mit Ihrer eigenen Kriterienliste abzugleichen.')).toBeVisible();
    await expect(main(page).getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' })).toHaveCount(0);
    const vendor = main(page).getByRole('region', { name: 'Angaben der Anbieterseite' });
    await expect(vendor.locator('pa-entry-row').getByText('Eingeschätzte Kriterien')).toBeVisible();
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j4-s41-public');

    // S01 over the page; after the sign-in S41 stays and offers the organisation's list
    await openSignIn(page);
    const email = main(page).getByLabel('E-Mail-Adresse');
    await tabTo(page, email);
    await email.fill(address);
    const password = main(page).getByLabel('Passwort', { exact: true });
    await tabTo(page, password);
    await password.fill(PASSWORD);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(productUrl);
    await expect(heading(page)).toHaveText(OFFICE_PRODUCT.name);
    await expect(main(page).getByText(/^Melden Sie sich an, um die Einträge/)).toHaveCount(0);

    // The same product against the list (R-ENT-04, TEN-03): focus stays on the select, the change is announced
    const compare = main(page).getByRole('combobox', { name: 'Mit welcher Kriterienliste vergleichen?' });
    await tabTo(page, compare);
    await page.keyboard.press('Enter');
    await arrowToOption(page, listName);
    await page.keyboard.press('Enter');
    await expect(compare).toBeFocused();
    await expect(compare).toContainText(listName);
    await expect(announcement(page)).toContainText(`Abgleich aktualisiert: ${listName}.`);

    // Each row: „Abgleich mit …“ with its eight counts (SIG-08); the documentation apart (SIG-09)
    const independent = main(page).getByRole('region', { name: 'Unabhängige Angaben' });
    for (const row of [vendor.locator('pa-entry-row'), independent.locator('pa-entry-row')]) {
      await expect(row).toHaveCount(1);
      await expect(row.getByText(`Abgleich mit „${listName}“`)).toBeVisible();
      await expect(row.locator('.pa-entry-row__counts li')).toHaveCount(EIGHT_COUNTS.length);
      await expect(row.locator('.pa-entry-row__counts li')).toHaveText(EIGHT_COUNTS.map((value) => new RegExp(`^${value}: \\d+$`)));
      await expect(row.locator('.pa-entry-row__fact--documentation')).toBeVisible();
    }
    // Experience reports carry no counts and no list comparison (SIG-12)
    await expect(independent.locator('pa-report-card')).toHaveCount(OFFICE_PRODUCT.reports);
    await expect(independent.locator('pa-report-card').locator('pa-fulfillment-breakdown, pa-tested-status')).toHaveCount(0);
    await expect(independent.locator('pa-report-card').getByText(/^Abgleich mit/)).toHaveCount(0);

    // The card of the Kanal-1 entry: K1 against the list, K2 in its own region
    const toggle = vendor.locator('pa-entry-row').getByRole('button', { name: /^Details/ });
    await expect(toggle).toHaveAccessibleName('Details anzeigen');
    await tabTo(page, toggle);
    await page.keyboard.press('Enter');
    await expect(toggle).toHaveAttribute('aria-expanded', 'true');
    await expect(toggle).toBeFocused();
    const card = vendor.getByRole('article');
    await expectComparedCard(card, listName);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j4-s41-compared');

    // S42 keeps the comparison (owner decision S7-29 D1 (a))
    const view = card.getByRole('link', { name: 'Eintrag ansehen' });
    await tabTo(page, view);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/eintraege\/[0-9a-f-]{36}/);
    const entryHeading = main(page).getByRole('heading', { level: 1, name: new RegExp(`^Eintrag von .+ zu ${OFFICE_PRODUCT.name}$`) });
    await expect(entryHeading).toBeFocused();
    await expectComparedCard(main(page).getByRole('article'), listName);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j4-s42-compared');
  });
});
