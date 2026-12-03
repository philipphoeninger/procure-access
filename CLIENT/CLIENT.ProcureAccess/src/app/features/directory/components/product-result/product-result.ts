// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

import { TranslatePluralPipe } from '@app/shared/pipes/translate-plural.pipe';

import { DirectoryProductSummary } from '../../models/directory';

/**
 * `pa-product-result` (Handoff §4.9, UX copy §5.10 „Ergebnis“): one product of the directory
 * search S40, as a card in the page's `<li>`. **Facts only** (R-DIR-05, D3): the name as H2, the
 * vendor with the app types of the product's entries, the entries per origin, with a use-case
 * filter the entries for that use case, and the last publication. Never a tested ratio, a
 * fulfilment number, stars, badges or a comparison with a list.
 *
 * - The name is text until the product page S41 exists (owner decision S7-26 1 (a)); S7-28 turns it
 *   into the link. The card itself is never clickable.
 * - The vendor line is `directory.result.vendorLine`; without app types `directory.product.vendor`
 *   („Anbieter: …“, UX copy note); without a vendor only the app types; without both it is left out.
 * - The entries line names vendor and independent entries always, also at 0, and experience
 *   reports only from 1 (UX copy U88), joined with „ · “.
 * - The use-case line only while a use case is filtered and the product has an entry for it.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2053-593
 * @spec docs/SPEC_v2.md R-DIR-05; docs/design_handoff_procureaccess_v1.md §4.9
 * @invariants SIG-01 (no aggregate on the client)
 */
@Component({
  selector: 'pa-product-result',
  imports: [TranslatePipe, TranslatePluralPipe],
  templateUrl: './product-result.html',
  styleUrl: './product-result.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'pa-product-result' },
})
export class ProductResult {
  readonly product = input.required<DirectoryProductSummary>();
  /** The name of the filtered use case; null without a use-case filter. */
  readonly useCase = input<string | null>(null);

  private readonly language = inject(DOCUMENT).documentElement.lang || 'de';
  private readonly dateFormat = new Intl.DateTimeFormat(this.language, { dateStyle: 'medium' });

  /** The app types of the product's entries, in catalog order as the server lists them. */
  protected readonly appTypes = computed(() => this.product().appTypes.map((appType) => appType.name).join(', '));

  /** The number of entries for the filtered use case; null when the line is left out. */
  protected readonly useCaseCount = computed(() => {
    const count = this.product().useCaseEntryCount;
    return this.useCase() !== null && count !== null && count > 0 ? count : null;
  });

  protected readonly published = computed(() => this.dateFormat.format(new Date(this.product().lastPublishedAt)));
}
