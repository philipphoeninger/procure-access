// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, type Locator, type Page } from '@playwright/test';

/**
 * Takes the first option of the open, filtered list of a Material autocomplete by keyboard
 * (ArrowDown, Enter) and waits until the field shows it.
 *
 * Material clears the highlighted option one task after the option list changed
 * (`MatAutocompleteTrigger`: `options.changes` → `delay(0)` → `_resetActiveItem()`). An ArrowDown
 * right after the last keystroke can therefore be undone before Enter, and Enter then selects
 * nothing — the field keeps the typed text. Waiting for the filtered list does not close that gap,
 * so this helper presses ArrowDown only while no option is highlighted and repeats ArrowDown and
 * Enter until the field shows `name`. Keyboard only, as the journeys require (A11Y-02).
 *
 * A field that empties itself after a choice and shows it elsewhere (S55's use cases add a chip,
 * #580) passes `chosen`, the element that appears with the choice: the helper waits for it instead.
 */
export async function chooseFirstOption(page: Page, combobox: Locator, name: string, chosen?: Locator): Promise<void> {
  const first = page.getByRole('listbox').getByRole('option').first();
  await expect(first).toHaveAccessibleName(name);
  const done = async () => (chosen === undefined ? (await combobox.inputValue()) === name : await chosen.isVisible());
  await expect(async () => {
    if (!(await done())) {
      if ((await combobox.getAttribute('aria-activedescendant')) === null) {
        await page.keyboard.press('ArrowDown');
      }
      const firstId = await first.getAttribute('id');
      expect(firstId).not.toBeNull();
      await expect(combobox).toHaveAttribute('aria-activedescendant', firstId ?? '', { timeout: 1_000 });
      await page.keyboard.press('Enter');
    }
    if (chosen === undefined) await expect(combobox).toHaveValue(name, { timeout: 1_000 });
    else await expect(chosen).toBeVisible({ timeout: 1_000 });
  }).toPass({ timeout: 10_000 });
}
