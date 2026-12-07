// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// No import here: `app.routes.ts` reads the path, and the route table imports no store or service
// (CLAUDE §3, client routing). The kind is the same union as `ContributorKind` of the signal
// components, written out so this file stays import-free.

/** S50 „Beitragsprofil anlegen“ (UX copy §3: `/beitragen/profil`). */
export const CONTRIBUTOR_PROFILE_PATH = 'beitragen/profil';

/** The self-declared kind of a contributor profile (SPEC R-CTR-01), as the API names it. */
export type ProfileKind = 'individual' | 'institution' | 'vendor' | 'auditor';

/** The kinds in the order S50 offers them (UX copy §5.12). */
export const PROFILE_KINDS: readonly ProfileKind[] = ['individual', 'institution', 'vendor', 'auditor'];

/** The kinds that may publish a test result (S55, SPEC R-VEN-01). */
export const VENDOR_PROFILE_KINDS: readonly ProfileKind[] = ['vendor', 'auditor'];

/** Longest display name (SPEC §7.2), counted like the server's `string.Length` on the normal form. */
export const DISPLAY_NAME_MAX_LENGTH = 60;

/**
 * One contributor profile of the signed-in user (`GET /api/v1/contributor-profiles`). It names no
 * user (PRV-04); `id` is what a publication sends as `contributorProfileId`.
 */
export interface ContributorProfile {
  id: string;
  displayName: string;
  kind: ProfileKind;
  /** ISO 8601. */
  createdAt: string;
}

/** Body of `POST /api/v1/contributor-profiles`. */
export interface CreateContributorProfileRequest {
  displayName: string;
  kind: ProfileKind;
}

/** Router state that carries the page to open after S50; never in the URL (as S01's `returnUrl`). */
export interface ProfileNavigationState {
  returnUrl?: string;
}

/** The option text of a kind on S50 (`contribute.profile.kind.*`). */
export function profileKindKey(kind: ProfileKind): string {
  return `contribute.profile.kind.${kind}`;
}

/** The short name of a kind next to a display name, as the directory shows it (`signals.source.kind.*`). */
export function profileKindLabelKey(kind: ProfileKind): string {
  return `signals.source.kind.${kind}`;
}

/**
 * The normal form of a display name as the server stores and compares it (S8-12): no white space
 * at either end, every run of white space as one space, Unicode form NFC. The server is
 * authoritative; the client uses it to count the length and to send what will be stored.
 */
export function normalizeDisplayName(value: string): string {
  return value.trim().split(/\s+/u).join(' ').normalize('NFC');
}
