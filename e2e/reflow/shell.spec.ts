// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { signInThroughApi } from '../support/session';
import { E2E_ORGANIZATION, ORG_OWNER, TEST_USER_PASSWORD } from '../support/users';
import { ZOOM_400, expectReflow } from '../support/reflow';

/**
 * Reflow of the shell (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in `../support/reflow.ts`):
 * the pages of the new shell, the public pages and the link pages of S02 and S03 without a token
 * (S2-18, S5-12b, S5-13b), the open compact menu, signed in with the organisation switch since S5-18,
 * and the offline notice.
 */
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
});
