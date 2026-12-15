// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { afterNextRender, ChangeDetectionStrategy, Component, inject, Injector, signal, viewChildren } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { CONTRIBUTOR_PROFILE_PATH } from '@app/features/identity/models/contributor-profile';
import { ErrorPage } from '@app/pages/error/error-page';

import { ContributionItem } from '../../components/contribution-item/contribution-item';
import { WithdrawDialog } from '../../dialogs/withdraw-dialog/withdraw-dialog';
import { DIRECTORY_PATH } from '../../models/directory';
import { MyContribution } from '../../models/my-contributions';
import { VENDOR_PUBLICATION_PATH, vendorRepublishPath } from '../../models/vendor-publication';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { MyContributionsLoad, MyContributionsView } from './my-contributions-load';

/**
 * S53 „Beitragen – Meine Beiträge“ at `/beitragen` (SPEC R-CTR-05, R-CTR-06; Handoff §5.1 S53,
 * §4.10; Figma `2056:2334`; S8-18b). Signed in only, also without an organisation; „Beitragen“ in
 * the header leads here (owner decision S8-18 D1 (a)).
 *
 * - H1 „Beitragen“, the intro, H2 „Meine Beiträge“ and one `pa-contribution-item` per contribution
 *   of the account across its profiles, the newest publication first, withdrawn ones included
 *   (SPEC §8.28). Without any: `contribute.mine.empty` and „Produkt suchen“ (S40).
 * - Below the list the link `contribute.mine.vendorCta` to S55 (owner decision S8-19 4 (a)), then
 *   „Neues Beitragsprofil anlegen“ to S50, which returns here (U236).
 * - „Neues Prüfergebnis veröffentlichen“ on a visible test result opens S55 in its update mode for
 *   the entry (R-VEN-07, S8-20); a withdrawn one offers it not.
 * - „Veröffentlichung zurückziehen“ opens S36 with the text of the kind: an experience report
 *   `contribute.mine.withdraw.reportNote` (it withdraws the consent too, R-CTR-06), a test result
 *   `contribute.mine.withdraw.testResultNote` (U234), an entry from a project
 *   `publish.withdraw.body`. After the withdrawal the list is read again, the focus moves to the
 *   item's status line and `publish.withdraw.done` is announced (Handoff §4.10).
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2056-2334
 * @spec docs/SPEC_v2.md R-CTR-05, R-CTR-06, §8.28; docs/design_handoff_procureaccess_v1.md §5.1 (S53), §4.10
 * @invariants PRV-04, PRV-10, TEN-10, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-my-contributions',
  imports: [ContributionItem, ErrorPage, MatButtonModule, RouterLink, TranslatePipe],
  templateUrl: './my-contributions.html',
  styleUrl: './my-contributions.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MyContributions {
  private readonly api = inject(DirectoryApiService);
  private readonly dialog = inject(MatDialog);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly injector = inject(Injector);
  private readonly items = viewChildren(ContributionItem);
  private withdrawing = false;

  protected readonly view = signal<MyContributionsView>(inject(MyContributionsLoad).view);
  protected readonly directoryPath = `/${DIRECTORY_PATH}`;
  protected readonly profilePath = `/${CONTRIBUTOR_PROFILE_PATH}`;
  protected readonly vendorPath = `/${VENDOR_PUBLICATION_PATH}`;
  private readonly router = inject(Router);

  /** „Neues Prüfergebnis veröffentlichen“: S55 in the update mode for the entry (R-VEN-07). */
  protected async republish(contribution: MyContribution): Promise<void> {
    await this.router.navigateByUrl(vendorRepublishPath(contribution.entryId));
  }

  /** „Veröffentlichung zurückziehen“ of one item: S36, then the new state with the focus on it. */
  protected async withdraw(contribution: MyContribution): Promise<void> {
    if (this.withdrawing) return;
    this.withdrawing = true;
    try {
      const withdrawn = await WithdrawDialog.withdraw(this.dialog, { entryId: contribution.entryId, bodyKey: withdrawBodyKey(contribution) });
      if (!withdrawn) return;
    } finally {
      this.withdrawing = false;
    }
    await this.readAgain(contribution.entryId);
    afterNextRender(() => this.items().find((item) => item.contribution().entryId === contribution.entryId)?.focusStatus(), {
      injector: this.injector,
    });
    void this.announcer.announce('publish.withdraw.done');
  }

  /**
   * The list after a withdrawal, with the day the server stored. If it cannot be read, the item
   * shows „Zurückgezogen“ without a day — the withdrawal itself succeeded — until the page is opened
   * again.
   */
  private async readAgain(entryId: string): Promise<void> {
    try {
      const items = await this.api.myContributions();
      this.view.set({ kind: 'list', items });
    } catch {
      this.view.update((view) =>
        view.kind === 'list'
          ? { kind: 'list', items: view.items.map((item) => (item.entryId === entryId ? { ...item, state: 'withdrawn', withdrawnAt: null } : item)) }
          : view,
      );
    }
  }
}

/** The text of S36 for a contribution (UX copy §5.12, U234); undefined keeps `publish.withdraw.body`. */
export function withdrawBodyKey(contribution: MyContribution): string | undefined {
  switch (contribution.kind) {
    case 'experienceReport':
      return 'contribute.mine.withdraw.reportNote';
    case 'testResult':
      return 'contribute.mine.withdraw.testResultNote';
    default:
      return undefined;
  }
}
