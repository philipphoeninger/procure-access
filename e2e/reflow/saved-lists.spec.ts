// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { signInThroughApi } from '../support/session';
import { E2E_ORGANIZATION, ORG_OWNER, TEST_USER_PASSWORD } from '../support/users';
import { ZOOM_400, expectReflow, toStep4 } from '../support/reflow';

/**
 * Reflow of the saved lists (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): the save dialog S12 with its error summary, the saved lists S14 and a saved
 * list since S5-20b; since S5-21b the saved list editable for its Owner (filter row and action bar) and
 * the delete dialog of S14; the share links S15 and the shared list S16; the open rating legend on a
 * saved list and S16 since S5-31.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
  });

  test('S12 with the error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    // Only submitted empty and cancelled: the seeded organisation stays unchanged (owner decision S5-16 7a)
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await toStep4(page);
    await page.getByRole('button', { name: 'Kriterienliste anzeigen' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Ihre Kriterienliste' })).toBeFocused();
    await page.getByRole('button', { name: 'Liste speichern' }).click();
    const dialog = page.getByRole('dialog', { name: 'Kriterienliste speichern' });
    await expect(dialog.getByRole('textbox', { name: 'Name der Liste' })).toBeFocused();
    await expectReflow(page);

    await dialog.getByRole('button', { name: 'Liste speichern' }).click();
    await expect(dialog.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S12 with the error summary at 320 px');
    await dialog.getByRole('button', { name: 'Abbrechen' }).click();
  });

  test('S14 with lists and its delete dialog needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The lists are answered here: the seeded organisation stays unchanged (owner decision S5-16 7a)
    await page.route(`**/api/v1/configurations?organizationId=${E2E_ORGANIZATION.id}`, (route) =>
      route.fulfill({
        status: 200,
        json: [
          {
            id: '0e2e0000-0000-4000-8000-0000000000a1',
            name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
            releaseVersion: 'T.1',
            createdAt: '2026-11-16T09:00:00Z',
            modifiedAt: '2026-11-16T09:00:00Z',
          },
          { id: '0e2e0000-0000-4000-8000-0000000000a2', name: 'Zeiterfassung', releaseVersion: 'T.1', createdAt: '2026-11-15T09:00:00Z', modifiedAt: '2026-11-15T09:00:00Z' },
        ],
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto('/kriterienlisten');
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: 'Gespeicherte Kriterienlisten' })).toBeVisible();
    await expect(main.getByRole('listitem')).toHaveCount(2);
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S14 with lists at 320 px');

    // Only opened and cancelled: nothing is deleted.
    await main.getByRole('button', { name: 'Liste löschen' }).first().click();
    const dialog = page.getByRole('dialog', { name: 'Kriterienliste löschen?' });
    await expect(dialog).toBeVisible();
    await expectReflow(page);
    await dialog.getByRole('button', { name: 'Abbrechen' }).click();
  });

  test('a saved list, editable for its Owner, with an open detail panel and the open rating legend needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The list is answered here; its criteria come from T.1 (the seeded organisation stays unchanged)
    const id = '0e2e0000-0000-4000-8000-0000000000a1';
    await page.route(`**/api/v1/configurations/${id}`, (route) =>
      route.fulfill({
        status: 200,
        headers: { ETag: '"1-1"' },
        json: {
          id,
          organizationId: E2E_ORGANIZATION.id,
          name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
          releaseVersion: 'T.1',
          createdAt: '2026-11-16T09:00:00Z',
          modifiedAt: '2026-11-16T09:00:00Z',
          procurementProjectId: null,
          selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base', 'audio'], testTypeIds: [] },
          criteria: [],
        },
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/kriterienlisten/${id}`);
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: /^Barrierefreie Beschaffung/ })).toBeVisible();
    await expect(main.getByRole('link', { name: 'Auswahl ändern' })).toBeVisible();
    await expectReflow(page);

    await main.getByRole('button', { name: 'Details anzeigen' }).first().click();
    await expect(main.getByRole('heading', { level: 3, name: 'Warum diese Priorität?' }).first()).toBeVisible();
    await expectReflow(page);

    await page.locator('pa-rating-legend button').click();
    await expect(page.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'saved list with an open detail panel and the open rating legend at 320 px');
  });

  test('S15 with a created link and two active links needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The list and its links are answered here, so the seeded organisation stays unchanged
    const id = '0e2e0000-0000-4000-8000-0000000000a2';
    await page.route(`**/api/v1/configurations/${id}`, (route) =>
      route.fulfill({
        status: 200,
        headers: { ETag: '"1-1"' },
        json: {
          id,
          organizationId: E2E_ORGANIZATION.id,
          name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
          releaseVersion: 'T.1',
          createdAt: '2026-11-16T09:00:00Z',
          modifiedAt: '2026-11-16T09:00:00Z',
          procurementProjectId: null,
          selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base'], testTypeIds: [] },
          criteria: [],
        },
      }),
    );
    const link = (n: string, expiresOn: string) => ({ id: `0e2e0000-0000-4000-8000-0000000000b${n}`, createdAt: '2026-11-02T10:00:00Z', expiresAt: `${expiresOn}T23:00:00Z`, expiresOn });
    await page.route(`**/api/v1/configurations/${id}/share-links`, (route) =>
      route.request().method() === 'POST'
        ? route.fulfill({ status: 201, json: { id: link('3', '2027-02-14').id, token: 'A'.repeat(43), expiresAt: '2027-02-14T23:00:00Z' } })
        : route.fulfill({
            status: 200,
            json: {
              expiry: { earliest: '2026-11-17', default: '2027-02-14', latest: '2027-11-16' },
              links: [link('1', '2026-12-01'), link('2', '2027-01-31')],
            },
          }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/kriterienlisten/${id}`);
    await page.getByRole('main').getByRole('button', { name: 'Freigabelink erstellen' }).click();
    const dialog = page.getByRole('dialog', { name: 'Freigabelink erstellen' });
    await expect(dialog.getByRole('button', { name: 'Link ungültig machen' })).toHaveCount(2);
    await expectReflow(page);

    await dialog.getByRole('button', { name: 'Link erstellen' }).click();
    await expect(dialog.getByRole('textbox', { name: 'Freigabelink' })).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S15 with a created link at 320 px');
    await dialog.getByRole('button', { name: 'Schließen' }).click();
  });

  test('S16, a shared list without an account, with the open rating legend, and its „Link nicht mehr gültig“ need no horizontal scrolling', async ({ page }, testInfo) => {
    // The shared list is answered here; its criteria come from T.1
    const token = 'B'.repeat(43);
    await page.route(`**/api/v1/shared/${token}`, (route) =>
      route.fulfill({
        status: 200,
        json: {
          name: 'Barrierefreie Beschaffung einer Fachanwendung für die Personalverwaltung der Stadtwerke',
          releaseVersion: 'T.1',
          expiresAt: '2027-02-14T23:00:00Z',
          selection: { useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base', 'audio'], testTypeIds: [] },
          criteria: [],
        },
      }),
    );
    await page.goto(`/geteilt/${token}`);
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: /^Geteilte Kriterienliste: Barrierefreie Beschaffung/ })).toBeVisible();
    await expectReflow(page);

    await main.getByRole('button', { name: 'Details anzeigen' }).first().click();
    await expect(main.getByRole('heading', { level: 3, name: 'Warum diese Priorität?' }).first()).toBeVisible();
    await expectReflow(page);

    await page.locator('pa-rating-legend button').click();
    await expect(page.locator('pa-rating-legend dl')).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S16 with the open rating legend at 320 px');

    await page.goto(`/geteilt/${'C'.repeat(43)}`);
    await expect(main.getByRole('heading', { level: 1, name: 'Link nicht mehr gültig' })).toBeVisible();
    await expectReflow(page);
  });
});
