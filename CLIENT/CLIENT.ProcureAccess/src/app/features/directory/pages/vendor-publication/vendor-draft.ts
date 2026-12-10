// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { computed, signal } from '@angular/core';
import { AbstractControl, FormControl, ValidationErrors, ValidatorFn } from '@angular/forms';

import { FilterOptionsLayers } from '@app/features/configurator/models/filter-options';
import { EvidenceCard } from '@app/features/workspace/pages/candidate-detail/evidence/evidence-card';

import { ReportAssessments } from '../../components/report-assessments/report-assessment-rules';
import { ProductIdentityMatch } from '../../models/directory';
import { ContributionCriterion } from '../../models/experience-report';
import { VENDOR_PRODUCT_LIMITS, VendorProductIdentity, VendorStatement } from '../../models/vendor-publication';
import { NEW_PRODUCT, vendorStatement } from './vendor-publication-rules';

function required(control: AbstractControl<string>): ValidationErrors | null {
  return control.value.trim().length === 0 ? { required: true } : null;
}

function maxLength(max: number): ValidatorFn {
  return (control: AbstractControl<string>) => (control.value.trim().length > max ? { maxlength: true } : null);
}

/** An address that starts with https:// (SPEC §7.2), as S33 and S52 check it. */
function httpsAddress(control: AbstractControl<string>): ValidationErrors | null {
  const value = control.value.trim();
  if (value.length === 0) return null;
  try {
    return new URL(value).protocol === 'https:' && /^https:\/\//i.test(value) ? null : { url: true };
  } catch {
    return { url: true };
  }
}

/** „Wurde das Produkt auf Barrierefreiheit geprüft?“ — no „Nicht bekannt“ on the vendor side (Figma S55-2). */
export type TestedChoice = 'yes' | 'no';

/**
 * The draft of S55 (R-VEN-01 – R-VEN-04): everything steps 1 – 3 gather, one instance per page,
 * shared by the three step components and read by the publication of S8-20. It lives in memory
 * only — never in browser storage (R-SET-02) — and is kept while the user moves between the steps;
 * a new page (a reload, another visit) starts empty.
 */
export class VendorDraft {
  // Step 1 „Produkt“ (R-VEN-02)
  readonly name = new FormControl('', { nonNullable: true, validators: [required, maxLength(VENDOR_PRODUCT_LIMITS.name)] });
  /** The identity matches of the shared resolver for {@link matchedName} (SPEC §8.22). */
  readonly matches = signal<readonly ProductIdentityMatch[]>([]);
  /** The trimmed name the matches were read for; null before the first read. */
  matchedName: string | null = null;
  /** The chosen match's id or {@link NEW_PRODUCT}; null while nothing is chosen. */
  readonly product = signal<string | null>(null);
  /** The chosen product of the directory, whose stored vendor and website stay (S8-17 P4). */
  readonly chosenMatch = computed(() => this.matches().find((match) => match.id === this.product()) ?? null);
  /** A new product: no match is offered, or „Keines davon“ is chosen. */
  readonly isNew = computed(() => this.matches().length === 0 || this.product() === NEW_PRODUCT);
  /** Required for a new product only; a product of the directory keeps its stored vendor. */
  readonly vendor = new FormControl('', {
    nonNullable: true,
    validators: [(control: AbstractControl<string>) => (this.isNew() ? required(control) : null), maxLength(VENDOR_PRODUCT_LIMITS.vendor)],
  });
  readonly website = new FormControl('', { nonNullable: true, validators: [httpsAddress, maxLength(VENDOR_PRODUCT_LIMITS.website)] });
  readonly useCases = signal<readonly string[]>([]);
  readonly appTypes = signal<readonly string[]>([]);
  /** The filter options under the chosen use cases (one answer per use case, merged); set by the page's load. */
  readonly options = signal<FilterOptionsLayers | null>(null);

  // Step 2 „Prüfung“ (R-VEN-03)
  readonly tested = new FormControl<TestedChoice | null>(null);
  readonly cards = signal<readonly EvidenceCard[]>([]);
  private nextCardKey = 0;

  // Step 3 „Kriterien (optional)“ (R-VEN-04)
  /** The product-part options under the stated app types and use cases; null before step 3 read them. */
  readonly partOptions = signal<FilterOptionsLayers['productParts'] | null>(null);
  readonly productParts = signal<readonly string[]>([]);
  /** The criteria K6 offers for app types and product parts; null before they were read. */
  readonly criteria = signal<readonly ContributionCriterion[] | null>(null);
  readonly assessments = signal<ReportAssessments>(new Map());
  /** „Ohne Kriterien weiter“: nothing of step 3 is sent, though the inputs stay for a return. */
  readonly criteriaSkipped = signal(false);

  // Step 5 (S8-20): the profile, here only when the page had to create one first (R-VEN-01)
  readonly profileId = signal<string | null>(null);

  /** A new evidence card; its key stays for the card's life, so its ids do not change. */
  newCard(): EvidenceCard {
    return new EvidenceCard(`vendor-${this.nextCardKey++}`);
  }

  /** The product as the publication names it (SPEC §8.26); only valid once step 1 was checked. */
  identity(): VendorProductIdentity {
    const match = this.chosenMatch();
    if (match !== null) return { softwareProductId: match.id };
    const website = this.website.value.trim();
    return { name: this.name.value.trim(), vendor: this.vendor.value.trim(), ...(website === '' ? {} : { website }) };
  }

  /** The statement of steps 1 – 3, which S8-20 previews and publishes. */
  statement(): VendorStatement {
    return vendorStatement({
      identity: this.identity(),
      appTypeIds: this.appTypes(),
      useCaseIds: this.useCases(),
      tested: this.tested.value === 'yes',
      cards: this.cards(),
      criteriaSkipped: this.criteriaSkipped(),
      productPartIds: this.productParts(),
      criteria: this.criteria() ?? [],
      assessments: this.assessments(),
    });
  }
}
