// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Locator, type Page } from '@playwright/test';
import {
  acceptInvitationThroughApi,
  createCandidateThroughApi,
  createOrganizationThroughApi,
  createProjectThroughApi,
  inviteThroughApi,
  registerConfirmedAccount,
  saveListThroughApi,
} from '../support/accounts';
import { expectNoAxeViolations } from '../support/axe';
import { signInThroughApi } from '../support/session';
import { activeOption, arrowTo, arrowToOption, isShownInsteadOf, settled, tabTo } from '../support/keyboard';

/**
 * J2, workspace and Kanal-2 publication (TESTING §5.4, §6.1), in two tests with the keyboard only
 * (A11Y-02): they never click, tap or move the pointer, and reach every control with Tab from where
 * the page put the focus, as J1. Axe runs on the states in both appearances (A11Y-01, A11Y-08).
 * Every browser project runs them at its own viewport, so the two mobile projects go through the
 * layouts below 600 px (the compact K6, the short tab label).
 *
 * **Up to the assessment** (S6-22b — the exit check of migration step 5): an Owner of an
 * organisation of the test's own (account, organisation and its saved list built through the API:
 * registering and saving a list are J8 and J1) creates a project with a list in S31, takes a
 * criterion out of the project's copy on S11, adds a product in S33, records that it was tested
 * with one evidence in S34a and assesses the first criterion in S34b; Überblick and S32 then show
 * the evidence and count the assessment. A Reader of the same organisation, in a browser context of
 * their own, then walks S32 and the three tabs of S34 and finds the stored values without any input
 * (R-CAN-10).
 *
 * **The publication** (S8-15b — step 6): project, list with the procedures BIT inklusiv
 * Software-Test and BIK BITV-Test (Web), and the product with an internal note are built through the
 * API, as the first test builds them by keyboard. „Nicht bekannt“ stops S35 (R-PUB-02); its
 * „Zum Prüfnachweis“ leads to S34a, where „Ja“ and two evidences are recorded; S34b shows the two
 * derived „Geprüft nach …“ rows with „Ja“ (CAT-17) and gets one assessment; S35 publishes it as a
 * new product under a new profile; S42 shows the entry as „Unabhängige Angaben“ with the rationale
 * and without the private notes (PRV-01, PRV-02), S41 lists it. After a second assessment S34 says
 * the entry is out of date, S35 updates it (a second version of the same entry, PUB-15), and S36
 * withdraws it: S42 and S41 are gone, the candidate keeps its data. This test publishes into the
 * shared E2E directory, so its product and profile carry the test's suffix, the withdrawal removes
 * them from every public answer, and the specs that count the directory compare with the answer
 * their page received (`support/directory.ts`, S8-15 D6 (a)).
 *
 * Controls are found by role and accessible name, so the journey fails when a name goes missing.
 */
const PASSWORD = 'e2e-Passwort-lang-genug';
const LIST = 'HR-Software 2027';
const PRODUCT = 'BewerberPro';
const NOTE = 'Eigener Test mit der Tastatur.';
/** Private fields (PRV-01, PRV-02): never on S41 or S42. */
const INTERNAL_NOTE = 'Nur intern: Vertrag läuft bis 2028.';
const QUALIFICATION_NOTE = 'Nur intern: Prüfstelle seit Jahren bekannt.';

const main = (page: Page) => page.locator('main');
const heading = (page: Page) => main(page).getByRole('heading', { level: 1 });
const announcement = (page: Page) => page.locator('.cdk-live-announcer-element');

/**
 * From anywhere below the tabs of S34: Shift+Tab back to the selected tab — the only one in the tab
 * order (ARIA tabs) —, the arrow key to the tab at `index`, Enter. The tab's page takes the focus
 * to the H1.
 */
async function openTab(page: Page, index: number, from: 'above' | 'below'): Promise<void> {
  const tabs = main(page).getByRole('tab');
  await tabTo(page, main(page).getByRole('tab', { selected: true }), from === 'below' ? 'Shift+Tab' : 'Tab');
  for (let presses = 0; presses <= 3; presses++) {
    if (await tabs.nth(index).evaluate((element) => element === document.activeElement)) break;
    await page.keyboard.press('ArrowRight');
  }
  await expect(tabs.nth(index)).toBeFocused();
  await page.keyboard.press('Enter');
  await expect(tabs.nth(index)).toHaveAttribute('aria-selected', 'true');
  await expect(heading(page)).toBeFocused();
}

/** The evidence cards of S34a (the card of the test status has no title). */
const evidenceCards = (page: Page) => main(page).locator('.pa-evidence__card:has(.pa-evidence__card-title)');

/**
 * S34a: fills evidence card `n` (its kind combobox reached with Tab) with `testType`, the tester
 * „Prüfstelle Beispiel“, a date and, with `qualification`, the private note on the tester (PRV-01).
 */
async function fillEvidence(page: Page, card: Locator, n: number, testType: string, qualification?: string): Promise<void> {
  await tabTo(page, card.getByRole('combobox', { name: 'Art der Prüfung' }));
  await page.keyboard.press('Enter');
  await arrowToOption(page, testType);
  await page.keyboard.press('Enter');
  await expect(card.getByRole('heading', { level: 3 })).toHaveText(`Prüfnachweis ${n}: ${testType}`);
  await tabTo(page, card.getByRole('textbox', { name: 'Wer hat geprüft?' }));
  await page.keyboard.type('Prüfstelle Beispiel');
  await tabTo(page, card.getByRole('textbox', { name: 'Datum der Prüfung' }));
  await page.keyboard.type('14.03.2026');
  if (qualification !== undefined) {
    await tabTo(page, card.getByRole('textbox', { name: /^Ihre Notiz zur Qualifikation der prüfenden Stelle/ }));
    await page.keyboard.type(qualification);
  }
}

/**
 * S34b: gives the criterion of `input` the level before „Nicht eingeschätzt“ by keyboard and, with
 * `note`, a rationale; each is saved by itself (R-CAN-06). Below 600 px the select „Einschätzung“,
 * whose list opens on the chosen „Nicht eingeschätzt“, the last option; from 600 px the radio group.
 * Returns the stored level.
 */
async function assess(page: Page, input: Locator, note?: string): Promise<string> {
  const saved = () =>
    page.waitForResponse((response) => response.request().method() === 'PUT' && new URL(response.url()).pathname.includes('/assessments/'));
  const valueSaved = saved();
  const levelSelect = input.getByRole('combobox', { name: 'Einschätzung' });
  const checkedLevel = input.getByRole('radio', { checked: true });
  // Not `count()`: right after the tab opens, the list is not rendered yet (#584)
  const compact = await isShownInsteadOf(levelSelect, checkedLevel);
  if (compact) {
    await tabTo(page, levelSelect);
    await page.keyboard.press('Enter');
    await expect(activeOption(page)).toHaveText('Nicht eingeschätzt');
    await page.keyboard.press('ArrowUp');
    await page.keyboard.press('Enter');
  } else {
    // ArrowUp checks the level before „Nicht eingeschätzt“
    await tabTo(page, checkedLevel);
    await page.keyboard.press('ArrowUp');
  }
  const stored = await valueSaved;
  expect(stored.status()).toBe(200);
  const level = (stored.request().postDataJSON() as { value: string }).value;
  expect(level).not.toBe('unknown');
  if (note === undefined) return level;
  const noteSaved = saved();
  const noteField = input.getByRole('textbox', { name: 'Worauf stützt sich Ihre Einschätzung? (optional)' });
  if (compact) {
    await tabTo(page, input.getByRole('button', { name: 'Begründung hinzufügen' }));
    await page.keyboard.press('Enter');
    await expect(noteField).toBeFocused();
  } else {
    await tabTo(page, noteField);
  }
  await page.keyboard.type(note);
  expect((await noteSaved).request().postDataJSON()).toMatchObject({ value: level, note });
  return level;
}

/**
 * Step 4 of S35: Tab to the confirmation, Space, Tab to `submit`, Enter; the success in place takes
 * the focus to its H1 `success` (R-PUB-06).
 */
async function confirmAndSend(page: Page, submit: string, success: string): Promise<void> {
  const confirmation = main(page).getByRole('checkbox', { name: 'Ich bestätige, dass meine Angaben nach bestem Wissen zutreffen.' });
  await tabTo(page, confirmation);
  await page.keyboard.press('Space');
  await expect(confirmation).toBeChecked();
  const sent = page.waitForResponse(
    (response) => response.request().method() === 'POST' && new URL(response.url()).pathname.endsWith('/publication'),
  );
  await tabTo(page, main(page).getByRole('button', { name: submit }));
  await page.keyboard.press('Enter');
  expect((await sent).ok()).toBe(true);
  await expect(heading(page)).toHaveText(success);
  await expect(heading(page)).toBeFocused();
}

/** The row of a `<dl>` inside `scope` whose term is `term`: its values. */
const valuesOf = (scope: Locator, term: string) => scope.locator(`dt:text-is("${term}") ~ dd`);

test.describe('J2 workspace and publication', () => {
  test('INV:A11Y-02 INV:A11Y-01 INV:A11Y-08 an Owner creates a project with a list, adjusts the list, adds a product, records its evidence and assesses a criterion by keyboard; a Reader finds all of it read only', async ({ page, browser, request }, testInfo) => {
    // Eight screens with axe in two appearances each and a second browser context (as J1)
    test.setTimeout(240_000);
    const suffix = `${testInfo.project.name}-${testInfo.workerIndex}-${Date.now()}`;
    const owner = `j2-owner-${suffix}@example.test`;
    const reader = `j2-reader-${suffix}@example.test`;
    const project = `Bewerbermanagement ${suffix}`;
    await registerConfirmedAccount(request, owner, PASSWORD);
    await registerConfirmedAccount(request, reader, PASSWORD);
    await signInThroughApi(page, owner, PASSWORD);
    const organizationId = await createOrganizationThroughApi(page, `Amt ${suffix}`);
    await saveListThroughApi(page.request, organizationId, LIST);
    await inviteThroughApi(page, organizationId, reader, 'reader');

    // S30 → S31: the name and the list of the organisation; the project gets its own copy (R-PRJ-01, R-PRJ-02)
    await page.goto('/projekte');
    await expect(main(page)).toContainText('Noch keine Beschaffungsprojekte.');
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s30');
    await tabTo(page, main(page).getByRole('button', { name: 'Projekt anlegen' }));
    await page.keyboard.press('Enter');
    const dialog = page.getByRole('dialog', { name: 'Beschaffungsprojekt anlegen' });
    // MatDialog moves the focus when it has opened (S6-01)
    await expect(dialog.getByRole('textbox', { name: 'Name des Projekts' })).toBeFocused();
    await page.keyboard.type(project);
    const listChoice = dialog.getByRole('combobox', { name: 'Kriterienliste (optional)' });
    await tabTo(page, listChoice);
    await page.keyboard.press('Enter');
    await arrowToOption(page, LIST);
    await page.keyboard.press('Enter');
    await expect(listChoice).toContainText(LIST);
    await expect(page.getByRole('option')).toHaveCount(0);
    await expect(dialog.locator('mat-form-field:not(.mat-form-field-animations-enabled)')).toHaveCount(0);
    await settled(dialog);
    await expectNoAxeViolations(page, testInfo, 'j2-s31');
    const assigned = page.waitForResponse(
      (response) => response.request().method() === 'PUT' && new URL(response.url()).pathname.endsWith('/criteria-configuration'),
    );
    await tabTo(page, dialog.getByRole('button', { name: 'Projekt anlegen' }));
    await page.keyboard.press('Enter');
    expect((await assigned).status()).toBe(200);

    // S32 with the copy and no product
    await expect(page).toHaveURL(/\/projekte\/[0-9a-f-]{36}$/);
    const projectUrl = page.url();
    await expect(heading(page)).toHaveText(project);
    await expect(heading(page)).toBeFocused();
    await expect(main(page)).toContainText('Noch keine Produkte in diesem Projekt.');
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s32-new');

    // S11 of the copy: one criterion is taken out; it is saved by itself (R-PRJ-06)
    await tabTo(page, main(page).getByRole('link', { name: 'Kriterienliste anpassen' }));
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/kriterienliste$/);
    await expect(heading(page)).toHaveText(LIST);
    await expect(heading(page)).toBeFocused();
    const cards = main(page).locator('pa-criterion-card');
    const listed = await cards.count();
    expect(listed).toBeGreaterThan(2);
    const excluded = page.waitForResponse(
      (response) => response.request().method() === 'PATCH' && new URL(response.url()).pathname.includes('/criteria/'),
    );
    const include = cards.first().getByRole('checkbox', { name: /^In Liste aufnehmen / });
    await tabTo(page, include);
    await page.keyboard.press('Space');
    expect((await excluded).ok()).toBe(true);
    await expect(include).not.toBeChecked();
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s11-copy');

    // Back to the project through the path above the H1 (#429): the link „Projekte › project“ by keyboard
    const path = main(page).getByRole('navigation', { name: 'Sie sind hier' });
    await tabTo(page, path.getByRole('link', { name: project }), 'Shift+Tab');
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(projectUrl);
    await expect(heading(page)).toHaveText(project);
    await expect(heading(page)).toBeFocused();

    // S32's menu „Produkt hinzufügen“ › „Neu erfassen“ → S33 (R-CAN-02); the first item is „Aus dem
    // Produktverzeichnis übernehmen“ (S8-21b)
    await tabTo(page, main(page).getByRole('button', { name: 'Produkt hinzufügen' }));
    await page.keyboard.press('Enter');
    await expect(page.getByRole('menuitem', { name: 'Aus dem Produktverzeichnis übernehmen' })).toBeFocused();
    const entry = page.getByRole('menuitem', { name: 'Neu erfassen' });
    await arrowTo(page, entry);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/produkte\/neu$/);
    await expect(heading(page)).toHaveText('Produkt hinzufügen');
    await expect(heading(page)).toBeFocused();
    await tabTo(page, main(page).getByRole('textbox', { name: 'Produktname' }));
    await page.keyboard.type(PRODUCT);
    await expect(main(page).locator('mat-form-field:not(.mat-form-field-animations-enabled)')).toHaveCount(0);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s33');
    const created = page.waitForResponse(
      (response) => response.request().method() === 'POST' && new URL(response.url()).pathname.endsWith('/candidates'),
    );
    await tabTo(page, main(page).getByRole('button', { name: 'Speichern' }));
    await page.keyboard.press('Enter');
    expect((await created).status()).toBe(201);

    // S34 Überblick: „Nicht bekannt“ and nothing assessed (SIG-03)
    await expect(page).toHaveURL(/\/produkte\/[0-9a-f-]{36}$/);
    const productUrl = page.url();
    await expect(heading(page)).toHaveText(PRODUCT);
    await expect(heading(page)).toBeFocused();
    await expect(main(page)).toContainText('Auf Barrierefreiheit geprüft: Nicht bekannt');
    // The criterion taken out on S11 is not assessed (WSP-03)
    const total = listed - 1;
    await expect(main(page)).toContainText(`0 von ${total} Kriterien eingeschätzt`);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s34-overview');

    // S34a: „Ja“, then one evidence of the first procedure (R-CAN-05, WSP-01)
    await openTab(page, 1, 'above');
    await expect(page).toHaveURL(/\/pruefnachweis$/);
    const status = (name: string) => main(page).getByRole('radio', { name, exact: true });
    await tabTo(page, status('Nicht bekannt'));
    await expect(status('Nicht bekannt')).toBeChecked();
    // „Ja“ is the first of the three: two steps up, without wrapping past the end (WebKit does not wrap)
    await page.keyboard.press('ArrowUp');
    await page.keyboard.press('ArrowUp');
    await expect(status('Ja')).toBeChecked();
    const card = evidenceCards(page);
    await expect(card.getByRole('heading', { level: 3 })).toHaveText('Prüfnachweis 1');
    await fillEvidence(page, card, 1, 'BIT inklusiv Software-Test');
    const evidenceSaved = page.waitForResponse(
      (response) => response.request().method() === 'POST' && new URL(response.url()).pathname.endsWith('/test-evidences'),
    );
    await tabTo(page, main(page).getByRole('button', { name: 'Speichern' }));
    await page.keyboard.press('Enter');
    expect((await evidenceSaved).status()).toBe(201);
    await expect(announcement(page)).toHaveText('Prüfnachweis gespeichert.');
    await expect(main(page).locator('mat-form-field:not(.mat-form-field-animations-enabled)')).toHaveCount(0);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s34a');

    // S34b: the first criterion gets a level and a note, both saved by themselves (R-CAN-06)
    await openTab(page, 2, 'below');
    await expect(page).toHaveURL(/\/einschaetzung$/);
    const inputs = main(page).locator('pa-assessment-input');
    await expect(inputs).toHaveCount(total);
    await expect(main(page).locator('.pa-assessment__count')).toHaveText(`0 von ${total} Kriterien eingeschätzt`);
    await expect(main(page).locator('mat-form-field:not(.mat-form-field-animations-enabled)')).toHaveCount(0);
    await assess(page, inputs.first(), NOTE);
    await expect(main(page).locator('.pa-assessment__count')).toHaveText(`1 von ${total} Kriterien eingeschätzt`);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s34b');

    // Überblick counts the assessment and names the evidence; S32 lists the product with both
    await openTab(page, 0, 'below');
    await expect(page).toHaveURL(productUrl);
    await expect(main(page)).toContainText('Auf Barrierefreiheit geprüft: Ja – 1 Prüfnachweis: BIT inklusiv Software-Test');
    await expect(main(page)).toContainText(`1 von ${total} Kriterien eingeschätzt`);
    await tabTo(page, main(page).getByRole('navigation', { name: 'Sie sind hier' }).getByRole('link', { name: project }), 'Shift+Tab');
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(projectUrl);
    await expect(heading(page)).toHaveText(project);
    await expect(heading(page)).toBeFocused();
    const item = main(page).locator('.pa-project__product');
    await expect(item.getByRole('heading', { level: 3 })).toHaveText(PRODUCT);
    await expect(item).toContainText(`1 von ${total} Kriterien eingeschätzt`);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s32-product');

    // The Reader view (R-CAN-10): the same project in a context of its own, by keyboard, without any input
    const context = await browser.newContext({ viewport: page.viewportSize() });
    try {
      const other = await context.newPage();
      await signInThroughApi(other, reader, PASSWORD);
      await acceptInvitationThroughApi(other, request, reader, 2);
      const controls = main(other).locator('input, textarea, select, mat-select, mat-radio-group, form');

      await other.goto(projectUrl);
      await expect(heading(other)).toHaveText(project);
      await expect(main(other).getByRole('button')).toHaveCount(0);
      await expect(controls).toHaveCount(0);
      await settled(main(other));
      await expectNoAxeViolations(other, testInfo, 'j2-reader-s32');

      await tabTo(other, main(other).getByRole('link', { name: PRODUCT, exact: true }));
      await other.keyboard.press('Enter');
      await expect(other).toHaveURL(productUrl);
      await expect(heading(other)).toHaveText(PRODUCT);
      await expect(heading(other)).toBeFocused();
      await expect(main(other).getByRole('link', { name: 'Bearbeiten' })).toHaveCount(0);
      await expect(main(other).getByRole('button')).toHaveCount(1); // the legend
      await expect(controls).toHaveCount(0);
      await settled(main(other));
      await expectNoAxeViolations(other, testInfo, 'j2-reader-s34');

      await openTab(other, 1, 'above');
      await expect(valuesOf(main(other), 'Wurde das Produkt auf Barrierefreiheit geprüft?')).toHaveText('Ja');
      const evidence = main(other).locator('.pa-evidence__card:has(.pa-evidence__card-title)');
      await expect(evidence.getByRole('heading', { level: 3 })).toHaveText('Prüfnachweis 1: BIT inklusiv Software-Test');
      await expect(valuesOf(evidence, 'Wer hat geprüft?')).toHaveText('Prüfstelle Beispiel');
      await expect(valuesOf(evidence, 'Datum der Prüfung')).toHaveText('14.03.2026');
      await expect(main(other).getByRole('button')).toHaveCount(0);
      await expect(controls).toHaveCount(0);
      await settled(main(other));
      await expectNoAxeViolations(other, testInfo, 'j2-reader-s34a');

      // No control below the tabs: the selected tab is the last tab stop before the footer
      await openTab(other, 2, 'above');
      const assessed = main(other).locator('.pa-assessment__card:has(h2)').first();
      await expect(valuesOf(assessed, 'Begründung')).toHaveText(NOTE);
      await expect(valuesOf(assessed, 'Einschätzung')).not.toHaveText('Nicht eingeschätzt');
      await expect(main(other).locator('.pa-assessment__count')).toHaveText(`1 von ${total} Kriterien eingeschätzt`);
      await expect(main(other).locator('pa-assessment-input')).toHaveCount(0);
      await expect(controls).toHaveCount(0);
      await settled(main(other));
      await expectNoAxeViolations(other, testInfo, 'j2-reader-s34b');
    } finally {
      await context.close();
    }
  });

  test('INV:A11Y-02 INV:A11Y-01 INV:A11Y-08 INV:PRV-02 an Owner is stopped by „Nicht bekannt“, records two evidences, publishes the product as „Unabhängige Angaben“, finds it on S42 and S41, updates the entry and withdraws it by keyboard', async ({ page, request }, testInfo) => {
    // Eleven states with axe in two appearances each
    test.setTimeout(300_000);
    const suffix = `${testInfo.project.name}-${testInfo.workerIndex}-${Date.now()}`;
    const owner = `j2-publisher-${suffix}@example.test`;
    // Names of its own: on a shared stack the other projects publish theirs at the same time (S35 step 1 may list them)
    const product = `Bewerbungsportal ${suffix}`;
    const profile = `Vergabestelle ${suffix}`;
    await registerConfirmedAccount(request, owner, PASSWORD);
    await signInThroughApi(page, owner, PASSWORD);
    const organizationId = await createOrganizationThroughApi(page, `Amt ${suffix}`);
    const listId = await saveListThroughApi(page.request, organizationId, LIST, ['softwareTest', 'bikWeb']);
    const projectId = await createProjectThroughApi(page.request, organizationId, `Bewerbermanagement ${suffix}`, listId);
    const candidateId = await createCandidateThroughApi(page.request, projectId, product, INTERNAL_NOTE);
    const candidateUrl = `/projekte/${projectId}/produkte/${candidateId}`;

    // S34 → S35 blocked by „Nicht bekannt“ (R-PUB-02, SIG-10)
    await page.goto(candidateUrl);
    await expect(heading(page)).toHaveText(product);
    await expect(main(page)).toContainText('Auf Barrierefreiheit geprüft: Nicht bekannt');
    const publishLink = main(page).getByRole('link', { name: 'Im Produktverzeichnis veröffentlichen' });
    await expect(publishLink).toHaveAccessibleDescription('Erst möglich, wenn angegeben ist, ob das Produkt geprüft wurde.');
    await tabTo(page, publishLink);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/veroeffentlichen$/);
    await expect(heading(page)).toHaveText('Eintrag veröffentlichen');
    await expect(heading(page)).toBeFocused();
    await expect(main(page).getByText('Prüfstatus fehlt noch')).toBeVisible();
    await expect(main(page).getByRole('button', { name: 'Eintrag veröffentlichen' })).toHaveCount(0);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s35-blocked');

    // „Zum Prüfnachweis“: S34a with the focus on the test status; „Ja“ and two evidences (R-CAN-05, WSP-01)
    await tabTo(page, main(page).getByRole('link', { name: 'Zum Prüfnachweis' }));
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/pruefnachweis$/);
    const status = (name: string) => main(page).getByRole('radio', { name, exact: true });
    // S35's link moves the focus to the chosen option of the test status, not the H1 (R-PUB-02)
    await expect(status('Nicht bekannt')).toBeFocused();
    await expect(status('Nicht bekannt')).toBeChecked();
    await page.keyboard.press('ArrowUp');
    await page.keyboard.press('ArrowUp');
    await expect(status('Ja')).toBeChecked();
    await fillEvidence(page, evidenceCards(page).first(), 1, 'BIT inklusiv Software-Test', QUALIFICATION_NOTE);
    await tabTo(page, main(page).getByRole('button', { name: 'Weiteren Prüfnachweis hinzufügen' }));
    await page.keyboard.press('Enter');
    await expect(evidenceCards(page)).toHaveCount(2);
    // The new card focuses its kind
    await expect(evidenceCards(page).nth(1).getByRole('combobox', { name: 'Art der Prüfung' })).toBeFocused();
    await fillEvidence(page, evidenceCards(page).nth(1), 2, 'BIK BITV-Test (Web)');
    const evidences: number[] = [];
    page.on('response', (response) => {
      if (response.request().method() === 'POST' && new URL(response.url()).pathname.endsWith('/test-evidences')) {
        evidences.push(response.status());
      }
    });
    await tabTo(page, main(page).getByRole('button', { name: 'Speichern' }));
    await page.keyboard.press('Enter');
    await expect(announcement(page)).toHaveText('Prüfnachweis gespeichert.');
    expect(evidences).toEqual([201, 201]);
    await expect(main(page).locator('mat-form-field:not(.mat-form-field-animations-enabled)')).toHaveCount(0);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s34a-two-evidences');

    // S34b: the two procedure criteria show the derived „Ja“, read only and not counted (CAT-17); one criterion with a rationale
    await openTab(page, 2, 'below');
    await expect(page).toHaveURL(/\/einschaetzung$/);
    const procedures = main(page).locator('.pa-assessment__procedure');
    await expect(procedures).toHaveCount(2);
    await expect(procedures.locator('.pa-assessment__card-title')).toHaveText([/^Geprüft nach /, /^Geprüft nach /]);
    await expect(procedures.locator('.pa-assessment__text')).toHaveText(['Ja', 'Ja']);
    await expect(procedures.locator('input, mat-select, textarea')).toHaveCount(0);
    const inputs = main(page).locator('pa-assessment-input');
    await expect(inputs.first()).toBeVisible();
    const total = await inputs.count();
    await expect(main(page).locator('.pa-assessment__count')).toHaveText(`0 von ${total} Kriterien eingeschätzt`);
    await expect(main(page).locator('mat-form-field:not(.mat-form-field-animations-enabled)')).toHaveCount(0);
    await assess(page, inputs.first(), NOTE);
    await expect(main(page).locator('.pa-assessment__count')).toHaveText(`1 von ${total} Kriterien eingeschätzt`);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s34b-procedures');

    // S35, four steps (R-PUB-03 – R-PUB-06): a new product, a new profile, confirmed
    await openTab(page, 0, 'below');
    await tabTo(page, publishLink);
    await expect(publishLink).not.toHaveAttribute('aria-describedby');
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/veroeffentlichen$/);
    await expect(heading(page)).toBeFocused();
    const step = (name: string) => main(page).getByRole('heading', { level: 2, name });
    const next = () => main(page).getByRole('button', { name: 'Weiter' });
    await expect(step('Produkt zuordnen')).toBeVisible();
    const newProduct = main(page).getByRole('radio', { name: `Keines davon – „${product}“ neu ins Verzeichnis aufnehmen` });
    // Nothing is chosen for the user: Tab reaches the first option, the arrows the last one, Space checks it
    await tabTo(page, main(page).getByRole('radio').first());
    await arrowTo(page, newProduct);
    await page.keyboard.press('Space');
    await expect(newProduct).toBeChecked();
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s35-step1');
    await tabTo(page, next());
    await page.keyboard.press('Enter');
    // Each step's H2 takes the focus
    await expect(step('Inhalt prüfen')).toBeFocused();
    await tabTo(page, next());
    await page.keyboard.press('Enter');
    await expect(step('Unter welchem Namen?')).toBeFocused();
    await tabTo(page, main(page).getByRole('button', { name: 'Neues Beitragsprofil anlegen' }));
    await page.keyboard.press('Enter');
    const profileDialog = page.getByRole('dialog', { name: 'Beitragsprofil anlegen' });
    // MatDialog moves the focus when it has opened (S6-01)
    await expect(profileDialog.getByRole('textbox', { name: 'Anzeigename' })).toBeFocused();
    await page.keyboard.type(profile);
    await tabTo(page, profileDialog.getByRole('radio', { name: 'Als Einzelperson' }));
    await page.keyboard.press('ArrowDown');
    await expect(profileDialog.getByRole('radio', { name: 'Für eine Organisation' })).toBeChecked();
    const profileCreated = page.waitForResponse(
      (response) => response.request().method() === 'POST' && new URL(response.url()).pathname.endsWith('/contributor-profiles'),
    );
    await tabTo(page, profileDialog.getByRole('button', { name: 'Profil anlegen' }));
    await page.keyboard.press('Enter');
    expect((await profileCreated).status()).toBe(201);
    await expect(profileDialog).toBeHidden();
    await expect(main(page).getByRole('radio', { name: `${profile} · Organisation` })).toBeChecked();
    await expect(main(page).getByText('Ihr Eintrag wird als „Unabhängige Angaben“ gekennzeichnet.')).toBeVisible();
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s35-step3');
    await tabTo(page, next());
    await page.keyboard.press('Enter');
    await expect(step('Bestätigen')).toBeFocused();
    await confirmAndSend(page, 'Eintrag veröffentlichen', 'Eintrag veröffentlicht');
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s35-success');

    // „Eintrag ansehen“ → S42: „Unabhängige Angaben“ with the rationale, without the private notes (PUB-09, PRV-01, PRV-02)
    await tabTo(page, main(page).getByRole('link', { name: 'Eintrag ansehen' }));
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/eintraege\/[0-9a-f-]{36}$/);
    const entryUrl = page.url();
    await expect(heading(page)).toHaveText(`Eintrag von ${profile} zu ${product}`);
    await expect(heading(page)).toBeFocused();
    await expect(main(page).getByRole('article').getByRole('heading', { level: 2, name: 'Unabhängige Angaben' })).toBeVisible();
    // A table on wide screens, a list on narrow ones (`entry-assessments`)
    await expect(main(page).getByRole('region', { name: 'Einschätzung je Kriterium' })).toContainText(NOTE);
    await expect(main(page)).not.toContainText(INTERNAL_NOTE);
    await expect(main(page)).not.toContainText(QUALIFICATION_NOTE);
    await expect(main(page).getByRole('link', { name: /^Frühere Fassung vom / })).toHaveCount(0);
    await expect(main(page).locator('mat-form-field:not(.mat-form-field-animations-enabled)')).toHaveCount(0);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s42');

    // The path above the H1 → S41: the entry in „Unabhängige Angaben“, nothing of the vendor (R-ENT-01)
    await tabTo(page, main(page).getByRole('navigation', { name: 'Sie sind hier' }).getByRole('link', { name: product }), 'Shift+Tab');
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/produkte\/[0-9a-f-]{36}$/);
    const productPage = page.url();
    await expect(heading(page)).toHaveText(product);
    await expect(main(page).getByRole('region', { name: 'Unabhängige Angaben' }).locator('pa-entry-row')).toHaveCount(1);
    await expect(main(page).getByRole('region', { name: 'Angaben der Anbieterseite' })).toContainText(
      'Die Anbieterseite hat zu diesem Produkt noch keine Angaben veröffentlicht.',
    );
    await expect(main(page)).not.toContainText(INTERNAL_NOTE);
    await expect(main(page).locator('mat-form-field:not(.mat-form-field-animations-enabled)')).toHaveCount(0);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s41');

    // S34 published (R-CAN-04, R-PUB-07): the card with day and profile, „Eintrag aktualisieren“ in the title row
    await page.goto(candidateUrl);
    await expect(heading(page)).toHaveText(product);
    const card = main(page)
      .locator('.pa-overview__card')
      .filter({ has: page.getByRole('heading', { level: 2, name: 'Veröffentlichung' }) });
    await expect(card).toContainText(/Veröffentlicht am \d{2}\.\d{2}\.\d{4}\./);
    await expect(card).toContainText(`Veröffentlicht unter dem Beitragsprofil „${profile}“.`);
    const updateLink = main(page).getByRole('link', { name: 'Eintrag aktualisieren' });
    await expect(updateLink).toBeVisible();
    await expect(publishLink).toHaveCount(0);
    await expect(main(page).getByText(/^Sie haben seit der Veröffentlichung Änderungen vorgenommen/)).toHaveCount(0);

    // A second assessment after the publication: the title row says so (candidate.published.changed, S8-15 D4 (a))
    await openTab(page, 2, 'above');
    await assess(page, inputs.nth(1));
    await expect(main(page).locator('.pa-assessment__count')).toHaveText(`2 von ${total} Kriterien eingeschätzt`);
    await openTab(page, 0, 'below');
    await expect(updateLink).toHaveAccessibleDescription(
      'Sie haben seit der Veröffentlichung Änderungen vorgenommen. Möchten Sie den Eintrag aktualisieren?',
    );
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s34-published');

    // S35 updating (R-PUB-05, PUB-15): no product step, the profile fixed; the same entry gets a second version
    await tabTo(page, updateLink);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/veroeffentlichen$/);
    await expect(heading(page)).toHaveText('Eintrag aktualisieren');
    await expect(heading(page)).toBeFocused();
    await expect(step('Inhalt prüfen')).toBeVisible();
    await expect(main(page).getByRole('radio')).toHaveCount(0);
    await tabTo(page, next());
    await page.keyboard.press('Enter');
    await expect(step('Unter welchem Namen?')).toBeFocused();
    await expect(main(page)).toContainText(`Der Eintrag wird weiter unter dem Beitragsprofil „${profile}“ veröffentlicht.`);
    await expect(main(page).getByRole('button', { name: 'Neues Beitragsprofil anlegen' })).toHaveCount(0);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s35-update');
    await tabTo(page, next());
    await page.keyboard.press('Enter');
    await expect(step('Bestätigen')).toBeFocused();
    await confirmAndSend(page, 'Eintrag aktualisieren', 'Eintrag aktualisiert');
    await tabTo(page, main(page).getByRole('link', { name: 'Eintrag ansehen' }));
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(entryUrl);
    await expect(heading(page)).toBeFocused();
    await expect(main(page).getByRole('link', { name: /^Frühere Fassung vom / })).toHaveCount(1);

    // S36 from the card of S34 (R-PUB-08): the entry leaves the directory, the candidate stays
    await page.goto(candidateUrl);
    await expect(heading(page)).toHaveText(product);
    await tabTo(page, card.getByRole('button', { name: 'Veröffentlichung zurückziehen' }));
    await page.keyboard.press('Enter');
    const withdrawDialog = page.getByRole('dialog', { name: 'Veröffentlichung zurückziehen?' });
    await expect(withdrawDialog.getByRole('heading', { level: 2 })).toBeFocused();
    await expect(withdrawDialog).toContainText('Der Eintrag ist danach im Produktverzeichnis nicht mehr sichtbar.');
    await settled(withdrawDialog);
    await expectNoAxeViolations(page, testInfo, 'j2-s36');
    const withdrawn = page.waitForResponse(
      (response) => response.request().method() === 'DELETE' && new URL(response.url()).pathname.includes('/directory/entries/'),
    );
    await tabTo(page, withdrawDialog.getByRole('button', { name: 'Veröffentlichung zurückziehen' }));
    await page.keyboard.press('Enter');
    expect((await withdrawn).status()).toBe(204);
    await expect(withdrawDialog).toBeHidden();
    await expect(announcement(page)).toHaveText('Die Veröffentlichung wurde zurückgezogen.');
    await expect(card.getByRole('heading', { level: 2, name: 'Veröffentlichung' })).toBeFocused();
    await expect(card).toContainText('Noch nicht im Produktverzeichnis veröffentlicht.');
    await expect(publishLink).toBeVisible();
    await expect(updateLink).toHaveCount(0);
    await expect(main(page)).toContainText(`2 von ${total} Kriterien eingeschätzt`);
    await settled(main(page));
    await expectNoAxeViolations(page, testInfo, 'j2-s34-withdrawn');

    // Neither the entry nor its product has a page any more (SPEC §8.21)
    await page.goto(entryUrl);
    await expect(page.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeVisible();
    await page.goto(productPage);
    await expect(page.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeVisible();
  });
});
