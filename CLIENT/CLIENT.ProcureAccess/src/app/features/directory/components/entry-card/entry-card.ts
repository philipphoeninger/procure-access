// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { Notice } from '@app/shared/components/notice/notice';
import { DocumentationSignal } from '@app/shared/components/signals/documentation-signal/documentation-signal';
import { FulfillmentBreakdown, FulfillmentDetailsLink } from '@app/shared/components/signals/fulfillment-breakdown/fulfillment-breakdown';
import { SourceLabel } from '@app/shared/components/signals/source-label/source-label';
import { TestedStatus } from '@app/shared/components/signals/tested-status/tested-status';
import { injectPublishedDay } from '@app/shared/date/published-day';

import { ENTRY_ASSESSMENTS_FRAGMENT, entryPath } from '../../models/directory';
import { DirectoryComparison, DirectoryEntry } from '../../models/product-page';
import { contextLine } from '../entry-context';

let nextId = 0;

/**
 * `pa-entry-card` — one test-result entry in full (Handoff §4.8): on S41 the card a
 * `pa-entry-row` expands, right after it in the same `<li>`; on S42 the entry the page is about.
 *
 * - `<article>` named by its K3 label; `cardId` is its id, for the row's `aria-controls`.
 * - Order: K3 → „Veröffentlicht am … · Katalogversion …“ → the context line (`directory.entry.context`
 *   with the suffix of its source; left out without context) → `directory.entry.stale` when the
 *   current version is older than the 🔧 threshold (the server decides, R-ENT-07) → K4 → K2 and K1.
 * - K4 always (SIG-03, SIG-11). K2 and K1 are **separate sections in separate cards**, never one
 *   container (SIG-09): stacked below 840 px of container width (K2 above K1), side by side from it.
 *   Their headings are H4 (Handoff §6: inside an entry card under the row's H3); with `placement`
 *   „page“ (S42, where no row heads the card) K3's label is the H2 and K2 and K1 are H3.
 * - K1: scope „configuration“ with a compared list (its name, and the release line when the
 *   releases differ), else „public“; without assessments `signals.fulfillment.none` (D2, PUB-14).
 * - `linked` (S41): K1's link „Einschätzung je Kriterium anzeigen“ to the table on S42 (only with
 *   counts) and, last, the link „Eintrag ansehen“ (`directory.entry.view`) to S42. Both are
 *   described by the publisher line and the date line (`aria-describedby`; owner decision S7-29
 *   D4 (a)), so the links of several cards differ for a screen reader. S42 shows the card without
 *   them (Handoff §5.2).
 * - Never for an experience report: that is `pa-report-card` (E13, SIG-12).
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2015-378
 * @spec docs/SPEC_v2.md R-ENT-02, R-ENT-03, R-ENT-07, R-ENT-08, R-ENT-09; docs/design_handoff_procureaccess_v1.md §4.8
 * @invariants SIG-09, SIG-11, SIG-03, SIG-08, PUB-11, PUB-14
 */
@Component({
  selector: 'pa-entry-card',
  imports: [RouterLink, TranslatePipe, Notice, SourceLabel, TestedStatus, DocumentationSignal, FulfillmentBreakdown],
  templateUrl: './entry-card.html',
  styleUrl: './entry-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'pa-entry-card' },
})
export class EntryCard {
  readonly entry = input.required<DirectoryEntry>();
  /** The compared criteria list; null for the public variant. */
  readonly comparison = input<DirectoryComparison | null>(null);
  /** The id of the card's `<article>`, which the row's toggle controls. */
  readonly cardId = input(`pa-entry-card-${nextId}`);
  /** `row` (S41, under the row's H3) or `page` (S42, under the H1): sets the heading levels. */
  readonly placement = input<'row' | 'page'>('row');
  /** The links to S42 (S41 only). */
  readonly linked = input(false);

  private readonly translate = inject(TranslateService);
  private readonly publishedDay = injectPublishedDay();

  protected readonly sourceId = `pa-entry-card-${nextId}-source`;
  protected readonly metaId = `pa-entry-card-${nextId++}-meta`;
  /** K3's publisher line and the date line: who published the entry, and when. */
  protected readonly describedBy = `${this.sourceId}-by ${this.metaId}`;
  protected readonly onPage = computed(() => this.placement() === 'page');
  protected readonly signalHeadingLevel = computed(() => (this.onPage() ? 3 : 4));
  protected readonly path = computed(() => entryPath(this.entry().id));
  protected readonly details = computed<FulfillmentDetailsLink | null>(() =>
    this.linked() ? { path: this.path(), fragment: ENTRY_ASSESSMENTS_FRAGMENT, describedBy: this.describedBy } : null,
  );
  protected readonly published = computed(() => this.publishedDay(this.entry().publishedAt));
  protected readonly context = computed(() => contextLine(this.translate, this.entry().context));
}
