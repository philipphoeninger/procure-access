// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { signInThroughApi } from '../support/session';
import { ORG_OWNER, TEST_USER_PASSWORD } from '../support/users';
import { ZOOM_400, expectReflow, routeCandidate } from '../support/reflow';

/**
 * Reflow of the publication from a project (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): S35 (blocked, steps 1, 2 and 4) since S8-14; S34 with its entry, the
 * withdrawal S36 with its error notice and S35 updating (step 3) since S8-15.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
  });

  test('S35 blocked, and its steps 1, 2 and 4 with the error summary, need no horizontal scrolling', async ({ page }, testInfo) => {
    // Nothing is published: step 4 is only sent without the confirmation, which the client refuses
    const { projectId, candidateId } = await routeCandidate(page);
    await page.route(/\/api\/v1\/directory\/products\/identity-matches/, (route) =>
      route.fulfill({
        status: 200,
        json: {
          matches: [
            {
              id: '0e2e0000-0000-4000-8000-0000000000e1',
              name: 'Bewerbermanagementsystem mit Stellenausschreibung und Terminplanung',
              vendor: 'Beispiel Software Gesellschaft mit beschränkter Haftung',
              websiteUrl: 'https://www.beispiel-software.de/produkte/bewerbermanagement/barrierefreiheit',
            },
            { id: '0e2e0000-0000-4000-8000-0000000000e2', name: 'Bewerbermanagement Cloud', vendor: null, websiteUrl: null },
          ],
        },
      }),
    );
    await page.route('**/api/v1/contributor-profiles', (route) =>
      route.fulfill({
        status: 200,
        json: [
          {
            id: '0e2e0000-0000-4000-8000-0000000000e3',
            displayName: 'Beschaffungsstelle der Stadtwerke für Personalverwaltung',
            kind: 'institution',
            createdAt: '2026-12-01T09:00:00Z',
          },
        ],
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');
    const publishPath = `/projekte/${projectId}/produkte/${candidateId}/veroeffentlichen`;

    // Blocked while the test status is „Nicht bekannt“ (R-PUB-02, Figma `2023:633`)
    await page.goto(publishPath);
    await expect(main.getByRole('heading', { level: 1, name: 'Eintrag veröffentlichen' })).toBeVisible();
    await expect(main.getByRole('link', { name: 'Zum Prüfnachweis' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S35 blocked at 320 px');

    // The stepper once the test status is „Ja“; the later route answers first
    await routeCandidate(page, { testStatus: 'tested', publication: null });
    await page.goto(publishPath);
    await expect(main.getByText('Schritt 1 von 4: Produkt zuordnen')).toBeVisible();
    await expect(main.getByRole('radio')).toHaveCount(3);
    await expectReflow(page);

    await main.getByRole('radio', { name: /^Bewerbermanagement Cloud/ }).check();
    await main.getByRole('button', { name: 'Weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Inhalt prüfen' })).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S35 step 2 at 320 px');

    await main.getByRole('button', { name: 'Weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Unter welchem Namen?' })).toBeFocused();
    await main.getByRole('radio', { name: /^Beschaffungsstelle der Stadtwerke/ }).check();
    await expectReflow(page);
    await main.getByRole('button', { name: 'Weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Bestätigen' })).toBeFocused();

    await main.getByRole('button', { name: 'Eintrag veröffentlichen' }).click();
    await expect(main.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S35 step 4 with the error summary at 320 px');
  });

  test('S34 with its entry, S36 with its error notice, the removal with its note and S35 updating need no horizontal scrolling', async ({ page }, testInfo) => {
    // Nothing is published or withdrawn: the candidate's entry and the refused withdrawal are routed answers
    const profileName = 'Beschaffungsstelle der Stadtwerke für Personalverwaltung';
    const { projectId, candidateId } = await routeCandidate(page, {
      testStatus: 'tested',
      publication: {
        softwareProductId: '0e2e0000-0000-4000-8000-0000000000e1',
        entryId: '0e2e0000-0000-4000-8000-0000000000e4',
        firstPublishedAt: '2026-12-01T09:00:00Z',
        publishedAt: '2026-12-02T09:00:00Z',
        versionNumber: 2,
        profileDisplayName: profileName,
        ownProfile: true,
        contributorProfileId: '0e2e0000-0000-4000-8000-0000000000e3',
        changedSince: true,
      },
    });
    await page.route('**/api/v1/directory/entries/*', (route) =>
      route.request().method() === 'DELETE'
        ? route.fulfill({
            status: 409,
            contentType: 'application/problem+json',
            json: { type: 'https://procureaccess.de/problems/conflict', title: 'Conflict', status: 409, editorDisplayName: null },
          })
        : route.continue(),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    const main = page.getByRole('main');

    // S34 Überblick with the card „Veröffentlichung“ (R-CAN-04, R-PUB-07, R-PUB-09)
    await page.goto(`/projekte/${projectId}/produkte/${candidateId}`);
    await expect(main.getByText(`Veröffentlicht unter dem Beitragsprofil „${profileName}“.`)).toBeVisible();
    await expect(main.getByText(/^Sie haben seit der Veröffentlichung Änderungen vorgenommen\./)).toBeVisible();
    await expect(main.getByRole('link', { name: 'Eintrag aktualisieren' })).toBeVisible();
    // The tabs of S34 scroll inside their bar at 320 px, never the page (TESTING V356)
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S34 with its entry at 320 px');

    // S36: the routed 409 keeps the dialog open with its error notice (R-PUB-08)
    await main.getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    const dialog = page.getByRole('dialog', { name: 'Veröffentlichung zurückziehen?' });
    await expect(dialog.getByRole('heading', { level: 2 })).toBeFocused();
    await dialog.getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    await expect(dialog.getByText('Veröffentlichung nicht zurückgezogen')).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S36 with its error notice at 320 px');
    await dialog.getByRole('button', { name: 'Eintrag behalten' }).click();
    await expect(dialog).toBeHidden();

    // The removal's confirmation with the note that the entry stays (WSP-04); „Abbrechen“ removes nothing
    await main.getByRole('button', { name: 'Produkt aus dem Projekt entfernen' }).click();
    const removal = page.getByRole('dialog', { name: 'Produkt entfernen?' });
    await expect(removal.getByRole('heading', { level: 2 })).toBeFocused();
    await expect(removal.getByText(`Zurückziehen kann ihn danach nur, wer das Beitragsprofil „${profileName}“ nutzt.`, { exact: false })).toBeVisible();
    await expectReflow(page, { scrollingTabBars: true });
    await expectNoAxeViolations(page, testInfo, 'S34 removal with the note on the entry at 320 px');
    await removal.getByRole('button', { name: 'Abbrechen' }).click();
    await expect(removal).toBeHidden();

    // S35 updating: step 1 skipped, step 3 names the fixed profile (R-PUB-05, PUB-15)
    await page.goto(`/projekte/${projectId}/produkte/${candidateId}/veroeffentlichen`);
    await expect(main.getByRole('heading', { level: 1, name: 'Eintrag aktualisieren' })).toBeVisible();
    await expect(main.getByText('Schritt 2 von 4: Inhalt prüfen')).toBeVisible();
    await main.getByRole('button', { name: 'Weiter' }).click();
    await expect(main.getByRole('heading', { level: 2, name: 'Unter welchem Namen?' })).toBeFocused();
    await expect(main.getByText(`Der Eintrag wird weiter unter dem Beitragsprofil „${profileName}“ veröffentlicht.`, { exact: false })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S35 step 3 updating at 320 px');
  });
});
