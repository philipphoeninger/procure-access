// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// No import here: `app.routes.ts` reads the path, and the route table imports no store or service
// (CLAUDE §3, client routing). The profile's kind is the same union as `ContributorKind` of the
// signal components, written out so this file stays import-free (as `contributor-profile.ts`).

/** S53 „Beitragen – Meine Beiträge“ (UX copy §3: `/beitragen`). */
export const MY_CONTRIBUTIONS_PATH = 'beitragen';

/** The kind of a contribution, as `GET /api/v1/directory/my-contributions` names it (SPEC §8.28). */
export type ContributionKind = 'projectEntry' | 'testResult' | 'experienceReport';

/**
 * The status the list shows (`contribute.mine.state.*`): `published` while the directory shows the
 * entry (also flagged or under review), `restricted` after a moderation decision, `withdrawn`.
 */
export type ContributionState = 'published' | 'restricted' | 'withdrawn';

/**
 * One contribution of the signed-in account (SPEC R-CTR-05, §8.28): the entry, its product, the
 * profile it was published under — display name and kind, no id (PRV-04) —, the date and number
 * of the version the directory shows, the status and, once withdrawn, the day of the withdrawal.
 */
export interface MyContribution {
  entryId: string;
  softwareProductId: string;
  productName: string;
  kind: ContributionKind;
  profile: { displayName: string; kind: 'vendor' | 'auditor' | 'institution' | 'individual' };
  publishedAt: string;
  versionNumber: number;
  state: ContributionState;
  withdrawnAt: string | null;
}

/** The answer of `GET /api/v1/directory/my-contributions`: the newest publication first. */
export interface MyContributions {
  items: MyContribution[];
}
