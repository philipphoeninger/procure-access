// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { expect, test, type Locator, type Page, type Route } from '@playwright/test';
import { expectNoAxeViolations, type Appearance } from '../support/axe';
import { recordThirdPartyRequests } from '../support/third-party-requests';

/**
 * Theme foundation (S3-09): light and dark appearance from the system setting (R-SET-02,
 * SPEC §7.5), strong focus indicators on Material components (Handoff §1.1, §1.6, #184), the
 * self-hosted Roboto font (Handoff §1.3) and reduced motion (Handoff §1.7). The axe run in the
 * dark appearance is A11Y-08 (S3-10). The colours are the Figma values of Handoff §1.2, light
 * since S4-29 and dark since S7-19 (O-S7-13), and their pairs meet the contrast rules of
 * SPEC §7.5 in both appearances. Until the high-contrast design H2, more contrast shows the same
 * reviewed colours (owner decision O-S7-9, TD-69), and content links take the primary colour
 * (TD-67; both S7-16).
 */
const COMPACT = { width: 360, height: 780 };
const API = '**/api/**';

const htmlState = (page: Page) =>
  page.evaluate(() => ({
    classes: [...document.documentElement.classList].filter((name) => name.startsWith('theme-')),
    colorScheme: getComputedStyle(document.documentElement).colorScheme,
  }));

const pageBackground = (page: Page) =>
  page.locator('mat-sidenav-container').evaluate((element) => getComputedStyle(element).backgroundColor);

/**
 * Role → hex value in each appearance, from the columns Light and Dark of every row of the colour
 * table in Handoff §1.2 (the highest version).
 */
function handoffColours(): Record<Appearance, Record<string, string>> {
  const docs = join(__dirname, '..', '..', 'docs');
  const version = (name: string) => Number(/_v(\d+)\.md$/.exec(name)?.[1] ?? -1);
  const [handoff] = readdirSync(docs)
    .filter((name) => /^design_handoff_procureaccess_v\d+\.md$/.test(name))
    .sort((a, b) => version(b) - version(a));
  const text = readFileSync(join(docs, handoff), 'utf8');
  const section = text.slice(text.indexOf('### 1.2 '), text.indexOf('### 1.3 '));
  const colours: Record<Appearance, Record<string, string>> = { light: {}, dark: {} };
  const row = /^\| Schemes\/[^|]+\| `(--mat-sys-[a-z-]+)` \| `(#[0-9A-Fa-f]{6})`[^|]*\| `(#[0-9A-Fa-f]{6})`/gm;
  for (const [, role, light, dark] of section.matchAll(row)) {
    colours.light[role] = light.toLowerCase();
    colours.dark[role] = dark.toLowerCase();
  }
  return colours;
}

type ContrastPair = readonly [foreground: string, background: string, minimum: number];
const on = (foreground: string, backgrounds: readonly string[], minimum: number): ContrastPair[] =>
  backgrounds.map((background) => [foreground, background, minimum]);
const SURFACES = ['surface', 'surface-container-lowest', 'surface-container-low', 'surface-container', 'surface-container-high', 'surface-container-highest'];

/**
 * The colour pairs the screens use (Handoff §1.2 „Used for“ and the components' styles) with the
 * minimum contrast of SPEC §7.5: 4.5 : 1 for text, 3 : 1 for the focus ring (`secondary`), field
 * borders (`outline`), and the icons and accent bars of `pa-notice` (WCAG 1.4.11). `outline-variant`
 * is decorative only and has no minimum. A pair a new component uses joins the list.
 */
const CONTRAST_PAIRS: readonly ContrastPair[] = [
  ...on('on-surface', ['background', ...SURFACES, 'secondary-container'], 4.5),
  ...on('on-surface-variant', SURFACES, 4.5),
  ...on('primary', ['surface', 'surface-container-lowest', 'surface-container', 'surface-container-high'], 4.5),
  ...on('on-primary', ['primary'], 4.5),
  ...on('on-primary-container', ['primary-container'], 4.5),
  ...on('on-secondary-container', ['secondary-container'], 4.5),
  ...on('error', ['surface', 'surface-container-lowest'], 4.5),
  ...on('on-error-container', ['error-container'], 4.5),
  ...on('secondary', ['surface', 'surface-container-lowest', 'surface-container', 'surface-container-high'], 3),
  ...on('outline', ['surface', 'surface-container-lowest', 'surface-container-high'], 3),
  ...on('primary', ['secondary-container'], 3),
  ...on('error', ['error-container'], 3),
];

/** The WCAG 2.1 contrast ratio of two `#rrggbb` colours (NaN for anything else). */
function contrast(first: string, second: string): number {
  const luminance = (hex: string) => {
    if (!/^#[0-9a-f]{6}$/.test(hex)) return Number.NaN;
    const [r, g, b] = [1, 3, 5]
      .map((start) => parseInt(hex.slice(start, start + 2), 16) / 255)
      .map((channel) => (channel <= 0.04045 ? channel / 12.92 : ((channel + 0.055) / 1.055) ** 2.4));
    return 0.2126 * r + 0.7152 * g + 0.0722 * b;
  };
  const [lighter, darker] = [luminance(first), luminance(second)].sort((a, b) => b - a);
  return (lighter + 0.05) / (darker + 0.05);
}

/** The colour each role resolves to on the page, as #rrggbb; anything not opaque stays as the browser wrote it. */
const resolvedColours = (page: Page, roles: string[]) =>
  page.evaluate((names) => {
    const probe = document.createElement('div');
    document.body.append(probe);
    const hex = (rgb: string) => {
      const channels = /^rgb\((\d+), (\d+), (\d+)\)$/.exec(rgb);
      return channels ? '#' + channels.slice(1).map((n) => Number(n).toString(16).padStart(2, '0')).join('') : rgb;
    };
    const result = Object.fromEntries(
      names.map((name) => {
        probe.style.backgroundColor = `var(${name})`;
        return [name, hex(getComputedStyle(probe).backgroundColor)];
      }),
    );
    probe.remove();
    return result;
  }, roles);

/** The text colour of an element as #rrggbb. */
const textColour = (element: Locator) =>
  element.evaluate((node) => {
    const channels = /^rgb\((\d+), (\d+), (\d+)\)$/.exec(getComputedStyle(node).color);
    return channels ? '#' + channels.slice(1).map((n) => Number(n).toString(16).padStart(2, '0')).join('') : getComputedStyle(node).color;
  });

const moreContrastClass = (page: Page) => page.evaluate(() => document.documentElement.classList.contains('contrast-more'));

test.describe('Appearance', () => {
  test('follows the system appearance and its changes without a reload', async ({ page, baseURL }) => {
    const thirdParty = recordThirdPartyRequests(page, new URL(baseURL!).origin);
    await page.emulateMedia({ colorScheme: 'dark' });
    await page.goto('/');
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();

    await expect.poll(() => htmlState(page)).toEqual({ classes: ['theme-dark'], colorScheme: 'dark' });
    const dark = await pageBackground(page);

    await page.emulateMedia({ colorScheme: 'light' });

    await expect.poll(() => htmlState(page)).toEqual({ classes: ['theme-light'], colorScheme: 'light' });
    await expect.poll(() => pageBackground(page)).not.toBe(dark);
    expect(thirdParty).toEqual([]);
  });

  test('uses the Figma values of Handoff §1.2 in both appearances', async ({ page }) => {
    const figma = handoffColours();
    expect(Object.keys(figma.light)).toHaveLength(22);
    expect(Object.keys(figma.dark)).toEqual(Object.keys(figma.light));

    await page.goto('/');
    for (const appearance of ['light', 'dark'] as const) {
      await page.emulateMedia({ colorScheme: appearance });
      await expect.poll(() => htmlState(page)).toEqual({ classes: [`theme-${appearance}`], colorScheme: appearance });

      expect(await resolvedColours(page, Object.keys(figma[appearance])), appearance).toEqual(figma[appearance]);
    }
  });

  // Reports every failing pair with its measured ratio; a value is never adjusted to pass (S7-19).
  test('INV:A11Y-08 the colour pairs of Handoff §1.2 meet the contrast rules of SPEC §7.5 in both appearances', async ({ page }) => {
    const roles = [...new Set(CONTRAST_PAIRS.flatMap(([foreground, background]) => [foreground, background]))].map((role) => `--mat-sys-${role}`);

    await page.goto('/');
    const failures: string[] = [];
    for (const appearance of ['light', 'dark'] as const) {
      await page.emulateMedia({ colorScheme: appearance });
      await expect.poll(() => htmlState(page)).toEqual({ classes: [`theme-${appearance}`], colorScheme: appearance });
      const colours = await resolvedColours(page, roles);
      for (const [foreground, background, minimum] of CONTRAST_PAIRS) {
        const fg = colours[`--mat-sys-${foreground}`];
        const bg = colours[`--mat-sys-${background}`];
        const ratio = contrast(fg, bg);
        if (!(ratio >= minimum)) {
          failures.push(`${appearance}: ${foreground} ${fg} on ${background} ${bg} is ${ratio.toFixed(2)} : 1, needs ${minimum} : 1`);
        }
      }
    }
    expect(failures).toEqual([]);
  });

  test('shows the 3 px focus ring on a Material button reached with the keyboard', async ({ page }) => {
    await page.setViewportSize(COMPACT);
    await page.goto('/');

    const menu = page.getByRole('button', { name: 'Menü', exact: true });
    await menu.focus();
    await page.keyboard.press('Shift+Tab');
    await page.keyboard.press('Tab');
    await expect(menu).toBeFocused();

    // Material draws the ring on a child span.mat-focus-indicator; the global outline of plain
    // elements (main.scss) must not add a second one.
    const ring = await menu.evaluate((element) => {
      const indicator = getComputedStyle(element.querySelector('.mat-focus-indicator')!, '::before');
      return {
        display: indicator.display,
        width: indicator.borderTopWidth,
        style: indicator.borderTopStyle,
        outline: getComputedStyle(element).outlineStyle,
      };
    });
    expect(ring).toEqual({ display: 'block', width: '3px', style: 'solid', outline: 'none' });
  });

  test('sets the text in the self-hosted Roboto', async ({ page }) => {
    await page.goto('/');
    const heading = page.getByRole('heading', { level: 1 });
    await expect(heading).toBeVisible();

    expect(await heading.evaluate((element) => getComputedStyle(element).fontFamily)).toMatch(/^"?Roboto"?,/);
    await expect
      .poll(() =>
        page.evaluate(async () => {
          await document.fonts.ready;
          return [...document.fonts].some((face) => face.family.replace(/"/g, '') === 'Roboto' && face.status === 'loaded');
        }),
      )
      .toBe(true);
  });

  // #468 (owner decision O-S8-1, Handoff §1.7): under reduced motion every element has a
  // transition of every property, and an inherited colour used to change one DOM level per frame
  // after a switch; the card text kept its light colour on the dark background for many frames.
  test('INV:A11Y-06 under reduced motion an appearance switch starts no colour transition and changes no colour after its first frame', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'light', reducedMotion: 'reduce' });
    await page.goto('/');
    const cardText = page.getByText('Sehen Sie, ob ein Produkt bereits auf Barrierefreiheit geprüft wurde');
    await expect(cardText).toBeVisible();
    await expect.poll(() => htmlState(page)).toEqual({ classes: ['theme-light'], colorScheme: 'light' });
    await expect.poll(() => page.evaluate(() => document.documentElement.classList.contains('motion-reduced'))).toBe(true);
    const light = await textColour(cardText);

    // From now on: every colour transition that starts, and the card text's colour in each of the
    // first frames that show the dark class.
    await cardText.evaluate((element) => {
      const record = { transitions: [] as string[], frames: [] as string[] };
      (window as unknown as { paSwitch: typeof record }).paSwitch = record;
      document.addEventListener(
        'transitionrun',
        (event) => {
          if (event.propertyName !== 'color') return;
          // The element, the colours the transition runs between and the dark frames sampled so far.
          const target = event.target as Element;
          const transition = target
            .getAnimations()
            .find((animation) => (animation as CSSTransition).transitionProperty === 'color');
          const keyframes = transition?.effect instanceof KeyframeEffect ? transition.effect.getKeyframes() : [];
          record.transitions.push(
            `${target.tagName} ${keyframes.map((frame) => String(frame['color'])).join(' → ')} after ${record.frames.length} dark frames`,
          );
        },
        true,
      );
      const sample = () => {
        if (document.documentElement.classList.contains('theme-dark')) record.frames.push(getComputedStyle(element).color);
        if (record.frames.length < 10) requestAnimationFrame(sample);
      };
      requestAnimationFrame(sample);
    });
    await page.emulateMedia({ colorScheme: 'dark' });

    const recorded = () => page.evaluate(() => (window as unknown as { paSwitch: { transitions: string[]; frames: string[] } }).paSwitch);
    await expect.poll(async () => (await recorded()).frames.length).toBe(10);
    const { transitions, frames } = await recorded();
    expect(transitions).toEqual([]);
    expect(new Set(frames).size, `the card text's colour in the first frames: ${frames.join(', ')}`).toBe(1);
    expect(await textColour(cardText)).not.toBe(light);
    expect(frames[0]).toBe(await cardText.evaluate((element) => getComputedStyle(element).color));
  });

  for (const reducedMotion of ['reduce', 'no-preference'] as const) {
    test(`loading bar ${reducedMotion === 'reduce' ? 'stands still' : 'moves'} with reduced motion „${reducedMotion}“`, async ({ page }) => {
      await page.emulateMedia({ reducedMotion });
      let release!: () => void;
      const released = new Promise<void>((resolve) => (release = resolve));
      await page.route(API, async (route: Route) => {
        await released;
        await route.continue();
      });

      // S10 loads its filter options before it opens, so the bar shows while they are held.
      await page.goto('/kriterien');
      const bar = page.getByRole('main').getByRole('progressbar', { name: 'Wird geladen …' });
      await expect(bar).toBeVisible();

      const running = () =>
        bar.evaluate((element) => element.getAnimations({ subtree: true }).filter((a) => a.playState === 'running').length);
      if (reducedMotion === 'reduce') {
        expect(await running()).toBe(0);
      } else {
        await expect.poll(running).toBeGreaterThan(0);
      }

      release();
      await expect(page.getByRole('progressbar')).toBeHidden();
    });
  }
});

// TEMPORARY DIAGNOSTIC (S8-03, #468 in WebKit): removed before the merge.
test.describe('DIAGNOSTIC reduced-motion switch', () => {
  test('DIAGNOSTIC what transitions and when', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'light', reducedMotion: 'reduce' });
    await page.goto('/');
    const notice = page.locator('pa-notice');
    await expect(notice).toBeVisible();
    await expect.poll(() => htmlState(page)).toEqual({ classes: ['theme-light'], colorScheme: 'light' });
    await page.waitForTimeout(500);
    const colours = () =>
      page.evaluate(() => ({
        cls: document.documentElement.className,
        body: getComputedStyle(document.body).color,
        notice: getComputedStyle(document.querySelector('pa-notice')!).color,
        icon: getComputedStyle(document.querySelector('pa-notice mat-icon')!).color,
        noticeVar: getComputedStyle(document.querySelector('pa-notice')!).getPropertyValue('--pa-notice-text'),
        rootVar: getComputedStyle(document.documentElement).getPropertyValue('--mat-sys-on-surface'),
      }));
    const log: unknown[] = [];
    log.push(['light', await colours()]);
    await page.evaluate(() => {
      const w = window as unknown as { diag: unknown[] };
      w.diag = [];
      new MutationObserver(() => w.diag.push(['class', performance.now(), document.documentElement.className])).observe(document.documentElement, {
        attributes: true,
        attributeFilter: ['class'],
      });
      document.addEventListener(
        'transitionrun',
        (event) => {
          if (event.propertyName === 'color') w.diag.push(['run', event.timeStamp, (event.target as Element).tagName, event.elapsedTime]);
        },
        true,
      );
    });
    await page.emulateMedia({ colorScheme: 'dark' });
    await page.waitForTimeout(500);
    log.push(['events', await page.evaluate(() => (window as unknown as { diag: unknown[] }).diag)]);
    log.push(['dark', await colours()]);
    // The explicit light class with a dark system: do pa-notice and its icon follow the class or the system?
    await page.evaluate(() => {
      document.documentElement.classList.remove('theme-dark');
      document.documentElement.classList.add('theme-light');
    });
    await page.waitForTimeout(300);
    log.push(['light class, dark system', await colours()]);
    console.log('DIAG ' + JSON.stringify(log));
    expect(JSON.stringify(log)).toBe('show');
  });
});

test.describe('More contrast and content links (S7-16)', () => {
  test.use({ contrast: 'more' });

  test('INV:A11Y-06 more contrast shows the reviewed colours of both appearances until H2', async ({ page, browser, baseURL }) => {
    const figma = handoffColours().light;
    const roles = Object.keys(figma);

    await page.emulateMedia({ colorScheme: 'light' });
    await page.goto('/');
    await expect.poll(() => htmlState(page)).toEqual({ classes: ['theme-light'], colorScheme: 'light' });
    await expect.poll(() => moreContrastClass(page)).toBe(true);
    expect(await resolvedColours(page, roles)).toEqual(figma);

    // Dark: the same colours as a browser that asks for no more contrast.
    const plain = await browser.newContext({ baseURL, colorScheme: 'dark', contrast: 'no-preference' });
    try {
      const plainPage = await plain.newPage();
      await plainPage.goto('/');
      await expect.poll(() => htmlState(plainPage)).toEqual({ classes: ['theme-dark'], colorScheme: 'dark' });
      expect(await moreContrastClass(plainPage)).toBe(false);

      await page.emulateMedia({ colorScheme: 'dark' });
      await expect.poll(() => htmlState(page)).toEqual({ classes: ['theme-dark'], colorScheme: 'dark' });
      expect(await resolvedColours(page, roles)).toEqual(await resolvedColours(plainPage, roles));
    } finally {
      await plain.close();
    }
  });

  test('INV:A11Y-01 INV:A11Y-08 axe finds no violation with more contrast in both appearances', async ({ page }, testInfo) => {
    await page.goto('/');
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    await expect.poll(() => moreContrastClass(page)).toBe(true);
    await expectNoAxeViolations(page, testInfo, 'start page with more contrast');

    await page.goto('/(login:anmelden)');
    await expect(page.getByRole('heading', { level: 1, name: 'Anmelden' })).toBeVisible();
    await expectNoAxeViolations(page, testInfo, 'S01 with more contrast');
  });

  test('a content link outside the footer takes the primary colour in both appearances (TD-67)', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'light' });
    await page.goto('/(login:anmelden)');
    const link = page.getByRole('main').getByRole('link', { name: 'Noch kein Konto? Jetzt registrieren' });
    await expect(link).toBeVisible();

    for (const colorScheme of ['light', 'dark'] as const) {
      await page.emulateMedia({ colorScheme });
      await expect.poll(() => htmlState(page)).toEqual({ classes: [`theme-${colorScheme}`], colorScheme });
      const { '--mat-sys-primary': primary } = await resolvedColours(page, ['--mat-sys-primary']);
      await expect.poll(() => textColour(link)).toBe(primary);
    }
  });
});
