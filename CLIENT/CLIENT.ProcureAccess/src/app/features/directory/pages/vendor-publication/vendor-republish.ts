// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { FilterOptionsLayers, TestTypeOption } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { ContributorProfile, VENDOR_PROFILE_KINDS } from '@app/features/identity/models/contributor-profile';
import { TEST_PROCEDURES } from '@app/features/workspace/models/candidates';
import { EvidenceCard, KindChoice } from '@app/features/workspace/pages/candidate-detail/evidence/evidence-card';
import { ASSESSMENT_VALUES, AssessmentValue } from '@app/shared/components/rating-legend/rating-legend';
import { TestEvidenceSummary } from '@app/shared/components/signals/signals';
import { formatGermanDate } from '@app/shared/date/german-date';

import { ReportAssessmentDraft } from '../../components/report-assessments/report-assessment-rules';
import { ContributionCriterion } from '../../models/experience-report';
import { EntryAssessment, EntryDetail } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { FixedProduct, FixedProfile, VendorDraft } from './vendor-draft';
import { availableIds, filterOptionsFor, productPartSelection, scopeCriteria } from './vendor-publication-rules';

// The update mode of S55 (SPEC R-VEN-07, S8-20): „Neues Prüfergebnis veröffentlichen“ on S53 opens
// S55 for an entry with everything prefilled except the consent, the profile fixed. The source is
// the current version as the entry detail shows it (SPEC §8.16; S8-17 P2) — a version stores no
// product parts and names a procedure by its catalog name, so both are found again here.

/** What the update mode prefills: the current version of the entry, read again for the active release. */
export interface VendorUpdate {
  entryId: string;
  product: FixedProduct;
  profile: FixedProfile;
  /** The filter options under the entry's use cases (the exclusions step 1 shows). */
  options: FilterOptionsLayers;
  useCaseIds: string[];
  appTypeIds: string[];
  wasTested: boolean;
  evidences: TestEvidenceSummary[];
  /** The parts of the stored criteria; empty for a version without assessments. */
  productPartIds: string[];
  /** The scope of those parts; null for a version without assessments (step 3 reads it on opening). */
  criteria: ContributionCriterion[] | null;
  assessments: Map<number, ReportAssessmentDraft>;
}

/** A level of the scale: what K6 can show again. „Nicht eingeschätzt“ and „Damals nicht im Katalog“ are no choice. */
function isLevel(value: EntryAssessment['value']): value is Exclude<AssessmentValue, 'unknown'> {
  return value !== 'unknown' && value !== 'notCovered' && (ASSESSMENT_VALUES as readonly string[]).includes(value);
}

/**
 * The profile the entry was published under, among the user's own: K3 names it by display name
 * and kind (no id, PRV-04), and a display name belongs to one profile only (SPEC §8.18). None for
 * the entry of another account.
 */
export function profileOfEntry(entry: EntryDetail['entry'], mine: readonly ContributorProfile[]): FixedProfile | null {
  const profile = mine.find(
    (candidate) =>
      VENDOR_PROFILE_KINDS.includes(candidate.kind) &&
      candidate.kind === entry.contributor.kind &&
      candidate.displayName === entry.contributor.displayName,
  );
  return profile === undefined ? null : { id: profile.id, displayName: profile.displayName };
}

/**
 * The scope of the stored assessments under the active release: the parts whose criteria the
 * version holds (with the parts that are always selected), the criteria of these parts and the
 * levels stated for them that the criterion still allows. A part that was chosen without a
 * criterion for the app types is not found again — it changes nothing in the scope (S8-17 P2).
 */
export function storedScope(
  answer: Parameters<typeof scopeCriteria>[0],
  parts: Parameters<typeof scopeCriteria>[1],
  stored: readonly EntryAssessment[],
): Pick<VendorUpdate, 'productPartIds' | 'criteria' | 'assessments'> {
  const all = scopeCriteria(answer, parts);
  const storedIds = new Set(stored.map((row) => row.criterionRevisionId));
  const storedParts = all.filter((criterion) => storedIds.has(criterion.criterionRevisionId) && criterion.productPart !== null).map((criterion) => criterion.productPart!.id);
  const productPartIds = productPartSelection([...new Set(storedParts)], parts);
  const criteria = all.filter((criterion) => criterion.productPart === null || productPartIds.includes(criterion.productPart.id));
  const assessments = new Map<number, ReportAssessmentDraft>();
  for (const row of stored) {
    if (!isLevel(row.value)) continue;
    const criterion = criteria.find((candidate) => candidate.criterionRevisionId === row.criterionRevisionId);
    if (criterion === undefined || !criterion.allowedValues.includes(row.value)) continue;
    assessments.set(row.criterionRevisionId, { value: row.value, note: row.note ?? '' });
  }
  return { productPartIds, criteria, assessments };
}

/**
 * Reads what the update mode prefills (SPEC §8.16, §8.15, §8.1, §8.2): the entry, its product's
 * website, the filter options under its use cases and, with assessments, the scope of its parts.
 * Null when S55 cannot update the entry: no test result of the vendor side, or not published under
 * one of the user's profiles. A withdrawn or unknown entry answers 404, which the caller shows as
 * „not found“ (R-VEN-07: a withdrawn entry is not offered).
 */
export async function loadVendorUpdate(
  directory: DirectoryApiService,
  catalog: CatalogApiService,
  entryId: string,
  mine: readonly ContributorProfile[],
  active: FilterOptionsLayers,
): Promise<VendorUpdate | null> {
  const detail = await directory.entry(entryId);
  const entry = detail.entry;
  if (entry.originKind !== 'vendorPublication') return null;
  const profile = profileOfEntry(entry, mine);
  if (profile === null) return null;

  // Use cases the active release still has; app types it still offers under them
  const useCaseIds = (entry.context?.useCases ?? []).map((useCase) => useCase.id).filter((id) => active.useCases.some((option) => option.id === id));
  const [product, options] = await Promise.all([directory.product(detail.product.id), filterOptionsFor(catalog, useCaseIds, [])]);
  const appTypeIds = availableIds((entry.context?.appTypes ?? []).map((appType) => appType.id), options.appTypes);

  let scope: Pick<VendorUpdate, 'productPartIds' | 'criteria' | 'assessments'> = { productPartIds: [], criteria: null, assessments: new Map() };
  if (detail.assessments !== null && appTypeIds.length > 0) {
    const parts = (await filterOptionsFor(catalog, useCaseIds, appTypeIds)).productParts;
    const offered = parts.filter((part) => part.alwaysSelected || part.excludedBy.length === 0).map((part) => part.id);
    const answer = await catalog.getCriteria({ appTypeIds, productPartIds: offered, testTypeIds: [] }, undefined, []);
    scope = storedScope(answer, parts, detail.assessments);
  }

  return {
    entryId,
    product: { id: product.id, name: product.name, vendor: product.vendor, websiteUrl: product.websiteUrl },
    profile,
    options,
    useCaseIds,
    appTypeIds,
    wasTested: entry.wasTested,
    evidences: entry.documentation.testEvidences,
    ...scope,
  };
}

/** „Art der Prüfung“ of a published evidence: a procedure by its catalog name, none when the release no longer names it. */
function kindOf(evidence: TestEvidenceSummary, testTypes: readonly TestTypeOption[]): KindChoice {
  if (evidence.kind !== 'procedure') return evidence.kind;
  const id = testTypes.find((testType) => testType.name === evidence.testType)?.id;
  return id !== undefined && (TEST_PROCEDURES as readonly string[]).includes(id) ? (id as KindChoice) : '';
}

/** One card of step 2 with a published evidence (SPEC §8.15 `documentation.testEvidences[]`). */
export function cardOf(card: EvidenceCard, evidence: TestEvidenceSummary, testTypes: readonly TestTypeOption[]): EvidenceCard {
  card.kind.setValue(kindOf(evidence, testTypes));
  card.otherName.setValue(evidence.kind === 'other' ? (evidence.testType ?? '') : '');
  card.testedBy.setValue(evidence.testedBy ?? '');
  card.testDate.setValue(evidence.testDate === null ? '' : formatGermanDate(evidence.testDate));
  card.testedVersion.setValue(evidence.testedVersion ?? '');
  card.evidenceUrl.setValue(evidence.evidenceUrl ?? '');
  return card;
}

/**
 * Fills the draft with the current version: steps 1 – 3 prefilled, the product and the profile
 * fixed, the consent of step 4 left empty (R-VEN-07, PUB-05).
 */
export function prefillDraft(draft: VendorDraft, update: VendorUpdate): void {
  draft.entryId.set(update.entryId);
  draft.fixedProduct.set(update.product);
  draft.fixedProfile.set(update.profile);
  draft.profileId.set(update.profile.id);
  draft.name.setValue(update.product.name);
  draft.options.set(update.options);
  draft.useCases.set(update.useCaseIds);
  draft.appTypes.set(update.appTypeIds);
  draft.tested.setValue(update.wasTested ? 'yes' : 'no');
  if (update.wasTested) {
    const cards = update.evidences.map((evidence) => cardOf(draft.newCard(), evidence, update.options.testTypes));
    draft.cards.set(cards.length > 0 ? cards : [draft.newCard()]);
  }
  draft.productParts.set(update.productPartIds);
  draft.criteria.set(update.criteria);
  draft.assessments.set(update.assessments);
}
