// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { AssessmentValue } from '@app/shared/components/rating-legend/rating-legend';

/**
 * The version of the consent text `contribute.report.consent` the client shows (SPEC §8.23, PRV-09 ⚖️).
 * The server accepts only its 🔧 `Directory:Contribution:ConsentTextVersion`; when the legal review
 * changes the wording, this constant, the UX copy and the setting change in the same release.
 */
export const CONSENT_TEXT_VERSION = '2026-1';

/** Field limits of an experience report (SPEC §7.2); the server checks the same, after trimming. */
export const NARRATIVE_MAX_LENGTH = 5000;
export const REPORT_CONTEXT_MAX_LENGTH = 200;
export const ASSESSMENT_NOTE_MAX_LENGTH = 1000;

/** A level a report may give a criterion: every level but „Nicht eingeschätzt“, which is never sent. */
export type ReportAssessmentValue = Exclude<AssessmentValue, 'unknown'>;

/** A criterion a report may assess, as `GET /api/v1/directory/contribution-criteria` names it (SPEC §8.25). */
export interface ContributionCriterion {
  criterionRevisionId: number;
  number: string;
  title: string;
  plainLanguageTitle: string | null;
  /** The product part the list groups it under; null for a criterion of no particular part. */
  productPart: { id: string; name: string } | null;
  /** The levels it allows for the stated app types, in scale order. */
  allowedValues: ReportAssessmentValue[];
}

/** The answer of `GET /api/v1/directory/contribution-criteria` (SPEC §8.25). */
export interface ContributionCriteria {
  release: string;
  criteria: ContributionCriterion[];
}

/** One assessment of the report (SPEC §8.23); only assessed criteria are sent (R-CTR-03). */
export interface ContributionAssessment {
  criterionRevisionId: number;
  value: ReportAssessmentValue;
  note?: string;
}

/** The body of `POST /api/v1/directory/products/{id}/contributions` (SPEC §8.23). */
export interface ContributionRequest {
  contributorProfileId: string;
  clientRequestId: string;
  narrative: string;
  assistiveTechnologyContext?: string;
  productVersionUsed?: string;
  context?: { appTypeIds: string[] };
  consent: { given: boolean; textVersion: string };
  assessments?: ContributionAssessment[];
}

/** The answer of a published report (SPEC §8.23). */
export interface ContributionResult {
  softwareProductId: string;
  entryId: string;
  versionNumber: number;
  publishedAt: string;
}

/** Router state with which S51 opens S41 after a published report: S41 shows `contribute.report.success`. */
export interface ReportPublishedState {
  reportPublished?: boolean;
}
