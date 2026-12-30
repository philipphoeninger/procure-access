// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page } from '@playwright/test';
import { createOrganizationThroughApi, createProjectThroughApi, registerConfirmedAccount } from '../support/accounts';
import { expectNoAxeViolations } from '../support/axe';
import { KONTOR_PRODUCT, OFFICE_PRODUCT } from '../support/directory';
import { settled } from '../support/keyboard';
import { signInThroughApi } from '../support/session';

/**
 * „Merken“: a product of the directory becomes a candidate of a project (S8-21b; R-CAN-01,
 * R-ENT-11; SPEC §8.32). An Owner of an organisation of its own, with one running project:
 *
 * - on S41 of „Zeiterfassung Kontor“ adds it through „Zu einem Projekt hinzufügen“ — the chooser
 *   lists the project, the first option focused; afterwards the focus is back on the button;
 * - adds the same product again and is refused in the chooser with `candidate.duplicate`;
 * - on S32 opens „Aus dem Produktverzeichnis übernehmen“, searches „Beispiel Office“ and takes over
 *   the one of „Beispiel GmbH“: S34 opens with the product's name as its H1, focused, and S32 lists
 *   both products;
 * - takes over „Zeiterfassung Kontor“ again on S32 and is refused in the dialog.
 *
 * Axe in both appearances on each dialog (A11Y-01, A11Y-08). Only the account's own organisation
 * changes; the directory is only read.
 */
const WIDE = { width: 1280, height: 900 };
const PASSWORD = 'e2e-Passwort-lang-genug';

const main = (page: Page) => page.getByRole('main');

/** S40 with the product's name, then its S41. */
async function openProduct(page: Page, name: string): Promise<void> {
  await page.goto(`/produkte?q=${encodeURIComponent(name)}`);
  await main(page).getByRole('link', { name, exact: true }).first().click();
  await expect(main(page).getByRole('heading', { level: 1, name })).toBeVisible();
}

test.describe('„Merken“ from S41 and S32', () => {
  test('INV:A11Y-01 INV:A11Y-08 an Owner adds products of the directory from S41 and S32, and the second add of one product is refused', async ({ page, request }, testInfo) => {
    // Two dialogs in four states, each checked by axe in two appearances (as the S33 spec)
    test.setTimeout(90_000);
    await page.setViewportSize(WIDE);
    const suffix = `${testInfo.project.name}-${testInfo.workerIndex}-${Date.now()}`;
    const address = `merken-${suffix}@example.test`;
    await registerConfirmedAccount(request, address, PASSWORD);
    await signInThroughApi(page, address, PASSWORD);
    const organizationId = await createOrganizationThroughApi(page, `Amt ${suffix}`);
    const project = `Zeiterfassung ${suffix}`;
    const projectId = await createProjectThroughApi(page.request, organizationId, project);

    // S41 › „Zu einem Projekt hinzufügen“ (R-ENT-11)
    await openProduct(page, KONTOR_PRODUCT.name);
    const addButton = main(page).getByRole('button', { name: 'Zu einem Projekt hinzufügen' });
    // By keyboard: WebKit does not focus a clicked button, and the dialog returns the focus to it
    await addButton.press('Enter');
    const chooser = page.getByRole('dialog', { name: 'Zu welchem Projekt hinzufügen?' });
    const option = chooser.getByRole('radio', { name: project });
    await expect(option).toBeFocused();
    await settled(chooser);
    await expectNoAxeViolations(page, testInfo, 's41-chooser');
    await page.keyboard.press('Space');
    await expect(option).toBeChecked();
    await chooser.getByRole('button', { name: 'Hinzufügen' }).click();
    await expect(chooser).toBeHidden();
    await expect(addButton).toBeFocused();

    // The same product again: refused in the chooser, which stays open (R-CAN-01)
    await addButton.press('Enter');
    await chooser.getByRole('radio', { name: project }).check();
    await chooser.getByRole('button', { name: 'Hinzufügen' }).click();
    await expect(chooser).toContainText('Das Produkt wurde nicht hinzugefügt.');
    await expect(chooser).toContainText('Dieses Produkt ist schon in diesem Projekt.');
    await settled(chooser);
    await expectNoAxeViolations(page, testInfo, 's41-chooser-duplicate');
    await chooser.getByRole('button', { name: 'Abbrechen' }).click();
    await expect(chooser).toBeHidden();

    // S32 › „Produkt hinzufügen“ › „Aus dem Produktverzeichnis übernehmen“ (R-CAN-01)
    await page.goto(`/projekte/${projectId}`);
    await expect(main(page).getByRole('heading', { level: 3, name: KONTOR_PRODUCT.name })).toBeVisible();
    await main(page).getByRole('button', { name: 'Produkt hinzufügen' }).click();
    await page.getByRole('menuitem', { name: 'Aus dem Produktverzeichnis übernehmen' }).click();
    const dialog = page.getByRole('dialog', { name: 'Produkt aus dem Verzeichnis übernehmen' });
    const search = dialog.getByRole('textbox', { name: 'Produkt oder Anbieter suchen' });
    await expect(search).toBeFocused();
    await search.fill(OFFICE_PRODUCT.name);
    await search.press('Enter');
    const office = dialog.getByRole('listitem').filter({ hasText: `Anbieter: ${OFFICE_PRODUCT.vendor}` }).first();
    await expect(office).toBeVisible();
    await settled(dialog);
    await expectNoAxeViolations(page, testInfo, 's32-from-directory');
    await office.getByRole('button', { name: `„${OFFICE_PRODUCT.name}“ übernehmen` }).click();
    await expect(dialog).toBeHidden();
    await expect(page).toHaveURL(new RegExp(`/projekte/${projectId}/produkte/[0-9a-f-]{36}$`));
    await expect(main(page).getByRole('heading', { level: 1, name: OFFICE_PRODUCT.name })).toBeFocused();
    await expect(main(page)).toContainText(`Anbieter: ${OFFICE_PRODUCT.vendor}`);

    // Back on S32 both products are listed; taking over the first one again is refused
    await page.goto(`/projekte/${projectId}`);
    await expect(main(page).getByRole('heading', { level: 3 })).toHaveText([OFFICE_PRODUCT.name, KONTOR_PRODUCT.name]);
    await main(page).getByRole('button', { name: 'Produkt hinzufügen' }).click();
    await page.getByRole('menuitem', { name: 'Aus dem Produktverzeichnis übernehmen' }).click();
    await search.fill(KONTOR_PRODUCT.name);
    await search.press('Enter');
    await dialog.getByRole('button', { name: `„${KONTOR_PRODUCT.name}“ übernehmen` }).click();
    await expect(dialog).toContainText('Das Produkt wurde nicht übernommen.');
    await expect(dialog).toContainText('Dieses Produkt ist schon in diesem Projekt.');
    await settled(dialog);
    await expectNoAxeViolations(page, testInfo, 's32-from-directory-duplicate');
    await page.keyboard.press('Escape');
    await expect(dialog).toBeHidden();
    // The menu item that opened it is gone: the focus is back on the menu button (#633)
    await expect(main(page).getByRole('button', { name: 'Produkt hinzufügen' })).toBeFocused();
  });
});
