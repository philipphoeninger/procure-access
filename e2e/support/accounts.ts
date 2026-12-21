// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, type APIRequestContext, type Page } from '@playwright/test';
import { linksOf, waitForMail } from './mailpit';

/**
 * Accounts and organisations built through the API for tests whose subject is not S02 or S20
 * (S5-17b): each test makes its own, so it may change them, unlike the seeded users and the seeded
 * organisation (TESTING §6.3). Every state-changing call sends the probe's antiforgery token.
 */

/** The probe's antiforgery token of the request context (SEC-09). */
async function xsrfToken(request: APIRequestContext): Promise<string> {
  expect((await request.get('/api/v1/auth/session')).ok()).toBe(true);
  const token = (await request.storageState()).cookies.find((cookie) => cookie.name === 'XSRF-TOKEN')?.value;
  expect(token, 'the probe issues XSRF-TOKEN').toBeTruthy();
  return token!;
}

/** Registers `address` and waits for its confirmation mail. */
export async function registerAccount(request: APIRequestContext, address: string, password: string): Promise<void> {
  const response = await request.post('/api/v1/auth/register', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(request) },
    data: { email: address, password, privacyAcknowledged: true },
  });
  expect(response.status()).toBe(204);
  await waitForMail(request, address);
}

/** Registers `address` and confirms it with the token of the newest confirmation mail. */
export async function registerConfirmedAccount(request: APIRequestContext, address: string, password: string): Promise<void> {
  await registerAccount(request, address, password);
  const link = linksOf((await waitForMail(request, address)).html).find((href) => href.includes('/registrieren/bestaetigen?token='));
  expect(link, 'the confirmation link').toBeTruthy();
  const response = await request.post('/api/v1/auth/confirm-email', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(request) },
    data: { token: new URL(link!).searchParams.get('token') },
  });
  expect(response.status(), `confirmation of ${address}`).toBe(204);
}

/** Creates an organisation for the user `page` is signed in as (its Owner) and returns its id. */
export async function createOrganizationThroughApi(page: Page, name: string): Promise<string> {
  const response = await page.request.post('/api/v1/organizations', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(page.request) },
    data: { name, type: 'publicBody' },
  });
  expect(response.status(), `creating ${name}`).toBe(201);
  return ((await response.json()) as { id: string }).id;
}

/**
 * Creates a contributor profile for the user `page` is signed in as (S50's endpoint, SPEC §8.18) and
 * returns its id: for journeys whose subject is not S50, such as J3. The display name must be unique
 * across all profiles (case and spaces aside), so callers pass one with the test's suffix.
 */
export async function createProfileThroughApi(
  page: Page,
  displayName: string,
  kind: 'individual' | 'institution' | 'vendor' | 'auditor' = 'individual',
): Promise<string> {
  const response = await page.request.post('/api/v1/contributor-profiles', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(page.request) },
    data: { displayName, kind },
  });
  expect(response.status(), `creating the profile ${displayName}`).toBe(201);
  return ((await response.json()) as { id: string }).id;
}

/**
 * Sends a product request (S52's endpoint, SPEC §8.29) as the confirmed user `page` is signed in as
 * and returns its id: for journeys that need more requests than the one they send on S52, such as
 * the S81 journey. Products are global, so callers pass a name with the test's suffix.
 */
export async function requestProductThroughApi(page: Page, name: string, vendor: string): Promise<string> {
  const response = await page.request.post('/api/v1/directory/product-identity-requests', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(page.request) },
    data: { name, vendor },
  });
  expect(response.status(), `requesting ${name}`).toBe(201);
  return ((await response.json()) as { id: string }).id;
}

/** Invites `email` into the organisation as the Owner `page` is signed in as. */
export async function inviteThroughApi(page: Page, organizationId: string, email: string, role: string): Promise<void> {
  const response = await page.request.post(`/api/v1/organizations/${organizationId}/invitations`, {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(page.request) },
    data: { email, role },
  });
  expect(response.status(), `inviting ${email}`).toBe(201);
}

/** The path and query of the invitation link in the newest mail to `address`. */
export async function invitationLinkOf(request: APIRequestContext, address: string, count: number): Promise<string> {
  const link = linksOf((await waitForMail(request, address, count)).html).find((href) => href.includes('/organisation/einladung?token='));
  expect(link, 'the invitation link').toBeTruthy();
  const url = new URL(link!);
  return url.pathname + url.search;
}

/**
 * Accepts the invitation mailed to `address` as the user `page` is signed in as, so the user is a
 * member with the invited role (S6-21a, S6-22). `count` is the number of mails the address has got
 * by then (2 for an account registered through {@link registerConfirmedAccount} and invited once).
 */
export async function acceptInvitationThroughApi(page: Page, request: APIRequestContext, address: string, count: number): Promise<void> {
  const link = await invitationLinkOf(request, address, count);
  const accepted = await page.request.post('/api/v1/invitations/accept', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(page.request) },
    data: { token: new URL(link, 'http://localhost').searchParams.get('token') },
  });
  expect(accepted.status(), `${address} accepts the invitation`).toBe(200);
}

/**
 * Signs the request context in as `address` and creates an organisation it owns (S5-20b): the
 * account of a test that saves lists, so the browser page itself can stay signed out until the test
 * signs in through S01. Returns the organisation's id.
 */
export async function organizationOfAccount(request: APIRequestContext, address: string, password: string, name: string): Promise<string> {
  const signIn = await request.post('/api/v1/auth/login', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(request) },
    data: { email: address, password },
  });
  expect(signIn.status(), `sign-in of ${address}`).toBe(204);
  const response = await request.post('/api/v1/organizations', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(request) },
    data: { name, type: 'publicBody' },
  });
  expect(response.status(), `creating ${name}`).toBe(201);
  return ((await response.json()) as { id: string }).id;
}

/**
 * Saves a list of the test release T.1 (use case `hr`, app type `web`, product part `base`, every
 * criterion included) into the organisation as the user `request` is signed in as (S5-24): for tests
 * whose subject is not saving, such as sharing. With `testTypeIds` (e.g. `softwareTest`, `bikWeb`)
 * the list has these test procedures and their „Geprüft nach …“ criteria (CAT-17; S8-15b, J2).
 * Returns the list's id.
 */
export async function saveListThroughApi(
  request: APIRequestContext,
  organizationId: string,
  name: string,
  testTypeIds: readonly string[] = [],
): Promise<string> {
  const criteria = await request.get('/api/v1/catalog/criteria', {
    params: new URLSearchParams([
      ['release', 'T.1'],
      ['useCase', 'hr'],
      ['appTypeIds[]', 'web'],
      ['productPartIds[]', 'base'],
      ...testTypeIds.map((id): [string, string] => ['testTypeIds[]', id]),
    ]),
  });
  expect(criteria.ok(), 'the criteria of T.1').toBe(true);
  const answer = (await criteria.json()) as { release: string; criteria: { revisionId: number }[] };
  const response = await request.post('/api/v1/configurations', {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(request) },
    data: {
      organizationId,
      name,
      selection: { releaseVersion: answer.release, useCaseTemplateId: 'hr', appTypeIds: ['web'], productPartIds: ['base'], testTypeIds },
      criteria: answer.criteria.map((criterion) => ({ criterionRevisionId: criterion.revisionId, isIncluded: true })),
    },
  });
  expect(response.status(), `saving ${name}`).toBe(201);
  return ((await response.json()) as { id: string }).id;
}

/**
 * Creates a procurement project in the organisation as the user `request` is signed in as (Editor
 * or Owner) and, with `listId`, gives it its own copy of that saved list (S6-16): for tests whose
 * subject is not creating the project. Returns the project's id.
 */
export async function createProjectThroughApi(
  request: APIRequestContext,
  organizationId: string,
  name: string,
  listId?: string,
): Promise<string> {
  const response = await request.post(`/api/v1/organizations/${organizationId}/projects`, {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(request) },
    data: { name },
  });
  expect(response.status(), `creating ${name}`).toBe(201);
  const id = ((await response.json()) as { id: string }).id;
  if (listId !== undefined) {
    // The assignment is a change of the project and needs the tag of its answer (API-03, S6-20).
    const assigned = await request.put(`/api/v1/projects/${id}/criteria-configuration`, {
      headers: { 'X-XSRF-TOKEN': await xsrfToken(request), 'If-Match': response.headers()['etag'] },
      data: { sourceConfigurationId: listId },
    });
    expect(assigned.status(), `assigning the list to ${name}`).toBe(200);
  }
  return id;
}

/**
 * Adds a product to the project as the user `request` is signed in as (Editor or Owner; S6-19):
 * for tests whose subject is not S33. `internalNotes` fills the private field of the same name
 * (PRV-02), for tests that check it never leaves the workspace. Returns the candidate's id.
 */
export async function createCandidateThroughApi(
  request: APIRequestContext,
  projectId: string,
  name: string,
  internalNotes = '',
): Promise<string> {
  const response = await request.post(`/api/v1/projects/${projectId}/candidates`, {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(request) },
    data: { name, vendor: '', website: '', functionalSummary: '', contactNotes: '', internalNotes },
  });
  expect(response.status(), `adding ${name}`).toBe(201);
  return ((await response.json()) as { id: string }).id;
}

/**
 * Assesses the first criterion of the candidate's list as „Erfüllt“ as the user `request` is
 * signed in as (Editor or Owner): for tests whose subject is not S34b, such as the lock of the
 * project's list (WSP-02, S7-07). The rows of an assessment need no `If-Match` (S6-18).
 */
export async function assessFirstCriterionThroughApi(request: APIRequestContext, candidateId: string): Promise<void> {
  const answer = await request.get(`/api/v1/candidates/${candidateId}/assessments`);
  expect(answer.ok(), 'the assessments of the candidate').toBe(true);
  const [first] = ((await answer.json()) as { criteria: { criterionRevisionId: number }[] }).criteria;
  expect(first, 'a criterion of the list').toBeDefined();
  const response = await request.put(`/api/v1/candidates/${candidateId}/assessments/${first.criterionRevisionId}`, {
    headers: { 'X-XSRF-TOKEN': await xsrfToken(request) },
    data: { value: 'fulfilled', note: null },
  });
  expect(response.status(), 'assessing the first criterion').toBe(200);
}
