// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { nextSearchTotal, OFFICE_PRODUCT, SEEDED_PRODUCT_COUNT } from '../support/directory';

/**
 * Smoke test of the E2E stack: the client is served, its German texts load, and data comes
 * from the API and the seeded database. Journeys (J1 from S1-19 on) live in e2e/journeys/.
 * Since S8-25 the data comes from the directory the API seeds (S7-24), not from the legacy
 * product table, which is gone.
 */
test.describe('E2E stack', () => {
  test('serves the client with its German texts', async ({ page }) => {
    await page.goto('/');

    // The start page title (UX copy shell.pageTitle.home + pageTitle.home) is built from de.json.
    await expect(page).toHaveTitle('ProcureAccess – Barrierefreie Software beschaffen');
    await expect(page.getByRole('heading', { level: 1, name: 'Barrierefreie Software beschaffen – Schritt für Schritt' })).toBeVisible();
  });

  test('lists the seeded directory from the API', async ({ page }) => {
    await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);

    const main = page.getByRole('main');
    await expect(page.getByRole('heading', { level: 1, name: 'Produktverzeichnis' })).toBeVisible();
    await expect(main.getByRole('link', { name: OFFICE_PRODUCT.name, exact: true }).first()).toBeVisible();

    // J2 publishes while it runs: the count of the answer, at least the seeded products (S8-15 D6 (a))
    const searched = nextSearchTotal(page, (params) => !params.has('q'));
    await page.goto('/produkte');
    const total = await searched;
    expect(total).toBeGreaterThanOrEqual(SEEDED_PRODUCT_COUNT);
    await expect(main.getByText(`${total} Produkte gefunden.`, { exact: true })).toBeVisible();
  });
});
