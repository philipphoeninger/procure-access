// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// Smoke check of a deployment at its public address (S7-10, #236; docs/TECHNICAL.md §4.2). Run by
// .github/workflows/deploy-staging.yml after the deploy hook, and by hand after any deployment:
//   node scripts/smoke-deployment.mjs https://<public address> [--expected-release <version>] [--wait-for-restart]
//
// 1. Restart (only with --wait-for-restart): the deploy hook answers when the deployment is queued,
//    not when it is done, and the old containers answer until the new ones replace them. So the
//    check first waits until /health/live stops answering and then answers again. Without a restart
//    within the time limit it fails: the build may have failed, or the deployment changed no image
//    (then run it without the option). It cannot tell which commit runs: Dokploy's deployment log does.
// 2. /health/ready answers `200 Healthy`: the API runs and reaches its database.
// 3. Catalog: with --expected-release, GET /api/v1/catalog/filter-options answers 200 and names that
//    release. Without it, the answer must be the 404 problem `not-found`: the API and its database
//    answer and no release is active (staging before the first real release; the test release T.1
//    never reaches a deployment). An active release that nobody expected fails as well.
// 4. Sign-in page: /(login:anmelden) renders its password field in a headless Chrome, without a
//    5xx answer (also from /api/) and without an uncaught page error.
//
// Node without dependencies of its own; step 4 takes Playwright from e2e/node_modules (`npm ci` in
// e2e/) and the machine's Google Chrome (`CHROME_PATH` names another one), as smoke-dev-server.mjs.
import { Buffer } from 'node:buffer';
import { realpathSync } from 'node:fs';
import { request as httpRequest } from 'node:http';
import { request as httpsRequest } from 'node:https';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { setTimeout as sleep } from 'node:timers/promises';
import { fileURLToPath, URL } from 'node:url';

const ROOT = join(dirname(fileURLToPath(import.meta.url)), '..');

export const LIVE_PATH = '/health/live';
export const READY_PATH = '/health/ready';
export const CATALOG_PATH = '/api/v1/catalog/filter-options';

/** The sign-in page S01: the `login` outlet over the start page (app.routes.ts, LOGIN_PATH). */
export const SIGN_IN_PATH = '/(login:anmelden)';

/** Healthy answers in a row, after the outage, that count as "the new containers are up". */
export const STABLE_ANSWERS = 3;

const POLL_INTERVAL_MS = 5_000;
const RESTART_LIMIT_MS = 25 * 60_000;
const READY_LIMIT_MS = 3 * 60_000;
const REQUEST_TIMEOUT_MS = 15_000;

/** Reads the command line; returns `{ error }` for a wrong one. */
export function parseArguments(args) {
  const options = { base: undefined, expectedRelease: '', waitForRestart: false };
  for (let index = 0; index < args.length; index += 1) {
    const argument = args[index];
    if (argument === '--wait-for-restart') {
      options.waitForRestart = true;
    } else if (argument === '--expected-release') {
      index += 1;
      // An empty value is "no release expected", so a workflow can pass its input as it is.
      if (args[index] === undefined) return { error: '--expected-release needs a version (or an empty value)' };
      options.expectedRelease = args[index].trim();
    } else if (argument.startsWith('--')) {
      return { error: `unknown option ${argument}` };
    } else if (options.base === undefined) {
      options.base = argument;
    } else {
      return { error: `unexpected argument ${argument}` };
    }
  }
  if (!options.base) return { error: 'the public address is missing' };
  let url;
  try {
    url = new URL(options.base);
  } catch {
    return { error: 'the public address is not an absolute address' };
  }
  if (url.protocol !== 'https:' && url.protocol !== 'http:') return { error: 'the public address must start with https:// or http://' };
  return options;
}

/**
 * Whether an answer of /health/live or /health/ready is the healthy one. 429 is "ask again" (the
 * API runs at most two ready checks at a time, TECHNICAL §6.1): `undefined`, neither up nor down.
 */
export function isHealthy(status, body) {
  if (status === 429) return undefined;
  return status === 200 && body.trim() === 'Healthy';
}

/**
 * One step of watching a restart. `state` is `{ sawOutage, healthyInARow }`; `healthy` is the
 * result of `isHealthy`, `false` also for a request that failed. Done when `done` is true.
 */
export function watchRestart(state, healthy) {
  if (healthy === undefined) return { ...state, done: false };
  if (!healthy) return { sawOutage: true, healthyInARow: 0, done: false };
  const healthyInARow = state.healthyInARow + 1;
  return { sawOutage: state.sawOutage, healthyInARow, done: state.sawOutage && healthyInARow >= STABLE_ANSWERS };
}

/** Error messages for the catalog answer (empty = as expected). `expectedRelease` '' = none active. */
export function checkCatalog(expectedRelease, { status, contentType, body }) {
  let json = null;
  try {
    json = JSON.parse(body);
  } catch {
    // Not JSON: named below by status and content type.
  }
  if (expectedRelease === '') {
    if (status === 200) {
      const active = typeof json?.release === 'string' ? ` ("${json.release}")` : '';
      return [`${CATALOG_PATH}: a catalog release is active${active}, but none was expected; pass it as the expected release`];
    }
    const isNotFoundProblem =
      status === 404 && (contentType ?? '').startsWith('application/problem+json') && typeof json?.type === 'string' && json.type.endsWith('/problems/not-found');
    return isNotFoundProblem
      ? []
      : [`${CATALOG_PATH}: HTTP ${status} (${contentType ?? 'no content type'}), expected the API's 404 problem "not-found" (no release active)`];
  }
  if (status === 404) return [`${CATALOG_PATH}: HTTP 404, no catalog release is active; expected "${expectedRelease}" (TECHNICAL §5.1: catalog import, catalog activate)`];
  if (status !== 200 || json === null) return [`${CATALOG_PATH}: HTTP ${status} (${contentType ?? 'no content type'}), expected 200 with JSON`];
  if (json.release !== expectedRelease) return [`${CATALOG_PATH}: the active release is "${String(json.release)}", expected "${expectedRelease}"`];
  return [];
}

/** Whether a response seen while the sign-in page loads counts as a failure: any 5xx, also from /api/. */
export function isServerFailure(status) {
  return status >= 500;
}

function request(base, path) {
  const url = new URL(path, base);
  const send = url.protocol === 'https:' ? httpsRequest : httpRequest;
  return new Promise((resolve, reject) => {
    send(url, { timeout: REQUEST_TIMEOUT_MS, headers: { Accept: 'application/json, text/plain' } }, (response) => {
      const chunks = [];
      response.on('data', (chunk) => chunks.push(chunk));
      response.on('end', () => {
        resolve({ status: response.statusCode, contentType: response.headers['content-type'], body: Buffer.concat(chunks).toString('utf8') });
      });
      response.on('error', reject);
    })
      .on('timeout', function onTimeout() {
        this.destroy(new Error(`no answer within ${REQUEST_TIMEOUT_MS / 1000} s`));
      })
      .on('error', reject)
      .end();
  });
}

/** The health of one path: true, false (also for a failed request) or undefined (429). */
async function healthOf(base, path) {
  try {
    const { status, body } = await request(base, path);
    return isHealthy(status, body);
  } catch {
    return false;
  }
}

async function waitForRestart(base) {
  const deadline = Date.now() + RESTART_LIMIT_MS;
  let state = { sawOutage: false, healthyInARow: 0, done: false };
  let announced = false;
  while (Date.now() < deadline) {
    state = watchRestart(state, await healthOf(base, LIVE_PATH));
    if (state.sawOutage && !announced) {
      console.log(`smoke-deployment: ${LIVE_PATH} stopped answering, the containers are being replaced`);
      announced = true;
    }
    if (state.done) return [];
    await sleep(POLL_INTERVAL_MS);
  }
  const minutes = RESTART_LIMIT_MS / 60_000;
  return state.sawOutage
    ? [`${LIVE_PATH}: not healthy again ${minutes} minutes after the restart began; see the logs of the api container`]
    : [`${LIVE_PATH}: no restart within ${minutes} minutes. Either the build failed (Dokploy's deployment log) or the deployment changed no image (then run the check without the restart wait)`];
}

async function waitForReady(base) {
  const deadline = Date.now() + READY_LIMIT_MS;
  for (;;) {
    let last;
    try {
      const { status, body } = await request(base, READY_PATH);
      if (isHealthy(status, body)) return [];
      last = `HTTP ${status}`;
    } catch (error) {
      last = error instanceof Error ? error.message : String(error);
    }
    if (Date.now() >= deadline) return [`${READY_PATH}: not "200 Healthy" within ${READY_LIMIT_MS / 60_000} minutes (last: ${last})`];
    await sleep(POLL_INTERVAL_MS);
  }
}

async function checkSignInPage(base) {
  const require = createRequire(join(ROOT, 'e2e', 'package.json'));
  const { chromium } = require('@playwright/test');
  const executablePath = process.env.CHROME_PATH;
  const browser = await chromium.launch(executablePath ? { executablePath } : { channel: 'chrome' });
  const failures = [];
  try {
    const page = await browser.newPage();
    page.on('pageerror', (error) => failures.push(`${SIGN_IN_PATH}: page error: ${error.message}`));
    page.on('response', (response) => {
      if (isServerFailure(response.status())) failures.push(`${SIGN_IN_PATH}: HTTP ${response.status()} for ${new URL(response.url()).pathname}`);
    });
    await page.goto(new URL(SIGN_IN_PATH, base).href, { waitUntil: 'load', timeout: 60_000 });
    try {
      await page.locator('pa-login-form input[type="password"]').waitFor({ state: 'visible', timeout: 60_000 });
    } catch {
      failures.push(`${SIGN_IN_PATH}: no password field after 60 s, the sign-in page did not render`);
    }
  } finally {
    await browser.close();
  }
  return failures;
}

/** Runs the check; returns the error messages (empty = passed). Stops at the first failed step. */
export async function smokeDeployment({ base, expectedRelease, waitForRestart: wait }) {
  if (wait) {
    const errors = await waitForRestart(base);
    if (errors.length > 0) return errors;
  }
  const ready = await waitForReady(base);
  if (ready.length > 0) return ready;
  const catalog = checkCatalog(expectedRelease, await request(base, CATALOG_PATH));
  return [...catalog, ...(await checkSignInPage(base))];
}

if (process.argv[1] && realpathSync(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const options = parseArguments(process.argv.slice(2));
  if (options.error) {
    console.error(`smoke-deployment: ${options.error}`);
    console.error('Usage: node scripts/smoke-deployment.mjs https://<public address> [--expected-release <version>] [--wait-for-restart]');
    process.exit(2);
  }
  const errors = await smokeDeployment(options);
  if (errors.length > 0) {
    for (const error of errors) console.error(`smoke-deployment: ${error}`);
    console.error('See docs/TECHNICAL.md §4.2.');
    process.exit(1);
  }
  const release = options.expectedRelease === '' ? 'no catalog release is active, as expected' : `the active catalog release is ${options.expectedRelease}`;
  console.log(`smoke-deployment: ${READY_PATH} is healthy, ${release}, and the sign-in page renders`);
}
