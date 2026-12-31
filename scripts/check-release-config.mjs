// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// Release check (SPEC R-SUG-01, R-SHL-07, R-ADV-01; ARCHITECTURE C85, C110, C169, C206, C242). Node, no dependencies:
//   node scripts/check-release-config.mjs https://<public address>
// Run it before a production release, not on every pull request: while a 🔧 placeholder is
// configured it fails, and placeholders stay until their owner decision (owner, S3-21 1a) or
// until WERTE.IT delivers the legal texts (O-S6-6). The workflow release-check.yml runs it by hand
// with the repository variable PRODUCTION_URL (S7-14, docs/TECHNICAL.md §4.2).
// Checks the client's release environment (environment.prod.ts):
//   1. `criteriaSuggestion` is set once, as `mailto:<address>` or an https URL (the forms the
//      client accepts, core/contact/criteria-suggestion.ts);
//   2. it is not the placeholder: no address or host on the reserved domain `.invalid` (O-6).
// The client's legal pages (content/legal/*.de.md, S6-28):
//   3. each file exists, has content outside comments and no longer carries the placeholder
//      marker `<!-- PLATZHALTER -->` (the client shows `legal.placeholder` on the same rule,
//      src/app/pages/legal/legal-markdown.ts; keep marker and comment rule in step).
// And the public address of the release, the APP_BASE_URL of the production host (S7-14):
//   4. it is given, is not the default `App:BaseUrl` of appsettings.json (which the API refuses at
//      its start outside Development and E2E, C196), has no reserved example host (as the
//      `https://procureaccess.example` of .env.example) and is an absolute https address.
// And the advice address of WERTE.IT, `Contact:Advice` of appsettings.json (S9-20):
//   5. it is empty (the note is hidden, O-S9-10), or `mailto:<address>` or an https URL whose domain
//      is not reserved for examples. The API refuses another form at its start already.
import { existsSync, readFileSync, realpathSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = join(dirname(fileURLToPath(import.meta.url)), '..');
export const ENVIRONMENT_PROD = 'CLIENT/CLIENT.ProcureAccess/src/environments/environment.prod.ts';
export const APP_SETTINGS = 'API/API.ProcureAccess/appsettings.json';
/** Where a problem of the public address is reported: it has no file. */
export const PUBLIC_ADDRESS = 'public address';
export const LEGAL_PAGES = ['impressum', 'datenschutz', 'barrierefreiheit'].map(
  (name) => `CLIENT/CLIENT.ProcureAccess/content/legal/${name}.de.md`,
);

const LEGAL_PLACEHOLDER = /<!--\s*PLATZHALTER\s*-->/i;

const SETTING = /^\s*criteriaSuggestion\s*:\s*(['"])(.*?)\1\s*,?\s*$/gm;
const MAILTO = /^mailto:([^\s?#@/]+@[^\s?#@/]+)$/;

/** The domain of the configured channel, or null if the value has neither accepted form. */
export function channelDomain(value) {
  const address = MAILTO.exec(value)?.[1];
  if (address) return address.slice(address.lastIndexOf('@') + 1);
  if (URL.canParse(value)) {
    const url = new URL(value);
    if (url.protocol === 'https:') return url.hostname;
  }
  return null;
}

/** Returns every problem of the release environment's source text; empty when it is ready. */
export function checkReleaseConfig(source) {
  const values = [...source.matchAll(SETTING)].map((m) => m[2]);
  if (values.length !== 1) {
    return [`criteriaSuggestion: expected one string value, found ${values.length}`];
  }
  const [value] = values;
  const domain = channelDomain(value);
  if (domain === null) return [`criteriaSuggestion: "${value}" is neither "mailto:<address>" nor an https URL`];
  if (/(^|\.)invalid\.?$/i.test(domain)) {
    return [`criteriaSuggestion: "${value}" is the placeholder (domain .invalid); set the channel decided in O-6`];
  }
  return [];
}

/** Returns the problems of one legal page's Markdown source (null: the file is missing). */
export function checkLegalPage(source) {
  if (source === null) return ['the legal page is missing'];
  if (LEGAL_PLACEHOLDER.test(source)) {
    return ['the legal page is still the placeholder (<!-- PLATZHALTER -->); insert the text from WERTE.IT (O-S6-6)'];
  }
  if (withoutComments(source).trim() === '') return ['the legal page has no content'];
  return [];
}

/** The source without its `<!-- … -->` comments; a comment without its end hides the rest (as in HTML). */
export function withoutComments(source) {
  let result = '';
  let from = 0;
  for (;;) {
    const start = source.indexOf('<!--', from);
    if (start === -1) return result + source.slice(from);
    result += source.slice(from, start);
    const end = source.indexOf('-->', start + 4);
    if (end === -1) return result;
    from = end + 3;
  }
}

/**
 * Host names reserved for examples and tests (RFC 2606, RFC 6761): no production host has one, so
 * an address with such a host was copied from a template (.env.example names procureaccess.example).
 */
const RESERVED_HOST = /(^|\.)(example|invalid|test|localhost)$|(^|\.)example\.(com|net|org)$/i;

/** Returns the problem of `Contact:Advice` (empty when it may go live: unset, or a real address). */
export function checkAdvice(value) {
  if (value === undefined || value === null) return [];
  if (typeof value !== 'string') return ['Contact:Advice: expected a string'];
  const address = value.trim();
  if (address === '') return [];
  const domain = channelDomain(address);
  if (domain === null) return [`Contact:Advice: "${address}" is neither "mailto:<address>" nor an https URL`];
  if (RESERVED_HOST.test(domain.replace(/\.$/, ''))) {
    return [`Contact:Advice: "${address}" is a placeholder (reserved domain); set the address from WERTE.IT (O-44) or leave it empty`];
  }
  return [];
}

/** Scheme, host, port and path without a closing slash, case ignored — the comparison of ClientLinks.Root in the API. */
function addressRoot(url) {
  return `${url.protocol}//${url.host}${url.pathname.replace(/\/+$/, '')}`.toLowerCase();
}

/**
 * Returns the problem of the public address of a release (empty when it may go live). `value` is
 * the address given to the check, `defaultAddress` the `App:BaseUrl` of appsettings.json.
 */
export function checkPublicAddress(value, defaultAddress) {
  const address = (value ?? '').trim();
  if (address === '') {
    return [
      'no public address given: pass the production address (APP_BASE_URL of its .env) as the argument; ' +
        'the release workflow reads the repository variable PRODUCTION_URL',
    ];
  }
  const url = URL.canParse(address) ? new URL(address) : null;
  if (url !== null && URL.canParse(defaultAddress) && addressRoot(url) === addressRoot(new URL(defaultAddress))) {
    return [`"${address}" is the default App:BaseUrl of appsettings.json; set the address of the production host`];
  }
  if (url !== null && RESERVED_HOST.test(url.hostname.replace(/\.$/, ''))) {
    return [`"${address}" has a host reserved for examples (${url.hostname}); set the address of the production host`];
  }
  if (url === null || url.protocol !== 'https:') {
    return [`"${address}" is not an absolute https address`];
  }
  return [];
}

/** The settings of appsettings.json below `root`; throws when the file is missing. */
function appSettings(root) {
  return JSON.parse(readFileSync(join(root, APP_SETTINGS), 'utf8'));
}

/** The `App:BaseUrl` of appsettings.json below `root`; throws when the file or the setting is missing. */
export function defaultBaseUrl(root = ROOT) {
  const value = appSettings(root)?.App?.BaseUrl;
  if (typeof value !== 'string') throw new Error(`${APP_SETTINGS} has no App:BaseUrl`);
  return value;
}

/**
 * Every problem of the repository below `root` and of the public address `publicAddress`, as
 * [file, message] pairs; problems of the address name PUBLIC_ADDRESS instead of a file.
 */
export function checkRelease(root = ROOT, publicAddress = undefined) {
  const read = (file) => (existsSync(join(root, file)) ? readFileSync(join(root, file), 'utf8') : null);
  const environment = read(ENVIRONMENT_PROD);
  return [
    [ENVIRONMENT_PROD, environment === null ? ['the release environment is missing'] : checkReleaseConfig(environment)],
    ...LEGAL_PAGES.map((file) => [file, checkLegalPage(read(file))]),
    [APP_SETTINGS, checkAdvice(appSettings(root)?.Contact?.Advice)],
    [PUBLIC_ADDRESS, checkPublicAddress(publicAddress, defaultBaseUrl(root))],
  ].flatMap(([file, errors]) => errors.map((error) => [file, error]));
}

/** A message as the data of a workflow command (`::error …::<data>`): no line break, no `%`, ends nothing early. */
export function commandData(text) {
  return text.replaceAll('%', '%25').replaceAll('\r', '%0D').replaceAll('\n', '%0A');
}

function main() {
  const errors = checkRelease(ROOT, process.argv[2]);
  for (const [file, error] of errors) {
    const where = file === PUBLIC_ADDRESS ? 'title=Public address' : `file=${file}`;
    console.error(`::error ${where}::${commandData(error)}`);
  }
  console.log(
    `Release check (${ENVIRONMENT_PROD}, ${LEGAL_PAGES.length} legal pages, the advice address, the public address): ${errors.length} error(s).`,
  );
  process.exit(errors.length ? 1 : 0);
}

if (process.argv[1] && realpathSync(process.argv[1]) === fileURLToPath(import.meta.url)) main();
