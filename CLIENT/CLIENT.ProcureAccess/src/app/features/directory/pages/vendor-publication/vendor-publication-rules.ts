// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { CriteriaResponse } from '@app/features/configurator/models/criteria';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { ExcludingValue, FilterOption, FilterOptionsLayers, ProductPartOption } from '@app/features/configurator/models/filter-options';
import { parseGermanDate } from '@app/shared/date/german-date';
import { EvidenceCard } from '@app/features/workspace/pages/candidate-detail/evidence/evidence-card';

import { assessmentsToSend, ReportAssessments } from '../../components/report-assessments/report-assessment-rules';
import { ContributionCriterion } from '../../models/experience-report';
import { VendorProductIdentity, VendorStatement, VendorTestEvidence } from '../../models/vendor-publication';

// The rules of S55 steps 1 – 3 (SPEC R-VEN-02 – R-VEN-04, §8.26) as pure functions.

/** The value of „Keines davon – … neu ins Verzeichnis aufnehmen“ in the match choice of step 1. */
export const NEW_PRODUCT = 'new';

function sameValue(a: ExcludingValue, b: ExcludingValue): boolean {
  return a.layer === b.layer && a.id === b.id;
}

function mergeLayer<T extends FilterOption>(first: readonly T[], others: readonly (readonly T[])[]): T[] {
  return first.map((option) => {
    const excludedBy = [...option.excludedBy];
    for (const layer of others) {
      for (const value of layer.find((other) => other.id === option.id)?.excludedBy ?? []) {
        if (!excludedBy.some((known) => sameValue(known, value))) excludedBy.push(value);
      }
    }
    return { ...option, excludedBy };
  });
}

/**
 * The filter options of several use cases at once. `GET /catalog/filter-options` takes one use
 * case, as S10 selects one; S55 states several (R-VEN-02), so the page asks once per use case and
 * an option is excluded when any of the answers excludes it — its reasons name every use case and
 * app type that does, as the server refuses it for any of them (SPEC §8.26, `selection-excluded`).
 * The options and their order are those of the first answer.
 */
export function mergeExclusions(answers: readonly FilterOptionsLayers[]): FilterOptionsLayers {
  const [first, ...others] = answers;
  return {
    useCases: mergeLayer(first.useCases, others.map((answer) => answer.useCases)),
    appTypes: mergeLayer(first.appTypes, others.map((answer) => answer.appTypes)),
    productParts: mergeLayer(first.productParts, others.map((answer) => answer.productParts)),
    testTypes: mergeLayer(first.testTypes, others.map((answer) => answer.testTypes)),
  };
}

/**
 * The filter options under several use cases and the stated app types (SPEC §8.1): one answer per
 * use case, or one without a use case, merged by {@link mergeExclusions}. Failures are the error
 * interceptor's and reject.
 */
export async function filterOptionsFor(
  catalog: CatalogApiService,
  useCases: readonly string[],
  appTypeIds: readonly string[],
): Promise<FilterOptionsLayers> {
  const selections: (string | undefined)[] = useCases.length > 0 ? [...useCases] : [undefined];
  const answers = await Promise.all(
    selections.map(async (useCase) => (await catalog.getFilterOptions({ useCase, appTypeIds: [...appTypeIds], productPartIds: [] })).layers),
  );
  return mergeExclusions(answers);
}

/**
 * The chosen ids that are still offered and not excluded, in the order chosen. A value an option
 * no longer allows is dropped, never kept silently checked behind its reason (owner decision
 * S8-19 7 (a), as S10's reset, CFG-01).
 */
export function availableIds(chosen: readonly string[], options: readonly FilterOption[]): string[] {
  return chosen.filter((id) => options.some((option) => option.id === id && option.excludedBy.length === 0));
}

/**
 * The product parts of step 3: the chosen ones that are still available, and the parts that are
 * always selected (Basisfunktionalität, R-CON-04), in the catalog's order.
 */
export function productPartSelection(chosen: readonly string[], parts: readonly ProductPartOption[]): string[] {
  return parts
    .filter((part) => part.alwaysSelected || (part.excludedBy.length === 0 && chosen.includes(part.id)))
    .map((part) => part.id);
}

/**
 * The criteria step 3 may assess, as K6 lists them: the requirement criteria of the catalog for
 * the stated app types and the chosen product parts (`GET /catalog/criteria`, the resolution the
 * publication checks against, SPEC §8.26, CAT-15), each with the levels the catalog allows and the
 * name of its product part. „Geprüft nach …“ criteria are derived, never assessed (CAT-17).
 */
export function scopeCriteria(answer: CriteriaResponse, parts: readonly ProductPartOption[]): ContributionCriterion[] {
  return answer.criteria
    .filter((criterion) => criterion.kind === 'requirement')
    .map((criterion) => {
      const part = criterion.productPart === null ? undefined : parts.find((option) => option.id === criterion.productPart);
      return {
        criterionRevisionId: criterion.revisionId,
        number: criterion.number ?? '',
        title: criterion.title,
        plainLanguageTitle: criterion.plainLanguage,
        productPart: criterion.productPart === null ? null : { id: criterion.productPart, name: part?.name ?? criterion.productPart },
        allowedValues: criterion.allowedRatings,
      };
    });
}

/** One evidence card as the publication sends it: trimmed, the optional texts only when given (SPEC §8.26). */
export function evidenceOf(card: EvidenceCard): VendorTestEvidence {
  const kind = card.kind.value;
  const testKind = kind === 'other' || kind === 'own' ? kind : 'procedure';
  const testedVersion = card.testedVersion.value.trim();
  const evidenceUrl = card.evidenceUrl.value.trim();
  return {
    testKind,
    testTypeId: testKind === 'procedure' ? kind : null,
    otherTestTypeName: testKind === 'other' ? card.otherName.value.trim() : null,
    testedBy: card.testedBy.value.trim(),
    testDate: parseGermanDate(card.testDate.value) ?? '',
    ...(testedVersion === '' ? {} : { testedVersion }),
    ...(evidenceUrl === '' ? {} : { evidenceUrl }),
  };
}

/** What steps 1 – 3 have gathered, as {@link vendorStatement} reads it. */
export interface StatementInput {
  identity: VendorProductIdentity;
  appTypeIds: readonly string[];
  useCaseIds: readonly string[];
  tested: boolean;
  cards: readonly EvidenceCard[];
  /** Step 3 was skipped with „Ohne Kriterien weiter“. */
  criteriaSkipped: boolean;
  productPartIds: readonly string[];
  criteria: readonly ContributionCriterion[];
  assessments: ReportAssessments;
}

/**
 * The statement of steps 1 – 3 (SPEC §8.26, §8.27), which S8-20 previews and publishes. Evidences
 * only with „Ja“. A skipped step 3, or one without any assessed criterion, sends neither `scope`
 * nor `assessments`: the entry then has no assessment rows and shows `signals.fulfillment.none`
 * (R-VEN-04, owner decision S8-17 5 (a)).
 */
export function vendorStatement(input: StatementInput): VendorStatement {
  const assessments = input.criteriaSkipped ? [] : assessmentsToSend(input.assessments, input.criteria);
  return {
    productIdentity: input.identity,
    context: { appTypeIds: [...input.appTypeIds], useCaseTemplateIds: [...input.useCaseIds] },
    wasTested: input.tested,
    testEvidences: input.tested ? input.cards.map(evidenceOf) : [],
    ...(assessments.length > 0 ? { scope: { productPartIds: [...input.productPartIds] }, assessments } : {}),
  };
}
