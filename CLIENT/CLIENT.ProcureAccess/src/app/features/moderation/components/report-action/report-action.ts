// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, DestroyRef, ElementRef, inject, input, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { NavigationEnd, Router } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { filter, firstValueFrom } from 'rxjs';

import { ProcureAccessStore } from '@app/core/state/app.store';
import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { Account } from '@app/features/identity/models/account';
import { AccountApiService } from '@app/features/identity/services/api/account-api.service';
import { AuthService } from '@app/features/identity/services/auth.service';

import { ReportDialog } from '../../dialogs/report-dialog/report-dialog';
import { REPORT_TEXTS, ReportedItem } from '../../models/report';

/**
 * „Eintrag melden“ below an entry (R-MOD-01; Handoff §5.3 „Step 7: S90“, frames S42 `2205:6`,
 * `2206:237`): the text button and the way to S90, on S42 and on every experience-report card of
 * S41. Shown to everyone; nothing here says whether the item was reported before (R-MOD-04).
 *
 * - Signed out: S01 opens over the page, which stays; after the sign-in S90 opens. S01 closed
 *   without a sign-in, or the page left, forgets the wish.
 * - The address is not confirmed (`GET /api/v1/account`): `auth.confirm.required` with its resend
 *   button below the action, focused, instead of S90 (SEC-10; owner decision S9-14 D2 (a)).
 * - Else S90 for the item; closing it returns the focus to the button.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2205-6
 * @spec docs/SPEC_v3.md R-MOD-01; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants SEC-10, MOD-07
 */
@Component({
  selector: 'pa-report-action',
  imports: [ConfirmRequiredNotice, MatButtonModule, TranslatePipe],
  templateUrl: './report-action.html',
  styleUrl: './report-action.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReportAction {
  /** What the button reports: the version the page shows. */
  readonly item = input.required<ReportedItem>();
  /** The id of the text that tells this button from the others on the page, e.g. the card's publisher line. */
  readonly describedBy = input<string | null>(null);

  private readonly store = inject(ProcureAccessStore);
  private readonly auth = inject(AuthService);
  private readonly accountApi = inject(AccountApiService);
  private readonly router = inject(Router);
  private readonly dialog = inject(MatDialog);
  private readonly destroyRef = inject(DestroyRef);
  private destroyed = false;

  private readonly button = viewChild.required('action', { read: ElementRef<HTMLElement> });
  private readonly notice = viewChild<ElementRef<HTMLElement>>('confirmNotice');

  protected readonly label = computed(() => REPORT_TEXTS[this.item().kind].action);
  private readonly refused = signal(false);
  /** The notice belongs to the signed-in account: it goes with the sign-out. */
  protected readonly unconfirmed = computed(() => this.refused() && this.store.signedIn());
  /** From the click to S90 or the notice: a second click starts nothing. */
  private running = false;

  constructor() {
    this.destroyRef.onDestroy(() => (this.destroyed = true));
  }

  /** „Eintrag melden“. */
  protected async report(): Promise<void> {
    if (this.running) return;
    this.running = true;
    try {
      const item = this.item();
      if (!this.store.signedIn() && !(await this.signIn())) return;
      const account = await this.account();
      // The failure is shown already; or the page was left, or the session ended, meanwhile.
      if (account === null || this.destroyed || !this.store.signedIn()) return;
      this.refused.set(!account.emailConfirmed);
      if (!account.emailConfirmed) {
        // After the render that shows it (and again when it was there before)
        setTimeout(() => this.notice()?.nativeElement.focus());
        return;
      }
      ReportDialog.open(this.dialog, item, this.button().nativeElement as HTMLElement);
    } finally {
      this.running = false;
    }
  }

  /** Opens S01 over the page and waits until it closes; true when somebody is signed in then. */
  private async signIn(): Promise<boolean> {
    // Subscribed before S01 opens; the page left for another one (S02 from S01) ends the wait.
    const closed = firstValueFrom(
      this.router.events.pipe(
        filter((event) => event instanceof NavigationEnd && !this.loginOpen(event.urlAfterRedirects)),
        takeUntilDestroyed(this.destroyRef),
      ),
      { defaultValue: null },
    );
    if (!(await this.auth.showLogin())) return false;
    await closed;
    return !this.destroyed && this.store.signedIn();
  }

  private loginOpen(url: string): boolean {
    return 'login' in this.router.parseUrl(url).root.children;
  }

  /** The caller's account; null when it could not be read — the error interceptor shows why. */
  private async account(): Promise<Account | null> {
    this.store.incrementLoadingCount();
    try {
      return await this.accountApi.get();
    } catch {
      return null;
    } finally {
      this.store.decrementLoadingCount();
    }
  }
}
