// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { OWN_TEST_KEY, TestEvidenceSummary } from '../signals';

let nextId = 0;

/**
 * K2 · pa-documentation-signal · Nachweise — what evidence an entry states (Handoff §4.2, UX copy
 * §5.11 K2). Signal 1 of the two: **never in the same container as K1** (SIG-09); in a card both
 * are sibling `<section>`s, each named by its own heading.
 *
 * - `<section aria-labelledby>` with the heading `signals.documentation.title` (H3, or H4 inside a
 *   card under an H3).
 * - Conformance report: until `ConformanceReport` exists (SPEC O-33) always
 *   `signals.documentation.report.no` „Kein Konformitätsbericht angegeben“ — true, nobody could
 *   state one (owner decision S7-28 5 (a), UX copy U199); the report link, format, date and age
 *   join with it.
 * - „Art der Prüfung“ (`signals.documentation.testType`): the procedures of all evidences joined by
 *   „, “ in the order the API delivers them, an own test as `testType.own`; left out without evidence.
 * - „Was sagt ein Konformitätsbericht aus?“ is a link-styled disclosure (a `<button>`, so it
 *   wraps, with `aria-expanded`), never a tooltip; it shows `signals.documentation.explain` inline.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2013-233
 * @spec docs/SPEC_v2.md R-ENT-02; docs/design_handoff_procureaccess_v1.md §4.2
 * @invariants SIG-09, SIG-04
 */
@Component({
  selector: 'pa-documentation-signal',
  imports: [TranslatePipe],
  templateUrl: './documentation-signal.html',
  styleUrl: './documentation-signal.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DocumentationSignal {
  readonly testEvidences = input<readonly TestEvidenceSummary[]>([]);
  /** The level of the title: 3 by default (Handoff §4.2), 4 inside a card under an H3. */
  readonly headingLevel = input<3 | 4>(3);

  private readonly translate = inject(TranslateService);

  protected readonly expanded = signal(false);
  protected readonly titleId = `pa-documentation-${nextId}-title`;
  protected readonly panelId = `pa-documentation-${nextId++}-explain`;

  /** The procedures of the evidences, joined; empty without evidence. */
  protected readonly testTypes = computed(() =>
    this.testEvidences()
      .map((evidence) => evidence.testType ?? (this.translate.instant(OWN_TEST_KEY) as string))
      .join(', '),
  );

  protected toggle(): void {
    this.expanded.update((expanded) => !expanded);
  }
}
