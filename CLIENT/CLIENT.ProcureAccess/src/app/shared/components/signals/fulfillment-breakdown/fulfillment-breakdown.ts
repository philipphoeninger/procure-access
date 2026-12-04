// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { ASSESSMENT_VALUES } from '@app/shared/components/rating-legend/rating-legend';
import { TranslatePluralPipe } from '@app/shared/pipes/translate-plural.pipe';

/**
 * The seven counts of the workspace scope, one per level of the BIT inklusiv scale and
 * „Nicht eingeschätzt“ (SIG-13: never `notCovered`, the assessment is pinned to the list's
 * release). No total, no share, no grouping: the type has nothing to build one from (SIG-08).
 */
export interface WorkspaceFulfillmentCounts {
  fulfilled: number;
  slightRestriction: number;
  restriction: number;
  barrier: number;
  blockade: number;
  notApplicable: number;
  unknown: number;
}

/**
 * The eight counts of an entry in the directory (SPEC §8.15 `fulfillment`, SIG-07): the seven of
 * the workspace and `notCovered` — criteria the entry's catalog release did not have, which is
 * neither „Nicht eingeschätzt“ nor a barrier (CAT-04).
 */
export interface DirectoryFulfillmentCounts extends WorkspaceFulfillmentCounts {
  notCovered: number;
}

/**
 * - `workspace`: the organisation's own assessment of a candidate (S34 Überblick), seven rows
 * - `public`: an entry against its own scope (S41, S42 without a list), eight rows
 * - `configuration`: an entry against a criteria list of the user's organisation, eight rows
 */
export type FulfillmentScope = 'workspace' | 'public' | 'configuration';

/** Where „Einschätzung je Kriterium anzeigen“ leads, and the ids that describe the link. */
export interface FulfillmentDetailsLink {
  path: string;
  fragment: string;
  describedBy: string;
}

let nextId = 0;

/**
 * K1 · pa-fulfillment-breakdown · Abgleich mit Kriterien — all fulfilment counts of its scope,
 * never a summary value (Handoff §4.1, ARCHITECTURE §8.4).
 *
 * - Every scope: a `<section>` named by its heading (`aria-labelledby`; SIG-09 — K1 and K2 are
 *   separate regions with distinct names; the Firefox workaround of TESTING V229 is retired, V412),
 *   an intro, then a `<dl>`: per row the level (`assessment.value.*`) as term and
 *   `signals.fulfillment.count` („22 Kriterien“, „1 Kriterium“) as value (owner decision S6-16
 *   D7 (a)), in the fixed order of the scale (Erfüllt … Nicht eingeschätzt). A zero shows as
 *   „0 Kriterien“; no row is ever left out or reordered (SIG-08).
 * - Scope „workspace“ (S34, Figma `Scope=Workspace, NotCovered=None` `2101:3180`): title
 *   `candidate.overview.status.breakdownTitle` with the list name, intro `.breakdownIntro`, seven
 *   rows; no release line.
 * - Scopes „public“ and „configuration“ (directory): title and intro `signals.fulfillment.title.*`,
 *   `.intro.*`; the eighth row „Damals nicht im Katalog“ (`signals.fulfillment.notCovered.term`,
 *   UX copy U197) in its own block on surface-container, always shown, also at 0, with
 *   `signals.fulfillment.notCovered.explain` below it when it is above 0 (CAT-04). In
 *   „configuration“ `signals.fulfillment.release` when the entry's and the list's releases differ.
 * - `counts` null (an entry published without criterion assessments, D2, PUB-14): the region and
 *   its heading stay, `signals.fulfillment.none` replaces intro and rows.
 * - `details` (directory scopes, with counts): the link „Einschätzung je Kriterium anzeigen“
 *   (`signals.fulfillment.details`) after the rows, to the section of S42 with that table (the
 *   address and its fragment come from the card; S7-29, UX copy U200), described by
 *   `details.describedBy` (the card's publisher and date), so the links of several cards differ.
 * - Forbidden by type: sum, percentage, bar, chart, stars, traffic light, a colour per level,
 *   sorting by value, a „konform / nicht konform“ grouping — no input can produce one.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2014-341
 * @spec docs/SPEC_v2.md R-CAN-04, R-ENT-02, R-ENT-03; docs/design_handoff_procureaccess_v1.md §4.1
 * @invariants SIG-08, SIG-09, SIG-13, CAT-04, PUB-14
 */
@Component({
  selector: 'pa-fulfillment-breakdown',
  imports: [RouterLink, TranslatePipe, TranslatePluralPipe],
  templateUrl: './fulfillment-breakdown.html',
  styleUrl: './fulfillment-breakdown.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FulfillmentBreakdown {
  /** Seven counts in the workspace, eight in the directory; null only in the directory (D2). */
  readonly counts = input.required<WorkspaceFulfillmentCounts | DirectoryFulfillmentCounts | null>();
  readonly scope = input<FulfillmentScope>('workspace');
  /** The name of the criteria list (`{{list}}`, `{{name}}` of the title); not used in „public“. */
  readonly listName = input('');
  /** „configuration“: the catalog release of the entry and of the list, for the release line. */
  readonly entryRelease = input<string | null>(null);
  readonly configurationRelease = input<string | null>(null);
  /** The level of the title: 3 by default (Handoff §4.1), 4 below an H3. */
  readonly headingLevel = input<3 | 4>(3);
  /** The link to the table per criterion on S42; null: no link (S42 itself, the workspace). */
  readonly details = input<FulfillmentDetailsLink | null>(null);

  /** The rows in the fixed order of the scale (SIG-08); never sorted by value. */
  protected readonly rows = ASSESSMENT_VALUES;
  protected readonly titleId = `pa-fulfillment-${nextId++}-title`;

  protected readonly inDirectory = computed(() => this.scope() !== 'workspace');

  protected readonly title = computed(() => {
    switch (this.scope()) {
      case 'workspace':
        return { key: 'candidate.overview.status.breakdownTitle', params: { list: this.listName() } };
      case 'configuration':
        return { key: 'signals.fulfillment.title.config', params: { name: this.listName() } };
      default:
        return { key: 'signals.fulfillment.title.public', params: {} };
    }
  });

  protected readonly introKey = computed(() => {
    switch (this.scope()) {
      case 'workspace':
        return 'candidate.overview.status.breakdownIntro';
      case 'configuration':
        return 'signals.fulfillment.intro.config';
      default:
        return 'signals.fulfillment.intro.public';
    }
  });

  /** The eighth count; 0 when the counts have none (the workspace never shows it). */
  protected readonly notCovered = computed(() => {
    const counts = this.counts();
    return counts !== null && 'notCovered' in counts ? counts.notCovered : 0;
  });

  /** Both releases when the line is shown (configuration scope, releases differ); else null. */
  protected readonly releases = computed(() => {
    const entryRelease = this.entryRelease();
    const configRelease = this.configurationRelease();
    return this.scope() === 'configuration' && entryRelease !== null && configRelease !== null && entryRelease !== configRelease
      ? { entryRelease, configRelease }
      : null;
  });
}
