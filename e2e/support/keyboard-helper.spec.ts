// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, test } from '@playwright/test';
import { arrowTo, isShownInsteadOf, tabTo, TARGET_TIMEOUT } from './keyboard';

/**
 * Self-test of the keyboard helpers on small pages built here (no request to the stack). The
 * journeys rely on them to fail with the control's name: three runs on `main` instead waited inside
 * `tabTo` until the test's 5 minutes were over, for the control of a layout the page did not have
 * (#584, S9-02).
 */

/** Far below the test's timeout, with room for a slow runner. */
const FAST = TARGET_TIMEOUT + 10_000;

test.describe('keyboard helpers (#584)', () => {
  test('tabTo fails within seconds and names the control that is not in the page', async ({ page }) => {
    await page.setContent('<main><button>Speichern</button></main>');
    const started = Date.now();

    const failure = await tabTo(page, page.getByRole('combobox', { name: 'Anwendungstyp' })).catch((error: unknown) => error as Error);

    expect(failure).toBeInstanceOf(Error);
    expect((failure as Error).message).toContain("tabTo: getByRole('combobox', { name: 'Anwendungstyp' }) was not in the page within 5 s");
    expect(Date.now() - started).toBeLessThan(FAST);
  });

  test('arrowTo fails within seconds and names the control that is not in the page', async ({ page }) => {
    await page.setContent('<main><button>Speichern</button></main>');
    const started = Date.now();

    const failure = await arrowTo(page, page.getByRole('menuitem', { name: 'Kriterienlisten' })).catch((error: unknown) => error as Error);

    expect(failure).toBeInstanceOf(Error);
    expect((failure as Error).message).toContain("arrowTo: getByRole('menuitem', { name: 'Kriterienlisten' }) was not in the page within 5 s");
    expect(Date.now() - started).toBeLessThan(FAST);
  });

  test('tabTo reaches a control in the tab order and names one that is outside it', async ({ page }) => {
    await page.setContent('<main><button>Eins</button><button>Zwei</button><button tabindex="-1">Drei</button></main>');

    await tabTo(page, page.getByRole('button', { name: 'Zwei' }));
    await expect(page.getByRole('button', { name: 'Zwei' })).toBeFocused();

    await expect(tabTo(page, page.getByRole('button', { name: 'Drei' }))).rejects.toThrow(
      "getByRole('button', { name: 'Drei' }) was not reached with 80 presses of Tab",
    );
  });

  test('tabTo fails within seconds when the control leaves the page while the keyboard moves', async ({ page }) => {
    await page.setContent(`<main><button id="eins">Eins</button><button id="ziel">Ziel</button></main>
      <script>document.querySelector('#eins').addEventListener('focus', () => document.querySelector('#ziel').remove());</script>`);
    const started = Date.now();

    const failure = await tabTo(page, page.getByRole('button', { name: 'Ziel' })).catch((error: unknown) => error as Error);

    expect(failure).toBeInstanceOf(Error);
    expect((failure as Error).message).toContain("tabTo: getByRole('button', { name: 'Ziel' }) did not answer within 5 s whether it has the focus");
    expect(Date.now() - started).toBeLessThan(FAST);
  });

  test('tabTo waits for a control that renders a moment later', async ({ page }) => {
    await page.setContent(`<main><button>Eins</button></main>
      <script>setTimeout(() => document.querySelector('main').insertAdjacentHTML('beforeend', '<button>Spät</button>'), 500);</script>`);

    await tabTo(page, page.getByRole('button', { name: 'Spät' }));

    await expect(page.getByRole('button', { name: 'Spät' })).toBeFocused();
  });

  test('isShownInsteadOf waits for the page before it answers which layout is shown', async ({ page }) => {
    // As S34b right after its tab opened: the list is not there yet, `count()` would say "no select"
    await page.setContent(`<main></main>
      <script>setTimeout(() => document.querySelector('main').innerHTML = '<select aria-label="Einschätzung"></select>', 500);</script>`);
    const select = page.getByRole('combobox', { name: 'Einschätzung' });
    const radio = page.getByRole('radio', { checked: true });
    expect(await select.count()).toBe(0);

    expect(await isShownInsteadOf(select, radio)).toBe(true);
    expect(await isShownInsteadOf(radio, select)).toBe(false);
  });
});
