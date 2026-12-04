// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input, linkedSignal } from '@angular/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { injectWideLayout } from '@app/layout/shell/wide-layout';
import { ASSESSMENT_VALUES, RatingLegend } from '@app/shared/components/rating-legend/rating-legend';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';

import { ENTRY_ASSESSMENTS_FRAGMENT } from '../../models/directory';
import { DirectoryComparison, EntryAssessment, EntryAssessmentValue } from '../../models/product-page';

/** „Alle Einschätzungen“, or one value of the table. */
export type EntryAssessmentFilter = 'all' | EntryAssessmentValue;

/** The announcement of the filter's count, as on S11 and S34b (`common.results.shown`). */
const RESULTS_KEY = 'common.results.shown';

/** Handoff §3.4: counters are announced at most once per second, the newest count wins. */
const RESULTS_THROTTLE_MS = 1000;

/**
 * The options of „Anzeigen“: every level of the scale and „Nicht eingeschätzt“ in scale order, with
 * a compared list „Damals nicht im Katalog“ too (owner decision S7-29 D3 (a), as the frame) —
 * offered also when no row has the value, so the options never depend on the entry.
 */
export function assessmentFilters(compared: boolean): readonly EntryAssessmentFilter[] {
  return ['all', ...ASSESSMENT_VALUES, ...(compared ? (['notCovered'] as const) : [])];
}

/** The rows a filter shows, in the order the server sent them (catalog order); never re-sorted. */
export function filterAssessments(rows: readonly EntryAssessment[], filter: EntryAssessmentFilter): readonly EntryAssessment[] {
  return filter === 'all' ? rows : rows.filter((row) => row.value === filter);
}

/**
 * `pa-entry-assessments` — the section „Einschätzung je Kriterium“ of S42 (R-ENT-09; Handoff §5.2
 * S42, §2.6; Figma `2054:2542`, 360 px `2132:3382`).
 *
 * - `<section>` named by its H2 `directory.entry.assessments.title`, whose id is the fragment
 *   `#einschaetzung-je-kriterium` that `signals.fulfillment.details` leads to. Then the intro
 *   `directory.entry.assessments.intro` with the entry's release, and with a compared list the line
 *   `signals.fulfillment.title.config` „Abgleich mit Ihrer Kriterienliste „{{name}}““ (owner
 *   decision S7-29 D2 (a)): the table then holds the list's criteria only.
 * - `pa-rating-legend` once, collapsed (Handoff §4.11), then the select „Anzeigen“ (D3 (a)); a
 *   change announces `common.results.shown` with the count (throttled), and without a row
 *   `criteria.list.emptyFilter` stands in place of the table (U187, as S34b).
 * - From 600 px a `mat-table` with the columns Kriterium / Einschätzung / Begründung, named by the
 *   H2 and described by the intro (the intro stays a paragraph above legend and select, as the
 *   frame shows, so it is not the `<caption>`); below 600 px a `<ul>`: per criterion an H3 and a
 *   `<dl>` „Einschätzung“, „Begründung“ — an empty rationale is an empty cell in the table and left
 *   out in the list (Handoff §2.6).
 * - Rows in catalog order as sent, never sortable by assessment (D3). A row `notCovered`
 *   („Damals nicht im Katalog“, only with a compared list) has the rationale
 *   `directory.entry.notCovered.rationale` (CAT-04).
 *
 * @spec docs/SPEC_v2.md R-ENT-09; docs/design_handoff_procureaccess_v1.md §5.2 (S42), §2.6
 * @invariants CAT-04, SIG-02, SIG-08
 */
@Component({
  selector: 'pa-entry-assessments',
  imports: [MatFormFieldModule, MatSelectModule, MatTableModule, RatingLegend, TranslatePipe],
  templateUrl: './entry-assessments.html',
  styleUrl: './entry-assessments.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EntryAssessments {
  /** The rows of the table in catalog order (SPEC §8.16). */
  readonly assessments = input.required<readonly EntryAssessment[]>();
  /** The catalog release the entry was assessed under. */
  readonly release = input.required<string>();
  /** The compared list; null for the public view. */
  readonly comparison = input<DirectoryComparison | null>(null);

  private readonly announcer = inject(A11yAnnouncerService);
  private readonly translate = inject(TranslateService);

  protected readonly wide = injectWideLayout();
  protected readonly headingId = ENTRY_ASSESSMENTS_FRAGMENT;
  protected readonly introId = `${ENTRY_ASSESSMENTS_FRAGMENT}-intro`;
  protected readonly comparedId = `${ENTRY_ASSESSMENTS_FRAGMENT}-compared`;
  protected readonly columns = ['criterion', 'assessment', 'rationale'];

  protected readonly filters = computed(() => assessmentFilters(this.comparison() !== null));
  /** Back to „Alle Einschätzungen“ whenever other rows arrive (another version, another list). */
  protected readonly filter = linkedSignal<readonly EntryAssessment[], EntryAssessmentFilter>({
    source: this.assessments,
    computation: () => 'all',
  });
  protected readonly shown = computed(() => filterAssessments(this.assessments(), this.filter()));
  protected readonly describedBy = computed(() => (this.comparison() === null ? this.introId : `${this.introId} ${this.comparedId}`));

  /** The name of an option and of a value in the table. */
  protected valueKey(value: EntryAssessmentFilter): string {
    switch (value) {
      case 'all':
        return 'directory.entry.assessments.filter.all';
      case 'notCovered':
        return 'signals.fulfillment.notCovered.term';
      default:
        return `assessment.value.${value}`;
    }
  }

  /** The plain-language title where the catalog has one, as on the report card. */
  protected criterionTitle(row: EntryAssessment): string {
    return row.plainLanguageTitle ?? row.title;
  }

  /** The publisher's rationale; the fixed text for „Damals nicht im Katalog“; else empty. */
  protected rationale(row: EntryAssessment): string {
    return row.value === 'notCovered' ? (this.translate.instant('directory.entry.notCovered.rationale') as string) : (row.note ?? '');
  }

  protected chooseFilter(filter: EntryAssessmentFilter): void {
    this.filter.set(filter);
    const count = this.shown().length;
    void this.announcer.announce(pluralKey(this.translate, RESULTS_KEY, count), { count }, { throttleMs: RESULTS_THROTTLE_MS, throttleKey: RESULTS_KEY });
  }
}
