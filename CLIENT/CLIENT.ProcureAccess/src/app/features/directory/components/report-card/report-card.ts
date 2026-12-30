// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { ReportAction } from '@app/features/moderation/components/report-action/report-action';
import { ReportedEntry } from '@app/features/moderation/models/report';
import { Notice } from '@app/shared/components/notice/notice';
import { SourceLabel } from '@app/shared/components/signals/source-label/source-label';
import { injectServerDay } from '@app/shared/date/server-day';

import { ExperienceReport } from '../../models/product-page';
import { contextLine } from '../entry-context';

let nextId = 0;

/**
 * `pa-report-card` — one experience report on S41, under „Erfahrungsberichte“ only, never as a
 * `pa-entry-row` (E13; Handoff §5.2 S41, UX copy §5.10). Part of the S41 frames, no Figma
 * component of its own.
 *
 * - `<article>` named by its K3 label, which is its heading (H4 under the H3 „Erfahrungsberichte“).
 * - `contribute.report.typeNote` **instead of K4**: a report claims no test (SIG-12). **No K1, no
 *   counts**, no documentation signal (SIG-14, ARCHITECTURE C33).
 * - „Veröffentlicht am …“ with „genutzte Version …“ when stated (`directory.product.reports.version`,
 *   UX copy U198), the context line with app types only (`.contributorDeclared`, D5), the
 *   staleness note like an entry (R-ENT-07), „Genutzte Hilfsmittel: …“ when stated
 *   (`directory.product.reports.at`), then the narrative — gone once the consent was withdrawn (C56).
 * - With assessed criteria the disclosure `directory.product.reports.assessment` („Eingeschätzte
 *   Kriterien anzeigen (n)“, `aria-expanded`) shows a plain `<dl>`: the criterion as term, its level
 *   (`assessment.value.*`) and the note as descriptions (`directory.product.reports.assessment.list`
 *   split into term and value like K1, owner decision S6-16 D7 (a)). A list, never a count per level.
 * - With `product`, the name of the product the page shows, „Eintrag melden“ at the end
 *   (`pa-report-action`, R-MOD-01; S9-14), described by the card's publisher line.
 *
 * @spec docs/SPEC_v2.md R-ENT-06, R-ENT-07, R-ENT-08; docs/design_handoff_procureaccess_v1.md §5.2 (S41)
 * @invariants SIG-12, SIG-14, SIG-06
 */
@Component({
  selector: 'pa-report-card',
  imports: [MatButtonModule, TranslatePipe, Notice, ReportAction, SourceLabel],
  templateUrl: './report-card.html',
  styleUrl: './report-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'pa-report-card' },
})
export class ReportCard {
  readonly report = input.required<ExperienceReport>();
  /** The level of the card's heading, the K3 label: 4 under „Erfahrungsberichte“ (H3). */
  readonly headingLevel = input<3 | 4>(4);
  /** The product's name, for S90; without it the card offers no „Eintrag melden“. */
  readonly product = input<string | null>(null);

  private readonly translate = inject(TranslateService);
  private readonly publishedDay = injectServerDay();

  protected readonly expanded = signal(false);
  protected readonly sourceId = `pa-report-card-${nextId}-source`;
  protected readonly panelId = `pa-report-card-${nextId++}-assessments`;
  protected readonly published = computed(() => this.publishedDay(this.report().publishedAt));
  protected readonly context = computed(() => contextLine(this.translate, this.report().context));

  /** What „Eintrag melden“ reports; null where the card offers no report. */
  protected readonly reported = computed<ReportedEntry | null>(() => {
    const product = this.product();
    if (product === null) return null;
    const { id, version, publishedAt, contributor } = this.report();
    return { kind: 'entry', id, version, publishedAt, displayName: contributor.displayName, product };
  });

  protected toggle(): void {
    this.expanded.update((expanded) => !expanded);
  }
}
