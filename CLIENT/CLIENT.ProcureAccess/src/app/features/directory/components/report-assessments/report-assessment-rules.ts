// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { AssessmentValue } from '@app/shared/components/rating-legend/rating-legend';

import { ContributionAssessment, ContributionCriterion, ReportAssessmentValue } from '../../models/experience-report';

/** What the user chose for one criterion; „Nicht eingeschätzt“ and an empty note are not sent. */
export interface ReportAssessmentDraft {
  value: AssessmentValue;
  note: string;
}

/** The assessments of the form by criterion revision id. */
export type ReportAssessments = ReadonlyMap<number, ReportAssessmentDraft>;

/** A group of the K6 list: the criteria of one product part, or of none (`name` null: „Allgemeine Kriterien“). */
export interface CriterionGroup {
  /** The product part's id, or `''` for the criteria of no part. */
  id: string;
  name: string | null;
  criteria: ContributionCriterion[];
}

/** The title a criterion shows: the plain-language title where the catalog has one (as S34b). */
export function criterionTitle(criterion: ContributionCriterion): string {
  return criterion.plainLanguageTitle ?? criterion.title;
}

/**
 * The K6 list grouped by product part (R-CTR-03): first the criteria of no part under
 * „Allgemeine Kriterien“ (owner decision S8-16 5 (a)), then each part in the order its first
 * criterion has in the catalog's order, which the server keeps. Empty groups are left out.
 */
export function groupCriteria(criteria: readonly ContributionCriterion[]): CriterionGroup[] {
  const general: CriterionGroup = { id: '', name: null, criteria: [] };
  const parts = new Map<string, CriterionGroup>();
  for (const criterion of criteria) {
    const part = criterion.productPart;
    if (part === null) {
      general.criteria.push(criterion);
      continue;
    }
    let group = parts.get(part.id);
    if (group === undefined) {
      group = { id: part.id, name: part.name, criteria: [] };
      parts.set(part.id, group);
    }
    group.criteria.push(criterion);
  }
  return [general, ...parts.values()].filter((group) => group.criteria.length > 0);
}

/**
 * Whether a criterion matches the search text: in its number, its title or its plain-language
 * title, without regard to case; an empty text matches every criterion.
 */
export function matchesSearch(criterion: ContributionCriterion, text: string): boolean {
  const needle = text.trim().toLocaleLowerCase('de');
  if (needle === '') return true;
  return [criterion.number, criterion.title, criterion.plainLanguageTitle ?? '']
    .some((value) => value.toLocaleLowerCase('de').includes(needle));
}

/**
 * The assessments that still fit after the offered criteria changed (other app types): a criterion
 * that is still offered keeps its note, and its level when the criterion still allows it —
 * otherwise „Nicht eingeschätzt“. A criterion no longer offered is dropped; the server would refuse
 * it (CAT-15).
 */
export function keptAssessments(assessments: ReportAssessments, criteria: readonly ContributionCriterion[]): Map<number, ReportAssessmentDraft> {
  const kept = new Map<number, ReportAssessmentDraft>();
  for (const criterion of criteria) {
    const draft = assessments.get(criterion.criterionRevisionId);
    if (draft === undefined) continue;
    const allowed = draft.value !== 'unknown' && criterion.allowedValues.includes(draft.value);
    kept.set(criterion.criterionRevisionId, { value: allowed ? draft.value : 'unknown', note: draft.note });
  }
  return kept;
}

/**
 * The assessments the report sends (SPEC §8.23): only assessed criteria (R-CTR-03), each with its
 * note trimmed and only when there is one, in the order of the offered criteria.
 */
export function assessmentsToSend(assessments: ReportAssessments, criteria: readonly ContributionCriterion[]): ContributionAssessment[] {
  return criteria.flatMap((criterion) => {
    const draft = assessments.get(criterion.criterionRevisionId);
    if (draft === undefined || draft.value === 'unknown') return [];
    const note = draft.note.trim();
    const value: ReportAssessmentValue = draft.value;
    return [note === '' ? { criterionRevisionId: criterion.criterionRevisionId, value } : { criterionRevisionId: criterion.criterionRevisionId, value, note }];
  });
}

/** Whether a note of an assessed criterion is longer than the server takes, counted after trimming. */
export function hasTooLongNote(assessments: ReportAssessments, maxLength: number): boolean {
  return [...assessments.values()].some((draft) => draft.value !== 'unknown' && draft.note.trim().length > maxLength);
}

/** The text of an optional field as sent: trimmed, and left out when empty (SPEC §8.23). */
export function optionalText(value: string): string | undefined {
  const trimmed = value.trim();
  return trimmed === '' ? undefined : trimmed;
}
