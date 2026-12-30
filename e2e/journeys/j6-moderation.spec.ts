// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page } from '@playwright/test';
import { registerConfirmedAccount } from '../support/accounts';
import { expectNoAxeViolations } from '../support/axe';
import { OFFICE_PRODUCT } from '../support/directory';
import { settled, tabTo } from '../support/keyboard';

/**
 * J6, moderation (TESTING §7.3), with the keyboard only (A11Y-02) as J1 – J5 and J7; axe runs on
 * the states in both appearances (A11Y-01, A11Y-08). **The report half** (S9-14): a visitor who is
 * signed out reports a seeded entry on S42 — S01 first, then S90 over the same page —, learns that
 * a second report of it is not needed, and reports an experience report on its card of S41. What
 * the moderator, the author and the vendor do with it follows with S9-17.
 *
 * The test registers its own account: a user has at most one open report of an entry (409
 * `report-exists`), and the five browser projects share one directory. A report changes nothing
 * anybody sees (MOD-07), so the seeded entries stay as the other specs read them.
 */
const PASSWORD = 'e2e-Passwort-lang-genug';

const main = (page: Page) => page.locator('main');
const announcement = (page: Page) => page.locator('.cdk-live-announcer-element');
const dialogOf = (page: Page, name: string) => page.getByRole('dialog', { name });

/** Fills S90 from its focused title: the reason with Space, the description, and sends it. */
async function fillAndSend(page: Page, reason: string, description: string): Promise<void> {
  const dialog = dialogOf(page, 'Eintrag melden');
  const option = dialog.getByRole('radio', { name: reason });
  // Without a choice Tab reaches the group at its first option
  await tabTo(page, dialog.getByRole('radio').first());
  await page.keyboard.press('Space');
  while (!(await option.isChecked())) await page.keyboard.press('ArrowDown');
  const text = dialog.getByRole('textbox', { name: 'Beschreibung' });
  await tabTo(page, text);
  await text.fill(description);
  await tabTo(page, dialog.getByRole('button', { name: 'Meldung senden' }));
  await page.keyboard.press('Enter');
}

test.describe('J6 moderation, the report (R-MOD-01, R-MOD-02)', () => {
  test('INV:A11Y-02 INV:A11Y-01 INV:A11Y-08 a signed-out visitor reports an entry on S42 after the sign-in, cannot report it twice, and reports an experience report on S41', async ({
    page,
  }, testInfo) => {
    const address = `j6-${testInfo.project.name}-${Date.now()}@example.invalid`;
    await registerConfirmedAccount(page.request, address, PASSWORD);
    await page.context().clearCookies();

    // S40 → S41 → S42 of the Kanal-1 entry, signed out
    await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);
    const result = main(page)
      .getByRole('listitem')
      .filter({ has: page.getByRole('link', { name: OFFICE_PRODUCT.name, exact: true }) })
      .filter({ hasText: OFFICE_PRODUCT.vendor })
      .first()
      .getByRole('link', { name: OFFICE_PRODUCT.name, exact: true });
    await tabTo(page, result);
    await page.keyboard.press('Enter');
    await expect(main(page).getByRole('heading', { level: 1, name: OFFICE_PRODUCT.name })).toBeFocused();
    const productUrl = page.url();
    const vendor = main(page).getByRole('region', { name: 'Angaben der Anbieterseite' });
    await tabTo(page, vendor.getByRole('button', { name: 'Details anzeigen' }));
    await page.keyboard.press('Enter');
    // Not at an entry card or row of S41, only at the experience reports (R-MOD-01)
    await expect(vendor.getByRole('button', { name: 'Eintrag melden' })).toHaveCount(0);
    await tabTo(page, vendor.getByRole('link', { name: 'Eintrag ansehen' }));
    await page.keyboard.press('Enter');
    const entryHeading = main(page).getByRole('heading', { level: 1, name: new RegExp(`^Eintrag von .+ zu ${OFFICE_PRODUCT.name}$`) });
    await expect(entryHeading).toBeFocused();
    const entryUrl = page.url();

    // „Eintrag melden“ asks for the sign-in first; the address stays (R-MOD-01)
    const report = main(page).getByRole('button', { name: 'Eintrag melden' });
    await tabTo(page, report);
    await page.keyboard.press('Enter');
    await expect(main(page).getByRole('heading', { level: 1, name: 'Anmelden' })).toBeFocused();
    const email = main(page).getByLabel('E-Mail-Adresse');
    await tabTo(page, email);
    await email.fill(address);
    const password = main(page).getByLabel('Passwort', { exact: true });
    await tabTo(page, password);
    await password.fill(PASSWORD);
    await page.keyboard.press('Enter');

    // S90 opens over the same page, its title focused
    const dialog = dialogOf(page, 'Eintrag melden');
    await expect(dialog.getByRole('heading', { level: 2, name: 'Eintrag melden' })).toBeFocused();
    await expect(page).toHaveURL(entryUrl);
    await expect(dialog.getByText(new RegExp(`^Sie melden den Eintrag von .+ zu ${OFFICE_PRODUCT.name} vom \\d{2}\\.\\d{2}\\.\\d{4}\\.$`))).toBeVisible();
    await settled(dialog);
    await expectNoAxeViolations(page, testInfo, 'j6-s90');

    // Nothing chosen: the summary takes the focus and leads to the fields (API-02)
    await tabTo(page, dialog.getByRole('button', { name: 'Meldung senden' }));
    await page.keyboard.press('Enter');
    const line = dialog.getByRole('link', { name: /Bitte wählen Sie eine Option\./ });
    await tabTo(page, line);
    await page.keyboard.press('Enter');
    await expect(dialog.getByRole('radio').first()).toBeFocused();
    await expect(dialog.locator('mat-form-field.mat-form-field-animations-enabled')).toHaveCount(1);
    await settled(dialog);
    await expectNoAxeViolations(page, testInfo, 'j6-s90-errors');

    await fillAndSend(page, 'Falsches Produkt, doppelter Eintrag oder Werbung', `J6 ${testInfo.project.name}: Der Eintrag beschreibt ein anderes Produkt.`);
    const sent = dialogOf(page, 'Meldung gesendet');
    await expect(sent.getByRole('heading', { level: 2, name: 'Meldung gesendet' })).toBeFocused();
    await expect(sent.getByText(/^Ihre Meldung ist eingegangen\./)).toBeVisible();
    await expect(announcement(page)).toContainText('Ihre Meldung ist eingegangen.');
    await settled(sent);
    await expectNoAxeViolations(page, testInfo, 'j6-s90-sent');
    await tabTo(page, sent.getByRole('button', { name: 'Schließen' }));
    await page.keyboard.press('Enter');
    await expect(sent).toBeHidden();
    await expect(report).toBeFocused();

    // The page looks as before; a second report of the entry is refused in the dialog
    await expect(entryHeading).toBeVisible();
    await page.keyboard.press('Enter');
    await expect(dialog.getByRole('heading', { level: 2 })).toBeFocused();
    await fillAndSend(page, 'Anderer Grund', 'Noch einmal.');
    await expect(dialog.getByText('Sie haben diesen Inhalt schon gemeldet. Ihre Meldung wird noch geprüft.')).toBeVisible();
    await settled(dialog);
    await expectNoAxeViolations(page, testInfo, 'j6-s90-refused');
    await page.keyboard.press('Escape');
    await expect(dialog).toBeHidden();
    await expect(report).toBeFocused();

    // An experience report on its card of S41, signed in
    await page.goto(productUrl);
    const cards = main(page).locator('pa-report-card');
    await expect(cards).toHaveCount(OFFICE_PRODUCT.reports);
    const reportCard = cards.first().getByRole('button', { name: 'Eintrag melden' });
    await tabTo(page, reportCard);
    await page.keyboard.press('Enter');
    await expect(dialog.getByRole('heading', { level: 2 })).toBeFocused();
    await fillAndSend(page, 'Eine Tatsache ist falsch dargestellt', `J6 ${testInfo.project.name}: Die beschriebene Funktion gibt es nicht.`);
    await expect(sent.getByRole('heading', { level: 2 })).toBeFocused();
    await page.keyboard.press('Escape');
    await expect(sent).toBeHidden();
    await expect(reportCard).toBeFocused();
    await expect(cards).toHaveCount(OFFICE_PRODUCT.reports);
  });
});
