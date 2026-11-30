// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// Self-test of smoke-deployment.mjs: the command line, the restart watch, the catalog answer and
// which responses fail the sign-in page. The requests and the browser run against a deployment.
// Node's built-in test runner, no dependencies: node --test scripts/smoke-deployment.test.mjs
import assert from 'node:assert/strict';
import { test } from 'node:test';

import { checkCatalog, isHealthy, isServerFailure, parseArguments, STABLE_ANSWERS, watchRestart } from './smoke-deployment.mjs';

const START = { sawOutage: false, healthyInARow: 0, done: false };

/** Feeds the observations to the watch and returns the last state. */
function watch(observations) {
  return observations.reduce((state, healthy) => watchRestart(state, healthy), START);
}

test('the command line: address, expected release, restart wait', () => {
  assert.deepEqual(parseArguments(['https://staging.example']), { base: 'https://staging.example', expectedRelease: '', waitForRestart: false });
  assert.deepEqual(parseArguments(['https://staging.example', '--expected-release', '2026.1', '--wait-for-restart']), {
    base: 'https://staging.example',
    expectedRelease: '2026.1',
    waitForRestart: true,
  });
});

test('an empty expected release means none, so a workflow can pass its input unchanged', () => {
  assert.equal(parseArguments(['https://staging.example', '--expected-release', '']).expectedRelease, '');
  assert.equal(parseArguments(['https://staging.example', '--expected-release', ' ']).expectedRelease, '');
});

test('a wrong command line is refused', () => {
  assert.match(parseArguments([]).error, /address is missing/);
  assert.match(parseArguments(['staging.example']).error, /not an absolute address/);
  assert.match(parseArguments(['ftp://staging.example']).error, /https:\/\/ or http:\/\//);
  assert.match(parseArguments(['https://staging.example', '--expected-release']).error, /needs a version/);
  assert.match(parseArguments(['https://staging.example', '--nothing']).error, /unknown option/);
  assert.match(parseArguments(['https://staging.example', 'https://other.example']).error, /unexpected argument/);
});

test('healthy is 200 with the status word alone; 429 is neither up nor down', () => {
  assert.equal(isHealthy(200, 'Healthy'), true);
  assert.equal(isHealthy(200, 'Healthy\n'), true);
  assert.equal(isHealthy(200, '<!doctype html>'), false);
  assert.equal(isHealthy(503, 'Unhealthy'), false);
  assert.equal(isHealthy(502, ''), false);
  assert.equal(isHealthy(429, ''), undefined);
});

test('the old containers answering healthy is not a finished deployment', () => {
  assert.equal(watch(Array(50).fill(true)).done, false);
});

test('a restart is an outage followed by stable healthy answers', () => {
  const afterOutage = [true, true, false, false];
  assert.equal(watch([...afterOutage, ...Array(STABLE_ANSWERS - 1).fill(true)]).done, false);
  assert.equal(watch([...afterOutage, ...Array(STABLE_ANSWERS).fill(true)]).done, true);
});

test('an answer that fails again restarts the count; 429 changes nothing', () => {
  assert.equal(watch([false, true, true, false, true, true]).done, false);
  assert.equal(watch([false, true, undefined, true, undefined, true]).done, true);
  assert.equal(watch([undefined, undefined]).sawOutage, false);
});

const NOT_FOUND = {
  status: 404,
  contentType: 'application/problem+json',
  body: JSON.stringify({ type: 'https://procureaccess.de/problems/not-found', status: 404, detail: 'No catalog release is active.' }),
};
const ACTIVE = { status: 200, contentType: 'application/json', body: JSON.stringify({ release: '2026.1', layers: {} }) };

test('no release expected: the API\'s 404 problem passes', () => {
  assert.deepEqual(checkCatalog('', NOT_FOUND), []);
});

test('no release expected: an active release fails and is named', () => {
  assert.match(checkCatalog('', ACTIVE)[0], /a catalog release is active \("2026\.1"\)/);
});

test('no release expected: a 404 that is not the API\'s problem fails (a proxy or the client answered)', () => {
  assert.equal(checkCatalog('', { status: 404, contentType: 'text/plain', body: '404 page not found' }).length, 1);
  assert.equal(checkCatalog('', { status: 404, contentType: 'text/html', body: '<!doctype html>' }).length, 1);
  assert.equal(checkCatalog('', { ...NOT_FOUND, body: JSON.stringify({ type: 'https://procureaccess.de/problems/validation' }) }).length, 1);
  assert.equal(checkCatalog('', { status: 502, contentType: undefined, body: '' }).length, 1);
});

test('a release expected: it must be the active one', () => {
  assert.deepEqual(checkCatalog('2026.1', ACTIVE), []);
  assert.match(checkCatalog('2026.2', ACTIVE)[0], /active release is "2026\.1", expected "2026\.2"/);
  assert.match(checkCatalog('2026.1', NOT_FOUND)[0], /no catalog release is active/);
  assert.match(checkCatalog('2026.1', { status: 200, contentType: 'text/html', body: '<!doctype html>' })[0], /expected 200 with JSON/);
  assert.match(checkCatalog('2026.1', { status: 503, contentType: undefined, body: '' })[0], /HTTP 503/);
});

test('any 5xx while the sign-in page loads is a failure, also from the API', () => {
  assert.equal(isServerFailure(502), true);
  assert.equal(isServerFailure(500), true);
  assert.equal(isServerFailure(401), false);
  assert.equal(isServerFailure(200), false);
});
