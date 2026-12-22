// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { computed, signal } from '@angular/core';
import { AbstractControl, FormControl, ValidationErrors, ValidatorFn } from '@angular/forms';

import { FilterOptionsLayers } from '@app/features/configurator/models/filter-options';
import { EvidenceCard } from '@app/features/workspace/pages/candidate-detail/evidence/evidence-card';
import { parseGermanDate, todayIsoDate } from '@app/shared/date/german-date';

import { ReportAssessments } from '../../components/report-assessments/report-assessment-rules';
import { ProductIdentityMatch } from '../../models/directory';
import { ContributionCriterion } from '../../models/experience-report';

import {
  VENDOR_CONSENT_LIMITS,
  VENDOR_PRODUCT_LIMITS,
  VendorConsent,
  VendorPreviewRequest,
  VendorProductIdentity,
  VendorPublicationRequest,
  VendorStatement,
} from '../../models/vendor-publication';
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

/** „TT.MM.JJJJ“, a day that exists and not after today, as the test date of step 2 (the server checks 🔧 `App:TimeZone`). */
function pastDay(control: AbstractControl<string>): ValidationErrors | null {
  if (control.value.trim().length === 0) return { required: true };
  const day = parseGermanDate(control.value);
  if (day === null) return { date: true };
  return day > todayIsoDate() ? { dateFuture: true } : null;
}

/** The product of the update mode (R-VEN-07): the entry keeps it, so step 1 shows it as text. */
export interface FixedProduct {
  id: string;
  name: string;
  vendor: string | null;
  websiteUrl: string | null;
}

/** The profile of the update mode: the one of the first publication, never another (PUB-15). */
export interface FixedProfile {
  id: string;
  displayName: string;
}

/** „Wurde das Produkt auf Barrierefreiheit geprüft?“ — no „Nicht bekannt“ on the vendor side (Figma S55-2). */
export type TestedChoice = 'yes' | 'no';

/**
 * The draft of S55 (R-VEN-01 – R-VEN-07): everything the five steps gather, one instance per page,
 * shared by the step components and sent by step 5 (S8-20). It lives in memory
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
  /** The server's 🔧 limit on the evidences of one publication (SPEC §7.2; S9-06); set by the page's load. */
  readonly maxEvidences = signal<number | null>(null);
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

  // Step 4 „Zustimmung“ ⚖️ (R-VEN-05): never prefilled, not even in the update mode (PUB-05)
  readonly givenBy = new FormControl('', { nonNullable: true, validators: [required, maxLength(VENDOR_CONSENT_LIMITS.givenBy)] });
  readonly onBehalfOf = new FormControl('', { nonNullable: true, validators: [required, maxLength(VENDOR_CONSENT_LIMITS.onBehalfOf)] });
  readonly consentedAt = new FormControl('', { nonNullable: true, validators: [pastDay] });
  readonly evidenceNote = new FormControl('', { nonNullable: true, validators: [maxLength(VENDOR_CONSENT_LIMITS.evidenceNote)] });
  readonly confirmed = new FormControl(false, { nonNullable: true, validators: [(control: AbstractControl<boolean>) => (control.value ? null : { required: true })] });

  // Step 5 „Vorschau und Veröffentlichen“ (R-VEN-06): the profile — chosen there, created in the
  // gate (R-VEN-01) or, in the update mode, the entry's (PUB-15)
  readonly profileId = signal<string | null>(null);
  /** One id per page (PUB-06): a send again — after a failure, a double click — publishes once. */
  clientRequestId = crypto.randomUUID();

  // The update mode (R-VEN-07): the entry, its product and its profile are fixed
  readonly entryId = signal<string | null>(null);
  readonly fixedProduct = signal<FixedProduct | null>(null);
  readonly fixedProfile = signal<FixedProfile | null>(null);

  /** A new evidence card; its key stays for the card's life, so its ids do not change. */
  newCard(): EvidenceCard {
    return new EvidenceCard(`vendor-${this.nextCardKey++}`);
  }

  /** The product as the publication names it (SPEC §8.26); only valid once step 1 was checked. */
  identity(): VendorProductIdentity {
    // The update mode: the server reads no product (SPEC §8.26); the entry's is named all the same
    const fixed = this.fixedProduct();
    if (fixed !== null) return { softwareProductId: fixed.id };
    const match = this.chosenMatch();
    if (match !== null) return { softwareProductId: match.id };
    const website = this.website.value.trim();
    return { name: this.name.value.trim(), vendor: this.vendor.value.trim(), ...(website === '' ? {} : { website }) };
  }

  /** The product's name as step 1 holds it: the entry's, the chosen match's or the typed one. */
  productName(): string {
    return this.fixedProduct()?.name ?? this.chosenMatch()?.name ?? this.name.value.trim();
  }

  /** The statement of steps 1 – 3, which step 5 previews and publishes. */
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

  /** The body of the preview (SPEC §8.27); only valid with a profile and once steps 1 – 3 were checked. */
  previewRequest(): VendorPreviewRequest {
    return { contributorProfileId: this.profileId() ?? '', ...this.statement() };
  }

  /** The consent of step 4 (SPEC §8.26); only valid once step 4 was checked. */
  consent(): VendorConsent {
    const note = this.evidenceNote.value.trim();
    return {
      givenBy: this.givenBy.value.trim(),
      onBehalfOf: this.onBehalfOf.value.trim(),
      consentedAt: parseGermanDate(this.consentedAt.value) ?? '',
      ...(note === '' ? {} : { evidenceNote: note }),
      confirmed: true,
    };
  }

  /** The body of the publication or the republication (SPEC §8.26). */
  publicationRequest(): VendorPublicationRequest {
    return { ...this.previewRequest(), clientRequestId: this.clientRequestId, consent: this.consent() };
  }
}
