// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { TranslatePipe } from '@ngx-translate/core';

import { channelLabelKey, ContributorKind, SourceChannel } from '../signals';

let nextId = 0;

/**
 * K3 · pa-source-label · Herkunft — which channel a statement belongs to and who published it
 * (Handoff §4.3, UX copy §5.11 K3).
 *
 * - The channel label (`signals.source.vendor|independent`) is plain text in title-small, not a
 *   chip and not interactive (7e U8); with `headingLevel` it is the heading of the card it heads
 *   (a report card on S41: H4 under „Erfahrungsberichte“). `labelId` puts an id on it, so a card
 *   can name itself after it (`<article aria-labelledby>`).
 * - „veröffentlicht von {{displayName}} · {{kind}}“ (`signals.source.by`, `signals.source.kind.*`).
 * - „Was bedeutet das?“ (`signals.source.info`) is a disclosure (`aria-expanded`, `aria-controls`)
 *   described by the publisher line (7f V5); the panel shows `signals.source.*.explain`.
 * - Both channels look identical apart from their text (PRD §7): no colour, no icon per channel.
 * - Layout Narrow (base): label, publisher and button stacked; Wide from 840 px container width
 *   (`52.5em`): one wrapping row.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2010-348
 * @spec docs/SPEC_v2.md R-ENT-01; docs/design_handoff_procureaccess_v1.md §4.3
 * @invariants SIG-04 (channels never merged; both look the same)
 */
@Component({
  selector: 'pa-source-label',
  imports: [MatButtonModule, TranslatePipe],
  templateUrl: './source-label.html',
  styleUrl: './source-label.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'pa-source-label' },
})
export class SourceLabel {
  readonly channel = input.required<SourceChannel>();
  readonly displayName = input.required<string>();
  readonly kind = input.required<ContributorKind>();
  /** The level of the label as a heading; `null` (default): a paragraph. */
  readonly headingLevel = input<3 | 4 | null>(null);
  /** An id for the label, for the card it names; generated when not given. */
  readonly labelId = input(`pa-source-label-${nextId}`);

  protected readonly expanded = signal(false);
  protected readonly byId = `pa-source-label-${nextId}-by`;
  protected readonly panelId = `pa-source-label-${nextId++}-panel`;

  protected readonly labelKey = computed(() => channelLabelKey(this.channel()));
  protected readonly explainKey = computed(() => `${this.labelKey()}.explain`);

  protected toggle(): void {
    this.expanded.update((expanded) => !expanded);
  }
}
