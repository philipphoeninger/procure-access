// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test, type Page } from '@playwright/test';
import { expectNoAxeViolations } from '../support/axe';
import { OFFICE_PRODUCT, OFFICE_VENDOR_ENTRY } from '../support/directory';
import { arrowToOption, settled, tabTo } from '../support/keyboard';

/**
 * S42 „Eintrag – Detail“ (S7-29; R-ENT-09) on the seeded test directory of the E2E stack (S7-24),
 * opened from a card of S41, keyboard only, with axe in both appearances (A11Y-01, A11Y-08).
 * Anonymous: the comparison with a list of the user's organisation is a component test, because
 * the seeded organisation must not be changed by a spec. The directory is only read here.
 */
const WIDE = { width: 1280, height: 900 };

const main = (page: Page) => page.getByRole('main');

/** S41 of „Beispiel Office“ of „Beispiel GmbH“ with the card of its Kanal-1 entry open. */
async function openVendorCard(page: Page) {
  await page.setViewportSize(WIDE);
  await page.goto(`/produkte?q=${encodeURIComponent(OFFICE_PRODUCT.name)}`);
  await main(page)
    .getByRole('listitem')
    .filter({ hasText: OFFICE_PRODUCT.vendor })
    .getByRole('link', { name: OFFICE_PRODUCT.name, exact: true })
    .first()
    .click();
  await expect(page.getByRole('heading', { level: 1, name: OFFICE_PRODUCT.name })).toBeVisible();
  const vendor = main(page).getByRole('region', { name: 'Angaben der Anbieterseite' });
  await vendor.getByRole('button', { name: 'Details anzeigen' }).click();
  const card = vendor.getByRole('article');
  await expect(card).toBeVisible();
  return card;
}

const title = new RegExp(`^Eintrag von .+ zu ${OFFICE_PRODUCT.name}$`);

/** Material fades text in once per field after it starts; axe must see the settled colours (#339). */
async function fieldsSettled(page: Page): Promise<void> {
  const fields = main(page).locator('mat-form-field:visible');
  await expect(main(page).locator('mat-form-field.mat-form-field-animations-enabled:visible')).toHaveCount(await fields.count());
  await settled(main(page));
}

test.describe('S42 Eintrag – Detail', () => {
  test('INV:A11Y-01 INV:A11Y-08 „Eintrag ansehen“ opens the entry with its card, the table per criterion, the filter and the earlier version', async ({ page }, testInfo) => {
    const card = await openVendorCard(page);

    const view = card.getByRole('link', { name: 'Eintrag ansehen' });
    await tabTo(page, view);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/eintraege\/[0-9a-f-]{36}$/);
    const heading = page.getByRole('heading', { level: 1, name: title });
    await expect(heading).toBeFocused();
    await expect(page).toHaveTitle(/^Eintrag von .+ – Beispiel Office – Produktverzeichnis – ProcureAccess$/);

    const path = page.getByRole('navigation', { name: 'Sie sind hier' });
    await expect(path.getByRole('link', { name: 'Produkte' })).toBeVisible();
    await expect(path.getByRole('link', { name: OFFICE_PRODUCT.name })).toBeVisible();
    await expect(main(page).getByRole('article').getByRole('heading', { level: 2, name: 'Angaben der Anbieterseite' })).toBeVisible();
    await expect(main(page).getByRole('article').getByRole('link')).toHaveCount(0);

    const section = main(page).getByRole('region', { name: 'Einschätzung je Kriterium' });
    const table = section.getByRole('table', { name: 'Einschätzung je Kriterium' });
    await expect(table.getByRole('columnheader')).toHaveText(['Kriterium', 'Einschätzung', 'Begründung']);
    const rows = await table.getByRole('row').count();
    expect(rows).toBeGreaterThan(1);

    const filter = section.getByRole('combobox', { name: 'Anzeigen' });
    await filter.focus();
    await page.keyboard.press('Enter');
    await expect(page.getByRole('listbox').getByRole('option')).toHaveText([
      'Alle Einschätzungen',
      'Erfüllt',
      'Leichte Einschränkung',
      'Einschränkung',
      'Barriere',
      'Blockade',
      'Nicht anwendbar',
      'Nicht eingeschätzt',
    ]);
    await arrowToOption(page, 'Alle Einschätzungen');
    await page.keyboard.press('Enter');
    await expect(filter).toBeFocused();
    await expect(table.getByRole('row')).toHaveCount(rows);

    const earlier = main(page).getByRole('link', { name: `Frühere Fassung vom ${OFFICE_VENDOR_ENTRY.earlier} ansehen` });
    await tabTo(page, earlier);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\?fassung=1$/);
    const notice = main(page).getByRole('note').filter({ hasText: 'Sie sehen eine frühere Fassung' });
    await expect(notice).toContainText(
      `Sie sehen eine frühere Fassung vom ${OFFICE_VENDOR_ENTRY.earlier}. Die aktuelle Fassung ist vom ${OFFICE_VENDOR_ENTRY.current}.`,
    );
    await expect(heading).toBeFocused();

    await fieldsSettled(page);
    await expectNoAxeViolations(page, testInfo, 'S42 of an earlier version');

    await notice.getByRole('link', { name: 'Aktuelle Fassung ansehen' }).click();
    await expect(page).toHaveURL(/\/eintraege\/[0-9a-f-]{36}$/);
    await expect(main(page).getByRole('note').filter({ hasText: 'Sie sehen eine frühere Fassung' })).toHaveCount(0);
  });

  test('K1’s „Einschätzung je Kriterium anzeigen“ leads to the table and focuses its heading', async ({ page }) => {
    const card = await openVendorCard(page);

    await card.getByRole('link', { name: 'Einschätzung je Kriterium anzeigen' }).click();

    await expect(page).toHaveURL(/\/eintraege\/[0-9a-f-]{36}#einschaetzung-je-kriterium$/);
    await expect(main(page).getByRole('heading', { level: 2, name: 'Einschätzung je Kriterium' })).toBeFocused();
  });

  test('an entry address without a detail, or a version that is not a number, shows „Seite nicht gefunden“', async ({ page }) => {
    await page.goto('/eintraege/00000000-0000-0000-0000-000000000000');
    await expect(page.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeVisible();

    await page.goto('/eintraege/00000000-0000-0000-0000-000000000000?fassung=abc');
    await expect(page.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeVisible();
  });
});
