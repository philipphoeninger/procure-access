// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { effect, inject, Injectable, Injector, untracked } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { SnackbarService } from '@app/core/services/snackbar.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { SignOutService } from '@features/identity/services/sign-out.service';
import { SessionMarker } from './session-marker';

/**
 * Lets a tab in use notice that another user signed in in another tab (ARCHITECTURE §8.3, C225;
 * owner decision O-S8-2, #484). The session warning asks the probe only when the tab was idle up to
 * its warning time (S7-12); a tab that keeps sending requests never gets there. So when an answer
 * carries the marker of another session ({@link SessionMarker}), this service asks the probe at
 * once: for another user the previous user's in-memory data and page go, as in the probe case of
 * S7-12, and the notice says why. The same user who signed in again keeps the page. `App` starts it.
 *
 * A read that carried the new marker has already run as the new user: the server decides every
 * request by the cookie. A write has not (S9-06, #543, owner decision O-S9-4): the tab names its
 * session with every request, and the server refuses the write of another session with 409
 * `session-changed` before it changes anything. The tab never sends it again by itself. For
 * another user the page ends as above; when the same user signed in again, the page stays and
 * `shell.session.changed` says that the action was not carried out and can be tried again — the
 * tab holds the new marker by then.
 */
@Injectable({ providedIn: 'root' })
export class OtherSessionWatch {
  private readonly store = inject(ProcureAccessStore);
  private readonly marker = inject(SessionMarker);
  private readonly signOutService = inject(SignOutService);
  private readonly snackbar = inject(SnackbarService);
  private readonly translate = inject(TranslateService);
  private readonly injector = inject(Injector);
  private started = false;
  /** The refused writes already answered with a notice or the end of the page. */
  private handledRefusals = 0;
  /** The session whose sign-in ended the previous user's page here; null before that. */
  private endedFor: string | null = null;

  /** Starts following the marker; a second call does nothing. */
  start(): void {
    if (this.started) {
      return;
    }
    this.started = true;
    effect(
      () => {
        const refused = this.marker.refused();
        if (this.marker.changed() > 0 || refused > 0) {
          untracked(() => void this.sessionChanged(refused));
        }
      },
      { injector: this.injector },
    );
  }

  private async sessionChanged(refused: number): Promise<void> {
    const writeRefused = refused > this.handledRefusals;
    this.handledRefusals = refused;
    // A tab that holds nobody has no user's data to end; its refused write is still explained.
    if (this.store.session() === null) {
      if (writeRefused) {
        await this.showWriteRefused();
      }
      return;
    }
    const check = await this.store.refreshSession();
    if (check === 'otherUser') {
      this.endedFor = this.marker.current();
      await this.signOutService.anotherUserSignedInElsewhere();
      return;
    }
    // Not for a write of the previous user's page that was still under way when the page ended:
    // the notice of the other account says what happened.
    if (writeRefused && check === 'signedIn' && this.marker.current() !== this.endedFor) {
      await this.showWriteRefused();
    }
  }

  /** `shell.session.changed`: visible until closed and announced by the snackbar, like the notice of #487. */
  private async showWriteRefused(): Promise<void> {
    this.snackbar.showInfo((await firstValueFrom(this.translate.get('shell.session.changed'))) as string);
  }
}
