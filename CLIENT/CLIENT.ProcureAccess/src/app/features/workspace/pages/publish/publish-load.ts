// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Injectable, signal } from '@angular/core';

import { ProductIdentityMatch } from '@app/features/directory/models/directory';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { OrganizationSummary } from '@app/features/organization/models/organization';

import { Candidate } from '../../models/candidates';
import { Project } from '../../models/projects';
import { CandidateApis, CandidateView, isProjectEditor, loadCandidateView } from '../candidate-detail/candidate-load';

/**
 * What S35 shows (R-PUB-01 – R-PUB-06):
 * - `forbidden` for a Reader (only Editor and Owner publish, R-PUB-01), `archived` for an archived
 *   project (R-PRJ-05), `notFound` / `server` in place as S34;
 * - `blocked` while the test status is „Nicht bekannt“ or the project has no criteria list
 *   (R-PUB-02) — both may be true;
 * - `steps` otherwise, with the resolver's matches for step 1 (R-PUB-03; empty when step 1 is skipped).
 */
export type PublishView =
  | { kind: 'publish'; project: Project; candidate: Candidate; matches: ProductIdentityMatch[] }
  | { kind: 'notFound' }
  | { kind: 'server' };

/** The state of the page that follows from the view. */
export type PublishState = 'steps' | 'blocked' | 'archived' | 'forbidden' | 'notFound' | 'server';

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class PublishLoad {
  readonly view = signal<PublishView>({ kind: 'notFound' });
}

/**
 * Whether the candidate needs step 1: it has no entry, whose product the next version keeps, and no
 * link to a product of the directory, to which the server publishes whatever step 1 names (SPEC
 * §8.19, §8.32; R-PUB-03).
 */
export function choosesProduct(candidate: Candidate): boolean {
  return !updatesEntry(candidate) && candidate.directoryProduct === null;
}

/**
 * Whether S35 publishes a new version of the candidate's entry („Eintrag aktualisieren“, S8-15):
 * the profile of the first publication is fixed then (R-PUB-05, PUB-15) and step 1 is skipped.
 */
export function updatesEntry(candidate: Candidate): boolean {
  return candidate.publication != null;
}

/** The page title of S35 for the view: with the stepper or without it, publishing or updating (UX copy U91, U225). */
export function publishTitleKey(view: PublishView, withSteps: boolean): string {
  const update = view.kind === 'publish' && updatesEntry(view.candidate);
  if (update) return withSteps ? 'pageTitle.publish.update.step' : 'pageTitle.publish.update';
  return withSteps ? 'pageTitle.publish.step' : 'pageTitle.publish';
}

/** Whether the test status or the criteria list blocks the stepper (R-PUB-02; SIG-10, PUB-14). */
export function blockedBy(project: Project, candidate: Candidate): { testStatus: boolean; noCriteria: boolean } {
  return { testStatus: candidate.testStatus === 'unknown', noCriteria: project.criteriaList === null };
}

/** The state of the page for the view and the user's memberships. */
export function publishState(view: PublishView, organizations: readonly Pick<OrganizationSummary, 'id' | 'role'>[]): PublishState {
  if (view.kind !== 'publish') return view.kind;
  if (!isProjectEditor(organizations, view.project)) return 'forbidden';
  if (view.project.status === 'archived') return 'archived';
  const blocked = blockedBy(view.project, view.candidate);
  return blocked.testStatus || blocked.noCriteria ? 'blocked' : 'steps';
}

/**
 * Reads project and candidate as S34 does and, when the stepper shows with step 1, the matches of
 * the shared resolver for the candidate's name and vendor (SPEC §8.22). A failed read of the
 * matches is the error interceptor's (a 429 its `errors.rateLimit`) and leaves only „new product“.
 */
export async function loadPublishView(
  apis: CandidateApis & { directory: DirectoryApiService },
  organizations: readonly Pick<OrganizationSummary, 'id' | 'role'>[],
  projectId: string,
  candidateId: string,
): Promise<PublishView> {
  const loaded: CandidateView = await loadCandidateView(apis, projectId, candidateId, false);
  if (loaded.kind !== 'candidate' || loaded.candidate === null) return loaded.kind === 'server' ? { kind: 'server' } : { kind: 'notFound' };
  const view: PublishView = { kind: 'publish', project: loaded.project, candidate: loaded.candidate, matches: [] };
  if (publishState(view, organizations) !== 'steps' || !choosesProduct(view.candidate)) return view;
  try {
    return { ...view, matches: await apis.directory.identityMatches(view.candidate.name, view.candidate.vendor) };
  } catch {
    return view;
  }
}
