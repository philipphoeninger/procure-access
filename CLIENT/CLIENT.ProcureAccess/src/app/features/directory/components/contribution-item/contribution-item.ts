// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, ElementRef, input, output, viewChild } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { injectServerDay } from '@app/shared/date/server-day';

import { entryPath, productPath } from '../../models/directory';
import { MyContribution } from '../../models/my-contributions';

/**
 * `pa-contribution-item` (Handoff §4.10, UX copy §5.12): one contribution in „Meine Beiträge“ S53,
 * as a card in the page's `<li>`.
 *
 * - The title `<h3>` „{{product}} – {{kind}}“ (`contribute.mine.kind.*`, U235), then the status as
 *   text in a tag, „Status: Sichtbar“ — never colour alone.
 * - The meta line „Veröffentlicht am … unter „…““ with „(Anbieter)“ or „(Prüfstelle im Auftrag)“
 *   for a vendor or auditor profile, „· Version n“ for a test result with more than one version and
 *   „· zurückgezogen am …“ once withdrawn — the version the directory shows, never an earlier one
 *   (O-S8-10).
 * - Only while the entry is visible (`published`): „Eintrag ansehen“ — S42 for an entry from a
 *   project and a test result, S41 for an experience report, which has no detail page — with the
 *   title as visually hidden text, so every link of the list has its own name; and
 *   „Veröffentlichung zurückziehen“, which asks the page to open S36 (`withdraw`). A restricted or
 *   withdrawn contribution offers neither (owner decision S8-18b 3 (a)).
 * - „Neues Prüfergebnis veröffentlichen“ (`republish`) only for a visible test result and only with
 *   `showRepublish`, which S53 turns on since S55 exists (owner decision S8-18 D3 (a); S8-20).
 *
 * The page puts the focus on the status line after a withdrawal (`focusStatus`).
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2056-593
 * @spec docs/SPEC_v2.md R-CTR-05; docs/design_handoff_procureaccess_v1.md §4.10
 * @invariants PRV-04, TEN-10, A11Y-01
 */
@Component({
  selector: 'pa-contribution-item',
  imports: [MatButtonModule, RouterLink, TranslatePipe],
  templateUrl: './contribution-item.html',
  styleUrl: './contribution-item.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'pa-contribution-item' },
})
export class ContributionItem {
  readonly contribution = input.required<MyContribution>();
  /** „Neues Prüfergebnis veröffentlichen“ for a visible test result; S53 turns it on (S8-20). */
  readonly showRepublish = input(false);
  /** „Veröffentlichung zurückziehen“: the page opens S36. */
  readonly withdraw = output();
  /** „Neues Prüfergebnis veröffentlichen“: the page opens S55 in republish mode (S8-20). */
  readonly republish = output();

  private readonly serverDay = injectServerDay();
  private readonly status = viewChild.required<ElementRef<HTMLElement>>('status');

  /** The id of the title, which names the item's buttons too (`aria-describedby`). */
  protected readonly titleId = computed(() => `pa-contribution-${this.contribution().entryId}`);
  protected readonly kindKey = computed(() => `contribute.mine.kind.${this.contribution().kind}`);
  protected readonly stateKey = computed(() => `contribute.mine.state.${this.contribution().state}`);

  /** „(Anbieter)“ or „(Prüfstelle im Auftrag)“ after the name; nothing for other profiles (UX copy §5.12). */
  protected readonly profileKindKey = computed(() => {
    const kind = this.contribution().profile.kind;
    return kind === 'vendor' || kind === 'auditor' ? `signals.source.kind.${kind}` : null;
  });

  /** „Version n“ only for a test result with more than one version (UX copy §5.12). */
  protected readonly version = computed(() => {
    const contribution = this.contribution();
    return contribution.kind === 'testResult' && contribution.versionNumber > 1 ? contribution.versionNumber : null;
  });

  protected readonly published = computed(() => this.serverDay(this.contribution().publishedAt));
  protected readonly withdrawnOn = computed(() => {
    const withdrawnAt = this.contribution().withdrawnAt;
    return withdrawnAt === null ? null : this.serverDay(withdrawnAt);
  });

  /** View and withdraw only while the directory shows the entry (Handoff §4.10). */
  protected readonly visible = computed(() => this.contribution().state === 'published');

  /** S42 for an entry with a detail page; S41 for an experience report (SPEC §8.16). */
  protected readonly viewPath = computed(() => {
    const contribution = this.contribution();
    return contribution.kind === 'experienceReport' ? productPath(contribution.softwareProductId) : entryPath(contribution.entryId);
  });

  protected readonly canRepublish = computed(() => this.showRepublish() && this.visible() && this.contribution().kind === 'testResult');

  /** Moves the focus to the status line, after a withdrawal (Handoff §4.10). */
  focusStatus(): void {
    this.status().nativeElement.focus();
  }
}
