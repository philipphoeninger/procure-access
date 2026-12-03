// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { Notice } from '@app/shared/components/notice/notice';
import { DocumentationSignal } from '@app/shared/components/signals/documentation-signal/documentation-signal';
import { FulfillmentBreakdown } from '@app/shared/components/signals/fulfillment-breakdown/fulfillment-breakdown';
import { SourceLabel } from '@app/shared/components/signals/source-label/source-label';
import { TestedStatus } from '@app/shared/components/signals/tested-status/tested-status';
import { injectPublishedDay } from '@app/shared/date/published-day';

import { DirectoryComparison, DirectoryEntry } from '../../models/product-page';
import { contextLine } from '../entry-context';

let nextId = 0;

/**
 * `pa-entry-card` — one test-result entry in full (Handoff §4.8): on S41 the card a
 * `pa-entry-row` expands, right after it in the same `<li>`.
 *
 * - `<article>` named by its K3 label; `cardId` is its id, for the row's `aria-controls`.
 * - Order: K3 → „Veröffentlicht am … · Katalogversion …“ → the context line (`directory.entry.context`
 *   with the suffix of its source; left out without context) → `directory.entry.stale` when the
 *   current version is older than the 🔧 threshold (the server decides, R-ENT-07) → K4 → K2 and K1.
 * - K4 always (SIG-03, SIG-11). K2 and K1 are **separate sections in separate cards**, never one
 *   container (SIG-09): stacked below 840 px of container width (K2 above K1), side by side from it.
 *   Their headings are H4 (Handoff §6: inside an entry card under the row's H3).
 * - K1: scope „configuration“ with a compared list (its name, and the release line when the
 *   releases differ), else „public“; without assessments `signals.fulfillment.none` (D2, PUB-14).
 * - „Eintrag ansehen“ (`directory.entry.view`) comes with S42 (S7-29; owner decision S7-28 6 (a)).
 * - Never for an experience report: that is `pa-report-card` (E13, SIG-12).
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2015-378
 * @spec docs/SPEC_v2.md R-ENT-02, R-ENT-03, R-ENT-07, R-ENT-08; docs/design_handoff_procureaccess_v1.md §4.8
 * @invariants SIG-09, SIG-11, SIG-03, SIG-08, PUB-11, PUB-14
 */
@Component({
  selector: 'pa-entry-card',
  imports: [TranslatePipe, Notice, SourceLabel, TestedStatus, DocumentationSignal, FulfillmentBreakdown],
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

  private readonly translate = inject(TranslateService);
  private readonly publishedDay = injectPublishedDay();

  protected readonly sourceId = `pa-entry-card-${nextId++}-source`;
  protected readonly published = computed(() => this.publishedDay(this.entry().publishedAt));
  protected readonly context = computed(() => contextLine(this.translate, this.entry().context));
}
