// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page, type TestInfo } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { registerAccount } from '../support/accounts';
import { SessionClock } from '../support/clock';
import { accountMenuButton, openAccountMenu, signInThroughApi } from '../support/session';
import { CONFIRMED_USER, TEST_USER_PASSWORD } from '../support/users';

/**
 * J5 — the session (TESTING §5.4; SPEC R-AUTH-06, R-AUTH-07; A11Y-04, SEC-03, SEC-07; S5-30) on a
 * controlled clock: the browser's `page.clock` and the API's clock of this browser context
 * (`support/clock.ts`), moved together. The idle limit is 30 minutes, the absolute limit 8 hours,
 * the warning 5 minutes before the earlier one (🔧 defaults of the E2E stack).
 *
 * Each test registers its own account, so it may let the session expire and change the settings;
 * the seeded user is only signed in (owner decision S5-30 D3 (b)). The page with input is S60: a
 * choice is applied at once and saved with a signed-in request.
 */

const PASSWORD = 'e2e-Sitzung-Passwort-1';
const WIDE = { width: 1280, height: 800 };

const warning = (page: Page) => page.getByRole('alertdialog', { name: 'Ihre Sitzung endet bald' });
const overlay = (page: Page) => page.getByRole('dialog', { name: 'Sie wurden abgemeldet' });
const announcement = (page: Page) => page.locator('.cdk-live-announcer-element');
const dark = (page: Page) => page.getByRole('radio', { name: 'Dunkel' });
const RESTORED = 'Sie sind wieder angemeldet. Ihre Eingaben sind erhalten.';
const OTHER_ACCOUNT = 'Sie wurden in einem anderen Tab mit einem anderen Konto angemeldet. Die Seite wurde neu geladen.';
/** The notice why the page changed (`shell.session.otherAccount`, #487): visible until closed, announced by the snackbar. */
const otherAccountNotice = (page: Page) => page.locator('mat-snack-bar-container').filter({ hasText: OTHER_ACCOUNT });
const SESSION_CHANGED = 'Sie haben sich in einem anderen Tab neu angemeldet. Die Aktion wurde nicht ausgeführt. Bitte versuchen Sie es erneut.';
/** The notice of a refused write (`shell.session.changed`, #543): visible until closed, announced by the snackbar. */
const sessionChangedNotice = (page: Page) => page.locator('mat-snack-bar-container').filter({ hasText: SESSION_CHANGED });

/**
 * Records every text of the live announcer from now on: after the sign-in in the overlay the
 * settings are read again, and the loading announcement „Wird geladen …“ follows `restored` (S5-30
 * open point), so the last text alone does not show what was announced.
 */
async function recordAnnouncements(page: Page): Promise<void> {
  await page.evaluate(() => {
    const seen: string[] = [];
    (window as unknown as { paAnnouncements: string[] }).paAnnouncements = seen;
    new MutationObserver(() => {
      const text = document.querySelector('.cdk-live-announcer-element')?.textContent?.trim();
      if (text && seen.at(-1) !== text) {
        seen.push(text);
      }
    }).observe(document.body, { subtree: true, childList: true, characterData: true });
  });
}

const announcements = (page: Page) =>
  page.evaluate(() => (window as unknown as { paAnnouncements: string[] }).paAnnouncements);

/** Registers an account of this test and signs the page in with it, on S60 with a controlled clock. */
async function signedInOnSettings(page: Page, testInfo: TestInfo, startMinutes = 0): Promise<{ clock: SessionClock; address: string }> {
  const address = `j5-${testInfo.project.name}-${testInfo.workerIndex}-${Date.now()}@example.invalid`;
  await page.setViewportSize(WIDE);
  await registerAccount(page.request, address, PASSWORD);
  const clock = await SessionClock.install(page, startMinutes);
  await signInThroughApi(page, address, PASSWORD);
  return { clock, address };
}

async function openSettings(page: Page): Promise<void> {
  await page.goto('/einstellungen');
  await expect(page.getByRole('heading', { level: 1, name: 'Einstellungen' })).toBeVisible();
}

/** Chooses „Dunkel“ and waits until it is saved. */
async function chooseDark(page: Page): Promise<void> {
  await dark(page).check();
  await expect(announcement(page)).toHaveText('Einstellungen gespeichert.');
}

/** The account's stored appearance, read through the API in this context (and its clock). */
async function storedAppearance(page: Page): Promise<string> {
  const response = await page.request.get('/api/v1/account/preferences');
  expect(response.ok()).toBe(true);
  return ((await response.json()) as { appearance: string }).appearance;
}

async function signInInOverlay(page: Page, address: string, password: string): Promise<void> {
  const dialog = overlay(page);
  await expect(dialog.getByLabel('E-Mail-Adresse')).toBeFocused();
  await dialog.getByLabel('E-Mail-Adresse').fill(address);
  await dialog.getByLabel('Passwort', { exact: true }).fill(password);
  await dialog.getByLabel('Passwort', { exact: true }).press('Enter');
}

test.describe('J5 session (R-AUTH-06, R-AUTH-07)', () => {
  test('INV:A11Y-04 INV:A11Y-08 INV:SEC-07 the warning before the idle limit is announced; „Angemeldet bleiben“ keeps the user working', async ({ page }, testInfo) => {
    const { clock } = await signedInOnSettings(page, testInfo);
    await openSettings(page);

    await clock.move(25);

    const dialog = warning(page);
    await expect(dialog).toBeVisible();
    await expect(dialog).toContainText('Aus Sicherheitsgründen werden Sie in 5 Minuten abgemeldet.');
    await expect(dialog.getByRole('button', { name: 'Angemeldet bleiben' })).toBeFocused();
    await expectNoAxeViolations(page, testInfo, 'session warning before the idle limit');

    await dialog.getByRole('button', { name: 'Angemeldet bleiben' }).press('Enter');

    await expect(dialog).toHaveCount(0);
    await expect(announcement(page)).toHaveText('Ihre Sitzung wurde verlängert.');

    // 45 minutes after the sign-in, past the first idle limit: still signed in, the work goes on.
    await clock.move(20);
    await expect(warning(page)).toHaveCount(0);
    await chooseDark(page);
    await expect(accountMenuButton(page)).toBeVisible();
    expect(await storedAppearance(page)).toBe('dark');
  });

  test('INV:A11Y-04 INV:SEC-07 at the idle limit the login overlay replaces the warning; the page and its input stay', async ({ page }, testInfo) => {
    const { clock, address } = await signedInOnSettings(page, testInfo);
    await openSettings(page);
    await chooseDark(page);

    await clock.move(25);
    await expect(warning(page)).toBeVisible();
    await clock.move(5);

    await expect(warning(page)).toHaveCount(0);
    await expect(overlay(page)).toContainText('Ihre Eingaben auf dieser Seite bleiben erhalten.');
    await recordAnnouncements(page);
    await signInInOverlay(page, address, PASSWORD);

    await expect(overlay(page)).toHaveCount(0);
    await expect.poll(() => announcements(page)).toContain(RESTORED);
    await expect(page).toHaveURL(/\/einstellungen$/);
    await expect(dark(page)).toBeChecked();
    await expect(accountMenuButton(page)).toBeVisible();
  });

  test('INV:A11Y-04 INV:SEC-03 a request after the idle limit opens the login overlay and is sent again after the sign-in', async ({ page }, testInfo) => {
    const { clock, address } = await signedInOnSettings(page, testInfo);
    await openSettings(page);

    // The page's timers did not run (a laptop that slept): only the API's time passed the limit.
    await clock.moveApi(31);
    await dark(page).check();

    await expect(overlay(page)).toBeVisible();
    await signInInOverlay(page, address, PASSWORD);

    await expect(overlay(page)).toHaveCount(0);
    await expect(dark(page)).toBeChecked();
    await expect.poll(() => storedAppearance(page)).toBe('dark');
  });

  test('INV:A11Y-04 INV:A11Y-08 before the absolute limit the warning asks to save and sign in again, without „Angemeldet bleiben“', async ({ page }, testInfo) => {
    const address = `j5-${testInfo.project.name}-${testInfo.workerIndex}-${Date.now()}@example.invalid`;
    await page.setViewportSize(WIDE);
    await registerAccount(page.request, address, PASSWORD);
    // Signed in at the real time, then kept alive for 7 hours 55 minutes by a request every 25 minutes.
    const clock = await SessionClock.install(page);
    await signInThroughApi(page, address, PASSWORD);
    const token = (await page.context().cookies()).find((cookie) => cookie.name === 'XSRF-TOKEN')!.value;
    for (let step = 0; step < 19; step++) {
      await clock.moveApi(25);
      const response = await page.request.post('/api/v1/auth/session/extend', { headers: { 'X-XSRF-TOKEN': token } });
      expect(response.status(), `extension ${step + 1}`).toBe(204);
    }
    await page.clock.setSystemTime(Date.now() + 475 * 60_000);

    // The warning is due at once: it opens over S60 as the page loads and hides the page behind it.
    await page.goto('/einstellungen');

    const dialog = warning(page);
    await expect(dialog).toContainText(
      'Ihre Sitzung endet in 5 Minuten und kann nicht mehr verlängert werden. Speichern Sie Ihre Eingaben und melden Sie sich danach erneut an.',
    );
    await expect(dialog.getByRole('button', { name: 'Angemeldet bleiben' })).toHaveCount(0);
    await expect(dialog.getByRole('button', { name: 'Schließen' })).toBeFocused();
    await expectNoAxeViolations(page, testInfo, 'session warning before the absolute limit');

    await dialog.getByRole('button', { name: 'Schließen' }).press('Enter');
    await expect(dialog).toHaveCount(0);
  });

  test('INV:SEC-03 another account signing in through the overlay gets the start page, not the previous user\'s page', async ({ page }, testInfo) => {
    const { clock } = await signedInOnSettings(page, testInfo);
    await openSettings(page);

    await clock.move(30);
    await expect(overlay(page)).toBeVisible();
    await recordAnnouncements(page);
    await signInInOverlay(page, CONFIRMED_USER, TEST_USER_PASSWORD);

    await expect(overlay(page)).toHaveCount(0);
    await expect(page).toHaveURL(/\/$/);
    await expect(page.getByRole('heading', { level: 1 })).toBeFocused();
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${CONFIRMED_USER}`);
    expect(await announcements(page)).not.toContain(RESTORED);
    // The user chose the other account in this tab: no notice of another tab (O-S8-2, #487).
    await expect(otherAccountNotice(page)).toHaveCount(0);
  });

  // TD-63 (S7-12): the two tabs are two pages of one browser context, which share the session cookie.
  test('another account signing in in another tab ends the previous user\'s page when the probe shows it', async ({ page }, testInfo) => {
    const { clock, address } = await signedInOnSettings(page, testInfo);
    await openSettings(page);
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${address}`);

    // Minute 10: the other tab signs in; its session lasts until minute 40, so no warning follows below.
    await clock.move(10);
    const otherTab = await page.context().newPage();
    await otherTab.setViewportSize(WIDE);
    await signInThroughApi(otherTab, CONFIRMED_USER, TEST_USER_PASSWORD);
    await otherTab.goto('/');
    await expect(accountMenuButton(otherTab)).toHaveAccessibleName(`Konto, angemeldet als ${CONFIRMED_USER}`);
    await expect(page.getByRole('heading', { level: 1, name: 'Einstellungen' })).toBeVisible();

    // Minute 25: this tab's warning time; its probe shows the other account.
    await clock.move(15);

    await expect(page).toHaveURL(/\/$/);
    await expect(page.getByRole('heading', { level: 1 })).toBeFocused();
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${CONFIRMED_USER}`);
    await expect(otherAccountNotice(page)).toBeVisible();
    await expect(warning(page)).toHaveCount(0);
    await expect(overlay(page)).toHaveCount(0);
  });

  // #484 (S8-05, O-S8-2): a tab in use never reaches its warning time, so the probe above never
  // runs there; the session marker of its next answer tells it. Two pages of one browser context,
  // as above: two contexts never share a cookie. The other account is this test's own, because the
  // tab's request already runs as that account.
  test('INV:SEC-07 another account signing in in another tab ends the page of a tab in use with its next answer, and a notice says why', async ({ page }, testInfo) => {
    const other = `j5-other-${testInfo.project.name}-${testInfo.workerIndex}-${Date.now()}@example.invalid`;
    await registerAccount(page.request, other, PASSWORD);
    const { address } = await signedInOnSettings(page, testInfo);
    await openSettings(page);
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${address}`);

    const otherTab = await page.context().newPage();
    await otherTab.setViewportSize(WIDE);
    await signInThroughApi(otherTab, other, PASSWORD);
    await otherTab.goto('/');
    await expect(accountMenuButton(otherTab)).toHaveAccessibleName(`Konto, angemeldet als ${other}`);
    // Nothing told the first tab yet: it sent no request.
    await expect(page.getByRole('heading', { level: 1, name: 'Einstellungen' })).toBeVisible();
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${address}`);

    // The first tab goes on working: S61 reads the account, and the answer belongs to another session.
    const menu = await openAccountMenu(page);
    await menu.getByRole('menuitem', { name: 'Konto', exact: true }).click();

    await expect(page).toHaveURL(/\/$/);
    await expect(page.getByRole('heading', { level: 1 })).toBeFocused();
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${other}`);
    await expect(otherAccountNotice(page)).toBeVisible();
    await expect(otherAccountNotice(page).locator('[aria-live]')).toContainText(OTHER_ACCOUNT);
    await expect(warning(page)).toHaveCount(0);
    await expect(overlay(page)).toHaveCount(0);
  });

  // #543 (S9-06, O-S9-4): the first request of the tab after the other sign-in is a write. It names
  // the session the tab saw, so the server refuses it before it changes anything: the choice of the
  // previous user's page is not stored under the new account.
  test('INV:SEC-07 a save of the previous user\'s page is refused after another account signed in in another tab, and nothing is stored', async ({ page }, testInfo) => {
    const other = `j5-other-${testInfo.project.name}-${testInfo.workerIndex}-${Date.now()}@example.invalid`;
    await registerAccount(page.request, other, PASSWORD);
    const { address } = await signedInOnSettings(page, testInfo);
    await openSettings(page);
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${address}`);

    const otherTab = await page.context().newPage();
    await otherTab.setViewportSize(WIDE);
    await signInThroughApi(otherTab, other, PASSWORD);
    await otherTab.goto('/');
    await expect(accountMenuButton(otherTab)).toHaveAccessibleName(`Konto, angemeldet als ${other}`);

    // The first tab saves a setting: the request would run as the other account. A click, not
    // check(): the page ends with the answer, and check() then waits for the state of a radio that
    // is gone (WebKit, pull request #625).
    const refused = page.waitForResponse((response) => response.request().method() === 'PUT' && response.url().includes('/api/v1/account/preferences'));
    await dark(page).click();
    expect((await refused).status()).toBe(409);

    await expect(page).toHaveURL(/\/$/);
    await expect(page.getByRole('heading', { level: 1 })).toBeFocused();
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${other}`);
    await expect(otherAccountNotice(page)).toBeVisible();
    await expect(sessionChangedNotice(page)).toHaveCount(0);

    // The other account's settings are as they were.
    await openSettings(otherTab);
    await expect(dark(otherTab)).not.toBeChecked();
  });

  test('INV:SEC-07 a save is refused once after the same account signed in again in another tab; the page stays, a notice says so, and the second try is stored', async ({ page }, testInfo) => {
    const { address } = await signedInOnSettings(page, testInfo);
    await openSettings(page);

    const otherTab = await page.context().newPage();
    await otherTab.setViewportSize(WIDE);
    await signInThroughApi(otherTab, address, PASSWORD);
    await otherTab.goto('/');
    await expect(accountMenuButton(otherTab)).toHaveAccessibleName(`Konto, angemeldet als ${address}`);

    const refused = page.waitForResponse((response) => response.request().method() === 'PUT' && response.url().includes('/api/v1/account/preferences'));
    await dark(page).check();
    expect((await refused).status()).toBe(409);

    // The page and the account stay; the notice is visible until closed and announced by the snackbar.
    await expect(sessionChangedNotice(page)).toBeVisible();
    await expect(sessionChangedNotice(page).locator('[aria-live]')).toContainText(SESSION_CHANGED);
    await expect(page).toHaveURL(/\/einstellungen$/);
    await expect(accountMenuButton(page)).toHaveAccessibleName(`Konto, angemeldet als ${address}`);
    await expect(otherAccountNotice(page)).toHaveCount(0);

    // The tab holds the new session's marker now: the next choice is stored.
    await page.getByRole('radio', { name: 'Hell' }).check();
    await expect(announcement(page)).toHaveText('Einstellungen gespeichert.');
    await openSettings(otherTab);
    await expect(otherTab.getByRole('radio', { name: 'Hell' })).toBeChecked();
  });

  test('INV:SEC-03 „Schließen“ in the overlay leaves the user signed out on the same page', async ({ page }, testInfo) => {
    const { clock } = await signedInOnSettings(page, testInfo);
    await openSettings(page);

    await clock.move(30);
    // The first focus comes when the overlay has opened; pressing „Schließen“ before it lost the
    // focus to the e-mail field, and Enter sent the empty form (#379, S6-01).
    await expect(overlay(page).getByLabel('E-Mail-Adresse')).toBeFocused();
    await overlay(page).getByRole('button', { name: 'Schließen' }).press('Enter');

    await expect(overlay(page)).toHaveCount(0);
    await expect(page).toHaveURL(/\/einstellungen$/);
    await expect(page.getByRole('banner').getByRole('button', { name: 'Anmelden' })).toBeVisible();
    await expect(accountMenuButton(page)).toHaveCount(0);
  });
});
