// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input, model, signal } from '@angular/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { AssessmentInput, AssessmentLayout } from '@app/shared/components/assessment-input/assessment-input';
import { Notice } from '@app/shared/components/notice/notice';
import { AssessmentValue } from '@app/shared/components/rating-legend/rating-legend';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';

import { ASSESSMENT_NOTE_MAX_LENGTH, ContributionCriterion } from '../../models/experience-report';
import { criterionTitle, CriterionGroup, groupCriteria, matchesSearch, ReportAssessments } from './report-assessment-rules';

/** The announcement of the shown count, as on S11 and S34b (`common.results.shown`). */
const RESULTS_KEY = 'common.results.shown';
/** Handoff §3.4: counters are announced at most once per second, the newest count wins. */
const RESULTS_THROTTLE_MS = 1000;

let nextId = 0;

/**
 * The optional single-criteria assessment of S51 „Zusätzlich einzelne Kriterien einschätzen“
 * (SPEC R-CTR-03; Handoff §5.1 S51, §4.6): the requirement criteria the server offers for the
 * stated app types (SPEC §8.25), grouped by product part — „Allgemeine Kriterien“ first for the
 * criteria of no part (owner decision S8-16 5 (a)) — each group under an H2 (an H3 in S55 step 3,
 * below its step heading), and searchable.
 *
 * - `contribute.report.assessment.note` as an info notice above: the assessments are a list at the
 *   report, never counted (SIG-12, SIG-14). S55 step 3 has its own intro and passes no notice
 *   (`noteKey` null, S8-19).
 * - The search field `criteria.list.search` filters by number, title and plain-language title;
 *   the shown count is announced (`common.results.shown`, at most once a second), without a match
 *   `criteria.list.emptyFilter` shows.
 * - One K6 `pa-assessment-input` per criterion with only its allowed levels and „Nicht
 *   eingeschätzt“ (the default), radios from 600 px, the compact form below; no autosave — the
 *   choices live in `assessments` until the report is sent, also while the search hides them.
 *
 * @spec docs/SPEC_v2.md R-CTR-03, R-VEN-04, §8.25; docs/design_handoff_procureaccess_v1.md §4.6, §5.1 (S51, S55)
 * @invariants CAT-15, SIG-12, A11Y-01
 */
@Component({
  selector: 'pa-report-assessments',
  imports: [AssessmentInput, MatFormFieldModule, MatInputModule, Notice, TranslatePipe],
  templateUrl: './report-assessments.html',
  styleUrl: './report-assessments.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReportAssessmentList {
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly translate = inject(TranslateService);

  /** The offered criteria in catalog order (SPEC §8.25). */
  readonly criteria = input.required<readonly ContributionCriterion[]>();
  readonly layout = input<AssessmentLayout>('radios');
  /** The level of the group headings: 2 below S51's H1, 3 below the step heading of S55. */
  readonly headingLevel = input<2 | 3>(2);
  /** The info notice above the list; null for none (S55 step 3). */
  readonly noteKey = input<string | null>('contribute.report.assessment.note');
  /** The choices by criterion revision id; a criterion without an entry is „Nicht eingeschätzt“. */
  readonly assessments = model<ReportAssessments>(new Map());

  protected readonly noteMaxLength = ASSESSMENT_NOTE_MAX_LENGTH;
  protected readonly searchId = `pa-report-assessments-${nextId++}-search`;
  protected readonly search = signal('');
  protected readonly title = criterionTitle;

  protected readonly shown = computed(() => this.criteria().filter((criterion) => matchesSearch(criterion, this.search())));
  protected readonly groups = computed(() => groupCriteria(this.shown()));

  protected groupHeadingId(group: CriterionGroup): string {
    return `${this.searchId}-group-${group.id === '' ? 'general' : group.id}`;
  }

  protected valueOf(criterion: ContributionCriterion): AssessmentValue {
    return this.assessments().get(criterion.criterionRevisionId)?.value ?? 'unknown';
  }

  protected noteOf(criterion: ContributionCriterion): string {
    return this.assessments().get(criterion.criterionRevisionId)?.note ?? '';
  }

  protected valueChanged(criterion: ContributionCriterion, value: AssessmentValue): void {
    this.update(criterion, { value, note: this.noteOf(criterion) });
  }

  protected noteChanged(criterion: ContributionCriterion, note: string): void {
    this.update(criterion, { value: this.valueOf(criterion), note });
  }

  protected searched(text: string): void {
    this.search.set(text);
    const count = this.shown().length;
    void this.announcer.announce(pluralKey(this.translate, RESULTS_KEY, count), { count }, {
      throttleMs: RESULTS_THROTTLE_MS,
      throttleKey: RESULTS_KEY,
    });
  }

  private update(criterion: ContributionCriterion, draft: { value: AssessmentValue; note: string }): void {
    const next = new Map(this.assessments());
    if (draft.value === 'unknown' && draft.note === '') next.delete(criterion.criterionRevisionId);
    else next.set(criterion.criterionRevisionId, draft);
    this.assessments.set(next);
  }
}
