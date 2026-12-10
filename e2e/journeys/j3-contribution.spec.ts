// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page } from '@playwright/test';
import { createProfileThroughApi, registerConfirmedAccount } from '../support/accounts';
import { expectNoAxeViolations } from '../support/axe';
import { URLAUBSPLANER_PRODUCT } from '../support/directory';
import { arrowToOption, settled, tabTo } from '../support/keyboard';
import { signInThroughApi } from '../support/session';

/**
 * J3, direct contribution (TESTING §6.1, Flow D), with the keyboard only (A11Y-02): the test never
 * clicks, taps or moves the pointer and reaches every control with Tab from where the page put the
 * focus, as J1 and J2. Axe runs on the states in both appearances (A11Y-01, A11Y-08), and every
 * browser project runs it at its own viewport.
 *
 * A user without an organisation and with a contributor profile (account and profile through the
 * API: registering is J8, the profile S50's spec) finds a product on S40 signed out, opens S41 and
 * follows „Erfahrungsbericht schreiben“: S51 asks for the sign-in first and returns (owner decision
 * S8-16 1 (a)). The report gets an assistive-technology context, an app type and the consent
 * (PRV-09); S41 then shows it under „Erfahrungsberichte“ with the thanks, without a test status
 * and without counts (SIG-12, SIG-14, PUB-16). Under „Meine Beiträge“ (S53) the user withdraws it
 * with S36, which withdraws the consent too: S41 no longer shows the text or the assistive
 * technology (PRV-10, R-CTR-06).
 *
 * The report goes into the shared E2E directory, on {@link URLAUBSPLANER_PRODUCT}, which no other
 * spec counts; the five browser projects run J3 side by side, so the test finds its own report by
 * its text, never by a count, and its withdrawal removes it from every public answer.
 */
const PASSWORD = 'e2e-Passwort-lang-genug';
const AT_CONTEXT = 'Screenreader (NVDA)';
const APP_TYPE = 'Website oder Webanwendung';

const main = (page: Page) => page.locator('main');
const heading = (page: Page) => main(page).getByRole('heading', { level: 1 });
/**
 * The H1 of the page the sign-in in the `login` outlet opens or closes over: for one render both
 * pages are in `main` (S01 not yet filled, the page below not yet hidden), and a strict-mode
 * violation fails an `expect` at once, without a retry. So wait for the H1 by its name, then check
 * that it is the only one.
 */
const headingNamed = async (page: Page, name: string) => {
  const named = main(page).getByRole('heading', { level: 1, name, exact: true });
  await expect(named).toBeVisible();
  await expect(heading(page)).toHaveCount(1);
  return named;
};
const announcement = (page: Page) => page.locator('.cdk-live-announcer-element');

test.describe('J3 direct contribution (R-CTR-01 – R-CTR-03, R-CTR-05, R-CTR-06)', () => {
  test('INV:A11Y-02 INV:A11Y-01 INV:A11Y-08 INV:PRV-09 INV:PRV-10 INV:SIG-12 a user without organisation writes a report from S41, finds it without test status and counts, and withdraws it under „Meine Beiträge“', async ({
    page,
  }, testInfo) => {
    const suffix = `${testInfo.project.name}-${Date.now()}`;
    const address = `j3-${suffix}@example.invalid`;
    const profileName = `J3 Lesewelt ${suffix}`.slice(0, 60);
    const narrative = `J3 ${suffix}: Den Urlaubsantrag kann ich mit dem Screenreader nur bis zum Kalender ausfüllen.`;

    // A confirmed account without an organisation, with one profile; then signed out again
    await registerConfirmedAccount(page.request, address, PASSWORD);
    await signInThroughApi(page, address, PASSWORD);
    await createProfileThroughApi(page, profileName);
    await page.context().clearCookies();

    // S40 → S41, signed out
    await page.goto(`/produkte?q=${encodeURIComponent(URLAUBSPLANER_PRODUCT.name)}`);
    const result = main(page).getByRole('link', { name: URLAUBSPLANER_PRODUCT.name, exact: true });
    await expect(result).toBeVisible();
    await tabTo(page, result);
    await page.keyboard.press('Enter');
    await expect(heading(page)).toHaveText(URLAUBSPLANER_PRODUCT.name);
    await expect(heading(page)).toBeFocused();
    const productUrl = page.url();

    // „Erfahrungsbericht schreiben“ asks for the sign-in first, then opens S51 (owner decision S8-16 1 (a))
    const write = main(page).getByRole('link', { name: 'Erfahrungsbericht schreiben' });
    await tabTo(page, write);
    await page.keyboard.press('Enter');
    await headingNamed(page, 'Anmelden');
    const email = main(page).getByLabel('E-Mail-Adresse');
    await tabTo(page, email);
    await email.fill(address);
    const password = main(page).getByLabel('Passwort', { exact: true });
    await tabTo(page, password);
    await password.fill(PASSWORD);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/produkte\/[^/]+\/erfahrungsbericht$/);
    await expect(await headingNamed(page, `Erfahrungsbericht zu ${URLAUBSPLANER_PRODUCT.name}`)).toBeFocused();
    await expectNoAxeViolations(page, testInfo, 'j3-s51');

    // S51: profile, narrative, assistive technology, an app type, the consent (R-CTR-02, PRV-09)
    const profile = main(page).getByRole('radio', { name: new RegExp(`^${profileName}`) });
    await tabTo(page, profile);
    await page.keyboard.press('Space');
    await expect(profile).toBeChecked();
    const story = main(page).getByRole('textbox', { name: 'Ihre Erfahrung' });
    await tabTo(page, story);
    await story.fill(narrative);
    const at = main(page).getByRole('textbox', { name: /^Mit welchen Hilfsmitteln/ });
    await tabTo(page, at);
    await at.fill(AT_CONTEXT);
    const appTypes = main(page).getByRole('combobox', { name: /Wie haben Sie die Software genutzt\?/ });
    await tabTo(page, appTypes);
    await page.keyboard.press('Enter');
    await arrowToOption(page, APP_TYPE);
    await page.keyboard.press('Enter');
    await page.keyboard.press('Escape');
    await expect(appTypes).toBeFocused();
    await expect(appTypes).toContainText(APP_TYPE);
    const consent = main(page).getByRole('checkbox', { name: /^Ich willige ein, dass mein Bericht/ });
    await tabTo(page, consent);
    await page.keyboard.press('Space');
    await expect(consent).toBeChecked();
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j3-s51-filled');

    const submit = main(page).getByRole('button', { name: 'Erfahrungsbericht veröffentlichen' });
    await tabTo(page, submit);
    await page.keyboard.press('Enter');

    // S41: the thanks, and the report under „Erfahrungsberichte“ without test status or counts (SIG-12, SIG-14)
    await expect(page).toHaveURL(productUrl);
    await expect(main(page).getByText(`Vielen Dank für Ihren Bericht. Er ist jetzt beim Produkt ${URLAUBSPLANER_PRODUCT.name} sichtbar.`)).toBeVisible();
    await expect(heading(page)).toBeFocused();
    await expect(announcement(page)).toContainText('Vielen Dank für Ihren Bericht.');
    const independent = main(page).getByRole('region', { name: 'Unabhängige Angaben' });
    await expect(independent.getByRole('heading', { level: 3, name: 'Erfahrungsberichte' })).toBeVisible();
    const card = independent.locator('pa-report-card').filter({ hasText: narrative });
    await expect(card).toHaveCount(1);
    await expect(card.getByText(profileName, { exact: false }).first()).toBeVisible();
    await expect(card.getByText(`Genutzte Hilfsmittel: ${AT_CONTEXT}`)).toBeVisible();
    await expect(card.getByText(APP_TYPE, { exact: false })).toBeVisible();
    await expect(card.getByText('Erfahrungsbericht – beschreibt die eigene Nutzung, keine Prüfung auf Barrierefreiheit.')).toBeVisible();
    await expect(card.getByText(/Auf Barrierefreiheit geprüft/)).toHaveCount(0);
    await expect(card.locator('pa-fulfillment-breakdown, pa-tested-status')).toHaveCount(0);
    await expect(card.getByText(/^Erfüllt/)).toHaveCount(0);
    await expect(main(page).locator('pa-entry-row').filter({ hasText: profileName })).toHaveCount(0);
    await expectNoAxeViolations(page, testInfo, 'j3-s41-report');

    // „Meine Beiträge“ (S53): the report, visible; S36 withdraws it with the consent (R-CTR-05, R-CTR-06)
    await page.goto('/beitragen');
    await expect(heading(page)).toHaveText('Beitragen');
    const item = main(page).getByRole('listitem').filter({ hasText: `${URLAUBSPLANER_PRODUCT.name} – Erfahrungsbericht` });
    await expect(item).toHaveCount(1);
    await expect(item.getByText('Status: Sichtbar')).toBeVisible();
    const withdraw = item.getByRole('button', { name: 'Veröffentlichung zurückziehen' });
    await tabTo(page, withdraw);
    await page.keyboard.press('Enter');
    const dialog = page.getByRole('dialog', { name: 'Veröffentlichung zurückziehen?' });
    await expect(dialog.getByRole('heading', { level: 2 })).toBeFocused();
    await expect(dialog.getByText('Ihr Text und Ihre Angaben zu Hilfsmitteln werden gelöscht.', { exact: false })).toBeVisible();
    await settled(dialog);
    await expectNoAxeViolations(page, testInfo, 'j3-s36');
    const confirm = dialog.getByRole('button', { name: 'Veröffentlichung zurückziehen' });
    await tabTo(page, confirm);
    await page.keyboard.press('Enter');
    await expect(dialog).toBeHidden();
    await expect(item.getByText('Status: Zurückgezogen')).toBeFocused();
    await expectNoAxeViolations(page, testInfo, 'j3-s53-withdrawn');

    // S41 again: the report and its assistive technology are gone (PRV-10)
    await page.goto(productUrl);
    await expect(heading(page)).toHaveText(URLAUBSPLANER_PRODUCT.name);
    await expect(main(page).getByText(narrative)).toHaveCount(0);
    await expect(main(page).locator('pa-report-card').filter({ hasText: profileName })).toHaveCount(0);
  });
});
