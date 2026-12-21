// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page } from '@playwright/test';
import { createProfileThroughApi, registerConfirmedAccount, requestProductThroughApi } from '../support/accounts';
import { expectNoAxeViolations } from '../support/axe';
import { arrowTo, settled, tabTo } from '../support/keyboard';
import { linksOf, waitForMail } from '../support/mailpit';
import { signInThroughApi } from '../support/session';
import { PLATFORM_ADMIN, TEST_USER_PASSWORD } from '../support/users';

/**
 * The administrator journey of S81 „Produktvorschläge“ (R-ADM-02, R-CTR-04; S9-08, issue #577), on
 * the real stack with the seeded PlatformAdmin (owner decision O-S9-5), with the keyboard only
 * (A11Y-02): every control is reached with Tab or the arrow keys from where the page put the focus.
 * Axe runs on S81 and its two dialogs in both appearances (A11Y-01, A11Y-08), at each browser
 * project's own viewport.
 *
 * A user the test registers proposes product A on S52 and two more through the API. The seeded
 * PlatformAdmin accepts A — the requester's e-mail links to S51 for A —, rejects B with a reason —
 * the e-mail names it — and accepts C, a second spelling of A. The requester follows the link and
 * writes a report about A, so A has a product page. The administrator merges C into A: C's
 * addresses of S41 and S51 then show A, with the address replaced (S8-22b open point P3). At the
 * end the requester withdraws the report, as J3 does, so the shared directory shows nothing of the
 * test. The administration log has no screen; its rows are checked by the integration tests
 * (`TestUserSeedGuardTests`, `ProductRequestAdministrationTests`, `ProductMergeTests`; owner
 * decision S9-08 2).
 *
 * Products are global and cannot be deleted, and the five browser projects run side by side on one
 * stack with one administrator: the test decides and merges only the requests and products it
 * created, finds them by their unique names, never by a position or a count.
 */
const PASSWORD = 'e2e-Passwort-lang-genug';
const VENDOR = 'Beispiel Lernsoftware GmbH';
const REASON = 'Das Produkt ist bereits unter einem anderen Namen im Verzeichnis.';

const main = (page: Page) => page.locator('main');
const heading = (page: Page) => main(page).getByRole('heading', { level: 1 });
const announcement = (page: Page) => page.locator('.cdk-live-announcer-element');
const escaped = (text: string) => text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');

/** The card of a request on S81, by the product in its H2. */
const card = (page: Page, product: string) =>
  main(page).getByRole('listitem').filter({ has: page.getByRole('heading', { level: 2, name: new RegExp(`^„${escaped(product)}“ von `) }) });

/** The id of the product an acceptance e-mail links to (`/produkte/{id}/erfahrungsbericht`). */
function productIdOf(html: string): string {
  const link = linksOf(html).find((href) => /\/produkte\/[^/]+\/erfahrungsbericht$/.test(new URL(href).pathname));
  expect(link, 'the link to S51 in the e-mail').toBeTruthy();
  return new URL(link!).pathname.split('/')[2];
}

/**
 * Searches a product in one of the two questions of the merge (`pa-product-choice`) and chooses it
 * among the matches of that question.
 */
async function chooseInMerge(page: Page, question: string, product: string): Promise<void> {
  const choice = main(page).locator('pa-product-choice').filter({ has: page.getByRole('textbox', { name: question, exact: true }) });
  const field = choice.getByRole('textbox', { name: question, exact: true });
  await tabTo(page, field);
  await field.fill(product);
  // The matches follow the field. The closest name comes first, but similar products of the other
  // browser projects may be listed too: Tab enters the group on its first option, and the arrow
  // keys move to ours, checking each option they reach
  const group = choice.getByRole('group', { name: 'Gefundene Produkte' });
  const option = group.getByRole('radio', { name: new RegExp(`^${escaped(product)}( |$)`) });
  await expect(option).toBeVisible();
  await tabTo(page, group.getByRole('radio').first());
  await arrowTo(page, option);
  await page.keyboard.press('Space');
  await expect(option).toBeChecked();
}

test.describe('S81 journey with the seeded PlatformAdmin (R-ADM-02, R-CTR-04, TEN-06)', () => {
  test('INV:TEN-06 INV:A11Y-02 INV:A11Y-01 INV:A11Y-08 the administrator accepts a request, rejects one with a reason and merges a duplicate whose addresses then show the target', async ({
    page,
  }, testInfo) => {
    test.slow(); // three decisions, a report, a merge and its withdrawal on one shared stack
    const suffix = `${testInfo.project.name}-${Date.now()}`;
    const requester = `s81-${suffix}@example.invalid`;
    const profileName = `S81 Lernende ${suffix}`.slice(0, 60);
    const productA = `S81 Lernplattform ${suffix}`;
    const productB = `S81 Abgelehnt ${suffix}`;
    const productC = `S81 Lern-Plattform ${suffix}`;
    const narrative = `S81 ${suffix}: Die Kursliste lässt sich mit der Tastatur vollständig bedienen.`;

    // The requester: confirmed, with one profile for the report; its confirmation is mail 1
    await registerConfirmedAccount(page.request, requester, PASSWORD);
    await signInThroughApi(page, requester, PASSWORD);
    await createProfileThroughApi(page, profileName);

    // S52 by keyboard: product A (R-CTR-04); B and C through the API
    await page.goto('/beitragen/produkt-vorschlagen');
    await expect(heading(page)).toHaveText('Produkt zur Aufnahme vorschlagen');
    const name = main(page).getByRole('textbox', { name: 'Produktname' });
    await tabTo(page, name);
    await name.fill(productA);
    const vendor = main(page).getByRole('textbox', { name: 'Anbieter' });
    await tabTo(page, vendor);
    await vendor.fill(VENDOR);
    const send = main(page).getByRole('button', { name: 'Vorschlag senden' });
    await tabTo(page, send);
    await page.keyboard.press('Enter');
    await expect(main(page).getByText(/^Danke\. Wir prüfen Ihren Vorschlag/)).toBeVisible();
    await requestProductThroughApi(page, productB, VENDOR);
    await requestProductThroughApi(page, productC, VENDOR);

    // S81 as the seeded PlatformAdmin: the three requests among those of other projects
    await page.context().clearCookies();
    await signInThroughApi(page, PLATFORM_ADMIN, TEST_USER_PASSWORD);
    await page.goto('/verwaltung/produktvorschlaege');
    await expect(heading(page)).toHaveText('Produktvorschläge');
    await expect(page).toHaveTitle('Produktvorschläge – Verwaltung – ProcureAccess');
    for (const product of [productA, productB, productC]) {
      await expect(card(page, product)).toHaveCount(1);
    }
    await expectNoAxeViolations(page, testInfo, 's81-requests');

    // Accept A: the card goes, „Erledigt.“; the requester's e-mail links to S51 for A (mail 2)
    const acceptA = card(page, productA).getByRole('button', { name: 'Ins Verzeichnis aufnehmen' });
    await tabTo(page, acceptA);
    await page.keyboard.press('Enter');
    await expect(card(page, productA)).toHaveCount(0);
    await expect(announcement(page)).toContainText('Erledigt.');
    const accepted = await waitForMail(page.request, requester, 2);
    expect(accepted.subject).toBe('Ihr Produktvorschlag wurde aufgenommen');
    expect(accepted.text).toContain(`„${productA}“ ist jetzt im Produktverzeichnis.`);
    const productIdA = productIdOf(accepted.html);

    // Reject B with a reason: the dialog, the card goes; the e-mail names the reason (mail 3)
    const rejectB = card(page, productB).getByRole('button', { name: 'Ablehnen' });
    await tabTo(page, rejectB);
    await page.keyboard.press('Enter');
    const dialog = page.getByRole('dialog', { name: `Vorschlag „${productB}“ ablehnen` });
    const reason = dialog.getByRole('textbox', { name: 'Begründung für die vorschlagende Person' });
    await expect(reason).toBeFocused();
    await reason.fill(REASON);
    await settled(dialog);
    await expectNoAxeViolations(page, testInfo, 's81-reject');
    const confirmReject = dialog.getByRole('button', { name: 'Ablehnen' });
    await tabTo(page, confirmReject);
    await page.keyboard.press('Enter');
    await expect(dialog).toBeHidden();
    await expect(card(page, productB)).toHaveCount(0);
    const rejected = await waitForMail(page.request, requester, 3);
    expect(rejected.subject).toBe('Ihr Produktvorschlag');
    expect(rejected.text).toContain(`wir konnten „${productB}“ nicht ins Produktverzeichnis aufnehmen.`);
    expect(rejected.text).toContain(`Begründung: ${REASON}`);

    // Accept C, the second spelling (mail 4)
    const acceptC = card(page, productC).getByRole('button', { name: 'Ins Verzeichnis aufnehmen' });
    await tabTo(page, acceptC);
    await page.keyboard.press('Enter');
    await expect(card(page, productC)).toHaveCount(0);
    const productIdC = productIdOf((await waitForMail(page.request, requester, 4)).html);
    expect(productIdC).not.toBe(productIdA);

    // The requester follows the link of the first e-mail and writes a report about A, so A has a page
    await page.context().clearCookies();
    await signInThroughApi(page, requester, PASSWORD);
    await page.goto(`/produkte/${productIdA}/erfahrungsbericht`);
    // A full page load leaves the focus on the document; only a route change moves it to the H1
    await expect(heading(page)).toHaveText(`Erfahrungsbericht zu ${productA}`);
    const profile = main(page).getByRole('radio', { name: new RegExp(`^${escaped(profileName)}`) });
    await tabTo(page, profile);
    await page.keyboard.press('Space');
    await expect(profile).toBeChecked();
    const story = main(page).getByRole('textbox', { name: 'Ihre Erfahrung' });
    await tabTo(page, story);
    await story.fill(narrative);
    const consent = main(page).getByRole('checkbox', { name: /^Ich willige ein, dass mein Bericht/ });
    await tabTo(page, consent);
    await page.keyboard.press('Space');
    await expect(consent).toBeChecked();
    const publish = main(page).getByRole('button', { name: 'Erfahrungsbericht veröffentlichen' });
    await tabTo(page, publish);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(new RegExp(`/produkte/${productIdA}$`));
    await expect(heading(page)).toHaveText(productA);

    // The merge of C into A on S81 (R-ADM-02, SPEC §8.31)
    await page.context().clearCookies();
    await signInThroughApi(page, PLATFORM_ADMIN, TEST_USER_PASSWORD);
    await page.goto('/verwaltung/produktvorschlaege');
    await expect(heading(page)).toHaveText('Produktvorschläge');
    await chooseInMerge(page, 'Welches Produkt ist doppelt?', productC);
    await chooseInMerge(page, `In welches Produkt soll „${productC}“ aufgehen?`, productA);
    const submitMerge = main(page).getByRole('button', { name: 'Zusammenführen' });
    await tabTo(page, submitMerge);
    await page.keyboard.press('Enter');
    const merge = page.getByRole('dialog', { name: 'Produkte zusammenführen' });
    await expect(merge.getByRole('heading', { level: 2 })).toBeFocused();
    await expect(merge.getByText(`„${productC}“ geht in „${productA}“ auf.`)).toBeVisible();
    await settled(merge);
    await expectNoAxeViolations(page, testInfo, 's81-merge');
    const confirmMerge = merge.getByRole('button', { name: 'Zusammenführen' });
    await tabTo(page, confirmMerge);
    await page.keyboard.press('Enter');
    await expect(merge).toBeHidden();
    await expect(announcement(page)).toContainText('Erledigt.');
    await expect(main(page).getByRole('textbox', { name: 'Welches Produkt ist doppelt?' })).toHaveValue('');

    // C's addresses show A, with the address replaced (owner decision S8-22 4 (a); S8-22b P3)
    await page.context().clearCookies();
    await signInThroughApi(page, requester, PASSWORD);
    await page.goto(`/produkte/${productIdC}`);
    await expect(page).toHaveURL(new RegExp(`/produkte/${productIdA}$`));
    await expect(heading(page)).toHaveText(productA);
    await expect(main(page).locator('pa-report-card').filter({ hasText: narrative })).toHaveCount(1);
    await page.goto(`/produkte/${productIdC}/erfahrungsbericht`);
    await expect(page).toHaveURL(new RegExp(`/produkte/${productIdA}/erfahrungsbericht$`));
    await expect(heading(page)).toHaveText(`Erfahrungsbericht zu ${productA}`);

    // „Meine Beiträge“ (S53): the requester withdraws the report, so the directory shows nothing of the test
    await page.goto('/beitragen');
    await expect(heading(page)).toHaveText('Beitragen');
    const item = main(page).getByRole('listitem').filter({ hasText: `${productA} – Erfahrungsbericht` });
    await expect(item).toHaveCount(1);
    const withdraw = item.getByRole('button', { name: 'Veröffentlichung zurückziehen' });
    await tabTo(page, withdraw);
    await page.keyboard.press('Enter');
    const withdrawal = page.getByRole('dialog', { name: 'Veröffentlichung zurückziehen?' });
    await expect(withdrawal.getByRole('heading', { level: 2 })).toBeFocused();
    const confirmWithdrawal = withdrawal.getByRole('button', { name: 'Veröffentlichung zurückziehen' });
    await tabTo(page, confirmWithdrawal);
    await page.keyboard.press('Enter');
    await expect(withdrawal).toBeHidden();
    await expect(item.getByText('Status: Zurückgezogen')).toBeFocused();
  });
});
