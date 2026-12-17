// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, type Locator, type Page } from '@playwright/test';

/**
 * The keyboard and waiting helpers the specs share (TD-99, S7-01): one copy instead of one per spec.
 * Each fails with the target's name when the keyboard does not reach it, so a control that leaves
 * the tab order fails the test instead of a later click.
 */

/** Tab presses before {@link tabTo} gives up: S11 with its cards and S34b with the legend have many stops. */
const MAX_TABS = 80;

/**
 * The longest wait for a requested download (`page.waitForEvent('download', { timeout })`). An
 * export answers in about a second; without a bound, a download that never starts (Enter on the
 * wrong element) held J1 for its whole 5 minutes (#380, S6-01).
 */
export const DOWNLOAD_TIMEOUT = 30_000;

/**
 * How long {@link tabTo} and {@link arrowTo} wait for their target to be in the page: the time an
 * expectation gets (Playwright's default). `locator.evaluate` alone waits for a missing element
 * until the test's timeout (5 minutes in a journey) and then names no control (#584, S9-02).
 */
export const TARGET_TIMEOUT = 5_000;

/**
 * Waits until the target is in the page; fails after {@link TARGET_TIMEOUT} with the target's name
 * when it is not: it never rendered, or the caller looks for the control of another layout.
 */
async function inPage(target: Locator, helper: string): Promise<void> {
  try {
    await target.waitFor({ state: 'attached', timeout: TARGET_TIMEOUT });
  } catch (error) {
    throw new Error(
      `${helper}: ${target.toString()} was not in the page within ${TARGET_TIMEOUT / 1000} s, so the keyboard cannot reach it. ` +
        'Is it rendered at this viewport, and had the page rendered when the test chose the layout?',
      { cause: error },
    );
  }
}

/**
 * Whether the target has the focus. Bounded too: a target that leaves the page while the keyboard
 * moves (a re-render) would otherwise be waited for until the test's timeout.
 */
async function hasFocus(target: Locator, helper: string): Promise<boolean> {
  try {
    return await target.evaluate((element) => element === document.activeElement, undefined, { timeout: TARGET_TIMEOUT });
  } catch (error) {
    throw new Error(
      `${helper}: ${target.toString()} did not answer within ${TARGET_TIMEOUT / 1000} s whether it has the focus: ` +
        'it left the page while the keyboard moved, or the page did not respond.',
      { cause: error },
    );
  }
}

/**
 * Presses Tab (or Shift+Tab) until the target has the focus, as a keyboard user moves through the
 * page. Fails when the target is not reached, i.e. when it is not in the tab order from the focus
 * on, and within seconds when it is not in the page at all.
 */
export async function tabTo(page: Page, target: Locator, key: 'Tab' | 'Shift+Tab' = 'Tab'): Promise<void> {
  await inPage(target, 'tabTo');
  for (let presses = 0; presses <= MAX_TABS; presses++) {
    if (await hasFocus(target, 'tabTo')) {
      return;
    }
    await page.keyboard.press(key);
  }
  throw new Error(`${target.toString()} was not reached with ${MAX_TABS} presses of ${key}`);
}

/** Presses a key until the target has the focus, as in a menu or listbox; fails after `max` presses. */
export async function arrowTo(page: Page, target: Locator, key = 'ArrowDown', max = 10): Promise<void> {
  await inPage(target, 'arrowTo');
  for (let presses = 0; presses <= max; presses++) {
    if (await hasFocus(target, 'arrowTo')) {
      return;
    }
    await page.keyboard.press(key);
  }
  throw new Error(`${target.toString()} was not reached with ${max} presses of ${key}`);
}

/**
 * Whether the page shows `control` and not `alternative`, where the layout decides which of the
 * two exists (the menu „Konto“ or the compact header's „Menü“, K6's select or its radio group).
 * `isVisible()` and `count()` do not wait: asked before the page has rendered, they answer "not
 * there", the caller goes on with the control of the other layout and waits for it until the
 * test's timeout — the three hung runs of #584. So wait until one of the two is shown, then ask.
 */
export async function isShownInsteadOf(control: Locator, alternative: Locator): Promise<boolean> {
  await expect(control.or(alternative).first()).toBeVisible();
  return control.isVisible();
}

/** The option of the open list of a `mat-select` that the arrow keys have reached. */
export const activeOption = (page: Page) => page.locator('mat-option.mat-mdc-option-active');

/**
 * Presses ArrowDown in the open list of a `mat-select` until the option with the text is active.
 * The select marks its first (or selected) option active when the list opens, but the class is
 * rendered a moment later; a press before that skipped the first option, and the list does not
 * wrap, so the target was never reached. Hence wait for the active option before the first
 * check and for each press to move it before the next one.
 */
export async function arrowToOption(page: Page, text: string): Promise<void> {
  await expect(activeOption(page)).toHaveCount(1);
  for (let presses = 0; presses <= 10; presses++) {
    const current = ((await activeOption(page).textContent()) ?? '').trim();
    if (current.startsWith(text)) {
      return;
    }
    await page.keyboard.press('ArrowDown');
    await expect(activeOption(page), `ArrowDown did not move past „${current}“ towards „${text}“`).not.toHaveText(current);
  }
  throw new Error(`The option „${text}“ was not reached with the arrow keys`);
}

/**
 * Waits until the animations and transitions of an element and its subtree are over (e.g. the
 * clicked control's state layer), so axe sees the settled colours. A transition that is cancelled
 * (the focus moved on) rejects `finished`: it is over too.
 */
export async function settled(locator: Locator): Promise<void> {
  await locator.evaluate((element) =>
    Promise.all(element.getAnimations({ subtree: true }).map((a) => a.finished.catch(() => undefined))),
  );
}
