// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { signInThroughApi } from '../support/session';
import { CONFIRMED_USER, E2E_ORGANIZATION, ORG_OWNER, TEST_USER_PASSWORD } from '../support/users';
import { ZOOM_400, expectReflow } from '../support/reflow';

/**
 * Reflow of the organisation pages (A11Y-09, A11Y-01, A11Y-08; the rule and the helpers in
 * `../support/reflow.ts`): S20 and S21 (with the error summary, the last-Owner notice and the
 * confirmation dialog) since S5-16b, S21's open invitations and invite form and the page of an
 * invitation link since S5-17b.
 */
test.describe('INV:A11Y-09 INV:A11Y-01 INV:A11Y-08 Reflow at 320 px / 400 % zoom', () => {
  test.beforeEach(async ({ page }) => {
    await page.setViewportSize(ZOOM_400);
  });

  test('S20 with the error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    await signInThroughApi(page, CONFIRMED_USER, TEST_USER_PASSWORD);
    await page.goto('/organisation');
    await expect(page.getByRole('heading', { level: 1, name: 'Organisation anlegen oder beitreten' })).toBeVisible();
    await expectReflow(page);

    await page.getByRole('main').getByRole('button', { name: 'Organisation anlegen' }).click();
    await expect(page.locator('pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S20 with the error summary at 320 px');
  });

  test('S21 as a list with the last-Owner notice and the confirmation dialog needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The seeded organisation is only read: the refusal changes nothing, the dialog is cancelled
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/organisation/${E2E_ORGANIZATION.id}/mitglieder`);
    const main = page.getByRole('main');
    await expect(main.getByRole('heading', { level: 1, name: `Mitglieder von ${E2E_ORGANIZATION.name}` })).toBeVisible();
    await expect(main.getByRole('listitem')).toHaveCount(3);
    await expectReflow(page);

    await main.getByRole('combobox', { name: `Rolle von ${ORG_OWNER}` }).click();
    await page.getByRole('option', { name: /^Bearbeiten/ }).click();
    await expect(main.getByRole('alert')).toContainText('Änderung nicht möglich');
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S21 with the last-Owner notice at 320 px');

    await main.getByRole('button', { name: 'Aus der Organisation entfernen' }).first().click();
    await expect(page.getByRole('dialog').getByRole('heading', { name: 'Mitglied entfernen?' })).toBeFocused();
    await expectReflow(page);
    await page.getByRole('dialog').getByRole('button', { name: 'Abbrechen' }).click();
  });

  test('S21 with open invitations and the invite form with its error summary needs no horizontal scrolling', async ({ page }, testInfo) => {
    // The open invitation is answered here and the form is only submitted empty: the seeded
    // organisation stays unchanged (owner decision S5-16 7a); the real flow is organization/invitations.spec.ts
    await page.route(`**/api/v1/organizations/${E2E_ORGANIZATION.id}/invitations`, (route) =>
      route.fulfill({
        status: 200,
        json: [{ id: 'reflow', email: 'eine-recht-lange-adresse-zum-umbrechen@example.test', role: 'editor', expiresAt: '2026-12-01T00:00:00Z' }],
      }),
    );
    await signInThroughApi(page, ORG_OWNER, TEST_USER_PASSWORD);
    await page.goto(`/organisation/${E2E_ORGANIZATION.id}/mitglieder`);
    const main = page.getByRole('main');
    await expect(main.getByRole('region', { name: 'Offene Einladungen' })).toBeVisible();
    await expectReflow(page);

    await main.getByRole('button', { name: 'Einladung senden' }).click();
    await expect(page.locator('pa-invite-form pa-error-summary pa-notice')).toBeFocused();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'S21 invite form with the error summary at 320 px');
  });

  test('the page of an invitation link, signed out and „nicht mehr gültig“, needs no horizontal scrolling', async ({ page }, testInfo) => {
    await page.route('**/api/v1/invitations/view', (route) =>
      route.fulfill({
        status: 200,
        json: {
          organizationName: 'Bezirksamt Hamburg-Mitte',
          role: 'editor',
          addressMatches: null,
          invitedEmail: null,
          alreadyMember: false,
          organizationId: null,
        },
      }),
    );
    await page.goto('/organisation/einladung?token=reflow');
    await expect(page.getByRole('heading', { level: 1, name: 'Einladung in eine Organisation' })).toBeVisible();
    await expect(page.getByRole('main').getByRole('button', { name: 'Konto erstellen' })).toBeVisible();
    await expectReflow(page);
    await expectNoAxeViolations(page, testInfo, 'invitation link signed out at 320 px');

    await page.unroute('**/api/v1/invitations/view');
    await page.goto('/organisation/einladung');
    await expect(page.getByRole('heading', { level: 1, name: 'Einladung nicht mehr gültig' })).toBeVisible();
    await expectReflow(page);
  });
});
