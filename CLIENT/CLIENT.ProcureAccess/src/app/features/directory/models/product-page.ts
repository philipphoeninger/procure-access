// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { AssessmentValue } from '@app/shared/components/rating-legend/rating-legend';
import { DirectoryFulfillmentCounts } from '@app/shared/components/signals/fulfillment-breakdown/fulfillment-breakdown';
import { ContributorKind, SourceChannel, TestEvidenceSummary } from '@app/shared/components/signals/signals';

import { DirectoryValueName } from './directory';

// The answers of the product page S41 and the entry detail S42 (SPEC §8.15, §8.16). Only the fields listed there exist:
// no score, rating, percentage, total or overall status (SIG-02, SIG-07), no organisation,
// account or profile id (PRV-03, PRV-04, PRV-08).

/** Who published a statement (K3): the pseudonym and the self-declared kind, no id (PRV-04). */
export interface DirectoryContributor {
  displayName: string;
  kind: ContributorKind;
}

/** Where the context of a version comes from (C32): Flow B, Flow E or Flow D. */
export type EntryContextSource = 'projectSelection' | 'vendorDeclared' | 'contributorDeclared';

/** The app types and use cases a version states, in catalog order (`directory.entry.context`). */
export interface EntryContext {
  source: EntryContextSource;
  appTypes: DirectoryValueName[];
  useCases: DirectoryValueName[];
}

/** The derived answer of one „Geprüft nach …“ criterion of a compared list; never counted (CAT-17). */
export interface EntryProcedureAnswer {
  criterionRevisionId: number;
  testTypeId: string;
  title: string;
  answer: 'yes' | 'no' | 'notStated';
}

/**
 * A test-result entry with its current version (Flow B or E). Signal 1 `documentation` and
 * signal 2 `fulfillment` are separate branches (SIG-04); `wasTested` is always Ja or Nein (SIG-03).
 */
export interface DirectoryEntry {
  id: string;
  channel: SourceChannel;
  originKind: 'vendorPublication' | 'workspacePublication';
  contributor: DirectoryContributor;
  version: number;
  publishedAt: string;
  catalogRelease: string;
  wasTested: boolean;
  ageInMonths: number;
  isStale: boolean;
  documentation: { testEvidences: TestEvidenceSummary[] };
  /** Null only for a version published without criterion assessments (D2, PUB-14). */
  fulfillment: DirectoryFulfillmentCounts | null;
  context: EntryContext | null;
  /** Only in the compared variant. */
  procedureAnswers: EntryProcedureAnswer[] | null;
}

/** A level of the scale a report assessed; a report never lists `unknown`. */
export type ReportAssessmentValue = 'fulfilled' | 'slightRestriction' | 'restriction' | 'barrier' | 'blockade' | 'notApplicable';

/** One criterion an experience report assessed, named as the report's catalog release names it. */
export interface ReportAssessment {
  criterionRevisionId: number;
  number: string | null;
  title: string;
  plainLanguageTitle: string | null;
  value: ReportAssessmentValue;
  note: string | null;
}

/**
 * An experience report (Flow D, Kanal 2): one person's account. No test status, no documentation,
 * no counts (SIG-12, SIG-14, C33). `narrative` is null once the consent was withdrawn (C56).
 */
export interface ExperienceReport {
  id: string;
  contributor: DirectoryContributor;
  version: number;
  publishedAt: string;
  ageInMonths: number;
  isStale: boolean;
  assistiveTechnologyContext: string | null;
  productVersionUsed: string | null;
  narrative: string | null;
  /** App types only (D5). */
  context: EntryContext | null;
  assessments: ReportAssessment[];
}

/** The criteria list of the compared variant, named beside the entries, never in `fulfillment` (SIG-07). */
export interface DirectoryComparison {
  configurationId: string;
  name: string;
  release: string;
}

/**
 * The value of a row of „Einschätzung je Kriterium“: a level of the scale, `unknown` („Nicht
 * eingeschätzt“) or — only with a compared list — `notCovered` („Damals nicht im Katalog“), which is
 * neither (CAT-04).
 */
export type EntryAssessmentValue = AssessmentValue | 'notCovered';

/** One row of „Einschätzung je Kriterium“ (SPEC §8.16), named as the release of the table names it. */
export interface EntryAssessment {
  criterionRevisionId: number;
  number: string | null;
  title: string;
  plainLanguageTitle: string | null;
  value: EntryAssessmentValue;
  /** The publisher's rationale; null for none and always for `notCovered`. */
  note: string | null;
}

/** A version of an entry by number and publication time; `isCurrent` marks the one the directory shows. */
export interface EntryVersionReference {
  version: number;
  publishedAt: string;
  isCurrent: boolean;
}

/** Answer of `GET /api/v1/directory/entries/{id}` (SPEC §8.16): S42. */
export interface EntryDetail {
  product: { id: string; name: string; vendor: string | null };
  /** The entry with the version that is shown. */
  entry: DirectoryEntry;
  isCurrentVersion: boolean;
  /** All versions, the highest number first. */
  versions: EntryVersionReference[];
  /** In catalog order; null for a version without assessments (D2): S42 leaves the section out. */
  assessments: EntryAssessment[] | null;
  comparison: DirectoryComparison | null;
}

/** Answer of `GET /api/v1/directory/products/{id}` (SPEC §8.15). */
export interface DirectoryProduct {
  id: string;
  name: string;
  vendor: string | null;
  websiteUrl: string | null;
  vendorEntryCount: number;
  independentEntryCount: number;
  reportCount: number;
  lastPublishedAt: string;
}

/**
 * Answer of `GET /api/v1/directory/products/{id}/identity` (SPEC §8.30; S8-22a): what names a stored
 * product, also one without a visible entry. For a product merged into another, `id` is the target's.
 */
export interface ProductIdentity {
  id: string;
  name: string;
  vendor: string | null;
  /** Whether S41 exists for the product: it has a visible entry (owner decision S8-22 P1 (a)). */
  hasPage: boolean;
}

/** Answer of `GET /api/v1/directory/products/{id}/entries` (SPEC §8.15, §8.16). */
export interface ProductEntries {
  product: { id: string; name: string; vendor: string | null };
  /** Kanal 1 first, then newest first. */
  entries: DirectoryEntry[];
  /** Newest first. */
  experienceReports: ExperienceReport[];
  comparison: DirectoryComparison | null;
}

/**
 * Answer of the preview of S55 step 5 (SPEC §8.27, R-VEN-06): the entry card the product page
 * would show after the publication, member for member, and its product. Nothing is stored: a
 * product or an entry that does not exist yet has the id of all zeros, which is never linked.
 */
export interface EntryPreview {
  product: { id: string; name: string; vendor: string | null };
  entry: DirectoryEntry;
}
