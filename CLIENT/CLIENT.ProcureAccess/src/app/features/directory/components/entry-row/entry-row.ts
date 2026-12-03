// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, input, model } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { TranslatePipe } from '@ngx-translate/core';

import { ASSESSMENT_VALUES } from '@app/shared/components/rating-legend/rating-legend';
import { channelLabelKey } from '@app/shared/components/signals/signals';
import { injectPublishedDay } from '@app/shared/date/published-day';

import { DirectoryEntry } from '../../models/product-page';

let nextId = 0;

/**
 * `pa-entry-row` — one test-result entry of S41 in short (Handoff §4.7, UX copy §5.10): the page
 * puts it into the `<li>` of its channel's list, the `pa-entry-card` it expands right after it.
 *
 * - Source (`<h3>`): the channel label (`signals.source.*`) and „{{displayName}} · {{kind}}“; below
 *   it the day of publication and `common.catalogRelease`.
 * - The three facts are a `<dl>`: „Geprüft“ (`common.yes|no` — every test-result entry, also
 *   „Nein“; SIG-03), „Nachweise“ (`signals.documentation.report.no` until conformance reports
 *   exist, owner decision S7-28 5 (a)), and the matching — „Abgleich mit „{{name}}““ with a
 *   compared list, else „Eingeschätzte Kriterien“.
 * - The matching is a `<ul>` of the seven counts with the label first („Erfüllt: 22“,
 *   `directory.entry.row.*`) in the fixed order of the scale, then the tag
 *   „Damals nicht im Katalog: N“, **always shown, also at 0** (R-ENT-02). Without assessments
 *   (D2, PUB-14) `signals.fulfillment.none` instead of all counts (R-ENT-03).
 * - No combined value, never sortable by its counts (D3, SIG-01).
 * - Toggle `directory.entry.row.showDetails|hideDetails` with `aria-expanded`, `aria-controls` =
 *   `cardId` and the source as description; the focus stays on it.
 * - Layout Narrow (base): one column, the counts one per line, the toggle at the bottom. Wide from
 *   840 px of container width (`52.5em`): four columns — source with the toggle below it, Geprüft,
 *   Nachweise, matching with its counts in two columns.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2033-616
 * @spec docs/SPEC_v2.md R-ENT-02, R-ENT-03; docs/design_handoff_procureaccess_v1.md §4.7
 * @invariants SIG-08, SIG-03, PUB-14, CAT-04
 */
@Component({
  selector: 'pa-entry-row',
  imports: [MatButtonModule, TranslatePipe],
  templateUrl: './entry-row.html',
  styleUrl: './entry-row.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'pa-entry-row' },
})
export class EntryRow {
  readonly entry = input.required<DirectoryEntry>();
  /** The name of the compared criteria list; null for the public wording. */
  readonly comparisonName = input<string | null>(null);
  /** The id of the `pa-entry-card` the page renders right after the row. */
  readonly cardId = input.required<string>();
  readonly expanded = model(false);

  private readonly publishedDay = injectPublishedDay();

  /** The seven counts in the fixed order of the scale (SIG-08). */
  protected readonly values = ASSESSMENT_VALUES;
  protected readonly sourceId = `pa-entry-row-${nextId++}-source`;
  protected readonly channelKey = computed(() => channelLabelKey(this.entry().channel));
  protected readonly published = computed(() => this.publishedDay(this.entry().publishedAt));

  protected toggle(): void {
    this.expanded.update((expanded) => !expanded);
  }
}
