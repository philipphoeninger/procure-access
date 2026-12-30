// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// Self-test of check-release-config.mjs: a ready configuration, ready legal pages and a production
// address pass, each rule fails on its case, and the script itself exits with 1 on the repository
// while a placeholder is left or no address is given.
// Node's built-in test runner, no dependencies: node --test scripts/check-release-config.test.mjs
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';

import {
  APP_SETTINGS,
  checkAdvice,
  checkLegalPage,
  checkPublicAddress,
  checkRelease,
  checkReleaseConfig,
  commandData,
  defaultBaseUrl,
  ENVIRONMENT_PROD,
  LEGAL_PAGES,
  PUBLIC_ADDRESS,
} from './check-release-config.mjs';

const ROOT = join(dirname(fileURLToPath(import.meta.url)), '..');
const SCRIPT = fileURLToPath(new URL('./check-release-config.mjs', import.meta.url));

const environment = (...lines) =>
  ['export const environment = {', '  production: true,', "  apiUrl: '/api',", ...lines, '};'].join('\n');

test('passes a mailto: address and an https URL', () => {
  assert.deepEqual(checkReleaseConfig(environment("  criteriaSuggestion: 'mailto:vorschlag@werte-it.de'")), []);
  assert.deepEqual(checkReleaseConfig(environment('  criteriaSuggestion: "https://werte-it.de/vorschlag",')), []);
});

test('fails on the placeholder, as address and as host, in any case', () => {
  for (const value of [
    'mailto:kriterium-vorschlagen@example.invalid',
    'mailto:x@INVALID',
    'https://vorschlag.example.Invalid/form',
  ]) {
    const [error] = checkReleaseConfig(environment(`  criteriaSuggestion: '${value}'`));
    assert.match(error, /is the placeholder/, value);
  }
});

test('a domain that only contains "invalid" is not the placeholder', () => {
  assert.deepEqual(checkReleaseConfig(environment("  criteriaSuggestion: 'mailto:a@invalid-domains.de'")), []);
});

test('fails on a value the client does not accept', () => {
  for (const value of ['vorschlag@werte-it.de', 'http://werte-it.de', 'mailto:a@b.de?subject=x', 'javascript:alert(1)', '']) {
    const [error] = checkReleaseConfig(environment(`  criteriaSuggestion: '${value}'`));
    assert.match(error, /neither "mailto:<address>" nor an https URL/, value);
  }
});

test('fails when the setting is missing, not a string literal, or set twice', () => {
  assert.match(checkReleaseConfig(environment())[0], /found 0/);
  assert.match(checkReleaseConfig(environment('  criteriaSuggestion: SUGGESTION,'))[0], /found 0/);
  const twice = environment("  criteriaSuggestion: 'mailto:a@b.de',", "  criteriaSuggestion: 'mailto:c@d.de'");
  assert.match(checkReleaseConfig(twice)[0], /found 2/);
});

test('reads the release environment of the repository (ready, or only the placeholder)', () => {
  const errors = checkReleaseConfig(readFileSync(join(ROOT, ENVIRONMENT_PROD), 'utf8'));
  assert.ok(errors.every((error) => /is the placeholder/.test(error)), errors.join('\n'));
});

// Legal pages (R-SHL-07, S6-28): the release check fails while a page is a placeholder.

const LEGAL_TEXT = '## Angaben zum Anbieter\nVerein\n';

test('passes a legal page with content, also with comments around it', () => {
  assert.deepEqual(checkLegalPage(LEGAL_TEXT), []);
  assert.deepEqual(checkLegalPage(`<!--\nStand und Quelle\n-->\n${LEGAL_TEXT}<!-- Stand -->`), []);
});

test('fails on the placeholder marker, in any spacing and case and next to content', () => {
  for (const source of ['<!-- PLATZHALTER -->\n', '<!--platzhalter-->', `${LEGAL_TEXT}\n<!--  PLATZHALTER  -->\n`]) {
    assert.match(checkLegalPage(source)[0], /still the placeholder/, source);
  }
});

test('fails on a legal page that is missing, empty or only comments', () => {
  assert.match(checkLegalPage(null)[0], /missing/);
  for (const source of ['', ' \n\n', '<!-- Inhalt folgt -->\n', '<!-- Kommentar ohne Ende\n## Titel\nText\n']) {
    assert.match(checkLegalPage(source)[0], /no content/, JSON.stringify(source));
  }
});

test('the word "Platzhalter" in the text is not the marker', () => {
  assert.deepEqual(checkLegalPage(`${LEGAL_TEXT}Platzhalter in Formularen ersetzen keine Beschriftung.\n`), []);
});

// The public address of the release (S7-14): the APP_BASE_URL of the production host.

const DEFAULT_ADDRESS = 'http://procureaccess.tech:4200';
const PRODUCTION_ADDRESS = 'https://beschaffung.werte-it.de';

test('passes the https address of a production host, also with a path or a closing slash', () => {
  for (const value of [PRODUCTION_ADDRESS, `${PRODUCTION_ADDRESS}/`, `${PRODUCTION_ADDRESS}/tool`, ' https://test.de ']) {
    assert.deepEqual(checkPublicAddress(value, DEFAULT_ADDRESS), [], value);
  }
});

test('fails when no public address is given', () => {
  for (const value of [undefined, null, '', '   ']) {
    assert.match(checkPublicAddress(value, DEFAULT_ADDRESS)[0], /no public address given/, String(value));
  }
});

test('fails on the default App:BaseUrl, with a closing slash and in any case', () => {
  for (const value of [DEFAULT_ADDRESS, `${DEFAULT_ADDRESS}/`, 'HTTP://ProcureAccess.TECH:4200']) {
    assert.match(checkPublicAddress(value, DEFAULT_ADDRESS)[0], /is the default App:BaseUrl/, value);
  }
  // The comparison is the API's: scheme, host, port and path. Another scheme and port is not the default.
  assert.deepEqual(checkPublicAddress('https://procureaccess.tech', DEFAULT_ADDRESS), []);
});

test('fails on a host reserved for examples, as the address of .env.example', () => {
  for (const value of [
    'https://procureaccess.example',
    'https://procureaccess.example.',
    'https://vorschlag.example.invalid',
    'https://staging.test',
    'https://localhost:4200',
    'https://www.EXAMPLE.org/tool',
  ]) {
    assert.match(checkPublicAddress(value, DEFAULT_ADDRESS)[0], /host reserved for examples/, value);
  }
  assert.deepEqual(checkPublicAddress('https://examples.de', DEFAULT_ADDRESS), []);
});

test('fails on an address that is not absolute https', () => {
  for (const value of [
    'http://beschaffung.werte-it.de',
    'beschaffung.werte-it.de',
    '/tool',
    'mailto:a@werte-it.de',
    'ftp://werte-it.de',
  ]) {
    assert.match(checkPublicAddress(value, DEFAULT_ADDRESS)[0], /not an absolute https address/, value);
  }
});

// The advice address of WERTE.IT (S9-20, SPEC R-ADV-01): empty is allowed, a placeholder is not.

test('passes an advice address that is empty, missing, an https URL or a mailto: address', () => {
  for (const value of [undefined, null, '', '  ', 'https://werte-it.de/beratung', 'mailto:beratung@werte-it.de']) {
    assert.deepEqual(checkAdvice(value), [], String(value));
  }
});

test('fails on an advice address with a domain reserved for placeholders', () => {
  for (const value of ['https://beratung.example.invalid/', 'mailto:beratung@example.invalid', 'https://www.example.org', 'https://a.EXAMPLE.']) {
    assert.match(checkAdvice(value)[0], /is a placeholder/, value);
  }
});

test('fails on an advice address the API does not accept', () => {
  for (const value of ['http://werte-it.de', 'beratung@werte-it.de', 'mailto:a@b.de?subject=x']) {
    assert.match(checkAdvice(value)[0], /neither "mailto:<address>" nor an https URL/, value);
  }
  assert.match(checkAdvice(42)[0], /expected a string/);
});

test('reads the default from appsettings.json, and the repository default is refused', () => {
  const value = defaultBaseUrl(ROOT);
  assert.match(checkPublicAddress(value, value)[0], /is the default App:BaseUrl/);
});

test('escapes what would end or extend a workflow command', () => {
  assert.equal(commandData('a%b\r\n::error::x'), 'a%25b%0D%0A::error::x');
});

/** Runs `check` on a repository root that is ready for a release, changed by `files` (null deletes). */
function withRoot(files, check) {
  const root = mkdtempSync(join(tmpdir(), 'release-check-'));
  try {
    const ready = {
      [ENVIRONMENT_PROD]: environment("  criteriaSuggestion: 'mailto:vorschlag@werte-it.de'"),
      ...Object.fromEntries(LEGAL_PAGES.map((file) => [file, LEGAL_TEXT])),
      [APP_SETTINGS]: JSON.stringify({ App: { BaseUrl: DEFAULT_ADDRESS } }),
    };
    for (const [file, content] of Object.entries({ ...ready, ...files })) {
      if (content === null) continue;
      mkdirSync(dirname(join(root, file)), { recursive: true });
      writeFileSync(join(root, file), content);
    }
    return check(root);
  } finally {
    rmSync(root, { recursive: true, force: true });
  }
}

const ready = (root) => checkRelease(root, PRODUCTION_ADDRESS);

test('the whole release passes when the setting, every legal page and the address are ready', () => {
  assert.deepEqual(withRoot({}, ready), []);
});

test('the whole release fails on each legal page that is a placeholder or missing, naming the file', () => {
  for (const file of LEGAL_PAGES) {
    const placeholder = withRoot({ [file]: '<!-- PLATZHALTER -->\n' }, ready);
    assert.deepEqual(placeholder.map(([name]) => name), [file]);
    const missing = withRoot({ [file]: null }, ready);
    assert.deepEqual(missing, [[file, 'the legal page is missing']]);
  }
});

test('the whole release fails on a missing or default public address alone, naming it', () => {
  for (const address of [undefined, DEFAULT_ADDRESS]) {
    const errors = withRoot({}, (root) => checkRelease(root, address));
    assert.deepEqual(errors.map(([name]) => name), [PUBLIC_ADDRESS], String(address));
  }
  // The default comes from the root's appsettings.json, not from a copy in the script.
  const moved = { [APP_SETTINGS]: JSON.stringify({ App: { BaseUrl: PRODUCTION_ADDRESS } }) };
  assert.match(withRoot(moved, ready)[0][1], /is the default App:BaseUrl/);
});

test('the whole release fails on a placeholder advice address alone, naming appsettings.json', () => {
  const settings = (advice) => ({
    [APP_SETTINGS]: JSON.stringify({ App: { BaseUrl: DEFAULT_ADDRESS }, Contact: { Advice: advice } }),
  });
  assert.deepEqual(withRoot(settings('https://beratung.example.invalid'), ready).map(([name]) => name), [APP_SETTINGS]);
  assert.deepEqual(withRoot(settings(''), ready), []);
});

test('the script exits with 1 on the repository and names every legal page that is a placeholder', () => {
  const placeholders = LEGAL_PAGES.filter((file) => checkLegalPage(readFileSync(join(ROOT, file), 'utf8')).length > 0);
  const run = spawnSync(process.execPath, [SCRIPT, PRODUCTION_ADDRESS], { encoding: 'utf8' });

  for (const file of placeholders) {
    assert.ok(run.stderr.includes(`::error file=${file}::`), run.stderr);
  }
  assert.ok(!run.stderr.includes('title=Public address'), run.stderr);
  // The script passes only when nothing is left: the O-6 channel and every legal page.
  assert.equal(run.status, checkRelease(ROOT, PRODUCTION_ADDRESS).length === 0 ? 0 : 1, run.stdout + run.stderr);
});

test('the script exits with 1 without a public address and with the default one, naming the reason', () => {
  const missing = spawnSync(process.execPath, [SCRIPT], { encoding: 'utf8' });
  assert.equal(missing.status, 1);
  assert.match(missing.stderr, /^::error title=Public address::no public address given/m);

  const standard = spawnSync(process.execPath, [SCRIPT, defaultBaseUrl(ROOT)], { encoding: 'utf8' });
  assert.equal(standard.status, 1);
  assert.match(standard.stderr, /^::error title=Public address::".*" is the default App:BaseUrl/m);
});
