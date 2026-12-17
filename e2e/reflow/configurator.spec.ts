// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { ZOOM_400, expectReflow, combobox, chooseUseCase, next, toStep4 } from '../support/reflow';

/**
 * Reflow of the configurator (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): S10 since S4-13, S11 with its summary, notices, detail panel and action bar
 * since S4-18a, the export dialog S13 (full screen below 600 px, S13-M) since S4-21b, the open rating
 * legend on S11 since S5-31, and S11 with a card of two procedures.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
  });

  test('S10 step 1 with the use-case list open needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.goto('/kriterien');
    await expect(page.getByRole('heading', { level: 1, name: 'Kriterien zusammenstellen' })).toBeVisible();
    await combobox(page).focus();
    await expect(page.getByRole('listbox').getByRole('option', { name: 'HR-Anwendung' })).toBeVisible();

    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S10 step 1 with the use-case list open at 320 px');
  });

  test('S10 step 4 with „Bisherige Auswahl“ and the reset notice on step 1 need no horizontal scrolling', async ({ page }, testInfo) => {
    await toStep4(page);
    await expect(page.getByRole('button', { name: 'Ändern' })).toHaveCount(3);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S10 step 4 with „Bisherige Auswahl“ at 320 px');

    await page.getByRole('button', { name: 'Ändern', description: 'Verwendungszweck: HR-Anwendung', exact: true }).click();
    await combobox(page).fill('');
    await chooseUseCase(page, 'Report', 'Reporting-Anwendung');
    await expect(page.getByRole('main').getByRole('status').filter({ hasText: 'Auswahl zurückgesetzt' })).toBeVisible();

    await expectReflow(page);
  });

  test('S11 with summary, notices, an open detail panel, the open rating legend and the action bar needs no horizontal scrolling', async ({ page }, testInfo) => {
    await toStep4(page);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Ihre Kriterienliste' })).toBeFocused();
    await expect(page.getByRole('button', { name: 'Liste exportieren' })).toBeVisible();
    await expectReflow(page);

    await page.getByRole('button', { name: 'Details anzeigen' }).first().click();
    await expect(page.getByRole('heading', { level: 3, name: 'Warum diese Priorität?' }).first()).toBeVisible();
    await expectReflow(page);

    await page.locator('pa-rating-legend button').click();
    await expect(page.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S11 with an open detail panel and the open rating legend at 320 px');
  });

  test('S11 with a card of two procedures (tabs) needs no horizontal scrolling and keeps both tabs reachable', async ({ page }, testInfo) => {
    // T.1: „Mobile Anwendung (offen)“ is mapped to the Software-Test and the App-Test, so 99.1 (texts for both) gets two tabs.
    await page.goto('/kriterien');
    await chooseUseCase(page, 'HR', 'HR-Anwendung');
    await next(page, 'Was möchten Sie beschaffen?');
    await page.getByRole('checkbox', { name: 'Mobile Anwendung (offen)', exact: true }).press('Space');
    await next(page, 'Welche Funktionen hat das Produkt?');
    await next(page, /Soll das Produkt nach einem bestimmten Verfahren geprüft sein/);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Ihre Kriterienliste' })).toBeFocused();

    const card = page.getByRole('listitem').filter({
      has: page.getByRole('heading', { level: 2, name: 'Testkriterium mit Regeln auf allen vier Ebenen' }),
    });
    await card.getByRole('button', { name: 'Details anzeigen' }).click();
    await expect(card.getByRole('tab')).toHaveCount(2);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S11 with a card of two procedures at 320 px');
    // The first label is selected, and both labels fit the header without Material's pagination buttons (#312, TD-54).
    await expect(card.getByRole('tab', { name: 'Software-Test' })).toHaveAttribute('aria-selected', 'true');
    await expect(card.locator('.mat-mdc-tab-header')).not.toHaveClass(/mat-mdc-tab-header-pagination-controls-enabled/);

    // Both labels are reachable by keyboard (also where a wider font would bring the pagination back), and the header follows the selected tab into the viewport.
    for (const name of ['Software-Test', 'App-Test', 'Software-Test']) {
      const tab = card.getByRole('tab', { name });
      await card.getByRole('tab').first().focus();
      await page.keyboard.press('Home');
      if (name === 'App-Test') {
        await page.keyboard.press('ArrowRight');
      }
      // Arrow keys only move the focus between the tabs; Enter selects.
      await page.keyboard.press('Enter');
      await expect(tab).toHaveAttribute('aria-selected', 'true');
      // The header scrolls to the selected tab (animated, sub-pixel rounding at the edge), so allow 1 %.
      await expect(tab).toBeInViewport({ ratio: 0.99 });
      // And it lies inside the visible part of the tab header, not behind its edge or a pagination button.
      await expect
        .poll(() =>
          tab.evaluate((element) => {
            const label = element.getBoundingClientRect();
            const header = element.closest('.mat-mdc-tab-header')!.getBoundingClientRect();
            return label.left >= header.left - 1 && label.right <= header.right + 1;
          }),
        )
        .toBe(true);
      await expectReflow(page);
    }
  });

  test('S13 fills the screen with its actions at the bottom and needs no horizontal scrolling', async ({ page }, testInfo) => {
    await toStep4(page);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Ihre Kriterienliste' })).toBeFocused();
    await page.getByRole('button', { name: 'Liste exportieren' }).click();
    const dialog = page.getByRole('dialog', { name: 'Kriterienliste exportieren' });
    await expect(dialog).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S13 at 320 px');

    // Full screen (S13-M): the dialog covers the viewport, and „Datei herunterladen“ is inside it.
    const box = await dialog.boundingBox();
    expect(box).toMatchObject({ x: 0, y: 0, width: ZOOM_400.width, height: ZOOM_400.height });
    await expect(dialog.getByRole('button', { name: 'Datei herunterladen' })).toBeInViewport();
  });
});
