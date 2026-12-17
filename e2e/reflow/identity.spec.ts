// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { SessionClock } from '../support/clock';
import { expireSessionOnce, signInThroughApi } from '../support/session';
import { CONFIRMED_USER, ORG_OWNER, TEST_USER_PASSWORD } from '../support/users';
import { ZOOM_400, expectReflow, toStep4 } from '../support/reflow';

/**
 * Reflow of sign-in, account and session (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): the sign-in page S01 (#170 L1) and the login overlay since S5-09, the
 * registration S02 and its confirmation pages since S5-12b, the password reset S03 with both steps
 * since S5-13b, the settings page S60 since S5-26; the account page S61 with its dialog and refusal
 * notice since S5-28b; the session warning since S5-30.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
  });

  test('S01 with the error summary needs no horizontal scrolling (#170 L1)', async ({ page }, testInfo) => {
    await page.goto('/(login:anmelden)');
    await expect(page.getByRole('heading', { level: 1, name: 'Anmelden' })).toBeVisible();
    await expectReflow(page);

    await page.getByRole('main').getByRole('button', { name: 'Anmelden' }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S01 with the error summary at 320 px');
  });

  test('S02 with the error summary and after the submit needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The registration is answered here: the real one is tested in identity/register.spec.ts
    await page.route('**/api/v1/auth/register', (route) => route.fulfill({ status: 204 }));
    await page.goto('/registrieren');
    const submit = page.getByRole('main').getByRole('button', { name: 'Konto erstellen' });
    await submit.click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S02 with the error summary at 320 px');

    await page.getByLabel('E-Mail-Adresse').fill('reflow@example.test');
    await page.getByLabel('Passwort', { exact: true }).fill('lang-genug-2026');
    await page.getByRole('checkbox', { name: /^Ich habe die Datenschutzhinweise/ }).check();
    await submit.click();
    await expect(page.getByRole('heading', { level: 2, name: 'E-Mail-Adresse bestätigen' })).toBeFocused();
    await expectReflow(page);
  });

  test('the confirmation page with „E-Mail-Adresse bestätigt“ needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.route('**/api/v1/auth/confirm-email', (route) => route.fulfill({ status: 204 }));
    await page.goto('/registrieren/bestaetigen?token=reflow');
    await expect(page.getByRole('heading', { level: 1, name: 'E-Mail-Adresse bestätigt' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'confirmation page at 320 px');
  });

  test('S03 with the error summary and after the request needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The request is answered here: the real one is tested in identity/password-reset.spec.ts
    await page.route('**/api/v1/auth/password-reset', (route) => route.fulfill({ status: 200, json: { validHours: 2 } }));
    await page.goto('/passwort');
    const submit = page.getByRole('main').getByRole('button', { name: 'Link anfordern' });
    await submit.click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S03 with the error summary at 320 px');

    await page.getByLabel('E-Mail-Adresse').fill('reflow@example.test');
    await submit.click();
    await expect(page.getByText(/Falls ein Konto zu reflow@example.test existiert/)).toBeFocused();
    await expectReflow(page);
  });

  test('the new-password step of S03 with the error summary and after saving needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.route('**/api/v1/auth/password-reset/complete', (route) => route.fulfill({ status: 204 }));
    await page.goto('/passwort/neu?token=reflow');
    const submit = page.getByRole('main').getByRole('button', { name: 'Passwort speichern' });
    await submit.click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S03 new password with the error summary at 320 px');

    await page.getByLabel('Neues Passwort').fill('lang-genug-2026');
    await submit.click();
    await expect(page.getByRole('heading', { level: 2, name: 'Passwort geändert' })).toBeFocused();
    await expectReflow(page);
  });

  test('S60 needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only read: the seeded user's settings stay unchanged
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto('/einstellungen');
    await expect(page.getByRole('heading', { level: 1, name: 'Einstellungen' })).toBeVisible();
    await expect(page.getByRole('radio', { name: 'Deutsch' })).toBeChecked();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S60 at 320 px');
  });

  test('the session warning needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only signed in: the session's clock of this browser context moves, the seeded user stays unchanged
    const clock = await SessionClock.install(page);
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto('/einstellungen');
    await expect(page.getByRole('heading', { level: 1, name: 'Einstellungen' })).toBeVisible();

    await clock.move(25);
    const warning = page.getByRole('alertdialog', { name: 'Ihre Sitzung endet bald' });
    await expect(warning.getByRole('button', { name: 'Angemeldet bleiben' })).toBeFocused();
    await expectReflow(page);
    // One scroll for the whole panel with the actions inside it (O-S8-1, #502): the text never
    // scrolls on its own, so it scrolls with the focused action (axe `scrollable-region-focusable`).
    const scrolls = await warning.evaluate((dialog) => {
      const scrolling = (element: Element) => element.scrollHeight > element.clientHeight + 1;
      const panel = dialog.querySelector('.mat-mdc-dialog-surface')!;
      return {
        text: scrolling(dialog.querySelector('mat-dialog-content')!),
        panel: scrolling(panel) && getComputedStyle(panel).overflowY === 'auto',
        focusInPanel: panel.contains(document.activeElement),
      };
    });
    expect(scrolls).toEqual({ text: false, panel: true, focusInPanel: true });
    await expectNoAxeViolations(page, testInfo, 'session warning at 320 px');
  });

  test('S61 with its dialog and the refusal notice needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The seeded Owner is only read: the deletion is refused (the only Owner of the seeded organisation)
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto('/konto');
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: 'Konto' })).toBeVisible();
    await expectReflow(page);

    await main.getByRole('button', { name: 'Konto löschen' }).click();
    const dialog = page.getByRole('dialog');
    await expect(dialog.getByRole('heading', { name: 'Konto endgültig löschen?' })).toBeFocused();
    await expectReflow(page);

    await dialog.getByRole('textbox', { name: 'E-Mail-Adresse' }).fill(ORG_OWNER);
    await dialog.getByRole('button', { name: 'Konto endgültig löschen' }).click();
    await expect(main.getByRole('alert')).toContainText('Konto nicht gelöscht');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S61 with the refusal notice at 320 px');
  });

  test('the login overlay after a 401 needs no horizontal scrolling', async ({ page }, testInfo) => {
    await expireSessionOnce(page, '**/api/v1/catalog/criteria?**');
    await toStep4(page);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    const overlay = page.getByRole('dialog', { name: 'Sie wurden abgemeldet' });
    await expect(overlay.getByLabel('E-Mail-Adresse')).toBeFocused();

    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'login overlay after a 401 at 320 px');
    await overlay.getByRole('button', { name: 'Anmelden' }).scrollIntoViewIfNeeded();
    await expect(overlay.getByRole('button', { name: 'Anmelden' })).toBeInViewport();
  });
});
