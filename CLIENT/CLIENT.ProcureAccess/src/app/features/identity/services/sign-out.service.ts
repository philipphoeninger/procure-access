// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { inject, Injectable } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { SnackbarService } from '@app/core/services/snackbar.service';
import { ProcureAccessStore } from '@app/core/state/app.store';

/**
 * The end of a sign-out as the user sees it (R-AUTH-08): every in-memory state of the user goes and
 * the start page shows with the focus on its H1 — also when it was already open, where the router
 * sees no page change. „Abmelden“ in the menu „Konto“, „Jetzt abmelden“ in the session warning
 * (R-AUTH-06) and another account signed in through the login overlay (owner decision S5-30 D3 (b))
 * or in another tab, when the session probe shows it (TD-63, S7-12; for a tab in use #484, S8-05),
 * end there.
 */
@Injectable({ providedIn: 'root' })
export class SignOutService {
  private readonly store = inject(ProcureAccessStore);
  private readonly router = inject(Router);
  private readonly pageTitle = inject(PageTitleStrategy);
  private readonly dialog = inject(MatDialog);
  private readonly snackbar = inject(SnackbarService);
  private readonly translate = inject(TranslateService);

  /** Ends the session and shows the start page; the session is forgotten also when the request fails. */
  async signOut(): Promise<void> {
    // The error interceptor shows a failed request.
    await this.store.endSession().catch(() => undefined);
    await this.showStartPage();
  }

  /**
   * Clears the previous user's data, keeps the new session and shows the start page (D3 (b)). Open
   * dialogs close first: they may show the previous user's data, and the router does not close them.
   */
  async anotherUserSignedIn(): Promise<void> {
    this.dialog.closeAll();
    this.store.clearUserData();
    await this.showStartPage();
  }

  /**
   * {@link anotherUserSignedIn} for an account that signed in in another tab: the user did nothing
   * here, so a notice says why the page changed (`shell.session.otherAccount`; owner decision
   * O-S8-2, #487). It is visible until closed, and the snackbar announces it itself, once. Not for
   * the login overlay of this tab, where the user chose the other account.
   */
  async anotherUserSignedInElsewhere(): Promise<void> {
    await this.anotherUserSignedIn();
    this.snackbar.showInfo((await firstValueFrom(this.translate.get('shell.session.otherAccount'))) as string);
  }

  private async showStartPage(): Promise<void> {
    await this.router.navigateByUrl('/');
    this.pageTitle.focusPageHeading();
  }
}
