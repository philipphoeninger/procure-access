// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, input, signal } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ErrorSummaryItem } from '@app/core/errors/error-summary-item';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { FilterOptionCheckbox } from '@app/features/configurator/components/filter-option/filter-option';
import { FilterOptionsLayers } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { exclusionReasonLines, ReasonLine } from '@app/features/configurator/state/selection-rules';
import { injectWideLayout } from '@app/layout/shell/wide-layout';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';

import { hasTooLongNote, keptAssessments, ReportAssessments } from '../../../components/report-assessments/report-assessment-rules';
import { ReportAssessmentList } from '../../../components/report-assessments/report-assessments';
import { ASSESSMENT_NOTE_MAX_LENGTH } from '../../../models/experience-report';
import { VendorDraft } from '../vendor-draft';
import { filterOptionsFor, productPartSelection, scopeCriteria } from '../vendor-publication-rules';

/** The announcement of the offered count after the product parts changed, as S51 and the list's search. */
const RESULTS_KEY = 'common.results.shown';
const RESULTS_THROTTLE_MS = 1000;

/**
 * Step 3 „Kriterien (optional)“ of S55 (SPEC R-VEN-04; Handoff §5.1 S55, §5.3 — no Figma frame):
 *
 * - The product parts as S10 step 3 offers them (`criteria.select.step3.question` as the legend,
 *   its hint, Basisfunktionalität always selected and locked; owner decision S8-19 5 (a)), with the
 *   exclusions of the stated app types and use cases; a chosen part that became excluded is dropped.
 * - Below, K6 per criterion (`pa-report-assessments` of S51 without its report notice, groups as
 *   H3): the requirement criteria of the catalog for the app types of step 1 and the chosen parts
 *   (`GET /catalog/criteria`, the scope the publication checks, CAT-15), each with its allowed
 *   levels and „Nicht eingeschätzt“; read again when the parts change, the count announced. An
 *   assessment of a criterion still offered keeps its note and its level while still allowed.
 * - „Ohne Kriterien weiter“ (the page's action) sends no assessments and no product parts; the
 *   inputs stay in the draft for a return (R-VEN-04, D2).
 *
 * The Basisfunktionalität is always among the parts, so assessments never go without product parts
 * (the 422 of PUB-14 cannot come from this step).
 *
 * @spec docs/SPEC_v2.md R-VEN-04, §8.1, §8.2, §8.26; docs/design_handoff_procureaccess_v1.md §4.6, §5.1 (S55), §5.3
 * @invariants CAT-15, CAT-17, CFG-02, SIG-12, A11Y-01
 */
@Component({
  selector: 'pa-vendor-criteria-step',
  imports: [ErrorSummary, FilterOptionCheckbox, ReportAssessmentList, TranslatePipe],
  templateUrl: './vendor-criteria-step.html',
  styleUrl: './vendor-step.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VendorCriteriaStep {
  private readonly catalog = inject(CatalogApiService);
  private readonly store = inject(ProcureAccessStore);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly translate = inject(TranslateService);
  private readonly document = inject(DOCUMENT);
  private destroyed = false;

  readonly draft = input.required<VendorDraft>();

  private readonly wide = injectWideLayout();
  protected readonly layout = computed(() => (this.wide() ? 'radios' : 'compact'));
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  protected readonly parts = computed(() => this.draft().partOptions() ?? []);
  /** Joins several names in a reason line („A oder B“), as S10. */
  private readonly names = new Intl.ListFormat(this.document.documentElement.lang || 'de', { type: 'disjunction' });
  protected readonly reasons = computed(() => {
    const join = (names: string[]) => this.names.format(names);
    return new Map<string, ReasonLine[]>(this.parts().map((option) => [option.id, exclusionReasonLines(option, join)]));
  });

  protected readonly ids = { hint: 'pa-vendor-parts-hint' };

  private readNumber = 0;

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  /**
   * The page opens step 3: the parts and criteria are read for the app types and use cases step 1
   * holds now. The component lives as long as the page (projected into its `cdk-step`), so this is
   * the moment, not its creation.
   */
  open(): Promise<void> {
    return this.readScope();
  }

  protected partChecked(id: string): boolean {
    return this.draft().productParts().includes(id);
  }

  protected togglePart(id: string): void {
    const draft = this.draft();
    const part = this.parts().find((option) => option.id === id);
    if (part === undefined || part.alwaysSelected || part.excludedBy.length > 0) return;
    const chosen = draft.productParts();
    draft.productParts.set(productPartSelection(chosen.includes(id) ? chosen.filter((other) => other !== id) : [...chosen, id], this.parts()));
    void this.readCriteria(true);
  }

  protected assessmentsChanged(assessments: ReportAssessments): void {
    this.draft().assessments.set(assessments);
  }

  /** „Weiter“ of step 3: only the notes can be too long. Returns the lines of the error summary. */
  check(): Promise<ErrorSummaryItem[]> {
    const assessments = this.draft().assessments();
    const lines: ErrorSummaryItem[] = [];
    if (hasTooLongNote(assessments, ASSESSMENT_NOTE_MAX_LENGTH)) {
      // K6 shows the error at its note field once it was left (Handoff §4.6)
      const current = Math.max(0, ...[...assessments.values()].map((draft) => draft.note.trim().length));
      lines.push({ message: { key: 'errors.field.maxLength', params: { max: ASSESSMENT_NOTE_MAX_LENGTH, current } } });
    }
    this.summary.set(lines);
    return Promise.resolve(lines);
  }

  /**
   * Reads the product parts with their exclusions under the stated app types — once per use case,
   * merged, as step 1 — then the criteria of the scope.
   */
  private async readScope(): Promise<void> {
    const draft = this.draft();
    const number = ++this.readNumber;
    const useCases = draft.useCases();
    this.store.incrementLoadingCount();
    let parts: FilterOptionsLayers['productParts'];
    try {
      parts = (await filterOptionsFor(this.catalog, useCases, draft.appTypes())).productParts;
    } catch {
      return; // the error interceptor shows the failure; the step keeps what it showed
    } finally {
      this.store.decrementLoadingCount();
    }
    if (this.destroyed || number !== this.readNumber) return;
    draft.partOptions.set(parts);
    draft.productParts.set(productPartSelection(draft.productParts(), parts));
    await this.readCriteria(false);
  }

  /** Reads the criteria of the scope (SPEC §8.2); an answer for parts chosen meanwhile is dropped. */
  private async readCriteria(announce: boolean): Promise<void> {
    const draft = this.draft();
    const number = ++this.readNumber;
    const parts = draft.partOptions() ?? [];
    this.store.incrementLoadingCount();
    try {
      // Without a use case: the scope does not depend on it, and the server resolves it the same way (S8-17 F4)
      const answer = await this.catalog.getCriteria(
        { appTypeIds: [...draft.appTypes()], productPartIds: [...draft.productParts()], testTypeIds: [] },
        undefined,
        [],
      );
      if (this.destroyed || number !== this.readNumber) return;
      const criteria = scopeCriteria(answer, parts);
      draft.criteria.set(criteria);
      draft.assessments.set(keptAssessments(draft.assessments(), criteria));
      if (announce) {
        const count = criteria.length;
        void this.announcer.announce(pluralKey(this.translate, RESULTS_KEY, count), { count }, {
          throttleMs: RESULTS_THROTTLE_MS,
          throttleKey: RESULTS_KEY,
        });
      }
    } catch {
      // The error interceptor shows the failure; the list keeps what it showed
    } finally {
      this.store.decrementLoadingCount();
    }
  }
}
