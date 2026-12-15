// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { openAccountMenu, signInThroughApi } from '../support/session';
import { CONFIRMED_USER, TEST_USER_PASSWORD } from '../support/users';

/**
 * Who reaches S81 „Produktvorschläge“ (R-ADM-02; S8-23), on the real stack: the platform role
 * `PlatformAdmin` only. No seeded E2E user holds it (TESTING §6.3), so the screen itself is checked
 * with routed answers in `shell/reflow.spec.ts`; here a seeded user without the role gets „Kein
 * Zugriff“ in place and no menu entry, and an anonymous visitor the sign-in first. Nothing is
 * changed.
 */
const WIDE = { width: 1280, height: 800 };
const S81 = '/verwaltung/produktvorschlaege';

test.describe('S81 access (R-ADM-02, TEN-06)', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(WIDE);
  });

  test('INV:TEN-06 INV:A11Y-01 INV:A11Y-08 a signed-in user without the role gets „Kein Zugriff“ in place and no menu entry', async ({ page }, testInfo) => {
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);

    await page.goto(S81);

    await expect(page.getByRole('heading', { level: 1, name: 'Kein Zugriff' })).toBeVisible();
    await expect(page).toHaveTitle('Kein Zugriff – ProcureAccess');
    await expect(page).toHaveURL(new RegExp(`${S81}$`));
    await expect(page.getByRole('heading', { name: 'Produktvorschläge' })).toHaveCount(0);
    await expectNoAxeViolations(page, testInfo, 'S81 without the role');

    const menu = await openAccountMenu(page);
    await expect(menu.getByRole('menuitem', { name: 'Einstellungen' })).toBeVisible();
    await expect(menu.getByRole('menuitem', { name: 'Produktvorschläge' })).toHaveCount(0);
  });

  test('an anonymous visitor is asked to sign in first', async ({ page }) => {
    await page.goto(S81);

    await expect(page.getByRole('heading', { level: 1, name: 'Anmelden' })).toBeVisible();
    await expect(page.getByRole('heading', { name: 'Kein Zugriff' })).toHaveCount(0);
  });
});
