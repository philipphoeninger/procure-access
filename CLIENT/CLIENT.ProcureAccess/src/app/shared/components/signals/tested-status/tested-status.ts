// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { formatGermanDate } from '@app/shared/date/german-date';

import { filledOnly, omitMissing } from '../omit-missing';
import { OWN_TEST_KEY, TestEvidenceSummary } from '../signals';

/**
 * K4 · pa-tested-status · Auf Barrierefreiheit geprüft — Ja or Nein for a test-result entry
 * (Handoff §4.4, UX copy §5.11 K4).
 *
 * - `tested` is a boolean, never a third state: the directory never shows „Nicht bekannt“ (SIG-11).
 * - Always rendered for every test-result entry of both channels, also for „Nein“; no collapse,
 *   no hide (SIG-03, SIG-11). **Never for experience reports** (E13, SIG-12): their card shows
 *   `contribute.report.typeNote` instead.
 * - Text `signals.tested.label`: `signals.tested.yes|no`; the visible text is the only name (WCAG 2.5.3).
 * - With „Ja“ one `<li>` per evidence, `signals.tested.evidence.item` („BIT inklusiv
 *   Software-Test – Prüfstelle Beispiel, 14.03.2026“), a missing tester or date left out with its
 *   separator; an own test is named `testType.own`. With „Ja“ and no evidence only „Ja“.
 * - With „Nein“ `signals.tested.no.explain` below.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2009-103
 * @spec docs/SPEC_v2.md R-ENT-02; docs/design_handoff_procureaccess_v1.md §4.4
 * @invariants SIG-11, SIG-03
 */
@Component({
  selector: 'pa-tested-status',
  imports: [TranslatePipe],
  templateUrl: './tested-status.html',
  styleUrl: './tested-status.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'pa-tested-status' },
})
export class TestedStatus {
  readonly tested = input.required<boolean>();
  /** The evidences of the version; shown only with „Ja“. */
  readonly testEvidences = input<readonly TestEvidenceSummary[]>([]);

  private readonly translate = inject(TranslateService);

  /** One line per evidence, in the order the API delivers them. */
  protected readonly lines = computed(() =>
    this.tested()
      ? this.testEvidences().map((evidence) =>
          omitMissing(
            this.translate.instant(
              'signals.tested.evidence.item',
              filledOnly({
                testType: evidence.testType ?? (this.translate.instant(OWN_TEST_KEY) as string),
                testedBy: evidence.testedBy,
                date: evidence.testDate === null ? null : formatGermanDate(evidence.testDate),
              }),
            ) as string,
          ),
        )
      : [],
  );
}
