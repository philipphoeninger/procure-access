// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Locator, type Page } from '@playwright/test';
import { registerConfirmedAccount } from '../support/accounts';
import { expectNoAxeViolations } from '../support/axe';
import { chooseFirstOption } from '../support/combobox';
import { arrowTo, arrowToOption, settled, tabTo } from '../support/keyboard';
import { signInThroughApi } from '../support/session';

/**
 * J7, vendor publication (TESTING §7, Flow E), with the keyboard only (A11Y-02): the test never
 * clicks, taps or moves the pointer and reaches every control with Tab from where the page put the
 * focus, as J1 – J3. Axe runs on every step in both appearances (A11Y-01, A11Y-08), and every
 * browser project runs it at its own viewport.
 *
 * A confirmed user without an organisation (account through the API: registering is J8) opens
 * „Prüfergebnis veröffentlichen“ (S55), creates a vendor profile in its gate, names a new product
 * with a use case and an app type, states a test with a procedure and a tested version, assesses
 * no criterion, gives the consent and publishes after the preview. The entry is then „Angaben der
 * Anbieterseite“ with „vom Anbieter angegeben“ and without a fulfilment breakdown
 * (`signals.fulfillment.none`), the consent nowhere to be seen (PUB-08, PUB-11, PUB-14, PRV-08);
 * S40 finds the product through its app-type filter and S41 shows the entry in the vendor channel
 * (DIR-01). From „Meine Beiträge“ (S53) the user publishes a new version with a new consent, which
 * S55 does not prefill (PUB-05, R-VEN-07).
 *
 * The product goes into the shared E2E directory under a name with the project's suffix; the five
 * browser projects run J7 side by side, so their products may be offered to each other as matches
 * — the test then chooses „Keines davon“ — and the test finds its own product by name, never by a
 * count.
 */
const PASSWORD = 'e2e-Passwort-lang-genug';
const USE_CASE = 'HR-Anwendung';
const APP_TYPE = 'Website oder Webanwendung';
const PROCEDURE = 'BIK BITV-Test (Web)';
const VENDOR = 'J7 Beispiel Software GmbH';

const main = (page: Page) => page.locator('main');
const heading = (page: Page) => main(page).getByRole('heading', { level: 1 });
const stepHeading = (page: Page, name: string) => main(page).getByRole('heading', { level: 2, name, exact: true });
const next = (page: Page) => main(page).getByRole('button', { name: 'Weiter', exact: true });

/** Today as S55's date fields want it, „TT.MM.JJJJ“. */
function today(): string {
  const now = new Date();
  return `${String(now.getDate()).padStart(2, '0')}.${String(now.getMonth() + 1).padStart(2, '0')}.${now.getFullYear()}`;
}

/** Material fades text in once per field after it starts; axe must see the settled colours (#339). */
async function fieldsSettled(page: Page): Promise<void> {
  const fields = main(page).locator('mat-form-field:visible');
  await expect(main(page).locator('mat-form-field.mat-form-field-animations-enabled:visible')).toHaveCount(await fields.count());
  await settled(main(page));
}

/** Tab to a control and type into it. */
async function typeInto(page: Page, field: Locator, value: string): Promise<void> {
  await tabTo(page, field);
  await field.fill(value);
}

/** „Weiter“ with the keyboard; the next step's heading takes the focus. */
async function nextStep(page: Page, step: string): Promise<void> {
  await tabTo(page, next(page));
  await page.keyboard.press('Enter');
  await expect(stepHeading(page, step)).toBeFocused();
}

/** Step 4 ⚖️: who, for whom, today, how, and the confirmation (R-VEN-05). */
async function giveConsent(page: Page, givenBy: string, onBehalfOf: string): Promise<void> {
  await typeInto(page, main(page).getByRole('textbox', { name: 'Zustimmung erteilt von' }), givenBy);
  await typeInto(page, main(page).getByRole('textbox', { name: 'für (auftraggebende Stelle)' }), onBehalfOf);
  await typeInto(page, main(page).getByRole('textbox', { name: 'Datum der Zustimmung' }), today());
  await typeInto(page, main(page).getByRole('textbox', { name: 'Wie wurde zugestimmt? (optional)' }), 'schriftlich per E-Mail');
  const confirm = main(page).getByRole('checkbox', { name: /^Ich bestätige, dass die auftraggebende Stelle/ });
  await tabTo(page, confirm);
  await page.keyboard.press('Space');
  await expect(confirm).toBeChecked();
}

/** „Prüfergebnis veröffentlichen“ in step 5; the success takes the place of the form. */
async function publish(page: Page, method: 'POST' | 'PUT'): Promise<void> {
  const sent = page.waitForResponse(
    (response) => response.request().method() === method && /\/vendor-publications(\/[0-9a-f-]{36})?$/.test(new URL(response.url()).pathname),
  );
  await tabTo(page, main(page).getByRole('button', { name: 'Prüfergebnis veröffentlichen' }));
  await page.keyboard.press('Enter');
  expect((await sent).ok()).toBe(true);
  await expect(heading(page)).toHaveText('Prüfergebnis veröffentlicht');
  await expect(heading(page)).toBeFocused();
}

test.describe('J7 vendor publication (R-VEN-01 – R-VEN-07)', () => {
  test('INV:A11Y-02 INV:A11Y-01 INV:A11Y-08 INV:PUB-08 INV:PUB-14 INV:PRV-08 INV:PUB-05 a user without organisation publishes a test result through S55, finds it in the vendor channel and publishes a new version from S53', async ({
    page,
  }, testInfo) => {
    test.setTimeout(300_000);
    const suffix = `${testInfo.project.name}-${Date.now()}`;
    const address = `j7-${suffix}@example.invalid`;
    const profile = `J7 Prüfhaus ${suffix}`.slice(0, 60);
    const product = `J7 Prüfsoftware ${suffix}`;
    const givenBy = `Leitung Qualität ${suffix}`;

    // A confirmed account without an organisation and without a profile
    await registerConfirmedAccount(page.request, address, PASSWORD);
    await signInThroughApi(page, address, PASSWORD);

    // S55 without a vendor profile: the gate creates one (R-VEN-01)
    // The first page load only sets the title: the skip link stays first, the H1 is not focused
    await page.goto('/beitragen/pruefergebnis');
    await expect(heading(page)).toHaveText('Prüfergebnis veröffentlichen');
    await expect(main(page).getByText(/^Um ein Prüfergebnis zu veröffentlichen, legen Sie zuerst ein Beitragsprofil/)).toBeVisible();
    await expectNoAxeViolations(page, testInfo, 'j7-s55-gate');
    await tabTo(page, main(page).getByRole('button', { name: 'Neues Beitragsprofil anlegen' }));
    await page.keyboard.press('Enter');
    const profileDialog = page.getByRole('dialog', { name: 'Beitragsprofil anlegen' });
    // MatDialog moves the focus when it has opened (S6-01)
    await expect(profileDialog.getByRole('textbox', { name: 'Anzeigename' })).toBeFocused();
    await page.keyboard.type(profile);
    const vendorKind = profileDialog.getByRole('radio', { name: 'Für einen Anbieter' });
    await tabTo(page, vendorKind);
    await page.keyboard.press('Space');
    await expect(vendorKind).toBeChecked();
    await expect(profileDialog.getByRole('radio', { name: 'Als Einzelperson' })).toHaveCount(0);
    await tabTo(page, profileDialog.getByRole('button', { name: 'Profil anlegen' }));
    await page.keyboard.press('Enter');
    await expect(profileDialog).toBeHidden();

    // Step 1: a new product, a use case, an app type (R-VEN-02, PUB-11)
    await expect(stepHeading(page, 'Produkt')).toBeFocused();
    await typeInto(page, main(page).getByRole('textbox', { name: 'Produktname' }), product);
    await typeInto(page, main(page).getByRole('textbox', { name: 'Anbieter' }), VENDOR);
    const useCases = main(page).getByRole('combobox', { name: 'Für welche Verwendungszwecke ist das Produkt gedacht? (optional)' });
    await tabTo(page, useCases);
    await page.keyboard.type('HR');
    // An autocomplete, not a select: Material may clear the highlighted option one task later (#580)
    await chooseFirstOption(page, useCases, USE_CASE, main(page).getByRole('button', { name: `${USE_CASE} entfernen` }));
    await expect(useCases).toBeFocused();
    await page.keyboard.press('Escape');
    const appType = main(page).getByRole('checkbox', { name: APP_TYPE, exact: true });
    await tabTo(page, appType);
    await page.keyboard.press('Space');
    await expect(appType).toBeChecked();
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'j7-s55-step1');
    await tabTo(page, next(page));
    await page.keyboard.press('Enter');
    // A product of another browser project may be offered: then „Keines davon“ (PUB-07)
    const newProduct = main(page).getByRole('radio', { name: /^Keines davon/ });
    await expect(stepHeading(page, 'Prüfung').or(newProduct)).toBeVisible();
    if (await newProduct.isVisible()) {
      const matches = main(page).getByRole('group', { name: 'Diese Produkte im Verzeichnis haben einen ähnlichen Namen:' });
      await tabTo(page, matches.getByRole('radio').first());
      await arrowTo(page, newProduct);
      await expect(newProduct).toBeChecked();
      await nextStep(page, 'Prüfung');
    }

    // Step 2: tested, one evidence with a procedure and the tested version (R-VEN-03, SIG-03)
    await expect(stepHeading(page, 'Prüfung')).toBeFocused();
    const tested = main(page).getByRole('radio', { name: 'Ja' });
    await tabTo(page, tested);
    await page.keyboard.press('Space');
    await expect(tested).toBeChecked();
    const kind = main(page).getByRole('combobox', { name: 'Art der Prüfung' });
    await tabTo(page, kind);
    await page.keyboard.press('Enter');
    await arrowToOption(page, PROCEDURE);
    await page.keyboard.press('Enter');
    await expect(kind).toContainText(PROCEDURE);
    await typeInto(page, main(page).getByRole('textbox', { name: 'Prüfende Stelle' }), 'J7 Prüfstelle Nord');
    await typeInto(page, main(page).getByRole('textbox', { name: 'Datum der Prüfung' }), today());
    await typeInto(page, main(page).getByRole('textbox', { name: 'Geprüfte Version (optional)' }), '4.2');
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'j7-s55-step2');
    await nextStep(page, 'Kriterien (optional)');

    // Step 3: no assessment (R-VEN-04, PUB-14)
    await expect(main(page).getByRole('group', { name: 'Welche Funktionen hat das Produkt?' })).toBeVisible();
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'j7-s55-step3');
    await tabTo(page, main(page).getByRole('button', { name: 'Ohne Kriterien weiter' }));
    await page.keyboard.press('Enter');

    // Step 4: the consent ⚖️, never prefilled (R-VEN-05)
    await expect(stepHeading(page, 'Zustimmung')).toBeFocused();
    await expect(main(page).getByRole('textbox', { name: 'Zustimmung erteilt von' })).toHaveValue('');
    await giveConsent(page, givenBy, VENDOR);
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'j7-s55-step4');
    await nextStep(page, 'Vorschau und Veröffentlichen');

    // Step 5: the profile created in the gate, the preview with the real entry card (R-VEN-06)
    await expect(main(page).getByRole('radio', { name: new RegExp(`^${profile}`) })).toBeChecked();
    const preview = main(page).getByRole('region', { name: 'So erscheint Ihr Eintrag' });
    await expect(preview.getByText(product)).toBeVisible();
    await expect(preview.getByText('Keine Einschätzungen einzelner Kriterien veröffentlicht.')).toBeVisible();
    // Nothing is stored yet: no link to the entry or its criteria
    await expect(preview.getByRole('link', { name: /Eintrag ansehen|Einschätzung je Kriterium/ })).toHaveCount(0);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j7-s55-step5');
    await publish(page, 'POST');
    await expect(main(page).getByText(/^Ihr Prüfergebnis ist veröffentlicht\./)).toBeVisible();
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j7-s55-success');

    // S42: „Angaben der Anbieterseite“, „vom Anbieter angegeben“, no fulfilment, no consent (PUB-08, PUB-14, PRV-08)
    await tabTo(page, main(page).getByRole('link', { name: 'Eintrag ansehen' }));
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/eintraege\/[0-9a-f-]{36}$/);
    const entryUrl = page.url();
    await expect(heading(page)).toBeFocused();
    await expect(main(page).getByText('Angaben der Anbieterseite').first()).toBeVisible();
    await expect(main(page).getByText('(vom Anbieter angegeben)', { exact: false }).first()).toBeVisible();
    await expect(main(page).getByText('Keine Einschätzungen einzelner Kriterien veröffentlicht.')).toBeVisible();
    await expect(main(page).getByText(givenBy)).toHaveCount(0);
    await expect(main(page).getByText('schriftlich per E-Mail')).toHaveCount(0);

    // S40 finds the product through its app-type filter, S41 shows the entry in the vendor channel (DIR-01)
    await page.goto(`/produkte?q=${encodeURIComponent(product)}`);
    // isVisible() does not wait: before S40 has rendered it would skip the disclosure of the compact layout
    await expect(main(page).getByRole('heading', { level: 1, name: 'Produktverzeichnis' })).toBeVisible();
    const disclosure = main(page).getByRole('button', { name: /^Filter und Sortierung/ });
    if (await disclosure.isVisible()) {
      await tabTo(page, disclosure);
      await page.keyboard.press('Enter');
      await expect(disclosure).toHaveAttribute('aria-expanded', 'true');
    }
    const appTypeFilter = main(page).getByRole('combobox', { name: 'Anwendungstyp' });
    await tabTo(page, appTypeFilter);
    await page.keyboard.press('Enter');
    await arrowToOption(page, APP_TYPE);
    await page.keyboard.press('Space');
    await page.keyboard.press('Escape');
    await expect(appTypeFilter).toContainText(APP_TYPE);
    const result = main(page).getByRole('link', { name: product, exact: true });
    await expect(result).toBeVisible();
    await tabTo(page, result);
    await page.keyboard.press('Enter');
    await expect(heading(page)).toHaveText(product);
    await expect(heading(page)).toBeFocused();
    const vendorChannel = main(page).getByRole('region', { name: 'Angaben der Anbieterseite' });
    const row = vendorChannel.locator('pa-entry-row').filter({ hasText: profile });
    await expect(row).toHaveCount(1);
    const details = row.getByRole('button', { name: /^Details/ });
    await tabTo(page, details);
    await page.keyboard.press('Enter');
    await expect(details).toHaveAttribute('aria-expanded', 'true');
    await expect(vendorChannel.getByRole('article').getByText('Keine Einschätzungen einzelner Kriterien veröffentlicht.')).toBeVisible();
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j7-s41');

    // S53 → S55 in the update mode: prefilled but the consent, a new version of the same entry (R-VEN-07, PUB-05)
    await page.goto('/beitragen');
    await expect(heading(page)).toHaveText('Beitragen');
    const item = main(page).getByRole('listitem').filter({ hasText: `${product} – Prüfergebnis` });
    await expect(item).toHaveCount(1);
    await tabTo(page, item.getByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' }));
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/beitragen\/pruefergebnis\/[0-9a-f-]{36}$/);
    await expect(heading(page)).toHaveText(`Neues Prüfergebnis für ${product}`);
    await expect(heading(page)).toBeFocused();
    await expect(main(page).getByRole('textbox', { name: 'Produktname' })).toHaveCount(0);
    await expect(main(page).getByRole('checkbox', { name: APP_TYPE, exact: true })).toBeChecked();
    await expect(main(page).getByRole('button', { name: `${USE_CASE} entfernen` })).toBeVisible();
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'j7-s55-update-step1');
    await nextStep(page, 'Prüfung');
    await expect(main(page).getByRole('textbox', { name: 'Prüfende Stelle' })).toHaveValue('J7 Prüfstelle Nord');
    await expect(main(page).getByRole('textbox', { name: 'Geprüfte Version (optional)' })).toHaveValue('4.2');
    await typeInto(page, main(page).getByRole('textbox', { name: 'Geprüfte Version (optional)' }), '4.3');
    await nextStep(page, 'Kriterien (optional)');
    await tabTo(page, main(page).getByRole('button', { name: 'Ohne Kriterien weiter' }));
    await page.keyboard.press('Enter');
    await expect(stepHeading(page, 'Zustimmung')).toBeFocused();
    await expect(main(page).getByText(/^Für jede neue Fassung brauchen wir die Zustimmung/)).toBeVisible();
    await expect(main(page).getByRole('textbox', { name: 'Zustimmung erteilt von' })).toHaveValue('');
    await expect(main(page).getByRole('checkbox', { name: /^Ich bestätige, dass die auftraggebende Stelle/ })).not.toBeChecked();
    await giveConsent(page, `${givenBy} (neu)`, VENDOR);
    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'j7-s55-update-step4');
    await nextStep(page, 'Vorschau und Veröffentlichen');
    await expect(main(page)).toContainText(`Der Eintrag wird weiter unter dem Beitragsprofil „${profile}“ veröffentlicht.`);
    await expect(main(page).getByRole('button', { name: 'Neues Beitragsprofil anlegen' })).toHaveCount(0);
    await expect(main(page).getByRole('region', { name: 'So erscheint Ihr Eintrag' })).toBeVisible();
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j7-s55-update-step5');
    await publish(page, 'PUT');

    // The same entry, now with an earlier version
    await tabTo(page, main(page).getByRole('link', { name: 'Eintrag ansehen' }));
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(entryUrl);
    await expect(heading(page)).toBeFocused();
    await expect(main(page).getByRole('link', { name: /^Frühere Fassung vom / })).toHaveCount(1);
    await expect(main(page).getByText(`${givenBy} (neu)`)).toHaveCount(0);
  });
});
