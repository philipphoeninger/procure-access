// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { signInThroughApi } from '../support/session';
import { CONFIRMED_USER, TEST_USER_PASSWORD } from '../support/users';
import { ZOOM_400, expectReflow } from '../support/reflow';

/**
 * Reflow of the administration (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): S81 with the dialog „Ablehnen“ and the merge confirmation since S8-23.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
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
});
